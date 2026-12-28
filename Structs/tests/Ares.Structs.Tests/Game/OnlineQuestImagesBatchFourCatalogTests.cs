using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchFourCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchFourCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchFourCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchFourCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchFourCatalog.Exports,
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
        OnlineQuestImagesBatchFourExportDefinition industrial = Assert.Single(
            OnlineQuestImagesBatchFourCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_IndustrialEspionage");
        Assert.Equal("Online.Image.QuestImage.IndustrialEspionage", industrial.IdentifierTagName);
        Assert.Equal(-1744515297, industrial.AssetId);

        OnlineQuestImagesBatchFourExportDefinition map = Assert.Single(
            OnlineQuestImagesBatchFourCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_Map");
        Assert.Equal("Online.Image.QuestImage.Map", map.IdentifierTagName);
        Assert.Equal(680145830, map.AssetId);

        OnlineQuestImagesBatchFourExportDefinition moreArcThree = Assert.Single(
            OnlineQuestImagesBatchFourCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_More_Arc_Part_Three");
        Assert.Equal("Online.Image.QuestImage.More_Arc_Part_Three", moreArcThree.IdentifierTagName);
        Assert.Equal(-1972309993, moreArcThree.AssetId);
    }
}
