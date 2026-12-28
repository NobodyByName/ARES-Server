using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted salvage item definitions in batch 14 and explicit nulls for absent fields.</summary>
public sealed class SalvageBatchFourteenCatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_items_with_absent_fields_null()
    {
        Assert.Equal(10, SalvageBatchFourteenCatalog.All.Length);
        Assert.Equal(10, SalvageBatchFourteenCatalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchFourteenCatalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, SalvageBatchFourteenCatalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(SalvageBatchFourteenCatalog.All, item =>
        {
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Mat_Bison_Part_is_throwable_category_six_with_extracted_timings_and_imports()
    {
        SalvageBatchFourteenDefinition bison = SalvageBatchFourteenCatalog.Mat_Bison_Part;

        Assert.Equal(6, bison.ItemCategory);
        Assert.Equal(1.0, bison.Weight);
        Assert.Equal(3, bison.MaxStackCount);
        Assert.True(bison.ConsumedOnUse);
        Assert.Equal(0.2, bison.EquipTime);
        Assert.Equal(0.2, bison.UnequipTime);
        Assert.Equal(0.2, bison.UnequipTimeToItems);
        Assert.Equal(
            "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/BP_ItemActor_Salvage_Mat_Bison_Part.BP_ItemActor_Salvage_Mat_Bison_Part_C",
            bison.ItemActorClass);
        Assert.Equal(["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"], bison.InventoryItemTypeTags);
        Assert.NotNull(bison.DisplayTags);
        Assert.Equal(["UI.HUD.Throwable"], bison.DisplayTags.Value);
        Assert.Null(bison.DropTags);
        Assert.NotNull(bison.QuestTags);
        Assert.Equal(["Quest.Groups.Items.DronePart"], bison.QuestTags.Value);
        Assert.Null(bison.StaticLootPlacementSocketTag);
        Assert.Equal(-20, bison.PersistenceDataAssetImport);
        Assert.Equal(-6, bison.PickupEffectsImport);
        Assert.Equal(-5, bison.DropEffectsImport);
        Assert.Equal(-8, bison.ItemAnimationContainerImport);
    }

    [Fact]
    public void Damaged_arc_core_and_drone_parts_match_extracted_nulls_and_tags()
    {
        SalvageBatchFourteenDefinition core = SalvageBatchFourteenCatalog.Mat_Damaged_ARC_Core;
        Assert.Null(core.Weight);
        Assert.Equal(5, core.MaxStackCount);
        Assert.Equal(1.5, core.UniformPickupMeshScale);
        Assert.Equal("Socket.LootContainer.ARC.Parasitic.Lid", core.StaticLootPlacementSocketTag);
        Assert.Null(core.QuestTags);

        SalvageBatchFourteenDefinition[] misc = SalvageBatchFourteenCatalog.All
            .Where(item => !string.Equals(item.Name, nameof(SalvageBatchFourteenCatalog.Mat_Bison_Part), StringComparison.Ordinal))
            .ToArray();

        Assert.All(misc, item =>
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Null(item.ItemActorClass);
            Assert.Null(item.ConsumedOnUse);
            Assert.Null(item.DisplayTags);
            Assert.Null(item.ItemAnimationContainerImport);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
        });

        Assert.NotNull(SalvageBatchFourteenCatalog.Mat_Damaged_Hornet_Part.DropTags);
        Assert.Contains("Item.Drop.Enemy.Hornet", SalvageBatchFourteenCatalog.Mat_Damaged_Hornet_Part.DropTags.Value);
        Assert.NotNull(SalvageBatchFourteenCatalog.Mat_Damaged_Wasp_Part.DropTags);
        Assert.Contains("Item.Drop.Enemy.Wasp", SalvageBatchFourteenCatalog.Mat_Damaged_Wasp_Part.DropTags.Value);
        Assert.Null(SalvageBatchFourteenCatalog.Mat_Damage_Rocketeer_Part.DropTags);
        Assert.Null(SalvageBatchFourteenCatalog.Mat_Damaged_Bison_Part.DropTags);
        Assert.Null(SalvageBatchFourteenCatalog.Mat_Damaged_Snitch_Scanner.DropTags);
    }
}
