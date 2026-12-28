using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchThirteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(7, ItemsFirearmsBatchThirteenCatalog.PersistenceAssets.Length);
        Assert.Equal(12, ItemsFirearmsBatchThirteenCatalog.UiMetaDataItems.Length);
        Assert.Equal(5, ItemsFirearmsBatchThirteenCatalog.Upgrades.Length);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.ItemAnimationContainers);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.RecoilProfiles);
        Assert.Equal(2, ItemsFirearmsBatchThirteenCatalog.FloatingPointStats.Length);
        Assert.Equal(3, ItemsFirearmsBatchThirteenCatalog.ProgressBarStats.Length);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.StatsGroups);
        Assert.Single(ItemsFirearmsBatchThirteenCatalog.StatsMetaDataItems);
        Assert.Equal(11, ItemsFirearmsBatchThirteenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchThirteenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchThirteenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchThirteenCatalog.Upgrades, static item =>
        {
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.WeaponMod);
        });
        Assert.All(ItemsFirearmsBatchThirteenCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsUpgradesStatsAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchThirteenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchThirteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchThirteenPersistenceDefinition pistol = Assert.Single(
            ItemsFirearmsBatchThirteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Pistol_01");
        Assert.Equal("Online.Item.Weapon.Rifle.Pistol_01", pistol.IdentifierTag);
        Assert.Equal(-1369397808, pistol.AssetId);

        FirearmBatchThirteenUpgradeDefinition fullAuto = Assert.Single(
            ItemsFirearmsBatchThirteenCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_Pistol_01_FullAuto");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_FULLAUTO", fullAuto.DisplayNameKey);
        Assert.Equal(8, fullAuto.ItemEffectData.Length);

        FirearmBatchThirteenDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchThirteenCatalog.DispersionStates);
        Assert.Equal(12, dispersion.SampleCount);
        Assert.Null(dispersion.ZoomDuration);
        Assert.True(dispersion.LinearRecovery);

        FirearmBatchThirteenAnimationContainerDefinition anim = Assert.Single(ItemsFirearmsBatchThirteenCatalog.ItemAnimationContainers);
        Assert.Null(anim.ArchetypeAnimations);
        Assert.Null(anim.ArchetypeLocoStateAsset);
        Assert.Equal("Animation.Item.Weapon.Firearm.Pistol", anim.AnimationTag);

        FirearmBatchThirteenRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchThirteenCatalog.RecoilProfiles);
        Assert.Equal(12, recoil.SampleCount);
        Assert.Null(recoil.ProceduralSwingSpeed);
        Assert.Null(recoil.YawProceduralRange);
        Assert.Equal(0.375, recoil.LerpSpeed);

        FirearmBatchThirteenUndecodedExportDefinition floatErr = Assert.Single(
            ItemsFirearmsBatchThirteenCatalog.UndecodedExports,
            static item => item.ExportName == "UIFloatingPointStat_0");
        Assert.Contains("AttirbuteOverride", floatErr.SchemaError);
        Assert.Null(floatErr.DecodedPayload);

        FirearmBatchThirteenUndecodedExportDefinition progressErr = Assert.Single(
            ItemsFirearmsBatchThirteenCatalog.UndecodedExports,
            static item => item.ExportName == "UIProgressBarStat_0");
        Assert.Contains("Modifiers", progressErr.SchemaError);
        Assert.Null(progressErr.DecodedPayload);
    }
}
