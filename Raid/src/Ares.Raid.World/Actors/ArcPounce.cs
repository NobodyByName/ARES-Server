using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>The players an ARC can hold on to.</summary>
public interface IArcGrabs
{
    /// <summary>An ARC reached a player.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="target">The player's target component.</param>
    /// <returns>Whether it holds on; false for a player who cannot be held now.</returns>
    bool Grab(WorldArc arc, ulong target);

    /// <summary>Whether an ARC still holds on to a player, who may have shaken it off.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="target">The player's target component.</param>
    bool Holds(WorldArc arc, ulong target);

    /// <summary>An ARC that holds on bites.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="target">The player's target component.</param>
    /// <param name="location">Where the ARC is.</param>
    void Bite(WorldArc arc, ulong target, Vector3D location);

    /// <summary>An ARC lets go.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="target">The player's target component.</param>
    void Release(WorldArc arc, ulong target);
}

/// <summary>What a crawling ARC's pounce knows of the ARC's target at an update.</summary>
/// <param name="Dead">Whether the ARC is a wreck.</param>
/// <param name="Alertness">How alert the ARC is.</param>
/// <param name="Target">Its target's component in combat, 0 for none.</param>
/// <param name="Visible">Whether it sees its target.</param>
/// <param name="SensedAt">Raid clock at which it last sensed its target, in seconds.</param>
/// <param name="Feet">Where its target stands, in world centimetres.</param>
/// <param name="Velocity">How fast its target moves, in centimetres per second.</param>
internal readonly record struct ArcPounceSituation(bool Dead, int Alertness, ulong Target, bool Visible, double SensedAt, Vector3D Feet, Vector3D Velocity);

/// <summary>
/// What a crawling ARC does besides walking: it climbs to its perch, jumps at a target it sees, from there or from the
/// ground, and in the air reaches for players on its way. One it reached it holds on to and bites, until the player shakes
/// it off, goes down, or it held on long enough. On its perch with a target it cannot jump at it drops to the ground.
/// </summary>
internal sealed class ArcPounce
{
    // Seconds before and after now of its way that a grab reaches along, how many places on it are looked at, and how long
    // after it landed it still reaches for players.
    private const double GrabReachSeconds = 0.1;
    private const int GrabPlaces = 9;
    private const double GrabAfterLandingSeconds = 0.3;

    // An update this little before a bite is due counts.
    private const double TimeTolerance = 0.005;

    // How fast it lets itself drop off a ceiling, in centimetres per second.
    private const double DropSpeed = 100;

    private static readonly double s_biteSeconds = GrabbedEffects.Damage.Period;

    private readonly ArcPounceProfile _profile;
    private readonly ArcCrawling _ground;
    private readonly double _gravity;
    private readonly ArcAbilityRun _jump;
    private readonly ArcAbilityRun _grab;
    private readonly ArcAbilityRun _drop;
    private readonly ArcAbilityRun _climb;
    private double _lastUpdate = double.NegativeInfinity;
    private double _flewAt = double.NegativeInfinity;
    private ArcPerch? _climbsTo;
    private double? _waitsSince;
    private double _heldSince;
    private double _biteAt;
    private Double3 _side;

    /// <summary>The pounce of one ARC.</summary>
    /// <param name="abilities">Its capabilities.</param>
    /// <param name="profile">When and how it jumps and holds on.</param>
    /// <param name="gravity">How fast it falls faster, in centimetres per second squared.</param>
    /// <param name="ground">What moves it.</param>
    /// <param name="log">What clients are told goes there.</param>
    public ArcPounce(ArcCrawler abilities, ArcPounceProfile profile, double gravity, ArcCrawling ground, ArcFireLog log)
    {
        ArcCapabilitySequence sequence = new();
        (_profile, _gravity, _ground) = (profile, gravity, ground);
        _jump = new ArcAbilityRun(abilities.Jump, profile.WindUpSeconds, profile.WindDownSeconds, sequence, log);
        _grab = new ArcAbilityRun(abilities.Grab, 0, 0, sequence, log);
        _drop = new ArcAbilityRun(abilities.Drop, 0, profile.ClimbWindDownSeconds, sequence, log);
        _climb = new ArcAbilityRun(abilities.Climb, 0, profile.ClimbWindDownSeconds, sequence, log);
    }

    /// <summary>The player it holds on to, by their target component; 0 for none.</summary>
    public ulong Held { get; private set; }

    /// <summary>Whether the ARC stays where it is and turns to its target: from the warning to the jump.</summary>
    public bool HoldsStill => _jump.Prepares || _drop.Prepares || _climb.Prepares;

