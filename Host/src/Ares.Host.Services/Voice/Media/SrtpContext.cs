using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Ares.Host.Services.Voice.Media;

/// <summary>
/// One direction of SRTP with the <c>SRTP_AES128_CM_HMAC_SHA1_80</c> profile (RFC 3711): AES counter mode and a
/// 10-byte HMAC-SHA1 tag. RTCP is not handled.
/// </summary>
internal sealed class SrtpContext : IDisposable
{
    /// <summary>Master key length of the profile.</summary>
    internal const int MasterKeyLength = 16;

    /// <summary>Master salt length of the profile.</summary>
    internal const int MasterSaltLength = 14;

    private const int TagLength = 10;
    private const int AuthKeyLength = 20;
    private const byte LabelEncryption = 0;
    private const byte LabelAuthentication = 1;
    private const byte LabelSalt = 2;

    private readonly Aes _cipher;
    private readonly byte[] _authKey;
    private readonly byte[] _salt;
    private readonly Dictionary<uint, StreamIndex> _streams = [];

    /// <summary>Derives the session keys from a master key and salt.</summary>
    internal SrtpContext(ReadOnlySpan<byte> masterKey, ReadOnlySpan<byte> masterSalt)
    {
        using Aes master = Aes.Create();
        master.Key = [.. masterKey];
        byte[] key = Derive(master, masterSalt, LabelEncryption, MasterKeyLength);
        _authKey = Derive(master, masterSalt, LabelAuthentication, AuthKeyLength);
        _salt = Derive(master, masterSalt, LabelSalt, MasterSaltLength);
        _cipher = Aes.Create();
        _cipher.Key = key;
    }

    /// <summary>Encrypts and signs the RTP packet in <paramref name="packet"/>; returns the SRTP packet.</summary>
    internal byte[] Protect(ReadOnlySpan<byte> packet)
    {
        int header = Rtp.HeaderLength(packet);
        if (header < 0)
        {
            return [];
        }

        uint ssrc = BinaryPrimitives.ReadUInt32BigEndian(packet[8..]);
        ushort sequence = BinaryPrimitives.ReadUInt16BigEndian(packet[2..]);
        if (!_streams.TryGetValue(ssrc, out StreamIndex? stream))
        {
            stream = new StreamIndex(sequence);
            _streams[ssrc] = stream;
        }

        ulong index = stream.Advance(sequence);
        byte[] output = new byte[packet.Length + TagLength];
        packet.CopyTo(output);
        Transform(output.AsSpan(header, packet.Length - header), ssrc, index);
        Sign(output.AsSpan(0, packet.Length), (uint)(index >> 16), output.AsSpan(packet.Length, TagLength));
        return output;
    }

    /// <summary>Checks and decrypts the SRTP packet in <paramref name="packet"/>; null when it does not authenticate.</summary>
    internal byte[]? Unprotect(ReadOnlySpan<byte> packet)
    {
        int header = Rtp.HeaderLength(packet);
        if (header < 0 || packet.Length < header + TagLength)
        {
            return null;
        }

        int length = packet.Length - TagLength;
        uint ssrc = BinaryPrimitives.ReadUInt32BigEndian(packet[8..]);
        ushort sequence = BinaryPrimitives.ReadUInt16BigEndian(packet[2..]);
        if (!_streams.TryGetValue(ssrc, out StreamIndex? stream))
        {
            stream = new StreamIndex(sequence);
            _streams[ssrc] = stream;
        }

        ulong index = stream.Estimate(sequence);
        Span<byte> tag = stackalloc byte[TagLength];
        Sign(packet[..length], (uint)(index >> 16), tag);
        if (!CryptographicOperations.FixedTimeEquals(tag, packet[length..]))
        {
            return null;
        }

        stream.Accept(index);
        byte[] output = [.. packet[..length]];
        Transform(output.AsSpan(header), ssrc, index);
        return output;
    }

