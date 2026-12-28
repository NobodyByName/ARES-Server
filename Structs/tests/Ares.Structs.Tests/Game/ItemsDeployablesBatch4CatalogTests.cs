using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsDeployablesBatch4CatalogTests
{
    [Fact]
    public void PersistenceAndPingEntries_PreserveVerbatimTagsAndIds()
    {
        IReadOnlyList<DeployablePersistenceBatch4Entry> persistence = ItemsDeployablesBatch4Catalog.PersistenceEntries;
        IReadOnlyList<DeployablePingInfoBatch4Entry> pings = ItemsDeployablesBatch4Catalog.PingInfoEntries;

        Assert.Equal(3, persistence.Count);
        Assert.Equal(3, persistence.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal("Online.Item.Salvage.Meerkat_Part", ItemsDeployablesBatch4Catalog.PersistenceSalvageMeerkatPartTurret.IdentifierTag);
        Assert.Equal(2086312520, ItemsDeployablesBatch4Catalog.PersistenceSalvageMeerkatPartTurret.AssetId);
        Assert.Equal(1117029558, ItemsDeployablesBatch4Catalog.PersistenceRemoteFlareTrap.AssetId);
        Assert.Equal(-600381599, ItemsDeployablesBatch4Catalog.PersistenceSalvagePingerPart.AssetId);

        Assert.Equal(4, pings.Count);
        Assert.Equal("DialogueBucketParameter.Item.SkulkerTargeter", ItemsDeployablesBatch4Catalog.PingInfoSalvageMeerkatPartTurret.DialogueTag);
        Assert.Equal("DialogueBucketParameter.Item.SpotterRelay", ItemsDeployablesBatch4Catalog.PingInfoPingerPart.DialogueTag);
    }

    [Fact]
    public void UiMetaDataEntries_KeepUnresolvedRefsAndOuterErrorsExplicit()
    {
        IReadOnlyList<DeployableUiMetaDataBatch4Entry> uiEntries = ItemsDeployablesBatch4Catalog.UiMetaDataEntries;

        Assert.Equal(4, uiEntries.Count);
        foreach (DeployableUiMetaDataBatch4Entry entry in uiEntries)
        {
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.OuterDecodeError);
        }

        Assert.Null(ItemsDeployablesBatch4Catalog.UiMetaDataRemoteFlareTrapStats.ItemNameKey);
        Assert.Null(ItemsDeployablesBatch4Catalog.UiMetaDataRemoteFlareTrapStats.QualityLevel);
        Assert.Equal(2, ItemsDeployablesBatch4Catalog.UiMetaDataSalvageMeerkatPartTurret.ItemEffects.Count);
        Assert.Equal(9, ItemsDeployablesBatch4Catalog.UiMetaDataSalvageMeerkatPartTurret.ItemEffects[0].ModifierValue);
        Assert.Equal(25, ItemsDeployablesBatch4Catalog.UiMetaDataSalvageMeerkatPartTurret.ItemEffects[1].ModifierValue);
    }

    [Fact]
    public void EffectAndAnimationEntries_CoverRemainingFourteenAssets()
    {
        Assert.Equal(8, ItemsDeployablesBatch4Catalog.EffectEntries.Count);
        Assert.Equal(6, ItemsDeployablesBatch4Catalog.AnimationEntries.Count);
    }
}
