using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch3CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch3Extraction()
    {
        Assert.Equal(7, ItemsEmotesBatch3Catalog.EmoteEntries.Count);
        Assert.Equal(9, ItemsEmotesBatch3Catalog.PersistenceEntries.Count);
        Assert.Equal(9, ItemsEmotesBatch3Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch3Entry emote in ItemsEmotesBatch3Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch3Entry persistence in ItemsEmotesBatch3Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        int emoteMetaCount = 0;
        int categoryMetaCount = 0;
        foreach (EmoteUiMetaDataBatch3Entry uiMeta in ItemsEmotesBatch3Catalog.UiMetaDataEntries)
        {
            Assert.True(packageNames.Add(uiMeta.PackageName));
            Assert.Null(uiMeta.PersistenceDataAssetPath);
            Assert.Equal(
                "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
                uiMeta.OuterDecodeError);
            switch (uiMeta.ExportName)
            {
                case "UIEmoteMetaDataItem_0":
                    emoteMetaCount++;
                    Assert.Equal("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", uiMeta.TextNamespace);
                    Assert.StartsWith("ID_EMOTES_", uiMeta.TextKey, StringComparison.Ordinal);
                    break;
                case "UIItemDisplayTagMetaDataItem_4":
                    categoryMetaCount++;
                    Assert.Null(uiMeta.TextNamespace);
                    Assert.Null(uiMeta.TextKey);
                    break;
            }
        }

        Assert.Equal(8, emoteMetaCount);
        Assert.Equal(1, categoryMetaCount);
        Assert.Equal(25, packageNames.Count);
    }

    [Fact]
    public void KeyDecodedEmotePersistenceAndUiValuesArePreservedVerbatim()
    {
        Assert.Equal("EmoteType.Celebrate", ItemsEmotesBatch3Catalog.EmoteDance.EmoteTypeTag);
        Assert.Equal("Animation.Emote.Fullbody.Dance", ItemsEmotesBatch3Catalog.EmoteDance.AnimTag);
        Assert.True(ItemsEmotesBatch3Catalog.EmoteDance.IsLooping);
        Assert.True(ItemsEmotesBatch3Catalog.EmoteDance.IsFullbody);
        Assert.Equal(0d, ItemsEmotesBatch3Catalog.EmoteDance.Duration);
        Assert.Equal("EmoteType.Celebrate", ItemsEmotesBatch3Catalog.EmoteDance01.EmoteTypeTag);
        Assert.Equal("DialogueBucket.Any.Emote.Cowboy", ItemsEmotesBatch3Catalog.EmoteCowboy.DialogueTag);
        Assert.Equal(8.1d, ItemsEmotesBatch3Catalog.EmoteCompassCheck.Duration);
        Assert.Null(ItemsEmotesBatch3Catalog.EmoteCompassCheck.AnimTag);
        Assert.Equal("Online.Item.Emote.Dance.Dance_01", ItemsEmotesBatch3Catalog.PersistenceDance.IdentifierTag);
        Assert.Equal(1364375749, ItemsEmotesBatch3Catalog.PersistenceDance.AssetId);
        Assert.Equal(-2135940426, ItemsEmotesBatch3Catalog.PersistenceComeOn.AssetId);
        Assert.Equal("ID_EMOTES_CHECKCOMPASS", ItemsEmotesBatch3Catalog.UiMetaDataCompassCheck.TextKey);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/Icons/T_UI_Category_Emotes.T_UI_Category_Emotes",
            ItemsEmotesBatch3Catalog.UiMetaDataEmoteCategory.IconPath);
    }
}
