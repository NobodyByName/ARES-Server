using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The steering of an engaged ARC (<see cref="ArcEngagedFlight"/>) for one step of its controller: from the point it heads
/// for, it plans a velocity and a heading its hover controller (<see cref="ArcHoverController"/>) can follow without
/// swinging back and forth. Its planned velocity heads for the point at the leg's top speed, slowing down to stop there
/// (no faster than it can brake, and in proportion to the distance once close, so it settles instead of hunting around
/// the point) and climbing no faster than its climb speed; the velocity follows that within its acceleration, the
/// acceleration within its jerk. It is cut where it would run into something (<see cref="ArcFlightSafety.Brake"/>). Its
/// controller follows a point the planned velocity carries along, led by the lean its drag needs at that velocity. Its
/// heading turns to the one wanted within a top yaw rate and yaw acceleration, slowing down to stop on it, led by what its
/// controller lags behind a turning heading. Its controller's movement speed blends from the engaged one to the transit one
/// with its planned speed.
/// </summary>
internal sealed class ArcEngagedPilot
{
    private const double ToRadians = Math.PI / 180;

    // How fast (per second) its planned velocity closes on the velocity it wants, within its acceleration.
    private const double VelocityResponse = 4;

    // It plans to stop at a point braking at this share of its acceleration.
    private const double BrakingShare = 0.6;

    // The point its planned velocity carries along, which its controller follows, stays within this distance (cm) of it,
    // and is drawn back to it at this rate (per second).
    private const double MaxLag = 100;
    private const double ReferenceLeak = 1.5;

    // How hard (per second, and per second squared) its horizontal acceleration makes up a velocity behind its planned
    // velocity and a distance behind the point that velocity carries along: firmly while it hovers or stops (the lesser of
    // its planned and wanted speeds below the first speed, cm/s), gently once under way (from the second), blended between. Its controller leans late, so firm corrections
    // under way make it swing, while gentle ones at a hover let it sway.
    private const double VelocityGain = 2;
    private const double PositionGain = 0.3;
    // At a hover these must reject the delayed lean and independent thruster noise before they become a limit cycle.
    private const double HoverVelocityGain = 13;
    private const double HoverPositionGain = 2.5;
    private const double HoverBelow = 50;
    private const double MovingAbove = 300;

    // Those corrections ask for at most this acceleration (cm/s²) unless it avoids something: a firm correction of a large
    // error leans it fully, and its late lean then swings it back and forth.
    private const double MaxCorrection = 150;

    // How fast (per second) its heading closes on the one wanted near it, within its yaw rate and acceleration.
    private const double YawResponse = 3;

    // How fast (per second) its yaw rate makes up how far its body's heading lags behind its heading.
    private const double HeadingResponse = 3;

    private readonly ArcEngagementProfile _settings;
    private readonly ArcFlightSafety? _safety;
    private readonly ArcHoverSpeed _hoverSpeed;
    private readonly ArcHoverSpeed _transitSpeed;
    private readonly double _stepSeconds;
    private readonly double _lookAhead;
    private readonly double _damping;

    private Double3 _planned;
    private Double3 _acceleration;
    private Double3 _reference;
    private double _heading;
    private double _headingRate;

    // Whether it cut its planned velocity short of something this step, and the velocity it wanted.
    private bool _avoiding;
    private Double3 _wanted;

    /// <summary>Starts steering an ARC from where it is.</summary>
    /// <param name="profile">How it moves.</param>
    /// <param name="safety">What keeps it clear of the world, or null.</param>
    /// <param name="location">Its actor's location, in world centimetres.</param>
    /// <param name="velocity">Its velocity, in cm/s.</param>
    /// <param name="yaw">Its heading, in degrees.</param>
    public ArcEngagedPilot(ArcMovementProfile profile, ArcFlightSafety? safety, Double3 location, Double3 velocity, double yaw)
    {
        _settings = profile.Engagement;
        _safety = safety;
        ArcPhysicsProfile physics = profile.Physics;
        _hoverSpeed = Speed(physics.Speeds[_settings.HoverSpeed]);
        _transitSpeed = Speed(physics.Speeds[_settings.TransitHoverSpeed]);
        ArcHoverTuning tuning = ArcHoverTuning.From(physics);
        _stepSeconds = tuning.StepSeconds;
        _lookAhead = Math.Max(physics.MinLookAhead, 1);
        _damping = physics.LinearDamping;
        (_planned, _reference, _heading) = (velocity, location, yaw);
    }

