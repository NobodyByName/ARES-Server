using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Actors;

/// <summary>What the raid's rolling ARCs run on.</summary>
/// <param name="Profiles">How each rolling ARC moves.</param>
/// <param name="SelfDestructs">When each ARC that blows itself up does so.</param>
/// <param name="Explosions">The explosion of each ARC that has one, by its class path.</param>
/// <param name="Paths">Finds ways over the map's ground, or null for a map without them.</param>
public sealed record ArcRollingData(IReadOnlyDictionary<ArcClass, ArcRollingProfile> Profiles, IReadOnlyDictionary<ArcClass, ArcSelfDestructProfile> SelfDestructs,
    IReadOnlyDictionary<string, ArcExplosionSet> Explosions, IGroundPaths? Paths);

/// <summary>
/// One rolling ARC: what drives its ball (<see cref="ArcRollerPilot"/>) by what it perceives, its self-destruct, and what its
/// blackboard shows of them. Idle it roams; alert it searches where it last knew its target; in combat it goes after the
/// target; while its self-destruct runs it no longer steers. Dead, its ball rolls out.
/// </summary>
internal sealed class ArcRolling
{
    // How long after it was alerted, or calmed down, the ball folds or unfolds (seconds).
    private const double FoldSeconds = 0.5;

    private readonly ArcAnimation[] _animations = [.. ArcAnimations.Unplayed(PopArc.AnimationCount).Animations];
    private readonly ArcRollingProfile _profile;
    private double _changedAt;
    private bool _alerted;
    private bool _dead;

    /// <summary>A rolling ARC at a place.</summary>
    /// <param name="profile">How it moves.</param>
    /// <param name="location">The ball's centre, in world centimetres.</param>
    /// <param name="yaw">Its heading, in radians.</param>
    /// <param name="collision">The map's collision, or null.</param>
    /// <param name="paths">Finds ways over the map's ground, or null.</param>
    /// <param name="selfDestruct">Its self-destruct, or null.</param>
    /// <param name="seed">Seed of its movement.</param>
    /// <param name="clock">Raid clock now, or null before the first tick.</param>
    public ArcRolling(ArcRollingProfile profile, Vector3D location, double yaw, CollisionWorld? collision, IGroundPaths? paths, ArcSelfDestruct? selfDestruct, int seed, double? clock)
    {
        _profile = profile;
        Pilot = new ArcRollerPilot(profile, location, yaw, collision, paths, seed, clock);
        SelfDestruct = selfDestruct;
    }

    /// <summary>What drives it.</summary>
    private ArcRollerPilot Pilot { get; }

    /// <summary>Its self-destruct, or null for one without.</summary>
    public ArcSelfDestruct? SelfDestruct { get; }

    /// <summary>Its body.</summary>
    public ArcRoller Body => Pilot.Body;

    /// <summary>The leap it is on or wants to take, or null.</summary>
    public ArcLeap? Leap { get; set; }

    /// <summary>Whether it blew itself up.</summary>
    public bool Exploded { get; private set; }

    /// <summary>Moves it on to a time on the raid clock.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="perception">What it perceives.</param>
    public void Advance(double now, ArcPerception perception)
    {
        if (_dead)
        {
            Pilot.Advance(now, ArcRollerMode.Dormant);
            return;
        }

        Animate(now, perception.Alertness != ArcAiState.Idle);
        Vector3D? target = Centre(perception.TargetLocation ?? perception.LastKnownLocation);
        if (SelfDestruct is { HoldsStill: true })
        {
            Pilot.Advance(now, ArcRollerMode.Stop, target);
            return;
        }

        switch (perception.Alertness)
        {
            case ArcAiState.Combat when target is not null && perception.TargetVisible:
                Pilot.Advance(now, ArcRollerMode.Chase, target);
                break;
            case ArcAiState.Idle:
                Pilot.Advance(now, ArcRollerMode.Roam);
                break;
            default:
                Pilot.Advance(now, ArcRollerMode.Search, target ?? (perception.Investigate ? Centre(perception.Stimulus) : null),
                    perception.Alertness == ArcAiState.Combat);
                break;
        }
    }

    /// <summary>Ends it: its ball rolls out where it is.</summary>
    /// <param name="exploded">Whether it blew itself up.</param>
    public void Die(bool exploded) => (_dead, Exploded) = (true, exploded);

    /// <summary>How its ball is turned, for a rotation field.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The rotation.</returns>
    public PendulumQuaternion Rotation(PendulumQuaternionField field)
    {
        Quaternion rotation = Body.Rotation;
        return PendulumRotations.FromComponents(rotation.X, rotation.Y, rotation.Z, rotation.W, field);
    }

    /// <summary>The variables of its blackboard that only a rolling ARC has, by slot.</summary>
    /// <param name="arc">Its class.</param>
    /// <param name="index">Its number in the raid.</param>
    /// <param name="aim">The aim of its self-destruct, or none.</param>
    /// <param name="worldSeconds">World time now, in seconds.</param>
    /// <returns>The values.</returns>
    public IReadOnlyDictionary<int, IReadOnlyList<PendulumValue>> Slots(ArcClass arc, int index, IReadOnlyList<ArcGunAim> aim, double worldSeconds)
    {
        ArcPose pose = Body.Pose;
        ArcGroundTransform transform = new(Rotation(ArcGroundTransform.RotationField), pose.Velocity, pose.AngularVelocity, pose.Location, index % ArcGroundTransform.MaxSurfaceTrackMoverId);
        ArcPartFacing facing = new(PopArc.CenterAxisPartId, Body.Head, (int)(Math.Max(0, worldSeconds) * ArcPartFacing.StampsPerSecond));
        return new Dictionary<int, IReadOnlyList<PendulumValue>>
        {
            [arc.Blackboard.TransformSlot] = transform.Values(),
            [arc.Blackboard.TurretAimSlot] = ArcPartFacing.TurretAim(facing, aim),
            [PopArc.ExplosionsSlot] = (Exploded ? new ArcExplosions([new ArcPartExplosion(PopArc.FramePartId)]) : ArcExplosions.None).Values(),
            [PopArc.AnimationsSlot] = new ArcAnimations(_animations).Values(),
        };
    }

    // The middle of a ball standing at a place on the ground.
    private Vector3D? Centre(Vector3D? place) => place is { } at ? at with { Z = at.Z + _profile.BodyRadius } : null;

    // It shows that it was alerted at once and folds a moment later; calm again, it unfolds.
    private void Animate(double now, bool alerted)
    {
        if (alerted != _alerted)
        {
            (_alerted, _changedAt) = (alerted, now);
            if (alerted)
            {
                _animations[PopArc.AlertedAnimation] = new ArcAnimation(ArcAnimationPlayMode.Forward);
            }
        }

        ArcAnimationPlayMode fold = alerted ? ArcAnimationPlayMode.Forward : ArcAnimationPlayMode.Backward;
        ArcAnimationPlayMode played = _animations[PopArc.FoldAnimation].PlayMode;
        if (now - _changedAt >= FoldSeconds && played != fold && (alerted || played != ArcAnimationPlayMode.Stopped))
        {
            _animations[PopArc.FoldAnimation] = new ArcAnimation(fold);
        }
    }
}
