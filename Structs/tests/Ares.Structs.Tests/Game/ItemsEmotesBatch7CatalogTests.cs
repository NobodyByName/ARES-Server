using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch7CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch7Extraction()
    {
        Assert.Equal(8, ItemsEmotesBatch7Catalog.EmoteEntries.Count);
        Assert.Equal(10, ItemsEmotesBatch7Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch7Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch7Entry emote in ItemsEmotesBatch7Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.EmoteTypeTag);
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch7Entry persistence in ItemsEmotesBatch7Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        foreach (EmoteUiMetaDataBatch7Entry uiMeta in ItemsEmotesBatch7Catalog.UiMetaDataEntries)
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
        Assert.Equal(3.22d, ItemsEmotesBatch7Catalog.EmotePeace.Duration);
        Assert.Equal("DialogueBucket.Any.Emote.Peace", ItemsEmotesBatch7Catalog.EmotePeace.DialogueTag);
        Assert.Null(ItemsEmotesBatch7Catalog.EmotePlantSmallFlag.AnimTag);
        Assert.True(ItemsEmotesBatch7Catalog.EmotePlantSmallFlag.IsFullbody);
        Assert.True(ItemsEmotesBatch7Catalog.EmotePowerPose00.IsFullbody);
        Assert.True(ItemsEmotesBatch7Catalog.EmotePunchHands.IsFullbody);
        Assert.True(ItemsEmotesBatch7Catalog.EmoteRightHere00.IsFullbody);
        Assert.Equal("Online.Item.Emote.PlayerWasHere", ItemsEmotesBatch7Catalog.PersistencePlayerWasHereSpray.IdentifierTag);
        Assert.Equal(-545559436, ItemsEmotesBatch7Catalog.PersistencePlayerWasHereSpray.AssetId);
        Assert.Equal(1358413940, ItemsEmotesBatch7Catalog.PersistencePatOnShoulder.AssetId);
        Assert.Equal(-1976290323, ItemsEmotesBatch7Catalog.PersistenceRightOn.AssetId);
        Assert.Equal("ID_EMOTES_PLACEFLAG", ItemsEmotesBatch7Catalog.UiMetaDataPlantSmallFlag.TextKey);
    }
}
