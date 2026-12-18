using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace Ares.Host.Services.Voice.Media;

/// <summary>A STUN binding request of an ICE connectivity check (RFC 5389, RFC 8445).</summary>
/// <param name="TransactionId">The 12-byte transaction id.</param>
/// <param name="Username">USERNAME: <c>&lt;server ufrag&gt;:&lt;client ufrag&gt;</c>.</param>
/// <param name="UseCandidate">Whether the controlling client nominates this pair.</param>
internal sealed record StunBindingRequest(byte[] TransactionId, string Username, bool UseCandidate)
{
    /// <summary>The server's ufrag: the part of <see cref="Username"/> before the colon.</summary>
    internal string LocalFragment => Username.Split(':')[0];
}

/// <summary>Reads ICE binding requests and writes the ICE-lite answers.</summary>
internal static class Stun
{
    private const ushort BindingRequest = 0x0001;
    private const ushort BindingSuccess = 0x0101;
    private const uint MagicCookie = 0x2112A442;
    private const int HeaderLength = 20;
    private const ushort AttributeUsername = 0x0006;
    private const ushort AttributeMessageIntegrity = 0x0008;
    private const ushort AttributeXorMappedAddress = 0x0020;
    private const ushort AttributeUseCandidate = 0x0025;
    private const ushort AttributeFingerprint = 0x8028;
    private const uint FingerprintXor = 0x5354554E;

    /// <summary>Whether <paramref name="packet"/> looks like a STUN message (first byte 0-3, magic cookie).</summary>
    internal static bool IsStun(ReadOnlySpan<byte> packet) =>
        packet.Length >= HeaderLength && packet[0] < 4 && BinaryPrimitives.ReadUInt32BigEndian(packet[4..]) == MagicCookie;

    /// <summary>Reads a binding request with a USERNAME; null for any other STUN message.</summary>
    internal static StunBindingRequest? ReadBindingRequest(ReadOnlySpan<byte> packet)
    {
        if (!IsStun(packet) || BinaryPrimitives.ReadUInt16BigEndian(packet) != BindingRequest)
        {
            return null;
        }

        int end = Math.Min(packet.Length, HeaderLength + BinaryPrimitives.ReadUInt16BigEndian(packet[2..]));
        string? username = null;
        bool useCandidate = false;
        for (int offset = HeaderLength; offset + 4 <= end;)
        {
            ushort type = BinaryPrimitives.ReadUInt16BigEndian(packet[offset..]);
            int length = BinaryPrimitives.ReadUInt16BigEndian(packet[(offset + 2)..]);
            if (offset + 4 + length > end)
            {
                break;
            }

            ReadOnlySpan<byte> value = packet.Slice(offset + 4, length);
            switch (type)
            {
                case AttributeUsername:
                    username = Encoding.UTF8.GetString(value);
                    break;
                case AttributeUseCandidate:
                    useCandidate = true;
                    break;
            }

            offset += 4 + ((length + 3) & ~3);
        }

        return username is null ? null : new StunBindingRequest([.. packet.Slice(8, 12)], username, useCandidate);
    }

    /// <summary>The binding success response to <paramref name="request"/> from <paramref name="source"/>, signed with <paramref name="password"/>.</summary>
    internal static byte[] BindingResponse(StunBindingRequest request, IPEndPoint source, string password)
    {
        IPAddress address = source.Address.IsIPv4MappedToIPv6 ? source.Address.MapToIPv4() : source.Address;
        byte[] addressBytes = address.GetAddressBytes();
        int mappedLength = 4 + addressBytes.Length;
        int length = HeaderLength + 4 + mappedLength + 4 + 20 + 4 + 4;
        byte[] message = new byte[length];
        Span<byte> span = message;
        BinaryPrimitives.WriteUInt16BigEndian(span, BindingSuccess);
        BinaryPrimitives.WriteUInt32BigEndian(span[4..], MagicCookie);
        request.TransactionId.CopyTo(span[8..]);

        int offset = HeaderLength;
        BinaryPrimitives.WriteUInt16BigEndian(span[offset..], AttributeXorMappedAddress);
        BinaryPrimitives.WriteUInt16BigEndian(span[(offset + 2)..], (ushort)mappedLength);
        span[offset + 5] = address.AddressFamily == AddressFamily.InterNetworkV6 ? (byte)2 : (byte)1;
        BinaryPrimitives.WriteUInt16BigEndian(span[(offset + 6)..], (ushort)(source.Port ^ (MagicCookie >> 16)));
        for (int index = 0; index < addressBytes.Length; index++)
        {
            // XOR with the magic cookie, then (IPv6) the transaction id: bytes 4-19 of the header.
            span[offset + 8 + index] = (byte)(addressBytes[index] ^ message[4 + index]);
        }

        offset += 4 + mappedLength;
        int integrityOffset = offset;
        BinaryPrimitives.WriteUInt16BigEndian(span[2..], (ushort)(integrityOffset + 24 - HeaderLength));
        BinaryPrimitives.WriteUInt16BigEndian(span[offset..], AttributeMessageIntegrity);
        BinaryPrimitives.WriteUInt16BigEndian(span[(offset + 2)..], 20);
        HMACSHA1.HashData(Encoding.UTF8.GetBytes(password), span[..integrityOffset], span[(offset + 4)..]);

        offset += 24;
        BinaryPrimitives.WriteUInt16BigEndian(span[2..], (ushort)(length - HeaderLength));
        BinaryPrimitives.WriteUInt16BigEndian(span[offset..], AttributeFingerprint);
        BinaryPrimitives.WriteUInt16BigEndian(span[(offset + 2)..], 4);
        BinaryPrimitives.WriteUInt32BigEndian(span[(offset + 4)..], Crc32(span[..offset]) ^ FingerprintXor);
        return message;
    }

    // CRC-32 (ISO-HDLC, as in zlib), which STUN's FINGERPRINT uses.
    internal static uint Crc32(ReadOnlySpan<byte> data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte value in data)
        {
            crc ^= value;
            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            }
        }

        return ~crc;
    }
}
