using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>Whether players touch the boxes of a map (<see cref="TriggerBox"/>).</summary>
internal static class TriggerBoxTouch
{
    // Halvings of the search for a body's point nearest to a box: well under a millimetre.
    private const int SearchSteps = 24;

    /// <param name="box">The box.</param>
    extension(TriggerBox box)
    {
        /// <summary>Whether an upright body touches a box with any part of it.</summary>
        /// <param name="feet">World location of the body's feet, in centimetres.</param>
        /// <param name="body">The body's capsule; without a size only the feet count.</param>
        /// <returns>Whether it does.</returns>
        public bool Touches(Vector3D feet, PlayerStartCapsule body)
        {
            // The capsule is every point within its radius of an upright segment. The distance from the box to a point of the
            // segment has a single minimum along it.
            double low = feet.Z + body.Radius;
            double high = Math.Max(low, feet.Z + (2 * body.HalfHeight) - body.Radius);
            double reach = body.Radius * body.Radius;
            double farthest = ((high - low) / 2) + body.Radius;
            if (box.DistanceSquared(feet with { Z = (low + high) / 2 }) > farthest * farthest)
            {
                return false;
            }

            for (int step = 0; step < SearchSteps && high > low; step++)
            {
                double third = (high - low) / 3;
                if (box.DistanceSquared(feet with { Z = low + third }) <= box.DistanceSquared(feet with { Z = high - third }))
                {
                    high -= third;
                }
                else
                {
                    low += third;
                }
            }

            return box.DistanceSquared(feet with { Z = (low + high) / 2 }) <= reach;
        }

        /// <summary>Whether a ball touches a box.</summary>
        /// <param name="centre">World location of the ball's centre, in centimetres.</param>
        /// <param name="radius">Its radius.</param>
        /// <returns>Whether it does.</returns>
        public bool Touches(Vector3D centre, double radius) => box.DistanceSquared(centre) <= radius * radius;

        private double DistanceSquared(Vector3D location)
        {
            Vector3D offset = new(location.X - box.Center.X, location.Y - box.Center.Y, location.Z - box.Center.Z);
            double x = Math.Max(0, Math.Abs(Dot(offset, box.Rotation.Rotate(new Vector3D(1, 0, 0)))) - box.HalfExtent.X);
            double y = Math.Max(0, Math.Abs(Dot(offset, box.Rotation.Rotate(new Vector3D(0, 1, 0)))) - box.HalfExtent.Y);
            double z = Math.Max(0, Math.Abs(Dot(offset, box.Rotation.Rotate(new Vector3D(0, 0, 1)))) - box.HalfExtent.Z);
            return (x * x) + (y * y) + (z * z);
        }
    }

    private static double Dot(Vector3D a, Vector3D b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
}
