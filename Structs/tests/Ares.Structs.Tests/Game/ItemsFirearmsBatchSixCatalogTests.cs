using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchSixCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(9, ItemsFirearmsBatchSixCatalog.PersistenceAssets.Length);
        Assert.Equal(8, ItemsFirearmsBatchSixCatalog.Redirectors.Length);
        Assert.Equal(6, ItemsFirearmsBatchSixCatalog.UiMetaDataItems.Length);
        Assert.Single(ItemsFirearmsBatchSixCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchSixCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchSixCatalog.WeaponAnimations);
        Assert.Equal(4, ItemsFirearmsBatchSixCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchSixCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        foreach (FirearmBatchSixRedirectorDefinition item in ItemsFirearmsBatchSixCatalog.Redirectors)
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        }
        foreach (FirearmBatchSixUiMetaDataItemDefinition item in ItemsFirearmsBatchSixCatalog.UiMetaDataItems)
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
        }
    }

    [Fact]
    public void VerbatimIdsQualityLevelsAndAbsentFieldsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchSixCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchSixCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchSixPersistenceDefinition breachAction = Assert.Single(
            ItemsFirearmsBatchSixCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_BattleRifle_BreachAction_01");
        Assert.Equal("Online.Item.Weapon.Firearm.BattleRifle.BreachAction_01", breachAction.IdentifierTag);
        Assert.Equal(-1180768360, breachAction.AssetId);

        FirearmBatchSixPersistenceDefinition energyBurst = Assert.Single(
            ItemsFirearmsBatchSixCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_BattleRifle_EnergyBurst_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended", energyBurst.IdentifierTag);
        Assert.Equal(1340631445, energyBurst.AssetId);

        FirearmBatchSixSkinSlotDefinition skinSlot = Assert.Single(ItemsFirearmsBatchSixCatalog.SkinSlots);
        Assert.Null(skinSlot.PersistenceDataAsset);
        Assert.Equal(2, skinSlot.DevelopmentAvailability);
        Assert.Contains("ItemSkin.SkinnableItem.BattleRifleBreachAction01", skinSlot.Tags);

        FirearmBatchSixRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchSixCatalog.RecoilProfiles);
        Assert.Null(recoil.ProceduralSwingSpeed);
        Assert.Null(recoil.YawProceduralRange);
        Assert.Equal(2, recoil.SampleCount);

        FirearmBatchSixWeaponAnimationDefinition anim = Assert.Single(ItemsFirearmsBatchSixCatalog.WeaponAnimations);
        Assert.Null(anim.GunUpPose);
        Assert.Equal(1.75, anim.ReloadBlendOutPoint);
        Assert.Equal(6, anim.ReloadActionCount);

        FirearmBatchSixUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchSixCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_BattleRifle_BreachAction_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
