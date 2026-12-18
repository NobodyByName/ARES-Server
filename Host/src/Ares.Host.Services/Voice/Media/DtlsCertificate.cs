using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Tls;
using Org.BouncyCastle.Tls.Crypto;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;
using Org.BouncyCastle.X509;

namespace Ares.Host.Services.Voice.Media;

/// <summary>The voice server's self-signed ECDSA P-256 DTLS certificate. Clients check it only against <see cref="Fingerprint"/>.</summary>
internal sealed class DtlsCertificate
{
    private readonly AsymmetricKeyParameter _privateKey;
    private readonly byte[] _encoded;

    private DtlsCertificate(AsymmetricKeyParameter privateKey, byte[] encoded)
    {
        _privateKey = privateKey;
        _encoded = encoded;
        Fingerprint = FingerprintOf(encoded);
    }

    /// <summary><c>sha-256 AB:CD:…</c> of the certificate, as signalling carries it.</summary>
    internal string Fingerprint { get; }

    /// <summary>Creates a fresh key and certificate.</summary>
    internal static DtlsCertificate Create(TimeProvider time)
    {
        SecureRandom random = new();
        ECKeyPairGenerator generator = new("EC");
        generator.Init(new ECKeyGenerationParameters(SecObjectIdentifiers.SecP256r1, random));
        AsymmetricCipherKeyPair pair = generator.GenerateKeyPair();

        DateTime now = time.GetUtcNow().UtcDateTime;
        X509Name name = new("CN=ARES-Host voice");
        X509V3CertificateGenerator certificate = new();
        certificate.SetSerialNumber(BigInteger.ProbablePrime(120, random));
        certificate.SetIssuerDN(name);
        certificate.SetSubjectDN(name);
        certificate.SetNotBefore(now.AddDays(-1));
        certificate.SetNotAfter(now.AddYears(10));
        certificate.SetPublicKey(pair.Public);
        X509Certificate signed = certificate.Generate(new Asn1SignatureFactory("SHA256WITHECDSA", pair.Private, random));
        return new DtlsCertificate(pair.Private, signed.GetEncoded());
    }

    /// <summary>The fingerprint of a DER certificate.</summary>
    internal static string FingerprintOf(byte[] encoded) =>
        "sha-256 " + string.Join(':', System.Security.Cryptography.SHA256.HashData(encoded).Select(value => value.ToString("X2", System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>The signing credentials of one DTLS handshake.</summary>
    internal TlsCredentialedSigner Signer(TlsContext context, BcTlsCrypto crypto) =>
        new BcDefaultTlsCredentialedSigner(new TlsCryptoParameters(context), crypto, _privateKey,
            new Certificate([new BcTlsCertificate(crypto, _encoded)]),
            SignatureAndHashAlgorithm.GetInstance(HashAlgorithm.sha256, SignatureAlgorithm.ecdsa));
}
