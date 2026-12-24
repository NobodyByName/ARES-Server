using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Loot;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>A piece of debris that comes down before the drop of an Emperor Beacon: it falls straight down at one speed.</summary>
/// <param name="Beacon">The beacon.</param>
/// <param name="Debris">What kind of piece it is.</param>
/// <param name="Start">Where it comes from.</param>
/// <param name="Velocity">Its way in a second.</param>
/// <param name="StartsAt">Server world time it starts to fall.</param>
/// <param name="LandsAt">Server world time it hits something.</param>
/// <param name="Location">Where it hits.</param>
/// <param name="Rotation">How it lies there: along the ground, turned any way.</param>
public sealed record DebrisPiece(RaidBeacon Beacon, BeaconDebris Debris, Vector3D Start, Vector3D Velocity, double StartsAt, double LandsAt, Vector3D Location, Rotator Rotation)
{
    /// <summary>Where raiders search a piece that holds something, once it lies there.</summary>
    public Vector3D SearchLocation
    {
        get
        {
            Vector3D offset = Rotation.Rotate(Debris.Container?.Location ?? default);
            return new Vector3D(Location.X + offset.X, Location.Y + offset.Y, Location.Z + offset.Z);
        }
    }
}

/// <summary>A piece of debris as all clients see it.</summary>
/// <param name="Landed">Whether it hit something and lies there.</param>
/// <param name="Usable">Whether raiders can search it: once it lies there, until it is empty.</param>
/// <param name="Container">What is inside.</param>
public readonly record struct DebrisView(bool Landed, bool Usable, SharedContainerState Container);

