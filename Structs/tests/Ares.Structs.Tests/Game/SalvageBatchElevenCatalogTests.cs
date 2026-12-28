using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchElevenCatalog"/>.
/// </summary>
public sealed class SalvageBatchElevenCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchElevenItemDefinition> all = SalvageBatchElevenCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchElevenItemDefinition item in all)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Inventory.ItemType.Misc"], item.InventoryItemTypeTags);
            Assert.Null(item.CanDrop);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.NotNull(item.StaticLootPlacement);
            Assert.NotEmpty(item.StaticLootPlacement.Value);
        }
    }

    [Fact]
    public void AbsentFields_RemainExplicitlyNull()
    {
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech2.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech3.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech4.StaticLootAvoidGroups);

        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech2.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech3.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailTech4.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.FryingPan.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.GeigerCounter.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.GuidanceSystem01.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.GunParts.MaterialOverrides);
        Assert.Null(SalvageBatchElevenCatalog.Handcuffs.MaterialOverrides);

        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailVillageKey.MaxStackCount);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailStationKey01.MaxStackCount);
        Assert.Null(SalvageBatchElevenCatalog.FrozenTrailStationKey01.Weight);
    }

    [Fact]
    public void KeyDecodedValues_MatchExtractedCookedAssets()
    {
        Assert.Equal(0.5, SalvageBatchElevenCatalog.FrozenTrailTech2.Weight);
        Assert.Equal(3, SalvageBatchElevenCatalog.FrozenTrailTech2.MaxStackCount);
        Assert.Equal(["Online.Release.2.0"], SalvageBatchElevenCatalog.FrozenTrailTech2.Tags);
        Assert.Equal(
            [
                "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/MI_FrozenTrailKeyCard_01_D.MI_FrozenTrailKeyCard_01_D",
            ],
            SalvageBatchElevenCatalog.FrozenTrailVillageKey.MaterialOverrides);
        Assert.Equal(
            [
                "/Game/Pioneer/Items/Shared/FrozenTrailKeyCard_01/MI_FrozenTrailKeyCard_01_A.MI_FrozenTrailKeyCard_01_A",
            ],
            SalvageBatchElevenCatalog.FrozenTrailStationKey01.MaterialOverrides);
        Assert.Equal(0.5, SalvageBatchElevenCatalog.FrozenTrailVillageKey.Weight);
        Assert.Equal(2.0, SalvageBatchElevenCatalog.FryingPan.Weight);
        Assert.Equal(1.5, SalvageBatchElevenCatalog.GeigerCounter.Weight);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchElevenCatalog.GeigerCounter.Tags);
        Assert.Equal(3.0, SalvageBatchElevenCatalog.GuidanceSystem01.Weight);
        Assert.Equal(0.3, SalvageBatchElevenCatalog.GunParts.Weight);
        Assert.Equal(10, SalvageBatchElevenCatalog.GunParts.MaxStackCount);
        Assert.Equal(0.8, SalvageBatchElevenCatalog.Handcuffs.Weight);
        Assert.Equal(
            ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
            SalvageBatchElevenCatalog.Handcuffs.Tags);
    }
}
