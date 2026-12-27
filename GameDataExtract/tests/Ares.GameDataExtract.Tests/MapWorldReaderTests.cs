using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>Reading a map's persistent world objects, including level-instance maps without a world data layers actor.</summary>
public sealed class MapWorldReaderTests
{
    [Fact]
    public void A_map_with_one_world_data_layers_actor_returns_its_name()
    {
        MapWorldObjects world = MapWorldReader.Read(Map(dataLayersActors: ["WorldDataLayers_1"]));

        Assert.Equal("PracticeRangeArray", world.WorldName);
        Assert.Equal("PersistentLevel", world.PersistentLevelName);
        Assert.Equal("PracticeRangeArray_C_0", world.LevelScriptActorName);
        Assert.Equal("/Game/Pioneer/Maps/PracticeRangeArray/PracticeRangeArray.PracticeRangeArray_C", world.LevelScriptClass);
        Assert.Equal("WorldDataLayers_1", world.WorldDataLayersActorName);
    }

    [Fact]
    public void A_level_instance_map_without_a_world_data_layers_actor_reads_with_empty_name()
    {
        MapWorldObjects world = MapWorldReader.Read(Map(dataLayersActors: []));

        Assert.Equal("PracticeRangeArray", world.WorldName);
        Assert.Equal("PersistentLevel", world.PersistentLevelName);
        Assert.Equal("PracticeRangeArray_C_0", world.LevelScriptActorName);
        Assert.Equal(string.Empty, world.WorldDataLayersActorName);
    }

    [Fact]
    public void A_map_with_more_than_one_world_data_layers_actor_throws()
    {
        InvalidDataException error = Assert.Throws<InvalidDataException>(() => MapWorldReader.Read(Map(dataLayersActors: ["WDL_1", "WDL_2"])));

        Assert.Contains("more than one world data layers actor", error.Message, StringComparison.Ordinal);
    }

    private static CookedPackage Map(params string[] dataLayersActors)
    {
        PackageObjectIndex scriptClass = PackageObjectIndex.FromExport(2);
        PackageObjectIndex wdlClass = PackageObjectIndex.FromScriptPath(MapWorldClasses.WorldDataLayers);
        (string Name, PackageObjectIndex Outer, PackageObjectIndex Class, ulong PublicHash, byte[] Payload)[] exports =
        [
            ("PracticeRangeArray", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(MapWorldClasses.World), 0, []),
            ("PersistentLevel", PackageObjectIndex.FromExport(0), PackageObjectIndex.FromScriptPath(MapWorldClasses.Level), 0, []),
            ("PracticeRangeArray_C", PackageObjectIndex.Null, PackageObjectIndex.Null, 0, []),
            ("PracticeRangeArray_C_0", PackageObjectIndex.FromExport(1), scriptClass, 0, []),
            .. dataLayersActors.Select(name => (name, PackageObjectIndex.FromExport(1), wdlClass, 0UL, Array.Empty<byte>())),
        ];
        return CookedPackage.Parse(SyntheticArchives.Package("/Game/Pioneer/Maps/PracticeRangeArray/PracticeRangeArray", exports));
    }
}
