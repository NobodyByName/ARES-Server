using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchEighteenCatalog"/>.
/// </summary>
public sealed class SalvageBatchEighteenCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchEighteenItemDefinition> all = SalvageBatchEighteenCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchEighteenItemDefinition item in all)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.CanDrop);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void KeyAndSpecialSalvageItems_PreserveExplicitNullsAndCookedPaths()
    {
        SalvageBatchEighteenItemDefinition patrolCarKey = SalvageBatchEighteenCatalog.PatrolCarKey;
        Assert.Equal(
            "/Game/Pioneer/Items/Salvage/PatrolCarKey/SM_PartrolCarKey_01_A.SM_PartrolCarKey_01_A",
            patrolCarKey.DefaultPickupMesh);
        Assert.Null(patrolCarKey.Weight);
        Assert.Null(patrolCarKey.MaxStackCount);
        Assert.Equal(["Item.Drop.Type.Salvage.Key"], patrolCarKey.StaticLootAvoidGroups);
        Assert.Null(patrolCarKey.StaticLootPlacement);

        SalvageBatchEighteenItemDefinition peppermintPart = SalvageBatchEighteenCatalog.PeppermintPart;
        Assert.Equal(10.0, peppermintPart.Weight);
        Assert.Null(peppermintPart.MaxStackCount);
        Assert.Null(peppermintPart.StaticLootAvoidGroups);
        Assert.Null(peppermintPart.StaticLootPlacement);

        SalvageBatchEighteenItemDefinition securityCode = SalvageBatchEighteenCatalog.PilgrimsPeakSecurityCode;
        Assert.Null(securityCode.Weight);
        Assert.Null(securityCode.MaxStackCount);
        Assert.Null(securityCode.DropTags);
        Assert.Null(securityCode.StaticLootAvoidGroups);
        Assert.Null(securityCode.StaticLootPlacement);
        Assert.Equal(["Inventory.ItemType.Misc.KeyCode"], securityCode.InventoryItemTypeTags);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksTagsAndLootPlacements()
    {
        Assert.Equal(0.8, SalvageBatchEighteenCatalog.NumberPlate.Weight);
        Assert.Equal(3, SalvageBatchEighteenCatalog.NumberPlate.MaxStackCount);
        Assert.Equal(2, SalvageBatchEighteenCatalog.NumberPlate.StaticLootPlacement?.Length);

        Assert.Equal(0.25, SalvageBatchEighteenCatalog.Oil.Weight);
        Assert.Equal(15, SalvageBatchEighteenCatalog.Oil.MaxStackCount);
        Assert.Null(SalvageBatchEighteenCatalog.Oil.StaticLootAvoidGroups);
        Assert.Equal(2, SalvageBatchEighteenCatalog.Oil.StaticLootPlacement?.Length);

        Assert.Equal(0.5, SalvageBatchEighteenCatalog.OldBook.Weight);
        Assert.Equal(5, SalvageBatchEighteenCatalog.OldBook.MaxStackCount);
        Assert.Equal(["Online.Release.2.0", "Research.ItemType.Study"], SalvageBatchEighteenCatalog.OldBook.Tags);
        Assert.Equal(4, SalvageBatchEighteenCatalog.OldBook.StaticLootPlacement?.Length);

        Assert.Equal(0.1, SalvageBatchEighteenCatalog.Paint.Weight);
        Assert.Equal(500, SalvageBatchEighteenCatalog.Paint.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], SalvageBatchEighteenCatalog.Paint.Tags);

        Assert.Equal(0.3, SalvageBatchEighteenCatalog.PaintedBox01.Weight);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchEighteenCatalog.PaintedBox01.InventoryItemTypeTags);
        Assert.Equal(3, SalvageBatchEighteenCatalog.PaintedBox01.StaticLootPlacement?.Length);

        Assert.Equal(0.8, SalvageBatchEighteenCatalog.Parachute01.Weight);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"], SalvageBatchEighteenCatalog.Parachute01.Tags);
        Assert.Equal(3, SalvageBatchEighteenCatalog.Parachute01.StaticLootPlacement?.Length);

        Assert.Equal(0.1, SalvageBatchEighteenCatalog.Planks.Weight);
        Assert.Equal(50, SalvageBatchEighteenCatalog.Planks.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], SalvageBatchEighteenCatalog.Planks.Tags);
        Assert.Equal(2, SalvageBatchEighteenCatalog.Planks.StaticLootPlacement?.Length);
    }
}
