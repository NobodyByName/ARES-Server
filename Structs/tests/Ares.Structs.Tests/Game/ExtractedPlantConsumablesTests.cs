using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the four extracted plant consumable definitions and explicit nulls for absent/unmapped fields.</summary>
public sealed class ExtractedPlantConsumablesTests
{
    [Fact]
    public void All_contains_four_distinct_plant_consumables_with_absent_fields_null()
    {
        Assert.Equal(4, ExtractedPlantConsumables.All.Length);
        Assert.Equal(4, ExtractedPlantConsumables.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, ExtractedPlantConsumables.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, ExtractedPlantConsumables.All.Select(item => item.BlueprintItemPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, ExtractedPlantConsumables.All.Select(item => item.BlueprintActorPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(4, ExtractedPlantConsumables.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedPlantConsumables.All, item =>
        {
            Assert.Equal(2, item.ItemCategory);
            Assert.Null(item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(10, item.MaxStackCount);
            Assert.True(item.ConsumedOnUse);
            Assert.True(item.ConsumedOnUseSecondary);
            Assert.Equal(1, item.HoldDurationSeconds);
            Assert.Equal(-13, item.ActorItemDataAssetImport);
            Assert.Equal(["Inventory.ItemType.Consumable", "Inventory.ItemType.Improvised"], item.InventoryItemTypeTags);
            Assert.Equal(["UI.HUD.Throwable"], item.DisplayTags);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.UnmappedComponentExports);
            Assert.NotEmpty(item.DropTags);
            Assert.NotEmpty(item.StaticLootPlacementSocketTags);
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.False(string.IsNullOrEmpty(item.ItemClass));
            Assert.False(string.IsNullOrEmpty(item.ItemActorClass));
        });
    }

    [Fact]
    public void Over_time_plants_match_extracted_weights_durations_and_effects()
    {
        ExtractedPlantConsumableDefinition[] overTime =
        [
            ExtractedPlantConsumables.Agave,
            ExtractedPlantConsumables.Moss,
            ExtractedPlantConsumables.Resin,
        ];

        Assert.Equal([0.2, 0.3, 0.4], overTime.Select(item => item.Weight));
        Assert.All(overTime, item =>
        {
            Assert.True(item.OverTime);
            Assert.Equal(10, item.DurationSeconds);
            Assert.True(item.BlockUseWhenBeingHealedOverTime);
            Assert.Null(item.Healing);
            Assert.Null(item.EffectImport);
            Assert.Equal(-7, item.FinishUseEffectImport);
            Assert.Equal(-10, item.ItemDataAssetImport);
        });

        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], ExtractedPlantConsumables.Agave.Tags);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_Apple_Use.DA_Apple_Use", ExtractedPlantConsumables.Agave.OnUseEffectPath);
        Assert.Null(ExtractedPlantConsumables.Agave.OnUseSecondaryEffectPath);

        Assert.Equal(["Online.Release.Base"], ExtractedPlantConsumables.Moss.Tags);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_StartUseMoss.DA_StartUseMoss", ExtractedPlantConsumables.Moss.OnUseEffectPath);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_StartUseMoss.DA_StartUseMoss", ExtractedPlantConsumables.Moss.OnUseSecondaryEffectPath);
        Assert.Equal(["Socket.LootContainer.Nature.Moss", "Socket.LootContainer.Nature.WaterTank"], ExtractedPlantConsumables.Moss.StaticLootPlacementSocketTags);

        Assert.Equal(["Online.Release.Base"], ExtractedPlantConsumables.Resin.Tags);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_StartUseMoss.DA_StartUseMoss", ExtractedPlantConsumables.Resin.OnUseEffectPath);
        Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_StartUseMoss.DA_StartUseMoss", ExtractedPlantConsumables.Resin.OnUseSecondaryEffectPath);
        Assert.Equal(["Socket.LootContainer.Nature.Pine"], ExtractedPlantConsumables.Resin.StaticLootPlacementSocketTags);
    }

    [Fact]
    public void Mushroom_matches_extracted_instant_healing_and_absent_over_time_fields()
    {
        ExtractedPlantConsumableDefinition mushroom = ExtractedPlantConsumables.Mushroom;
        Assert.Equal(0.2, mushroom.Weight);
        Assert.Equal(15, mushroom.Healing);
        Assert.Null(mushroom.OverTime);
        Assert.Null(mushroom.DurationSeconds);
        Assert.Null(mushroom.BlockUseWhenBeingHealedOverTime);
        Assert.Equal(-3, mushroom.EffectImport);
        Assert.Equal(-8, mushroom.FinishUseEffectImport);
        Assert.Equal(-12, mushroom.ItemDataAssetImport);
        Assert.Null(mushroom.OnUseEffectPath);
        Assert.Null(mushroom.OnUseSecondaryEffectPath);
        Assert.Equal(["Online.Release.Base"], mushroom.Tags);
        Assert.Equal(["Socket.LootContainer.Nature.Mushroom"], mushroom.StaticLootPlacementSocketTags);
    }
}