    /// <summary>Whether it does anything clients still have to be told the end of.</summary>
    public bool Runs => !_jump.Idle || !_grab.Idle || !_drop.Idle || !_climb.Idle;

    private ArcCrawlerBody Body => _ground.Crawler;

    /// <summary>Moves it on to a time; a time not after the previous update changes nothing.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="arc">The ARC.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <param name="players">The raid's players.</param>
    /// <param name="grabs">The players it can hold on to, or null to hold on to no one.</param>
    public void Update(double now, WorldArc arc, ArcPounceSituation situation, Func<IReadOnlyList<ArcSensedPlayer>>? players, IArcGrabs? grabs)
    {
        if (!(now > _lastUpdate))
        {
            return;
        }

        _lastUpdate = now;
        if (situation.Dead)
        {
            Halt(now, arc, grabs);
            return;
        }

        Grab(now, arc, situation, players, grabs);
        if (_jump.Update(now, Body.Stance != ArcCrawlerStance.Flying) && Held == 0)
        {
            _jump.Works = true;
            Body.Launch(TakeOff(situation));
        }

        if (_drop.Update(now, Body.Stance != ArcCrawlerStance.Flying) && Body.Stance == ArcCrawlerStance.Perched)
        {
            _drop.Works = true;
            Body.Launch(Body.Up * DropSpeed);
        }

        if (_climb.Update(now, Body.Stance != ArcCrawlerStance.Climbing) && _climbsTo is { } perch && Body.Stance == ArcCrawlerStance.Walking)
        {
            _climb.Works = true;
            Body.Climb(perch);
        }

        if (Body.Stance == ArcCrawlerStance.Flying)
        {
            _flewAt = now;
        }

        if (!_jump.Busy && !_drop.Busy && !_climb.Busy)
        {
            Choose(now, situation);
        }
    }

    /// <summary>The velocity that takes a jump from a place to a target, as far as the speeds and the angle allow.</summary>
    /// <param name="from">Where it takes off.</param>
    /// <param name="up">Its up there.</param>
    /// <param name="target">The point it aims at.</param>
    /// <param name="gravity">How fast it falls faster, in centimetres per second squared.</param>
    /// <param name="profile">How it jumps.</param>
    /// <returns>The velocity, in centimetres per second.</returns>
    internal static Double3 TakeOff(Double3 from, Double3 up, Double3 target, double gravity, ArcPounceProfile profile)
    {
        Double3 way = target - from;
        double distance = way.Length();
        double speed = Math.Clamp((distance + (Math.Max(way.Z, 0) * 1.1)) / profile.FlightSeconds, profile.MinSpeed, profile.MaxSpeed);
        double seconds = distance / speed;
        Double3 level = way with { Z = 0 };
        double angle = Math.Atan2(way.Z + (0.5 * gravity * seconds * seconds), level.Length());
        Double3 direction = (ArcHoverMath.SafeNormal(level) * Math.Cos(angle)) + (ArcHoverMath.Up * Math.Sin(angle));
        double off = Math.Acos(Math.Clamp(Double3.Dot(direction, up), -1, 1)) * 180 / Math.PI;
        Double3 axis = Double3.Cross(up, direction);
        if (off > profile.MaxAngle && axis.LengthSquared() > 1e-9)
        {
            direction = ArcHoverMath.RotateAngleAxis(up, profile.MaxAngle, axis.Normalized());
        }

        return direction * speed;
    }

    private Double3 TakeOff(ArcPounceSituation situation)
    {
        Double3 target = Double3.From(situation.Feet) + (Double3.From(situation.Velocity) * _profile.FlightSeconds);
        return TakeOff(Body.At, Body.Up, target with { Z = target.Z + _profile.TargetHeight }, _gravity, _profile);
    }

    // What it starts next, once nothing runs that moves it.
    private void Choose(double now, ArcPounceSituation situation)
    {
        bool perched = Body.Stance == ArcCrawlerStance.Perched;
        if (Held != 0 || (!perched && Body.Stance != ArcCrawlerStance.Walking))
        {
            _waitsSince = null;
            return;
        }

        if (situation.Alertness != ArcAiState.Combat || situation.Target == 0)
        {
            _waitsSince = null;
            if (_climb.Idle && _ground.ClimbsTo is { } perch)
            {
                _climbsTo = perch;
                _climb.Start(now, 0, default);
            }

            return;
        }

        double distance = (Double3.From(situation.Feet) - Body.At).Length();
        if (_jump.Idle && situation.Visible && now - situation.SensedAt <= _profile.SensedSeconds && distance >= _profile.MinDistance && distance <= _profile.MaxDistance)
        {
            _waitsSince = null;
            _jump.Start(now, situation.Target, situation.Feet);
            return;
        }

        _waitsSince ??= now;
        if (perched && _drop.Idle && now - _waitsSince >= _profile.DropSeconds)
        {
            _drop.Start(now, situation.Target, situation.Feet);
        }
    }

