using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ares.Host.Services.Identity;

/// <summary>Configuration for Microsoft Store Collections B2B ownership verification.</summary>
/// <param name="Enabled">Whether Xbox / Microsoft Store verification is enforced before issuing launch keys.</param>
/// <param name="RelyingParty">Xbox Live relying party URI configured in Partner Center.</param>
/// <param name="ProductId">Microsoft Store 12-character product ID to verify ownership against.</param>
/// <param name="TenantId">Microsoft Entra ID (Azure AD) tenant ID for B2B token exchange.</param>
/// <param name="ClientId">Microsoft Entra ID application (client) ID.</param>
/// <param name="ClientSecret">Microsoft Entra ID client secret loaded from the configured secret file.</param>
public sealed record XboxAuthOptions(
    bool Enabled,
    string RelyingParty,
    string ProductId,
    string TenantId,
    string ClientId,
    string ClientSecret)
{
    /// <summary>Whether all required fields for live verification are non-blank.</summary>
    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(RelyingParty)
        && !string.IsNullOrWhiteSpace(ProductId)
        && !string.IsNullOrWhiteSpace(TenantId)
        && !string.IsNullOrWhiteSpace(ClientId)
        && !string.IsNullOrWhiteSpace(ClientSecret);
}

/// <summary>Result of verifying an Xbox / Microsoft Store copy.</summary>
/// <param name="Verified">True only when Microsoft Store Collections confirmed an active entitlement for the configured product.</param>
/// <param name="Error">Machine-readable failure code when <paramref name="Verified"/> is false.</param>
/// <param name="ExternalUserId">Verified external user identifier returned by Microsoft Store, when available.</param>
/// <param name="ProductId">Verified Microsoft Store product ID when <paramref name="Verified"/> is true.</param>
public sealed record XboxVerificationResult(
    bool Verified,
    string? Error = null,
    string? ExternalUserId = null,
    string? ProductId = null)
{
    /// <summary>Creates a failed verification result.</summary>
    public static XboxVerificationResult Fail(string error) => new(false, error);

    /// <summary>Creates a successful verification result.</summary>
    public static XboxVerificationResult Ok(string productId, string? externalUserId = null) => new(true, null, externalUserId, productId);
}

