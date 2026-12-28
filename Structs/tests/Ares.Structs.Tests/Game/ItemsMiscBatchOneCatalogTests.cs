using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsMiscBatchOneCatalogTests
{
    [Fact]
    public void Catalog_MatchesExtractedExportCountsAndNulls()
    {
        Assert.Single(ItemsMiscBatchOneCatalog.AnimationArchetypes);
        Assert.Single(ItemsMiscBatchOneCatalog.PersistenceEntries);
        Assert.Single(ItemsMiscBatchOneCatalog.UiGameplayMetaDataItems);
        Assert.Single(ItemsMiscBatchOneCatalog.UiStatsMetaDataItems);
        Assert.Equal(3, ItemsMiscBatchOneCatalog.UndecodedExports.Count);

        int totalExports = ItemsMiscBatchOneCatalog.AnimationArchetypes.Count
            + ItemsMiscBatchOneCatalog.PersistenceEntries.Count
            + ItemsMiscBatchOneCatalog.UiGameplayMetaDataItems.Count
            + ItemsMiscBatchOneCatalog.UiStatsMetaDataItems.Count
            + ItemsMiscBatchOneCatalog.UndecodedExports.Count;
        Assert.Equal(7, totalExports);

        Assert.All(ItemsMiscBatchOneCatalog.UndecodedExports, e => Assert.Null(e.Properties));
    }

    [Fact]
    public void Catalog_PreservesUnarmedMetadataAndUnresolvedRefs()
    {
        ItemsMiscPersistenceEntry persistence = ItemsMiscBatchOneCatalog.PersistenceEntries[0];
        Assert.Equal("Online.Item.Unarmed", persistence.IdentifierTag);
        Assert.Equal(1051968888, persistence.AssetId);

        ItemsMiscUiGameplayMetaDataItemEntry uiItem = ItemsMiscBatchOneCatalog.UiGameplayMetaDataItems[0];
        Assert.Equal(-10, uiItem.PersistenceDataAssetImportIndex);
        Assert.Null(uiItem.PersistenceDataAssetTargetPath);
        Assert.Equal("ID_ITEMNAMES_UNARMED", uiItem.ItemName.Key);
        Assert.Null(uiItem.ItemName.Source);
        Assert.Equal("ID_ITEMDESC_UNARMED", uiItem.Description.Key);
        Assert.Null(uiItem.Description.Source);
        Assert.Equal(1, uiItem.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Unarmed", uiItem.DisplayTags);

        ItemsMiscUiStatsMetaDataItemEntry stats = ItemsMiscBatchOneCatalog.UiStatsMetaDataItems[0];
        Assert.Equal(-7, stats.PersistenceDataAssetImportIndex);
        Assert.Null(stats.PersistenceDataAssetTargetPath);

        ItemsMiscUnarmedCharacterWeaponAnimations anim = ItemsMiscBatchOneCatalog.AnimationArchetypes[0].CharacterWeaponAnimations;
        Assert.Equal(-1, anim.SprintSequenceImportIndex);
        Assert.Null(anim.SprintSequenceTargetPath);
        Assert.Equal(new int[] { -4 }, anim.SpawnInImportIndices);
    }
}