    // Reaches for players while it flies; holds on to one it reached.
    private void Grab(double now, WorldArc arc, ArcPounceSituation situation, Func<IReadOnlyList<ArcSensedPlayer>>? players, IArcGrabs? grabs)
    {
        if (Held != 0 && grabs is not null)
        {
            ArcSensedPlayer? held = Find(players, Held);
            if (held is not { } carrier || !grabs.Holds(arc, Held) || now - _heldSince >= _profile.Grab.MaxSeconds)
            {
                LetGo(arc, grabs);
            }
            else
            {
                Cling(carrier);
                Bite(now, arc, grabs);
            }
        }

        if (_grab.Idle)
        {
            if (Held == 0 && grabs is not null && _jump.Target != 0 && now - _flewAt <= GrabAfterLandingSeconds)
            {
                _grab.Start(now, _jump.Target, situation.Feet);
            }

            return;
        }

        if (!_grab.Update(now, Held == 0) || grabs is null || Reached(players) is not { } reached || !grabs.Grab(arc, reached.Target))
        {
            return;
        }

        (_grab.Works, Held, _heldSince, _biteAt) = (true, reached.Target, now, now);
        _side = ArcHoverMath.SafeNormal2D(Body.At - Double3.From(reached.Location));
        _side = _side == default ? new Double3(1, 0, 0) : _side;
        Cling(reached);
        Bite(now, arc, grabs);
    }

    private void Bite(double now, WorldArc arc, IArcGrabs grabs)
    {
        for (; _biteAt <= now + TimeTolerance; _biteAt += s_biteSeconds)
        {
            grabs.Bite(arc, Held, Body.At.ToVector3D());
        }
    }

    // The player nearest to its way around now, or null when none is within its reach.
    private ArcSensedPlayer? Reached(Func<IReadOnlyList<ArcSensedPlayer>>? players)
    {
        ArcSensedPlayer? nearest = null;
        double least = _profile.Grab.Reach + _profile.Grab.PlayerRadius;
        foreach (ArcSensedPlayer player in players?.Invoke() ?? [])
        {
            if (!player.Perceivable)
            {
                continue;
            }

            for (int place = 0; place < GrabPlaces; place++)
            {
                Double3 at = Body.At + (Body.Velocity * (GrabReachSeconds * ((2.0 * place / (GrabPlaces - 1)) - 1)));
                Double3 feet = Double3.From(player.Location);
                double low = Math.Min(_profile.Grab.PlayerRadius, _profile.Grab.PlayerHeight / 2);
                Double3 body = feet with { Z = Math.Clamp(at.Z, feet.Z + low, feet.Z + _profile.Grab.PlayerHeight - low) };
                double distance = (at - body).Length();
                if (distance <= least)
                {
                    (nearest, least) = (player, distance);
                }
            }
        }

        return nearest;
    }

    // Hangs on the player's side it came from, its belly to them and its head up.
    private void Cling(ArcSensedPlayer player)
    {
        Double3 at = Double3.From(player.Location) + (_side * _profile.Grab.HoldDistance) + (ArcHoverMath.Up * _profile.Grab.HoldHeight);
        Body.Hold(at, _side, Double3.From(player.Velocity));
    }

    private void LetGo(WorldArc arc, IArcGrabs grabs)
    {
        ulong target = Held;
        Held = 0;
        grabs.Release(arc, target);
        if (Body.Stance == ArcCrawlerStance.Held)
        {
            Body.Launch((_side + ArcHoverMath.Up) * _profile.Grab.LetGoSpeed);
        }
    }

    private void Halt(double now, WorldArc arc, IArcGrabs? grabs)
    {
        if (Held != 0 && grabs is not null)
        {
            LetGo(arc, grabs);
        }

        _grab.Halt(now);
        _jump.Halt(now);
        _drop.Halt(now);
        _climb.Halt(now);
    }

    private static ArcSensedPlayer? Find(Func<IReadOnlyList<ArcSensedPlayer>>? players, ulong target)
    {
        foreach (ArcSensedPlayer player in players?.Invoke() ?? [])
        {
            if (player.Target == target)
            {
                return player;
            }
        }

        return null;
    }
}
