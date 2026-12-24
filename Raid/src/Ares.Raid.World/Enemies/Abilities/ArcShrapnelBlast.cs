using System.Globalization;
using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>A fragment an ARC throws.</summary>
/// <param name="Velocity">Its velocity, in centimetres per second.</param>
/// <param name="Range">How far it flies, in centimetres.</param>
internal readonly record struct ArcFragment(Vector3 Velocity, double Range);

/// <summary>
/// One ARC's shrapnel blast. In combat it starts as soon as its target is near: it stops and winds up, which is its warning,
/// then throws a few waves of fragments all around itself, each with a shockwave, and winds down. The fragments go in shuffled
/// directions, tilted up or down at random; one that would go near a player it knows of is aimed at them instead, a few per
/// player and blast.
/// </summary>
/// <param name="shrapnel">The blast (game data).</param>
/// <param name="ability">Its capability.</param>
/// <param name="profile">When it throws.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
/// <param name="seed">Seed of its directions.</param>
internal sealed class ArcShrapnelBlast(ArcShrapnel shrapnel, ArcAbility ability, ArcShrapnelProfile profile, ArcCapabilitySequence sequence, ArcFireLog log, int seed) : IArcAbility
{
    // Name of the log line of each blast of an ARC, at its first wave.
    private const string EventName = "raid_arc_shrapnel";

    // An update this little before a wave is due counts.
    private const double TimeTolerance = 0.005;

    // Farthest a fragment is tilted off the ARC's level, in degrees.
    private const double MostTilt = 45;

    private readonly ArcAbilityRun _run = new(ability, shrapnel.Weapon.WindUpSeconds, shrapnel.Weapon.WindDownSeconds, sequence, log, shrapnel.ReadySeconds);
    private readonly Random _random = new(seed);
    private readonly double[] _angles = [.. Enumerable.Range(0, (int)Math.Ceiling(360 / shrapnel.DegreesPerFragment)).Select(turn => turn * shrapnel.DegreesPerFragment)];
    private readonly Dictionary<ulong, int> _aimed = [];
    private readonly HashSet<ulong> _pushed = [];
    private int _angle;
    private double _waveAt;

    // How many waves of the blast that runs are still to come.
    private int _wavesLeft;

    // The shockwave of a wave.
    private readonly ArcExplosion _shockwave = new(shrapnel.Weapon.CapabilityId, shrapnel.Weapon.Name, shrapnel.Weapon.PartIds, shrapnel.Weapon.RequiredIntactness, false,
        shrapnel.Weapon.StateMachineClass, 0, 0, shrapnel.Weapon.Ability.AbilityClass, 0, shrapnel.ShockwaveEffect, [shrapnel.ShockwaveDamage], shrapnel.Shockwave, [])
    {
        Push = shrapnel.Push,
    };

    /// <inheritdoc/>
    public ArcAbilityKind Kind => ArcAbilityKind.Shrapnel;

    /// <inheritdoc/>
    public bool Idle => _run.Idle;

    /// <summary>Whether it keeps the ARC in its place: from its start until its last wave.</summary>
    public bool HoldsStill => _run.Busy;

    /// <inheritdoc/>
    public bool HoldsOthers => false;

    /// <inheritdoc/>
    public void Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        if (situation.Dead || !ArcExplosionRules.Works(_shockwave, situation.Health))
        {
            _wavesLeft = 0;
            _run.Halt(now);
            return;
        }

        if (_run.Idle)
        {
            if (situation.TargetLocation is { } target && situation.Distance <= profile.MaxDistance && now - situation.SensedAt <= profile.SensedSeconds)
            {
                _run.Start(now, situation.Target, target);
            }

            return;
        }

        if (_run.Update(now, _wavesLeft == 0))
        {
            (_run.Works, _wavesLeft, _waveAt) = (true, shrapnel.Weapon.Pattern.NumberOfActivations, now + shrapnel.DelaySeconds);
            _aimed.Clear();
            _pushed.Clear();
            Shuffle();
        }

        if (_wavesLeft == 0 || now < _waveAt - TimeTolerance)
        {
            return;
        }

