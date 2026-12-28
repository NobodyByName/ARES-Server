using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class MapsBatch1CatalogTests
{
    [Fact]
    public void All_ContainsTwentyFiveMapPackagesWithExpectedDecodeCounts()
    {
        IReadOnlyList<MapsBatch1Entry> all = MapsBatch1Catalog.All;

        Assert.Equal(25, all.Count);
        Assert.Equal(25, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, entry => Assert.StartsWith("/Game/Pioneer/Maps/", entry.AssetPath, StringComparison.Ordinal));
        Assert.Equal(17, all.Count(entry => entry.SchemaStatus == "complete" && entry.OuterWrapperSchemaStatus is null));
        Assert.Equal(4, all.Count(entry => entry.SchemaStatus == "complete" && entry.OuterWrapperSchemaStatus is not null));
        Assert.Equal(4, all.Count(entry => entry.SchemaStatus.StartsWith("error:", StringComparison.Ordinal)));
    }

    [Fact]
    public void CompleteLevelsPersistenceAndLoadouts_MatchExtractedValues()
    {
        Assert.Equal(6, MapsBatch1Catalog.All.Count(entry => entry.LevelPath is not null && entry.DevelopmentAvailability == 2));
        Assert.Equal(-1973721684, MapsBatch1Catalog.PersistenceLevelBuriedCity01.AssetId);
        Assert.Equal("Online.Location.DeathMatch", MapsBatch1Catalog.PersistenceLevelDeathMatch.IdentifierTag);
        Assert.Equal(949076263, MapsBatch1Catalog.PersistenceLevelDeathMatch.AssetId);
        Assert.Equal(-216020230, MapsBatch1Catalog.PersistenceLevelOnboarding.AssetId);
        Assert.Equal(594749606, MapsBatch1Catalog.PersistenceLevelSpaceport01.AssetId);
        Assert.Equal(1519485851, MapsBatch1Catalog.PersistenceLevelTheBlueGate01.AssetId);
        Assert.Equal(11, MapsBatch1Catalog.BuriedCity01LightingScenarios.LightingScenariosCount);
        Assert.Equal(8, MapsBatch1Catalog.FrozenTrail01LightingScenarios.LightingScenariosCount);
        Assert.Equal(6, MapsBatch1Catalog.DeathmatchLoadoutAssaultRifleBurst01.ItemsToGiveCount);
        Assert.Equal(6, MapsBatch1Catalog.DeathmatchLoadoutAssaultRifleLowTier01.ItemsToGiveCount);
        Assert.Equal(6, MapsBatch1Catalog.DeathmatchLoadoutBattleRifleBreachAction01.ItemsToGiveCount);
    }

    [Fact]
    public void PartiallyDecodedAndUndecodedEntries_PreserveExplicitNulls()
    {
        Assert.Equal("GameMode.Location.BuriedCity", MapsBatch1Catalog.BuriedCity01GameModeLocationMetaData.LocationTag);
        Assert.Equal(3, MapsBatch1Catalog.BuriedCity01GameModeLocationMetaData.Difficulty);
        Assert.True(MapsBatch1Catalog.BuriedCity01GameModeLocationMetaData.HasSupportForOptionalCondition);
        Assert.Equal(3, MapsBatch1Catalog.BuriedCity01GameModeLocationMetaData.LootTypesCount);
        Assert.Equal("GameMode.Location.FrozenTrail", MapsBatch1Catalog.FrozenTrail01GameModeLocationMetaData.LocationTag);
        Assert.Equal(30, MapsBatch1Catalog.MapAreaInfoBuriedCity01P.MapAreasCount);
        Assert.Equal(8, MapsBatch1Catalog.MapAreaInfoBuriedCity01P.ExtractionPointsCount);

        MapsBatch1Entry[] undecoded =
        [
            MapsBatch1Catalog.BuriedCity01GameModeExclusiveLevels,
            MapsBatch1Catalog.BuriedCity01GameModeLevelsSalvage,
            MapsBatch1Catalog.BuriedCity01HierarchicalHeightMap,
            MapsBatch1Catalog.FrozenTrail01GameModeLevelsSalvage,
        ];
        Assert.All(undecoded, entry =>
        {
            Assert.Null(entry.LevelPath);
            Assert.Null(entry.DevelopmentAvailability);
            Assert.Null(entry.IdentifierTag);
            Assert.Null(entry.AssetId);
            Assert.Null(entry.LocationTag);
            Assert.Null(entry.Difficulty);
            Assert.Null(entry.HasSupportForOptionalCondition);
            Assert.Null(entry.LootTypesCount);
            Assert.Null(entry.LightingScenariosCount);
            Assert.Null(entry.ItemsToGiveCount);
            Assert.Null(entry.MapAreasCount);
            Assert.Null(entry.ExtractionPointsCount);
        });
    }
}
