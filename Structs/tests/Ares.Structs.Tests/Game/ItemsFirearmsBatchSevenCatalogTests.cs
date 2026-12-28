using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchSevenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(9, ItemsFirearmsBatchSevenCatalog.PersistenceAssets.Length);
        Assert.Equal(11, ItemsFirearmsBatchSevenCatalog.UiMetaDataItems.Length);
        Assert.Equal(5, ItemsFirearmsBatchSevenCatalog.Upgrades.Length);
        Assert.Equal(11, ItemsFirearmsBatchSevenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchSevenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchSevenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Equal(6, item.QualityLevel);
            Assert.Equal(5, item.UpgradeLevel);
        });
        Assert.All(ItemsFirearmsBatchSevenCatalog.Upgrades, static item =>
        {
            Assert.Null(item.WeaponMod);
            Assert.Null(item.DisplayNameSource);
            Assert.Null(item.DescriptionSource);
        });
    }

    [Fact]
    public void VerbatimIdsAscensionNodeAndLocalizationKeysMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchSevenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchSevenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchSevenPersistenceDefinition fullCombo = Assert.Single(
            ItemsFirearmsBatchSevenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_BattleRifle_EnergyBurst_01_BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds");
        Assert.Equal(
            "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.Ascended.BiggerMag_ChargedBurst_IncreasedBurst_IncendiaryRounds",
            fullCombo.IdentifierTag);
        Assert.Equal(1376381141, fullCombo.AssetId);

        FirearmBatchSevenUpgradeDefinition ascendedNode = Assert.Single(
            ItemsFirearmsBatchSevenCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_BattleRifle_EnergyBurst_01_Ascended");
        Assert.True(ascendedNode.IsAscensionNode);
        Assert.Equal(3, ascendedNode.ChildrenPaths.Length);

        FirearmBatchSevenUpgradeDefinition chargedBurst = Assert.Single(
            ItemsFirearmsBatchSevenCatalog.Upgrades,
            static item => item.AssetName == "DA_Upgrade_BattleRifle_EnergyBurst_01_ChargedBurst");
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_CHARGEDBURST", chargedBurst.DisplayNameKey);
        Assert.Equal("ST_ITEMDESC_ACSENDEDUPGRADE_CHARGEDBURST", chargedBurst.DescriptionKey);
        Assert.Equal(5, chargedBurst.ItemEffectData.Length);

        Assert.Equal(
            3,
            ItemsFirearmsBatchSevenCatalog.UiMetaDataItems.Count(static item =>
                item.FiringModeKey == "ID_ITEMDISPLAYTAG_FIRINGMODE_2ROUNDBURST"));
        Assert.Equal(
            8,
            ItemsFirearmsBatchSevenCatalog.UiMetaDataItems.Count(static item =>
                item.FiringModeKey == "ID_ITEMDISPLAYTAG_FIRINGMODE_CHARGEDBURST"));
    }
}
