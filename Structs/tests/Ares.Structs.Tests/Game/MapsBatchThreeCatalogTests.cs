using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class MapsBatchThreeCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_seven_packages_and_thirty_seven_exports()
    {
        Assert.Equal(37, MapsBatchThreeCatalog.Exports.Length);

        int distinctPackages = MapsBatchThreeCatalog.Exports
            .Select(e => e.PackagePath)
            .Distinct(StringComparer.Ordinal)
            .Count();
        Assert.Equal(27, distinctPackages);

        int decoded = 0;
        int unknown = 0;
        foreach (MapBatchThreeExportDefinition entry in MapsBatchThreeCatalog.Exports)
        {
            Assert.StartsWith("/Game/Pioneer/Maps/", entry.PackagePath);
            Assert.Null(entry.TrailingUnverifiedPayload);
            if (entry.SchemaDecoded)
            {
                decoded++;
                Assert.Equal("complete", entry.SchemaStatus);
            }
            else
            {
                unknown++;
                Assert.Null(entry.Identifier);
                Assert.Null(entry.AssetId);
                Assert.Null(entry.LevelPath);
                Assert.Null(entry.DevelopmentAvailability);
                Assert.Null(entry.PersistenceDataAssetImport);
                Assert.Null(entry.LocationTag);
                Assert.Null(entry.LocationNameKey);
                Assert.Null(entry.Difficulty);
                Assert.Null(entry.MapAreaCount);
                Assert.Null(entry.ExtractionPointCount);
                Assert.Null(entry.LightingScenarioCount);
                Assert.Null(entry.AiSpawnBudgetMultiplier);
                Assert.Null(entry.DistToBeConsideredClose);
            }
        }

        Assert.Equal(24, decoded);
        Assert.Equal(13, unknown);
    }

    [Fact]
    public void Persistence_assets_and_key_decoded_values_match_extraction()
    {
        MapBatchThreeExportDefinition frozenTrail = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Level_FrozenTrail_01");
        Assert.Equal("Online.Location.FrozenTrail", frozenTrail.Identifier);
        Assert.Equal(1538747736, frozenTrail.AssetId);

        MapBatchThreeExportDefinition combatValidation = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Level_CombatValidation");
        Assert.Equal("Online.Location.CombatValidation", combatValidation.Identifier);
        Assert.Equal(-1190681554, combatValidation.AssetId);

        MapBatchThreeExportDefinition mountainCompound = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Level_MountainCompound");
        Assert.Equal("Online.Location.MountainCompound", mountainCompound.Identifier);
        Assert.Equal(-2024805679, mountainCompound.AssetId);

        MapBatchThreeExportDefinition rivenTides = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_Persistence_Level_RivenTides_01");
        Assert.Equal("Online.Location.RivenTides", rivenTides.Identifier);
        Assert.Equal(-21263888, rivenTides.AssetId);

        MapBatchThreeExportDefinition enemySettings = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_FrozenTrail_EnemyWorldSettings");
        Assert.Equal(1.08, enemySettings.AiSpawnBudgetMultiplier);

        MapBatchThreeExportDefinition spawnSettings = Assert.Single(
            MapsBatchThreeCatalog.Exports,
            e => e.ExportName == "DA_MountainCompound_PlayerSpawnSettings");
        Assert.Equal(9000.0, spawnSettings.DistToBeConsideredClose);
    }

    [Fact]
    public void Undecoded_pioneer_gamemode_assets_keep_all_properties_null()
    {
        string[] undecodedNames =
        [
            "DA_MountainCompound_GameModeLevels_Salvage",
            "DA_RivenTides_01_GameModeLevels_Salvage",
            "DA_RivenTides_01_GameModeExclusiveLevels",
        ];

        foreach (string name in undecodedNames)
        {
            MapBatchThreeExportDefinition entry = Assert.Single(
                MapsBatchThreeCatalog.Exports,
                e => e.ExportName == name);
            Assert.False(entry.SchemaDecoded);
            Assert.StartsWith("error: No property chain is known for /Script/PioneerGameplay.", entry.SchemaStatus);
        }
    }
}
