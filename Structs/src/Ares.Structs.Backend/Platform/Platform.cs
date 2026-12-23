using System.Text.Json.Serialization;

namespace Ares.Structs.Backend.Platform;

/// <summary>Response of <c>GET /v1/shared/anticheat/config</c>.</summary>
public sealed record AnticheatConfigResponse(
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("signature")] string Signature);

/// <summary>Response of <c>GET /v1/shared/anticheat/config/is-anybrain-eligible</c>.</summary>
public sealed record AnybrainEligibilityResponse(
    [property: JsonPropertyName("eligible")] bool Eligible,
    [property: JsonPropertyName("isEligible")] bool IsEligible);

/// <summary>Response of <c>POST /v1/shared/anticheat/restrictions</c> and <c>GET /v1/shared/is-restricted</c>.</summary>
public sealed record RestrictionsResponse([property: JsonPropertyName("restrictions")] IReadOnlyList<UnknownRestriction> Restrictions);

/// <summary>Response of <c>GET /v1/shared/video-encryption-keys</c>.</summary>
public sealed record VideoEncryptionKeysResponse([property: JsonPropertyName("keys")] UnknownVideoEncryptionKeys Keys);

/// <summary>Response of <c>GET /v1/shared/game-settings</c>: settings of the menus, which keep their defaults for the ones left out.</summary>
public sealed record GameSettingsResponse([property: JsonPropertyName("entries")] IReadOnlyList<GameSetting> Entries);

/// <summary>One setting of the menus.</summary>
/// <param name="Key">See <see cref="GameSettingKeys"/>.</param>
/// <param name="Value">The value as text.</param>
public sealed record GameSetting(
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("value")] string Value);

/// <summary>Keys of <see cref="GameSetting"/>.</summary>
public static class GameSettingKeys
{
    /// <summary>How many raids of finds Scrappy keeps until the player collects them.</summary>
    public const string ScrappyStoredRounds = "max_queued_unclaimed_round_crafting_offers";

    /// <summary>How much food can wait for Scrappy.</summary>
    public const string ScrappyFoodQueue = "max_queued_optional_round_crafting_offers";

    /// <summary>Coins a skill tree reset costs per point spent, a whole number; the client's default is 2000.</summary>
    public const string SkillRefundCoinCost = "skill_refund_coin_cost";

    /// <summary>Share of a workshop repair's durability that a repair in a raid restores; the client's default is 1.</summary>
    public const string FieldRepairMultiplier = "in_round_repair_durability_reward_multiplier";
}

/// <summary>Response of <c>POST /v1/shared/localizations</c>.</summary>
public sealed record EntriesResponse([property: JsonPropertyName("entries")] IReadOnlyList<UnknownEntry> Entries);

public sealed record UnknownRestriction;

public sealed record UnknownVideoEncryptionKeys;

public sealed record UnknownEntry;
