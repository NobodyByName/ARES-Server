using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchEighteenCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Single(ItemsFirearmsBatchEighteenCatalog.WeaponAnimations);
        Assert.Equal(10, ItemsFirearmsBatchEighteenCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchEighteenCatalog.Redirectors.Length);
        Assert.Equal(6, ItemsFirearmsBatchEighteenCatalog.UiMetaDataItems.Length);
        Assert.Equal(2, ItemsFirearmsBatchEighteenCatalog.StatModifiers.Length);
        Assert.Single(ItemsFirearmsBatchEighteenCatalog.UpgradeNodes);
        Assert.Equal(7, ItemsFirearmsBatchEighteenCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchEighteenCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchEighteenCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchEighteenCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Equal(6, item.QualityLevel);
            Assert.Equal(5, item.UpgradeLevel);
        });
    }

    [Fact]
    public void VerbatimIdsUpgradesModifiersAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchEighteenCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchEighteenCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchEighteenPersistenceDefinition lowTierT0 = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_SMG_LowTier_01_T0");
        Assert.Equal("Online.Item.Weapon.Firearm.SMG.LowTier_01.T0", lowTierT0.IdentifierTag);
        Assert.Equal(-302696283, lowTierT0.AssetId);

        FirearmBatchEighteenRedirectorDefinition redirectorT0 = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.Redirectors,
            static item => item.AssetName == "DA_Redirector_SMG_LowTier_01_T0");
        Assert.Null(redirectorT0.QualityLevel);

        FirearmBatchEighteenWeaponAnimationDefinition anim = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.WeaponAnimations);
        Assert.Equal(1.67, anim.ReloadActionTriggerTime);
        Assert.Equal(6, anim.ReloadActionCount);
        Assert.Null(anim.BaseReloadAnimSequence);

        FirearmBatchEighteenStatModifiersDefinition carbineMods = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.StatModifiers,
            static item => item.AssetName == "DA_StatModifiers_SMG_Medium_01_Carbine");
        Assert.Equal(7, carbineMods.Modifiers.Length);
        Assert.Null(carbineMods.OverrideBlockSprint);

        FirearmBatchEighteenStatModifiersDefinition sprintMods = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.StatModifiers,
            static item => item.AssetName == "DA_StatModifiers_SMG_Medium_01_SprintShooting");
        Assert.Empty(sprintMods.Modifiers);
        Assert.True(sprintMods.OverrideBlockSprint);

        FirearmBatchEighteenUpgradeNodeDefinition upgrade = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.UpgradeNodes);
        Assert.Equal(3, upgrade.Children.Length);
        Assert.Single(upgrade.IncompatibleNodeGroups);
        Assert.True(upgrade.IsAscensionNode);
        Assert.Null(upgrade.DisplayNameSource);
        Assert.Null(upgrade.DescriptionSource);

        FirearmBatchEighteenUndecodedExportDefinition bwaErr = Assert.Single(
            ItemsFirearmsBatchEighteenCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_SMG_Medium_01_Carbine");
        Assert.Contains("BWABlendSettings", bwaErr.SchemaError);
        Assert.Null(bwaErr.DecodedPayload);
    }
}
