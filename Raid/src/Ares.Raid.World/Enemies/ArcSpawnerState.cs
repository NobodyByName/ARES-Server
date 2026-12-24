using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Enemies;

/// <summary>An ARC spawners can spawn: one the server has, with how it moves and what it costs.</summary>
/// <param name="Class">The ARC.</param>
/// <param name="Movement">How it moves.</param>
/// <param name="Cost">What it takes of the spawn budget.</param>
internal sealed record ArcKind(ArcClass Class, IArcMovement Movement, int Cost);

/// <summary>Where a member of a spawner's group is in its life.</summary>
internal enum ArcMemberState
{
    /// <summary>Not in the raid: it has not come yet, was left out, or died.</summary>
    Out,

    /// <summary>On its way: it has its place and waits for its turn to spawn.</summary>
    Queued,

    /// <summary>In the raid, alive.</summary>
    Living,
}

/// <summary>One ARC of a spawner's group, which comes, dies and comes back.</summary>
/// <param name="kind">What it is.</param>
internal sealed class ArcGroupMember(ArcKind kind)
{
    /// <summary>What it is.</summary>
    public ArcKind Kind { get; } = kind;

    /// <summary>Where it is in its life.</summary>
    public ArcMemberState State { get; set; }

    /// <summary>
    /// Raid clock since when it is out, which its respawn counts from: its death, or when it was left out. Null while it
    /// has never been in the raid nor left out; negative infinity when it may come as if it had died long ago.
    /// </summary>
    public double? OutSince { get; set; }

    /// <summary>Where it last died, or null.</summary>
    public Vector3D? DiedAt { get; set; }

    /// <summary>Takes it out of the raid, or notes that it is not coming.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    public void LeaveOut(double now) => (State, OutSince) = (ArcMemberState.Out, now);
}

/// <summary>
/// One spawner a raid uses: the group it drew from its enemy table, the route it drew for it, its spawn point moving
/// along that route, and what it waits for. It decides nothing itself (<see cref="ArcPopulation"/>).
/// </summary>
internal sealed class ArcSpawnerState
{
    private readonly EnemyTable _table;
    private readonly IReadOnlyDictionary<string, ArcKind> _kinds;
    private readonly bool _keepEscorts;
    private readonly ArcHomePoints _line;
    private readonly double _offset;
    private readonly ArcPost[] _posts;
    private int _post = -1;

    /// <summary>Draws a spawner's group, route and the place its spawn point starts at.</summary>
    /// <param name="spawner">The spawner.</param>
    /// <param name="profile">Its distances and respawns.</param>
    /// <param name="table">Its enemy table.</param>
    /// <param name="kinds">The ARCs that can spawn, by enemy type.</param>
    /// <param name="keepEscorts">Whether the rest of a group comes when some of its ARCs cannot (<see cref="ArcPopulationSettings.KeepEscorts"/>).</param>
    /// <param name="paths">The map's spline paths, by name.</param>
    /// <param name="seed">Seed of everything it draws.</param>
    public ArcSpawnerState(ArcSpawner spawner, ArcSpawnerProfile profile, EnemyTable table, IReadOnlyDictionary<string, ArcKind> kinds, bool keepEscorts,
        IReadOnlyDictionary<string, SplinePathPlacement> paths, int seed)
    {
        (Spawner, Profile, _table, _kinds, _keepEscorts) = (spawner, profile, table, kinds, keepEscorts);
        Random = new Random(seed);
        SplinePathPlacement[] routes = [.. spawner.Routes.Select(paths.GetValueOrDefault).OfType<SplinePathPlacement>()];
        Route = routes.Length == 0 ? null : routes[Random.Next(routes.Length)];
        _line = ArcRoutes.HomePoints(spawner, Route, ArcRoutes.SampleSpacing);
        _offset = Random.NextDouble() * _line.Length;
        _posts = [.. spawner.Posts];
        if (_posts.Length > 1)
        {
            Random.Shuffle(_posts);
        }

        Draw();
    }

    /// <summary>The spawner.</summary>
    public ArcSpawner Spawner { get; }

    /// <summary>Its distances and respawns.</summary>
    public ArcSpawnerProfile Profile { get; }

    /// <summary>The route its group shares, or null when it has none.</summary>
    public SplinePathPlacement? Route { get; }

    /// <summary>The post its group stands at, or null for a spawner without any: another one for each group it draws.</summary>
    public ArcPost? Post => _post < 0 ? null : _posts[_post];

    /// <summary>Where its later draws come from.</summary>
    public Random Random { get; }

    /// <summary>The group it drew: only the ARCs that can spawn, so possibly empty.</summary>
    public IReadOnlyList<ArcGroupMember> Members { get; private set; } = [];

    /// <summary>Whether a player is near enough for it to spawn and respawn.</summary>
    public bool Active { get; set; }

    /// <summary>Whether its first group did not fit the spawn budget at the last try.</summary>
    public bool Refused { get; set; }

    /// <summary>Raid clock until which it does nothing.</summary>
    public double WaitsUntil { get; private set; } = double.NegativeInfinity;

    /// <summary>Whether none of its group has come yet, and it comes in place.</summary>
    public bool Fresh => Members.All(static member => member is { State: ArcMemberState.Out, OutSince: null });

