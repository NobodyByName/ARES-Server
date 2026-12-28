using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch6CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch6Extraction()
    {
        Assert.Equal(7, ItemsEmotesBatch6Catalog.EmoteEntries.Count);
        Assert.Equal(10, ItemsEmotesBatch6Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsEmotesBatch6Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch6Entry emote in ItemsEmotesBatch6Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.EmoteTypeTag);
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch6Entry persistence in ItemsEmotesBatch6Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        int stEmotesCount = 0;
        int stCommonCount = 0;
        foreach (EmoteUiMetaDataBatch6Entry uiMeta in ItemsEmotesBatch6Catalog.UiMetaDataEntries)
        {
            Assert.True(packageNames.Add(uiMeta.PackageName));
            Assert.Equal("UIEmoteMetaDataItem_0", uiMeta.ExportName);
            Assert.Null(uiMeta.PersistenceDataAssetPath);
            Assert.Equal(
                "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
                uiMeta.OuterDecodeError);
            if (uiMeta.TextNamespace == "/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes")
            {
                stEmotesCount++;
                Assert.StartsWith("ID_EMOTES_", uiMeta.TextKey, StringComparison.Ordinal);
            }
            else if (uiMeta.TextNamespace == "/Game/Pioneer/UI/Localization/ST_Common.ST_Common")
            {
                stCommonCount++;
                Assert.Equal("ID_COMMON_NO", uiMeta.TextKey);
            }
        }

        Assert.Equal(7, stEmotesCount);
        Assert.Equal(1, stCommonCount);
        Assert.Equal(25, packageNames.Count);
    }

    [Fact]
    public void KeyDecodedEmotePersistenceAndUiValuesArePreservedVerbatim()
    {
        Assert.Equal(1.566666603088379d, ItemsEmotesBatch6Catalog.EmoteNo.Duration);
        Assert.Contains("CharacterExpression.SlotEarmark.Emote.Decline", ItemsEmotesBatch6Catalog.EmoteNo.Tags);
        Assert.Equal("DialogueBucket.Any.EmoteNo", ItemsEmotesBatch6Catalog.EmoteNo.DialogueTag);
        Assert.Null(ItemsEmotesBatch6Catalog.EmoteJustStop.AnimTag);
        Assert.Null(ItemsEmotesBatch6Catalog.EmoteMockScared.AnimTag);
        Assert.Null(ItemsEmotesBatch6Catalog.EmotePantomime.AnimTag);
        Assert.Equal(-228187984, ItemsEmotesBatch6Catalog.PersistenceItWasntMe.AssetId);
        Assert.Equal(1483730433, ItemsEmotesBatch6Catalog.PersistenceNo.AssetId);
        Assert.Equal(162360068, ItemsEmotesBatch6Catalog.PersistencePantomime.AssetId);
        Assert.Equal("ID_EMOTES_SKULLPANTOMIME", ItemsEmotesBatch6Catalog.UiMetaDataPantomime.TextKey);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_No.T_UI_Icon_Emote_No",
            ItemsEmotesBatch6Catalog.UiMetaDataNo.IconPath);
        Assert.Equal(
            "/Game/Pioneer/Items/Emotes/Locomotive/T_UI_Icon_Emote_Locomotive_A.T_UI_Icon_Emote_Locomotive_A",
            ItemsEmotesBatch6Catalog.UiMetaDataLocomotive.IconPath);
    }
}
