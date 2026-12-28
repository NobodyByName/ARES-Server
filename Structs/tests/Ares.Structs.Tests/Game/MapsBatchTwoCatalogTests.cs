using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 34 exports from <c>next-batch-maps-2.json</c> and explicit nulls.</summary>
public sealed class MapsBatchTwoCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_thirty_four_exports_split_evenly()
    {
        Assert.Equal(34, MapsBatchTwoCatalog.Exports.Length);
        Assert.Equal(25, MapsBatchTwoCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(17, MapsBatchTwoCatalog.Exports.Count(e => e.SchemaDecoded));
        Assert.Equal(17, MapsBatchTwoCatalog.Exports.Count(e => !e.SchemaDecoded));

        foreach (MapBatchTwoExportDefinition entry in MapsBatchTwoCatalog.Exports)
        {
            Assert.True(entry.SerialSize > 0);
            Assert.Null(entry.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Unknown_schema_exports_leave_all_decoded_fields_null_and_preserve_exact_casing()
    {
        MapBatchTwoExportDefinition[] unknown = [.. MapsBatchTwoCatalog.Exports.Where(e => !e.SchemaDecoded)];
        Assert.Equal(17, unknown.Length);

        Assert.All(unknown, entry =>
        {
            Assert.StartsWith("error: No property chain is known for /Script/", entry.SchemaStatus, StringComparison.Ordinal);
            Assert.Null(entry.Identifier);
            Assert.Null(entry.AssetId);
            Assert.Null(entry.LevelPath);
            Assert.Null(entry.DevelopmentAvailability);
            Assert.Null(entry.PersistenceDataAssetImport);
            Assert.Null(entry.LocationTag);
            Assert.Null(entry.Difficulty);
            Assert.Null(entry.MapAreaCount);
            Assert.Null(entry.ExtractionPointCount);
            Assert.Null(entry.LightingScenarioCount);
        });

        Assert.Contains(unknown, entry => entry.ExportName == "DA_TheBLueGate_GameModeLevels_Salvage");
    }

    [Fact]
    public void Decoded_map_exports_preserve_verified_level_area_lighting_and_persistence_values()
    {
        MapBatchTwoExportDefinition persistence = MapsBatchTwoCatalog.Exports.Single(e => e.ExportName == "DA_Persistence_Level_TheDam_02");
        Assert.Equal("Online.Location.TheDam.02", persistence.Identifier);
        Assert.Equal(-636184135, persistence.AssetId);

        MapBatchTwoExportDefinition damArea = MapsBatchTwoCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/Maps/TheDam_02/DA_MapAreaInfo_TheDam_02_P", SchemaDecoded: true });
        Assert.Equal(34, damArea.MapAreaCount);
        Assert.Equal(8, damArea.ExtractionPointCount);
        Assert.Equal(-11, damArea.PersistenceDataAssetImport);

        MapBatchTwoExportDefinition blueGateArea = MapsBatchTwoCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/Maps/TheBlueGate_01/DA_MapAreaInfo_TheBlueGate_01_P", SchemaDecoded: true });
        Assert.Equal(28, blueGateArea.MapAreaCount);
        Assert.Equal(8, blueGateArea.ExtractionPointCount);

        MapBatchTwoExportDefinition spaceportArea = MapsBatchTwoCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/Maps/Spaceport_01/DA_MapAreaInfo_Spaceport_01_P", SchemaDecoded: true });
        Assert.Equal(35, spaceportArea.MapAreaCount);
        Assert.Equal(8, spaceportArea.ExtractionPointCount);

        MapBatchTwoExportDefinition damLighting = MapsBatchTwoCatalog.Exports.Single(e => e.ExportName == "DA_TheDam_01_LightingScenarios");
        Assert.Equal(12, damLighting.LightingScenarioCount);

        MapBatchTwoExportDefinition spaceportLocation = MapsBatchTwoCatalog.Exports.Single(e => e is { PackagePath: "/Game/Pioneer/Maps/Spaceport_01/DA_Spaceport_01_GameModeLocationMetaData", SchemaDecoded: true });
        Assert.Equal("GameMode.Location.Spaceport", spaceportLocation.LocationTag);
        Assert.Equal(3, spaceportLocation.Difficulty);
    }
}
