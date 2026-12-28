using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchTenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(10, ItemsFirearmsBatchTenCatalog.PersistenceAssets.Length);
        Assert.Equal(8, ItemsFirearmsBatchTenCatalog.Redirectors.Length);
        Assert.Equal(6, ItemsFirearmsBatchTenCatalog.UiMetaDataItems.Length);
        Assert.Single(ItemsFirearmsBatchTenCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchTenCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchTenCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchTenCatalog.WeaponAnimations);
        Assert.Equal(3, ItemsFirearmsBatchTenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchTenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchTenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchTenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchTenCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsStatsAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchTenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchTenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchTenPersistenceDefinition snubnose = Assert.Single(
            ItemsFirearmsBatchTenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_HandCannon_DoubleAction_Snubnose_01");
        Assert.Equal("Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01", snubnose.IdentifierTag);
        Assert.Equal(2063369706, snubnose.AssetId);

        FirearmBatchTenPersistenceDefinition ascended = Assert.Single(
            ItemsFirearmsBatchTenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_HandCannon_SingleAction_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Rifle.HandCannon_01.Ascended", ascended.IdentifierTag);
        Assert.Equal(-876778121, ascended.AssetId);

        FirearmBatchTenDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchTenCatalog.DispersionStates);
        Assert.Equal(6, dispersion.SampleCount);
        Assert.Equal(7, dispersion.FireDispersionMax);
        Assert.Equal(10, dispersion.MaxDispersion);

        FirearmBatchTenRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchTenCatalog.RecoilProfiles);
        Assert.Equal(8, recoil.SampleCount);
        Assert.Equal(1.2, recoil.RecoverySpeed);
        Assert.Null(recoil.AdsGainMultiplier);
        Assert.Null(recoil.YawProceduralRange);

        FirearmBatchTenWeaponAnimationDefinition anim = Assert.Single(ItemsFirearmsBatchTenCatalog.WeaponAnimations);
        Assert.Null(anim.GunUpPose);
        Assert.Null(anim.ReloadActionBlendTimes);
        Assert.Equal(2.1, anim.ReloadBlendOutPoint);
        Assert.Equal(4, anim.ReloadActionCount);

        FirearmBatchTenUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchTenCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_HandCannon_DoubleAction_Snubnose_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
