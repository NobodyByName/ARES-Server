using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchSevenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchSevenCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchSevenCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchSevenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchSevenCatalog.Exports,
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
        OnlineQuestImagesBatchSevenExportDefinition rocketeers = Assert.Single(
            OnlineQuestImagesBatchSevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamage-Rocketeers");
        Assert.Equal("Online.Image.QuestImage.TrialsDamage-Rocketeers", rocketeers.IdentifierTagName);
        Assert.Equal(-130990579, rocketeers.AssetId);

        OnlineQuestImagesBatchSevenExportDefinition wasps = Assert.Single(
            OnlineQuestImagesBatchSevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamage-Wasps");
        Assert.Equal("Online.Image.QuestImage.TrialsDamage-Wasps", wasps.IdentifierTagName);
        Assert.Equal(12155230, wasps.AssetId);

        OnlineQuestImagesBatchSevenExportDefinition lightImpact = Assert.Single(
            OnlineQuestImagesBatchSevenCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageARCLightImpactGrenade");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageARCLightImpactGrenade", lightImpact.IdentifierTagName);
        Assert.Equal(-324681601, lightImpact.AssetId);
    }
}
