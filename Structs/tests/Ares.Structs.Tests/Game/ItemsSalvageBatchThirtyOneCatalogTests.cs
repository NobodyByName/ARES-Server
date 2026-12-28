using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchThirtyOneCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchThirtyOneCatalog.PackageCount);
        Assert.Equal(36, ItemsSalvageBatchThirtyOneCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchThirtyOneCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(11, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(1, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.GadgetAnimationContainer"));
        Assert.Equal(13, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(11, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(11, ItemsSalvageBatchThirtyOneCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchThirtyOneExportDefinition persist = Assert.Single(ItemsSalvageBatchThirtyOneCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Trinket_RubberDuck_Scrappy");
        Assert.Equal("Online.Item.Salvage.Trinket_RubberDuck_Scrappy", persist.IdentifierTagName);
        Assert.Equal(-1376425844, persist.AssetId);

        ItemsSalvageBatchThirtyOneExportDefinition outerUi = Assert.Single(ItemsSalvageBatchThirtyOneCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_Trinket_RubberDuck_Lance");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
