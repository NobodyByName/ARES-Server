using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchFourCatalogTests
{
    [Fact]
    public void All_contains_the_ten_unique_salvage_items()
    {
        Assert.Equal(10, SalvageBatchFourCatalog.All.Count);
        Assert.Equal(10, SalvageBatchFourCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchFourCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchFourCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Null(e.ItemActorClass);
            Assert.StartsWith("/Game/Pioneer/Items/", e.DefaultPickupMesh, StringComparison.Ordinal);
            Assert.StartsWith("DialogueBucketParameter.Item.", e.DialogueObjectTag, StringComparison.Ordinal);
            Assert.Null(e.CanDrop);
            Assert.Equal(14, e.ItemCategory);
            Assert.Equal(12, e.Purpose);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.NotEmpty(e.DropTags);
            Assert.Contains("Online.Release.Base", e.Tags);
            Assert.NotEmpty(e.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void BuriedCityUtilityKeys_leave_weight_and_stack_count_null()
    {
        SalvageBatchFourEntry[] keys =
        [
            SalvageBatchFourCatalog.BuriedCityUtilityKey1,
            SalvageBatchFourCatalog.BuriedCityUtilityKey2,
            SalvageBatchFourCatalog.BuriedCityUtilityKey3,
            SalvageBatchFourCatalog.BuriedCityUtilityKey4
        ];

        Assert.All(keys, k =>
        {
            Assert.Null(k.Weight);
            Assert.Null(k.MaxStackCount);
            Assert.Null(k.CanDrop);
            Assert.Contains("Item.Drop.Type.Salvage.Material.UtilityKey", k.DropTags);
            Assert.Contains("Item.Drop.Type.Salvage.Key.BuriedCity", k.DropTags);
            Assert.Equal(["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], k.StaticLootAvoidGroups);
        });

        Assert.Contains("Item.Drop.Rarity.03Rare", SalvageBatchFourCatalog.BuriedCityUtilityKey1.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchFourCatalog.BuriedCityUtilityKey2.DropTags);
        Assert.Contains("Item.Drop.Rarity.04Epic", SalvageBatchFourCatalog.BuriedCityUtilityKey3.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchFourCatalog.BuriedCityUtilityKey4.DropTags);
    }

    [Fact]
    public void Physical_salvage_items_match_extracted_weights_and_stack_counts()
    {
        Assert.Equal(0.8, SalvageBatchFourCatalog.CameraLens01.Weight);
        Assert.Equal(5, SalvageBatchFourCatalog.CameraLens01.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], SalvageBatchFourCatalog.CameraLens01.StaticLootAvoidGroups);

        Assert.Equal(2.0, SalvageBatchFourCatalog.CandleHolder.Weight);
        Assert.Equal(3, SalvageBatchFourCatalog.CandleHolder.MaxStackCount);
        Assert.Contains("FE.Actors.RaiderDen.Item.Shelf", SalvageBatchFourCatalog.CandleHolder.Tags);

        Assert.Equal(0.25, SalvageBatchFourCatalog.Canister.Weight);
        Assert.Equal(15, SalvageBatchFourCatalog.Canister.MaxStackCount);
        Assert.Null(SalvageBatchFourCatalog.Canister.StaticLootAvoidGroups);

        Assert.Equal(0.5, SalvageBatchFourCatalog.CatBed01.Weight);
        Assert.Equal(3, SalvageBatchFourCatalog.CatBed01.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchFourCatalog.CatBed01.InventoryItemTypeTags);
        Assert.Contains("FE.Actors.RaiderDen.Item.Floor", SalvageBatchFourCatalog.CatBed01.Tags);

        Assert.Equal(0.1, SalvageBatchFourCatalog.Chemicals.Weight);
        Assert.Equal(50, SalvageBatchFourCatalog.Chemicals.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.BasicMaterial"], SalvageBatchFourCatalog.Chemicals.StaticLootAvoidGroups);

        Assert.Equal(1.0, SalvageBatchFourCatalog.ChonkPart.Weight);
        Assert.Equal(3, SalvageBatchFourCatalog.ChonkPart.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.BastionPart", SalvageBatchFourCatalog.ChonkPart.DialogueObjectTag);
        Assert.Null(SalvageBatchFourCatalog.ChonkPart.StaticLootAvoidGroups);
    }
}
