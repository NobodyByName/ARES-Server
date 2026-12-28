using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted salvage item definitions in batch 24 and explicit nulls for absent fields.</summary>
public sealed class SalvageBatchTwentyFourCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_items_with_absent_fields_null()
    {
        Assert.Equal(10, SalvageBatchTwentyFourCatalog.All.Length);
        Assert.Equal(10, SalvageBatchTwentyFourCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentyFourCatalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentyFourCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentyFourDefinition item in SalvageBatchTwentyFourCatalog.All)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void RareAscensionModule_and_trinkets_preserve_exact_tags_and_nulls()
    {
        SalvageBatchTwentyFourDefinition module = SalvageBatchTwentyFourCatalog.RareAscensionModule;
        Assert.Equal(0.5, module.Weight);
        Assert.Null(module.MaxStackCount);
        Assert.Null(module.CanDrop);
        Assert.Null(module.StaticLootAvoidGroups);
        Assert.Null(module.StaticLootPlacementSocketTags);
        Assert.NotNull(module.QuestTags);
        Assert.Equal(["Quest.Groups.Items.AscensionModules"], module.QuestTags.Value);
        Assert.Equal("DialogueBucketParameter.Item.AmplificationModuleMKIII", module.DialogueObjectTag);

        SalvageBatchTwentyFourDefinition jewelry = SalvageBatchTwentyFourCatalog.RedCoralJewelry01;
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], jewelry.InventoryItemTypeTags);
        Assert.NotNull(jewelry.StaticLootPlacementSocketTags);
        Assert.Contains("Socket.LootCOntainer.Medical.RsrCartShelf", jewelry.StaticLootPlacementSocketTags.Value);
        Assert.Null(jewelry.QuestTags);
    }

    [Fact]
    public void RivenTides_hotel_keys_preserve_Key1_null_weight_and_Key2_differences()
    {
        SalvageBatchTwentyFourDefinition[] keys =
        [
            SalvageBatchTwentyFourCatalog.RivenTidesHotelKey1,
            SalvageBatchTwentyFourCatalog.RivenTidesHotelKey2,
            SalvageBatchTwentyFourCatalog.RivenTidesHotelKey3,
            SalvageBatchTwentyFourCatalog.RivenTidesHotelKey4,
        ];

        Assert.All(keys, key =>
        {
            Assert.Null(key.MaxStackCount);
            Assert.Null(key.QuestTags);
            Assert.Equal(["Online.Release.1.26"], key.Tags);
            Assert.NotNull(key.StaticLootAvoidGroups);
            Assert.Equal(3, key.StaticLootAvoidGroups.Value.Length);
            Assert.NotNull(key.StaticLootPlacementSocketTags);
            Assert.Equal(6, key.StaticLootPlacementSocketTags.Value.Length);
        });

        Assert.Null(SalvageBatchTwentyFourCatalog.RivenTidesHotelKey1.Weight);
        Assert.Equal(0.5, SalvageBatchTwentyFourCatalog.RivenTidesHotelKey2.Weight);
        Assert.Equal(0.5, SalvageBatchTwentyFourCatalog.RivenTidesHotelKey3.Weight);
        Assert.Equal(0.5, SalvageBatchTwentyFourCatalog.RivenTidesHotelKey4.Weight);

        Assert.False(SalvageBatchTwentyFourCatalog.RivenTidesHotelKey2.CanDrop);
        Assert.Contains("Item.Drop.Type.Salvage.Key", SalvageBatchTwentyFourCatalog.RivenTidesHotelKey2.DropTags);
        Assert.DoesNotContain("Item.Drop.Type.Salvage.Key.RivenTides", SalvageBatchTwentyFourCatalog.RivenTidesHotelKey2.DropTags);

        Assert.Null(SalvageBatchTwentyFourCatalog.RivenTidesHotelKey1.CanDrop);
        Assert.Null(SalvageBatchTwentyFourCatalog.RivenTidesHotelKey3.CanDrop);
        Assert.Null(SalvageBatchTwentyFourCatalog.RivenTidesHotelKey4.CanDrop);
    }
}
