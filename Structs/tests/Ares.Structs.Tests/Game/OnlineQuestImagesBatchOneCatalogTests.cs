using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchOneCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchOneCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchOneCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchOneCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, OnlineQuestImagesBatchOneCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(0, OnlineQuestImagesBatchOneCatalog.Exports.Count(static e => e.PropertyError is not null));
        Assert.Equal(25, OnlineQuestImagesBatchOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
    }

    [Fact]
    public void KeyQuestImageRecordsMatchExtractedValues()
    {
        OnlineQuestImagesBatchOneExportDefinition cache = Assert.Single(OnlineQuestImagesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_QuestImage_AbandonedRaiderCache");
        Assert.Equal("Online.Image.QuestImage.AbandonedRaiderCache", cache.IdentifierTagName);
        Assert.Equal(146701771, cache.AssetId);

        OnlineQuestImagesBatchOneExportDefinition ascended = Assert.Single(OnlineQuestImagesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_QuestImage_AscendedResearchIcon");
        Assert.Equal("Online.Image.QuestImage.AscendedResearch", ascended.IdentifierTagName);
        Assert.Equal(-2077326019, ascended.AssetId);

        OnlineQuestImagesBatchOneExportDefinition cantina = Assert.Single(OnlineQuestImagesBatchOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_QuestImage_CantinaConversation");
        Assert.Equal("Online.Image.QuestImage.CantinaConversation", cantina.IdentifierTagName);
        Assert.Equal(-1793546693, cantina.AssetId);
    }
}
