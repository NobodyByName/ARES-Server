using Ares.Common.Game.Enemies;
using Ares.Common.Testing;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.Tests.World;

/// <summary>A raid on an empty map with a few spawners of its own, whose ARC population is advanced at the raid's rate.</summary>
internal sealed class ArcPopulationRaid
{
    private const string Kind = "BP_Spawner";
    private const string Route = "Line";
    public const string Unsupported = "DA_EnemyType_Unsupported";
    public const int Cost = 16;
    public const double Step = 1.0 / 30;
    public const double ArrivalSeconds = 5;

    /// <summary>Length of <see cref="Route"/>, a line along the X axis at 50 m height.</summary>
    public const double RouteLength = 100000;

    private static readonly SplinePathPlacement s_route = new(Route, false) { Points = [new Vector3D(0, 0, 5000), new Vector3D(RouteLength, 0, 5000)] };

    public ArcPopulationRaid(ArcPopulationSettings settings, IReadOnlyList<ArcSpawner> spawners, IReadOnlyList<EnemyTable> tables, IReadOnlyList<ArcSpawnNode>? nodes = null, int seed = 1)
    {
        Arcs = ArcMeetings.NewRaid(null);
        ArcPopulationData data = new(settings, spawners, nodes ?? [Node("All", spawners: [.. spawners.Select(spawner => spawner.Id)])],
            tables.ToDictionary(table => table.Name, StringComparer.Ordinal), Structs.Game.Enemies.Arcs.All.ToDictionary(arc => arc.Class.Class, _ => Cost, StringComparer.Ordinal),
            [s_route], ShippedContent.Value.ArcMovement)
        {
            Ground = ShippedContent.Value.ArcGround,
        };
        Population = new ArcPopulation(data, Standard, seed, Arcs, null, (place, player) =>
        {
            Looks.Add((place, player));
            return Sees(place, player);
        });
    }

    /// <summary>A round that takes the nodes tagged as standard.</summary>
    public static GameplayTagQuery Standard { get; } = new(["RoundConfiguration.Standard"], [0, 1, (byte)GameplayTagExpressionKind.AnyTagsMatch, 1, 0]);

    /// <summary>A profile that becomes active within 800 m but not within 40 m, and never respawns.</summary>
    public static ArcSpawnerProfile Profile { get; } = new(80000, 4000, 160000, ArcFirstSpawn.Group, null, null, null);

    public static ArcAirStrikeRespawn Strike { get; } = new(150, 5000, 0.1, 1);

    public static ArcSneakRespawn Sneak { get; } = new(240, 8000, 60000, 10);

    public WorldArcs Arcs { get; }

    public ArcPopulation Population { get; }

    public List<ArcSpawnObserver> Players { get; } = [];

    /// <summary>Whether a place is seen by a player; no place is by default.</summary>
    public Func<Vector3D, Vector3D, bool> Sees { get; set; } = (_, _) => false;

    /// <summary>The places looked at so far, each with the player.</summary>
    public List<(Vector3D Place, Vector3D Player)> Looks { get; } = [];

    public double Now { get; private set; } = 1000;

    public double? Elapsed { get; set; }

    public double? SecondsLeft { get; set; }

    public IEnumerable<WorldArc> Living => Arcs.All.Where(arc => !arc.Destroyed && !Arcs.IsWreck(arc));

    public static ArcPopulationSettings Settings(ArcSpawnerProfile? profile, int budget = 1000) => new(true, true, new ArcSpawnBudget(budget, 60, 0.9, 10, 20),
        new ArcSpawnPhases(720, 90, 480), new ArcSpawnActivation(2, 10, 400, 0.5, 500), new ArcSpawnArrival(ArrivalSeconds, 400, 200), new Dictionary<string, ArcSpawnerProfile?> { [Kind] = profile });

    public static ArcSpawner Spawner(string id, double x = 0, string table = "Table", bool route = false) =>
        new(id, id, Kind, new Vector3D(x, 0, 5000), 0, table, [], route ? [Route] : [], 4500, 2000);

    public static EnemyTable Table(params (string Type, int Min, int Max)[] kinds) =>
        new("Table", [new EnemyGroup(1, [.. kinds.Select(kind => new EnemyGroupKind(kind.Type, kind.Min, kind.Max))])]);

    public static EnemyTable Wasps(int count) => Table((Structs.Game.Enemies.Arcs.Wasp.EnemyType, count, count));

    public static ArcSpawnNode Node(string name, int[]? subnodes = null, int? min = null, int? max = null, string[]? tags = null, string? activation = null, bool atOnce = false,
        double? weight = null, bool weighted = false, string[]? spawners = null, int? pick = null) =>
        new(name, name, tags ?? ["RoundConfiguration.Standard"], activation, atOnce, min ?? subnodes?.Length ?? 0, max ?? min ?? subnodes?.Length ?? 0, weighted, weight ?? 1, subnodes ?? [],
            spawners is null ? [] : [new ArcSpawnContainer(pick ?? spawners.Length, pick ?? spawners.Length, spawners)]);

    /// <summary>Puts one player somewhere, standing still unless told otherwise.</summary>
    public void Stand(double x, double y = 0, Vector3D velocity = default)
    {
        Players.Clear();
        Players.Add(new ArcSpawnObserver(new Vector3D(x, y, 5000), velocity));
    }

    /// <summary>Advances for some seconds; the raid's timer runs along when it has started.</summary>
    public void Run(double seconds)
    {
        for (double end = Now + seconds; Now < end - (Step / 2);)
        {
            Now += Step;
            Elapsed += Step;
            SecondsLeft -= Step;
            Population.Advance(Now, Elapsed, SecondsLeft, Players);
        }
    }

    public void Kill(WorldArc arc) => ArcMeetings.Kill(Arcs, arc);

    public void KillAll()
    {
        foreach (WorldArc arc in Living.ToArray())
        {
            Kill(arc);
        }
    }
}
