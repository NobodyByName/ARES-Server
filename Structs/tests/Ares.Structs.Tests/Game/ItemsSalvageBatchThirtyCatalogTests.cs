using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchThirtyCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchThirtyCatalog.PackageCount);
        Assert.Equal(35, ItemsSalvageBatchThirtyCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchThirtyCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchThirtyCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(10, ItemsSalvageBatchThirtyCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(15, ItemsSalvageBatchThirtyCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(10, ItemsSalvageBatchThirtyCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(10, ItemsSalvageBatchThirtyCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchThirtyExportDefinition persist = Assert.Single(ItemsSalvageBatchThirtyCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Trinket_HuskLily");
        Assert.Equal("Online.Item.Salvage.Trinket_HuskLily", persist.IdentifierTagName);
        Assert.Equal(315544479, persist.AssetId);

        ItemsSalvageBatchThirtyExportDefinition outerUi = Assert.Single(ItemsSalvageBatchThirtyCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_Trinket_HuskLily");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
