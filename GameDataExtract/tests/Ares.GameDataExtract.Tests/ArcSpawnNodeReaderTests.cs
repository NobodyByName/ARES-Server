using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>The activity nodes that pick ARC spawners, read from made-up levels of a map.</summary>
public sealed class ArcSpawnNodeReaderTests
{
    private const string Map = "/Game/Map";
    private const string Cell = "/Game/Map/_Generated_/Cell";
    private const string Tag = "RoundConfiguration.Standard";
    private const string None = "None";
    private const string First = "PersistentLevel.Spawner_1";
    private const string Second = "PersistentLevel.Spawner_2";
    private const byte LateEvent = 4;

    /// <summary>The exports, by index: the level, its activity area, then nodes and containers.</summary>
    private static readonly string[] s_exports = ["Map", "PersistentLevel", "Area", "Root", "Guards", "Late", "Loot", "Shelves", "Orphan", "Pick", "LatePick", "OrphanPick", "Empty"];

    private static readonly string[] s_names = [Map, .. s_exports, Tag, None, Cell, "Many"];

    [Fact]
    public void Nodes_that_lead_to_spawners_are_kept_with_every_subnode_they_draw_from()
    {
        ImmutableArray<ArcSpawnNode> nodes = Read(Exports());

        Assert.Equal(["Root", "Guards", "Late", "Loot"], nodes.Select(node => node.Name));
        ArcSpawnNode root = nodes[0];
        Assert.Equal(("Many", 1, 2, true, 1.0), (root.Title, root.SubnodesMin, root.SubnodesMax, root.Weighted, root.Weight));
        Assert.Equal([3, 1, 2], root.Subnodes);
        Assert.Equal([Tag], root.ContentTags);
        Assert.Empty(root.Containers);

        ArcSpawnContainer pick = Assert.Single(nodes[1].Containers);
        Assert.Equal((0, 2), (pick.Min, pick.Max));
        Assert.Equal(["Spawner_1", "Spawner_2"], pick.Spawners);
        Assert.Equal(("Guards", null, false, 1.0), (nodes[1].Title, nodes[1].ActivationEvent, nodes[1].ActiveAtOnce, nodes[1].Weight));

        // It takes part in the root's draw, but its own subnode leads nowhere.
        ArcSpawnNode loot = nodes[3];
        Assert.Equal((0, 0, false, 0.25), (loot.SubnodesMin, loot.SubnodesMax, loot.Weighted, loot.Weight));
        Assert.Empty(loot.Subnodes);
        Assert.Empty(loot.Containers);
    }

    [Theory]
    [InlineData(false, "SessionClimax")]
    [InlineData(true, null)]
    public void A_node_waits_for_its_session_event_unless_it_is_active_at_once(bool atOnce, string? expected)
    {
        ArcSpawnNode late = Read(Exports(late: Node([(4, [(byte)(atOnce ? 1 : 0)]), (5, [LateEvent]), (13, References("LatePick"))])))[2];

        Assert.Equal((expected, atOnce), (late.ActivationEvent, late.ActiveAtOnce));
    }

    [Fact]
    public void A_tree_in_a_generated_cell_reads_as_one_in_the_persistent_level()
    {
        ArcSpawnNodeReader reader = new(ScriptLayouts.Current);

        ImmutableArray<ArcSpawnNode> nodes = reader.Read(Empty(Map), [Empty(Cell), Level(Exports(), Cell)]);

        Assert.Equal(["Root", "Guards", "Late", "Loot"], nodes.Select(node => node.Name));
        Assert.Equal([3, 1, 2], nodes[0].Subnodes);
        Assert.Equal(["Spawner_1", "Spawner_2"], Assert.Single(nodes[1].Containers).Spawners);
    }

    [Fact]
    public void Trees_of_several_levels_follow_each_other()
    {
        (string Name, byte[] Payload)[] cell = Exports();
        cell[3].Name = "OtherRoot";
        cell[4].Name = "OtherGuards";
        cell[5].Name = "OtherLate";
        cell[6].Name = "OtherLoot";

        ImmutableArray<ArcSpawnNode> nodes = new ArcSpawnNodeReader(ScriptLayouts.Current).Read(Level(Exports()), [Level(cell, Cell)]);

        Assert.Equal(["Root", "Guards", "Late", "Loot", "OtherRoot", "OtherGuards", "OtherLate", "OtherLoot"], nodes.Select(node => node.Name));
        Assert.Equal([3, 1, 2], nodes[0].Subnodes);
        Assert.Equal([7, 5, 6], nodes[4].Subnodes);
    }

