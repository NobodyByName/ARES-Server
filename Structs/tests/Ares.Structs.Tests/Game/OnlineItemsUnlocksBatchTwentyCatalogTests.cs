using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsUnlocksBatchTwentyCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsUnlocksBatchTwentyCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchTwentyCatalog.ByTechnicalName.Count);
        Assert.Equal(8, OnlineItemsUnlocksBatchTwentyCatalog.Unlocks.Count(u => u.OnlineItemPackagePath is not null));
        Assert.Equal(8, OnlineItemsUnlocksBatchTwentyCatalog.Unlocks.Count(u => u.PersistencePackagePath is not null));
        Assert.Equal(8, OnlineItemsUnlocksBatchTwentyCatalog.Unlocks.Where(u => u.AssetId is not null).Select(u => u.AssetId).Distinct().Count());

        foreach (OnlineItemUnlockBatchTwentyDefinition unlock in OnlineItemsUnlocksBatchTwentyCatalog.Unlocks)
        {
            Assert.NotEmpty(unlock.UiMetaDataPackagePath);
            Assert.NotEmpty(unlock.UnlockDescriptionKey);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void Nullable_fields_tags_and_asset_ids_match_extraction()
    {
        OnlineItemUnlockBatchTwentyDefinition commonGreen = OnlineItemsUnlocksBatchTwentyCatalog.ByTechnicalName["ItemSkin_CommonGreen"];
        Assert.Equal(-383334499, commonGreen.AssetId);
        Assert.Equal("Online.Item.Unlock.ItemSkin.CommonGreen", commonGreen.Identifier);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "ItemSkin.ItemType.Unlock", "ItemSkin.Identity.CommonGreen", "Item.Flag.Unique", "Online.Release.2.6"], commonGreen.Tags);
        Assert.Equal("ID_ITEMSKINS_COMMON_GREEN_UNLOCK_REQUIREMENT", commonGreen.UnlockDescriptionKey);

        OnlineItemUnlockBatchTwentyDefinition zipLine = OnlineItemsUnlocksBatchTwentyCatalog.ByTechnicalName["CraftZipLine"];
        Assert.Equal(675411334, zipLine.AssetId);
        Assert.Equal("Online.Item.Unlock.CraftZipLine", zipLine.Identifier);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], zipLine.Tags);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", zipLine.UnlockDescriptionKey);

        OnlineItemUnlockBatchTwentyDefinition wolfPack = OnlineItemsUnlocksBatchTwentyCatalog.ByTechnicalName["CraftWolfPack"];
        Assert.Null(wolfPack.OnlineItemPackagePath);
        Assert.Null(wolfPack.DevelopmentAvailability);
        Assert.Null(wolfPack.Tags);
        Assert.Null(wolfPack.PersistencePackagePath);
        Assert.Null(wolfPack.Identifier);
        Assert.Null(wolfPack.AssetId);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", wolfPack.UnlockDescriptionKey);
    }
}
