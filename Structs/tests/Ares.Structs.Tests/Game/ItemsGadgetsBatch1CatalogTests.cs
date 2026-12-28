using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsGadgetsBatch1CatalogTests
{
    [Fact]
    public void PersistenceEntries_MatchExtractedGadgetIds()
    {
        IReadOnlyList<GadgetPersistenceBatch1Entry> entries = ItemsGadgetsBatch1Catalog.PersistenceEntries;

        Assert.Equal(3, entries.Count);
        Assert.Equal(3, entries.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal("Online.Item.Gadget.ARCFriendifierV2", ItemsGadgetsBatch1Catalog.PersistenceArcFriendifierV2.IdentifierTag);
        Assert.Equal(2058762606, ItemsGadgetsBatch1Catalog.PersistenceArcFriendifierV2.AssetId);
        Assert.Equal(1278703202, ItemsGadgetsBatch1Catalog.PersistenceBasicCamera.AssetId);
        Assert.Equal(-1153261528, ItemsGadgetsBatch1Catalog.PersistenceCamera.AssetId);
    }

    [Fact]
    public void UiMetadataAndSelfieAngles_KeepUnresolvedRefsAndOuterErrorsExplicit()
    {
        IReadOnlyList<GadgetUiMetaDataBatch1Entry> items = ItemsGadgetsBatch1Catalog.UiItemMetaDataEntries;
        IReadOnlyList<GadgetSelfieAngleBatch1Entry> angles = ItemsGadgetsBatch1Catalog.SelfieAngleEntries;

        Assert.Equal(3, items.Count);
        foreach (GadgetUiMetaDataBatch1Entry item in items)
        {
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.NotNull(item.OuterDecodeError);
        }

        Assert.Equal(4, ItemsGadgetsBatch1Catalog.UiMetaDataArcFriendifierV2.QualityLevel);
        Assert.Equal(2, ItemsGadgetsBatch1Catalog.UiMetaDataBasicCamera.QualityLevel);
        Assert.Equal(3, ItemsGadgetsBatch1Catalog.UiMetaDataCamera.QualityLevel);
        Assert.Equal(3, angles.Count);
        foreach (GadgetSelfieAngleBatch1Entry angle in angles)
        {
            Assert.NotNull(angle.OuterDecodeError);
            Assert.StartsWith("UI.SelfieAngle.", angle.SelfieAngleTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void CameraFiltersAndAnimations_PreserveTagsAndExplicitDecodeErrors()
    {
        IReadOnlyList<GadgetCameraFilterUiBatch1Entry> uiFilters = ItemsGadgetsBatch1Catalog.CameraFilterUiEntries;
        IReadOnlyList<GadgetCameraFilterDataBatch1Entry> dataFilters = ItemsGadgetsBatch1Catalog.CameraFilterDataEntries;
        IReadOnlyList<GadgetAnimationBatch1Entry> animations = ItemsGadgetsBatch1Catalog.AnimationEntries;

        Assert.Equal(5, uiFilters.Count);
        Assert.Equal("UI.CameraFilter.BlackAndWhite", ItemsGadgetsBatch1Catalog.CameraFilterUiBlackWhite.CameraFilterTag);
        Assert.Equal(false, ItemsGadgetsBatch1Catalog.CameraFilterUiNone.IconStateActive);
        Assert.Null(ItemsGadgetsBatch1Catalog.CameraFilterUiBlackWhite.IconStateActive);

        Assert.Equal(4, dataFilters.Count);
        Assert.Equal(3, dataFilters.Count(entry => entry.MetadataTag is null && entry.DecodeError is not null));
        Assert.Equal("UI.CameraFilter.None", ItemsGadgetsBatch1Catalog.CameraFilterNone.MetadataTag);

        Assert.Equal(7, animations.Count);
        Assert.Equal(4, animations.Count(entry => entry is { IsComplete: true, DecodeError: null }));
        Assert.Equal(3, animations.Count(entry => entry is { IsComplete: false, DecodeError: not null }));
    }
}
