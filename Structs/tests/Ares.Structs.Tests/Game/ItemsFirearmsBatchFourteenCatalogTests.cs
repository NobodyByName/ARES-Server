using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchFourteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(9, ItemsFirearmsBatchFourteenCatalog.PersistenceAssets.Length);
        Assert.Equal(8, ItemsFirearmsBatchFourteenCatalog.Redirectors.Length);
        Assert.Equal(6, ItemsFirearmsBatchFourteenCatalog.UiMetaDataItems.Length);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.StatsMetaDataItems);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.ItemAnimationContainers);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchFourteenCatalog.WeaponAnimations);
        Assert.Equal(3, ItemsFirearmsBatchFourteenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchFourteenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchFourteenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchFourteenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchFourteenCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsDispersionRecoilAndAnimationsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchFourteenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchFourteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchFourteenPersistenceDefinition hp = Assert.Single(
            ItemsFirearmsBatchFourteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Pistol_HighPower_01");
        Assert.Equal("Online.Item.Weapon.Firearm.Pistol.HighPower_01", hp.IdentifierTag);
        Assert.Equal(-2011391235, hp.AssetId);

        FirearmBatchFourteenPersistenceDefinition silenced = Assert.Single(
            ItemsFirearmsBatchFourteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Pistol_Silenced_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended", silenced.IdentifierTag);
        Assert.Equal(1503033239, silenced.AssetId);

        FirearmBatchFourteenDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchFourteenCatalog.DispersionStates);
        Assert.Equal(10, dispersion.SampleCount);
        Assert.Null(dispersion.FireDispersionMax);
        Assert.Equal(1.1, dispersion.ZoomDuration);

        FirearmBatchFourteenRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchFourteenCatalog.RecoilProfiles);
        Assert.Equal(12, recoil.SampleCount);
        Assert.Null(recoil.RecoveryDelay);
        Assert.Null(recoil.YawProceduralRange);
        Assert.Equal(0.35, recoil.LerpSpeed);

        FirearmBatchFourteenWeaponAnimationDefinition weaponAnim = Assert.Single(ItemsFirearmsBatchFourteenCatalog.WeaponAnimations);
        Assert.Null(weaponAnim.BaseReloadAnimSequence);
        Assert.Equal(10, weaponAnim.ReloadActionCount);
        Assert.Equal(2.33, weaponAnim.ReloadActionTriggerTime);
    }
}
