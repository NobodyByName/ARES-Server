using System.Net;
using System.Security.Cryptography;
using Ares.Host.Services.Voice.Media;
using Ares.Structs.Backend.Voice;
using Org.BouncyCastle.Tls;

namespace Ares.Host.Services.Voice;

/// <summary>
/// One client in a voice room: its signalling connection, SSRCs, ICE credentials, media path and what it listens to.
/// Room state (subscriptions, blocks, streams, speaking) is guarded by the room's lock.
/// </summary>
internal sealed class VoiceParticipant
{
    private const string IceAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    private readonly Lock _mediaGate = new();
    private DtlsSrtp? _dtls;
    private volatile SrtpKeys? _keys;

    /// <summary>Creates a participant with SSRC block <paramref name="block"/> of its room.</summary>
    internal VoiceParticipant(VoiceRoom room, VoiceConnection connection, string userToken, int block)
    {
        Room = room;
        Connection = connection;
        UserToken = userToken;
        AudioSsrc = (uint)(RtcSignalling.FirstAudioSsrc + (block * RtcSignalling.SsrcBlock));
        Streams = [.. Enumerable.Range(1, RtcSignalling.ReservedAudioStreams)
            .Select(index => new ReservedStream(AudioSsrc + (uint)(index * RtcSignalling.ReservedAudioStreamStep)))];
        IceFragment = RandomNumberGenerator.GetString(IceAlphabet, 11);
        IcePassword = RandomNumberGenerator.GetString(IceAlphabet, 32);
    }

    /// <summary>The room.</summary>
    internal VoiceRoom Room { get; }

    /// <summary>Signalling connection.</summary>
    internal VoiceConnection Connection { get; }

    /// <summary>Participant id (the player's user id).</summary>
    internal string UserToken { get; }

    /// <summary>Audio SSRC; video and RTX SSRCs follow it.</summary>
    internal uint AudioSsrc { get; }

    /// <summary>The reserved streams on which this participant hears others.</summary>
    internal IReadOnlyList<ReservedStream> Streams { get; }

    /// <summary>ICE username fragment of this participant's media session.</summary>
    internal string IceFragment { get; }

    /// <summary>ICE password of this participant's media session.</summary>
    internal string IcePassword { get; }

    /// <summary>Microphone muted.</summary>
    internal bool IsMuted { get; set; } = true;

    /// <summary>Reason of the last mute change.</summary>
    internal int MutedReason { get; set; } = 1;

    /// <summary>Whether the room told everyone about this participant.</summary>
    internal bool Announced { get; set; }

    /// <summary>Participants whose audio this one asked for.</summary>
    internal HashSet<string> Subscribed { get; } = new(StringComparer.Ordinal);

    /// <summary>Participants this one blocked (out of proximity range).</summary>
    internal HashSet<string> Blocked { get; } = new(StringComparer.Ordinal);

    /// <summary>Whether this participant is speaking.</summary>
    internal bool Speaking { get; set; }

    /// <summary>When this participant last sent speech (a non-silence packet).</summary>
    internal long LastSpeech { get; set; }

    /// <summary>Client DTLS fingerprint from <c>join_update</c>.</summary>
    internal string? SignalledFingerprint { get; set; }

    /// <summary>Where the client's media comes from: the last nominated ICE pair.</summary>
    internal IPEndPoint? Endpoint { get; private set; }

    /// <summary>SRTP keys once DTLS completed.</summary>
    internal SrtpKeys? Keys => _keys;

    /// <summary>Packets received, forwarded and dropped, for the leave log.</summary>
    internal MediaCounters Counters { get; } = new();

    /// <summary>Whether this participant's audio may reach <paramref name="listener"/>.</summary>
    internal bool AudibleTo(VoiceParticipant listener) =>
        listener.Subscribed.Contains(UserToken) && !listener.Blocked.Contains(UserToken);

    /// <summary>The stream on which this listener hears <paramref name="speaker"/>; a free one is taken only for speech.</summary>
    internal ReservedStream? StreamFor(VoiceParticipant speaker, bool speech, long now, TimeProvider time)
    {
        ReservedStream? free = null;
        foreach (ReservedStream stream in Streams)
        {
            if (stream.Speaker == speaker)
            {
                return stream;
            }

            if (stream.Speaker is null)
            {
                free ??= stream;
            }
        }

        if (!speech)
        {
            return null;
        }

        free ??= Streams.Where(stream => stream.Speaker is { } other && time.GetElapsedTime(other.LastSpeech, now) > VoiceRoom.StreamHoldTime)
            .MinBy(stream => stream.Speaker!.LastSpeech);
        free?.Assign(speaker);
        return free;
    }

