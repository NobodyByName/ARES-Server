using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineQuestImagesBatchNineCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, OnlineQuestImagesBatchNineCatalog.PackageCount);
        Assert.Equal(25, OnlineQuestImagesBatchNineCatalog.Exports.Length);

        int distinctPackages = OnlineQuestImagesBatchNineCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.All(
            OnlineQuestImagesBatchNineCatalog.Exports,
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
        OnlineQuestImagesBatchNineExportDefinition snapBlast = Assert.Single(
            OnlineQuestImagesBatchNineCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageFlyingARCSnapBlast");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageFlyingARCSnapBlast", snapBlast.IdentifierTagName);
        Assert.Equal(-769159167, snapBlast.AssetId);

        OnlineQuestImagesBatchNineExportDefinition queensOrMatriarchs = Assert.Single(
            OnlineQuestImagesBatchNineCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDamageQueensOrMatriarchs");
        Assert.Equal("Online.Image.QuestImage.TrialsDamageQueensOrMatriarchs", queensOrMatriarchs.IdentifierTagName);
        Assert.Equal(-1979468164, queensOrMatriarchs.AssetId);

        OnlineQuestImagesBatchNineExportDefinition thrusters = Assert.Single(
            OnlineQuestImagesBatchNineCatalog.Exports,
            static e => e.ExportName == "DA_Persistence_QuestImage_TrialsDestroyARCThrusters");
        Assert.Equal("Online.Image.QuestImage.TrialsDestroyARCThrusters", thrusters.IdentifierTagName);
        Assert.Equal(-2019263593, thrusters.AssetId);
    }
}
