using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatchElevenCatalogTests
{
    [Fact]
    public void CatalogMatchesExtractedPackageExportAndSchemaCounts()
    {
        Assert.Equal(25, ItemsSalvageBatchElevenCatalog.PackageCount);
        Assert.Equal(36, ItemsSalvageBatchElevenCatalog.Exports.Length);

        int distinctPackages = ItemsSalvageBatchElevenCatalog.Exports
            .Select(static e => e.PackagePath)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
        Assert.Equal(25, distinctPackages);

        Assert.Equal(25, ItemsSalvageBatchElevenCatalog.Exports.Count(static e => e.PropertiesJson is not null && e.PropertyError is null));
        Assert.Equal(11, ItemsSalvageBatchElevenCatalog.Exports.Count(static e => e.PropertiesJson is null && e.PropertyError is not null));
        Assert.Equal(14, ItemsSalvageBatchElevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.PersistenceDataAsset"));
        Assert.Equal(11, ItemsSalvageBatchElevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/Angelscript.UIGameplayItemMetaDataItem"));
        Assert.Equal(11, ItemsSalvageBatchElevenCatalog.Exports.Count(static e => e.ClassPath == "/Script/EmbarkUI.UIMetaDataAsset"));
    }

    [Fact]
    public void KeySalvagePersistenceAndMetaDataRecordsMatchExtractedValues()
    {
        ItemsSalvageBatchElevenExportDefinition ascensionPersist = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_LegendaryAscensionModule");
        Assert.Equal("Online.Item.Salvage.LegendaryAscensionModule", ascensionPersist.IdentifierTagName);
        Assert.Equal(-1627612951, ascensionPersist.AssetId);

        ItemsSalvageBatchElevenExportDefinition ascensionMeta = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.PackagePath.EndsWith("DA_UIMetaData_Salvage_LegendaryAscensionModule", StringComparison.Ordinal) && e.ExportName == "UIGameplayItemMetaDataItem_0");
        Assert.Equal(6, ascensionMeta.QualityLevel);
        Assert.Null(ascensionMeta.ItemName);
        Assert.Null(ascensionMeta.Description);

        ItemsSalvageBatchElevenExportDefinition arcCorePersist = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.ExportName == "DA_Persistence_Salvage_Mat_ARC_Core");
        Assert.Equal("Online.Item.Salvage.Mat_ARC_Core", arcCorePersist.IdentifierTagName);
        Assert.Equal(-1447314005, arcCorePersist.AssetId);

        ItemsSalvageBatchElevenExportDefinition arcCoreMeta = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.ExportName == "UIGameplayItemMetaDataItem_18");
        Assert.Equal(1, arcCoreMeta.QualityLevel);
        Assert.Equal(577L, arcCoreMeta.SerialSize);

        ItemsSalvageBatchElevenExportDefinition arcMetalMeta = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.ExportName == "UIGameplayItemMetaDataItem_36");
        Assert.Equal(2, arcMetalMeta.QualityLevel);

        ItemsSalvageBatchElevenExportDefinition heavyLaserOuter = Assert.Single(ItemsSalvageBatchElevenCatalog.Exports, static e => e.ExportName == "DA_UIMetaData_Salvage_HeavyDroneLaser_Part");
        Assert.Null(heavyLaserOuter.PropertiesJson);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", heavyLaserOuter.PropertyError);
    }
}
