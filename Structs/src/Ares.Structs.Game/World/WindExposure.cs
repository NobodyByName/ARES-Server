using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.World;

/// <summary>
/// The wind storm of a round (<c>ATurbulence</c>): it blows in one direction for the whole raid, in turns strong and weak.
/// While it is strong it pushes the characters outdoors and drains their shields.
/// </summary>
/// <param name="Intensity">Its intensity, from 0 to 1, over a time that starts again after the last key.</param>
/// <param name="ShieldDrain">Shield health a character outdoors loses at each step while the wind is strong; 0 for none.</param>
/// <param name="ShieldDrainSeconds">Seconds between two steps.</param>
public sealed record WindExposure(IReadOnlyList<FloatCurveKey> Intensity, double ShieldDrain = 0.1, double ShieldDrainSeconds = 1)
{
    /// <summary>Intensity above which the wind is strong (<c>UTurbulenceTweakable.LowWindThreshold</c>).</summary>
    public const double StrongAbove = 0.5;

    /// <summary>Seconds after which the intensity starts again.</summary>
    public double Length => Intensity.Count == 0 ? 0 : Intensity[^1].Time;
}

/// <summary>The actor that brings the wind storm to a round, and its members, by script member name.</summary>
public static class WindExposureMembers
{
    /// <summary>Script path of the actor (<c>ATurbulence</c>), which the Blueprint of the map condition derives from.</summary>
    public const string ActorClass = "/Script/Angelscript.Turbulence";

    /// <summary><c>NormalizedIntensityCurve</c>.</summary>
    public const string Intensity = "NormalizedIntensityCurve";

    /// <summary><c>CurvePlaySpeed</c>: how fast the intensity runs, 1 by default.</summary>
    public const string IntensitySpeed = "CurvePlaySpeed";

    /// <summary><c>CurveTimeOffset</c>: how far into the intensity the raid's time starts, 0 by default.</summary>
    public const string IntensityOffset = "CurveTimeOffset";

    /// <summary><c>bShieldDrain</c>: whether the strong wind drains shields.</summary>
    public const string DrainsShields = "bShieldDrain";

    /// <summary><c>ShieldDrainPeriod</c>.</summary>
    public const string ShieldDrainPeriod = "ShieldDrainPeriod";

    /// <summary><c>ShieldDrainMagnitude</c>.</summary>
    public const string ShieldDrainMagnitude = "ShieldDrainMagnitude";
}
