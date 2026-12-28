using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchThreeCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchThreeCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchThreeCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchThreeCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchThreeCatalog.Exports,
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
        OnlineQuestImagesBatchThreeExportDefinition pendola = Assert.Single(
            OnlineQuestImagesBatchThreeCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_ExploringPendolaPass");
        Assert.Equal("Online.Image.QuestImage.ExploringPendolaPass", pendola.IdentifierTagName);
        Assert.Equal(1719523550, pendola.AssetId);

        OnlineQuestImagesBatchThreeExportDefinition forestSqouting = Assert.Single(
            OnlineQuestImagesBatchThreeCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_ForestSqouting");
        Assert.Equal("Online.Image.QuestImage.ForestSqouting", forestSqouting.IdentifierTagName);
        Assert.Equal(-1184161811, forestSqouting.AssetId);

        OnlineQuestImagesBatchThreeExportDefinition homeToRoost = Assert.Single(
            OnlineQuestImagesBatchThreeCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_HomeToRoost");
        Assert.Equal("Online.Image.QuestImage.HomeToRoost", homeToRoost.IdentifierTagName);
        Assert.Equal(2065900960, homeToRoost.AssetId);
    }
}
