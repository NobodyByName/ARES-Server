using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchFiveCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchFiveCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchFiveCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchFiveCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchFiveCatalog.Exports,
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
        OnlineQuestImagesBatchFiveExportDefinition raiderDown = Assert.Single(
            OnlineQuestImagesBatchFiveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_RaiderDown");
        Assert.Equal("Online.Image.QuestImage.Raider_Down", raiderDown.IdentifierTagName);
        Assert.Equal(1922075369, raiderDown.AssetId);

        OnlineQuestImagesBatchFiveExportDefinition rocketeer = Assert.Single(
            OnlineQuestImagesBatchFiveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Rocketeer");
        Assert.Equal("Online.Image.QuestImage.DamageRocketeer", rocketeer.IdentifierTagName);
        Assert.Equal(-889817821, rocketeer.AssetId);

        OnlineQuestImagesBatchFiveExportDefinition safePassage = Assert.Single(
            OnlineQuestImagesBatchFiveCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Safe_Passage");
        Assert.Equal("Online.Image.QuestImage.Safe_Passage", safePassage.IdentifierTagName);
        Assert.Equal(398221846, safePassage.AssetId);
    }
}
