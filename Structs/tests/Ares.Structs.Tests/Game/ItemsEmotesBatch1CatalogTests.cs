using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch1CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsEmotesBatch1Catalog.PackageCount);
        Assert.Equal(31, ItemsEmotesBatch1Catalog.ExportCount);
        Assert.Equal(25, ItemsEmotesBatch1Catalog.CompleteExportCount);
        Assert.Equal(6, ItemsEmotesBatch1Catalog.UndecodedExportCount);

        Assert.Equal(12, ItemsEmotesBatch1Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch1Catalog.EmoteEntries.Count);
        Assert.Equal(6, ItemsEmotesBatch1Catalog.UiMetadataEntries.Count);
        Assert.Equal(6, ItemsEmotesBatch1Catalog.UndecodedExports.Count);

        int completeCount = ItemsEmotesBatch1Catalog.PersistenceEntries.Count
            + ItemsEmotesBatch1Catalog.EmoteEntries.Count
            + ItemsEmotesBatch1Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsEmotesBatch1Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsEmotesBatch1Catalog.ExportCount,
            completeCount + ItemsEmotesBatch1Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsEmotesBatch1PersistenceEntry angry = ItemsEmotesBatch1Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Emote_Angry");
        Assert.Equal("Online.Item.Emote.Angry", angry.IdentifierTagName);
        Assert.Equal(603418267, angry.AssetId);

        ItemsEmotesBatch1PersistenceEntry bow02 = ItemsEmotesBatch1Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Emote_Bow_02");
        Assert.Equal("Online.Item.Emote.Bow_02", bow02.IdentifierTagName);
        Assert.Equal(-1453861865, bow02.AssetId);
    }

    [Fact]
    public void EmoteEntriesPreserveDecodedFieldsAndNullUnresolvedRefs()
    {
        Assert.All(ItemsEmotesBatch1Catalog.EmoteEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.AnimationData.AnimSequence);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", entry.Tags);
        });

        ItemsEmotesBatch1EmoteEntry beltDance = ItemsEmotesBatch1Catalog.EmoteEntries
            .Single(e => e.AssetName == "DA_Emote_BeltDance");
        Assert.Equal("EmoteType.Celebrate", beltDance.EmoteType);
        Assert.Null(beltDance.HighestAllowedLocoMode);
        Assert.Equal(false, beltDance.AllowInCrouch);
        Assert.Equal(0, beltDance.Duration);
        Assert.Equal("DialogueBucket.Any.EmoteDance", beltDance.DialogueTag);
        Assert.Equal(0.3, beltDance.DialogueDelay);
        Assert.Equal(true, beltDance.AnimationData.Looping);
        Assert.Equal(true, beltDance.AnimationData.IsFullbody);

        ItemsEmotesBatch1EmoteEntry boo = ItemsEmotesBatch1Catalog.EmoteEntries
            .Single(e => e.AssetName == "DA_Emote_Boo");
        Assert.Equal(true, boo.AlwaysLoud);
        Assert.Equal(5.3, boo.Duration);
        Assert.Equal(2.15, boo.DialogueDelay);
    }

    [Fact]
    public void UiMetadataEntriesPreserveKeysAndNullSources()
    {
        Assert.All(ItemsEmotesBatch1Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.Text);
            Assert.Null(entry.Text.Source);
        });

        ItemsEmotesBatch1UiMetadataEntry bowAndArrow = ItemsEmotesBatch1Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Emote_BowAndArrow_00");
        Assert.Equal("ID_EMOTES_BOWANDARROW00", bowAndArrow.Text?.Key);

        ItemsEmotesBatch1UiMetadataEntry backpackAdjust = ItemsEmotesBatch1Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Emote_BackpackAdjust_02");
        Assert.Equal("ID_EMOTES_BACKPACKADJUST_02", backpackAdjust.Text?.Key);
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsEmotesBatch1Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