    [Fact]
    public void Nodes_that_are_objects_of_other_nodes_are_named_by_their_path()
    {
        (string Name, byte[] Payload)[] exports = Exports();
        exports[6].Name = "Guards";

        ImmutableArray<ArcSpawnNode> nodes = new ArcSpawnNodeReader(ScriptLayouts.Current).Read(Level(exports, outers: new Dictionary<int, int> { [6] = 5 }), []);

        Assert.Equal(["Root", "Guards", "Late", "Late.Guards"], nodes.Select(node => node.Name));
    }

    [Fact]
    public void Nodes_of_the_same_path_do_not_read() =>
        Assert.Contains("are named Root",
            Assert.Throws<InvalidDataException>(() => new ArcSpawnNodeReader(ScriptLayouts.Current).Read(Level(Exports()), [Level(Exports(), Cell)])).Message, StringComparison.Ordinal);

    [Fact]
    public void A_node_that_stores_no_content_tags_applies_to_standard_rounds()
    {
        ImmutableArray<ArcSpawnNode> nodes = Read(Exports(late: [.. PropertyBlocks.Fragment(2, 1, zeroes: true), .. PropertyBlocks.Fragment(10, 1, last: true), 1,
            .. References("LatePick"), 0, 0, 0, 0]));

        Assert.Equal([Tag], nodes[1].ContentTags);

        // Stored empty, which fits every round.
        Assert.Empty(nodes[2].ContentTags);
    }

