using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(8, ItemsFirearmsBatchOneCatalog.PersistenceAssets.Length);
        Assert.Equal(2, ItemsFirearmsBatchOneCatalog.ItemSkinSlots.Length);
        Assert.Equal(4, ItemsFirearmsBatchOneCatalog.Redirectors.Length);
        Assert.Equal(10, ItemsFirearmsBatchOneCatalog.UiMetaDataItems.Length);
        Assert.Equal(5, ItemsFirearmsBatchOneCatalog.UiStats.Length);
        Assert.Equal(2, ItemsFirearmsBatchOneCatalog.DispersionStates.Length);
        Assert.Equal(2, ItemsFirearmsBatchOneCatalog.RecoilProfiles.Length);
        Assert.Single(ItemsFirearmsBatchOneCatalog.WeaponAnimations);
        Assert.Equal(8, ItemsFirearmsBatchOneCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchOneCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchOneCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchOneCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
    }

    [Fact]
    public void VerbatimIdsStatsAndCurvesMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchOneCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchOneCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchOnePersistenceDefinition bullpupPersistence = Assert.Single(
            ItemsFirearmsBatchOneCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_Bullpup_01");
        Assert.Equal("Online.Item.Weapon.Rifle.AssaultRifle_01", bullpupPersistence.IdentifierTag);
        Assert.Equal(607122405, bullpupPersistence.AssetId);

        FirearmBatchOnePersistenceDefinition burstPersistence = Assert.Single(
            ItemsFirearmsBatchOneCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_Burst_01");
        Assert.Equal("Online.Item.Weapon.Firearm.AssaultRifle.Burst_01", burstPersistence.IdentifierTag);
        Assert.Equal(-2005124131, burstPersistence.AssetId);

        FirearmBatchOneUiStatDefinition fireRate = Assert.Single(
            ItemsFirearmsBatchOneCatalog.UiStats,
            static stat => stat.ExportName == "UIFloatingPointStat_2");
        Assert.Equal("ID_STATS_FIRE_RATE", fireRate.StatNameKey);
        Assert.Equal(350, fireRate.StatValue);
        Assert.Equal(1553116747, fireRate.PropertyHash);

        FirearmBatchOneRecoilProfileDefinition burstRecoil = Assert.Single(
            ItemsFirearmsBatchOneCatalog.RecoilProfiles,
            static profile => profile.AssetName == "DA_RecoilProfile_AssaultRifle_Burst_01");
        Assert.Equal(5, burstRecoil.ProceduralSwingSpeed);
        Assert.Equal(24, burstRecoil.SampleCount);

        FirearmBatchOneWeaponAnimationDefinition burstAnim = ItemsFirearmsBatchOneCatalog.WeaponAnimations[0];
        Assert.Null(burstAnim.GunUpPose);
        Assert.Equal(2.5, burstAnim.ReloadBlendOutPoint);
        Assert.Equal(2, burstAnim.ReloadActionTriggerTime);
        Assert.Equal(3, burstAnim.ReloadActionCount);
    }
}