    /// <summary>Frees the stream carrying <paramref name="speaker"/>.</summary>
    internal void ReleaseStream(VoiceParticipant speaker)
    {
        foreach (ReservedStream stream in Streams.Where(stream => stream.Speaker == speaker))
        {
            stream.Release();
        }
    }

    /// <summary>Records an ICE check from <paramref name="source"/>; a nominated pair (or the first) becomes the media path.</summary>
    /// <returns>True when the media path changed.</returns>
    internal bool OnIceCheck(IPEndPoint source, bool nominated)
    {
        lock (_mediaGate)
        {
            if ((Endpoint is not null && !nominated) || source.Equals(Endpoint))
            {
                return false;
            }

            Endpoint = source;
            return true;
        }
    }

    /// <summary>Whether a DTLS handshake was started.</summary>
    internal bool DtlsStarted
    {
        get
        {
            lock (_mediaGate)
            {
                return _dtls is not null;
            }
        }
    }

    /// <summary>
    /// Hands a DTLS record to the handshake; the first record from the client starts it in the server role. Returns the
    /// handshake to start, or null when one is already running.
    /// </summary>
    internal DtlsSrtp? DeliverDtls(ReadOnlySpan<byte> packet, DtlsCertificate certificate, Action<byte[]> send)
    {
        lock (_mediaGate)
        {
            DtlsSrtp? started = null;
            if (_dtls is null)
            {
                _dtls = new DtlsSrtp(certificate, send);
                started = _dtls;
            }

            _dtls.Deliver(packet);
            return started;
        }
    }

    /// <summary>Starts the handshake in the client role when the client sent no ClientHello; null when one already runs.</summary>
    internal DtlsSrtp? StartDtlsClient(DtlsCertificate certificate, Action<byte[]> send)
    {
        lock (_mediaGate)
        {
            if (_dtls is not null)
            {
                return null;
            }

            _dtls = new DtlsSrtp(certificate, send);
            return _dtls;
        }
    }

    /// <summary>Runs the DTLS handshake (blocking) and stores the SRTP keys.</summary>
    /// <returns>Null on success, otherwise the failure.</returns>
    internal string? RunDtls(DtlsSrtp dtls, bool asServer)
    {
        try
        {
            _keys = dtls.Handshake(asServer);
            return null;
        }
        catch (Exception error) when (error is TlsException or IOException or InvalidOperationException or ArgumentException)
        {
            return $"{error.GetType().Name}: {error.Message}";
        }
    }

    /// <summary>Closes the media session.</summary>
    internal void CloseMedia()
    {
        lock (_mediaGate)
        {
            _dtls?.Dispose();
        }

        if (_keys is not { } keys)
        {
            return;
        }

        keys.Inbound.Dispose();
        keys.Outbound.Dispose();
    }

    /// <summary>The <c>user_joined</c> state of this participant.</summary>
    internal RtcUserJoined Description() => new(
        new RtcUserMetadata("0", "windows"),
        new RtcUserSsrcs(AudioSsrc, AudioSsrc + 5, AudioSsrc + 1),
        new RtcUserStatus(IsMuted ? MutedReason : 0, 1, IsMuted ? 1 : 0, 0, "unsupported"),
        [Stream(withStatus: false)],
        UserToken);

    /// <summary>This participant's stream as <c>join_res</c> (<paramref name="withStatus"/>) or <c>user_joined</c> carries it.</summary>
    internal RtcStream Stream(bool withStatus) => new(
        new RtcStreamAudio(IsMuted ? MutedReason : 0, IsMuted, AudioSsrc),
        withStatus ? 0 : null,
        RtcSignalling.DefaultStreamId,
        new RtcStreamVideo(6, 0, 1, 0, AudioSsrc + 5, [AudioSsrc + 6, AudioSsrc + 7, AudioSsrc + 8], [AudioSsrc + 2, AudioSsrc + 3, AudioSsrc + 4],
            AudioSsrc + 1, 0));
}

/// <summary>Media packet counts of one participant.</summary>
internal sealed class MediaCounters
{
    /// <summary>RTP packets that authenticated.</summary>
    internal long Received { get; set; }

    /// <summary>RTP packets that did not authenticate or arrived before DTLS.</summary>
    internal long Rejected { get; set; }

    /// <summary>RTCP packets (ignored).</summary>
    internal long Rtcp { get; set; }

    /// <summary>RTP packets this participant's audio produced for listeners.</summary>
    internal long Forwarded { get; set; }

    /// <summary>Packets per audio level bucket of 10 dB (0-9 loudest … 120-127 silence), and packets without a level last.</summary>
    internal long[] Levels { get; } = new long[14];

    /// <summary>Counts one packet's audio level.</summary>
    internal void CountLevel(int? level) => Levels[level is { } value ? value / 10 : Levels.Length - 1]++;
}
