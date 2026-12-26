using System.Text.Json.Serialization;
using Ares.Common.Game.Enemies;

namespace Ares.Common.Game.Content;

/// <summary>How one ARC moves while engaged (see <see cref="ArcEngagementProfile"/>).</summary>
internal sealed record ArcEngagementDocument(
    [property: JsonPropertyName("noticeSeconds")] double NoticeSeconds,
    [property: JsonPropertyName("acceleration")] double Acceleration,
    [property: JsonPropertyName("jerk")] double Jerk,
    [property: JsonPropertyName("arrivalResponse")] double ArrivalResponse,
    [property: JsonPropertyName("hoverSpeed")] string HoverSpeed,
    [property: JsonPropertyName("transitHoverSpeed")] string TransitHoverSpeed,
    [property: JsonPropertyName("transitSpeed")] double TransitSpeed,
    [property: JsonPropertyName("transitDistance")] double TransitDistance,
    [property: JsonPropertyName("standOffDistance")] double StandOffDistance,
    [property: JsonPropertyName("standOffSpread")] double StandOffSpread,
    [property: JsonPropertyName("minHeight")] double MinHeight,
    [property: JsonPropertyName("maxHeight")] double MaxHeight,
    [property: JsonPropertyName("probeAngles")] IReadOnlyList<double> ProbeAngles,
    [property: JsonPropertyName("repositionSeconds")] double RepositionSeconds,
    [property: JsonPropertyName("repositionSpeed")] double RepositionSpeed,
    [property: JsonPropertyName("minStrafeSpeed")] double MinStrafeSpeed,
    [property: JsonPropertyName("maxStrafeSpeed")] double MaxStrafeSpeed,
    [property: JsonPropertyName("strafeSeconds")] double StrafeSeconds,
    [property: JsonPropertyName("dashDistance")] double DashDistance,
    [property: JsonPropertyName("minDashSpeed")] double MinDashSpeed,
    [property: JsonPropertyName("maxDashSpeed")] double MaxDashSpeed,
    [property: JsonPropertyName("maxClimbSpeed")] double MaxClimbSpeed,
    [property: JsonPropertyName("maxYawRate")] double MaxYawRate,
    [property: JsonPropertyName("yawAcceleration")] double YawAcceleration,
    [property: JsonPropertyName("yawRateResponse")] double YawRateResponse,
    [property: JsonPropertyName("clearance")] double Clearance,
    [property: JsonPropertyName("reactionSeconds")] double ReactionSeconds,
    [property: JsonPropertyName("lookAroundSeconds")] double LookAroundSeconds,
    [property: JsonPropertyName("lookAroundAngle")] double LookAroundAngle,
    [property: JsonPropertyName("vantageRadii")] IReadOnlyList<double> VantageRadii,
    [property: JsonPropertyName("vantageHeights")] IReadOnlyList<double> VantageHeights,
    [property: JsonPropertyName("vantageBearings")] int VantageBearings,
    [property: JsonPropertyName("vantageChecksPerStep")] int VantageChecksPerStep,
    [property: JsonPropertyName("vantageTravelWeight")] double VantageTravelWeight,
    [property: JsonPropertyName("vantageHeightWeight")] double VantageHeightWeight,
    [property: JsonPropertyName("vantageTurnWeight")] double VantageTurnWeight,
    [property: JsonPropertyName("stimulusLookSeconds")] double StimulusLookSeconds,
    [property: JsonPropertyName("searchRadius")] double SearchRadius,
    [property: JsonPropertyName("searchProbes")] int SearchProbes,
    [property: JsonPropertyName("searchSightRange")] double SearchSightRange,
    [property: JsonPropertyName("searchDwellSeconds")] double SearchDwellSeconds,
    [property: JsonPropertyName("pursuitLeadSeconds")] double PursuitLeadSeconds,
    [property: JsonPropertyName("leashDistance")] double LeashDistance,
    [property: JsonPropertyName("returnDistance")] double ReturnDistance,
    [property: JsonPropertyName("sightClearness")] double SightClearness,
    [property: JsonPropertyName("stopToShoot")] bool StopToShoot,
    [property: JsonPropertyName("shotMoveAngle")] double ShotMoveAngle,
    [property: JsonPropertyName("moveInCoolDown")] bool MoveInCoolDown = false);

/// <summary>Checks an ARC's engaged movement.</summary>
internal static class ArcEngagementContent
{
    // Most bearings and spots its searches may try, so that a search stays within its budget.
    private const int MaxBearings = 72;
    private const int MaxProbes = 64;

