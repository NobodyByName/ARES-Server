using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Ares.Common.Logging;
using Ares.Host.Services.Persistence;

namespace Ares.Host.Services.Accounts;

/// <summary>Whether players can register their own accounts through <c>POST /ares/v1/register</c>.</summary>
public enum RegistrationMode
{
    /// <summary>Self-registration is disabled.</summary>
    Off,

    /// <summary>Players register with a one-time invite code created on the Host console.</summary>
    Invite,

    /// <summary>Anyone can register an account.</summary>
    Open,
}

/// <summary>Wire string helpers for <see cref="RegistrationMode"/>.</summary>
public static class RegistrationModes
{
    /// <summary>The lowercase wire value (<c>off</c>, <c>invite</c> or <c>open</c>).</summary>
    public static string ToWireValue(this RegistrationMode mode) => mode switch
    {
        RegistrationMode.Invite => "invite",
        RegistrationMode.Open => "open",
        _ => "off",
    };

    /// <summary>Parses <c>off</c>, <c>invite</c> or <c>open</c>.</summary>
    public static bool TryParse(string? value, out RegistrationMode mode)
    {
        switch (value)
        {
            case "off":
                mode = RegistrationMode.Off;
                return true;
            case "invite":
                mode = RegistrationMode.Invite;
                return true;
            case "open":
                mode = RegistrationMode.Open;
                return true;
            default:
                mode = RegistrationMode.Off;
                return false;
        }
    }
}

/// <summary>
/// Body of <c>POST /ares/v1/register</c>: the chosen account name, the client-generated SRP-6a salt and verifier
/// (base64), the PBKDF2 iterations used, and an invite code when registration is in <see cref="RegistrationMode.Invite"/> mode.
/// The password never leaves the client.
/// </summary>
public sealed record RegisterRequest(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("salt")] string? Salt,
    [property: JsonPropertyName("verifier")] string? Verifier,
    [property: JsonPropertyName("iterations")] int? Iterations,
    [property: JsonPropertyName("invite")] string? Invite = null);

/// <summary>Reply of <c>POST /ares/v1/register</c>.</summary>
public sealed record RegisterResponse([property: JsonPropertyName("name")] string Name);

/// <summary>An unused one-time invite code as the operator sees it in listings.</summary>
/// <param name="Id">Short identifier used to revoke the invite.</param>
/// <param name="CreatedAt">Unix seconds when the invite was created.</param>
public sealed record InviteSummary(string Id, long CreatedAt);

/// <summary>Operator-managed one-time registration invites. Only the SHA-256 hash of each code is stored.</summary>
public sealed class InviteDirectory(HostDatabase database, TimeProvider time)
{
    /// <summary>Creates a fresh one-time invite code and returns its identifier and plaintext code (shown once).</summary>
    public (string Id, string Code) Create()
    {
        string raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
        string code = $"{raw[0..4]}-{raw[4..8]}-{raw[8..12]}-{raw[12..16]}";
        string hash = HashCode(code);
        long now = time.GetUtcNow().ToUnixTimeSeconds();
        for (int attempt = 0; attempt < 5; attempt++)
        {
            string id = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(4));
            if (database.InsertInvite(new InviteRecord(id, hash, now)))
            {
                return (id, code);
            }
        }

        throw new InvalidOperationException("Failed to generate a unique invite identifier");
    }

    /// <summary>Lists all unused invites, oldest first.</summary>
    public IReadOnlyList<InviteSummary> List() =>
        [.. database.ListInvites().Select(invite => new InviteSummary(invite.Id, invite.CreatedAt))];

    /// <summary>Revokes an unused invite by its short id or by its plaintext code.</summary>
    public bool Revoke(string idOrCode)
    {
        if (string.IsNullOrWhiteSpace(idOrCode))
        {
            return false;
        }

        string trimmed = idOrCode.Trim();
        if (database.DeleteInvite(trimmed.ToLowerInvariant()))
        {
            return true;
        }

        return database.ConsumeInviteByHash(HashCode(trimmed)) is not null;
    }

    /// <summary>Checks whether a plaintext invite code exists and is unused, without consuming it.</summary>
    internal bool Exists(string? code) => Normalize(code) is { } normalized && database.FindInviteByHash(HashHash(normalized)) is not null;

    /// <summary>Atomically consumes an unused invite code and returns its record, or null if invalid or already used.</summary>
    internal InviteRecord? Consume(string? code) => Normalize(code) is { } normalized ? database.ConsumeInviteByHash(HashHash(normalized)) : null;

    /// <summary>Restores a previously consumed invite when account creation loses a name-taken race.</summary>
    internal void Restore(InviteRecord invite) => database.InsertInvite(invite);

    private static string? Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length > 128)
        {
            return null;
        }

        return code.Trim().ToUpperInvariant();
    }

    private static string HashCode(string code) => HashHash(code.Trim().ToUpperInvariant());

    private static string HashHash(string normalized) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
}

