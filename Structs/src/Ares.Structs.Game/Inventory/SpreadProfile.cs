using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Movement;

namespace Ares.Structs.Game.Inventory;

/// <summary>What a character does as its spread sees it (<c>EDispersionState</c>).</summary>
public enum SpreadState
{
    /// <summary>Crouching, standing still.</summary>
    Crouching = 0,

    /// <summary>Moving while crouched.</summary>
    CrouchMoving = 1,

    /// <summary>Standing still.</summary>
    Standing = 2,

    /// <summary>Walking or running, or sliding.</summary>
    StandMoving = 3,

    /// <summary>Sprinting.</summary>
    Sprinting = 4,

    /// <summary>In the air.</summary>
    Falling = 5,

    /// <summary>Anything else, for example on a ladder.</summary>
    Uncontrollable = 6,
}

/// <summary>How a weapon's spread in a state goes with the spread every weapon has in it (<c>EDispersionModifierMode</c>).</summary>
public enum SpreadModifierMode
{
    /// <summary>It multiplies it.</summary>
    Multiply = 0,

    /// <summary>It is added to it.</summary>
    Add = 1,

    /// <summary>It replaces it.</summary>
    Override = 2,
}

/// <summary>The spread of one state of a profile (<c>FDispersionBaseMode</c>).</summary>
/// <param name="Amount">The spread at rest in the state (<c>Dispersion</c>), by <paramref name="ModifierMode"/>.</param>
/// <param name="ModifierMode">How it goes with the shared profile's (<c>ModifierMode</c>).</param>
/// <param name="FireMultiplier">Ratio of the spread shots add (<c>FireDispersionMultiplier</c>).</param>
/// <param name="OverridesRecovery">Whether <paramref name="RecoverySeconds"/> replaces the profile's (<c>bOverrideRecoverySpeed</c>).</param>
/// <param name="RecoverySeconds">Time the spread of shots takes to go away (<c>RecoverySpeed</c>).</param>
/// <param name="OverridesZoom">Whether the aim's values below replace the profile's (<c>bOverrideZoomDispersion</c>).</param>
/// <param name="ZoomScale">Ratio of the spread at rest while aiming (<c>ZoomDispersionScale</c>).</param>
/// <param name="ZoomDuration">Time the spread takes to settle once the character aims, in seconds (<c>ZoomDuration</c>).</param>
/// <param name="ZoomRecoveryMultiplier">Ratio of the recovery time while aiming (<c>ZoomRecoveryMultiplier</c>).</param>
/// <param name="ZoomFireMultiplier">Ratio of the spread shots add while aiming (<c>ZoomFireDispersionMultiplier</c>).</param>
public sealed record SpreadMode(
    double Amount,
    SpreadModifierMode ModifierMode,
    double FireMultiplier,
    bool OverridesRecovery,
    double RecoverySeconds,
    bool OverridesZoom,
    double ZoomScale,
    double ZoomDuration,
    double ZoomRecoveryMultiplier,
    double ZoomFireMultiplier)
{
    /// <summary>The struct defaults of <c>FDispersionBaseMode</c>.</summary>
    public static SpreadMode Default { get; } = new(1, SpreadModifierMode.Multiply, 1, false, 1, false, 1, 1, 1, 1);
}

