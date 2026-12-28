using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchTwentyNineCatalog"/>.
/// </summary>
public sealed class SalvageBatchTwentyNineCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndResolvedImports()
    {
        ImmutableArray<SalvageBatchTwentyNineItemDefinition> all = SalvageBatchTwentyNineCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentyNineItemDefinition item in all)
        {
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem", item.DropEffectsPath);
            Assert.False(string.IsNullOrEmpty(item.PickupEffectsPath));
            Assert.False(string.IsNullOrEmpty(item.PersistenceDataAssetPath));
        }
    }

    [Fact]
    public void SynthesizedFuel_PreservesThrowableCategorySixAndContextActions()
    {
        SalvageBatchTwentyNineItemDefinition fuel = SalvageBatchTwentyNineCatalog.SynthesizedFuel;
        Assert.Equal(6, fuel.ItemCategory);
        Assert.True(fuel.ConsumedOnUse);
        Assert.Equal(0.5, fuel.Weight);
        Assert.Equal(5, fuel.MaxStackCount);
        Assert.Equal(0.2, fuel.EquipTime);
        Assert.Equal(0.2, fuel.UnequipTime);
        Assert.Equal(0.2, fuel.UnequipTimeToItems);
        Assert.Equal(["UI.HUD.Throwable"], fuel.DisplayTags);
        Assert.Equal(["Inventory.ItemType.Throwable", "Inventory.ItemType.Improvised"], fuel.InventoryItemTypeTags);
        Assert.Null(fuel.StaticLootAvoidGroups);
        Assert.Equal(4, fuel.StaticLootPlacement.Length);
        Assert.NotNull(fuel.ContextActions);
        Assert.Equal(2, fuel.ContextActions.Value.Length);
        Assert.Null(fuel.ContextActions.Value[0].EnhancedInputActionPath);
        Assert.Equal(
            "/Game/Pioneer/Core/Blueprints/Player/InputActions/IA_FireSecondaryHold.IA_FireSecondaryHold",
            fuel.ContextActions.Value[1].EnhancedInputActionPath);
        Assert.Equal(
            "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_LargeThrowable.DA_Animation_Container_LargeThrowable",
            fuel.ItemAnimationContainerPath);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksTagsAndCookedSockets()
    {
        Assert.Equal(1.5, SalvageBatchTwentyNineCatalog.SpectrumAnalyzer.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyNineCatalog.SpectrumAnalyzer.Tags);
        Assert.Equal(5, SalvageBatchTwentyNineCatalog.SpectrumAnalyzer.StaticLootPlacement.Length);

        Assert.Equal(2.0, SalvageBatchTwentyNineCatalog.SpringCushion.Weight);
        Assert.Equal(6, SalvageBatchTwentyNineCatalog.SpringCushion.StaticLootPlacement.Length);

        Assert.Equal(0.3, SalvageBatchTwentyNineCatalog.Statuette01.Weight);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchTwentyNineCatalog.Statuette01.InventoryItemTypeTags);
        Assert.Equal("Socket.LootCOntainer.Medical.RsrCartShelf", SalvageBatchTwentyNineCatalog.Statuette01.StaticLootPlacement[3].SocketTag);

        Assert.Equal(0.25, SalvageBatchTwentyNineCatalog.SteelSpring.Weight);
        Assert.Equal(15, SalvageBatchTwentyNineCatalog.SteelSpring.MaxStackCount);
        Assert.Null(SalvageBatchTwentyNineCatalog.SteelSpring.StaticLootAvoidGroups);

        Assert.Equal(0.3, SalvageBatchTwentyNineCatalog.Syringe.Weight);
        Assert.Equal(5, SalvageBatchTwentyNineCatalog.Syringe.MaxStackCount);
        Assert.Null(SalvageBatchTwentyNineCatalog.Syringe.StaticLootAvoidGroups);

        Assert.Equal(0.8, SalvageBatchTwentyNineCatalog.TacticalWest.Weight);
        Assert.Equal(2.0, SalvageBatchTwentyNineCatalog.TaserBroken01.Weight);
        Assert.Equal(0.8, SalvageBatchTwentyNineCatalog.TatteredClothes.Weight);
        Assert.Equal("Socket.LootCOntainer.Medical.RsrCartShelf", SalvageBatchTwentyNineCatalog.TatteredClothes.StaticLootPlacement[4].SocketTag);
        Assert.Equal(1.5, SalvageBatchTwentyNineCatalog.TelemetryTransceiver.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyNineCatalog.TelemetryTransceiver.Tags);
    }
}
