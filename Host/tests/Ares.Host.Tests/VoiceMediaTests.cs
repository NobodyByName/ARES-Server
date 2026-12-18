using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using Ares.Host.Services.Voice.Media;

namespace Ares.Host.Tests;

public sealed class VoiceMediaTests
{
    [Fact]
    public void Srtp_session_keys_follow_the_RFC_3711_derivation_vectors()
    {
        using Aes master = Aes.Create();
        master.Key = Convert.FromHexString("E1F97A0D3E018BE0D64FA32C06DE4139");
        byte[] salt = Convert.FromHexString("0EC675AD498AFEEBB6960B3AABE6");

        Assert.Equal("C61E7A93744F39EE10734AFE3FF7A087", Convert.ToHexString(SrtpContext.Derive(master, salt, 0, 16)));
        Assert.Equal("30CBBC08863D8C85D49DB34A9AE1", Convert.ToHexString(SrtpContext.Derive(master, salt, 2, 14)));
        Assert.StartsWith("CEBE321F6FF7716B6FD4AB49AF256A156D38BAA4", Convert.ToHexString(SrtpContext.Derive(master, salt, 1, 20)), StringComparison.Ordinal);
    }

    [Fact]
    public void Srtp_keystream_follows_the_RFC_3711_counter_mode_vector()
    {
        using Aes session = Aes.Create();
        session.Key = Convert.FromHexString("2B7E151628AED2A6ABF7158809CF4F3C");
        byte[] counter = SrtpContext.CounterBlock(Convert.FromHexString("F0F1F2F3F4F5F6F7F8F9FAFBFCFD"), 0, 0);

        Assert.Equal("E03EAD0935C95E80E166B16DD92B4EB4", Convert.ToHexString(SrtpContext.Keystream(session, counter, 16)));
    }

    [Fact]
    public void Srtp_packets_round_trip_and_tampering_fails_authentication()
    {
        byte[] key = RandomNumberGenerator.GetBytes(16);
        byte[] salt = RandomNumberGenerator.GetBytes(14);
        using SrtpContext sender = new(key, salt);
        using SrtpContext receiver = new(key, salt);
        byte[] packet = RtpPacket(ssrc: 850, sequence: 65535, payload: [1, 2, 3, 4, 5]);

        byte[] protectedPacket = sender.Protect(packet);
        Assert.Equal(packet.Length + 10, protectedPacket.Length);
        Assert.NotEqual(packet[12..], protectedPacket[12..packet.Length]);
        Assert.Equal(packet, receiver.Unprotect(protectedPacket));

        byte[] wrapped = sender.Protect(RtpPacket(ssrc: 850, sequence: 0, payload: [9]));
        Assert.Equal([9], receiver.Unprotect(wrapped)![12..]);

        wrapped[^1] ^= 1;
        Assert.Null(receiver.Unprotect(wrapped));
    }

    [Fact]
    public void Stun_answers_a_binding_request_with_signed_mapped_address()
    {
        Assert.Equal(0xCBF43926u, Stun.Crc32("123456789"u8));
        byte[] request = VoiceTestClient.BindingRequest("srvfrag:clifrag", useCandidate: true);
        StunBindingRequest? read = Stun.ReadBindingRequest(request);
        Assert.NotNull(read);
        Assert.Equal("srvfrag", read.LocalFragment);
        Assert.True(read.UseCandidate);

        IPEndPoint source = new(IPAddress.Parse("192.0.2.7"), 50000);
        byte[] response = Stun.BindingResponse(read, source, "password");

        Assert.Equal(0x0101, BinaryPrimitives.ReadUInt16BigEndian(response));
        Assert.Equal(request[8..20], response[8..20]);
        Assert.True(VoiceTestClient.IntegrityMatches(response, "password"));
        Assert.Equal(source, VoiceTestClient.MappedAddress(response));
        uint fingerprint = BinaryPrimitives.ReadUInt32BigEndian(response.AsSpan(response.Length - 4));
        Assert.Equal(Stun.Crc32(response.AsSpan(0, response.Length - 8)) ^ 0x5354554Eu, fingerprint);
    }

    [Fact]
    public void Rtp_rewrite_moves_the_packet_to_a_reserved_stream_with_the_speaker_as_contributor()
    {
        byte[] packet = RtpPacket(ssrc: 850, sequence: 7, payload: [.. "opus"u8], extension: true);

        byte[] rewritten = Rtp.Rewrite(packet, ssrc: 20, sequence: 100, timestamp: 4000, contributor: 850);

        Assert.Equal(0x80 | 0x10 | 1, rewritten[0]);
        Assert.Equal(packet[1], rewritten[1]);
        Assert.Equal(20u, Rtp.Ssrc(rewritten));
        Assert.Equal(100, Rtp.Sequence(rewritten));
        Assert.Equal(4000u, Rtp.Timestamp(rewritten));
        Assert.Equal(850u, BinaryPrimitives.ReadUInt32BigEndian(rewritten.AsSpan(12)));
        Assert.Equal(packet[12..], rewritten[16..]);
        Assert.Equal(4, Rtp.PayloadLength(rewritten));
    }

    [Fact]
    public void Rtp_audio_level_is_read_from_the_one_byte_extension_element()
    {
        byte[] quiet = RtpPacket(ssrc: 10, sequence: 1, payload: [1], extension: true);
        Assert.Equal(127, Rtp.AudioLevel(quiet));

        quiet[17] = 0x80 | 30;
        Assert.Equal(30, Rtp.AudioLevel(quiet));
        Assert.Null(Rtp.AudioLevel(RtpPacket(ssrc: 10, sequence: 1, payload: [1])));
    }

    internal static byte[] RtpPacket(uint ssrc, ushort sequence, byte[] payload, bool extension = false, uint timestamp = 960)
    {
        byte[] header = new byte[extension ? 20 : 12];
        header[0] = (byte)(0x80 | (extension ? 0x10 : 0));
        header[1] = 111;
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(2), sequence);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(4), timestamp);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(8), ssrc);
        if (!extension)
        {
            return [.. header, .. payload];
        }

        // One-byte header extension: one element (id 1, one byte of data) plus padding.
        header[12] = 0xBE;
        header[13] = 0xDE;
        header[15] = 1;
        header[16] = 0x10;
        header[17] = 0x7F;
        return [.. header, .. payload];
    }
}
