using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchTwelveCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(11, ItemsFirearmsBatchTwelveCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchTwelveCatalog.Redirectors.Length);
        Assert.Equal(6, ItemsFirearmsBatchTwelveCatalog.UiMetaDataItems.Length);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.StatsMetaDataItems);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.DispersionStates);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.SkinSlots);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.RecoilProfiles);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.VisualParts);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.VisualAnimationRefs);
        Assert.Single(ItemsFirearmsBatchTwelveCatalog.WeaponAnimations);
        Assert.Equal(4, ItemsFirearmsBatchTwelveCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchTwelveCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchTwelveCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchTwelveCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchTwelveCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsDispersionVisualsAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchTwelveCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchTwelveCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchTwelvePersistenceDefinition lmg = Assert.Single(
            ItemsFirearmsBatchTwelveCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_LMG_Medium_01");
        Assert.Equal("Online.Item.Weapon.Firearm.LMG.Medium_01", lmg.IdentifierTag);
        Assert.Equal(-1448953711, lmg.AssetId);

        FirearmBatchTwelvePersistenceDefinition pistolAscended = Assert.Single(
            ItemsFirearmsBatchTwelveCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_Pistol_01_Ascended");
        Assert.Equal("Online.Item.Weapon.Rifle.Pistol_01.Ascended", pistolAscended.IdentifierTag);
        Assert.Equal(-1040556465, pistolAscended.AssetId);

        FirearmBatchTwelveDispersionStateDefinition dispersion = Assert.Single(ItemsFirearmsBatchTwelveCatalog.DispersionStates);
        Assert.Equal(80, dispersion.SampleCount);
        Assert.True(dispersion.LinearRecovery);
        Assert.Equal(0.05, dispersion.PopRecoverySpeed);

        FirearmBatchTwelveRecoilProfileDefinition recoil = Assert.Single(ItemsFirearmsBatchTwelveCatalog.RecoilProfiles);
        Assert.Equal(1, recoil.SampleCount);
        Assert.Null(recoil.RecoverySpeed);
        Assert.Equal(0.2, recoil.ProceduralSwingSpeed);

        FirearmBatchTwelveVisualPartDefinition mag = Assert.Single(ItemsFirearmsBatchTwelveCatalog.VisualParts);
        Assert.Null(mag.Mesh);
        Assert.Equal("weapon_mag", mag.AttachmentSocket);

        FirearmBatchTwelveUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchTwelveCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_LMG_Medium_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
