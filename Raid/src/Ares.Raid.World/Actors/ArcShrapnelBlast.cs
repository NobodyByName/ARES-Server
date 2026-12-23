using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>How ARCs throw shrapnel around themselves.</summary>
/// <param name="Profiles">When each ARC that does so throws.</param>
/// <param name="Blasts">The shrapnel blasts of each ARC that has any, by its class path (game data).</param>
public sealed record ArcShrapnelData(IReadOnlyDictionary<ArcClass, ArcShrapnelProfile> Profiles, IReadOnlyDictionary<string, ArcShrapnelSet> Blasts)
{
    /// <summary>How an ARC throws shrapnel.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its blast and when it throws, or null for an ARC that does not.</returns>
    public (ArcShrapnel Blast, ArcShrapnelProfile Profile)? Of(ArcClass arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return arc.Shrapnel is { } ability && Profiles.TryGetValue(arc, out ArcShrapnelProfile? profile) && Blasts.TryGetValue(arc.Class.Class, out ArcShrapnelSet? set)
            && set.Blasts.FirstOrDefault(blast => blast.Weapon.CapabilityId == ability.CapabilityId) is { } own
                ? (own, profile)
                : null;
    }
}

/// <summary>What an ARC's shrapnel blast knows of the ARC and its target at an update.</summary>
/// <param name="Dead">Whether the ARC is a wreck.</param>
/// <param name="Works">Whether the parts of its blast work.</param>
/// <param name="Alertness">Its alertness (<see cref="ArcAiState.Alertness"/>).</param>
/// <param name="Target">Its target's component, 0 for none.</param>
/// <param name="SensedAt">Raid clock at which it last sensed its target, in seconds.</param>
/// <param name="Distance">How far its target is, in centimetres.</param>
/// <param name="TargetLocation">Where it takes its target to be, on the ground, in world centimetres.</param>
internal readonly record struct ArcShrapnelSituation(bool Dead, bool Works, int Alertness, ulong Target, double SensedAt, double Distance, Vector3D TargetLocation);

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
internal sealed class ArcShrapnelBlast(ArcShrapnel shrapnel, ArcAbility ability, ArcShrapnelProfile profile, ArcCapabilitySequence sequence, ArcFireLog log, int seed)
{
    // An update this little before a wave is due counts.
    private const double TimeTolerance = 0.005;

    // Farthest a fragment is tilted off the ARC's level, in degrees.
    private const double MostTilt = 45;

    private readonly ArcAbilityRun _run = new(ability, shrapnel.Weapon.WindUpSeconds, shrapnel.Weapon.WindDownSeconds, sequence, log, shrapnel.ReadySeconds);
    private readonly Random _random = new(seed);
    private readonly double[] _angles = [.. Enumerable.Range(0, (int)Math.Ceiling(360 / shrapnel.DegreesPerFragment)).Select(turn => turn * shrapnel.DegreesPerFragment)];
    private readonly Dictionary<ulong, int> _aimed = [];
    private int _angle;
    private double _waveAt;

    /// <summary>The blast.</summary>
    public ArcShrapnel Shrapnel => shrapnel;

    /// <summary>When it throws, and the size of whom it hits.</summary>
    public ArcShrapnelProfile Profile => profile;

    /// <summary>The shockwave of a wave.</summary>
    public ArcExplosion Shockwave { get; } = new(shrapnel.Weapon.CapabilityId, shrapnel.Weapon.Name, shrapnel.Weapon.PartIds, shrapnel.Weapon.RequiredIntactness, false,
        shrapnel.Weapon.StateMachineClass, 0, 0, shrapnel.Weapon.Ability.AbilityClass, 0, shrapnel.ShockwaveEffect, [shrapnel.ShockwaveDamage], shrapnel.Shockwave, []);

    /// <summary>Whether it keeps the ARC in its place: from its start until its last wave.</summary>
    public bool HoldsStill => _run.Busy;

    /// <summary>How many waves of the blast that runs are still to come.</summary>
    public int WavesLeft { get; private set; }

    /// <summary>Whether it neither runs nor winds down.</summary>
    public bool Idle => _run.Idle;

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <returns>Whether a wave goes off now.</returns>
    public bool Update(double now, ArcShrapnelSituation situation)
    {
        if (situation.Dead || !situation.Works)
        {
            WavesLeft = 0;
            _run.Halt(now);
            return false;
        }

        if (_run.Idle)
        {
            if (situation.Alertness == ArcAiState.Combat && situation.Target != 0 && situation.Distance <= profile.MaxDistance && now - situation.SensedAt <= profile.SensedSeconds)
            {
                _run.Start(now, situation.Target, situation.TargetLocation);
            }

            return false;
        }

        if (_run.Update(now, WavesLeft == 0))
        {
            (_run.Works, WavesLeft, _waveAt) = (true, shrapnel.Weapon.Pattern.NumberOfActivations, now + shrapnel.DelaySeconds);
            _aimed.Clear();
            Shuffle();
        }

        if (WavesLeft == 0 || now < _waveAt - TimeTolerance)
        {
            return false;
        }

        WavesLeft--;
        _waveAt = now + shrapnel.Weapon.Pattern.TimeBetweenActivations;
        log.Add(new ArcCustomActivationMessage(now, ability.CapabilityId));
        return true;
    }

    /// <summary>The next fragment.</summary>
    /// <param name="pose">Where the ARC is.</param>
    /// <param name="from">Where the fragment starts, in world centimetres.</param>
    /// <param name="players">The players it knows of.</param>
    /// <returns>The fragment.</returns>
    public ArcFragment Next(ArcPose pose, Vector3D from, IReadOnlyList<ArcSensedPlayer> players)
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
