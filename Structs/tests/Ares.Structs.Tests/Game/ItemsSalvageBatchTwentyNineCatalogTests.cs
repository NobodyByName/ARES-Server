using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTwentyNineCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchTwentyNineCatalog.PackageCount);
        Assert.Equal(38, ItemsSalvageBatchTwentyNineCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchTwentyNineCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchTwentyNineCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(13, ItemsSalvageBatchTwentyNineCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(12, ItemsSalvageBatchTwentyNineCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(13, ItemsSalvageBatchTwentyNineCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(13, ItemsSalvageBatchTwentyNineCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvageRecordsAndUndecodedErrorsMatchExtractedValues()
    {
        ItemsSalvageBatchTwentyNineExportDefinition persist = Assert.Single(ItemsSalvageBatchTwentyNineCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Trinket_BoatModel_E");
        Assert.Equal("Online.Item.Salvage.Trinket_BoatModel_E", persist.IdentifierTagName);
        Assert.Equal(31661159, persist.AssetId);

        ItemsSalvageBatchTwentyNineExportDefinition outerUi = Assert.Single(ItemsSalvageBatchTwentyNineCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_Trinket_BoatModel_D_02");
        Assert.Null(outerUi.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", outerUi.PropertyError);
    }
}