/// <summary>Per-IP sliding-window rate limiter for account registrations and failed invite attempts.</summary>
public sealed class RegistrationRateLimiter(
    TimeProvider time,
    int maxRegistrations = RegistrationRateLimiter.DefaultMaxRegistrations,
    TimeSpan? registrationWindow = null,
    int maxInviteFailures = RegistrationRateLimiter.DefaultMaxInviteFailures,
    TimeSpan? inviteFailureWindow = null)
{
    /// <summary>Default maximum successful registrations per IP within <see cref="DefaultRegistrationWindow"/>.</summary>
    public const int DefaultMaxRegistrations = 5;

    /// <summary>Default window for registration throttling.</summary>
    public static readonly TimeSpan DefaultRegistrationWindow = TimeSpan.FromHours(1);

    /// <summary>Default maximum failed invite attempts per IP within <see cref="DefaultInviteFailureWindow"/>.</summary>
    public const int DefaultMaxInviteFailures = 10;

    /// <summary>Default window for failed invite throttling.</summary>
    public static readonly TimeSpan DefaultInviteFailureWindow = TimeSpan.FromMinutes(15);

    private const int MaximumTrackedAddresses = 4096;

    private readonly TimeSpan _registrationWindow = registrationWindow ?? DefaultRegistrationWindow;
    private readonly TimeSpan _inviteFailureWindow = inviteFailureWindow ?? DefaultInviteFailureWindow;
    private readonly Dictionary<string, List<DateTimeOffset>> _registrations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<DateTimeOffset>> _inviteFailures = new(StringComparer.Ordinal);
    private readonly Lock _lock = new();

    /// <summary>True when <paramref name="address"/> has reached the registration limit.</summary>
    public bool IsRegistrationLimited(string? address) => IsLimited(_registrations, address, maxRegistrations, _registrationWindow);

    /// <summary>True when <paramref name="address"/> has reached the failed invite limit.</summary>
    public bool IsInviteFailureLimited(string? address) => IsLimited(_inviteFailures, address, maxInviteFailures, _inviteFailureWindow);

    /// <summary>Records a successful account registration for <paramref name="address"/>.</summary>
    public void RecordRegistration(string? address) => Record(_registrations, address, _registrationWindow);

    /// <summary>Records a failed invite attempt for <paramref name="address"/>.</summary>
    public void RecordInviteFailure(string? address) => Record(_inviteFailures, address, _inviteFailureWindow);

    private bool IsLimited(Dictionary<string, List<DateTimeOffset>> buckets, string? address, int limit, TimeSpan window)
    {
        DateTimeOffset cutoff = time.GetUtcNow() - window;
        string key = NormalizeAddress(address);
        lock (_lock)
        {
            if (!buckets.TryGetValue(key, out List<DateTimeOffset>? events))
            {
                return false;
            }

            events.RemoveAll(timestamp => timestamp <= cutoff);
            if (events.Count == 0)
            {
                buckets.Remove(key);
                return false;
            }

            return events.Count >= limit;
        }
    }

    private void Record(Dictionary<string, List<DateTimeOffset>> buckets, string? address, TimeSpan window)
    {
        DateTimeOffset now = time.GetUtcNow();
        DateTimeOffset cutoff = now - window;
        string key = NormalizeAddress(address);
        lock (_lock)
        {
            if (buckets.Count >= MaximumTrackedAddresses && !buckets.ContainsKey(key))
            {
                PruneExpired(buckets, cutoff);
            }

            if (!buckets.TryGetValue(key, out List<DateTimeOffset>? events))
            {
                events = [];
                buckets[key] = events;
            }
            else
            {
                events.RemoveAll(timestamp => timestamp <= cutoff);
            }

            events.Add(now);
        }
    }

    private static void PruneExpired(Dictionary<string, List<DateTimeOffset>> buckets, DateTimeOffset cutoff)
    {
        List<string> empty = [];
        foreach ((string address, List<DateTimeOffset> events) in buckets)
        {
            events.RemoveAll(timestamp => timestamp <= cutoff);
            if (events.Count == 0)
            {
                empty.Add(address);
            }
        }

        foreach (string address in empty)
        {
            buckets.Remove(address);
        }
    }

    private static string NormalizeAddress(string? address) => string.IsNullOrWhiteSpace(address) ? "unknown" : address.Trim();
}

