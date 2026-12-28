using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchThirtyTwoCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(10, ItemsSalvageBatchThirtyTwoCatalog.PackageCount);
        Assert.Equal(15, ItemsSalvageBatchThirtyTwoCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchThirtyTwoCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(10, distinctPackages);

        Assert.Equal(10, ItemsSalvageBatchThirtyTwoCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(5, ItemsSalvageBatchThirtyTwoCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(5, ItemsSalvageBatchThirtyTwoCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(5, ItemsSalvageBatchThirtyTwoCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(5, ItemsSalvageBatchThirtyTwoCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchThirtyTwoExportDefinition persist = Assert.Single(ItemsSalvageBatchThirtyTwoCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_VoltageConverter");
        Assert.Equal("Online.Item.Salvage.VoltageConverter", persist.IdentifierTagName);
        Assert.Equal(1552920566, persist.AssetId);

        ItemsSalvageBatchThirtyTwoExportDefinition outerUi = Assert.Single(ItemsSalvageBatchThirtyTwoCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_VoltageConverter");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
