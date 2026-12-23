using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>What an ARC's ram knows of the ARC and its target at an update.</summary>
/// <param name="Dead">Whether the ARC is a wreck.</param>
/// <param name="Free">Whether it may start: the parts of its ram work and it does nothing else that keeps it.</param>
/// <param name="Alertness">Its alertness (<see cref="ArcAiState.Alertness"/>).</param>
/// <param name="Target">Its target's component, 0 for none.</param>
/// <param name="TargetVisible">Whether it sees its target.</param>
/// <param name="TargetLocation">Where it takes its target to be, on the ground, in world centimetres.</param>
internal readonly record struct ArcRamSituation(bool Dead, bool Free, int Alertness, ulong Target, bool TargetVisible, Vector3D TargetLocation);

/// <summary>
/// One ARC's ram. Once each time it goes into combat, or again and again (<see cref="ArcRamProfile.Repeats"/>), it charges at
/// its target, as soon as it sees it in range with the way clear: it stops, faces the target and winds up, which is its
/// warning, and rolls straight at where the target is then and past it. The charge ends when it hits a player, when its time
/// is up, or when it is stopped, turned away or past its end; then it winds down, going after its target as before or keeping
/// away from it (<see cref="ArcRamProfile.AwayDistance"/>). One that keeps away also backs off from a target too near to
/// charge at, and charges once it is there.
/// </summary>
/// <param name="ram">The ram (game data).</param>
/// <param name="ability">Its capability.</param>
/// <param name="profile">When and how fast it charges.</param>
/// <param name="ground">What moves the ARC.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcRamming(ArcRam ram, ArcAbility ability, ArcRamProfile profile, ArcRolling ground, ArcCapabilitySequence sequence, ArcFireLog log)
{
    // Seconds between two looks at whether the way to its target is clear.
    private const double LookSeconds = 0.25;

    // From this age (seconds) on a charge ends early: when it is slower than this share of the fastest it was, this far
    // (centimetres) past its end, or turned away. Before, it is still gathering speed.
    private const double LeastSeconds = 1.5;
    private const double StalledShare = 0.3;
    private const double PastEnd = 100;

    // It goes to a place at least this much (centimetres) farther away than it needs to be to charge, and goes after its target for this long
    // (seconds) when it finds no way to more room.
    private const double SpareRoom = 80;
    private const double CorneredSeconds = 5;

    private readonly ArcAbilityRun _run = new(ability, ram.WindUpSeconds, ram.WindDownSeconds, sequence, log, ram.ReadySeconds);
    private bool _fighting;

    // It went into combat and has not charged since.
    private bool _eager;

    // It makes room between itself and a target that was too near to charge at.
    private bool _backsOff;
    private double _backsOffAgainAt = double.NegativeInfinity;
    private double _lookAt = double.NegativeInfinity;

    // Its charge: when and where it set out and which way, how far it goes, how fast it was, whether it is over, and whether
    // it goes faster than it otherwise would since.
    private double _startedAt;
    private double _updatedAt;
    private Double3 _from;
    private Double3 _way;
    private double _length;
    private double _fastest;
    private bool _over;
    private bool _rushes;

    /// <summary>The ram.</summary>
    public ArcRam Ram => ram;

    /// <summary>Whether it charges now.</summary>
    public bool Charging => ground.Charge is not null;

    /// <summary>Whether it keeps the ARC in its place: from its start to the charge.</summary>
    public bool HoldsStill => _run.Prepares;

    /// <summary>Whether it prepares, charges or still has the speed of its charge.</summary>
    public bool PreparesOrRushes => _run.Prepares || _rushes;

    /// <summary>Whether it neither runs nor winds down.</summary>
    public bool Idle => _run.Idle;

    /// <summary>The share of its damage it deals at its speed now.</summary>
    public double Share => ram.DamageBySpeed ? Math.Min(ground.Ball.Speed / profile.Gait.Speed, 1) : 1;

    /// <summary>Whether it is fast enough to hit someone.</summary>
    public bool Hits => Charging && ram.Hits && ground.Ball.Speed > ram.MinSpeed;

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    public void Update(double now, ArcRamSituation situation)
    {
        if (situation.Dead)
        {
            ground.Charge = null;
            _run.Halt(now);
            return;
        }

        bool fights = situation.Alertness == ArcAiState.Combat;
        (_eager, _fighting) = (fights && (_eager || !_fighting), fights);
        _rushes = Charging || (_rushes && ground.Ball.Speed > ground.ChaseSpeed);
        bool wants = _run.Idle && situation.Free && (_eager || (fights && profile.Repeats));
        _backsOff = wants && BacksOff(now, situation);
        ground.KeepsAway = profile.AwayDistance > 0 && (_run.WindsDown || _backsOff) ? new ArcRoom(profile.AwayDistance, profile.MinDistance + SpareRoom) : null;
        if (_run.Idle)
        {
            if (!wants || _backsOff || !Ready(now, situation))
            {
                return;
            }

            _eager = false;
            _run.Start(now, situation.Target, situation.TargetLocation);
            return;
        }

        if (Charging)
        {
            Follow(now, situation);
        }

        if (_run.Update(now, _over))
        {
            SetOff(now, situation);
        }
    }

    /// <summary>Ends the charge: it hit someone.</summary>
    public void End()
    {
        ground.Charge = null;
        _over = true;
    }

    // Whether it makes room before it charges: from when it sees its target too near until it is where it went, or can't get
    // there. It does not for a target too far above or below it to charge at from anywhere.
    private bool BacksOff(double now, ArcRamSituation situation)
    {
        if (_backsOff && ground.Cornered)
        {
            _backsOffAgainAt = now + CorneredSeconds;
        }

        if (profile.AwayDistance <= 0 || situation.Target == 0 || now < _backsOffAgainAt || !ground.Level(situation.TargetLocation))
        {
            return false;
        }

        return DistanceTo(situation) < profile.MinDistance ? _backsOff || situation.TargetVisible : _backsOff && ground.Withdraws;
    }

    private double DistanceTo(ArcRamSituation situation) => ((Double3.From(situation.TargetLocation) - ground.Ball.Center) with { Z = 0 }).Length();

    // Whether its target is in range, seen and straight ahead.
    private bool Ready(double now, ArcRamSituation situation)
    {
        if (situation.Target == 0 || !situation.TargetVisible || now < _lookAt)
        {
            return false;
        }

        double distance = DistanceTo(situation);
        if (distance < profile.MinDistance || distance > profile.MaxDistance)
        {
            return false;
        }

        _lookAt = now + LookSeconds;
        return ground.Straight(situation.TargetLocation);
    }

    // The charge starts, at where its target is now; without a target it does not work.
    private void SetOff(double now, ArcRamSituation situation)
    {
        Double3 to = (Double3.From(situation.TargetLocation) - ground.Ball.Center) with { Z = 0 };
        _run.Works = situation.Target != 0 && to != default;
        _over = !_run.Works;
        if (_over)
        {
            return;
        }

        (_startedAt, _updatedAt, _from, _way, _fastest) = (now, now, ground.Ball.Center, to.Normalized(), 0);
        _length = to.Length() + ram.Overshoot;
        ground.Charge = new ArcCharge((_from + (_way * _length)).ToVector3D(), profile.Gait);
        _rushes = true;
    }

    // Moves the end of the charge after the target, as fast as the ram lets it, and ends the charge when it is over.
    private void Follow(double now, ArcRamSituation situation)
    {
        Double3 to = (Double3.From(situation.TargetLocation) - _from) with { Z = 0 };
        if (situation.Target != 0 && to != default)
        {
            _length = to.Length() + ram.Overshoot;
            if (ram.TrackingSpeed > 0 && ground.Charge is { } charge)
            {
                Double3 end = Double3.From(charge.Destination);
                Double3 off = _from + (to.Normalized() * _length) - end;
                double most = ram.TrackingSpeed * (now - _updatedAt);
                ground.Charge = charge with { Destination = (off.Length() <= most ? end + off : end + (off.Normalized() * most)).ToVector3D() };
            }
        }

        _updatedAt = now;
        double speed = ground.Ball.Speed;
        _fastest = Math.Max(_fastest, speed);
        double passed = now - _startedAt;
        if (passed >= ram.MaxSeconds || (passed >= LeastSeconds && (speed < _fastest * StalledShare || (ground.Ball.Center - _from).Length() > _length + PastEnd || Turned())))
        {
            End();
        }
    }

    // Whether it goes another way than it set out.
    private bool Turned()
    {
        Double3 way = ArcHoverMath.SafeNormal2D(Double3.From(ground.Ball.Velocity));
        return way != default && Math.Acos(Math.Clamp(Double3.Dot(way, _way), -1, 1)) * 180 / Math.PI > ram.MaxTurnDegrees;
    }
}
