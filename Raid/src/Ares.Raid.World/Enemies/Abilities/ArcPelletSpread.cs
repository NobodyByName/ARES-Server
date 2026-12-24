using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// Which way the pellets of one shot of an ARC's shotgun go: over an ellipse around the way the gun points, each at a place
/// of its own in it. A pellet that would hit a player who took their share already is turned past them, and one that would
/// miss a player who did not is turned into them, as long as they are in front of the gun.
/// </summary>
internal sealed class ArcPelletSpread
{
    private const double ToRadians = Math.PI / 180;

    // The angle from one place in the ellipse to the next, which spreads them evenly; and how far off it a pellet goes, in
    // degrees around the middle and as a share of the way from one place to the next.
    private const double GoldenAngle = 2.399963;
    private const double TurnNoise = 5;
    private const double WidthNoise = 0.1;

    // How much smaller than a player's body the box is that counts as hit, as shares of its size.
    private const double Narrower = 0.6;
    private const double Lower = 0.7;

    // How far past the body a pellet goes that is to miss it, in centimetres.
    private const double LeastMiss = 50;
    private const double MostMiss = 100;

    // A share of its longest way: players farther than this take no share of the pellets.
    private const double Reach = 0.5;

    private readonly ArcPellets _pellets;
    private readonly double _range;
    private readonly ArcTargetBody _body;
    private readonly Random _random;
    private readonly int[] _places;
    private readonly double _turn;
    private readonly List<Share> _shares = [];
    private int _fired;

    /// <summary>The spread of one shot.</summary>
    /// <param name="pellets">The pellets.</param>
    /// <param name="range">How far a pellet flies, in centimetres.</param>
    /// <param name="body">The size of a player.</param>
    /// <param name="random">The draws.</param>
    public ArcPelletSpread(ArcPellets pellets, double range, ArcTargetBody body, Random random)
    {
        (_pellets, _range, _body, _random) = (pellets, range, body, random);
        _places = [.. Enumerable.Range(1, pellets.Count)];
        random.Shuffle(_places);
        _turn = random.NextDouble() * 2 * Math.PI;
    }

    /// <summary>Whether no pellet was fired yet.</summary>
    public bool Fresh => _fired == 0;

    /// <summary>Whether every pellet has its way.</summary>
    public bool Done => _fired >= _pellets.Count;

    /// <summary>Gives a player their share of the pellets, when they are near enough and in front of the gun.</summary>
    /// <param name="player">The player.</param>
    /// <param name="muzzle">Where the pellets start, in world centimetres.</param>
    /// <param name="forward">Which way the gun points, of unit length.</param>
    /// <param name="isTarget">Whether it fires at this one, who may be anywhere.</param>
    public void Add(ArcSensedPlayer player, Double3 muzzle, Double3 forward, bool isTarget)
    {
        Double3 way = Double3.From(player.Location) - muzzle;
        double distance = way.Length();
        double widest = _pellets.MaxDegrees * Math.Max(_pellets.HorizontalFactor, _pellets.VerticalFactor);
        if (distance > _range * Reach || (!isTarget && Math.Acos(Math.Clamp(Double3.Dot(way.Normalized(), forward), -1, 1)) > widest * ToRadians))
        {
            return;
        }

        int least = Math.Max(_pellets.MaxHits - (int)Math.Round(distance / _pellets.HitDistance), _pellets.MinHits + (isTarget ? _pellets.TargetHits : 0));
        _shares.Add(new Share(player.Target, least));
    }

