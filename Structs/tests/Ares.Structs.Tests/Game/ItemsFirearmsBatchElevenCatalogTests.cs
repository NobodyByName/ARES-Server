using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchElevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(6, ItemsFirearmsBatchElevenCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchElevenCatalog.Redirectors.Length);
        Assert.Equal(7, ItemsFirearmsBatchElevenCatalog.UiMetaDataItems.Length);
        Assert.Equal(2, ItemsFirearmsBatchElevenCatalog.FloatingPointStats.Length);
        Assert.Equal(3, ItemsFirearmsBatchElevenCatalog.ProgressBarStats.Length);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.StatGroups);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.StatsMetaDataItems);
        Assert.Equal(2, ItemsFirearmsBatchElevenCatalog.StatModifiers.Length);
        Assert.Equal(3, ItemsFirearmsBatchElevenCatalog.Upgrades.Length);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.VisualUpgrades);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchElevenCatalog.WeaponAnimations);
        Assert.Equal(7, ItemsFirearmsBatchElevenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchElevenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchElevenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchElevenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchElevenCatalog.Upgrades, static item =>
        {
            Assert.Null(item.WeaponMod);
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
        });
    }

    [Fact]
    public void VerbatimIdsUpgradesStatsAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchElevenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchElevenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchElevenPersistenceDefinition singleAction = Assert.Single(
            ItemsFirearmsBatchElevenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_HandCannon_SingleAction_01");
        Assert.Equal("Online.Item.Weapon.Rifle.HandCannon_01", singleAction.IdentifierTag);
        Assert.Equal(-1945077813, singleAction.AssetId);

        FirearmBatchElevenUpgradeDefinition splitter = Assert.Single(
            ItemsFirearmsBatchElevenCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_PROJECTILESPLITTER", splitter.DisplayNameKey);
        Assert.Null(splitter.IsAscensionNode);
        Assert.Equal(6, splitter.ItemEffectData.Length);

        FirearmBatchElevenFloatingPointStatDefinition rpm = Assert.Single(
            ItemsFirearmsBatchElevenCatalog.FloatingPointStats,
            static item => item.ExportName == "UIFloatingPointStat_2");
        Assert.Equal(820, rpm.StatValue);
        Assert.Null(rpm.CompareMode);
        Assert.Equal(1553116747, rpm.PropertyHash);

        FirearmBatchElevenDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchElevenCatalog.DispersionStates);
        Assert.Null(dispersion.VelocityDispersionMax);
        Assert.Null(dispersion.VelocityDispersion);
        Assert.Equal(3.75, dispersion.RecoverySpeed);

        FirearmBatchElevenUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchElevenCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_HandCannon_SingleAction_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
