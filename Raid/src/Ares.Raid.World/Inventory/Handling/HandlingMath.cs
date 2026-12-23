using Ares.Structs.Core.Assets;

namespace Ares.Raid.World.Inventory.Handling;

/// <summary>Calculations the spread and the recoil share.</summary>
internal static class HandlingMath
{
    /// <summary>
    /// What is left of something that goes away over <paramref name="duration"/>, slowly at both ends: 1 at first, 0 from
    /// its end on (<c>CubicEaseInOut</c> from 1 to 0).
    /// </summary>
    public static double Left(double time, double duration)
    {
        if (duration <= 0)
        {
            return 0;
        }

        double half = Math.Clamp(time, 0, duration) / (duration / 2);
        double rest = half - 2;
        return half < 1 ? 1 - (half * half * half / 2) : -rest * rest * rest / 2;
    }

    /// <summary>The value a share of the way from one to another.</summary>
    public static double Lerp(double from, double to, double share) => from + ((to - from) * share);

    /// <summary>The time of a curve's first key; 0 without keys.</summary>
    public static double First(IReadOnlyList<FloatCurveKey> curve) => curve.Count == 0 ? 0 : curve[0].Time;

    /// <summary>The time of a curve's last key; 0 without keys.</summary>
    public static double Last(IReadOnlyList<FloatCurveKey> curve) => curve.Count == 0 ? 0 : curve[^1].Time;
}
