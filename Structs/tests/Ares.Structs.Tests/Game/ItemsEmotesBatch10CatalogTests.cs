using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch10CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch10Extraction()
    {
        Assert.Equal(7, ItemsEmotesBatch10Catalog.EmoteEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch10Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch10Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch10Entry emote in ItemsEmotesBatch10Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.EmoteTypeTag);
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch10Entry persistence in ItemsEmotesBatch10Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        int stEmotesCount = 0;
        int stCommonCount = 0;

        foreach (EmoteUiMetaDataBatch10Entry uiMeta in ItemsEmotesBatch10Catalog.UiMetaDataEntries)
        {
            Assert.True(packageNames.Add(uiMeta.PackageName));
            Assert.Equal("UIEmoteMetaDataItem_0", uiMeta.ExportName);
            Assert.Null(uiMeta.PersistenceDataAssetPath);
            Assert.Equal(
                "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
                uiMeta.OuterDecodeError);

            if (string.Equals(uiMeta.PackageName, "DA_UIMetaData_Emote_Yes", StringComparison.Ordinal))
            {
                stCommonCount++;
                Assert.Equal("/Game/Pioneer/UI/Localization/ST_Common.ST_Common", uiMeta.TextNamespace);
                Assert.Equal("ID_COMMON_YES", uiMeta.TextKey);
            }
            else
            {
                stEmotesCount++;
                Assert.Equal("/Game/Pioneer/UI/Localization/ST_Emotes.ST_Emotes", uiMeta.TextNamespace);
                Assert.StartsWith("ID_EMOTES_", uiMeta.TextKey, StringComparison.Ordinal);
            }
        }

        Assert.Equal(6, stEmotesCount);
        Assert.Equal(1, stCommonCount);
        Assert.Equal(21, packageNames.Count);
    }

    [Fact]
    public void KeyDecodedEmotePersistenceAndUiValuesArePreservedVerbatim()
    {
        Assert.Equal(3.2999999999999998d, ItemsEmotesBatch10Catalog.EmoteThinkAboutIt00.Duration);
        Assert.Null(ItemsEmotesBatch10Catalog.EmoteToodeloo.Duration);
        Assert.Equal("DialogueBucket.Any.Emote.Toodeloo", ItemsEmotesBatch10Catalog.EmoteToodeloo.DialogueTag);
        Assert.Equal(0.40000000000000002d, ItemsEmotesBatch10Catalog.EmoteToodeloo.DialogueDelay);
        Assert.Equal(5d, ItemsEmotesBatch10Catalog.EmoteTugGlove00.Duration);
        Assert.Equal(5.75d, ItemsEmotesBatch10Catalog.EmoteWarmUp00.Duration);
        Assert.True(ItemsEmotesBatch10Catalog.EmoteWarmUp00.IsFullbody);
        Assert.Equal(5.5999999999999996d, ItemsEmotesBatch10Catalog.EmoteWaterBottleEmpty00.Duration);
        Assert.True(ItemsEmotesBatch10Catalog.EmoteWaterBottleEmpty00.IsFullbody);
        Assert.Equal(1.4000000953674316d, ItemsEmotesBatch10Catalog.EmoteYes.Duration);
        Assert.Equal("DialogueBucket.Any.EmoteYes", ItemsEmotesBatch10Catalog.EmoteYes.DialogueTag);
        Assert.Contains("CharacterExpression.SlotEarmark.Emote.Confirm", ItemsEmotesBatch10Catalog.EmoteYes.Tags);
        Assert.Equal(4.4000000000000004d, ItemsEmotesBatch10Catalog.EmoteYouComeAtMe00.Duration);

        Assert.Equal(-2064468470, ItemsEmotesBatch10Catalog.PersistenceThinkAboutIt00.AssetId);
        Assert.Equal(1054405158, ItemsEmotesBatch10Catalog.PersistenceYes.AssetId);
        Assert.Equal(-630317570, ItemsEmotesBatch10Catalog.PersistenceYouComeAtMe00.AssetId);

        Assert.Equal(
            "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_Yes.T_UI_Icon_Emote_Yes",
            ItemsEmotesBatch10Catalog.UiMetaDataYes.IconPath);
    }
}
