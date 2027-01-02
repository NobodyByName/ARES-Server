using Ares.Common.GameData;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>How uneven the ground is that an ARC sees.</summary>
internal static class ArcUnevenness
{
    // A plane fits any three points.
    private const int LeastPoints = 4;

    /// <summary>
    /// How far the points around an ARC are off the plane that fits them best, on average. Neither a slope nor how the ARC leans counts, and
    /// that matters: what it sees is turned with its body.
    /// </summary>
    /// <param name="points">What it sees, as its networks read it: point after point, its place first.</param>
    /// <param name="scale">The distance that counts as one in it, in centimetres.</param>
    /// <param name="reach">How far around its middle a point counts, in centimetres.</param>
    /// <returns>The distance in centimetres, straight up from the plane; 0 when it sees too little.</returns>
    public static double Of(ReadOnlySpan<float> points, double scale, double reach)
    {
        int count = 0;
        Double3 middle = default;
        for (int at = 0; at < points.Length; at += ArcTrainedWalk.PointValues)
        {
            if (Counts(points[at..], scale, reach) is not { } place)
            {
                continue;
            }

            count++;
            middle += place;
        }

        if (count < LeastPoints)
        {
            return 0;
        }

        middle *= 1.0 / count;
        (double xx, double xy, double yy, double xz, double yz, double zz) = (1, 0, 1, 0, 0, 0);
        for (int at = 0; at < points.Length; at += ArcTrainedWalk.PointValues)
        {
            if (Counts(points[at..], scale, reach) is not { } place)
            {
                continue;
            }

            Double3 off = place - middle;
            (xx, xy, yy) = (xx + (off.X * off.X), xy + (off.X * off.Y), yy + (off.Y * off.Y));
            (xz, yz, zz) = (xz + (off.X * off.Z), yz + (off.Y * off.Z), zz + (off.Z * off.Z));
        }

        // The slopes of that plane. A little is added to xx and yy, so that points in one line have one too.
        double all = (xx * yy) - (xy * xy);
        double alongX = ((xz * yy) - (yz * xy)) / all;
        double alongY = ((yz * xx) - (xz * xy)) / all;
        return Math.Sqrt(Math.Max(0, zz - (alongX * xz) - (alongY * yz)) / count);
    }

    // A point it didn't see yet is all zeros.
    private static Double3? Counts(ReadOnlySpan<float> point, double scale, double reach)
    {
        Double3 place = new Double3(point[0], point[1], point[2]) * scale;
        return place.Z != 0 && (place.X * place.X) + (place.Y * place.Y) < reach * reach ? place : null;
    }
}