    /// <summary>The way of the next pellet.</summary>
    /// <param name="muzzle">Where it starts, in world centimetres.</param>
    /// <param name="forward">Which way the gun points, of unit length.</param>
    /// <param name="players">The players, where they are now.</param>
    /// <returns>Its direction, of unit length.</returns>
    public Double3 Next(Double3 muzzle, Double3 forward, IReadOnlyList<ArcSensedPlayer> players)
    {
        int place = _places[_fired];
        double turn = (place * GoldenAngle) + _turn + (Within(TurnNoise) * ToRadians);
        double off = (_pellets.MaxDegrees * Math.Sqrt((double)place / (_pellets.Count + 1))) + Within(_pellets.MaxDegrees / (_pellets.Count + 1) * WidthNoise);
        double rise = double.Lerp(_pellets.FirstRise, _pellets.LastRise, (double)_fired / Math.Max(_pellets.Count - 1, 1));
        _fired++;

        // The gun's own frame: its right is level.
        Double3 right = Double3.Cross(ArcHoverMath.Up, forward) is var level && level.LengthSquared() > 1e-8 ? level.Normalized() : new Double3(0, 1, 0);
        Double3 up = Double3.Cross(forward, right);
        double yaw = off * Math.Cos(turn) * _pellets.HorizontalFactor * ToRadians;
        double pitch = ((off * Math.Sin(turn) * _pellets.VerticalFactor) + rise) * ToRadians;
        Double3 way = (forward * (Math.Cos(pitch) * Math.Cos(yaw))) + (right * (Math.Cos(pitch) * Math.Sin(yaw))) + (up * Math.Sin(pitch));
        foreach (Share share in _shares)
        {
            if (Find(players, share.Target) is not { } player)
            {
                continue;
            }

            Double3 middle = Double3.From(player.Location) + new Double3(0, 0, _body.MiddleHeight);
            Double3 half = new(_body.Radius * Narrower, _body.Radius * Narrower, _body.HalfHeight * Lower);
            bool hits = Enters(muzzle - middle, way * _range, half);
            if (hits && share.Taken <= share.Least)
            {
                share.Taken++;
                break;
            }

            if (!hits && share.Taken >= share.Least)
            {
                continue;
            }

            // Past the body on the side it is on already, or into it a little beyond its middle.
            Double3 nearest = muzzle + (way * Math.Clamp(Double3.Dot(middle - muzzle, way), 0, _range)) - middle;
            Double3 side = nearest.LengthSquared() > 1e-8 ? nearest.Normalized() : new Double3(0, 1, 0);
            double beside = hits ? half.Z + LeastMiss + (_random.NextDouble() * (MostMiss - LeastMiss)) : -_random.NextDouble() * half.X;
            Double3 turned = (middle + (side * beside) - muzzle).Normalized();
            if (!InFront(turned, forward, right, up, rise, hits ? _pellets.MissDegrees : 0))
            {
                continue;
            }

            share.Taken += hits ? 0 : 1;
            return turned;
        }

        return way;
    }

    // Whether a way is inside the ellipse, or so many degrees outside it at most.
    private bool InFront(Double3 way, Double3 forward, Double3 right, Double3 up, double rise, double outside)
    {
        double yaw = Math.Atan2(Double3.Dot(way, right), Double3.Dot(way, forward)) / ToRadians;
        double pitch = (Math.Asin(Math.Clamp(Double3.Dot(way, up), -1, 1)) / ToRadians) - rise;
        double across = yaw / ((_pellets.MaxDegrees * _pellets.HorizontalFactor) + outside);
        double along = pitch / ((_pellets.MaxDegrees * _pellets.VerticalFactor) + outside);
        return (across * across) + (along * along) <= 1;
    }

    // Whether a way from a place, seen from the middle of a box, goes through the box.
    private static bool Enters(Double3 from, Double3 way, Double3 half)
    {
        (double first, double last) = (0, 1);
        return Slab(from.X, way.X, half.X) && Slab(from.Y, way.Y, half.Y) && Slab(from.Z, way.Z, half.Z);

        bool Slab(double start, double along, double extent)
        {
            if (Math.Abs(along) < 1e-8)
            {
                return Math.Abs(start) <= extent;
            }

            (double one, double other) = ((-extent - start) / along, (extent - start) / along);
            (first, last) = (Math.Max(first, Math.Min(one, other)), Math.Min(last, Math.Max(one, other)));
            return first <= last;
        }
    }

    private static ArcSensedPlayer? Find(IReadOnlyList<ArcSensedPlayer> players, ulong target)
    {
        foreach (ArcSensedPlayer player in players)
        {
            if (player.Target == target)
            {
                return player;
            }
        }

        return null;
    }

    private double Within(double most) => ((2 * _random.NextDouble()) - 1) * most;

    // How many pellets go into a player: at least so many, and one more at most.
    private sealed class Share(ulong target, int least)
    {
        public ulong Target => target;

        public int Least => least;

        public int Taken { get; set; }
    }
}