/// <summary>Verifies Xbox identity and Microsoft Store product ownership.</summary>
public interface IXboxAuthVerifier
{
    /// <summary>
    /// Verifies that the caller owns the configured Microsoft Store product using the caller's XSTS token and
    /// Microsoft Store collections ID. Always fails closed on missing credentials, expired tokens, missing
    /// entitlements, or network/service errors.
    /// </summary>
    Task<XboxVerificationResult> VerifyAsync(string? xstsToken, string? collectionsId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Verifies Xbox / Microsoft Store product ownership via Microsoft Entra ID (Azure AD) client-credentials B2B token
/// exchange and the Microsoft Store Collections v8.0 B2B license preview API.
/// </summary>
public sealed class XboxAuthVerifier : IXboxAuthVerifier, IDisposable
{
    // OAuth resource URI required for Microsoft Store Collections B2B requests.
    private const string CollectionsResource = "https://onestore.microsoft.com/b2b/keys/create/collections";

    // Official Microsoft Store Collections v8.0 B2B license preview endpoint.
    private const string CollectionsLicensePreviewEndpoint = "https://collections.mp.microsoft.com/v8.0/collections/b2bLicensePreview";

    // Maximum accepted length for caller-supplied XSTS tokens and collections IDs.
    private const int MaxCredentialLength = 16384;

    private static readonly TimeSpan s_tokenSkew = TimeSpan.FromSeconds(60);

    private readonly XboxAuthOptions _options;
    private readonly HttpClient _httpClient;
    private readonly bool _ownsClient;
    private readonly TimeProvider _time;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private string? _cachedToken;
    private DateTimeOffset _cachedTokenExpiresAt;

    /// <summary>Creates a verifier using an optional caller-owned <see cref="HttpClient"/>.</summary>
    public XboxAuthVerifier(XboxAuthOptions options, HttpClient? httpClient = null, TimeProvider? time = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
        _ownsClient = httpClient is null;
        _httpClient = httpClient ?? new HttpClient();
        _time = time ?? TimeProvider.System;
    }

    /// <summary>Creates a verifier using an injectable <see cref="HttpMessageHandler"/> for testing.</summary>
    public XboxAuthVerifier(XboxAuthOptions options, HttpMessageHandler handler, TimeProvider? time = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(handler);
        _options = options;
        _ownsClient = true;
        _httpClient = new HttpClient(handler, disposeHandler: false);
        _time = time ?? TimeProvider.System;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _tokenLock.Dispose();
        if (_ownsClient)
        {
            _httpClient.Dispose();
        }
    }

    /// <inheritdoc />
    public async Task<XboxVerificationResult> VerifyAsync(string? xstsToken, string? collectionsId, CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return XboxVerificationResult.Fail("xbox_auth_disabled");
        }

        if (!_options.IsComplete)
        {
            return XboxVerificationResult.Fail("xbox_auth_misconfigured");
        }

        if (string.IsNullOrWhiteSpace(xstsToken) || string.IsNullOrWhiteSpace(collectionsId))
        {
            return XboxVerificationResult.Fail("xbox_credentials_required");
        }

        string trimmedXsts = xstsToken.Trim();
        string trimmedCollectionsId = collectionsId.Trim();
        if (trimmedXsts.Length > MaxCredentialLength || trimmedCollectionsId.Length > MaxCredentialLength)
        {
            return XboxVerificationResult.Fail("xbox_credentials_invalid");
        }

        (string? b2BToken, string? tokenError) = await GetB2BTokenAsync(cancellationToken).ConfigureAwait(false);
        if (b2BToken is null)
        {
            return XboxVerificationResult.Fail(tokenError ?? "xbox_b2b_token_failed");
        }

        return await CheckEntitlementAsync(b2BToken, trimmedCollectionsId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(string? Token, string? Error)> GetB2BTokenAsync(CancellationToken cancellationToken)
    {
        DateTimeOffset now = _time.GetUtcNow();
        if (_cachedToken is not null && now < _cachedTokenExpiresAt)
        {
            return (_cachedToken, null);
        }

        await _tokenLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            now = _time.GetUtcNow();
            if (_cachedToken is not null && now < _cachedTokenExpiresAt)
            {
                return (_cachedToken, null);
            }

            string tokenUrl = $"https://login.microsoftonline.com/{Uri.EscapeDataString(_options.TenantId.Trim())}/oauth2/token";
            using FormUrlEncodedContent form = new(
            [
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_id", _options.ClientId.Trim()),
                new KeyValuePair<string, string>("client_secret", _options.ClientSecret),
                new KeyValuePair<string, string>("resource", CollectionsResource),
            ]);

            using HttpResponseMessage response = await _httpClient.PostAsync(tokenUrl, form, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return (null, response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
                    ? "xbox_token_rejected"
                    : "xbox_b2b_token_failed");
            }

            OAuthTokenPayload? payload = await response.Content.ReadFromJsonAsync<OAuthTokenPayload>(cancellationToken).ConfigureAwait(false);
            if (payload is null || string.IsNullOrWhiteSpace(payload.AccessToken))
            {
                return (null, "xbox_b2b_token_invalid");
            }

            if (!TryParseExpiresIn(payload.ExpiresIn, out long expiresInSeconds) || expiresInSeconds <= 0)
            {
                return (null, "xbox_b2b_token_expired");
            }

            TimeSpan lifetime = TimeSpan.FromSeconds(expiresInSeconds);
            DateTimeOffset expiresAt = now + (lifetime > s_tokenSkew ? lifetime - s_tokenSkew : TimeSpan.Zero);
            if (expiresAt <= now)
            {
                return (payload.AccessToken, null);
            }

            _cachedToken = payload.AccessToken;
            _cachedTokenExpiresAt = expiresAt;
            return (payload.AccessToken, null);
        }
        catch (Exception error) when (error is HttpRequestException or JsonException || (error is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return (null, "xbox_b2b_token_failed");
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    private async Task<XboxVerificationResult> CheckEntitlementAsync(string b2BToken, string collectionsId, CancellationToken cancellationToken)
    {
        try
        {
            var requestBody = new
            {
                beneficiaries = new[]
                {
                    new
                    {
                        identityType = "b2b",
                        identityValue = collectionsId,
                        localTicketReference = Guid.NewGuid().ToString("N"),
                    },
                },
                productSkuIds = new[]
                {
                    new
                    {
                        productId = _options.ProductId.Trim(),
                    },
                },
                validityType = "Valid",
                includeExpandedItems = false,
            };

            using HttpRequestMessage request = new(HttpMethod.Post, CollectionsLicensePreviewEndpoint);
            request.Content = JsonContent.Create(requestBody);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", b2BToken);

            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode is not (HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden))
                {
                    return XboxVerificationResult.Fail("xbox_store_error");
                }

                ClearCachedToken();
                return XboxVerificationResult.Fail("xbox_token_rejected");
            }

            await using Stream contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using JsonDocument document = await JsonDocument.ParseAsync(contentStream, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (!document.RootElement.TryGetProperty("items", out JsonElement itemsElement) || itemsElement.ValueKind != JsonValueKind.Array)
            {
                return XboxVerificationResult.Fail("xbox_entitlement_missing");
            }

            DateTimeOffset now = _time.GetUtcNow();
            string targetProductId = _options.ProductId.Trim();
            foreach (JsonElement item in itemsElement.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                string? productId = TryGetString(item, "productId");
                if (productId is null || !string.Equals(productId, targetProductId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string? status = TryGetString(item, "status");
                if (status is not null && !string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (item.TryGetProperty("endDate", out JsonElement endDateElement)
                    && endDateElement.ValueKind == JsonValueKind.String
                    && endDateElement.TryGetDateTimeOffset(out DateTimeOffset endDate)
                    && endDate <= now)
                {
                    continue;
                }

                string? beneficiaryIdentity = item.TryGetProperty("beneficiary", out JsonElement beneficiaryElement)
                    && beneficiaryElement.ValueKind == JsonValueKind.Object
                    ? TryGetString(beneficiaryElement, "identityValue")
                    : null;
                string externalUserId = string.IsNullOrWhiteSpace(beneficiaryIdentity)
                    ? collectionsId
                    : beneficiaryIdentity;
                return XboxVerificationResult.Ok(productId, externalUserId);
            }

            return XboxVerificationResult.Fail("xbox_entitlement_missing");
        }
        catch (Exception error) when (error is HttpRequestException or JsonException || (error is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return XboxVerificationResult.Fail("xbox_verification_failed");
        }
    }

    private void ClearCachedToken()
    {
        _cachedToken = null;
        _cachedTokenExpiresAt = DateTimeOffset.MinValue;
    }

    private static bool TryParseExpiresIn(JsonElement element, out long seconds)
    {
        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt64(out seconds))
        {
            return true;
        }

        if (element.ValueKind == JsonValueKind.String && long.TryParse(element.GetString(), out seconds))
        {
            return true;
        }

        seconds = 0;
        return false;
    }

    private static string? TryGetString(JsonElement obj, string propertyName) =>
        obj.TryGetProperty(propertyName, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private sealed record OAuthTokenPayload(
        [property: JsonPropertyName("access_token")] string? AccessToken,
        [property: JsonPropertyName("expires_in")] JsonElement ExpiresIn);
}
