using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Scripts;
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
    private const string AreaClass = "AActivityArea";
    private const string RootMember = "Activities";

    private static readonly PackageObjectIndex s_container = PackageObjectIndex.FromScriptPath("/Script/Angelscript.StaticSpawnActivityContainer");
    private static readonly PackageObjectIndex s_area = PackageObjectIndex.FromScriptPath("/Script/Angelscript.ActivityArea");

    private readonly ActivityNodeReader _nodes;
    private readonly StructSchema _container;
    private readonly StructSchema _area;

    /// <summary>A reader with the member chains of <paramref name="layouts"/>.</summary>
    /// <exception cref="InvalidDataException">A class the reader needs changed.</exception>
    public ArcSpawnNodeReader(ScriptLayouts layouts)
    {
        _nodes = new ActivityNodeReader(layouts);
        ScriptMemberChain.ExpectReflected(layouts, ContainerClass, "StaticSpawnersMin", "StaticSpawnersMax", "StaticSpawners");
        ScriptMemberChain.ExpectReflected(layouts, AreaClass, "Root", "GameplayTags", RootMember);
        ScriptTypeSchemas schemas = layouts.Schemas();
        _container = schemas.Of(ContainerClass);
        _area = schemas.Of(AreaClass);
    }

    /// <summary>The nodes of the persistent level <paramref name="level"/>; none for a map without activity nodes.</summary>
    /// <exception cref="InvalidDataException">An area, node or container does not decode, or the nodes are not a tree with unique names.</exception>
    public ImmutableArray<ArcSpawnNode> Read(CookedPackage level)
    {
        Dictionary<int, ActivityNode> nodes = [];
        Dictionary<int, ArcSpawnContainer> containers = [];
        List<int> roots = [];
        foreach (ZenExport export in level.Exports)
        {
            if (export.Class == ActivityNodeReader.ScriptClass)
            {
                nodes[export.Index] = _nodes.Read(level, export);
            }
            else if (export.Class == s_container && Container(level, export) is { Spawners.Count: > 0 } container)
            {
                containers[export.Index] = container;
            }
            else if (export.Class == s_area && Root(level, export) is { } root)
            {
                roots.Add(root);
            }
        }

        if (nodes.Count > 0 && roots.Count == 0)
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
        if (kept.GroupBy(index => nodes[index].Name, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
        {
            throw new InvalidDataException($"Several activity nodes that lead to ARC spawners are named {repeated.Key}");
        }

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
    private ArcSpawnContainer Container(CookedPackage level, ZenExport export)
    {
        const string LevelPrefix = ExportChains.PersistentLevel + ".";
        PropertyBag values = ActivityNodeReader.Properties(level, export, _container);
        SoftObjectPath[] spawners = [.. values.Get<object[]>("StaticSpawners", []).Cast<SoftObjectPath>().Where(path => !path.IsNull)];
        return spawners.FirstOrDefault(path => !IsOfMap(path.PackageName) || !path.SubPath.StartsWith(LevelPrefix, StringComparison.Ordinal)) is { } outside
            ? throw new InvalidDataException($"{level.Header.ExportPath(export.Index)}: {outside.Path} is not an actor of the map")
            : new ArcSpawnContainer(values.Get("StaticSpawnersMin", 0), values.Get("StaticSpawnersMax", 0), [.. spawners.Select(path => path.SubPath[LevelPrefix.Length..])]);

        // A spawner is in the map package or in one of the cells generated under it.
        bool IsOfMap(string package) => package == level.Name || package.StartsWith(level.Name + "/", StringComparison.Ordinal);
    }

    /// <summary>The export index of an activity area's root node, or null when it has none.</summary>
    private int? Root(CookedPackage level, ZenExport export)
    {
        PropertyBag values = PropertyReader.ReadPrefix(level, CookedPackage.StartOf(export), _area, out _);
        ObjectReference root = values.Get(RootMember, new ObjectReference(0));
        return root.IsNull ? null : root.Value - 1;
    }
}
