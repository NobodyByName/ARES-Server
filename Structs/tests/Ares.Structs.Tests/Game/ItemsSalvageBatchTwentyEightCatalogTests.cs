using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTwentyEightCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchTwentyEightCatalog.PackageCount);
        Assert.Equal(37, ItemsSalvageBatchTwentyEightCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchTwentyEightCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchTwentyEightCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(12, ItemsSalvageBatchTwentyEightCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(13, ItemsSalvageBatchTwentyEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(12, ItemsSalvageBatchTwentyEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(12, ItemsSalvageBatchTwentyEightCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchTwentyEightExportDefinition persist = Assert.Single(ItemsSalvageBatchTwentyEightCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_TrainModel");
        Assert.Equal("Online.Item.Salvage.TrainModel", persist.IdentifierTagName);
        Assert.Equal(-388702456, persist.AssetId);

        ItemsSalvageBatchTwentyEightExportDefinition outerUi = Assert.Single(ItemsSalvageBatchTwentyEightCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_TornBlanket");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
