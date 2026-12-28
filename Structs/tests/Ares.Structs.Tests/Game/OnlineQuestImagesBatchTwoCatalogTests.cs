using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchTwoCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchTwoCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchTwoCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchTwoCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchTwoCatalog.Exports,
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
        OnlineQuestImagesBatchTwoExportDefinition celesteFace = Assert.Single(
            OnlineQuestImagesBatchTwoCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_CelesteFace");
        Assert.Equal("Online.Image.QuestImage.CelesteFace", celesteFace.IdentifierTagName);
        Assert.Equal(-941970041, celesteFace.AssetId);

        OnlineQuestImagesBatchTwoExportDefinition dockAny = Assert.Single(
            OnlineQuestImagesBatchTwoCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_DOCK_Levels_Any");
        Assert.Equal("Online.Image.QuestImage.DOCK_Levels_Any", dockAny.IdentifierTagName);
        Assert.Equal(1370659961, dockAny.AssetId);

        OnlineQuestImagesBatchTwoExportDefinition espresso = Assert.Single(
            OnlineQuestImagesBatchTwoCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Espresso");
        Assert.Equal("Online.Image.QuestImage.Espresso", espresso.IdentifierTagName);
        Assert.Equal(1181764022, espresso.AssetId);
    }
}
