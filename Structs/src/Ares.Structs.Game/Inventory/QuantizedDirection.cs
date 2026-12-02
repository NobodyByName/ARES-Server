using System.Numerics;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A direction quantized for the network as struct <c>FQuantizedDirectionInt8</c> sends it: the pitch and yaw of the
/// direction's rotation, in degrees, mapped from [<see cref="MinRange"/>, <see cref="MaxRange"/>] onto
/// [-<see cref="Steps"/>, <see cref="Steps"/>] and rounded.
/// </summary>
public static class QuantizedDirection
{
    /// <summary>Lowest angle, in degrees.</summary>
    public const double MinRange = -180;

    /// <summary>Highest angle, in degrees.</summary>
    public const double MaxRange = 180;

    /// <summary>The quantized value of <see cref="MaxRange"/>.</summary>
    public const int Steps = 127;

    /// <summary>Quantizes a direction.</summary>
    /// <param name="direction">The direction (any length; zero gives zero angles).</param>
    /// <returns>Its quantized pitch and yaw.</returns>
    public static (sbyte Pitch, sbyte Yaw) Compress(Vector3 direction)
    {
        double horizontal = Math.Sqrt((direction.X * (double)direction.X) + (direction.Y * (double)direction.Y));
        double pitch = Math.Atan2(direction.Z, horizontal) * 180 / Math.PI;
        double yaw = Math.Atan2(direction.Y, direction.X) * 180 / Math.PI;
        return (Angle(pitch), Angle(yaw));
    }

    /// <summary>The direction a quantized pitch and yaw stand for.</summary>
    /// <param name="value">The quantized pitch and yaw.</param>
    /// <returns>The unit direction.</returns>
    public static Vector3 Decompress((sbyte Pitch, sbyte Yaw) value)
    {
        double pitch = Degrees(value.Pitch) * Math.PI / 180;
        double yaw = Degrees(value.Yaw) * Math.PI / 180;
        return new Vector3((float)(Math.Cos(pitch) * Math.Cos(yaw)), (float)(Math.Cos(pitch) * Math.Sin(yaw)), (float)Math.Sin(pitch));
    }

    // Maps an angle onto the quantized range, clamped, rounding halves up.
    private static sbyte Angle(double degrees)
    {
        double mapped = ((Math.Clamp(degrees, MinRange, MaxRange) - MinRange) / (MaxRange - MinRange) * 2 * Steps) - Steps;
        return (sbyte)Math.Floor(mapped + 0.5);
    }

    private static double Degrees(sbyte value) => MinRange + ((value + Steps) / (2.0 * Steps) * (MaxRange - MinRange));
}
