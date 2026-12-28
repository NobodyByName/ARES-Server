using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchFifteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(8, ItemsFirearmsBatchFifteenCatalog.PersistenceAssets.Length);
        Assert.Equal(3, ItemsFirearmsBatchFifteenCatalog.Redirectors.Length);
        Assert.Equal(9, ItemsFirearmsBatchFifteenCatalog.UiMetaDataItems.Length);
        Assert.Equal(5, ItemsFirearmsBatchFifteenCatalog.Upgrades.Length);
        Assert.Single(ItemsFirearmsBatchFifteenCatalog.StatsMetaDataItems);
        Assert.Single(ItemsFirearmsBatchFifteenCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchFifteenCatalog.ItemAnimationContainers);
        Assert.Single(ItemsFirearmsBatchFifteenCatalog.RecoilProfiles);
        Assert.Equal(6, ItemsFirearmsBatchFifteenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchFifteenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchFifteenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchFifteenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchFifteenCatalog.Upgrades, static item =>
        {
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.WeaponMod);
        });
    }

    [Fact]
    public void VerbatimIdsUpgradesDispersionAndRecoilMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchFifteenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchFifteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchFifteenPersistenceDefinition silenced = Assert.Single(
            ItemsFirearmsBatchFifteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Pistol_Silenced_01");
        Assert.Equal("Online.Item.Weapon.Firearm.Pistol.Silenced_01", silenced.IdentifierTag);
        Assert.Equal(151930098, silenced.AssetId);

        FirearmBatchFifteenUpgradeDefinition semiAuto = Assert.Single(
            ItemsFirearmsBatchFifteenCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_Pistol_Silenced_01_SemiAuto");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_SEMIAUTO", semiAuto.DisplayNameKey);
        Assert.Equal(3, semiAuto.ItemEffectData.Length);

        FirearmBatchFifteenDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchFifteenCatalog.DispersionStates);
        Assert.Equal(12, dispersion.SampleCount);
        Assert.Equal(0.2, dispersion.MinDispersion);
        Assert.True(dispersion.LinearRecovery);

        FirearmBatchFifteenAnimationContainerDefinition anim = Assert.Single(ItemsFirearmsBatchFifteenCatalog.ItemAnimationContainers);
        Assert.Null(anim.ArchetypeAnimations);
        Assert.Null(anim.WeaponAnimations);
        Assert.Equal("Animation.Item.Weapon.Firearm.Pistol.Silenced", anim.AnimationTag);

        FirearmBatchFifteenRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchFifteenCatalog.RecoilProfiles);
        Assert.Equal(12, recoil.SampleCount);
        Assert.Null(recoil.RecoveryDelay);
        Assert.Null(recoil.AdsGainMultiplier);
        Assert.Equal(0.3, recoil.LerpSpeed);
    }
}
