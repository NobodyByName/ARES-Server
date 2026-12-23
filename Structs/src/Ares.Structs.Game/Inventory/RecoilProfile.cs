using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// How a weapon kicks (<c>URecoilProfileDataAsset</c>), in degrees: its first shots follow two curves, later ones swing to and
/// fro within a range.
/// </summary>
/// <param name="Yaw">The sideways recoil by how far the curve has got (<c>RecoilCurveYaw</c>).</param>
/// <param name="YawRange">The least and most sideways recoil of a later shot (<c>YawProceduralRange</c>).</param>
/// <param name="Pitch">The upward recoil by how far the curve has got (<c>RecoilCurvePitch</c>).</param>
/// <param name="PitchRange">The least and most upward recoil of a later shot (<c>PitchProceduralRange</c>).</param>
/// <param name="SwingSpeed">How fast later shots swing (<c>ProceduralSwingSpeed</c>).</param>
/// <param name="RecoverySeconds">Time the recoil takes to go away by itself; below 0 it does not (<c>RecoverySpeed</c>).</param>
/// <param name="RecoveryDelaySeconds">Wait after a shot before it does (<c>RecoveryDelay</c>).</param>
/// <param name="ZoomGainMultiplier">Ratio of the recoil of a shot while aiming (<c>AdsGainMultiplier</c>).</param>
/// <param name="LerpSpeed">Share of the way the shown recoil goes to the current one in a thirtieth of a second (<c>LerpSpeed</c>).</param>
/// <param name="Samples">Shots the curves take from their first to their last key (<c>SampleCount</c>).</param>
public sealed record RecoilProfile(
    IReadOnlyList<FloatCurveKey> Yaw,
    RecoilRange YawRange,
    IReadOnlyList<FloatCurveKey> Pitch,
    RecoilRange PitchRange,
    double SwingSpeed,
    double RecoverySeconds,
    double RecoveryDelaySeconds,
    double ZoomGainMultiplier,
    double LerpSpeed,
    int Samples)
{
    /// <summary>The struct defaults of <c>FRecoilProfile</c>: what an item without a profile has.</summary>
    public static RecoilProfile Default { get; } = new([], new RecoilRange(-0.5, 0.5), [], new RecoilRange(0, 0.1), 2, 0.5, 0, 0.5, 0.7, 10);
}

/// <summary>A range of recoil, in degrees.</summary>
/// <param name="Least">Its lower end.</param>
/// <param name="Most">Its upper end.</param>
public readonly record struct RecoilRange(double Least, double Most);