/// <summary>
/// How far a weapon's shots stray (<c>UDispersionStateDataAsset</c>), in the units its aim component reads: at rest by what
/// the character does, more with its speed and with each shot, and less while it aims.
/// </summary>
/// <param name="Modes">The spread of each <see cref="SpreadState"/>, by its number.</param>
/// <param name="FireGain">What a shot adds, by how far the pattern has got (<c>FireDispersionGainPattern</c>).</param>
/// <param name="FireGainSamples">Shots the pattern takes from its first to its last key (<c>SampleCount</c>).</param>
/// <param name="FireMaximum">The most shots add together (<c>FireDispersionMax</c>).</param>
/// <param name="Maximum">The largest spread (<c>MaxDispersion</c>).</param>
/// <param name="Minimum">The smallest spread (<c>MinDispersion</c>).</param>
/// <param name="RecoverySeconds">Time the spread of shots takes to go away (<c>RecoverySpeed</c>).</param>
/// <param name="LinearRecovery">Whether it goes away evenly rather than slowly at both ends (<c>bLinearRecovery</c>).</param>
/// <param name="ZoomScale">Ratio of the spread at rest while aiming (<c>ZoomDispersionScale</c>).</param>
/// <param name="ZoomDuration">How fast the spread settles once the character aims (<c>ZoomDuration</c>): a ratio of the time.</param>
/// <param name="ZoomRecoveryMultiplier">Ratio of the recovery time while aiming (<c>ZoomRecoveryMultiplier</c>).</param>
/// <param name="VelocityMaximum">The most spread moving adds (<c>VelocityDispersionMax</c>).</param>
/// <param name="Velocity">The spread moving at <see cref="SpreadParameters.FullSpeed"/> adds (<c>VelocityDispersion</c>).</param>
/// <param name="VelocityRecovery">What it loses per second (<c>VelocityDispersionRecovery</c>).</param>
/// <param name="PopMaximum">What a shot adds for a moment (<c>DispersionPopMax</c>).</param>
/// <param name="PopSeconds">How long that takes to go away (<c>PopRecoverySpeed</c>).</param>
public sealed record SpreadProfile(
    IReadOnlyList<SpreadMode> Modes,
    IReadOnlyList<FloatCurveKey> FireGain,
    int FireGainSamples,
    double FireMaximum,
    double Maximum,
    double Minimum,
    double RecoverySeconds,
    bool LinearRecovery,
    double ZoomScale,
    double ZoomDuration,
    double ZoomRecoveryMultiplier,
    double VelocityMaximum,
    double Velocity,
    double VelocityRecovery,
    double PopMaximum,
    double PopSeconds)
{
    /// <summary>The struct defaults of <c>FDispersionBaseStateSettings</c>.</summary>
    public static SpreadProfile Default { get; } = new([.. Enumerable.Repeat(SpreadMode.Default, Enum.GetValues<SpreadState>().Length)], [], 1, 5, 20, 0, 1, false,
        0.3, 1, 1, 2.5, 2, 2, 2, 0.3);
}

/// <summary>
/// How the spread goes from one state to the next (<c>UDispersionBlendCurvesDataAsset</c>): each curve gives the share of the
/// way, by the seconds since the change.
/// </summary>
/// <param name="Crouching">Into crouching.</param>
/// <param name="Standing">Into standing still.</param>
/// <param name="Moving">Into moving, standing or crouched.</param>
/// <param name="Sprinting">Into sprinting.</param>
/// <param name="Falling">Into the air.</param>
/// <param name="Uncontrollable">Into anything else.</param>
/// <param name="Zoom">Into and out of the aim.</param>
public sealed record SpreadCurves(
    IReadOnlyList<FloatCurveKey> Crouching,
    IReadOnlyList<FloatCurveKey> Standing,
    IReadOnlyList<FloatCurveKey> Moving,
    IReadOnlyList<FloatCurveKey> Sprinting,
    IReadOnlyList<FloatCurveKey> Falling,
    IReadOnlyList<FloatCurveKey> Uncontrollable,
    IReadOnlyList<WeightedCurveKey> Zoom);

/// <summary>What the spread of every item shares.</summary>
/// <param name="Shared">The profile a weapon's own goes on top of, and the whole profile of any other item (<c>DispersionBase</c>).</param>
/// <param name="Curves">How the spread goes from one state to the next (<c>DispersionBlendCurves</c>).</param>
public sealed record SpreadSettings(SpreadProfile Shared, SpreadCurves Curves);

/// <summary>Values of the spread the client's script sets itself (<c>FPendulumDispersion</c>).</summary>
public static class SpreadParameters
{
    /// <summary>Speed below which moving adds no spread, in cm/s.</summary>
    public const double LeastSpeed = 110;

    /// <summary>Speed at which moving adds the whole <see cref="SpreadProfile.Velocity"/>, in cm/s; faster adds more.</summary>
    public const double FullSpeed = 300;

    /// <summary>Bits a simulation time loses in a spread timestamp.</summary>
    public const int TimestampShift = 3;
}