    [Fact]
    public void A_map_without_a_node_that_leads_to_a_spawner_does_not_read()
    {
        ArcSpawnNodeReader reader = new(ScriptLayouts.Current);

        Assert.Contains("no activity node", Assert.Throws<InvalidDataException>(() => reader.Read(Empty(Map), [Empty(Cell)])).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Nodes_that_are_no_tree_do_not_read()
    {
        (string Name, byte[] Payload)[] twice = Exports(late: Node([(11, References("Guards")), (13, References("LatePick"))]));
        (string Name, byte[] Payload)[] notNode = Exports(late: Node([(11, References("Empty")), (13, References("LatePick"))]));
        (string Name, byte[] Payload)[] rootless = Exports();
        rootless[2] = ("Area", [.. PropertyBlocks.Header()]);

        Assert.Contains("listed twice", Assert.Throws<InvalidDataException>(() => Read(twice)).Message, StringComparison.Ordinal);
        Assert.Contains("not an activity node", Assert.Throws<InvalidDataException>(() => Read(notNode)).Message, StringComparison.Ordinal);
        Assert.Contains("names a root node", Assert.Throws<InvalidDataException>(() => Read(rootless)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Values_that_are_not_understood_do_not_read()
    {
        (string Name, byte[] Payload)[] unknownEvent = Exports(late: Node([(5, [9]), (13, References("LatePick"))]));
        (string Name, byte[] Payload)[] otherMap = Exports();
        otherMap[9] = ("Pick", Container(0, 1, (Tag, First)));

        Assert.Contains("ESessionEvent has no value 9", Assert.Throws<InvalidDataException>(() => Read(unknownEvent)).Message, StringComparison.Ordinal);
        Assert.Contains("is not an actor of the map", Assert.Throws<InvalidDataException>(() => Read(otherMap)).Message, StringComparison.Ordinal);
        Assert.Contains("inherits from an archetype",
            Assert.Throws<InvalidDataException>(() => Read(Exports(), new Dictionary<int, PackageObjectIndex> { [5] = PackageObjectIndex.FromExport(4) })).Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// The root draws one or two of its subnodes by weight: loot (which leads to shelves only), guards and a late node; the
    /// orphan is under no root, and one of the guards' containers lists no spawner.
    /// </summary>
    private static (string Name, byte[] Payload)[] Exports(byte[]? late = null) =>
    [
        ("Map", []),
        ("PersistentLevel", []),
        ("Area", [.. PropertyBlocks.Header(2), .. BitConverter.GetBytes(Reference("Root"))]),
        ("Root", Node([(0, Name("Many")), (2, [.. BitConverter.GetBytes(1), .. Name(Tag)]), (6, BitConverter.GetBytes(1)), (7, BitConverter.GetBytes(2)), (8, [1]),
            (11, References("Loot", "Guards", "Late"))])),
        ("Guards", Node([(13, References("Empty", "Pick"))])),
        ("Late", late ?? Node([(13, References("LatePick"))])),
        ("Loot", Node([(6, BitConverter.GetBytes(1)), (7, BitConverter.GetBytes(1)), (9, BitConverter.GetBytes(0.25)), (11, References("Shelves"))])),
        ("Shelves", Node([])),
        ("Orphan", Node([(13, References("OrphanPick"))])),
        ("Pick", [.. PropertyBlocks.Header(1, 2), .. BitConverter.GetBytes(2), .. Spawners((Map, First), (Cell, Second)), 0, 0, 0, 0]),
        ("LatePick", Container(1, 1, (Map, First))),
        ("OrphanPick", Container(1, 1, (Map, First))),
        ("Empty", Container(1, 1)),
    ];

    private static ImmutableArray<ArcSpawnNode> Read((string Name, byte[] Payload)[] exports, IReadOnlyDictionary<int, PackageObjectIndex>? templates = null) =>
        new ArcSpawnNodeReader(ScriptLayouts.Current).Read(Level(exports, templates: templates), []);

    /// <summary>The level package <paramref name="package"/> holding <paramref name="exports"/>, under the area unless <paramref name="outers"/> says otherwise.</summary>
    private static CookedPackage Level((string Name, byte[] Payload)[] exports, string package = Map, IReadOnlyDictionary<int, int>? outers = null,
        IReadOnlyDictionary<int, PackageObjectIndex>? templates = null) =>
        CookedPackage.Parse(SyntheticArchives.Package(package,
            [.. exports.Select((export, index) => (export.Name, Outer(index, outers), PackageObjectIndex.FromScriptPath(Class(index)), 0UL, export.Payload))],
            extraNames: s_names[(exports.Length + 1)..], templates: templates));

    /// <summary>A level package without activity objects.</summary>
    private static CookedPackage Empty(string package) => Level([.. Exports().Take(2)], package);

    private static PackageObjectIndex Outer(int index, IReadOnlyDictionary<int, int>? outers) =>
        index == 0 ? PackageObjectIndex.Null : PackageObjectIndex.FromExport(outers is not null && outers.TryGetValue(index, out int outer) ? outer : Math.Min(index - 1, 2));

    private static string Class(int index) => index switch
    {
        0 => "/Script/Engine.World",
        1 => "/Script/Engine.Level",
        2 => "/Script/Angelscript.ActivityArea",
        < 9 => "/Script/Angelscript.ActivityNode",
        _ => "/Script/Angelscript.StaticSpawnActivityContainer",
    };

    /// <summary>A node block holding <paramref name="members"/>, by index in the node class.</summary>
    private static byte[] Node((int Index, byte[] Value)[] members) =>
        [.. PropertyBlocks.Header([.. members.Select(member => member.Index)]), .. members.SelectMany(member => member.Value), 0, 0, 0, 0];

    private static byte[] Container(int min, int max, params (string Package, string Path)[] spawners) =>
        [.. PropertyBlocks.Header(0, 1, 2), .. BitConverter.GetBytes(min), .. BitConverter.GetBytes(max), .. Spawners(spawners), 0, 0, 0, 0];

    private static byte[] Spawners(params (string Package, string Path)[] spawners) =>
        [.. BitConverter.GetBytes(spawners.Length), .. spawners.SelectMany(spawner => (byte[])[.. Name(spawner.Package), .. Name("Map"), .. PropertyBlocks.String(spawner.Path)])];

    private static byte[] References(params string[] exports) => [.. BitConverter.GetBytes(exports.Length), .. exports.SelectMany(name => BitConverter.GetBytes(Reference(name)))];

    private static int Reference(string export) => Array.IndexOf(s_exports, export) + 1;

    private static byte[] Name(string name) => PropertyBlocks.Name(Array.IndexOf(s_names, name));
}
