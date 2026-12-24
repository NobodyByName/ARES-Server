using Ares.Common.Game.Enemies;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The body and the legs of a walking ARC, which hurt and push players they run into. How much goes by how fast the part that
/// touches them moved on average over the last second, so a leg that stands does nothing. While the ARC flies in a jump they
/// do nothing either: what the jump does where it lands is its own. Nor do they to a player who stands on the ARC, which is a
/// guess, or while an operator carries it (<see cref="ArcSituation.Lifted"/>).
/// </summary>
/// <param name="hits">What they do (game data).</param>
/// <param name="profile">When a player counts as touched.</param>
/// <param name="walking">What moves the ARC.</param>
/// <param name="standing">The capsule of a standing character.</param>
internal sealed class ArcBodyHits(ArcBodyHit hits, ArcBodyHitProfile profile, ArcWalking walking, PlayerStartCapsule standing) : IArcAbility
{
    // How long it looks back for how fast a part moved, in seconds.
    private const double LookBack = 1;

    // A player whom a part would no longer touch if they were this much higher (centimetres) stands on it. A guess.
    private const double StepHeight = 30;

    // Closer than this (centimetres) a direction means nothing.
    private const double Tiny = 1e-3;

    private readonly Part[] _parts =
    [
        .. from shape in hits.Shapes
           group shape by shape.BodyPartId into body
           let corners = body.SelectMany(shape => shape.Points).Select(Double3.From).ToArray()
           let middle = corners.Aggregate((one, other) => one + other) * (1.0 / corners.Length)
           select new Part(body.Key, middle, corners.Max(corner => (corner - middle).Length()), [.. body.Select(shape => (shape.PartId, new Corners([.. shape.Points.Select(Double3.From)])))]),
    ];

    // Where the middles of its parts were in the last second, oldest first.
    private readonly Queue<(double At, Double3[] Middles)> _past = new();

    /// <inheritdoc/>
    public ArcAbilityKind Kind => ArcAbilityKind.BodyHits;

    /// <summary>Always: nothing it does goes on.</summary>
    public bool Idle => true;

    /// <inheritdoc/>
    public bool HoldsStill => false;

    /// <inheritdoc/>
    public bool HoldsOthers => false;

    /// <inheritdoc/>
    public void Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        if (situation.Dead || situation.Lifted || walking.Stride.Airborne)
        {
            _past.Clear();
            return;
        }

        (Double3 Place, Quaternion Turn)[] poses = [.. _parts.Select(part => PoseOf(part.BodyPartId))];
        Double3[] middles = [.. _parts.Select((part, index) => poses[index].Place + ArcHoverMath.Rotate(poses[index].Turn, part.Middle))];
        while (_past.TryPeek(out (double At, Double3[] Middles) past) && now - past.At > LookBack)
        {
            _past.Dequeue();
        }

        foreach (ArcSensedPlayer player in world.Players)
        {
            if (player.Status is PlayerStateStatus.Alive or PlayerStateStatus.Dbno && Touches(player, situation, poses, middles) is { } touch)
            {
                Hit(now, arc, player, touch, middles, world);
            }
        }

