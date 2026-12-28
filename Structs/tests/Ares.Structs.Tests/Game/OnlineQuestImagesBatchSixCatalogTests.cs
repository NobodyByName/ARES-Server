using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchSixCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchSixCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchSixCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchSixCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchSixCatalog.Exports,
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
        OnlineQuestImagesBatchSixExportDefinition searchVictoryRidge = Assert.Single(
            OnlineQuestImagesBatchSixCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_SearchVictoryRidge");
        Assert.Equal("Online.Image.QuestImage.SearchVictoryRidge", searchVictoryRidge.IdentifierTagName);
        Assert.Equal(-931926883, searchVictoryRidge.AssetId);

        OnlineQuestImagesBatchSixExportDefinition someonesElsesShoes = Assert.Single(
            OnlineQuestImagesBatchSixCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_SomeonesElsesShoes");
        Assert.Equal("Online.Image.QuestImage.SomeonesElsesShoes", someonesElsesShoes.IdentifierTagName);
        Assert.Equal(854761467, someonesElsesShoes.AssetId);

        OnlineQuestImagesBatchSixExportDefinition stellaMontis3 = Assert.Single(
            OnlineQuestImagesBatchSixCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_StellaMontis_3");
        Assert.Equal("Online.Image.QuestImage.StellaMontis_3", stellaMontis3.IdentifierTagName);
        Assert.Equal(1504778635, stellaMontis3.AssetId);
    }
}
