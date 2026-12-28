using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch5CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch5Extraction()
    {
        Assert.Equal(7, ItemsEmotesBatch5Catalog.EmoteEntries.Count);
        Assert.Equal(11, ItemsEmotesBatch5Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch5Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch5Entry emote in ItemsEmotesBatch5Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch5Entry persistence in ItemsEmotesBatch5Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        foreach (EmoteUiMetaDataBatch5Entry uiMeta in ItemsEmotesBatch5Catalog.UiMetaDataEntries)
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
        Assert.Equal("EmoteType.Greet", ItemsEmotesBatch5Catalog.EmoteFlirtyGreeting.EmoteTypeTag);
        Assert.Equal("EmoteType.Greet", ItemsEmotesBatch5Catalog.EmoteGreet.EmoteTypeTag);
        Assert.Equal("EmoteType.Greet", ItemsEmotesBatch5Catalog.EmoteHowdy.EmoteTypeTag);
        Assert.Equal("DialogueBucket.Any.EmoteGreet", ItemsEmotesBatch5Catalog.EmoteGreet.DialogueTag);
        Assert.True(ItemsEmotesBatch5Catalog.EmoteHuntsman00.IsFullbody);
        Assert.Equal(7d, ItemsEmotesBatch5Catalog.EmoteHuntsman00.Duration);
        Assert.Equal("Online.Item.Emote.Various.GoTeam_01", ItemsEmotesBatch5Catalog.PersistenceGoTeam.IdentifierTag);
        Assert.Equal(349738394, ItemsEmotesBatch5Catalog.PersistenceGoTeam.AssetId);
        Assert.Equal("Online.Item.Emote.Greet.Greet_01", ItemsEmotesBatch5Catalog.PersistenceGreet.IdentifierTag);
        Assert.Equal("Online.Item.Emote.Various.HeelClick", ItemsEmotesBatch5Catalog.PersistenceHeelClick.IdentifierTag);
        Assert.Equal(63564946, ItemsEmotesBatch5Catalog.PersistenceISeeYou.AssetId);
        Assert.Equal("ID_EMOTES_GREET", ItemsEmotesBatch5Catalog.UiMetaDataGreet.TextKey);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_Greetings.T_UI_Icon_Emote_Greetings",
            ItemsEmotesBatch5Catalog.UiMetaDataGreet.IconPath);
    }
}