/// <summary>
/// Self-registration endpoint (<c>POST /ares/v1/register</c>). Clients send only an SRP-6a salt, verifier and
/// iteration count; the password is never transmitted to the Host.
/// </summary>
public sealed class RegistrationService(
    RegistrationMode mode,
    AccountDirectory accounts,
    InviteDirectory invites,
    RegistrationRateLimiter rateLimiter,
    JsonEventLog log)
{
    /// <summary>Path of the self-registration endpoint.</summary>
    public const string Path = "/ares/v1/register";

    /// <summary>Upper bound on client-supplied PBKDF2 iterations.</summary>
    public const int MaximumIterations = 10_000_000;

    /// <summary>Handles a self-registration request from <paramref name="clientAddress"/>.</summary>
    public ServiceReply Register(RegisterRequest request, string? clientAddress)
    {
        if (mode == RegistrationMode.Off)
        {
            return ServiceReply.Error(403, "registration_disabled");
        }

        if (mode == RegistrationMode.Invite && rateLimiter.IsInviteFailureLimited(clientAddress))
        {
            log.Write("account_register", new JsonObject { ["mode"] = mode.ToWireValue(), ["result"] = "rate_limited" });
            return ServiceReply.Error(429, "rate_limited");
        }

        if (rateLimiter.IsRegistrationLimited(clientAddress))
        {
            log.Write("account_register", new JsonObject { ["mode"] = mode.ToWireValue(), ["result"] = "rate_limited" });
            return ServiceReply.Error(429, "rate_limited");
        }

        // In invite mode, validate the invite code before inspecting the account name so invalid codes
        // never reveal whether a name is already taken.
        if (mode == RegistrationMode.Invite && !invites.Exists(request.Invite))
        {
            rateLimiter.RecordInviteFailure(clientAddress);
            log.Write("account_register", new JsonObject { ["mode"] = mode.ToWireValue(), ["result"] = "invalid_invite" });
            return ServiceReply.Error(403, "invalid_invite");
        }

        if (!AccountDirectory.IsValidName(request.Name))
        {
            return ServiceReply.Error(400, "invalid_name");
        }

        byte[]? salt = Decode(request.Salt, Srp.SaltBytes);
        byte[]? verifier = Decode(request.Verifier, Srp.ModulusBytes);
        if (salt is null || verifier is null || !IsValidVerifier(verifier))
        {
            return ServiceReply.Error(400, "invalid_verifier");
        }

        if (request.Iterations is not { } iterations || iterations < Srp.DefaultIterations || iterations > MaximumIterations)
        {
            return ServiceReply.Error(400, "invalid_iterations");
        }

        string name = request.Name!;
        if (accounts.Find(name) is not null)
        {
            return ServiceReply.Error(409, "name_taken");
        }

        InviteRecord? consumed = null;
        if (mode == RegistrationMode.Invite)
        {
            consumed = invites.Consume(request.Invite);
            if (consumed is null)
            {
                rateLimiter.RecordInviteFailure(clientAddress);
                log.Write("account_register", new JsonObject { ["mode"] = mode.ToWireValue(), ["result"] = "invalid_invite" });
                return ServiceReply.Error(403, "invalid_invite");
            }
        }

        SrpVerifierRecord srp = new(Convert.ToBase64String(salt), Convert.ToBase64String(verifier), iterations);
        AccountCreateResult result = accounts.CreateWithVerifier(name, srp);
        if (result == AccountCreateResult.NameTaken)
        {
            if (consumed is not null)
            {
                invites.Restore(consumed);
            }

            return ServiceReply.Error(409, "name_taken");
        }

        if (result != AccountCreateResult.Created)
        {
            if (consumed is not null)
            {
                invites.Restore(consumed);
            }

            return ServiceReply.Error(400, "invalid_name");
        }

        rateLimiter.RecordRegistration(clientAddress);
        log.Write("account_register", new JsonObject { ["name"] = name, ["mode"] = mode.ToWireValue(), ["result"] = "created" });
        return ServiceReply.Ok(new RegisterResponse(name));
    }

    private static bool IsValidVerifier(byte[] verifier)
    {
        BigInteger value = Srp.Number(verifier);
        return value > 1 && value < Srp.N - 1;
    }

    private static byte[]? Decode(string? base64, int expectedBytes)
    {
        if (base64 is null || base64.Length > 1024)
        {
            return null;
        }

        try
        {
            byte[] decoded = Convert.FromBase64String(base64);
            return decoded.Length == expectedBytes ? decoded : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