    /// <inheritdoc />
    public void Dispose() => _cipher.Dispose();

    /// <summary>RFC 3711 4.3.1 key derivation with a key derivation rate of 0: AES-CM keyed with the master key, IV = salt XOR label.</summary>
    internal static byte[] Derive(Aes master, ReadOnlySpan<byte> masterSalt, byte label, int length)
    {
        byte[] iv = new byte[16];
        masterSalt.CopyTo(iv);
        iv[7] ^= label;
        return Keystream(master, iv, length);
    }

    /// <summary>AES-CM keystream from counter block <paramref name="iv"/>.</summary>
    internal static byte[] Keystream(Aes aes, byte[] iv, int length)
    {
        int blocks = (length + 15) / 16;
        byte[] counters = new byte[blocks * 16];
        for (int block = 0; block < blocks; block++)
        {
            iv.CopyTo(counters, block * 16);
            BinaryPrimitives.WriteUInt16BigEndian(counters.AsSpan((block * 16) + 14), (ushort)block);
        }

        byte[] stream = aes.EncryptEcb(counters, PaddingMode.None);
        return length == stream.Length ? stream : stream[..length];
    }

    /// <summary>The AES-CM counter block of packet <paramref name="index"/> of <paramref name="ssrc"/>: (salt · 2^16) XOR (SSRC · 2^64) XOR (index · 2^16).</summary>
    internal static byte[] CounterBlock(ReadOnlySpan<byte> salt, uint ssrc, ulong index)
    {
        byte[] iv = new byte[16];
        salt.CopyTo(iv);
        Span<byte> mixed = stackalloc byte[16];
        BinaryPrimitives.WriteUInt32BigEndian(mixed[4..], ssrc);
        BinaryPrimitives.WriteUInt64BigEndian(mixed[8..], index << 16);
        for (int position = 0; position < 16; position++)
        {
            iv[position] ^= mixed[position];
        }

        return iv;
    }

    private void Transform(Span<byte> payload, uint ssrc, ulong index)
    {
        byte[] keystream = Keystream(_cipher, CounterBlock(_salt, ssrc, index), payload.Length);
        for (int position = 0; position < payload.Length; position++)
        {
            payload[position] ^= keystream[position];
        }
    }

    private void Sign(ReadOnlySpan<byte> packet, uint rolloverCounter, Span<byte> tag)
    {
        byte[] authenticated = new byte[packet.Length + 4];
        packet.CopyTo(authenticated);
        BinaryPrimitives.WriteUInt32BigEndian(authenticated.AsSpan(packet.Length), rolloverCounter);
        Span<byte> digest = stackalloc byte[AuthKeyLength];
        HMACSHA1.HashData(_authKey, authenticated, digest);
        digest[..TagLength].CopyTo(tag);
    }

    // The 48-bit packet index of one SSRC: rollover counter and highest sequence number (RFC 3711 3.3.1 and appendix A).
    private sealed class StreamIndex(ushort first)
    {
        private uint _rollover;
        private ushort _highest = first;

        internal ulong Advance(ushort sequence)
        {
            if (sequence < _highest && _highest - sequence > 0x8000)
            {
                _rollover++;
            }

            _highest = sequence;
            return ((ulong)_rollover << 16) | sequence;
        }

        internal ulong Estimate(ushort sequence)
        {
            uint rollover = _rollover;
            if (_highest < 0x8000)
            {
                if (sequence - _highest > 0x8000 && rollover > 0)
                {
                    rollover--;
                }
            }
            else if (_highest - 0x8000 > sequence)
            {
                rollover++;
            }

            return ((ulong)rollover << 16) | sequence;
        }

        internal void Accept(ulong index)
        {
            uint rollover = (uint)(index >> 16);
            ushort sequence = (ushort)index;
            if (rollover < _rollover || (rollover == _rollover && sequence <= _highest))
            {
                return;
            }

            _rollover = rollover;
            _highest = sequence;
        }
    }
}
