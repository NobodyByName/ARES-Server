using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTwentySevenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchTwentySevenCatalog.PackageCount);
        Assert.Equal(39, ItemsSalvageBatchTwentySevenCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchTwentySevenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchTwentySevenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(14, ItemsSalvageBatchTwentySevenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(11, ItemsSalvageBatchTwentySevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(14, ItemsSalvageBatchTwentySevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(14, ItemsSalvageBatchTwentySevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchTwentySevenExportDefinition persist = Assert.Single(ItemsSalvageBatchTwentySevenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Tellurion_01");
        Assert.Equal("Online.Item.Salvage.Tellurion_01", persist.IdentifierTagName);
        Assert.Equal(1704802225, persist.AssetId);

        ItemsSalvageBatchTwentySevenExportDefinition outerUi = Assert.Single(ItemsSalvageBatchTwentySevenCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_SynthesizedFuel");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
