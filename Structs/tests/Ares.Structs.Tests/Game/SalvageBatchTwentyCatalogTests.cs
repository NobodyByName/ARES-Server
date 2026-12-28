using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class SalvageBatchTwentyCatalogTests
{
    [Fact]
    public void AllContainsAllTenUniqueAssetsWithSharedDefaults()
    {
        ImmutableArray<SalvageBatchTwentyEntry> all = SalvageBatchTwentyCatalog.All;

        Assert.Equal(10, all.Length);
        Assert.Equal(10, all.Select(e => e.AssetName).Distinct().Count());
        Assert.All(all, entry =>
        {
            Assert.Equal(14, entry.ItemCategory);
            Assert.Equal(12, entry.Purpose);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.Value);
            Assert.Null(entry.BaseQualityLevel);
            Assert.Equal(-5, entry.PickupEffectsImportIndex);
            Assert.Equal(-4, entry.DropEffectsImportIndex);
            Assert.Equal(-13, entry.PersistenceDataAssetImportIndex);
            Assert.Null(entry.PickupEffectsPath);
            Assert.Null(entry.DropEffectsPath);
            Assert.Null(entry.PersistenceDataAssetPath);
        });
    }

    [Fact]
    public void StandardSalvageItemsMatchExtractedLootAndStackData()
    {
        SalvageBatchTwentyEntry powerRod = SalvageBatchTwentyCatalog.PowerRod;
        Assert.Equal("DA_Item_Salvage_PowerRod", powerRod.AssetName);
        Assert.Equal(2, powerRod.Weight);
        Assert.Equal(3, powerRod.MaxStackCount);
        Assert.Equal(266, powerRod.SerialSize);
        Assert.Equal(false, powerRod.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.PowerRod", powerRod.DialogueObjectTag);
        Assert.NotNull(powerRod.DropTags);
        Assert.Equal(2, powerRod.DropTags.Value.Length);
        Assert.Null(powerRod.StaticLootAvoidGroups);
        Assert.NotNull(powerRod.StaticLootPlacement);
        Assert.Equal(4, powerRod.StaticLootPlacement.Value.Length);
        Assert.Equal(7, powerRod.StaticLootPlacement.Value[0].ExcludeTags.Length);
        Assert.Equal(["Inventory.ItemType.Misc"], powerRod.InventoryItemTypeTags);

        SalvageBatchTwentyEntry processor = SalvageBatchTwentyCatalog.Processor;
        Assert.Equal(0.2, processor.Weight);
        Assert.Equal(5, processor.MaxStackCount);
        Assert.Equal(183, processor.SerialSize);
        Assert.Null(processor.CanDrop);
        Assert.Null(processor.StaticLootAvoidGroups);
        Assert.NotNull(processor.StaticLootPlacement);
        SalvageBatchTwentyLootPlacement placement = Assert.Single(processor.StaticLootPlacement.Value);
        Assert.Equal(3, placement.ExcludeTags.Length);

        SalvageBatchTwentyEntry projector = SalvageBatchTwentyCatalog.Projector01;
        Assert.Equal(2, projector.Weight);
        Assert.Equal(3, projector.MaxStackCount);
        Assert.Equal(491, projector.SerialSize);
        Assert.Null(projector.CanDrop);
        Assert.Equal(["Item.Drop.Type.Salvage.Recyclables"], projector.StaticLootAvoidGroups);
        Assert.NotNull(projector.StaticLootPlacement);
        Assert.Equal(3, projector.StaticLootPlacement.Value.Length);
        Assert.Equal(5, projector.StaticLootPlacement.Value[0].ExcludeTags.Length);
        Assert.Equal(8, projector.StaticLootPlacement.Value[1].ExcludeTags.Length);
        Assert.Equal(21, projector.StaticLootPlacement.Value[2].ExcludeTags.Length);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"], projector.Tags);
    }

    [Fact]
    public void QuestAndBlueprintItemsLeaveAbsentFieldsNull()
    {
        SalvageBatchTwentyEntry[] trinkets =
        [
            SalvageBatchTwentyCatalog.PurificationSystemBlueprint,
            SalvageBatchTwentyCatalog.QuestAivasPatch,
            SalvageBatchTwentyCatalog.QuestBrokenCompass,
            SalvageBatchTwentyCatalog.QuestCelesteJournal,
            SalvageBatchTwentyCatalog.QuestCollectorCircuitry,
            SalvageBatchTwentyCatalog.QuestDodgersNote,
            SalvageBatchTwentyCatalog.QuestEcMeter,
        ];

        Assert.All(trinkets, entry =>
        {
            Assert.Null(entry.MaxStackCount);
            Assert.Null(entry.DropTags);
            Assert.Null(entry.StaticLootAvoidGroups);
            Assert.Null(entry.StaticLootPlacement);
            Assert.Equal(["Inventory.ItemType.Misc.Trinket"], entry.InventoryItemTypeTags);
        });

        Assert.Null(SalvageBatchTwentyCatalog.PurificationSystemBlueprint.DialogueObjectTag);
        Assert.Equal(0.5, SalvageBatchTwentyCatalog.PurificationSystemBlueprint.Weight);
        Assert.Equal(false, SalvageBatchTwentyCatalog.PurificationSystemBlueprint.CanDrop);

        Assert.Null(SalvageBatchTwentyCatalog.QuestAivasPatch.Weight);
        Assert.Null(SalvageBatchTwentyCatalog.QuestAivasPatch.CanDrop);
        Assert.Null(SalvageBatchTwentyCatalog.QuestCelesteJournal.Weight);
        Assert.Null(SalvageBatchTwentyCatalog.QuestCelesteJournal.CanDrop);

        Assert.Equal(0.5, SalvageBatchTwentyCatalog.QuestBrokenCompass.Weight);
        Assert.Equal(false, SalvageBatchTwentyCatalog.QuestBrokenCompass.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyCatalog.QuestCollectorCircuitry.Weight);
        Assert.Equal(false, SalvageBatchTwentyCatalog.QuestCollectorCircuitry.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyCatalog.QuestDodgersNote.Weight);
        Assert.Equal(false, SalvageBatchTwentyCatalog.QuestDodgersNote.CanDrop);
        Assert.Equal(0.5, SalvageBatchTwentyCatalog.QuestEcMeter.Weight);
        Assert.Null(SalvageBatchTwentyCatalog.QuestEcMeter.CanDrop);
    }
}
