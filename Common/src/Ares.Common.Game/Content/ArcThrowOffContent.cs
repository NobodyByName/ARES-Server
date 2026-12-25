using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Content;

/// <summary>The <c>throwOff</c> of an ARC's file (see <see cref="ArcThrowOffProfile"/>).</summary>
internal sealed record ArcThrowOffDocument(
    [property: JsonPropertyName("onTopSeconds")] double OnTopSeconds,
    [property: JsonPropertyName("forgetSeconds")] double ForgetSeconds,
    [property: JsonPropertyName("windUpSeconds")] double WindUpSeconds,
    [property: JsonPropertyName("windDownSeconds")] double WindDownSeconds,
    [property: JsonPropertyName("reach")] double Reach,
    [property: JsonPropertyName("push")] string? Push = null,
    [property: JsonPropertyName("shake")] ArcHeadShakeDocument? Shake = null,
    [property: JsonPropertyName("onTopDamage")] double? OnTopDamage = null,
    [property: JsonPropertyName("combatOnly")] bool CombatOnly = false,
    [property: JsonPropertyName("waitsForGun")] bool WaitsForGun = false);

/// <summary>The <c>shake</c> of an ARC's <c>throwOff</c> (see <see cref="ArcHeadShake"/>).</summary>
internal sealed record ArcHeadShakeDocument(
    [property: JsonPropertyName("delaySeconds")] double DelaySeconds,
    [property: JsonPropertyName("seconds")] double Seconds,
    [property: JsonPropertyName("degrees")] double Degrees,
    [property: JsonPropertyName("throwSpeed")] double ThrowSpeed,
    [property: JsonPropertyName("throwRise")] double ThrowRise);

/// <summary>Turns the <c>throwOff</c> of an ARC's file into its profile.</summary>
internal static class ArcThrowOffContent
{
    /// <summary>Checks when an ARC throws players off, and how.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="row">Its block.</param>
    /// <param name="walking">How it walks, or null for an ARC that does not.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcThrowOffProfile Profile(ArcClass arc, ArcThrowOffDocument row, ArcWalkingDocument? walking, Func<string, AresContentException> invalid)
    {
        if (arc.ThrowOff is null)
        {
            throw invalid($"{arc.Name} has throwOff, but it throws no one off");
        }

        double[] positive = [row.OnTopSeconds, row.Reach, row.OnTopDamage ?? 1];
        double[] zeroOrMore = [row.ForgetSeconds, row.WindUpSeconds, row.WindDownSeconds];
        if (!positive.All(value => value > 0 && double.IsFinite(value)) || !zeroOrMore.All(value => value >= 0 && double.IsFinite(value)))
        {
            throw invalid($"{arc.Name} throwOff: onTopSeconds, onTopDamage and reach must be positive, and forgetSeconds, windUpSeconds and windDownSeconds zero or more");
        }

        if (row.Push is null == row.Shake is null)
        {
            throw invalid($"{arc.Name} throwOff: needs either push or shake");
        }

        ForceMagnitude push = row.Push is null ? ForceMagnitude.None
            : ArcContent.ForceClass(row.Push) is { } level and not ForceMagnitude.None ? level
            : throw invalid($"{arc.Name} throwOff: push {row.Push} is not verySmall, small, medium, heavy or veryHeavy");
        return new ArcThrowOffProfile(row.OnTopSeconds, row.OnTopDamage, row.ForgetSeconds, row.CombatOnly, row.WaitsForGun, row.WindUpSeconds, row.WindDownSeconds, row.Reach,
            push, row.Shake is { } shake ? Shake(arc, shake, walking, invalid) : null);
    }

    private static ArcHeadShake Shake(ArcClass arc, ArcHeadShakeDocument row, ArcWalkingDocument? walking, Func<string, AresContentException> invalid)
    {
        bool turnsHead = arc.HeadPartId is not null && walking?.Head is not null;
        if (!turnsHead)
        {
            throw invalid($"{arc.Name} throwOff: has shake, but no head that turns");
        }

        if (Math.Sqrt((row.ThrowSpeed * row.ThrowSpeed) + (row.ThrowRise * row.ThrowRise)) > KnockbackParameters.CustomSpeedMaximum)
        {
            throw invalid($"{arc.Name} throwOff shake: throwSpeed and throwRise together must not be faster than {KnockbackParameters.CustomSpeedMaximum}");
        }

        double[] zeroOrMore = [row.DelaySeconds, row.ThrowRise];
        return row is { Seconds: > 0, Degrees: > 0 and <= 90, ThrowSpeed: > 0 } && double.IsFinite(row.Seconds) && double.IsFinite(row.ThrowSpeed)
            && zeroOrMore.All(value => value >= 0 && double.IsFinite(value))
                ? new ArcHeadShake(row.DelaySeconds, row.Seconds, row.Degrees, row.ThrowSpeed, row.ThrowRise)
                : throw invalid($"{arc.Name} throwOff shake: seconds and throwSpeed must be positive, delaySeconds and throwRise zero or more, and degrees above 0 and at most 90");
    }
}
