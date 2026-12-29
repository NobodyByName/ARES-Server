using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Raid.World.Collision;

/// <content>
/// The placed bodies that come and go. A placement index beyond the map's own placements is one of the raid's arrivals.
/// </content>
public sealed partial class CollisionWorld
{
    // What comes down during the raid, or null in a raid without any.
    private readonly ArrivalCollision? _arrivals;

    /// <summary>
    /// The placed bodies that went away since the last call: parts of doors that moved, and what left the raid. What rested on
    /// them has to fall. Call it every tick: what came down since then is in the way from this call on.
    /// </summary>
    /// <returns>Their placements, as <see cref="Touches"/> takes them; empty when nothing went away.</returns>
    public IReadOnlyList<int> TakeGone()
    {
        IReadOnlyList<int> parts = Doors?.TakeGone() ?? [];
        IReadOnlyList<int> left = _arrivals?.Advance() ?? [];
        return left.Count == 0 ? parts : [.. parts, .. left.Select(placement => Map.Placements.Length + placement)];
    }

    /// <summary>
    /// Sweeps a sphere against the standing arrivals alone (such as landed extractors and probes), returning the first surface
    /// it touches on the given channel, or null when no arrival stands there or none blocks the move.
    /// </summary>
    /// <param name="start">World centre of the sphere at the start, in centimetres.</param>
    /// <param name="end">World centre of the sphere at the end.</param>
    /// <param name="radius">Sphere radius, in centimetres.</param>
    /// <param name="channel">The channel it moves on.</param>
    /// <param name="complexity">What it hits of each body.</param>
    /// <returns>The first surface of a standing arrival it touches, or null.</returns>
    public CollisionHit? SweepArrivals(Vector3D start, Vector3D end, double radius, CollisionChannel channel, CollisionComplexity complexity = CollisionComplexity.Simple)
    {
        if (_arrivals is null)
        {
            return null;
        }

        Double3 from = FinitePosition(start, nameof(start));
        Double3 motion = FinitePosition(end, nameof(end)) - from;
        if (motion.Length() == 0)
        {
            return null;
        }

        PlacementFlags mask = CollisionChannelMask.Of(channel);
        SweepTest test = new(from, CapsuleAxis(Quaternion.Identity, radius, radius), radius, motion, false);
        int baseIndex = Map.Placements.Length;
        for (int index = 0; index < _arrivals.Placed.Placements.Length; index++)
        {
            if (!_arrivals.Stands(index))
            {
                continue;
            }

            ref readonly BodyPlacement placement = ref _arrivals.Placed.Placements.ItemRef(index);
            if ((placement.Flags & mask) == 0)
            {
                continue;
            }

            test.Enter(CollisionHitKind.Placement, baseIndex + index, Double3.From(placement.Translation), placement.Rotation);
            _ = TestPlacement(baseIndex + index, complexity, ref test);
        }

        return test.Found ? Hit(test, motion) : null;
    }

    private ref readonly BodyPlacement PlacementAt(int index)
    {
        ImmutableArray<BodyPlacement> own = Map.Placements;
        return ref index < own.Length ? ref own.ItemRef(index) : ref _arrivals!.Placed.Placements.ItemRef(index - own.Length);
    }

    private CollisionBody BodyAt(int index) => (index < Map.Placements.Length ? Map : _arrivals!.Placed).Bodies[PlacementAt(index).BodyIndex];

    private WorldBox BoundsAt(int index)
    {
        ref readonly BodyPlacement placement = ref PlacementAt(index);
        return new WorldBox(Double3.From(placement.WorldMinimum), Double3.From(placement.WorldMaximum));
    }

    // Whether a placement is there: parts of doors and arrivals come and go.
    private bool Stands(int index) => index < Map.Placements.Length ? Doors?.Stands(index) != false : _arrivals!.Stands(index - Map.Placements.Length);
}
