using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// An ARC that throws players off who stand on it: once one of them stood there for long enough, or hurt it enough from up
/// there, it pushes everyone on it away, half the way it faces and half away from its middle. It keeps moving and firing
/// meanwhile. Who stands on it is told by their client, which says that they stand on something that can move, and by where
/// they are. One that an operator carries throws no one off: it is a platform then.
/// </summary>
/// <param name="ability">Its capability.</param>
/// <param name="profile">When it does so, and how.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcThrowingOff(ArcThrowOff ability, ArcThrowOffProfile profile, ArcCapabilitySequence sequence, ArcFireLog log) : IArcAbility
{
    // Name of the log line of each time an ARC throws players off.
    private const string EventName = "raid_arc_throw_off";

    // How often it looks whether it is time to, in seconds.
    private const double LookSeconds = 1;

    // How much of the way from where it faces to away from its middle it pushes, and how much of the height between them counts.
    private const double AwayShare = 0.5;
    private const double HeightShare = 0.1;

    private readonly ArcAbilityRun _run = new(new ArcAbility(ability.CapabilityId, ArcThrowOff.States), profile.WindUpSeconds, profile.WindDownSeconds, sequence, log);

    // Who stands on it, or did a moment ago, by their target component.
    private readonly Dictionary<ulong, Rider> _riders = [];
    private double _lookAt;

    /// <inheritdoc/>
    public ArcAbilityKind Kind => ArcAbilityKind.ThrowOff;

    /// <inheritdoc/>
    public bool Idle => _run.Idle;

    /// <inheritdoc/>
    public bool HoldsStill => false;

    /// <inheritdoc/>
    public bool HoldsOthers => false;

    /// <summary>A player hurt the ARC's frame, which counts while they are on it.</summary>
    /// <param name="pawn">Network id of the player's character.</param>
    /// <param name="damage">How much.</param>
    public void Hurt(uint pawn, double damage)
    {
        foreach (Rider rider in _riders.Values)
        {
            rider.Damage += rider.Pawn == pawn ? damage : 0;
        }
    }

    /// <inheritdoc/>
    public void Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        if (situation.Dead || situation.Lifted)
        {
            _riders.Clear();
            _run.Halt(now);
            return;
        }

        Watch(now, arc, world);
        if (situation.Health[ability.PartId] <= 0)
        {
            _run.Halt(now);
            return;
        }

        if (_run.Idle)
        {
            Look(now, situation);
            return;
        }

        if (!_run.Update(now, over: true))
        {
            return;
        }

        _run.Works = true;
        Throw(now, arc, world);
    }

    // Starts it when it is time to.
    private void Look(double now, ArcSituation situation)
    {
        if (now < _lookAt)
        {
            return;
        }

        _lookAt = now + LookSeconds;
        if ((!profile.CombatOnly || situation.InCombat) && _riders.Values.Any(rider => IsDue(rider, now)))
        {
            _run.Start(now, situation.Target, situation.TargetLocation ?? default);
        }
    }

    private bool IsDue(Rider rider, double now) => now - rider.Since >= profile.OnTopSeconds || rider.Damage >= profile.OnTopDamage;

    // Notes who is on it now, and forgets those who got off a while ago.
    private void Watch(double now, WorldArc arc, IArcSurroundings world)
    {
        foreach (ArcSensedPlayer player in world.Players)
        {
            if (!player.OnMovingObject || player.Status is not (PlayerStateStatus.Alive or PlayerStateStatus.Dbno) || !IsAbove(player, world.Pose(arc)))
            {
                continue;
            }

            if (!_riders.TryGetValue(player.Target, out Rider? rider))
            {
                _riders[player.Target] = rider = new Rider(player.Pawn, now);
            }

            (rider.SeenAt, rider.Location) = (now, player.Location);
        }

        foreach ((ulong target, Rider rider) in _riders)
        {
            if (now - rider.SeenAt > profile.ForgetSeconds)
            {
                _riders.Remove(target);
            }
        }
    }

    private bool IsAbove(ArcSensedPlayer player, ArcPose pose)
    {
        Double3 way = Double3.From(player.Location) - Double3.From(pose.Location);
        return way.Z > 0 && (way with { Z = 0 }).Length() <= profile.Reach;
    }

    // Pushes everyone who is on it right now.
    private void Throw(double now, WorldArc arc, IArcSurroundings world)
    {
        ArcPose pose = world.Pose(arc);
        Double3 ahead = new(Math.Cos(pose.Yaw) * Math.Cos(pose.Pitch), Math.Sin(pose.Yaw) * Math.Cos(pose.Pitch), Math.Sin(pose.Pitch));
        int thrown = 0;
        foreach ((ulong target, Rider rider) in _riders)
        {
            if (rider.SeenAt < now)
            {
                continue;
            }

            Double3 way = Double3.From(rider.Location) - Double3.From(pose.Location);
            Double3 away = ArcHoverMath.SafeNormal(way with { Z = way.Z * HeightShare });
            world.Land(new ArcThrowLanding(arc, target, new Push(profile.Push, ((ahead * (1 - AwayShare)) + (away * AwayShare)).ToVector3D())));
            thrown++;
        }

        world.Log(EventName, arc, string.Create(CultureInfo.InvariantCulture, $"throws off the players on it: {thrown}"), now);
    }

    // A player on it.
    private sealed class Rider(uint pawn, double since)
    {
        // Network id of their character.
        public uint Pawn { get; } = pawn;

        // Since when they are on it.
        public double Since { get; } = since;

        // When they were last seen on it, and where.
        public double SeenAt { get; set; }

        public Vector3D Location { get; set; }

        // How much they hurt its frame from up there.
        public double Damage { get; set; }
    }
}