        _past.Enqueue((now, middles));
    }

    // The part nearest to a player it touches, where that is and the way from it to them; null when none does. A part they stand
    // on doesn't count, and none does while they stand on the body itself.
    private (int Part, Double3 At, Double3 Way)? Touches(ArcSensedPlayer player, ArcSituation situation, (Double3 Place, Quaternion Turn)[] poses, Double3[] middles)
    {
        double halfHeight = ArcBlast.HalfHeight(standing, player);
        Double3 body = Double3.From(player.Location) + new Double3(0, 0, halfHeight);
        Double3 upright = new(0, 0, Math.Max(halfHeight - standing.Radius, 0));
        double touching = standing.Radius + profile.TouchDistance;
        double nearest = touching;
        (int, Double3, Double3)? found = null;
        for (int index = 0; index < _parts.Length; index++)
        {
            Part part = _parts[index];
            if (situation.Health[part.BodyPartId] <= 0 || (middles[index] - body).Length() > part.Reach + halfHeight + touching)
            {
                continue;
            }

            // In the part's own space, where its corners are.
            (Double3 place, Quaternion turn) = poses[index];
            Quaternion back = ArcHoverMath.Inverse(turn);
            Double3 there = ArcHoverMath.Rotate(back, body - place);
            Double3 axis = ArcHoverMath.Rotate(back, upright);
            Double3 raised = there + ArcHoverMath.Rotate(back, new Double3(0, 0, StepHeight));
            foreach ((int id, Corners shape) in part.Shapes)
            {
                if (situation.Health[id] <= 0 || Gjk.Distance(there, axis, shape, there - part.Middle, out Double3 on, out Double3 at) is var distance && distance > touching)
                {
                    continue;
                }

                bool stoodOn = Gjk.Distance(raised, axis, shape, raised - part.Middle, out _, out _) > touching;
                if (stoodOn && !OnLeg(part.BodyPartId))
                {
                    return null;
                }

                if (stoodOn || distance > nearest)
                {
                    continue;
                }

                // Right inside the part it goes away from the middle of it.
                Double3 way = distance > Tiny ? ArcHoverMath.Rotate(turn, on - at) : (body - middles[index]) with { Z = 0 };
                (nearest, found) = (distance, (index, place + ArcHoverMath.Rotate(turn, at), way.LengthSquared() > Tiny * Tiny ? way.Normalized() : ArcHoverMath.Up));
            }
        }

        return found;
    }

    private void Hit(double now, WorldArc arc, ArcSensedPlayer player, (int Part, Double3 At, Double3 Way) touch, Double3[] middles, IArcSurroundings world)
    {
        double speed = _past.TryPeek(out (double At, Double3[] Middles) past) && now > past.At ? (middles[touch.Part] - past.Middles[touch.Part]).Length() / (now - past.At) : 0;
        ForceMagnitude force = hits.PushAt(speed);
        PlayerHit hit = new([new PlayerDamagePart(hits.Damage.Type, hits.Damage.Amount * hits.Share(speed))], Zone: null);
        world.Land(new ArcBumpLanding(arc, player.Target, walking.Pose.Location, touch.At.ToVector3D(), hit, force == ForceMagnitude.None ? Push.None : new Push(force, touch.Way.ToVector3D()),
            hits.ImmuneSeconds));
    }

    private bool OnLeg(int partId) => walking.Stride.Legs.Any(leg => partId == leg.UpperPartId || partId == leg.LowerPartId);

    // Where a part of its body is and how it is turned.
    private (Double3 Place, Quaternion Turn) PoseOf(int partId)
    {
        ArcStride stride = walking.Stride;
        for (int leg = 0; leg < stride.Legs.Count; leg++)
        {
            (ArcLeg shape, ArcLegPose pose) = (stride.Legs[leg], stride.Poses[leg]);
            if (partId == shape.UpperPartId)
            {
                return (pose.Hip, pose.Upper);
            }

            if (partId == shape.LowerPartId)
            {
                return (pose.Knee, pose.Lower);
            }
        }

        return (stride.Location, stride.Turn);
    }

    /// <summary>One moving body with all shapes on it: their middle and how far they reach from it, in its own space.</summary>
    private sealed record Part(int BodyPartId, Double3 Middle, double Reach, (int PartId, Corners Shape)[] Shapes);

    /// <summary>A convex shape given by its corners.</summary>
    private readonly record struct Corners(Double3[] Points) : IConvexShape
    {
        public int PenetrationAxisCount => 0;

        public Double3 Support(Double3 direction)
        {
            (Double3 farthest, double along) = (Points[0], double.NegativeInfinity);
            foreach (Double3 point in Points)
            {
                if (Double3.Dot(point, direction) is var reach && reach > along)
                {
                    (farthest, along) = (point, reach);
                }
            }

            return farthest;
        }

        public int PenetrationAxes(Double3 segment, Span<Double3> axes) => 0;
    }
}
