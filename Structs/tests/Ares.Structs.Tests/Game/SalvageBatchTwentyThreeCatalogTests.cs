using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SalvageBatchTwentyThreeCatalog"/>.
/// </summary>
public sealed class SalvageBatchTwentyThreeCatalogTests
{
    [Fact]
    public void All_ContainsAllTenExtractedItemsWithSharedMetadataAndResolvedImports()
    {
        ImmutableArray<SalvageBatchTwentyThreeItemDefinition> all = SalvageBatchTwentyThreeCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(i => i.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (SalvageBatchTwentyThreeItemDefinition item in all)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem", item.DropEffectsPath);
            Assert.False(string.IsNullOrEmpty(item.PickupEffectsPath));
            Assert.False(string.IsNullOrEmpty(item.PersistenceDataAssetPath));
        }
    }

    [Fact]
    public void QuestAndKeyCodeItems_PreserveExplicitNullsAndCookedMetadata()
    {
        Assert.False(SalvageBatchTwentyThreeCatalog.QuestSecretMeetingInfo.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyThreeCatalog.QuestSecretMeetingInfo.Weight);
        Assert.Null(SalvageBatchTwentyThreeCatalog.QuestSecretMeetingInfo.MaxStackCount);

        Assert.Null(SalvageBatchTwentyThreeCatalog.QuestSeedPacket.CanDrop);
        Assert.Null(SalvageBatchTwentyThreeCatalog.QuestSeedPacket.Weight);
        Assert.Null(SalvageBatchTwentyThreeCatalog.QuestSeedPacket.MaxStackCount);

        Assert.False(SalvageBatchTwentyThreeCatalog.QuestSeedVaultKey.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyThreeCatalog.QuestSeedVaultKey.Weight);

        Assert.False(SalvageBatchTwentyThreeCatalog.QuestTerminalKey.CanDrop);
        Assert.Null(SalvageBatchTwentyThreeCatalog.QuestTerminalKey.Weight);

        Assert.False(SalvageBatchTwentyThreeCatalog.QuestVideoTape.CanDrop);
        Assert.Equal(
            "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalPlasicBox.DA_Grab_MetalPlasicBox",
            SalvageBatchTwentyThreeCatalog.QuestVideoTape.PickupEffectsPath);

        SalvageBatchTwentyThreeItemDefinition securityCode = SalvageBatchTwentyThreeCatalog.RaidersRefugeSecurityCode;
        Assert.Null(securityCode.CanDrop);
        Assert.Null(securityCode.Weight);
        Assert.Null(securityCode.MaxStackCount);
        Assert.Null(securityCode.DropTags);
        Assert.Null(securityCode.StaticLootAvoidGroups);
        Assert.Null(securityCode.StaticLootPlacement);
        Assert.Equal(["Inventory.ItemType.Misc.KeyCode"], securityCode.InventoryItemTypeTags);
    }

    [Fact]
    public void RadioAndJournalItems_MatchExtractedWeightsStacksTagsAndLootPlacements()
    {
        Assert.Equal(2.0, SalvageBatchTwentyThreeCatalog.Radio.Weight);
        Assert.Equal(3, SalvageBatchTwentyThreeCatalog.Radio.MaxStackCount);
        Assert.Null(SalvageBatchTwentyThreeCatalog.Radio.CanDrop);
        Assert.Equal(4, SalvageBatchTwentyThreeCatalog.Radio.StaticLootPlacement?.Length);

        Assert.Equal(3.0, SalvageBatchTwentyThreeCatalog.RadioBroken01.Weight);
        Assert.Equal(3, SalvageBatchTwentyThreeCatalog.RadioBroken01.MaxStackCount);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "ItemSize.Small", "Online.Release.Base"], SalvageBatchTwentyThreeCatalog.RadioBroken01.Tags);
        Assert.Equal(4, SalvageBatchTwentyThreeCatalog.RadioBroken01.StaticLootPlacement?.Length);

        Assert.Equal(1.5, SalvageBatchTwentyThreeCatalog.RadioRelay.Weight);
        Assert.Equal(3, SalvageBatchTwentyThreeCatalog.RadioRelay.MaxStackCount);
        Assert.Equal(["Online.Release.1.2"], SalvageBatchTwentyThreeCatalog.RadioRelay.Tags);
        Assert.Equal(4, SalvageBatchTwentyThreeCatalog.RadioRelay.StaticLootPlacement?.Length);

        Assert.False(SalvageBatchTwentyThreeCatalog.RaiderJournal.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyThreeCatalog.RaiderJournal.Weight);
        Assert.Equal(5, SalvageBatchTwentyThreeCatalog.RaiderJournal.MaxStackCount);
        Assert.Equal(["Online.Release.2.0", "Research.ItemType.Study"], SalvageBatchTwentyThreeCatalog.RaiderJournal.Tags);
        Assert.Null(SalvageBatchTwentyThreeCatalog.RaiderJournal.StaticLootAvoidGroups);
        Assert.Null(SalvageBatchTwentyThreeCatalog.RaiderJournal.StaticLootPlacement);
    }
}