    /// <summary>Checks the values: ranges ordered, speeds named after the ARC's controller speeds.</summary>
    /// <param name="name">The ARC's name in the file.</param>
    /// <param name="row">Its engagement block.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The profile.</returns>
    public static ArcEngagementProfile Profile(string name, ArcEngagementDocument row, Func<string, AresContentException> invalid)
    {
        string where = $"{name} engagement";
        int hover = ArcContent.SpeedIndex(row.HoverSpeed);
        int transit = ArcContent.SpeedIndex(row.TransitHoverSpeed);
        if (hover < 0 || transit < 0)
        {
            throw invalid($"{where}: hoverSpeed and transitHoverSpeed must name speeds ({ArcContent.SpeedNameList})");
        }

        double[] positive = [row.Acceleration, row.Jerk, row.ArrivalResponse, row.TransitSpeed, row.TransitDistance, row.StandOffDistance, row.RepositionSeconds,
            row.RepositionSpeed, row.MaxStrafeSpeed, row.StrafeSeconds, row.DashDistance, row.MaxDashSpeed, row.MaxClimbSpeed, row.MaxYawRate, row.YawAcceleration,
            row.YawRateResponse, row.LookAroundSeconds, row.SearchRadius, row.SearchSightRange, row.LeashDistance, row.ReturnDistance];
        double[] zeroOrMore = [row.NoticeSeconds, row.StandOffSpread, row.MinHeight, row.MinStrafeSpeed, row.MinDashSpeed, row.Clearance, row.ReactionSeconds,
            row.LookAroundAngle, row.VantageTravelWeight, row.VantageHeightWeight, row.VantageTurnWeight, row.StimulusLookSeconds, row.SearchDwellSeconds,
            row.PursuitLeadSeconds];
        if (positive.Any(value => value <= 0 || !double.IsFinite(value)) || zeroOrMore.Any(value => value < 0 || !double.IsFinite(value))
            || row.MaxHeight < row.MinHeight || !double.IsFinite(row.MaxHeight) || row.MaxStrafeSpeed < row.MinStrafeSpeed || row.MaxDashSpeed < row.MinDashSpeed
            || row.StandOffSpread >= row.StandOffDistance || row.LookAroundAngle > 180 || row.SightClearness is not (>= 0 and <= 1)
            || row.TransitSpeed < row.RepositionSpeed)
        {
            throw invalid($"{where}: speeds, distances, rates and times must be positive (noticeSeconds, standOffSpread, minHeight, minStrafeSpeed, minDashSpeed, "
                + "clearance, reactionSeconds, lookAroundAngle, the vantage weights, stimulusLookSeconds, searchDwellSeconds and pursuitLeadSeconds zero or more), each max at least its "
                + "min, transitSpeed at least repositionSpeed, standOffSpread below standOffDistance, lookAroundAngle at most 180 and sightClearness from 0 to 1");
        }

        if (row.ShotMoveAngle is not (>= 0 and <= 180))
        {
            throw invalid($"{where}: shotMoveAngle must be from 0 to 180");
        }

        if (row.ProbeAngles.Count == 0 || row.ProbeAngles.Any(angle => !double.IsFinite(angle)))
        {
            throw invalid($"{where} needs at least one finite probe angle");
        }

        if (row.VantageRadii.Count == 0 || row.VantageRadii.Any(radius => radius <= 0 || !double.IsFinite(radius)) || row.VantageHeights.Count == 0
            || row.VantageHeights.Any(height => !double.IsFinite(height)) || row.VantageBearings is < 4 or > MaxBearings || row.VantageChecksPerStep < 1
            || row.SearchProbes is < 1 or > MaxProbes)
        {
            throw invalid($"{where}: vantageRadii must be positive and vantageHeights finite (at least one of each), vantageBearings from 4 to {MaxBearings}, "
                + $"vantageChecksPerStep at least 1 and searchProbes from 1 to {MaxProbes}");
        }

        return new ArcEngagementProfile(row.NoticeSeconds, row.Acceleration, row.Jerk, row.ArrivalResponse, hover, transit, row.TransitSpeed, row.TransitDistance,
            row.StandOffDistance, row.StandOffSpread, row.MinHeight, row.MaxHeight, [.. row.ProbeAngles], row.RepositionSeconds, row.RepositionSpeed, row.MinStrafeSpeed,
            row.MaxStrafeSpeed, row.StrafeSeconds, row.DashDistance, row.MinDashSpeed, row.MaxDashSpeed, row.MaxClimbSpeed, row.MaxYawRate, row.YawAcceleration,
            row.YawRateResponse, row.Clearance, row.ReactionSeconds, row.LookAroundSeconds, row.LookAroundAngle, [.. row.VantageRadii], [.. row.VantageHeights],
            row.VantageBearings, row.VantageChecksPerStep, row.VantageTravelWeight, row.VantageHeightWeight, row.VantageTurnWeight, row.StimulusLookSeconds,
            row.SearchRadius, row.SearchProbes, row.SearchSightRange, row.SearchDwellSeconds, row.PursuitLeadSeconds, row.LeashDistance, row.ReturnDistance,
            row.SightClearness, row.StopToShoot, row.ShotMoveAngle)
        {
            MovesInCoolDown = row.MoveInCoolDown,
        };
    }
}
