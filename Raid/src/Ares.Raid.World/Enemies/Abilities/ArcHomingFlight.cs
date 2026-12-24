using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// The way of a missile that finds its target by itself (<see cref="ArcHoming"/>). It climbs the way it left until it falls,
/// locks on to its target and homes in on it, faster than it climbed. It explodes at the first thing or player in its way. One
/// that passed its target, or flew too long, goes on without one.
/// </summary>
internal sealed class ArcHomingFlight : IArcMissileFlight
{
    private const double StepSeconds = 1.0 / 60;

    private readonly ArcHoming _homing;
    private readonly ArcTargetBody _body;
    private readonly CollisionWorld? _collision;
    private readonly ulong _target;
    private readonly double _gravityZ;

    // Where its target was when it was last perceivable, and where it was last seen when the missile was fired.
    private Double3 _known;
    private readonly Double3 _lastSeen;
    private Double3 _at;
    private Double3 _velocity;
    private int _steps;

    // Time since its highest point, since it last looked for a free way, and since it locked on.
    private double _falling;
    private double _looksIn;
    private double _locked;

    // Where it homes in on once it no longer follows its target; null while it does.
    private Double3? _place;
    private bool _hasTarget;
    private bool _turnsBack = true;
    private double _push;
    private bool _shot;

    /// <summary>Launches a missile.</summary>
    /// <param name="homing">How it finds its target.</param>
    /// <param name="speed">How fast it leaves, and the fastest it flies before it locks on, in centimetres per second.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <param name="body">The size of a player's capsule.</param>
    /// <param name="start">Where from, in world centimetres.</param>
    /// <param name="direction">Which way (unit).</param>
    /// <param name="target">The target component.</param>
    /// <param name="lastSeen">Where its ARC knows the middle of the target to be.</param>
    /// <param name="collision">The map's collision; null for nothing in the way.</param>
    public ArcHomingFlight(ArcHoming homing, double speed, double gravityScale, ArcTargetBody body, Vector3D start, Vector3D direction, ulong target, Vector3D lastSeen, CollisionWorld? collision)
    {
        (_homing, _body, _target, _collision) = (homing, body, target, collision);
        _gravityZ = ArcHoverTuning.GravityZ * gravityScale;
        _at = Double3.From(start);
        _velocity = Double3.From(direction) * speed;
        _known = _lastSeen = Double3.From(lastSeen);
        _push = homing.Acceleration;
        MaxSpeed = speed;
    }

    /// <inheritdoc />
    public Vector3D Location => _at.ToVector3D();

    /// <inheritdoc />
    public Vector3D Velocity => _velocity.ToVector3D();

    /// <summary>The fastest it flies now, in centimetres per second.</summary>
    public double MaxSpeed { get; private set; }

    /// <summary>Whether it locked on to its target.</summary>
    public bool Locked { get; private set; }

    /// <summary>Someone shot it: it explodes where it is.</summary>
    public void Shoot() => _shot = true;

    /// <inheritdoc />
    public MissileEnd? Advance(double seconds, IReadOnlyList<ArcSensedPlayer> players)
    {
        if (_shot)
        {
            return new MissileEnd(_steps * StepSeconds, Location, ArcHoverMath.Up.ToVector3D(), MissileEnding.Exploded);
        }

        foreach (ArcSensedPlayer found in players.Where(player => player.Target == _target && player.Perceivable))
        {
            _known = Double3.From(found.Location with { Z = found.Location.Z + _body.MiddleHeight });
        }

        int due = (int)((Math.Min(seconds, ArcWeaponDefaults.MissileLifetime) / StepSeconds) + 1e-6);
        for (; _steps < due; _steps++)
        {
            Steer();
            Double3 next = _at + (_velocity * StepSeconds);
            if (Met(next, players) is { } met)
            {
                double length = (next - _at).Length();
                double share = length > 0 ? ArcRoutes.Distance(Location, met.Point) / length : 0;
                _at = Double3.From(met.Point);
                return new MissileEnd((_steps + Math.Min(share, 1)) * StepSeconds, met.Point, met.Normal, MissileEnding.Exploded);
            }

            _at = next;
        }

        return seconds >= ArcWeaponDefaults.MissileLifetime ? new MissileEnd(ArcWeaponDefaults.MissileLifetime, Location, default, MissileEnding.Gone) : null;
    }