    /// <summary>How it gives way to other ARCs, or null to fly as if it were alone.</summary>
    public ArcAvoidance? Avoidance { get; set; }

    /// <summary>The map's collision, which it does not give way into, or null.</summary>
    public CollisionWorld? Map { get; init; }

    /// <summary>
    /// Whether it backs out of a tight spot (<see cref="ArcWayOut"/>): it then corrects as firmly as when it avoids
    /// something, or the lean a broken thruster gives it keeps it pressed against what it means to leave.
    /// </summary>
    public bool BacksOut { get; set; }

    /// <summary>The velocity it plans to fly at, in cm/s.</summary>
    public Double3 Planned => _planned;

    /// <summary>What steers its controller this step.</summary>
    /// <param name="location">Its actor's location, in world centimetres.</param>
    /// <param name="velocity">Its body's velocity, in cm/s.</param>
    /// <param name="yaw">Its body's heading, in degrees.</param>
    /// <param name="aim">The point it heads for now (on a path, a point ahead on it), or null to brake to a stop.</param>
    /// <param name="remaining">How far it has left to fly to the end of its leg, in centimetres.</param>
    /// <param name="drift">The velocity of the leg's end, which it keeps up with, in cm/s.</param>
    /// <param name="facing">The heading it turns to, in degrees, or null to keep its heading.</param>
    /// <param name="cap">Its top speed for the leg, in cm/s.</param>
    public ArcHoverInput Steer(Double3 location, Double3 velocity, double yaw, Double3? aim, double remaining, Double3 drift, double? facing, double cap)
    {
        Double3 wanted = default;
        if (aim is { } point)
        {
            Double3 toAim = point - location;
            double length = toAim.Length();
            double braking = BrakingShare * _settings.Acceleration;
            double speed = Math.Min(cap, Math.Min(Math.Sqrt(2 * braking * remaining), _settings.ArrivalResponse * remaining));
            wanted = (length > 1 ? toAim * (speed / length) : default) + drift;
            double fastest = Math.Max(cap, _settings.MaxDashSpeed);
            if (wanted.Length() > fastest)
            {
                wanted *= fastest / wanted.Length();
            }

            double climb = _settings.MaxClimbSpeed;
            wanted = wanted with { Z = Math.Clamp(wanted.Z, -climb, climb) };
        }

        wanted = Avoidance?.Steer(location, wanted, cap, _stepSeconds, Map) ?? wanted;
        _wanted = wanted;
        Plan(location, velocity, wanted);
        // It follows a point its planned velocity carries along, so it keeps up with that velocity against its drag, kept
        // near it so that a hit or a wall does not leave it far behind, and drawn back to it over time so that it does not
        // make up a lag long gone (after braking, it would overshoot).
        _reference += (_planned * _stepSeconds) + ((location - _reference) * (ReferenceLeak * _stepSeconds));
        Double3 lag = _reference - location;
        if (lag.Length() > MaxLag)
        {
            _reference = location + (lag * (MaxLag / lag.Length()));
        }

        ArcHoverSpeed speedProfile = Blend(_planned.Length(), cap);
        Double3 destination = Destination(location, velocity, speedProfile);
        Turn(facing);
        double behind = Math.IEEERemainder(_heading - yaw, 360);
        double most = _settings.MaxYawRate * 1.5;
        double yawRate = Math.Clamp(_headingRate + (HeadingResponse * behind), -most, most);
        return new ArcHoverInput(destination.ToVector3D(), _heading, speedProfile, _planned.Length() > 1, _settings.YawRateResponse, yawRate);
    }

    // Moves its planned velocity toward the one wanted within its acceleration and jerk, then cuts it short of what it would
    // run into, along its planned velocity and along the velocity its body has (which lags behind): when its body heads into
    // something faster than it can brake from, its planned velocity heads away by the excess, and it corrects firmly.
    private void Plan(Double3 location, Double3 velocity, Double3 wanted)
    {
        Double3 target = (wanted - _planned) * VelocityResponse;
        double most = _settings.Acceleration;
        if (target.Length() > most)
        {
            target *= most / target.Length();
        }

        Double3 change = target - _acceleration;
        double jerk = _settings.Jerk * _stepSeconds;
        _acceleration = change.Length() <= jerk ? target : _acceleration + (change * (jerk / change.Length()));
        _planned += _acceleration * _stepSeconds;
        _avoiding = false;
        if (_safety is null)
        {
            return;
        }

        double braking = BrakingShare * most;
        Double3 safe = _safety.Brake(location, _planned, braking, _settings.ReactionSeconds);
        if (safe != _planned)
        {
            Cut(_planned - safe, 0);
        }

        Double3 heading = _safety.Brake(location, velocity, braking, _settings.ReactionSeconds);
        if (heading == velocity)
        {
            return;
        }

        Double3 excess = velocity - heading;
        Cut(excess, Double3.Dot(heading, excess * (1 / excess.Length())) - excess.Length());
    }

