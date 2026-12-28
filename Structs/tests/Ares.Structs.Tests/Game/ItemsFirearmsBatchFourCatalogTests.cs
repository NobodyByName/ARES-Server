using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchFourCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(7, ItemsFirearmsBatchFourCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchFourCatalog.Redirectors.Length);
        Assert.Equal(7, ItemsFirearmsBatchFourCatalog.UiMetaDataItems.Length);
        Assert.Equal(4, ItemsFirearmsBatchFourCatalog.Upgrades.Length);
        Assert.Single(ItemsFirearmsBatchFourCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchFourCatalog.RecoilProfiles);
        Assert.Equal(5, ItemsFirearmsBatchFourCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchFourCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchFourCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchFourCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
        });
        Assert.All(ItemsFirearmsBatchFourCatalog.Upgrades, static item =>
        {
            Assert.Null(item.WeaponMod);
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
        });
    }

    [Fact]
    public void VerbatimIdsQualityLevelsAndLocalizationKeysMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchFourCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchFourCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchFourPersistenceDefinition lowTier = Assert.Single(
            ItemsFirearmsBatchFourCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_LowTier_01");
        Assert.Equal("Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01", lowTier.IdentifierTag);
        Assert.Equal(1361649590, lowTier.AssetId);

        FirearmBatchFourPersistenceDefinition pneumaticAscended = Assert.Single(
            ItemsFirearmsBatchFourCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_Pneumatic_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended", pneumaticAscended.IdentifierTag);
        Assert.Equal(1913523666, pneumaticAscended.AssetId);

        FirearmBatchFourSkinSlotDefinition skinSlot = Assert.Single(ItemsFirearmsBatchFourCatalog.SkinSlots);
        Assert.Null(skinSlot.PersistenceDataAsset);
        Assert.Equal(2, skinSlot.DevelopmentAvailability);
        Assert.Contains("ItemSkin.SkinnableItem.AssaultRifleLowTier01", skinSlot.Tags);

        FirearmBatchFourUpgradeDefinition drumMag = Assert.Single(
            ItemsFirearmsBatchFourCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_AssaultRifle_LowTier_01_DrumMag");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_DRUMMAG", drumMag.DisplayNameKey);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_DRUMMAG", drumMag.DescriptionKey);
        Assert.Equal(7, drumMag.ItemEffectData.Length);

        FirearmBatchFourUpgradeDefinition incendiary = Assert.Single(
            ItemsFirearmsBatchFourCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_AssaultRifle_LowTier_01_IncendiaryRounds");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYROUNDS", incendiary.DisplayNameKey);

        FirearmBatchFourUpgradeDefinition moreReload = Assert.Single(
            ItemsFirearmsBatchFourCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_AssaultRifle_LowTier_01_MoreReload");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_MORERELOAD", moreReload.DisplayNameKey);

        FirearmBatchFourRedirectorDefinition lowTierT0 = Assert.Single(
            ItemsFirearmsBatchFourCatalog.Redirectors,
            static item => item.AssetName == "DA_Redirector_AssaultRifle_LowTier_01_T0");
        Assert.Null(lowTierT0.QualityLevel);

        FirearmBatchFourUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchFourCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_AssaultRifle_LowTier_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
