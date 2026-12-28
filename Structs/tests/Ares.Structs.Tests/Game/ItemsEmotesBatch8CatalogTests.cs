using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch8CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch8Extraction()
    {
        Assert.Equal(7, ItemsEmotesBatch8Catalog.EmoteEntries.Count);
        Assert.Equal(11, ItemsEmotesBatch8Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch8Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch8Entry emote in ItemsEmotesBatch8Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.EmoteTypeTag);
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch8Entry persistence in ItemsEmotesBatch8Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        foreach (EmoteUiMetaDataBatch8Entry uiMeta in ItemsEmotesBatch8Catalog.UiMetaDataEntries)
        {
            Assert.True(packageNames.Add(uiMeta.PackageName));
            Assert.Equal("UIEmoteMetaDataItem_0", uiMeta.ExportName);
            Assert.Null(uiMeta.PersistenceDataAssetPath);
            Assert.Equal(
                "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
                uiMeta.OuterDecodeError);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", uiMeta.TextNamespace);
            Assert.StartsWith("ID_EMOTES_", uiMeta.TextKey, StringComparison.Ordinal);
        }

        Assert.Equal(25, packageNames.Count);
    }

    [Fact]
    public void KeyDecodedEmotePersistenceAndUiValuesArePreservedVerbatim()
    {
        Assert.Equal(0d, ItemsEmotesBatch8Catalog.EmoteRiverDance.Duration);
        Assert.Equal("Animation.Emote.Fullbody.Dance", ItemsEmotesBatch8Catalog.EmoteRiverDance.AnimTag);
        Assert.True(ItemsEmotesBatch8Catalog.EmoteRiverDance.IsFullbody);
        Assert.True(ItemsEmotesBatch8Catalog.EmoteRiverDance.IsLooping);
        Assert.Equal("DialogueBucket.Any.Emote.RiverDance", ItemsEmotesBatch8Catalog.EmoteRiverDance.DialogueTag);

        Assert.Equal(5.5d, ItemsEmotesBatch8Catalog.EmoteSalute.Duration);
        Assert.True(ItemsEmotesBatch8Catalog.EmoteSalute.IsFullbody);
        Assert.Null(ItemsEmotesBatch8Catalog.EmoteSalute.DialogueTag);

        Assert.Equal(0d, ItemsEmotesBatch8Catalog.EmoteSlowDance.Duration);
        Assert.True(ItemsEmotesBatch8Catalog.EmoteSlowDance.IsFullbody);
        Assert.True(ItemsEmotesBatch8Catalog.EmoteSlowDance.IsLooping);
        Assert.Equal("DialogueBucket.Any.EmoteDance", ItemsEmotesBatch8Catalog.EmoteSlowDance.DialogueTag);

        Assert.Equal(3.24d, ItemsEmotesBatch8Catalog.EmoteSlitThroat00.Duration);
        Assert.Equal(5.8d, ItemsEmotesBatch8Catalog.EmoteSmelly.Duration);
        Assert.Equal(6.04d, ItemsEmotesBatch8Catalog.EmoteSmellyArmpit.Duration);

        Assert.Equal(982910925, ItemsEmotesBatch8Catalog.PersistenceRiverDance.AssetId);
        Assert.Equal(-1739608943, ItemsEmotesBatch8Catalog.PersistenceScoutAhead01.AssetId);
        Assert.Equal(-140458547, ItemsEmotesBatch8Catalog.PersistenceSmelly.AssetId);

        Assert.Equal("ID_EMOTES_SCOUTAHEAD00", ItemsEmotesBatch8Catalog.UiMetaDataScoutAhead01.TextKey);
        Assert.Equal(
            "/Game/Pioneer/Items/Emotes/Smelly/T_UI_Icon_Emote_Smelly_A.T_UI_Icon_Emote_Smelly_A",
            ItemsEmotesBatch8Catalog.UiMetaDataSmelly.IconPath);
    }
}
