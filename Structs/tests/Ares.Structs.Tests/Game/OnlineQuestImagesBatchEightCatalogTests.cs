using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchEightCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchEightCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchEightCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchEightCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchEightCatalog.Exports,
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
        OnlineQuestImagesBatchEightExportDefinition mediumAmmo = Assert.Single(
            OnlineQuestImagesBatchEightCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageARCMediumAmmo");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageARCMediumAmmo", mediumAmmo.IdentifierTagName);
        Assert.Equal(881824781, mediumAmmo.AssetId);

        OnlineQuestImagesBatchEightExportDefinition rivenTides = Assert.Single(
            OnlineQuestImagesBatchEightCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageARCRivenTidesBeach");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageARCRivenTidesBeach", rivenTides.IdentifierTagName);
        Assert.Equal(-2141869424, rivenTides.AssetId);

        OnlineQuestImagesBatchEightExportDefinition flyingMedium = Assert.Single(
            OnlineQuestImagesBatchEightCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageFlyingARCMediumAmmo");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageFlyingARCMediumAmmo", flyingMedium.IdentifierTagName);
        Assert.Equal(-1426000390, flyingMedium.AssetId);
    }
}
