using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the part of a map's world activity tree that picks its ARC spawners (<see cref="ArcSpawnNode"/>): the nodes under
/// the root each activity area names that lead to a <c>UStaticSpawnActivityContainer</c> with spawners, in export order.
/// Every subnode of such a node is kept, as it takes part in the node's draw; one that leads to no spawner is kept without
/// subnodes and containers.
/// </summary>
internal sealed class ArcSpawnNodeReader
{
    private const string ContainerClass = "UStaticSpawnActivityContainer";

    private static readonly PackageObjectIndex s_container = PackageObjectIndex.FromScriptPath("/Script/Angelscript.StaticSpawnActivityContainer");

    private readonly ActivityNodeReader _nodes;
    private readonly ActivityAreaReader _areas;
    private readonly StructSchema _container;

    /// <summary>A reader with the member chains of <paramref name="layouts"/>.</summary>
    /// <exception cref="InvalidDataException">A class the reader needs changed.</exception>
    public ArcSpawnNodeReader(ScriptLayouts layouts)
    {
        _nodes = new ActivityNodeReader(layouts);
        ScriptMemberChain.ExpectReflected(layouts, ContainerClass, "StaticSpawnersMin", "StaticSpawnersMax", "StaticSpawners");
        _areas = new ActivityAreaReader(layouts);
        _container = layouts.Schemas().Of(ContainerClass);
    }

    /// <summary>
    /// The nodes of the map whose persistent level is <paramref name="map"/>, level by level in the given order. An activity
    /// area's whole tree is in the area's own level, which can be the persistent level or a generated cell.
    /// </summary>
    /// <param name="map">The map package.</param>
    /// <param name="cells">The map's generated cell packages.</param>
    /// <exception cref="InvalidDataException">
    /// An area, node or container does not decode, the nodes are not trees with unique names, or none leads to an ARC spawner.
    /// </exception>
    public ImmutableArray<ArcSpawnNode> Read(CookedPackage map, IEnumerable<CookedPackage> cells)
    {
        List<ArcSpawnNode> nodes = [];
        foreach (CookedPackage level in cells.Prepend(map))
        {
            // Subnodes are rows of the level's own nodes, which follow those of the levels before it.
            int first = nodes.Count;
            nodes.AddRange(ReadLevel(level, map.Name).Select(node => node with { Subnodes = [.. node.Subnodes.Select(subnode => first + subnode)] }));
        }

        if (nodes.Count == 0)
        {
            throw new InvalidDataException($"{map.Name} has no activity node that leads to an ARC spawner, in its persistent level or a cell");
        }

        return nodes.GroupBy(node => node.Name, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated
            ? throw new InvalidDataException($"Several activity nodes that lead to ARC spawners are named {repeated.Key}")
            : [.. nodes];
    }

    /// <summary>The nodes of one level of the map <paramref name="map"/>; none for a level without activity nodes.</summary>
    private ImmutableArray<ArcSpawnNode> ReadLevel(CookedPackage level, string map)
    {
        Dictionary<int, ActivityNode> nodes = [];
        Dictionary<int, ArcSpawnContainer> containers = [];
        int[] roots = [.. _areas.Roots(level)];
        foreach (ZenExport export in level.Exports)
        {
            if (export.Class == ActivityNodeReader.ScriptClass)
            {
                nodes[export.Index] = _nodes.Read(level, export) with { Name = ActivityAreaReader.NameInArea(level, export) };
            }
            else if (export.Class == s_container && Container(level, export, map) is { Spawners.Count: > 0 } container)
            {
                containers[export.Index] = container;
            }
        }

        if (nodes.Count > 0 && roots.Length == 0)
        {
            throw new InvalidDataException($"{level.Name} has activity nodes, but no activity area names a root node");
        }

        return Prune(nodes, containers, roots);
    }

    private static ImmutableArray<ArcSpawnNode> Prune(Dictionary<int, ActivityNode> nodes, Dictionary<int, ArcSpawnContainer> containers, IReadOnlyList<int> roots)
    {
        // Every node comes after its parent, so walking back sees a node's subnodes first.
        List<int> reached = Reached(nodes, roots);
        HashSet<int> leading = [];
        foreach (int index in Enumerable.Reverse(reached))
        {
            if (nodes[index].Activities.Any(containers.ContainsKey) || nodes[index].Subnodes.Any(leading.Contains))
            {
                leading.Add(index);
            }
        }

        int[] kept = [.. leading.Concat(leading.SelectMany(index => nodes[index].Subnodes)).Distinct().Order()];
        Dictionary<int, int> rows = kept.Index().ToDictionary(entry => entry.Item, entry => entry.Index);
        return [.. kept.Select(index => Row(nodes[index], leading.Contains(index)))];

        ArcSpawnNode Row(ActivityNode node, bool leads) => new(
            node.Name,
            node.Title ?? node.Name,
            node.ContentTags,
            node.ActiveAtOnce ? null : node.ActivationEvent,
            node.ActiveAtOnce,
            leads ? node.SubnodesMin : 0,
            leads ? node.SubnodesMax : 0,
            leads && node.Weighted,
            node.Weight,
            leads ? [.. node.Subnodes.Select(subnode => rows[subnode])] : [],
            [.. node.Activities.Where(containers.ContainsKey).Select(activity => containers[activity])]);
    }

    /// <summary>The nodes under <paramref name="roots"/>, each after its parent.</summary>
    private static List<int> Reached(Dictionary<int, ActivityNode> nodes, IReadOnlyList<int> roots)
    {
        List<int> reached = [];
        HashSet<int> seen = [];
        Queue<int> next = new(roots);
        while (next.TryDequeue(out int index))
        {
            if (!nodes.TryGetValue(index, out ActivityNode? node))
            {
                throw new InvalidDataException("An activity area or node lists an object that is not an activity node");
            }

            if (!seen.Add(index))
            {
                throw new InvalidDataException($"{node.Name}: the activity node is listed twice");
            }

            reached.Add(index);
            foreach (int subnode in node.Subnodes)
            {
                next.Enqueue(subnode);
            }
        }

        return reached;
    }

    /// <summary>The spawner range and the spawner actor names of a container; entries that name no spawner are left out.</summary>
    private ArcSpawnContainer Container(CookedPackage level, ZenExport export, string map)
    {
        const string LevelPrefix = ExportChains.PersistentLevel + ".";
        PropertyBag values = ActivityNodeReader.Properties(level, export, _container);
        SoftObjectPath[] spawners = [.. values.Get<object[]>("StaticSpawners", []).Cast<SoftObjectPath>().Where(path => !path.IsNull)];
        return spawners.FirstOrDefault(path => !MapCells.IsLevel(path.PackageName, map) || !path.SubPath.StartsWith(LevelPrefix, StringComparison.Ordinal)) is { } outside
            ? throw new InvalidDataException($"{level.Header.ExportPath(export.Index)}: {outside.Path} is not an actor of the map")
            : new ArcSpawnContainer(values.Get("StaticSpawnersMin", 0), values.Get("StaticSpawnersMax", 0), [.. spawners.Select(path => path.SubPath[LevelPrefix.Length..])]);
    }
}
