using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Navigation;

/// <summary>
/// A path through free air: a polyline from start to goal whose corners are rounded into arcs, measured by distance
/// along it. Immutable.
/// </summary>
public sealed class AirPath
{
    private readonly Double3[] _points;
    private readonly double[] _distances;

    internal AirPath(IReadOnlyList<Double3> points)
    {
        ArgumentOutOfRangeException.ThrowIfZero(points.Count);
        _points = [.. points];
        _distances = new double[_points.Length];
        for (int index = 1; index < _points.Length; index++)
        {
            _distances[index] = _distances[index - 1] + (_points[index] - _points[index - 1]).Length();
        }
    }

    /// <summary>The polyline's points, from start to goal.</summary>
    public IReadOnlyList<Vector3D> Points => [.. _points.Select(point => point.ToVector3D())];

    /// <summary>Length of the path, in centimetres.</summary>
    public double Length => _distances[^1];

    internal Double3 At(double distance)
    {
        if (distance <= 0 || _points.Length == 1)
        {
            return _points[0];
        }

        if (distance >= Length)
        {
            return _points[^1];
        }

        int index = Array.BinarySearch(_distances, distance);
        if (index >= 0)
        {
            return _points[index];
        }

        int next = ~index;
        double span = _distances[next] - _distances[next - 1];
        double share = span > 0 ? (distance - _distances[next - 1]) / span : 0;
        return _points[next - 1] + ((_points[next] - _points[next - 1]) * share);
    }

    /// <summary>The distance along the path of the path point nearest a point.</summary>
    internal double Project(Double3 point)
    {
        double best = 0;
        double bestSquared = double.PositiveInfinity;
        for (int index = 1; index < _points.Length; index++)
        {
            Double3 start = _points[index - 1];
            Double3 way = _points[index] - start;
            double lengthSquared = way.LengthSquared();
            double share = lengthSquared > 0 ? Math.Clamp(Double3.Dot(point - start, way) / lengthSquared, 0, 1) : 0;
            double squared = (start + (way * share) - point).LengthSquared();
            if (squared < bestSquared)
            {
                (best, bestSquared) = (_distances[index - 1] + (share * Math.Sqrt(lengthSquared)), squared);
            }
        }

        return _points.Length == 1 ? 0 : best;
    }
}
