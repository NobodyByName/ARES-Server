using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch3CatalogTests
{
    [Fact]
    public void Items_ContainsSixteenDistinctEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineItemBatch3Entry> items = OnlineItemsBatch3Catalog.Items;

        Assert.Equal(16, items.Count);
        Assert.Equal(16, items.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch3Entry entry in items)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.NotEmpty(entry.Tags);
        }
    }

    [Fact]
    public void WorkshopAndOfferOwners_MatchExtractedOverridesAndSlots()
    {
        Assert.Equal(407, OnlineItemsBatch3Catalog.ChamberGeneratorSlot.OverrideItemAssetId);
        Assert.Equal(510, OnlineItemsBatch3Catalog.FieldCraftingOfferOwner.OverrideItemAssetId);
        Assert.Equal(511, OnlineItemsBatch3Catalog.FieldSalvageOfferOwner.OverrideItemAssetId);
        Assert.Equal(505, OnlineItemsBatch3Catalog.RecycleOfferOwner.OverrideItemAssetId);
        Assert.Equal(501, OnlineItemsBatch3Catalog.WorkshopRoomSlot.OverrideItemAssetId);
        Assert.Equal(7, OnlineItemsBatch3Catalog.WorkshopRoomA01.NumberOfStationSlots);
        Assert.Equal(8, OnlineItemsBatch3Catalog.WorkshopRoomB01.NumberOfStationSlots);
        Assert.Equal(13, OnlineItemsBatch3Catalog.WorkshopRoomC01.NumberOfStationSlots);
        Assert.Equal(17, OnlineItemsBatch3Catalog.WorkshopRoomD01.NumberOfStationSlots);
        Assert.Null(OnlineItemsBatch3Catalog.BattlePassLegacy.OverrideItemAssetId);
        Assert.Null(OnlineItemsBatch3Catalog.WorkshopRootItem.NumberOfStationSlots);
    }

    [Fact]
    public void PersistenceAndPartialUiMetaData_MatchExtractedValues()
    {
        IReadOnlyList<OnlineItemPersistenceBatch3Entry> persistence = OnlineItemsBatch3Catalog.PersistenceEntries;
        Assert.Equal(8, persistence.Count);
        Assert.Equal(8, persistence.Select(entry => entry.AssetId).Distinct().Count());
        Assert.Equal(1038277689, OnlineItemsBatch3Catalog.PersistenceBattlePassFrozenTrailPremium1.AssetId);
        Assert.Equal(-952298863, OnlineItemsBatch3Catalog.PersistenceOutpostRoomsInstalled.AssetId);

        OnlineItemUiMetaDataBatch3Entry meta = Assert.Single(OnlineItemsBatch3Catalog.UiMetaDataEntries);
        Assert.Equal("DA_UIMetaData_OutpostRoomsInstalled", meta.PackageName);
        Assert.Null(meta.OuterWrapper);
        Assert.Null(meta.PersistenceDataAsset);
        Assert.Equal("ID_OUTPOST_ROOMS_INSTALLED", meta.ItemNameKey);
        Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", meta.WrapperSchemaError);
    }
}
