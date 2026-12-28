using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchTenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchTenCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchTenCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchTenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchTenCatalog.Exports,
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
        OnlineQuestImagesBatchTenExportDefinition raiderTool = Assert.Single(
            OnlineQuestImagesBatchTenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDestroyTickFireballPopsRaiderTool");
        Assert.Equal("Online.Image.QuestImage.TrialsDestroyTickPopFireballRaiderTool", raiderTool.IdentifierTagName);
        Assert.Equal(-1243491964, raiderTool.AssetId);

        OnlineQuestImagesBatchTenExportDefinition stiletto = Assert.Single(
            OnlineQuestImagesBatchTenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDestroyTickPopsFireballsStiletto");
        Assert.Equal("Online.Image.QuestImage.TrialsDestroyTicksPopsFireballsStiletto", stiletto.IdentifierTagName);
        Assert.Equal(-30020961, stiletto.AssetId);

        OnlineQuestImagesBatchTenExportDefinition almatera = Assert.Single(
            OnlineQuestImagesBatchTenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsOpenContainersAlmateraStation");
        Assert.Equal("Online.Image.QuestImage.TrialsOpenContainersAlmateraStation", almatera.IdentifierTagName);
        Assert.Equal(495663090, almatera.AssetId);
    }
}
