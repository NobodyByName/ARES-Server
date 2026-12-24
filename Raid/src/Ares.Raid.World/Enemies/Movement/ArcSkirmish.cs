using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Sight;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Where a crawling ARC with a gun goes in combat (<see cref="ArcSkirmishProfile"/>): it stands and shoots while it sees its
/// target in range, slips out of the target's sight after a burst, waits there, and looks for a place to shoot from again.
/// It only chooses the places; the ARC's gun decides when it fires, and its body goes there.
/// </summary>
/// <param name="profile">How it fights.</param>
/// <param name="eyeHeight">How far above the ground it sees from, in centimetres.</param>
/// <param name="places">Draws places on the ground.</param>
/// <param name="sight">Tells what is in sight.</param>
/// <param name="random">What it chooses with.</param>
internal sealed class ArcSkirmish(ArcSkirmishProfile profile, double eyeHeight, ArcGroundPlaces places, SightLines sight, Random random)
{
    // Places it looks at for one move.
    private const int Draws = 8;

    // It is there this near to a place, in centimetres.
    private const double Arrived = 50;

    private Move _move;
    private Double3 _place;
    private double? _until;
    private bool _fired;

    // Whether it stops on its way as soon as it has a clear shot.
    private bool _peeks;

    private enum Move
    {
        // It stands and shoots.
        Shoot,

        // It goes to where it can shoot from.
        Seek,

        // It goes to a hiding place.
        Slip,

        // It waits there.
        Hide,
    }

    /// <summary>Whether it stands to shoot: it does not on the way to a place or while it hides.</summary>
    public bool Shoots => _move == Move.Shoot;

    /// <summary>Its gun runs: once it stops, it moves on.</summary>
    public void Fires() => (_fired, _move) = (true, Move.Shoot);

    /// <summary>It no longer fights.</summary>
    public void Calm() => (_fired, _move, _until) = (false, Move.Shoot, null);

    /// <summary>Where it goes now.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="foot">Where it stands.</param>
    /// <param name="target">Where its target stands, as far as it knows.</param>
    /// <param name="seen">Whether it sees its target.</param>
    /// <param name="stuck">Whether it cannot get any nearer to the place it goes to.</param>
    /// <returns>The place, or null to stand and face its target.</returns>
    public Double3? Next(double now, Double3 foot, Double3 target, bool seen, bool stuck)
    {
        if (_fired)
        {
            _fired = false;
            MoveOn(now, foot, target);
        }

        bool clear = seen && LevelLength(target - foot) <= profile.MaxDistance;
        switch (_move)
        {
            case Move.Slip when stuck || LevelLength(_place - foot) <= Arrived || now >= _until:
                (_move, _until) = (Move.Hide, now + profile.Hide.MinSeconds + ((profile.Hide.MaxSeconds - profile.Hide.MinSeconds) * random.NextDouble()));
                break;
            case Move.Hide when now >= _until:
                Seek(now, foot, target, true);
                break;
            case Move.Seek when stuck || (clear && _peeks) || LevelLength(_place - foot) <= Arrived || now >= _until:
                (_move, _until) = (Move.Shoot, null);
                break;
            case Move.Shoot when _until is null:
                _until = now + profile.PatienceSeconds;
                break;
            case Move.Shoot when now >= _until || (!clear && now >= _until - (profile.PatienceSeconds / 2)):
                Seek(now, foot, target, !clear);
                break;
        }

        return _move is Move.Seek or Move.Slip ? _place : null;
    }

    // After a burst: mostly to a hiding place, when there is one, else to another place to shoot from.
    private void MoveOn(double now, Double3 foot, Double3 target)
    {
        if (random.NextDouble() < profile.Hide.Chance && Hiding(foot, target) is { } hidden)
        {
            (_move, _place, _until) = (Move.Slip, hidden, now + profile.MoveSeconds);
        }
        else
        {
            Seek(now, foot, target, false);
        }
    }

    // A place around it that its target does not see, or null when a few tries find none.
    private Double3? Hiding(Double3 foot, Double3 target)
    {
        for (int draw = 0; draw < Draws; draw++)
        {
            if (places.Draw(foot, profile.Hide.MinDistance, profile.Hide.MaxDistance) is { } hidden && !InSight(hidden, target))
            {
                return hidden;
            }
        }

        return null;
    }

    // The nearest of a few places around its target that see it; without one it goes straight for the target. One that peeks
    // stops as soon as it has a clear shot.
    private void Seek(double now, Double3 foot, Double3 target, bool peeks)
    {
        double nearest = double.PositiveInfinity;
        (_move, _place, _until) = (Move.Seek, target, now + profile.MoveSeconds);
        for (int draw = 0; draw < Draws; draw++)
        {
            if (places.Draw(target, profile.MinDistance, profile.MaxDistance) is not { } place)
            {
                continue;
            }

            double way = LevelLength(place - foot);
            if (way > Arrived && way < nearest && InSight(place, target))
            {
                (_place, nearest) = (place, way);
            }
        }

        _peeks = peeks || double.IsPositiveInfinity(nearest);
    }

    private bool InSight(Double3 place, Double3 target) =>
        sight.Clearness((place with { Z = place.Z + eyeHeight }).ToVector3D(), (target with { Z = target.Z + profile.TargetHeight }).ToVector3D(), 0) > 0;

    private static double LevelLength(Double3 way) => Math.Sqrt((way.X * way.X) + (way.Y * way.Y));
}
