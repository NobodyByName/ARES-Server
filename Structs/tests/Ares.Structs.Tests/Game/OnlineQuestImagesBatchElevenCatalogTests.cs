using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchElevenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchElevenCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchElevenCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchElevenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchElevenCatalog.Exports,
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
        OnlineQuestImagesBatchElevenExportDefinition cielo = Assert.Single(
            OnlineQuestImagesBatchElevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsOpenContainersCieloSerenoObservatory");
        Assert.Equal("Online.Image.QuestImage.TrialsOpenContainersCieloSerenoObservatory", cielo.IdentifierTagName);
        Assert.Equal(248872025, cielo.AssetId);

        OnlineQuestImagesBatchElevenExportDefinition comissary = Assert.Single(
            OnlineQuestImagesBatchElevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsOpenContainersComissarySupermarket");
        Assert.Equal("Online.Image.QuestImage.TrialsOpenContainersComissarySupermarket", comissary.IdentifierTagName);
        Assert.Equal(-1669205476, comissary.AssetId);

        OnlineQuestImagesBatchElevenExportDefinition husks = Assert.Single(
            OnlineQuestImagesBatchElevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsSearchHusksFrozenTrail");
        Assert.Equal("Online.Image.QuestImage.TrialsSearchHusksFrozenTrail", husks.IdentifierTagName);
        Assert.Equal(1970149816, husks.AssetId);
    }
}
