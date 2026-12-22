using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>standing</c> of an ARC's file (see <see cref="ArcStandingProfile"/>).</summary>
internal sealed record ArcStandingDocument(
    [property: JsonPropertyName("bodyRadius")] double BodyRadius,
    [property: JsonPropertyName("mass")] double Mass,
    [property: JsonPropertyName("gunHeight")] double GunHeight,
    [property: JsonPropertyName("turnRates")] ArcTurnRatesDocument TurnRates,
    [property: JsonPropertyName("guard")] ArcGuardDocument Guard);

/// <summary>How fast a standing ARC turns its gun at each alertness, in degrees per second.</summary>
internal sealed record ArcTurnRatesDocument(
    [property: JsonPropertyName("idle")] double Idle,
    [property: JsonPropertyName("alert")] double Alert,
    [property: JsonPropertyName("combat")] double Combat);

/// <summary>How a standing ARC looks at its guard points.</summary>
internal sealed record ArcGuardDocument(
    [property: JsonPropertyName("angle")] double Angle,
    [property: JsonPropertyName("seconds")] double Seconds);

/// <summary>Turns the <c>standing</c> of an ARC's file into its standing profile.</summary>
internal static class ArcStandingContent
{
    /// <summary>Checks a standing ARC's block: sizes, mass, turn rates and angle positive, the rest zero or more.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its standing block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcStandingProfile Profile(string name, ArcStandingDocument row, Func<string, AresContentException> invalid)
    {
        ArcTurnRatesDocument rates = row.TurnRates ?? throw invalid($"{name} needs standing.turnRates");
        ArcGuardDocument guard = row.Guard ?? throw invalid($"{name} needs standing.guard");
        double[] positive = [row.BodyRadius, row.Mass, rates.Idle, rates.Alert, rates.Combat, guard.Angle];
        double[] zeroOrMore = [row.GunHeight, guard.Seconds];
        return positive.All(value => value > 0 && double.IsFinite(value)) && zeroOrMore.All(value => value >= 0 && double.IsFinite(value))
            ? new ArcStandingProfile(row.BodyRadius, row.Mass, row.GunHeight, rates.Idle, rates.Alert, rates.Combat, guard.Angle, guard.Seconds)
            : throw invalid($"{name} standing: bodyRadius, mass, turnRates and guard.angle must be positive, gunHeight and guard.seconds zero or more");
    }
}
