using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted salvage item definitions in batch 9 and explicit nulls for absent fields.</summary>
public sealed class ExtractedSalvageItemsBatch9Tests
{
    [Fact]
    public void All_contains_ten_distinct_salvage_items_with_shared_fields_and_null_placeholders()
    {
        Assert.Equal(10, ExtractedSalvageItemsBatch9.All.Length);
        Assert.Equal(10, ExtractedSalvageItemsBatch9.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedSalvageItemsBatch9.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ExtractedSalvageItemsBatch9.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageItemBatch9Definition item in ExtractedSalvageItemsBatch9.All)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(-13, item.PersistenceDataAssetImport);
            Assert.Equal(-5, item.PickupEffectsImport);
            Assert.Equal(-4, item.DropEffectsImport);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Football_shoes_preserve_exact_swapped_cooked_material_overrides()
    {
        Assert.Equal(
            "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Red_A.MI_FootballShoes_01_Red_A",
            ExtractedSalvageItemsBatch9.FootballShoes01Green.MaterialOverridePath);
        Assert.Equal(
            "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Green_A.MI_FootballShoes_01_Green_A",
            ExtractedSalvageItemsBatch9.FootballShoes01Red.MaterialOverridePath);
        Assert.Equal(
            "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Silver_A.MI_FootballShoes_01_Silver_A",
            ExtractedSalvageItemsBatch9.FootballShoes01Silver.MaterialOverridePath);

        SalvageItemBatch9Definition[] shoes =
        [
            ExtractedSalvageItemsBatch9.FootballShoes01Green,
            ExtractedSalvageItemsBatch9.FootballShoes01Red,
            ExtractedSalvageItemsBatch9.FootballShoes01Silver,
        ];

        foreach (SalvageItemBatch9Definition item in shoes)
        {
            Assert.Equal(0.5, item.Weight);
            Assert.Equal(3, item.MaxStackCount);
            Assert.Null(item.CanDrop);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], item.InventoryItemTypeTags);
            Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], item.StaticLootAvoidGroups);
        }

        Assert.NotNull(ExtractedSalvageItemsBatch9.FootballShoes01Green.DropTags);
        Assert.NotNull(ExtractedSalvageItemsBatch9.FootballShoes01Red.DropTags);
        Assert.NotNull(ExtractedSalvageItemsBatch9.FootballShoes01Silver.DropTags);
        Assert.Contains("Item.Drop.Tier.Mid", ExtractedSalvageItemsBatch9.FootballShoes01Green.DropTags.Value);
        Assert.Contains("Item.Drop.Tier.High", ExtractedSalvageItemsBatch9.FootballShoes01Red.DropTags.Value);
        Assert.Contains("Item.Drop.Tier.High", ExtractedSalvageItemsBatch9.FootballShoes01Silver.DropTags.Value);
    }

    [Fact]
    public void Sparse_and_frigate_items_leave_absent_fields_null()
    {
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.Weight);
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.MaxStackCount);
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.CanDrop);
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.DropTags);
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.StaticLootAvoidGroups);
        Assert.Null(ExtractedSalvageItemsBatch9.FossilizedLightning.MaterialOverridePath);

        Assert.Equal(0.5, ExtractedSalvageItemsBatch9.Frigate1.Weight);
        Assert.Null(ExtractedSalvageItemsBatch9.Frigate1.MaxStackCount);
        Assert.False(ExtractedSalvageItemsBatch9.Frigate1.CanDrop);
        Assert.Null(ExtractedSalvageItemsBatch9.Frigate1.StaticLootAvoidGroups);

        Assert.Equal(0.5, ExtractedSalvageItemsBatch9.FrigateMemoryModule.Weight);
        Assert.Null(ExtractedSalvageItemsBatch9.FrigateMemoryModule.MaxStackCount);
        Assert.Null(ExtractedSalvageItemsBatch9.FrigateMemoryModule.CanDrop);
        Assert.Contains("Research.ItemType.Study", ExtractedSalvageItemsBatch9.FrigateMemoryModule.Tags);

        Assert.Equal(2.0, ExtractedSalvageItemsBatch9.FlashlightBroken01.Weight);
        Assert.Equal(1.5, ExtractedSalvageItemsBatch9.FlowController.Weight);
        Assert.Equal(1.5, ExtractedSalvageItemsBatch9.FrequencyModulationBox.Weight);
        Assert.Equal(3.0, ExtractedSalvageItemsBatch9.FriedMotherboard.Weight);
    }
}
