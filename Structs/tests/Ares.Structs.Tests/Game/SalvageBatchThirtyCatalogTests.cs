using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Salvage item definitions from <c>next-batch-salvage-30.json</c> and explicit nulls.</summary>
public sealed class SalvageBatchThirtyCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_salvage_items_with_shared_metadata_and_unresolved_imports()
    {
        Assert.Equal(10, SalvageBatchThirtyCatalog.All.Length);
        Assert.Equal(10, SalvageBatchThirtyCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyCatalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchThirtyCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchThirtyCatalog.All, item =>
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Dam_utility_keys_share_raider_key_mesh_override_and_leave_weight_and_stack_null()
    {
        SalvageBatchThirtyDefinition[] keys =
        [
            SalvageBatchThirtyCatalog.TheDamUtilityKey1,
            SalvageBatchThirtyCatalog.TheDamUtilityKey2,
            SalvageBatchThirtyCatalog.TheDamUtilityKey3,
            SalvageBatchThirtyCatalog.TheDamUtilityKey4,
        ];

        Assert.All(keys, key =>
        {
            Assert.Null(key.Weight);
            Assert.Null(key.MaxStackCount);
            Assert.Equal("/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A", key.DefaultPickupMesh);
            Assert.NotNull(key.MaterialOverrides);
            Assert.Equal(["/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_D.MI_RaiderKey_01_D"], key.MaterialOverrides.Value);
            Assert.Equal(["Inventory.ItemType.Misc"], key.InventoryItemTypeTags);
            Assert.Contains("Online.Release.Base", key.Tags);
        });

        Assert.Contains("Item.Drop.Rarity.03Rare", SalvageBatchThirtyCatalog.TheDamUtilityKey1.DropTags);
        Assert.Contains("Item.Drop.Rarity.04Epic", SalvageBatchThirtyCatalog.TheDamUtilityKey2.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchThirtyCatalog.TheDamUtilityKey3.DropTags);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchThirtyCatalog.TheDamUtilityKey4.DropTags);
    }

    [Fact]
    public void Remaining_six_items_preserve_weights_stacks_absent_fields_and_tags()
    {
        SalvageBatchThirtyDefinition tellurion = SalvageBatchThirtyCatalog.Tellurion01;
        Assert.Equal(0.5, tellurion.Weight);
        Assert.Null(tellurion.MaxStackCount);
        Assert.Null(tellurion.MaterialOverrides);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], tellurion.InventoryItemTypeTags);
        Assert.Contains("Online.Release.1.33", tellurion.Tags);

        SalvageBatchThirtyDefinition thermostat = SalvageBatchThirtyCatalog.Thermostat;
        Assert.Equal(2, thermostat.Weight);
        Assert.Equal(3, thermostat.MaxStackCount);
        Assert.Null(thermostat.MaterialOverrides);

        SalvageBatchThirtyDefinition toaster = SalvageBatchThirtyCatalog.Toaster;
        Assert.Equal(2, toaster.Weight);
        Assert.Equal(3, toaster.MaxStackCount);
        Assert.Contains("FE.Actors.RaiderDen.Item.Shelf", toaster.Tags);

        SalvageBatchThirtyDefinition torchGinger = SalvageBatchThirtyCatalog.TorchGinger;
        Assert.Equal(0.25, torchGinger.Weight);
        Assert.Equal(15, torchGinger.MaxStackCount);
        Assert.Null(torchGinger.StaticLootAvoidGroups);

        SalvageBatchThirtyDefinition tornBlanket = SalvageBatchThirtyCatalog.TornBlanket;
        Assert.Equal(2, tornBlanket.Weight);
        Assert.Equal(3, tornBlanket.MaxStackCount);
        Assert.Equal("/Game/Pioneer/Items/Salvage/TornBlanket_01/DA_Item_Salvage_TornBlanket", tornBlanket.PackagePath);

        SalvageBatchThirtyDefinition trainModel = SalvageBatchThirtyCatalog.TrainModel;
        Assert.Equal(0.5, trainModel.Weight);
        Assert.Equal(10, trainModel.MaxStackCount);
        Assert.Null(trainModel.StaticLootAvoidGroups);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], trainModel.InventoryItemTypeTags);
        Assert.Contains("ItemSize.Small", trainModel.Tags);
    }
}