        bool first = _wavesLeft == shrapnel.Weapon.Pattern.NumberOfActivations;
        _wavesLeft--;
        _waveAt = now + shrapnel.Weapon.Pattern.TimeBetweenActivations;
        log.Add(new ArcCustomActivationMessage(now, ability.CapabilityId));
        Throw(now, arc, first, world);
    }

    // One wave: its fragments fly off, and its shockwave reaches everyone around.
    private void Throw(double now, WorldArc arc, bool first, IArcSurroundings world)
    {
        ArcPose pose = world.Pose(arc);
        ArcWeapon weapon = shrapnel.Weapon;
        float gravity = (float)weapon.Ability.GravityScale;
        Vector3D start = ArcGunnery.Muzzle(pose, weapon.Muzzles[0].Transform);
        IReadOnlyList<ArcSensedPlayer> players = world.SeenBy(arc);
        for (int number = 0; number < shrapnel.FragmentsPerWave; number++)
        {
            ArcFragment thrown = Next(pose, start, players);
            float range = (float)thrown.Range;
            ArcBulletImpact? impact = world.Collision is { } collision ? ArcBulletTrace.Trace(collision, start, thrown.Velocity, range, gravity) : null;
            world.Launch(arc, weapon, start, now, new ArcBulletFlight(start, thrown.Velocity, range, gravity, impact, profile.Target));
            log.Add(new ArcShotMessage(now, start, thrown.Velocity, range, gravity, weapon.Ability.ProjectileClass));
        }

        ArcBlastHits? hits = world.Reach(arc, _shockwave, pose.Location);
        if (first)
        {
            world.Log(EventName, arc, string.Create(CultureInfo.InvariantCulture, $"throws shrapnel at {players.Count} players it knows of"), now);
        }

        world.Hurt(arc, _shockwave, pose.Location, hits is null ? null : PushingOnce(hits), now, shrapnel.ShockwaveDamage.Type);
    }

    // Whom the shockwave of a wave hits, and how: a blast pushes each player only with the first wave that reaches them.
    private ArcBlastHits PushingOnce(ArcBlastHits hits) =>
        hits with { Players = [.. hits.Players.Select(player => _pushed.Add(player.Target) ? player : player with { Push = Push.None })] };

    // The next fragment, which starts at a place and may be aimed at one of the players.
    private ArcFragment Next(ArcPose pose, Vector3D from, IReadOnlyList<ArcSensedPlayer> players)
    {
        double range = shrapnel.MinRange + ((shrapnel.MaxRange - shrapnel.MinRange) * _random.NextDouble());
        double turn = pose.Yaw + (_angles[_angle] * Math.PI / 180);
        double tilt = ((2 * _random.NextDouble()) - 1) * MostTilt * Math.PI / 180;
        if (++_angle == _angles.Length)
        {
            Shuffle();
        }

        // It aims at a point as far as it goes at most from the ARC's own middle, whatever its range, so that it comes in a little lower or higher than its tilt.
        Double3 start = Double3.From(from);
        Double3 way = new Double3(Math.Cos(turn) * Math.Cos(tilt), Math.Sin(turn) * Math.Cos(tilt), Math.Sin(tilt)) * shrapnel.MaxRange;
        Double3 toward = Double3.From(pose.Location) + way - start;
        toward = Choose(start, toward, range, players) is { } player ? Lead(start, player) : toward;
        return new ArcFragment((toward.Normalized() * shrapnel.Weapon.Ability.MuzzleSpeed).ToVector3(), range * shrapnel.TravelFactor);
    }

    // The player a fragment is aimed at: the one nearest to its way and to the ARC, among those in its range that were not
    // aimed at too often.
    private ArcSensedPlayer? Choose(Double3 start, Double3 toward, double range, IReadOnlyList<ArcSensedPlayer> players)
    {
        ArcSensedPlayer? chosen = null;
        double least = double.PositiveInfinity;
        foreach (ArcSensedPlayer player in players)
        {
            Double3 way = Middle(player) - start;
            double off = Math.Acos(Math.Clamp(Double3.Dot(ArcHoverMath.SafeNormal2D(way), ArcHoverMath.SafeNormal2D(toward)), -1, 1)) * 180 / Math.PI;
            double score = ((off / shrapnel.DegreesPerFragment) + (way.LengthSquared() / (range * range))) / 2;
            if (_aimed.GetValueOrDefault(player.Target) < shrapnel.AimedPerTarget && way.Length() <= range && off <= shrapnel.DegreesPerFragment && score < least)
            {
                (chosen, least) = (player, score);
            }
        }

        if (chosen is { } aimed)
        {
            _aimed[aimed.Target] = _aimed.GetValueOrDefault(aimed.Target) + 1;
        }

        return chosen;
    }

    // The way to where a point in a player's body will be once a fragment gets there.
    private Double3 Lead(Double3 start, ArcSensedPlayer player)
    {
        Double3 at = Inside(player);
        return at + (Double3.From(player.Velocity) * ((at - start).Length() / shrapnel.Weapon.Ability.MuzzleSpeed)) - start;
    }

    // A random point well inside a player's body.
    private Double3 Inside(ArcSensedPlayer player)
    {
        double wide = Math.Max(profile.Target.Radius - shrapnel.TargetShrinkage, 0);
        double high = Math.Max(profile.Target.HalfHeight - shrapnel.TargetShrinkage, 0);
        return Middle(player) + new Double3(Within(wide), Within(wide), Within(high));
    }

    private Double3 Middle(ArcSensedPlayer player) => Double3.From(player.Location) + new Double3(0, 0, profile.Target.MiddleHeight);

    private double Within(double half) => ((2 * _random.NextDouble()) - 1) * half;

    private void Shuffle()
    {
        _random.Shuffle(_angles);
        _angle = 0;
    }
}
