using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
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
    /// <summary>What the raid's ARCs that do not fly move on; without, none can spawn.</summary>
    public ArcGroundData? GroundData { get; init; }

    // How an ARC moves, flying or not; null for one without a profile.
    private IArcMovement? MovementOf(ArcClass arc) => _profiles?.GetValueOrDefault(arc) as IArcMovement ?? GroundData?.Profiles.GetValueOrDefault(arc);

    // Adds an ARC that does not fly at its place; one that stands takes its place at its post, or on the surface below it.
    private WorldArc Settle(WorldArc arc, IArcMovement movement, double yaw, CollisionWorld? collision, int seed, ArcPost? post = null)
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
            ArcRollingProfile rolling => new ArcRolling(rolling, arc.Location, yaw, collision, GroundData?.Paths, seed, _now),
            ArcStandingProfile standing => new ArcStanding(standing, arc.Class.WreckBody, arc.Location, arc.Rotation, post, collision),
            _ => throw new ArgumentException("Not a way to move on the ground", nameof(movement)),
        };
        _arcs.Add(arc);
        _motions.Add(Motion(arc, null, movement, collision, seed, ground));
        return arc;
    }

    // Moves an ARC that does not fly on; a dead one's wreck piece follows it until it lies still.
    private void MoveGround(WorldArc arc, ArcMotion motion, ArcGround ground, ArcPerception perception, double now)
    {
        if (!IsWreck(arc))
        {
            motion.Animator?.Update(now, perception.Alertness);
        }

        ground.Advance(now, perception, HoldsStill(motion));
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

    // Whether what an ARC does keeps it where it is.
    private static bool HoldsStill(ArcMotion motion) => motion.Fire is { Phase: not ArcFirePhase.Idle } || motion.Flame is { Control.Phase: not ArcFirePhase.Idle }
        || motion.Caller is { HoldsStill: true } || motion.SelfDestruct is { HoldsStill: true };

    // The variables of an ARC's blackboard that not every ARC fills the same way, by slot; null when it has none.
    private Dictionary<int, IReadOnlyList<PendulumValue>>? Own(WorldArc arc)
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

        if (arc.Class.FacingPartId is { } head && ground.Facing is { } facing)
        {
            int stamp = (int)(Math.Max(0, (_now ?? _worldStart) - _worldStart) * ArcPartFacing.StampsPerSecond);
            own[arc.Class.Blackboard.TurretAimSlot] = ArcPartFacing.TurretAim(new ArcPartFacing(head, facing, stamp), TurretAim(arc).Guns);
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
