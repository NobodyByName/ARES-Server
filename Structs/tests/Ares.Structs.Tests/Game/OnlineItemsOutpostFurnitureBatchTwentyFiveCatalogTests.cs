using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsOutpostFurnitureBatchTwentyFiveCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.ByTechnicalName.Count);
        Assert.Equal(8, OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.Unlocks.Count(u => u.PersistencePackagePath is not null));
        Assert.Equal(8, OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.Unlocks.Count(u => u.UiMetaDataPackagePath is not null));
        Assert.Equal(8, OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.Unlocks.Where(u => u.AssetId is not null).Select(u => u.AssetId).Distinct().Count());

        foreach (OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition unlock in OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.Unlocks)
        {
            Assert.Equal(2, unlock.DevelopmentAvailability);
            Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], unlock.Tags);
            Assert.Null(unlock.UnlockDescriptionSource);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void Nullable_fields_and_asset_ids_match_extraction()
    {
        OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition cabinet200 = OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.ByTechnicalName["SM_Rsr_Cabinet_M_02_X200cm_A"];
        Assert.Equal(-1224610024, cabinet200.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.SM_Rsr_Cabinet_M_02_X200cm_A", cabinet200.Identifier);
        Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", cabinet200.UnlockDescriptionKey);

        OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition shelvesB = OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.ByTechnicalName["Shelves_02_B"];
        Assert.Equal(2031776014, shelvesB.AssetId);
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Shelves_02_B", shelvesB.Identifier);
        Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", shelvesB.UnlockDescriptionKey);

        OutpostFurnitureRecipeUnlockBatchTwentyFiveDefinition sofa = OnlineItemsOutpostFurnitureBatchTwentyFiveCatalog.ByTechnicalName["Sofa_01_A"];
        Assert.Null(sofa.PersistencePackagePath);
        Assert.Null(sofa.Identifier);
        Assert.Null(sofa.AssetId);
        Assert.Null(sofa.UiMetaDataPackagePath);
        Assert.Null(sofa.UnlockDescriptionKey);
        Assert.Null(sofa.UnlockDescriptionSource);
        Assert.Null(sofa.PersistenceDataAssetPath);
    }
}
