using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchTwelveCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(26, OnlineQuestImagesBatchTwelveCatalog.PackageCount);
        Assert.Equal(26, OnlineQuestImagesBatchTwelveCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchTwelveCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(26, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchTwelveCatalog.Exports,
            static entry =>
            {
                Assert.Equal(0, entry.ExportIndex);
                Assert.Equal("ScriptImport:3a2e3362c240f94b", entry.ClassPath);
                Assert.Equal(24, entry.SerialSize);
                Assert.Null(entry.PropertyError);
                Assert.Null(entry.PropertiesJson);
                Assert.NotNull(entry.IdentifierTagName);
                Assert.NotNull(entry.AssetId);
            });
    }

    [Fact]
    public void KeyQuestImageRecordsMatchExtractedValues()
    {
        OnlineQuestImagesBatchTwelveExportDefinition defaultNoImage = Assert.Single(
            OnlineQuestImagesBatchTwelveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Trials_Default_NoImage");
        Assert.Equal("Online.Image.QuestImage.Trials_Default_NoImage", defaultNoImage.IdentifierTagName);
        Assert.Equal(544801847, defaultNoImage.AssetId);

        OnlineQuestImagesBatchTwelveExportDefinition weaponCase = Assert.Single(
            OnlineQuestImagesBatchTwelveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_WeaponCase");
        Assert.Equal("Online.Image.QuestImage.Weapon_Case", weaponCase.IdentifierTagName);
        Assert.Equal(-357212600, weaponCase.AssetId);

        OnlineQuestImagesBatchTwelveExportDefinition wreckage = Assert.Single(
            OnlineQuestImagesBatchTwelveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Wreckage");
        Assert.Equal("Online.Image.QuestImage.Wreckage", wreckage.IdentifierTagName);
        Assert.Equal(1492847171, wreckage.AssetId);
    }
}
