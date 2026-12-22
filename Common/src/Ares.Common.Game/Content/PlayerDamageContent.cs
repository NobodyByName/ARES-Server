using System.Text.Json.Serialization;
using Ares.Common.Game.Players;

namespace Ares.Common.Game.Content;

/// <summary><c>player-damage.json</c> (see <see cref="PlayerDamageRules"/>).</summary>
internal sealed record PlayerDamageDocument(
    [property: JsonPropertyName("lethal")] bool Lethal,
    [property: JsonPropertyName("healthFloor")] double HealthFloor,
    [property: JsonPropertyName("damageMultiplier")] double DamageMultiplier,
    [property: JsonPropertyName("hitZones")] PlayerHitZonesDocument HitZones,
    [property: JsonPropertyName("downed")] PlayerDownedDocument? Downed);

/// <summary>The downed and death rules (see <see cref="PlayerDownedSettings"/>).</summary>
internal sealed record PlayerDownedDocument(
    [property: JsonPropertyName("carryExcessDamage")] bool CarryExcessDamage,
    [property: JsonPropertyName("immunitySeconds")] double ImmunitySeconds,
    [property: JsonPropertyName("bodyLifetimeSeconds")] double BodyLifetimeSeconds,
    [property: JsonPropertyName("keepSafePocketOnDeath")] bool KeepSafePocketOnDeath);

/// <summary>The zones of a hit on a player's capsule.</summary>
internal sealed record PlayerHitZonesDocument(
    [property: JsonPropertyName("headTop")] double HeadTop,
    [property: JsonPropertyName("legsBottom")] double LegsBottom);

/// <summary>Turns <c>player-damage.json</c> into player damage rules, refusing values out of range.</summary>
internal static class PlayerDamageContent
{
    /// <summary>
    /// Checks the file: every number finite and zero or more, the head and legs shares from 0 to 1 and together at most 1.
    /// </summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The rules.</returns>
    public static PlayerDamageRules Rules(PlayerDamageDocument document, Func<string, AresContentException> invalid)
    {
        if (!ZeroOrMore(document.HealthFloor) || !ZeroOrMore(document.DamageMultiplier))
        {
            throw invalid("healthFloor and damageMultiplier must be finite and zero or more");
        }

        PlayerHitZonesDocument zones = document.HitZones ?? throw invalid("needs hitZones");
        if (zones.HeadTop is not (>= 0 and <= 1) || zones.LegsBottom is not (>= 0 and <= 1) || zones.HeadTop + zones.LegsBottom > 1)
        {
            throw invalid("hitZones: headTop and legsBottom must be from 0 to 1 and together at most 1");
        }

        return new PlayerDamageRules(document.Lethal, document.HealthFloor, document.DamageMultiplier, zones.HeadTop, zones.LegsBottom);
    }

    /// <summary>Checks the <c>downed</c> section: present, with finite immunity and body lifetime of zero or more.</summary>
    /// <param name="document">The file.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The downed settings.</returns>
    public static PlayerDownedSettings Downed(PlayerDamageDocument document, Func<string, AresContentException> invalid)
    {
        PlayerDownedDocument downed = document.Downed ?? throw invalid("needs downed");
        return ZeroOrMore(downed.ImmunitySeconds) && ZeroOrMore(downed.BodyLifetimeSeconds)
            ? new PlayerDownedSettings(downed.CarryExcessDamage, downed.ImmunitySeconds, downed.BodyLifetimeSeconds, downed.KeepSafePocketOnDeath)
            : throw invalid("downed: immunitySeconds and bodyLifetimeSeconds must be finite and zero or more");
    }

    private static bool ZeroOrMore(double value) => value >= 0 && double.IsFinite(value);
}
