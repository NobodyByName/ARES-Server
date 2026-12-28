using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(12, ItemsFirearmsBatchThreeCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchThreeCatalog.Redirectors.Length);
        Assert.Equal(10, ItemsFirearmsBatchThreeCatalog.UiMetaDataItems.Length);
        Assert.Single(ItemsFirearmsBatchThreeCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchThreeCatalog.WeaponAnimations);
        Assert.Equal(7, ItemsFirearmsBatchThreeCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchThreeCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchThreeCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchThreeCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
        });
    }

    [Fact]
    public void VerbatimIdsQualityLevelsAndPermutationsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchThreeCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchThreeCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchThreePersistenceDefinition heavy = Assert.Single(
            ItemsFirearmsBatchThreeCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_Heavy_01");
        Assert.Equal("Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01", heavy.IdentifierTag);
        Assert.Equal(1293279143, heavy.AssetId);

        FirearmBatchThreePersistenceDefinition ascended = Assert.Single(
            ItemsFirearmsBatchThreeCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_AssaultRifle_LowTier_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Firearm.AssaultRifle.LowTier_01.Ascended", ascended.IdentifierTag);
        Assert.Equal(736160231, ascended.AssetId);

        Assert.Equal(
            5,
            ItemsFirearmsBatchThreeCatalog.UiMetaDataItems.Count(static item =>
                item.ItemNameKey == "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_LOWTIER_01"
                && item.QualityLevel == 6
                && item.UpgradeLevel == 5));

        FirearmBatchThreeUiMetaDataItemDefinition heavyBase = Assert.Single(
            ItemsFirearmsBatchThreeCatalog.UiMetaDataItems,
            static item =>
                item.ItemNameKey == "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_HEAVY_01"
                && item.InnerExportName == "UIGameplayItemMetaDataItem_0");
        Assert.Equal(3, heavyBase.QualityLevel);
        Assert.Null(heavyBase.UpgradeLevel);

        FirearmBatchThreeRedirectorDefinition heavyT0 = Assert.Single(
            ItemsFirearmsBatchThreeCatalog.Redirectors,
            static item => item.AssetName == "DA_Redirector_AssaultRifle_Heavy_01_T0");
        Assert.Null(heavyT0.QualityLevel);
    }
}
