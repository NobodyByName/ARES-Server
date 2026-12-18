using System.Collections.Concurrent;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Tls;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;

namespace Ares.Host.Services.Voice.Media;

/// <summary>The two SRTP directions a DTLS-SRTP handshake produced.</summary>
/// <param name="Inbound">Decrypts what the client sends.</param>
/// <param name="Outbound">Encrypts what the server sends.</param>
internal sealed record SrtpKeys(SrtpContext Inbound, SrtpContext Outbound);

/// <summary>
/// DTLS 1.2 with the <c>use_srtp</c> extension over the voice UDP socket (RFC 5764). The server takes the DTLS server
/// role when the client sends a ClientHello and the client role otherwise. Runs on its own thread: BouncyCastle's
/// DTLS is blocking.
/// </summary>
internal sealed class DtlsSrtp : DatagramTransport, IDisposable
{
    private const int HandshakeTimeoutMilliseconds = 15000;
    private const int MaximumDatagram = 1500;
    private const int SrtpKeyingLength = 2 * (SrtpContext.MasterKeyLength + SrtpContext.MasterSaltLength);
    private static readonly int[] s_cipherSuites =
    [
        CipherSuite.TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256,
        CipherSuite.TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384,
        CipherSuite.TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256,
        CipherSuite.TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA256,
        CipherSuite.TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA,
        CipherSuite.TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA,
    ];

    private readonly BlockingCollection<byte[]> _incoming = new(boundedCapacity: 256);
    private readonly Action<byte[]> _send;
    private readonly DtlsCertificate _certificate;
    private DtlsTransport? _session;
    private volatile bool _closed;

    /// <summary>Prepares a handshake that sends its records through <paramref name="send"/>.</summary>
    internal DtlsSrtp(DtlsCertificate certificate, Action<byte[]> send)
    {
        _certificate = certificate;
        _send = send;
    }

    /// <summary>The client's certificate fingerprint, once the handshake received it.</summary>
    internal string? PeerFingerprint { get; private set; }

    /// <summary>Hands a DTLS record from the client to the handshake.</summary>
    internal void Deliver(ReadOnlySpan<byte> packet)
    {
        if (!_closed)
        {
            _ = _incoming.TryAdd([.. packet]);
        }
    }

    /// <summary>Runs the handshake as DTLS server (<paramref name="asServer"/>) or client and keeps answering retransmissions after it.</summary>
    /// <returns>The SRTP keys; throws when the handshake fails.</returns>
    internal SrtpKeys Handshake(bool asServer)
    {
        BcTlsCrypto crypto = new(new SecureRandom());
        SrtpKeys? keys;
        if (asServer)
        {
            SrtpServer server = new(crypto, _certificate, this);
            _session = new DtlsServerProtocol { VerifyRequests = false }.Accept(server, this);
            keys = server.Keys;
        }
        else
        {
            SrtpClient client = new(crypto, _certificate, this);
            _session = new DtlsClientProtocol().Connect(client, this);
            keys = client.Keys;
        }

        return keys ?? throw new TlsFatalAlert(AlertDescription.handshake_failure);
    }

    /// <summary>Reads records after the handshake (BouncyCastle answers a repeated final flight) until closed.</summary>
    internal void Drain()
    {
        byte[] buffer = new byte[MaximumDatagram];
        while (!_closed && _session is { } session)
        {
            try
            {
                _ = session.Receive(buffer, 0, buffer.Length, 1000);
            }
            catch (Exception error) when (error is IOException or TlsFatalAlert or ObjectDisposedException or InvalidOperationException)
            {
                return;
            }
        }
    }

    /// <inheritdoc />
    public int GetReceiveLimit() => MaximumDatagram;

    /// <inheritdoc />
    public int GetSendLimit() => 1200;

    /// <inheritdoc />
    public int Receive(byte[] buf, int off, int len, int waitMillis) => Receive(buf.AsSpan(off, len), waitMillis);

    /// <inheritdoc />
    public int Receive(Span<byte> buffer, int waitMillis)
    {
        if (_closed)
        {
            throw new IOException("Voice peer closed");
        }

        try
        {
            if (!_incoming.TryTake(out byte[]? packet, waitMillis))
            {
                return _closed ? throw new IOException("Voice peer closed") : -1;
            }

            int length = Math.Min(packet.Length, buffer.Length);
            packet.AsSpan(0, length).CopyTo(buffer);
            return length;
        }
        catch (InvalidOperationException)
        {
            throw new IOException("Voice peer closed");
        }
    }

    /// <inheritdoc />
    public void Send(byte[] buf, int off, int len) => Send(buf.AsSpan(off, len));

