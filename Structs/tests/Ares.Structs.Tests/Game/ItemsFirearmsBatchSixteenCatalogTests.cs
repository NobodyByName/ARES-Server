using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchSixteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(8, ItemsFirearmsBatchSixteenCatalog.PersistenceAssets.Length);
        Assert.Equal(5, ItemsFirearmsBatchSixteenCatalog.Redirectors.Length);
        Assert.Equal(10, ItemsFirearmsBatchSixteenCatalog.UiMetaDataItems.Length);
        Assert.Equal(2, ItemsFirearmsBatchSixteenCatalog.DispersionStates.Length);
        Assert.Equal(2, ItemsFirearmsBatchSixteenCatalog.SkinSlots.Length);
        Assert.Equal(2, ItemsFirearmsBatchSixteenCatalog.RecoilProfiles.Length);
        Assert.Equal(2, ItemsFirearmsBatchSixteenCatalog.FloatingPointStats.Length);
        Assert.Equal(3, ItemsFirearmsBatchSixteenCatalog.ProgressBarStats.Length);
        Assert.Single(ItemsFirearmsBatchSixteenCatalog.StatsGroups);
        Assert.Equal(2, ItemsFirearmsBatchSixteenCatalog.StatsMetaDataItems.Length);
        Assert.Equal(8, ItemsFirearmsBatchSixteenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchSixteenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchSixteenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchSixteenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchSixteenCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsDispersionRecoilAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchSixteenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchSixteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchSixteenPersistenceDefinition smg = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_SMG_01");
        Assert.Equal("Online.Item.Weapon.Rifle.Rifle_SMG_01", smg.IdentifierTag);
        Assert.Equal(2073022999, smg.AssetId);

        FirearmBatchSixteenPersistenceDefinition lowTier = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_SMG_LowTier_01");
        Assert.Equal("Online.Item.Weapon.Firearm.SMG.LowTier_01", lowTier.IdentifierTag);
        Assert.Equal(235682990, lowTier.AssetId);

        FirearmBatchSixteenDispersionStateDefinition smgDisp = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.DispersionStates,
            static item => item.AssetName == "DA_DispersionState_SMG_01");
        Assert.Equal(30, smgDisp.SampleCount);
        Assert.Equal(0.3, smgDisp.MinDispersion);
        Assert.True(smgDisp.LinearRecovery);

        FirearmBatchSixteenRecoilProfileDefinition smgRecoil = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.RecoilProfiles,
            static item => item.AssetName == "DA_RecoilProfile_SMG_01");
        Assert.Equal(26, smgRecoil.SampleCount);
        Assert.Null(smgRecoil.RecoverySpeed);
        Assert.Equal(0.85, smgRecoil.AdsGainMultiplier);

        FirearmBatchSixteenUndecodedExportDefinition bwaErr = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_SMG_01");
        Assert.Contains("BWABlendSettings", bwaErr.SchemaError);
        Assert.Null(bwaErr.DecodedPayload);

        FirearmBatchSixteenUndecodedExportDefinition floatErr = Assert.Single(
            ItemsFirearmsBatchSixteenCatalog.UndecodedExports,
            static item => item.ExportName == "UIFloatingPointStat_0");
        Assert.Contains("AttirbuteOverride", floatErr.SchemaError);
        Assert.Null(floatErr.DecodedPayload);
    }
}
