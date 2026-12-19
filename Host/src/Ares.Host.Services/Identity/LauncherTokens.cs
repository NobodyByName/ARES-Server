using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Ares.Common.Security;
using Ares.Host.Services.Accounts;

namespace Ares.Host.Services.Identity;

/// <summary>
/// Bearer tokens for ARES-Launcher's own endpoints (friends), handed out by launcher sign-in: HS256 with audience
/// <c>ares-launcher</c>, valid for <see cref="Lifetime"/>. Game routes accept only game identity tokens and launcher
/// routes only these, so neither stands in for the other.
/// </summary>
public sealed class LauncherTokens(byte[] key, string issuer, AccountDirectory accounts, TimeProvider time)
{
    /// <summary>How long a launcher token is valid.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);

    private const string Audience = "ares-launcher";

    private static readonly byte[] s_header = [.. """{"alg":"HS256","typ":"JWT"}"""u8];

    /// <summary>A new token for <paramref name="account"/>.</summary>
    public string Issue(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);
        long now = time.GetUtcNow().ToUnixTimeSeconds();
        JsonObject claims = new()
        {
            ["sub"] = account.UserId.ToString(CultureInfo.InvariantCulture),
            ["iss"] = issuer,
            ["aud"] = Audience,
            ["exp"] = now + (long)Lifetime.TotalSeconds,
            ["iat"] = now,
            ["nbf"] = now,
            ["jti"] = Guid.NewGuid().ToString("D"),
        };
        return Hs256Jwt.Sign(s_header, JsonSerializer.SerializeToUtf8Bytes(claims), key);
    }

    /// <summary>The unbanned account of a valid <c>Bearer</c> launcher token, or null.</summary>
    public Account? Authenticate(string? authorization)
    {
        if (authorization is null || !authorization.StartsWith("Bearer ", StringComparison.Ordinal))
        {
            return null;
        }

        try
        {
            long userId = IdentityTokens.Validate(authorization[7..], key, issuer, time.GetUtcNow(), Audience).UserId;
            return accounts.Find(userId) is { Record.Banned: false } account ? account : null;
        }
        catch (TokenRejectedException)
        {
            return null;
        }
    }
}
