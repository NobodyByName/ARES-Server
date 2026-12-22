using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>The game mode of a map's world settings, read from made-up settings that store different members before it.</summary>
public sealed class WorldSettingsTests
{
    private const int GameMode = -7;

    [Fact]
    public void The_game_mode_reads_whichever_members_a_map_stores_before_it()
    {
        byte[] number = BitConverter.GetBytes(3);
        byte[] vector = new byte[24];
        byte[] none = BitConverter.GetBytes(0);

        Assert.Equal(GameMode, Read());
        Assert.Equal(GameMode, Read(("WorldPartition", number), ("KillZ", number)));
        Assert.Equal(GameMode, Read(("MaxWorldLimits", vector), ("FullChangeBitCountXYZ", new byte[12]), ("BitCountForSmallChangeRotation", number),
            ("WorldSettingsExtensions", none), ("VisibilityAggressiveness", [1]), ("LevelInstancePivotOffset", vector), ("BaseNavmeshDataLayers", none)));
    }

    private static int Read(params (string Member, byte[] Value)[] before)
    {
        (int Index, byte[] Value)[] stored =
        [
            .. before.Append((Member: WorldSettingsMembers.DefaultGameMode, Value: BitConverter.GetBytes(GameMode)))
                .Select(member => (SchemaPrefix.IndexOf(WorldSettingsMembers.Schema, member.Member), member.Value)),
        ];
        byte[] block = [.. PropertyBlocks.Header([.. stored.Select(member => member.Index)]), .. stored.SelectMany(member => member.Value), 0, 0, 0, 0];
        CookedPackage package = CookedPackage.Parse(SyntheticArchives.Package("/Game/Map", [("WorldSettings", PackageObjectIndex.Null, PackageObjectIndex.Null, 0, block)]));
        return SchemaPrefix.Read(package, package.Exports[0], WorldSettingsMembers.Schema, [WorldSettingsMembers.DefaultGameMode])
            .Get<ObjectReference>(WorldSettingsMembers.DefaultGameMode).Value;
    }
}
