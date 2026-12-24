using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// One leap of a rolling ARC at its target (<see cref="ArcLeapProfile"/>), followed from the moment it wants to leap until
/// it is back on the ground. A ball that bumps along may be too high off the ground just then, so it tries again at every
/// update for as long as it is given. Once it is over it tells how it went, for the raid's log.
/// </summary>
/// <param name="ball">The ARC's ball.</param>
/// <param name="profile">How it leaps.</param>
public sealed class ArcLeap(ArcRoller ball, ArcLeapProfile profile)
{
    private const double ToDegrees = 180 / Math.PI;

    private double? _wantedAt;
    private double? _tookOffAt;
    private double _distance;
    private double _rise;
    private Double3 _from;
    private Double3 _floor;
    private bool _bumped;

    /// <summary>The ball that leaps.</summary>
    public ArcRoller Ball { get; } = ball;

    /// <summary>It ran into someone.</summary>
    public void Bump() => _bumped = true;

    /// <summary>Takes off if it has not yet and can, or follows the leap.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="target">Where its target is, in world centimetres.</param>
    /// <param name="mayTakeOff">Whether it may still take off.</param>
    /// <param name="dead">Whether the ARC is a wreck.</param>
    /// <returns>How it went, once it is over; null until then.</returns>
    public string? Update(double now, Vector3D target, bool mayTakeOff, bool dead)
    {
        _wantedAt ??= now;
        if (_tookOffAt is not { } start)
        {
            if (!mayTakeOff)
            {
                return Text($"did not take off: too high off the ground for {now - _wantedAt:0.00} s");
            }

            (_from, _floor, _distance) = (Ball.Center, Ball.Floor, ArcRoutes.Distance(Ball.Location, target));
            if (Ball.Leap(target, profile.ForwardSpeed, profile.UpSpeed))
            {
                _tookOffAt = now;
            }

            return null;
        }

        Double3 moved = Ball.Center - _from;
        _rise = Math.Max(_rise, Double3.Dot(moved, _floor));
        if (Ball.Leaping && !dead)
        {
            return null;
        }

        double level = (moved with { Z = 0 }).Length();
        return Text($"leapt at its target {_distance / 100:0.0} m away, {profile.ForwardSpeed:0} cm/s forward and {profile.UpSpeed:0} cm/s up from ground sloping {Math.Acos(Math.Clamp(_floor.Z, -1, 1)) * ToDegrees:0} degrees: rose {_rise:0} cm off the ground, went {level:0} cm along and {moved.Z:0} cm up in {now - start:0.00} s, {(_bumped ? "ran into a player" : "met no one")}{(dead ? ", destroyed on the way" : "")}");
    }

    private static string Text(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);
}
