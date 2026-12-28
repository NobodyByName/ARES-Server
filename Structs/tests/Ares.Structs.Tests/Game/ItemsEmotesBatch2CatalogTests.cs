using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch2CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch2Extraction()
    {
        Assert.Equal(8, ItemsEmotesBatch2Catalog.EmoteEntries.Count);
        Assert.Equal(9, ItemsEmotesBatch2Catalog.PersistenceEntries.Count);
        Assert.Equal(8, ItemsEmotesBatch2Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch2Entry emote in ItemsEmotesBatch2Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch2Entry persistence in ItemsEmotesBatch2Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        foreach (EmoteUiMetaDataBatch2Entry uiMeta in ItemsEmotesBatch2Catalog.UiMetaDataEntries)
        {
            Assert.True(packageNames.Add(uiMeta.PackageName));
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
        Assert.Equal("EmoteType.Selfie", ItemsEmotesBatch2Catalog.EmoteCameraHeart.EmoteTypeTag);
        Assert.Equal("EmoteType.Selfie", ItemsEmotesBatch2Catalog.EmoteCameraPeace.EmoteTypeTag);
        Assert.Equal("EmoteType.Selfie", ItemsEmotesBatch2Catalog.EmoteCameraWave.EmoteTypeTag);
        Assert.True(ItemsEmotesBatch2Catalog.EmoteCameraHeart.IsLooping);
        Assert.Equal("Animation.Emote.Fullbody", ItemsEmotesBatch2Catalog.EmoteCameraHeart.AnimTag);
        Assert.Null(ItemsEmotesBatch2Catalog.EmoteCantHearYou00.EmoteTypeTag);
        Assert.Equal("Animation.Emote.Upperbody", ItemsEmotesBatch2Catalog.EmoteCantHearYou00.AnimTag);
        Assert.True(ItemsEmotesBatch2Catalog.EmoteCantHearYou00.AlwaysSubtle);
        Assert.True(ItemsEmotesBatch2Catalog.EmoteChickenTaunt.AlwaysLoud);
        Assert.True(ItemsEmotesBatch2Catalog.EmoteChickenTaunt.IsFullbody);
        Assert.Equal("DialogueBucket.Any.Emote.ChickenTaunt", ItemsEmotesBatch2Catalog.EmoteChickenTaunt.DialogueTag);
        Assert.Equal(6.55d, ItemsEmotesBatch2Catalog.EmoteChickenTaunt.Duration);
        Assert.Equal(-529211046, ItemsEmotesBatch2Catalog.PersistenceBow04.AssetId);
        Assert.Equal(-1440156128, ItemsEmotesBatch2Catalog.PersistenceComeHereBoy00.AssetId);
        Assert.Equal("ID_EMOTES_BOW04", ItemsEmotesBatch2Catalog.UiMetaDataBow04.TextKey);
    }
}
