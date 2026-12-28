using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTwentySixCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchTwentySixCatalog.PackageCount);
        Assert.Equal(39, ItemsSalvageBatchTwentySixCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchTwentySixCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(14, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(1, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.EffectDataAsset"));
        Assert.Equal(10, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(14, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(14, ItemsSalvageBatchTwentySixCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchTwentySixExportDefinition persist = Assert.Single(ItemsSalvageBatchTwentySixCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_SilverTeaspoonSet_01");
        Assert.Equal("Online.Item.Salvage.SilverTeaspoonSet_01", persist.IdentifierTagName);
        Assert.Equal(373551009, persist.AssetId);

        ItemsSalvageBatchTwentySixExportDefinition outerUi = Assert.Single(ItemsSalvageBatchTwentySixCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_SignalAmplifier");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
