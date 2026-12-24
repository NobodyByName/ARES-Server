using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// How an idle flight meets other ARCs: it gives way to those it is about to meet, pauses beside one that holds the point
/// it heads for, and carries on from where a contact pushed it.
/// </summary>
public sealed partial class ArcFlight : IArcPushable
{
    // Steps its last advance ran. Its pose starts from the step before last: of several steps in one advance, none but the
    // last is clear of the other ARCs, so a contact then moves that one too, as it does before its first step.
    private int _stepsAdvanced;

    // Pausing beside another ARC it flies at most this many times the distance left (per second): that place moves with the
    // other ARC, so it cannot always brake for it in time.
    private const double BesideResponse = 3;
    private bool _pausesBeside;

    // Because of other ARCs it changes its velocity by at most this much per step (cm/s), less than it turns by itself.
    private const double GentleChange = 30;

    // How much a contact in its way moves it to its left (cm/s).
    private const double SlipChange = 20;

    /// <summary>How it gives way to other ARCs, or null to fly as if it were alone.</summary>
    internal ArcAvoidance? Avoidance { get; set; }

    Double3 IArcPushable.Center => _position;

    Double3 IArcPushable.Motion => _flightVelocity;

    bool IArcPushable.Asleep => false;

    /// <summary>Starts it somewhere else than at its home point, before it first moves.</summary>
    /// <param name="location">Where, in world centimetres.</param>
    internal void StartAt(Vector3D location)
    {
        _position = Double3.From(location);
        (_previousPosition, _progressFrom, _target, _aim) = (_position, _position, _position, _position);
    }

    Double3 IArcPushable.Shift(Double3 by)
    {
        Double3 move = Collide(by, Solid);
        if (move.Z < 0)
        {
            move = move with { Z = Math.Min(0, Math.Max(move.Z, Floor(_position + move) - _position.Z)) };
        }

        _position += move;
        if (_stepsAdvanced != 1)
        {
            _previousPosition += move;
        }

        // Held up on its way it slips past to its left, as the other one does, so that two do not lean on each other.
        Double3 ahead = ArcHoverMath.SafeNormal(_aim - _position);
        if (_dwellUntil is null && Double3.Dot(by, ahead) < 0)
        {
            _velocity += ArcHoverMath.SafeNormal(Double3.Cross(ahead, ArcHoverMath.Up)) * SlipChange;
        }

        return move;
    }

    void IArcPushable.Push(Double3 change, bool knocked)
    {
        _velocity += change;
        _flightVelocity += change;
        // It speeds up again from what is left of its speed the way it was going.
        Double3 ahead = ArcHoverMath.SafeNormal(_aim - _position);
        (_speed, _acceleration) = (Math.Clamp(Double3.Dot(_velocity, ahead), 0, _speed), 0);
    }

    // The velocity it flies at in place of the one it wants, to give way to other ARCs.
    private Double3 GiveWay(Double3 desired) => Avoidance?.Steer(_position, desired, _profile.CruiseSpeed, StepSeconds, Solid) ?? desired;

    private static Double3 Gently(Double3 change) => change.Length() is var length and > GentleChange ? change * (GentleChange / length) : change;

    // What it collides with now: along its route it flies through foliage.
    private CollisionWorld? Solid => _dwellUntil is null && _legEnd is not null ? _solid : _collision;
}
