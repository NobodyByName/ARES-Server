using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchTwentyOneCatalogTests
{
    [Fact]
    public void CountsMatchExtractedBatch()
    {
        Assert.Equal(10, ItemsFirearmsBatchTwentyOneCatalog.PersistenceItems.Length);
        Assert.Equal(7, ItemsFirearmsBatchTwentyOneCatalog.RedirectorItems.Length);
        Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.SkinSlotItems);
        Assert.Equal(5, ItemsFirearmsBatchTwentyOneCatalog.UiGameplayItems.Length);
        Assert.Equal(4, ItemsFirearmsBatchTwentyOneCatalog.FloatingPointStats.Length);
        Assert.Equal(6, ItemsFirearmsBatchTwentyOneCatalog.ProgressBarStats.Length);
        Assert.Equal(2, ItemsFirearmsBatchTwentyOneCatalog.StatsGroups.Length);
        Assert.Equal(2, ItemsFirearmsBatchTwentyOneCatalog.StatsMetaDataItems.Length);
        Assert.Equal(3, ItemsFirearmsBatchTwentyOneCatalog.RawDecodedExports.Length);
        Assert.Equal(8, ItemsFirearmsBatchTwentyOneCatalog.ErroredExports.Length);
    }

    [Fact]
    public void ErroredExportsAndUnresolvedReferencesRemainNull()
    {
        Assert.All(ItemsFirearmsBatchTwentyOneCatalog.ErroredExports, static item =>
        {
            Assert.StartsWith("error:", item.SchemaStatus);
            Assert.Null(item.Properties);
        });

        Assert.All(ItemsFirearmsBatchTwentyOneCatalog.RedirectorItems, static item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.ActualItemPath);
        });

        Assert.All(ItemsFirearmsBatchTwentyOneCatalog.UiGameplayItems, static item =>
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.ItemName);
            Assert.Null(item.ItemName.Source);
            Assert.NotNull(item.Description);
            Assert.Null(item.Description.Source);
        });

        Assert.All(ItemsFirearmsBatchTwentyOneCatalog.SkinSlotItems, static item => Assert.Null(item.PersistenceDataAssetPath));
        Assert.All(ItemsFirearmsBatchTwentyOneCatalog.StatsMetaDataItems, static item => Assert.Null(item.PersistenceDataAssetPath));
    }

    [Fact]
    public void KeyVerbatimAssetNamesAndValuesArePreserved()
    {
        ItemsFirearmsBatch21PersistenceItem pumpT0 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_Shotgun_PumpAction_01_T0");
        Assert.Equal("Online.Item.Weapon.Rifle.Shotgun_02.0", pumpT0.IdentifierTag);
        Assert.Equal(-1123417641, pumpT0.AssetId);

        ItemsFirearmsBatch21PersistenceItem semiT3 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.PersistenceItems, static x => x.AssetName == "DA_Persistence_Shotgun_SemiAuto_01_T3");
        Assert.Equal("Online.Item.Weapon.Rifle.Rifle_Shotgun_01.3", semiT3.IdentifierTag);
        Assert.Equal(-630279513, semiT3.AssetId);

        ItemsFirearmsBatch21RedirectorItem redPumpT0 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.RedirectorItems, static x => x.AssetName == "DA_Redirector_Shotgun_PumpAction_01_T0");
        Assert.Null(redPumpT0.QualityLevel);

        ItemsFirearmsBatch21RedirectorItem redSemiT0 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.RedirectorItems, static x => x.AssetName == "DA_Redirector_Shotgun_SemiAuto_01_T0");
        Assert.Null(redSemiT0.QualityLevel);

        ItemsFirearmsBatch21RedirectorItem redSemiT2 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.RedirectorItems, static x => x.AssetName == "DA_Redirector_Shotgun_SemiAuto_01_T2");
        Assert.Equal(2, redSemiT2.QualityLevel);

        ItemsFirearmsBatch21UiGameplayItem ui250 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.UiGameplayItems, static x => x.ExportName == "UIGameplayItemMetaDataItem_250");
        Assert.Null(ui250.QualityLevel);
        Assert.Null(ui250.UpgradeLevel);

        ItemsFirearmsBatch21UiGameplayItem ui254 = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.UiGameplayItems, static x => x.ExportName == "UIGameplayItemMetaDataItem_254");
        Assert.Equal(4, ui254.QualityLevel);
        Assert.Equal(4, ui254.UpgradeLevel);

        ItemsFirearmsBatch21SkinSlotItem skinSlot = Assert.Single(ItemsFirearmsBatchTwentyOneCatalog.SkinSlotItems);
        Assert.Equal("DA_ItemSkinSlot_ShotgunSemiAuto01", skinSlot.AssetName);
        Assert.Equal(2, skinSlot.DevelopmentAvailability);
    }
}
