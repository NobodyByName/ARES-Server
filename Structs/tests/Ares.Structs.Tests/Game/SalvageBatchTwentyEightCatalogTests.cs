using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchTwentyEightCatalog"/>.
/// </summary>
public sealed class SalvageBatchTwentyEightCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndNullUnresolvedImports()
    {
        ImmutableArray<SalvageBatchTwentyEightItemDefinition> all = SalvageBatchTwentyEightCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentyEightItemDefinition item in all)
        {
            Assert.Null(item.CanDrop);
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void SpaceportKeys_PreserveSharedMeshMaterialAndNullWeightAndStack()
    {
        SalvageBatchTwentyEightItemDefinition[] keys =
        [
            SalvageBatchTwentyEightCatalog.SpaceportUtilityKey1,
            SalvageBatchTwentyEightCatalog.SpaceportUtilityKey2,
            SalvageBatchTwentyEightCatalog.SpaceportUtilityKey3,
            SalvageBatchTwentyEightCatalog.SpaceportUtilityKey4,
        ];

        foreach (SalvageBatchTwentyEightItemDefinition key in keys)
        {
            Assert.Null(key.Weight);
            Assert.Null(key.MaxStackCount);
            Assert.Equal("/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A", key.DefaultPickupMesh);
            Assert.Equal(["/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_A.MI_RaiderKey_01_A"], key.MaterialOverrides);
            Assert.Equal(["Online.Release.Base"], key.Tags);
            Assert.Equal(["Inventory.ItemType.Misc"], key.InventoryItemTypeTags);
            Assert.NotNull(key.StaticLootPlacement);
            Assert.Equal(6, key.StaticLootPlacement!.Value.Length);
        }

        Assert.Contains("Item.Drop.Rarity.03Rare", SalvageBatchTwentyEightCatalog.SpaceportUtilityKey1.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchTwentyEightCatalog.SpaceportUtilityKey2.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.03Rare", SalvageBatchTwentyEightCatalog.SpaceportUtilityKey3.DropTags!.Value);
        Assert.Contains("Item.Drop.Rarity.02Uncommon", SalvageBatchTwentyEightCatalog.SpaceportUtilityKey4.DropTags!.Value);
    }

    [Fact]
    public void StandardSalvageItems_MatchExtractedWeightsStacksTagsAndPlacements()
    {
        Assert.Equal(1.5, SalvageBatchTwentyEightCatalog.SignalAmplifier.Weight);
        Assert.Equal(3, SalvageBatchTwentyEightCatalog.SignalAmplifier.MaxStackCount);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyEightCatalog.SignalAmplifier.Tags);
        Assert.Null(SalvageBatchTwentyEightCatalog.SignalAmplifier.MaterialOverrides);

        Assert.Equal(0.3, SalvageBatchTwentyEightCatalog.SilverTeaspoonSet01.Weight);
        Assert.Equal(3, SalvageBatchTwentyEightCatalog.SilverTeaspoonSet01.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], SalvageBatchTwentyEightCatalog.SilverTeaspoonSet01.InventoryItemTypeTags);
        Assert.Contains(
            SalvageBatchTwentyEightCatalog.SilverTeaspoonSet01.StaticLootPlacement!.Value,
            p => p.SocketTag == "Socket.LootCOntainer.Medical.RsrCartShelf");

        Assert.Equal(1.0, SalvageBatchTwentyEightCatalog.SniperPart.Weight);
        Assert.Equal(3, SalvageBatchTwentyEightCatalog.SniperPart.MaxStackCount);
        Assert.Null(SalvageBatchTwentyEightCatalog.SniperPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwentyEightCatalog.SniperPart.StaticLootPlacement);

        Assert.Equal(0.3, SalvageBatchTwentyEightCatalog.SpeakerComponent.Weight);
        Assert.Equal(5, SalvageBatchTwentyEightCatalog.SpeakerComponent.MaxStackCount);
        Assert.Null(SalvageBatchTwentyEightCatalog.SpeakerComponent.StaticLootAvoidGroups);

        Assert.Equal(10.0, SalvageBatchTwentyEightCatalog.SpearmintPart.Weight);
        Assert.Null(SalvageBatchTwentyEightCatalog.SpearmintPart.MaxStackCount);
        Assert.Null(SalvageBatchTwentyEightCatalog.SpearmintPart.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwentyEightCatalog.SpearmintPart.StaticLootPlacement);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyEightCatalog.SpearmintPart.Tags);

        Assert.Equal(1.5, SalvageBatchTwentyEightCatalog.Spectrometer.Weight);
        Assert.Equal(3, SalvageBatchTwentyEightCatalog.Spectrometer.MaxStackCount);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyEightCatalog.Spectrometer.Tags);
    }
}
