using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Game.Content;

/// <summary>The <c>throwOff</c> of an ARC's file (see <see cref="ArcThrowOffProfile"/>).</summary>
internal sealed record ArcThrowOffDocument(
    [property: JsonPropertyName("onTopSeconds")] double OnTopSeconds,
    [property: JsonPropertyName("forgetSeconds")] double ForgetSeconds,
    [property: JsonPropertyName("windUpSeconds")] double WindUpSeconds,
    [property: JsonPropertyName("windDownSeconds")] double WindDownSeconds,
    [property: JsonPropertyName("reach")] double Reach,
    [property: JsonPropertyName("push")] string Push,
    [property: JsonPropertyName("onTopDamage")] double? OnTopDamage = null,
    [property: JsonPropertyName("combatOnly")] bool CombatOnly = false);

/// <summary>Turns the <c>throwOff</c> of an ARC's file into its profile.</summary>
internal static class ArcThrowOffContent
{
    /// <summary>Checks when an ARC throws players off, and how.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="row">Its block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcThrowOffProfile Profile(ArcClass arc, ArcThrowOffDocument row, Func<string, AresContentException> invalid)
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

        return ArcContent.ForceClass(row.Push) is { } push and not ForceMagnitude.None
            ? new ArcThrowOffProfile(row.OnTopSeconds, row.OnTopDamage, row.ForgetSeconds, row.CombatOnly, row.WindUpSeconds, row.WindDownSeconds, row.Reach, push)
            : throw invalid($"{arc.Name} throwOff: push {row.Push} is not verySmall, small, medium, heavy or veryHeavy");
    }
}
