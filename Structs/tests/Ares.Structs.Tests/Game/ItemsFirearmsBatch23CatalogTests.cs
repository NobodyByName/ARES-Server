using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatch23CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsFirearmsBatch23Catalog.PackageCount);
        Assert.Equal(31, ItemsFirearmsBatch23Catalog.ExportCount);
        Assert.Equal(25, ItemsFirearmsBatch23Catalog.CompleteExportCount);
        Assert.Equal(6, ItemsFirearmsBatch23Catalog.UndecodedExportCount);

        Assert.Equal(10, ItemsFirearmsBatch23Catalog.PersistenceEntries.Count);
        Assert.Equal(6, ItemsFirearmsBatch23Catalog.UiMetadataEntries.Count);
        Assert.Equal(4, ItemsFirearmsBatch23Catalog.RedirectorEntries.Count);
        Assert.Equal(4, ItemsFirearmsBatch23Catalog.UpgradeEntries.Count);
        Assert.Single(ItemsFirearmsBatch23Catalog.WeaponAnimationEntries);
        Assert.Equal(6, ItemsFirearmsBatch23Catalog.UndecodedExports.Count);

        int completeCount = ItemsFirearmsBatch23Catalog.PersistenceEntries.Count
            + ItemsFirearmsBatch23Catalog.UiMetadataEntries.Count
            + ItemsFirearmsBatch23Catalog.RedirectorEntries.Count
            + ItemsFirearmsBatch23Catalog.UpgradeEntries.Count
            + ItemsFirearmsBatch23Catalog.WeaponAnimationEntries.Count;
        Assert.Equal(ItemsFirearmsBatch23Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsFirearmsBatch23Catalog.ExportCount,
            completeCount + ItemsFirearmsBatch23Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void RedirectorAndQualityLevelsPreservePresentAndAbsentValues()
    {
        int uiQualityCount = ItemsFirearmsBatch23Catalog.UiMetadataEntries.Count(e => e.QualityLevel is not null);
        int redirectorQualityCount = ItemsFirearmsBatch23Catalog.RedirectorEntries.Count(e => e.QualityLevel is not null);
        Assert.Equal(9, uiQualityCount + redirectorQualityCount);

        ItemsFirearmsBatch23RedirectorEntry t0 = ItemsFirearmsBatch23Catalog.RedirectorEntries
            .Single(e => e.AssetName == "DA_Redirector_SniperRifle_BoltAction_Medium_01_T0");
        Assert.Null(t0.QualityLevel);
        Assert.Null(t0.PersistenceDataAsset);
        Assert.Null(t0.ActualItem);
    }

    [Fact]
    public void UpgradeAndAnimationEntriesPreserveDecodedValuesAndNullUnresolvedRefs()
    {
        ItemsFirearmsBatch23UpgradeEntry ascended = ItemsFirearmsBatch23Catalog.UpgradeEntries
            .Single(e => e.AssetName == "DA_Upgrade_Special_BeamRifle_01_Ascended");
        Assert.True(ascended.IsAscensionNode);
        Assert.Equal(3, ascended.Children.Count);
        Assert.Single(ascended.IncompatibleNodeGroups);
        Assert.Equal(2, ascended.IncompatibleNodeGroups[0].Count);

        ItemsFirearmsBatch23UpgradeEntry antiWeakPoint = ItemsFirearmsBatch23Catalog.UpgradeEntries
            .Single(e => e.AssetName == "DA_Upgrade_Special_BeamRifle_01_AntiWeakPoint");
        Assert.Null(antiWeakPoint.WeaponMod);
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_ANTIWEAKPOINT", antiWeakPoint.DisplayName!.Key);
        Assert.Equal(2, antiWeakPoint.ItemEffectData.Count);
        Assert.Equal(67, antiWeakPoint.ItemEffectData[0].ModifierValue);
        Assert.Equal(60, antiWeakPoint.ItemEffectData[1].ModifierValue);

        ItemsFirearmsBatch23WeaponAnimationsEntry anim = Assert.Single(ItemsFirearmsBatch23Catalog.WeaponAnimationEntries);
        Assert.Equal("DA_WeaponAnimations_SniperRifle_BoltAction_Medium_01", anim.AssetName);
        Assert.Null(anim.GunUpPose);
        Assert.Equal(2.8, anim.BaseReloadBlendOutPoint);
        Assert.Equal(0.4, anim.ReloadActionTriggerTime);
        Assert.Equal(6, anim.ReloadActionCount);
        Assert.Equal([1d, 1.3d, 1.6d], anim.FireActionBlendOutPoints);
        Assert.True(anim.UseCustomOneHandedFireAction);
        Assert.Equal([1.15d], anim.OneHandedFireActionBlendOutPoints);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsFirearmsBatch23Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_11", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
            Assert.NotNull(entry.TinyIconPath);
        });

        Assert.All(ItemsFirearmsBatch23Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
