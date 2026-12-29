using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>The <c>maneuvers</c> of an ARC's walking block (see <see cref="ArcManeuverProfile"/>).</summary>
internal sealed record ArcManeuverDocument(
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("targetHeights")] IReadOnlyList<double> TargetHeights,
    [property: JsonPropertyName("unseenSeconds")] double UnseenSeconds,
    [property: JsonPropertyName("weights")] ArcPlaceWeightsDocument Weights,
    [property: JsonPropertyName("retreat")] ArcRetreatDocument? Retreat = null,
    [property: JsonPropertyName("pause")] ArcPauseDocument? Pause = null);

/// <summary>What makes a place to stand better than another (see <see cref="ArcPlaceWeights"/>).</summary>
internal sealed record ArcPlaceWeightsDocument(
    [property: JsonPropertyName("inSight")] double InSight,
    [property: JsonPropertyName("aside")] double Aside = 0,
    [property: JsonPropertyName("nearTarget")] double NearTarget = 0,
    [property: JsonPropertyName("nearSelf")] double NearSelf = 0);

/// <summary>How an ARC draws back from its target (see <see cref="ArcRetreatProfile"/>).</summary>
internal sealed record ArcRetreatDocument(
    [property: JsonPropertyName("within")] double Within,
    [property: JsonPropertyName("ahead")] double Ahead,
    [property: JsonPropertyName("minDistance")] double MinDistance,
    [property: JsonPropertyName("maxDistance")] double MaxDistance,
    [property: JsonPropertyName("restSeconds")] double RestSeconds);

/// <summary>How an ARC stands for a moment (see <see cref="ArcPauseProfile"/>).</summary>
internal sealed record ArcPauseDocument(
    [property: JsonPropertyName("within")] double Within,
    [property: JsonPropertyName("seconds")] double Seconds,
    [property: JsonPropertyName("restSeconds")] double RestSeconds);

/// <summary>Turns the <c>maneuvers</c> of an ARC's file into its profile.</summary>
internal static class ArcManeuverContent
{
    /// <summary>Checks how a walking ARC moves about near its target.</summary>
    /// <param name="name">The ARC's name.</param>
    /// <param name="row">Its maneuvers block.</param>
    /// <param name="stopDistance">How near to its target it stops, in centimetres.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcManeuverProfile Profile(string name, ArcManeuverDocument row, double stopDistance, Func<string, AresContentException> invalid)
    {
        ArcPlaceWeightsDocument weights = row.Weights;
        double[] zeroOrMore = [row.UnseenSeconds, weights.InSight, weights.Aside, weights.NearTarget, weights.NearSelf];
        if (!Ring(row.MinDistance, row.MaxDistance) || row.MaxDistance < stopDistance || !Array.TrueForAll(zeroOrMore, NotNegative))
        {
            throw invalid($"{name} walking.maneuvers: minDistance must be positive, maxDistance above it and at least stopDistance, and unseenSeconds and the weights zero or more");
        }

        if (row.TargetHeights is not { Count: > 0 } heights || !heights.All(NotNegative))
        {
            throw invalid($"{name} walking.maneuvers.targetHeights: needs one height or more, each zero or more");
        }

        if (row.Retreat is { } back && !(Positive(back.Within) && NotNegative(back.Ahead) && Ring(back.MinDistance, back.MaxDistance) && NotNegative(back.RestSeconds)))
        {
            throw invalid($"{name} walking.maneuvers.retreat: within and minDistance must be positive, maxDistance above minDistance, and ahead and restSeconds zero or more");
        }

        if (row.Pause is { } rest && !(Positive(rest.Within) && Positive(rest.Seconds) && NotNegative(rest.RestSeconds)))
        {
            throw invalid($"{name} walking.maneuvers.pause: within and seconds must be positive, and restSeconds zero or more");
        }

        return new ArcManeuverProfile(row.MinDistance, row.MaxDistance, heights, row.UnseenSeconds, new ArcPlaceWeights(weights.InSight, weights.Aside, weights.NearTarget, weights.NearSelf))
        {
            Retreat = row.Retreat is { } retreat ? new ArcRetreatProfile(retreat.Within, retreat.Ahead, retreat.MinDistance, retreat.MaxDistance, retreat.RestSeconds) : null,
            Pause = row.Pause is { } pause ? new ArcPauseProfile(pause.Within, pause.Seconds, pause.RestSeconds) : null,
        };
    }

    private static bool Ring(double least, double most) => least > 0 && least < most && double.IsFinite(most);

    private static bool Positive(double value) => value > 0 && double.IsFinite(value);

    private static bool NotNegative(double value) => value >= 0 && double.IsFinite(value);
}
