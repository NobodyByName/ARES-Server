using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten batch-26 salvage definitions and explicit nulls for absent/unresolved fields.</summary>
public sealed class SalvageBatchTwentySixCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_salvage_items_with_shared_defaults_and_unresolved_nulls()
    {
        Assert.Equal(10, SalvageBatchTwentySixCatalog.All.Length);
        Assert.Equal(10, SalvageBatchTwentySixCatalog.All.Select(item => item.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentySixCatalog.All.Select(item => item.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentySixCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchTwentySixCatalog.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentySixEntry item in SalvageBatchTwentySixCatalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", item.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", item.ItemClass, StringComparison.Ordinal);
            Assert.Null(item.ItemActorClass);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.NotEmpty(item.DropTags);
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Riven_tides_keys_and_keycards_preserve_distinct_dialogue_tags_overrides_and_nulls()
    {
        SalvageBatchTwentySixEntry[] hotelKeys =
        [
            SalvageBatchTwentySixCatalog.RivenTidesHotelKey5,
            SalvageBatchTwentySixCatalog.RivenTidesHotelKey6,
            SalvageBatchTwentySixCatalog.RivenTidesHotelKey7,
        ];

        Assert.All(hotelKeys, key =>
        {
            Assert.Equal(0.5, key.Weight);
            Assert.Null(key.MaxStackCount);
            Assert.False(key.CanDrop);
            Assert.Null(key.MaterialOverridePath);
            Assert.Equal(["Online.Release.1.26"], key.Tags);
            Assert.Equal(["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], key.StaticLootAvoidGroups);
        });

        Assert.Equal("DialogueBucketParameter.Item.HotelKey.208", SalvageBatchTwentySixCatalog.RivenTidesHotelKey5.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.HotelKey.311", SalvageBatchTwentySixCatalog.RivenTidesHotelKey6.DialogueObjectTag);
        Assert.Equal("DialogueBucketParameter.Item.HotelKey.404", SalvageBatchTwentySixCatalog.RivenTidesHotelKey7.DialogueObjectTag);

        SalvageBatchTwentySixEntry[] keycards =
        [
            SalvageBatchTwentySixCatalog.RivenTidesCraneHouseKey,
            SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey1,
            SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey2,
        ];

        Assert.All(keycards, card =>
        {
            Assert.Null(card.Weight);
            Assert.Null(card.MaxStackCount);
            Assert.Null(card.CanDrop);
            Assert.NotNull(card.MaterialOverridePath);
            Assert.Equal(["Online.Release.1.26"], card.Tags);
            Assert.Equal(["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], card.StaticLootAvoidGroups);
        });

        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchTwentySixCatalog.RivenTidesCraneHouseKey.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey1.DropTags);
        Assert.Contains("Item.Drop.Rarity.04Epic", SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey2.DropTags);
        Assert.EndsWith("MI_RivenTidesKeycard_01_A", SalvageBatchTwentySixCatalog.RivenTidesCraneHouseKey.MaterialOverridePath, StringComparison.Ordinal);
        Assert.EndsWith("MI_RivenTidesKeycard_01_B", SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey1.MaterialOverridePath, StringComparison.Ordinal);
        Assert.EndsWith("MI_RivenTidesKeycard_01_C", SalvageBatchTwentySixCatalog.RivenTidesWaveBreakerKey2.MaterialOverridePath, StringComparison.Ordinal);
    }

    [Fact]
    public void Physical_salvage_items_match_extracted_weights_stacks_and_avoid_groups()
    {
        SalvageBatchTwentySixEntry rockSalt = SalvageBatchTwentySixCatalog.RockSalt01;
        Assert.Equal(0.3, rockSalt.Weight);
        Assert.Equal(5, rockSalt.MaxStackCount);
        Assert.Null(rockSalt.CanDrop);
        Assert.Null(rockSalt.StaticLootAvoidGroups);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], rockSalt.InventoryItemTypeTags);
        Assert.Contains("Online.Release.2.3", rockSalt.Tags);

        SalvageBatchTwentySixEntry thruster = SalvageBatchTwentySixCatalog.RocketThruster;
        Assert.Equal(3.0, thruster.Weight);
        Assert.Equal(3, thruster.MaxStackCount);
        Assert.Null(thruster.CanDrop);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Exodus"], thruster.StaticLootAvoidGroups);

        SalvageBatchTwentySixEntry rollbotPart = SalvageBatchTwentySixCatalog.RollbotPart;
        Assert.Equal(1.0, rollbotPart.Weight);
        Assert.Equal(3, rollbotPart.MaxStackCount);
        Assert.Null(rollbotPart.CanDrop);
        Assert.Null(rollbotPart.StaticLootAvoidGroups);
        Assert.Contains("Item.Drop.Enemy.Rollbot", rollbotPart.DropTags);

        SalvageBatchTwentySixEntry roots = SalvageBatchTwentySixCatalog.Roots;
        Assert.Equal(0.2, roots.Weight);
        Assert.Equal(10, roots.MaxStackCount);
        Assert.Null(roots.CanDrop);
        Assert.Null(roots.StaticLootAvoidGroups);
        Assert.Contains("FE.Actors.RaiderDen.Item.Shelf", roots.Tags);
    }
}
