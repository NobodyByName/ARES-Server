using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;
using Ares.GameDataExtract.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>The choices between levels in an activity tree, read from a made-up map with one spawner.</summary>
public sealed class LevelChoiceReaderTests
{
    private const string Map = "/Game/Map";
    private const string Route = "/Game/Levels/LI_Route";
    private const string Standard = "RoundConfiguration.Standard";
    private const string Known = "CollectorRoutes";

    private static readonly string[] s_names = [Map, "Map", "PersistentLevel", "Area", "Node", "Pick", "Spawner", "Root", Standard, Route, "LI_Route", Known];

    [Fact]
    public void A_choice_has_its_levels_where_their_spawners_stand()
    {
        LevelChoice choice = Assert.Single(Read(1, 1, "PersistentLevel.Spawner"));

        Assert.Equal(("Node/0", 1, 1), (choice.Id, choice.Min, choice.Max));
        Assert.Equal(["Standard"], choice.Rounds);
        Assert.Equal([new ChosenLevel(Route, "LI_Route", new Vector3D(100, 200, 300), default)], choice.Levels);
        Assert.Empty(choice.ParentSelections);
    }

    [Fact]
    public void Levels_of_other_nodes_are_left_out() => Assert.Empty(Read(1, 1, "PersistentLevel.Spawner", "Node"));

    [Fact]
    public void Choices_that_no_raid_could_make_do_not_read()
    {
        Assert.Contains("range 1-2 of 1", Assert.Throws<InvalidDataException>(() => Read(1, 2, "PersistentLevel.Spawner")).Message, StringComparison.Ordinal);
        Assert.Contains("is not in its level", Assert.Throws<InvalidDataException>(() => Read(1, 1, "PersistentLevel.Gone")).Message, StringComparison.Ordinal);
    }

    private static ImmutableArray<LevelChoice> Read(int min, int max, string spawner, string title = Known)
    {
        string[] members = [.. ScriptLayouts.Current.Type(LevelInstanceSpawnerMembers.ActorClass).Members.Select(member => member.Name)];
        (int Index, byte[] Value)[] actor =
        [
            (Array.IndexOf(members, LevelInstanceSpawnerMembers.Root), BitConverter.GetBytes(7)),
            (Array.IndexOf(members, LevelInstanceSpawnerMembers.LevelInstance), [.. Name(Route), .. Name("LI_Route"), .. PropertyBlocks.String("")]),
        ];
        CookedPackage map = CookedPackage.Parse(SyntheticArchives.Package(Map,
            [
                Export("Map", PackageObjectIndex.Null, "/Script/Engine.World", []),
                Export("PersistentLevel", PackageObjectIndex.FromExport(0), "/Script/Engine.Level", []),
                Export("Area", PackageObjectIndex.FromExport(1), "/Script/Angelscript.ActivityArea", [.. PropertyBlocks.Header(2), .. BitConverter.GetBytes(4), 0, 0, 0, 0]),
                Export("Node", PackageObjectIndex.FromExport(2), "/Script/Angelscript.ActivityNode",
                    [.. PropertyBlocks.Header(0, 13), .. Name(title), .. BitConverter.GetBytes(1), .. BitConverter.GetBytes(5), 0, 0, 0, 0]),
                Export("Pick", PackageObjectIndex.FromExport(2), "/Script/Angelscript." + LevelInstanceSpawnerMembers.ContainerClass[1..],
                    [.. PropertyBlocks.Header(0, 1, 2), .. BitConverter.GetBytes(min), .. BitConverter.GetBytes(max), .. BitConverter.GetBytes(1),
                        .. PropertyBlocks.Header(0), .. Name(Map), .. Name("Map"), .. PropertyBlocks.String(spawner), 0, 0, 0, 0]),
                Export("Spawner", PackageObjectIndex.FromExport(1), "/Script/Angelscript." + LevelInstanceSpawnerMembers.ActorClass[1..],
                    [.. PropertyBlocks.Header([.. actor.OrderBy(member => member.Index).Select(member => member.Index)]),
                        .. actor.OrderBy(member => member.Index).SelectMany(member => member.Value), 0, 0, 0, 0]),
                Export("Root", PackageObjectIndex.FromExport(5), SceneComponentMembers.ClassPath,
                    [.. PropertyBlocks.Header(SceneComponentMembers.ScenePart + SceneComponentMembers.RelativeLocation), .. PropertyBlocks.Vector(100, 200, 300),
                        .. new byte[ComponentNativeData.HeadSize]]),
            ],
            extraNames: [Standard, Route, "LI_Route", Known]));
        const string Actor = "/Script/Angelscript.LevelInstanceSpawner";
        PackageCache packages = new(path => path == Map ? map : null, index => index == PackageObjectIndex.FromScriptPath(Actor) ? Actor : null);
        return new LevelChoiceReader(new MapRuleSources(packages, ScriptLayouts.Current), ScriptLayouts.Current, Map).Read([map]);
    }

    private static (string Name, PackageObjectIndex Outer, PackageObjectIndex Class, ulong PublicHash, byte[] Payload) Export(string name, PackageObjectIndex outer, string script, byte[] payload) =>
        (name, outer, PackageObjectIndex.FromScriptPath(script), 0, payload);

    private static byte[] Name(string name) => PropertyBlocks.Name(Array.IndexOf(s_names, name));
}
