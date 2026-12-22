using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Actors;

/// <summary>
/// How an ARC on its body meets other ARCs: a contact moves and pushes its centre of mass. Without a pilot it then holds a
/// little aside of where the contact left it, so that two do not keep bumping as they recover; a wreck can come to rest on
/// another.
/// </summary>
public sealed partial class ArcHitFlight : IArcPushable
{
    // How far away from the other ARC it then holds (centimetres).
    private const double HoldAside = 60;

    // After touching another ARC it counts as leaning on it for this long (seconds).
    private const double LeaningSeconds = 0.1;

    // Steps its last advance ran. Its pose starts from the step before last: of several steps in one advance, none but the
    // last is clear of the other ARCs, so a contact then moves that one too, as it does before its first step.
    private int _stepsAdvanced;

    private double _leanedAt = double.NegativeInfinity;
    private Double3 _steppedFrom;
    private double _steppedSpeed;

    Double3 IArcPushable.Center => _controller.Body.PositionVector;

    Double3 IArcPushable.Motion => _controller.Body.VelocityVector;

    Double3 IArcPushable.Shift(Double3 by)
    {
        ArcRigidBody body = _controller.Body;
        Double3 from = body.PositionVector;
        Double3 move = Swept(from, by);
        body.Position = (from + move).ToVector3D();
        if (_stepsAdvanced != 1)
        {
            _previousLocation += move;
        }

        Touched(by);
        return move;
    }

    void IArcPushable.Push(Double3 change, bool knocked)
    {
        ArcRigidBody body = _controller.Body;
        body.Velocity = (body.VelocityVector + change).ToVector3D();
        Touched(change);
        if (knocked)
        {
            _lastHitAt = _time;
        }
    }

    private void Touched(Double3 away)
    {
        Asleep = false;
        _leanedAt = _time;
        if (Pilot is not null)
        {
            return;
        }

        Double3 at = _controller.Body.PositionVector;
        _hold = at + Swept(at, ArcHoverMath.SafeNormal(away) * HoldAside);
    }

    // How much of a move the map lets it make.
    private Double3 Swept(Double3 from, Double3 by)
    {
        double length = by.Length();
        return length > 0 && _collision?.SweepSphere(from.ToVector3D(), (from + by).ToVector3D(), _radius, Channel, CollisionComplexity.Simple) is { StartPenetrating: false } hit
            ? by * (Math.Max(0, hit.Distance - ContactGap) / length)
            : by;
    }

    // Whether it leans on another ARC.
    private bool Leaning => _time - _leanedAt <= LeaningSeconds;

    // How fast it moves for coming to rest: leaning on another ARC, which holds it up only between its steps, how far it
    // came from one step to the next.
    private double RestingSpeed(double speed) => Leaning ? _steppedSpeed : speed;

    // Notes where a step starts.
    private void Stepping(Double3 from)
    {
        _steppedSpeed = (from - _steppedFrom).Length() / _stepSeconds;
        _steppedFrom = from;
    }
}
