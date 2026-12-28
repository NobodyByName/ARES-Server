using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchTenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchTenCatalog.PackageCount);
        Assert.Equal(37, ItemsSalvageBatchTenCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchTenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchTenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(12, ItemsSalvageBatchTenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(13, ItemsSalvageBatchTenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(12, ItemsSalvageBatchTenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(12, ItemsSalvageBatchTenCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvagePersistenceAndMetaDataRecordsMatchExtractedValues()
    {
        ItemsSalvageBatchTenExportDefinition geigerPersist = Assert.Single(ItemsSalvageBatchTenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_GeigerCounter");
        Assert.Equal("Online.Item.Salvage.GeigerCounter", geigerPersist.IdentifierTagName);
        Assert.Equal(426624588, geigerPersist.AssetId);

        ItemsSalvageBatchTenExportDefinition geigerMeta = Assert.Single(ItemsSalvageBatchTenCatalog.Exports, static e => e.PackagePath.EndsWith("DA_UIMetaData_Salvage_GeigerCounter", StringComparison.Ordinal) && e.ExportName == "UIGameplayItemMetaDataItem_0");
        Assert.Equal(4, geigerMeta.QualityLevel);
        Assert.Equal("/Game/Pioneer/Items/Salvage/GeigerCounter/T_UI_Icon_Salvage_GeigerCounter.T_UI_Icon_Salvage_GeigerCounter", geigerMeta.IconPath);
        Assert.Contains("UI.ItemClassification.Theme.Exodus", geigerMeta.DisplayTags);
        Assert.Null(geigerMeta.ItemName);
        Assert.Null(geigerMeta.Description);

        ItemsSalvageBatchTenExportDefinition geigerOuter = Assert.Single(ItemsSalvageBatchTenCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_GeigerCounter");
        Assert.Null(geigerOuter.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", geigerOuter.PropertyError);

        ItemsSalvageBatchTenExportDefinition jewelryPersist = Assert.Single(ItemsSalvageBatchTenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Jewelry_01");
        Assert.Equal("Online.Item.Salvage.Jewelry_01", jewelryPersist.IdentifierTagName);
        Assert.Equal(1401772000, jewelryPersist.AssetId);

        ItemsSalvageBatchTenExportDefinition labPersist = Assert.Single(ItemsSalvageBatchTenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_LaboratoryReagents");
        Assert.Equal("Online.Item.Salvage.LaboratoryReagents", labPersist.IdentifierTagName);
        Assert.Equal(1364313874, labPersist.AssetId);
    }
}