    // One step of its movement: whether it locks on or lets go of its target, then its velocity.
    private void Steer()
    {
        if (Locked)
        {
            Follow();
        }
        else if (_velocity.Z <= 0)
        {
            _falling += StepSeconds;
            _looksIn -= StepSeconds;
            LockOn();
        }

        if (_hasTarget)
        {
            Double3 way = (_place ?? _known) - _at;
            double distance = way.Length();
            Double3 toward = way.Normalized();
            if (distance < _homing.ReachedDistance)
            {
                _turnsBack = false;
            }

            if (_turnsBack || Double3.Dot(toward, _velocity) >= 0)
            {
                // What does not lead to its target it takes back, but only so much at a time.
                Double3 aside = _velocity - (toward * Double3.Dot(toward, _velocity));
                double off = aside.Length();
                double back = Math.Min(off, _push * ArcHomingDefaults.CorrectionShare * StepSeconds);
                _velocity = _velocity + (toward * (_push * StepSeconds)) - (off > 0 ? aside * (back / off) : default);
                Limit();
                return;
            }

            _hasTarget = false;
        }

        _velocity = _velocity + (_velocity.Normalized() * (_push * StepSeconds)) + new Double3(0, 0, _gravityZ * StepSeconds);
        Limit();
    }

    private void Limit()
    {
        double speed = _velocity.Length();
        _velocity = speed > MaxSpeed ? _velocity * (MaxSpeed / speed) : _velocity;
    }

    // Past its highest point it locks on when it is low, to where its target was last seen, or once it has a free way.
    private void LockOn()
    {
        if (_falling < _homing.LockSeconds)
        {
            return;
        }

        if (_collision is not null)
        {
            if (_collision.GroundHeight(_at.X, _at.Y, _at.Z, _homing.LockHeight, CollisionChannelMask.Of(GameCollisionChannels.Minion)) is not null
                || (_falling > ArcHomingDefaults.LookSeconds && _at.Z - _known.Z < _homing.LockHeightOverTarget))
            {
                _place = _lastSeen;
            }
            else if (_looksIn > 0)
            {
                return;
            }
            else
            {
                _looksIn = ArcHomingDefaults.LookSeconds;
                Double3 way = _known - _at;
                Double3 from = _known - (way.Normalized() * Math.Min(way.Length(), ArcHomingDefaults.LookDistance));
                if (_collision.SweepSphereOut(from.ToVector3D(), _known.ToVector3D(), ArcHomingDefaults.LookRadius, ArcWeaponDefaults.BulletTraceChannel, CollisionComplexity.Simple) is not null)
                {
                    return;
                }
            }
        }

        (Locked, _hasTarget, MaxSpeed, _push) = (true, true, _homing.LockSpeed, _homing.LockAcceleration);
    }

    // Shortly before it arrives it no longer follows its target; after a while it no longer turns back and its push fades.
    private void Follow()
    {
        _locked += StepSeconds;
        if (_place is null && _locked > ArcHomingDefaults.FollowSeconds)
        {
            Double3 way = _known - _at;
            if (way.Length() / Math.Max(Math.Abs(Double3.Dot(way.Normalized(), _velocity)), 1) < _homing.FinalSeconds)
            {
                _place = _known;
            }
        }

        _turnsBack &= _locked <= ArcHomingDefaults.TurnBackSeconds;
        if (_locked <= ArcHomingDefaults.FadeAfterSeconds)
        {
            return;
        }

        double faded = Math.Min((_locked - ArcHomingDefaults.FadeAfterSeconds) / ArcHomingDefaults.FadeSeconds, 1);
        _push = _homing.LockAcceleration * (1 - faded);
        _hasTarget &= faded < 1;
    }

    // The first thing or player on its way to a place.
    private (Vector3D Point, Vector3D Normal)? Met(Double3 next, IReadOnlyList<ArcSensedPlayer> players)
    {
        Double3 way = next - _at;
        double nearest = way.Length();
        (Vector3D Point, Vector3D Normal)? met = null;
        if (nearest > 0 && _collision?.Raycast(Location, way.ToVector3(), nearest, ArcWeaponDefaults.BulletTraceChannel, CollisionComplexity.Complex) is { } hit)
        {
            nearest = hit.Distance;
            met = (hit.Point, new Vector3D(hit.Normal.X, hit.Normal.Y, hit.Normal.Z));
        }

        foreach (ArcSensedPlayer player in players.Where(static player => player.Perceivable))
        {
            if (ArcGunnery.CapsuleEntry(Location, next.ToVector3D(), player.Location with { Z = player.Location.Z + _body.MiddleHeight }, _body.Radius, _body.HalfHeight) is not { } entry)
            {
                continue;
            }

            double distance = ArcRoutes.Distance(Location, entry.Point);
            if (distance > nearest)
            {
                continue;
            }

            nearest = distance;
            met = (entry.Point, entry.Normal);
        }

        return met;
    }
}