/// <summary>
/// The debris that comes down around the drops of one raid's Emperor Beacons, shared by its connections. A piece stops at the
/// first thing below it, which may be a roof. One that holds nothing is gone a few seconds after it landed; the others stay
/// until someone emptied them.
/// </summary>
/// <param name="beacons">The raid's beacons.</param>
/// <param name="collision">What pieces fall onto; null in a raid without collision, where none fall.</param>
/// <param name="most">How many pieces there can be at once. The oldest ones that lie there make room for new ones.</param>
/// <param name="height">How far above its beacon a piece comes from, in centimetres.</param>
/// <param name="seed">The raid's seed.</param>
/// <param name="fill">Draws what is in a piece that holds something, by its kind and place.</param>
public sealed class FallingDebris(WorldBeacons beacons, CollisionWorld? collision, int most, double height, int seed,
    Func<BeaconDebris, Vector3D, Random, IReadOnlyList<ContainerItem?>> fill)
{
    // Keeps what is drawn here apart from the raid's other draws.
    private const int Salt = 0x44656272;

    // How long before it starts to fall clients get a piece, in seconds.
    private const double Lead = 1;

    // How far a piece falls at least, in centimetres. One that hits something sooner does not come.
    private const double ShortestFall = 100;

    private readonly Random _random = new(seed ^ Salt);
    private readonly List<Entry> _pieces = [];
    private readonly List<int> _there = [];
    private readonly Queue<DebrisPiece> _landings = [];
    private int _planned;

    /// <summary>Number of pieces so far, also those that are gone.</summary>
    public int Count => _pieces.Count;

    /// <summary>The pieces that are not gone, oldest first, also those that are yet to fall.</summary>
    public IReadOnlyList<int> There => _there;

    /// <summary>A piece.</summary>
    /// <param name="piece">Piece index.</param>
    /// <returns>The piece.</returns>
    public DebrisPiece this[int piece] => _pieces[piece].Piece;

    /// <summary>A piece as it is now.</summary>
    /// <param name="piece">Piece index.</param>
    /// <param name="world">Server world time.</param>
    /// <returns>The piece, or null before it falls and once it is gone.</returns>
    public DebrisView? Get(int piece, double world)
    {
        Entry entry = _pieces[piece];
        bool lies = world >= entry.Piece.LandsAt;
        return entry.Gone || world < entry.Piece.StartsAt - Lead ? null : new DebrisView(lies, lies && !entry.Container.Empty, entry.Container.State);
    }

    /// <summary>What is in a piece, and who is at it.</summary>
    /// <param name="piece">Piece index.</param>
    /// <returns>The container.</returns>
    internal SharedContainer Container(int piece) => _pieces[piece].Container;

    /// <summary>Draws the pieces of the beacons set down since the last call, lands those that are due and takes away the old ones. Call it every tick.</summary>
    /// <param name="world">Server world time.</param>
    public void Advance(double world)
    {
        for (; _planned < beacons.All.Count; _planned++)
        {
            Plan(beacons.All[_planned]);
        }

        for (int index = _there.Count - 1; index >= 0; index--)
        {
            Entry entry = _pieces[_there[index]];
            if (!entry.Landed && world >= entry.Piece.LandsAt)
            {
                entry.Landed = true;
                _landings.Enqueue(entry.Piece);
            }

            if (entry is { Landed: true, Container: { Empty: true, State.Player: null } })
            {
                entry.GoneAt ??= world + entry.Lifetime;
            }

            if (world >= entry.GoneAt)
            {
                Remove(index);
            }
        }
    }

    /// <summary>Takes the oldest piece that landed and that nobody took yet.</summary>
    /// <param name="piece">The piece.</param>
    /// <returns>False when there is none.</returns>
    public bool TryTakeLanding([NotNullWhen(true)] out DebrisPiece? piece) => _landings.TryDequeue(out piece);

    /// <summary>A raider lets go of every piece they are at.</summary>
    /// <param name="player">User id of the raider.</param>
    public void ReleaseAll(long player)
    {
        foreach (int piece in _there)
        {
            _pieces[piece].Container.Release(player);
        }
    }

    // Draws where and when the pieces of a beacon's drop hit, and from there where and when they start.
    private void Plan(RaidBeacon beacon)
    {
        if (collision is null)
        {
            return;
        }

        BeaconDebrisFall fall = beacon.Beacon.Drop.Debris;
        double sky = Math.Max(height, beacon.Beacon.Clearance.SkyHeight);
        MakeRoom(fall.Count);
        int count = Math.Min(fall.Count, most - _there.Count);
        for (int index = 0; index < count; index++)
        {
            double angle = 2 * Math.PI * (index + (_random.NextDouble() * fall.AngleSpread)) / count;
            double away = Between(fall.NearestDistance, fall.FarthestDistance, _random.NextDouble());
            double landsAt = beacon.LandsAt - SecondsBefore(fall, _random.NextDouble());
            double turn = 2 * Math.PI * _random.NextDouble();
            Vector3D place = beacon.Place.Location;
            Vector3D start = new(place.X + (away * Math.Cos(angle)), place.Y + (away * Math.Sin(angle)), place.Z + height);

            // Looked for from the sky, so that nothing falls out of something solid or from under a roof higher up.
            CollisionHit? below = collision.Raycast(start with { Z = place.Z + sky }, new Vector3(0, 0, -1), 2 * sky, GameCollisionChannels.AiTraceProjectile, CollisionComplexity.Complex);
            if (Draw(fall) is not { } debris || below is not { Distance: > 0 } hit || start.Z - hit.Point.Z < ShortestFall)
            {
                continue;
            }

            double way = start.Z - hit.Point.Z;
            double seconds = Math.Min(way / EmperorBeaconClasses.DebrisSpeed, landsAt - beacon.StandsAt);
            Rotator lies = ArcHoverMath.ToRotator(ArcHoverMath.FromZx(Double3.From(hit.Normal), new Double3(Math.Cos(turn), Math.Sin(turn), 0)));
            DebrisPiece piece = new(beacon, debris, start, new Vector3D(0, 0, -way / seconds), landsAt - seconds, landsAt, hit.Point, lies);
            double lifetime = EmperorBeaconClasses.DebrisSeconds * Between(1 - EmperorBeaconClasses.DebrisSecondsSpread, 1 + EmperorBeaconClasses.DebrisSecondsSpread, _random.NextDouble());
            _there.Add(_pieces.Count);
            _pieces.Add(new Entry(piece, new SharedContainer(debris.Container is null ? [] : fill(debris, hit.Point, _random)), lifetime));
        }
    }

    // Takes away the oldest pieces that lie there with nobody at them, until so many new ones fit.
    private void MakeRoom(int pieces)
    {
        for (int index = 0; index < _there.Count && _there.Count + pieces > most;)
        {
            if (_pieces[_there[index]] is { Landed: true, Container.State.Player: null })
            {
                Remove(index);
            }
            else
            {
                index++;
            }
        }
    }

    private void Remove(int index)
    {
        _pieces[_there[index]].Gone = true;
        _there.RemoveAt(index);
    }

    private BeaconDebris? Draw(BeaconDebrisFall fall)
    {
        double large = fall.Large.IsEmpty ? 0 : fall.LargeWeight;
        double medium = fall.Medium.IsEmpty ? 0 : fall.MediumWeight;
        IReadOnlyList<BeaconDebris> kinds = _random.NextDouble() * (large + medium) < large ? fall.Large : fall.Medium;
        return kinds.Count == 0 ? null : kinds[DynamicLootRuns.Weighted(kinds.Select(kind => kind.Weight), _random)];
    }

    // How long before the drop's landing a piece hits. The curve gives the pieces' spread, and the two bounds the times.
    private static double SecondsBefore(BeaconDebrisFall fall, double share)
    {
        double first = fall.Timing.Count == 0 ? 0 : fall.Timing[0].Value;
        double last = fall.Timing.Count == 0 ? 0 : fall.Timing[^1].Value;
        double along = last > first ? Math.Clamp((FloatCurve.Evaluate(fall.Timing, share, 0) - first) / (last - first), 0, 1) : share;
        return Between(fall.LatestSeconds, fall.EarliestSeconds, along);
    }

    private static double Between(double low, double high, double share) => low + ((high - low) * share);

    private sealed class Entry(DebrisPiece piece, SharedContainer container, double lifetime)
    {
        public DebrisPiece Piece { get; } = piece;

        public SharedContainer Container { get; } = container;

        // How long it stays once there is nothing in it.
        public double Lifetime { get; } = lifetime;

        public bool Landed { get; set; }

        public double? GoneAt { get; set; }

        public bool Gone { get; set; }
    }
}
