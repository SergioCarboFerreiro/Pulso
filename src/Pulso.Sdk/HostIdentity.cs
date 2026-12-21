using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace Pulso.Sdk;

// Store only the hash of the random 256-bit bearer token. No live token is written to disk.
internal sealed class HostIdentity(X509Certificate2 certificate, byte[]? digest) : IDisposable
{
    internal X509Certificate2 Certificate { get; } = certificate;
    internal byte[]? Digest { get; set; } = digest;

    internal static HostIdentity Create()
    {
        using var key = RSA.Create(2048);
        var req = new CertificateRequest("CN=Pulso", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        req.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        req.CertificateExtensions.Add(new X509KeyUsageExtension(
            X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, true));
        var now = DateTimeOffset.UtcNow;
        using var cert = req.CreateSelfSigned(now.AddDays(-1), now.AddYears(5));
        // Schannel needs a user key container for an SslStream server credential.
        var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        return new HostIdentity(Load(cert.Export(X509ContentType.Pfx, password), password), null);
    }

    private sealed record State(int Format, byte[] Certificate, byte[]? Digest);

    internal string Export(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        return JsonSerializer.Serialize(new State(1, Certificate.Export(X509ContentType.Pfx, password), Digest));
    }

    internal static HostIdentity Restore(string state, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        if (state.Length > 65536) throw new InvalidDataException("State too large.");
        var data = JsonSerializer.Deserialize<State>(state);
        if (data is not { Format: 1, Certificate: not null } || data.Digest is { Length: not 32 })
            throw new InvalidDataException("Invalid Pulso state.");
        var cert = Load(data.Certificate, password);
        if (!cert.HasPrivateKey || cert.NotAfter.ToUniversalTime() <= DateTime.UtcNow)
        {
            cert.Dispose();
            throw new InvalidDataException("A valid Pulso identity is required.");
        }
        return new HostIdentity(cert, data.Digest);
    }

    private static X509Certificate2 Load(byte[] data, string password)
    {
        var flags = X509KeyStorageFlags.Exportable | (OperatingSystem.IsWindows()
            ? X509KeyStorageFlags.UserKeySet : X509KeyStorageFlags.EphemeralKeySet);
#if NET9_0_OR_GREATER
        return X509CertificateLoader.LoadPkcs12(data, password, flags);
#else
        return new X509Certificate2(data, password, flags);
#endif
    }

    internal static byte[] TokenHash(string token) =>
        SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(token));

    internal bool Verify(string token) => Digest is { } known &&
        CryptographicOperations.FixedTimeEquals(known, TokenHash(token));

    public void Dispose() => Certificate.Dispose();
}
