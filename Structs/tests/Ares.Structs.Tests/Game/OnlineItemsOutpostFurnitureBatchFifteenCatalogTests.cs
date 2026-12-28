using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsOutpostFurnitureBatchFifteenCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsOutpostFurnitureBatchFifteenCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsOutpostFurnitureBatchFifteenCatalog.ByTechnicalName.Count);
        Assert.Equal(9, OnlineItemsOutpostFurnitureBatchFifteenCatalog.Unlocks.Select(u => u.AssetId).Distinct().Count());

        foreach (OutpostFurnitureRecipeUnlockBatchFifteenDefinition unlock in OnlineItemsOutpostFurnitureBatchFifteenCatalog.Unlocks)
        {
            Assert.Equal($"Online.Item.Unlock.OutpostFurniture.{unlock.TechnicalName}", unlock.Identifier);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }

        Assert.Equal(8, OnlineItemsOutpostFurnitureBatchFifteenCatalog.Unlocks.Count(u => u.OnlineItemPackagePath is not null));
        Assert.Equal(8, OnlineItemsOutpostFurnitureBatchFifteenCatalog.Unlocks.Count(u => u.UiMetaDataPackagePath is not null));
    }

    [Fact]
    public void Nullable_fields_tags_and_asset_ids_match_extraction()
    {
        OutpostFurnitureRecipeUnlockBatchFifteenDefinition horChair = OnlineItemsOutpostFurnitureBatchFifteenCatalog.ByTechnicalName["HOR_Chair_01_A"];
        Assert.Equal(-1974284995, horChair.AssetId);
        Assert.Null(horChair.OnlineItemPackagePath);
        Assert.Null(horChair.DevelopmentAvailability);
        Assert.Null(horChair.Tags);
        Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", horChair.UnlockDescriptionKey);

        OutpostFurnitureRecipeUnlockBatchFifteenDefinition offerings = OnlineItemsOutpostFurnitureBatchFifteenCatalog.ByTechnicalName["OfferingsConsole"];
        Assert.Equal(-442893912, offerings.AssetId);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.3", "Item.Flag.Unique"], offerings.Tags);
        Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", offerings.UnlockDescriptionKey);

        OutpostFurnitureRecipeUnlockBatchFifteenDefinition bed4 = OnlineItemsOutpostFurnitureBatchFifteenCatalog.ByTechnicalName["RaiderDen_Bed_04"];
        Assert.Equal(487506596, bed4.AssetId);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], bed4.Tags);
        Assert.Null(bed4.UiMetaDataPackagePath);
        Assert.Null(bed4.UnlockDescriptionKey);
    }
}
