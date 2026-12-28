using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsEmotesBatch4CatalogTests
{
    [Fact]
    public void CatalogCountsAndUnresolvedFieldsMatchBatch4Extraction()
    {
        Assert.Equal(8, ItemsEmotesBatch4Catalog.EmoteEntries.Count);
        Assert.Equal(10, ItemsEmotesBatch4Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsEmotesBatch4Catalog.UiMetaDataEntries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);

        foreach (EmoteItemBatch4Entry emote in ItemsEmotesBatch4Catalog.EmoteEntries)
        {
            Assert.True(packageNames.Add(emote.PackageName));
            Assert.Null(emote.EmoteTypeTag);
            Assert.Null(emote.AnimationDataPath);
            Assert.Null(emote.PersistenceDataAssetPath);
            Assert.Equal(2, emote.DevelopmentAvailability);
            Assert.Contains("CharacterExpression.ItemType.Action.Emote", emote.Tags);
        }

        foreach (EmotePersistenceBatch4Entry persistence in ItemsEmotesBatch4Catalog.PersistenceEntries)
        {
            Assert.True(packageNames.Add(persistence.PackageName));
            Assert.StartsWith("Online.Item.Emote.", persistence.IdentifierTag, StringComparison.Ordinal);
        }

        foreach (EmoteUiMetaDataBatch4Entry uiMeta in ItemsEmotesBatch4Catalog.UiMetaDataEntries)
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
        Assert.Equal(2.866666793823242d, ItemsEmotesBatch4Catalog.EmoteDontShoot.Duration);
        Assert.Contains("CharacterExpression.SlotEarmark.Emote.DontShoot", ItemsEmotesBatch4Catalog.EmoteDontShoot.Tags);
        Assert.Equal("DialogueBucket.Any.EmoteDontShoot", ItemsEmotesBatch4Catalog.EmoteDontShoot.DialogueTag);
        Assert.Equal("Animation.Emote.Upperbody.Greet", ItemsEmotesBatch4Catalog.EmoteDontShoot.AnimTag);
        Assert.Null(ItemsEmotesBatch4Catalog.EmoteFingerGunsWave.AnimTag);
        Assert.True(ItemsEmotesBatch4Catalog.EmoteDivingBell.IsFullbody);
        Assert.Equal("DialogueBucket.Any.Emote.Angry", ItemsEmotesBatch4Catalog.EmoteFistShakes00.DialogueTag);
        Assert.Equal(4.2d, ItemsEmotesBatch4Catalog.EmoteFlingCoin00.Duration);
        Assert.Equal(-1619694199, ItemsEmotesBatch4Catalog.PersistenceDivingBell.AssetId);
        Assert.Equal(879219255, ItemsEmotesBatch4Catalog.PersistenceDontShoot.AssetId);
        Assert.Equal(993379329, ItemsEmotesBatch4Catalog.PersistenceFistbumpSynced.AssetId);
        Assert.Equal("ID_EMOTES_DON_T_SHOOT", ItemsEmotesBatch4Catalog.UiMetaDataDontShoot.TextKey);
        Assert.Equal(
            "/Game/Pioneer/UI/Assets/Images/Emotes/T_UI_Icon_Emote_DontShoot.T_UI_Icon_Emote_DontShoot",
            ItemsEmotesBatch4Catalog.UiMetaDataDontShoot.IconPath);
    }
}