    /// <summary>Raid clock since when its whole group is out, or null while one of it is not, or has not come yet.</summary>
    public double? AllOutSince => Members.Count > 0 && Members.All(static member => member is { State: ArcMemberState.Out, OutSince: not null })
        ? Members.Max(static member => member.OutSince)
        : null;

    /// <summary>Mean place its members died at, the spawner itself for those that never lived.</summary>
    public Vector3D MeanDeath
    {
        get
        {
            (double x, double y, double z) = (0, 0, 0);
            foreach (Vector3D place in Members.Select(member => member.DiedAt ?? Spawner.Location))
            {
                (x, y, z) = (x + place.X, y + place.Y, z + place.Z);
            }

            return new Vector3D(x / Members.Count, y / Members.Count, z / Members.Count);
        }
    }

    /// <summary>Draws a new group, which has not come yet.</summary>
    public void Draw()
    {
        Members = [];
        _post = _posts.Length == 0 ? -1 : (_post + 1) % _posts.Length;
        if (ArcSpawnSelection.Draw(Random, [.. _table.Groups.Select(static group => group.Weight)]) is not { } drawn)
        {
            return;
        }

        List<ArcGroupMember> members = [];
        foreach (EnemyGroupKind kind in _table.Groups[drawn].Kinds)
        {
            int count = ArcSpawnSelection.Between(Random, kind.Min, kind.Max);
            if (count > 0 && !_kinds.ContainsKey(kind.EnemyType) && !_keepEscorts)
            {
                return;
            }

            for (int index = 0; index < count && _kinds.TryGetValue(kind.EnemyType, out ArcKind? known); index++)
            {
                // A group that arrives as a respawned one does so as if it had died long ago.
                members.Add(new ArcGroupMember(known) { OutSince = Profile.FirstSpawn == ArcFirstSpawn.AirStrike ? double.NegativeInfinity : null });
            }
        }

        Members = members;
    }

    /// <summary>Makes it wait at least until a time.</summary>
    /// <param name="until">Raid clock, in seconds.</param>
    public void Wait(double until) => WaitsUntil = Math.Max(WaitsUntil, until);

    /// <summary>How far along its route its spawn point is: it moves on at a steady speed and starts over at the route's end.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="speed">Its speed, in centimetres per second.</param>
    /// <returns>The distance from the route's start, in centimetres; 0 without a route.</returns>
    public double SpawnPoint(double now, double speed) => _line.Length > 0 ? (_offset + (now * speed)) % _line.Length : 0;

    /// <summary>A distance along its route drawn at random.</summary>
    /// <returns>The distance, in centimetres.</returns>
    public double AnyPoint() => Random.NextDouble() * _line.Length;

    /// <summary>The point of its route at a distance along it; its post, or the spawner itself, without a route.</summary>
    /// <param name="along">The distance, in centimetres; it wraps around a loop and stops at the ends of an open route.</param>
    /// <returns>The point.</returns>
    public Vector3D PointAt(double along) => Post?.Location ?? _line.PointAt(along);

    /// <summary>A distance along its route kept on it: wrapped around a loop, stopped at the ends of an open route.</summary>
    /// <param name="along">The distance, in centimetres.</param>
    /// <returns>The distance, from 0 to the route's length.</returns>
    public double OnRoute(double along)
    {
        double length = _line.Length;
        return !(length > 0) ? 0 : _line.Closed ? ((along % length) + length) % length : Math.Clamp(along, 0, length);
    }

    /// <summary>How far along its route the point nearest a place is.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The distance, in centimetres.</returns>
    public double Nearest(Vector3D place)
    {
        (double along, double best) = (0, double.PositiveInfinity);
        for (int index = 1; index < _line.Line.Count; index++)
        {
            (Vector3D from, Vector3D to) = (_line.Line[index - 1], _line.Line[index]);
            double length = _line.LineDistances[index] - _line.LineDistances[index - 1];
            double share = length > 0 ? Math.Clamp(Along(from, to, place) / (length * length), 0, 1) : 0;
            Vector3D point = new(from.X + ((to.X - from.X) * share), from.Y + ((to.Y - from.Y) * share), from.Z + ((to.Z - from.Z) * share));
            double distance = ArcRoutes.Distance(point, place);
            if (distance < best)
            {
                (along, best) = (_line.LineDistances[index - 1] + (share * length), distance);
            }
        }

        return along;
    }

    /// <summary>The member that has been out longest, when it has been since a time.</summary>
    /// <param name="since">Raid clock, in seconds.</param>
    /// <returns>The member, or null when none has.</returns>
    public ArcGroupMember? FirstOut(double since)
    {
        ArcGroupMember? first = null;
        foreach (ArcGroupMember member in Members)
        {
            if (member is { State: ArcMemberState.Out, OutSince: { } left } && left <= since && !(first?.OutSince <= left))
            {
                first = member;
            }
        }

        return first;
    }

    private static double Along(Vector3D from, Vector3D to, Vector3D place) =>
        ((to.X - from.X) * (place.X - from.X)) + ((to.Y - from.Y) * (place.Y - from.Y)) + ((to.Z - from.Z) * (place.Z - from.Z));
}
