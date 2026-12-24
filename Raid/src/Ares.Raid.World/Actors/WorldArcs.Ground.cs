using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The raid's ARCs that do not fly (<see cref="ArcGround"/>). They have no idle flight, hit reaction or engaged flight: what
/// moves them does all of that, and their weapons, awareness, damage and wrecks work as any other ARC's.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>What finds ways over the map's ground, by body size (<see cref="ArcClass.GroundAgent"/>); without, ARCs go straight.</summary>
    public IReadOnlyDictionary<string, IGroundPaths>? GroundPaths { get; init; }

    // How an ARC moves, flying or not; null for one that cannot.
    private IArcMovement? MovementOf(ArcClass arc) => _builds[arc].Profile.Movement;

    // What finds an ARC's ways: over the ground for its size, else over the one for the smallest; null when the map has neither.
    private IGroundPaths? PathsOf(ArcClass arc) =>
        arc.GroundAgent is { } agent ? GroundPaths?.GetValueOrDefault(agent) ?? GroundPaths?.GetValueOrDefault(GroundAgents.ExtraSmall) : null;

    // Adds an ARC that does not fly at its place; one that stands takes its place at its post, or on the surface below it.
    private WorldArc AddGround(WorldArc arc, IArcMovement movement, double yaw, CollisionWorld? collision, int seed, ArcPost? post = null, ArcHomePoints? route = null)
    {
        if (movement is ArcStandingProfile)
        {
            (Vector3D place, Rotator turn) = post is null
                ? ArcStanding.Mount(new ArcPost(arc.Location, new Rotator(0, yaw * 180 / Math.PI, 0), [], false), StartRise, collision)
                : ArcStanding.Mount(post, 0, collision);
            arc = arc with { Location = place, Rotation = turn };
        }

        ArcGround ground = movement switch
        {
            ArcRollingProfile rolling => new ArcRolling(rolling, arc.Location, yaw, collision, PathsOf(arc.Class), seed, _now, arc.Class.Animations?.Sides ?? []),
            ArcStandingProfile standing => new ArcStanding(standing, arc.Class.WreckBody, arc.Location, arc.Rotation, post, collision),
            ArcCrawlingProfile crawling => new ArcCrawling(crawling, arc.Class.WreckBody, arc.Location, yaw, collision, PathsOf(arc.Class), seed),
            ArcWalkingProfile walking when _builds[arc.Class].Walker is { } walker =>
                new ArcWalking(walking, walker, arc.Location, yaw, collision, PathsOf(arc.Class), route, seed),
            _ => throw new ArgumentException("Not a way to move on the ground", nameof(movement)),
        };
        _arcs.Add(arc);
        _motions.Add(Motion(arc, null, movement, collision, seed, ground));
        return arc;
    }

    // Moves an ARC that does not fly on; a dead one's wreck piece follows it until it lies still.
    private void MoveGround(WorldArc arc, ArcMotion motion, ArcGround ground, ArcPerception perception, double now)
    {
        if (motion.Animator is { } animator)
        {
            Animate(arc, animator, motion, ground, perception, now);
        }

        // One that fires on the move stands while its gun cools down.
        ground.Advance(now, perception, StandsFor(motion) || (Fires(motion) && !(ground.FiresOnTheMove && motion.Fire is { Phase: not ArcFirePhase.CoolingDown })));
        if (motion.Leap is { } leap)
        {
            BumpInto(leap);
        }

        if (ground.Lost)
        {
            // It fell out of the map.
            _arcs[arc.Index] = arc with { Destroyed = true };
            return;
        }

        if (motion.Health is not { Life: ArcLife.Dead } health || motion.WreckSettled)
        {
            return;
        }

        PlaceWreck(arc, health);
        motion.WreckSettled = ground.AtRest;
    }

    // A ball opens the half that faces its target while it burns, and closes afterwards or when it dies.
    private void Animate(WorldArc arc, ArcAnimator animator, ArcMotion motion, ArcGround ground, ArcPerception perception, double now)
    {
        bool dead = IsWreck(arc);
        if (!dead)
        {
            animator.Update(now, perception.Alertness);
            animator.Shoot(motion.Fire is { Phase: not ArcFirePhase.Idle });
        }

        if (arc.Class.Animations is { Sides: { Count: > 0 } sides } && ground is ArcRolling ball)
        {
            OpenSides(animator, sides, ball, !dead && perception.Alertness == ArcAiState.Idle, now);
            return;
        }

        if (dead || motion.Flame is not { Control.Phase: not ArcFirePhase.Idle })
        {
            animator.Close();
        }
        else if (ground.Attitude is { } turned)
        {
            Vector3 along = Vector3.Transform(Vector3.UnitX, new System.Numerics.Quaternion((float)turned.X, (float)turned.Y, (float)turned.Z, (float)turned.W));
            Vector3 up = Vector3.Transform(Vector3.UnitZ, new System.Numerics.Quaternion((float)turned.X, (float)turned.Y, (float)turned.Z, (float)turned.W));
            Vector3D at = ground.Pose.Location;
            Vector3D target = perception.TargetLocation ?? perception.LastKnownLocation ?? at;
            animator.Open(up.Z >= 0, ((target.X - at.X) * along.X) + ((target.Y - at.Y) * along.Y) >= 0);
        }
    }

    // Whether what an ARC does keeps it where it is.
    private static bool HoldsStill(ArcMotion motion) => Fires(motion) || StandsFor(motion);

    private static bool Fires(ArcMotion motion) => motion.Fire is { Phase: not ArcFirePhase.Idle };

    // Whether it does something no ARC does on the move; one on the ground also stops to use its flamethrower.
    private static bool StandsFor(ArcMotion motion) => motion.Flame is { Control.Phase: not ArcFirePhase.Idle }
        || motion is { Ground: not null, Flame.Control.Ready: true } || motion.Caller is { HoldsStill: true } || motion.SelfDestruct is { HoldsStill: true }
        || motion.Pounce is { HoldsStill: true } || motion.Ram is { HoldsStill: true } || motion.Shrapnel is { HoldsStill: true }
        || motion.Jump is { HoldsStill: true } || motion.Fire is { HoldsPosition: true } || AnyBusy(motion);

    // The variables of an ARC's blackboard that not every ARC fills the same way, by slot, with the parts that are gone from its wreck; null when it has none.
    private Dictionary<int, IReadOnlyList<PendulumValue>>? Own(WorldArc arc, IReadOnlyList<int> gone)
    {
        ArcMotion motion = _motions[arc.Index];
        if (motion.Ground is not { } ground)
        {
            return null;
        }

        Dictionary<int, IReadOnlyList<PendulumValue>> own = [];
        if (ground.Transform(arc.Index) is { } transform)
        {
            own[arc.Class.Blackboard.TransformSlot] = transform;
        }

        if (arc.Class.PartPosesSlot is { } legs && ground.PartPoses(gone) is { } poses)
        {
            own[legs] = poses;
        }

        if (arc.Class.FacingPartId is { } head && ground.Facing is { } facing)
        {
            int stamp = AimStamp(ArcPartFacing.StampsPerSecond, rests: false);

            // An ARC whose head aims has the one entry for it.
            IReadOnlyList<ArcGunAim> guns = TurretAim(arc).Guns;
            own[arc.Class.Blackboard.TurretAimSlot] = ArcPartFacing.TurretAim(new ArcPartFacing(head, facing, stamp),
                guns.Any(gun => gun.PartId == head) ? [.. guns.Where(gun => gun.PartId != head)] : guns);
        }

        if (arc.Class.ExplosionsSlot is { } explosions && motion is { Exploded: true, SelfDestruct: { } selfDestruct })
        {
            own[explosions] = new ArcExplosions([.. selfDestruct.Explosion.PartIds.Select(part => new ArcPartExplosion(part))]).Values();
        }

        if (motion.Animator is { } animator)
        {
            own[animator.Slot] = animator.Values();
        }

        return own;
    }
}