    // Cuts the part of its planned velocity along a direction (of a cut) down to a speed, and stops it speeding up that way.
    private void Cut(Double3 cut, double allowed)
    {
        Double3 into = cut * (1 / cut.Length());
        double planned = Double3.Dot(_planned, into);
        if (planned > allowed)
        {
            _planned -= into * (planned - allowed);
        }

        _acceleration -= into * Math.Max(0, Double3.Dot(_acceleration, into));
        _avoiding = true;
    }

    // Turns its heading toward the one wanted (or keeps it) at a yaw rate that grows with the turn left, within its top yaw
    // rate and its yaw acceleration.
    private void Turn(double? facing)
    {
        double left = facing is { } wanted ? Math.IEEERemainder(wanted - _heading, 360) : 0;
        double rate = Math.Sign(left) * Math.Min(_settings.MaxYawRate, Math.Min(Math.Sqrt(2 * _settings.YawAcceleration * Math.Abs(left)), YawResponse * Math.Abs(left)));
        double step = _settings.YawAcceleration * _stepSeconds;
        _headingRate = Math.Clamp(rate, _headingRate - step, _headingRate + step);
        _heading = Math.IEEERemainder(_heading + (_headingRate * _stepSeconds), 360);
    }

    // The controller speed for a planned speed: the engaged one up to its reposition speed, the transit one from its
    // transit speed (when the leg allows it), blended between.
    private ArcHoverSpeed Blend(double speed, double cap)
    {
        double low = _settings.RepositionSpeed;
        double high = Math.Min(cap, _settings.TransitSpeed);
        double share = high > low ? Math.Clamp((speed - low) / (high - low), 0, 1) : 0;
        return new ArcHoverSpeed(Lerp(_hoverSpeed.MaxLean, _transitSpeed.MaxLean, share), Lerp(_hoverSpeed.RotationSpeed, _transitSpeed.RotationSpeed, share),
            Lerp(_hoverSpeed.AdditionalForce, _transitSpeed.AdditionalForce, share));
    }

    // The destination for its controller this step. Level, its controller leans and pushes toward its aim about in
    // proportion to the aim's distance up to its look-ahead, where it gives its speed's full horizontal acceleration; the
    // aim is set for the acceleration its planned flight needs: the planned acceleration, what makes up for its drag at
    // the planned velocity, and gentle corrections toward the planned velocity and the point the planned velocity carries
    // along. Upright, its controller climbs toward a point that point leads by.
    private Double3 Destination(Double3 location, Double3 velocity, ArcHoverSpeed speed)
    {
        double full = (-ArcHoverTuning.GravityZ * Math.Tan(speed.MaxLean * ToRadians)) + (ArcHoverTuning.BodyMassUnderestimationFactor * speed.AdditionalForce);
        double pace = Math.Min(_planned.Length(), _wanted.Length());
        bool firm = _avoiding || BacksOut;
        double moving = firm ? 0 : Math.Clamp((pace - HoverBelow) / (MovingAbove - HoverBelow), 0, 1);
        double velocityGain = Lerp(HoverVelocityGain, VelocityGain, moving);
        double positionGain = Lerp(HoverPositionGain, PositionGain, moving);
        Double3 correction = ((_planned - velocity) * velocityGain) + ((_reference - location) * positionGain);
        if (!firm && correction.Length() > MaxCorrection)
        {
            correction *= MaxCorrection / correction.Length();
        }

        Double3 wanted = _acceleration + (_planned * _damping) + correction;
        Double3 aim = full > 0 ? wanted * (_lookAhead / full) : default;
        const double Overshoot = ArcHoverTuning.OvershootVelocityTime;
        return new Double3(location.X + ((aim.X + (velocity.X * Overshoot)) / 2), location.Y + ((aim.Y + (velocity.Y * Overshoot)) / 2),
            _reference.Z + (_planned.Z * Overshoot / 2));
    }

    private static double Lerp(double from, double to, double share) => from + ((to - from) * share);

    private static ArcHoverSpeed Speed(ArcHoverSpeedProfile speed) => new(speed.MaxLean, speed.RotationSpeed, speed.AdditionalForce);
}