    /// <inheritdoc />
    public void Send(ReadOnlySpan<byte> buffer)
    {
        if (!_closed)
        {
            _send([.. buffer]);
        }
    }

    /// <inheritdoc />
    public void Close() => Dispose();

    /// <inheritdoc />
    public void Dispose()
    {
        if (_closed)
        {
            return;
        }

        _closed = true;
        _incoming.CompleteAdding();
    }

    private static SrtpKeys ExportKeys(TlsContext context, bool server)
    {
        byte[] material = context.ExportKeyingMaterial(ExporterLabel.dtls_srtp, null, SrtpKeyingLength);
        const int Key = SrtpContext.MasterKeyLength;
        const int Salt = SrtpContext.MasterSaltLength;
        ReadOnlySpan<byte> span = material;
        SrtpContext client = new(span[..Key], span.Slice(2 * Key, Salt));
        SrtpContext serverContext = new(span.Slice(Key, Key), span.Slice((2 * Key) + Salt, Salt));
        return server ? new SrtpKeys(client, serverContext) : new SrtpKeys(serverContext, client);
    }

    private static UseSrtpData SrtpProfile() => new([SrtpProtectionProfile.SRTP_AES128_CM_HMAC_SHA1_80], TlsUtilities.EmptyBytes);

    private sealed class SrtpServer(BcTlsCrypto crypto, DtlsCertificate certificate, DtlsSrtp owner) : DefaultTlsServer(crypto)
    {
        internal SrtpKeys? Keys { get; private set; }

        public override int GetHandshakeTimeoutMillis() => HandshakeTimeoutMilliseconds;

        public override CertificateRequest GetCertificateRequest() =>
            new([ClientCertificateType.ecdsa_sign, ClientCertificateType.rsa_sign], TlsUtilities.GetDefaultSupportedSignatureAlgorithms(m_context), null);

        public override void NotifyClientCertificate(Certificate clientCertificate)
        {
            if (!clientCertificate.IsEmpty)
            {
                owner.PeerFingerprint = DtlsCertificate.FingerprintOf(clientCertificate.GetCertificateAt(0).GetEncoded());
            }
        }

        public override IDictionary<int, byte[]> GetServerExtensions()
        {
            IDictionary<int, byte[]> extensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(base.GetServerExtensions());
            TlsSrtpUtilities.AddUseSrtpExtension(extensions, SrtpProfile());
            return extensions;
        }

        public override void NotifyHandshakeComplete()
        {
            base.NotifyHandshakeComplete();
            Keys = ExportKeys(m_context, server: true);
        }

        protected override ProtocolVersion[] GetSupportedVersions() => ProtocolVersion.DTLSv12.Only();

        protected override int[] GetSupportedCipherSuites() => s_cipherSuites;

        protected override TlsCredentialedSigner GetECDsaSignerCredentials() => certificate.Signer(m_context, crypto);
    }

    private sealed class SrtpClient(BcTlsCrypto crypto, DtlsCertificate certificate, DtlsSrtp owner) : DefaultTlsClient(crypto)
    {
        internal SrtpKeys? Keys { get; private set; }

        public override int GetHandshakeTimeoutMillis() => HandshakeTimeoutMilliseconds;

        public override IDictionary<int, byte[]> GetClientExtensions()
        {
            IDictionary<int, byte[]> extensions = TlsExtensionsUtilities.EnsureExtensionsInitialised(base.GetClientExtensions());
            TlsSrtpUtilities.AddUseSrtpExtension(extensions, SrtpProfile());
            return extensions;
        }

        public override TlsAuthentication GetAuthentication() => new Authentication(this);

        public override void NotifyHandshakeComplete()
        {
            base.NotifyHandshakeComplete();
            Keys = ExportKeys(m_context, server: false);
        }

        protected override ProtocolVersion[] GetSupportedVersions() => ProtocolVersion.DTLSv12.Only();

        protected override int[] GetSupportedCipherSuites() => s_cipherSuites;

        private sealed class Authentication(SrtpClient client) : TlsAuthentication
        {
            public void NotifyServerCertificate(TlsServerCertificate serverCertificate)
            {
                if (!serverCertificate.Certificate.IsEmpty)
                {
                    client.Owner.PeerFingerprint = DtlsCertificate.FingerprintOf(serverCertificate.Certificate.GetCertificateAt(0).GetEncoded());
                }
            }

            public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest) => client.Signer;
        }

        private DtlsSrtp Owner => owner;

        private TlsCredentialedSigner Signer => certificate.Signer(m_context, crypto);
    }
}
