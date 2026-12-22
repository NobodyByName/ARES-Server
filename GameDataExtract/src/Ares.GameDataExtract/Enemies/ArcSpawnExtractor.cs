using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>What fills a map with ARCs (see <see cref="ArcSpawnExtractor"/>).</summary>
/// <param name="Nodes">The activity tree nodes that pick the map's ARC spawners, in export order.</param>
/// <param name="EnemyTables">The tables of what a spawner spawns, ordered by name (ordinal).</param>
/// <param name="Costs">What each ARC takes of the spawn budget, ordered by class path (ordinal).</param>
internal sealed record ArcSpawnData(ImmutableArray<ArcSpawnNode> Nodes, ImmutableArray<EnemyTable> EnemyTables, ImmutableArray<ArcSpawnCost> Costs);

/// <summary>
/// Extracts what fills a map with ARCs: the part of its activity tree that picks spawners, the enemy group tables, and the
/// spawn budget cost of the ARC classes.
/// </summary>
internal static class ArcSpawnExtractor
{
    private const string CostMember = "SpawnBudgetCost";

    /// <summary>The spawn data of map package <paramref name="mapPackage"/> and the ARCs <paramref name="arcs"/>.</summary>
    /// <exception cref="InvalidDataException">The map, a table or an ARC class does not decode.</exception>
    public static ArcSpawnData Extract(ItemSources sources, string mapPackage, IEnumerable<ArchetypeClass> arcs) => new(
        new ArcSpawnNodeReader(sources.Layouts).Read(sources.Packages.Load(mapPackage) ?? throw new InvalidDataException($"The map package {mapPackage} is not in the game archives")),
        EnemyTableReader.Read(sources),
        Costs(new ArcBlueprints(sources), arcs));

    /// <summary>The cost each ARC's class default has, its own or the nearest parent class's.</summary>
    /// <exception cref="InvalidDataException">A class default does not decode, or no class of its chain sets a cost.</exception>
    internal static ImmutableArray<ArcSpawnCost> Costs(ArcBlueprints blueprints, IEnumerable<ArchetypeClass> arcs) =>
    [
        .. arcs.OrderBy(arc => arc.Class, StringComparer.Ordinal).Select(arc =>
        {
            PropertyBag members = blueprints.ScriptMembers(ArcBlueprints.ClassDefault(blueprints.Export(arc.Class)));
            return members.Contains(CostMember)
                ? new ArcSpawnCost(arc.Class, members.Get<sbyte>(CostMember))
                : throw new InvalidDataException($"{arc.Class} sets no {CostMember}");
        }),
    ];
}
