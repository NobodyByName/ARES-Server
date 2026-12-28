using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsGeneratedBatch2CatalogTests
{
    private const string ExpectedUiMetaDataError =
        "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    [Fact]
    public void PersistenceEntries_PreserveAllFourteenVerbatimTagsAndAssetIds()
    {
        IReadOnlyList<GeneratedItemPersistenceBatch2Entry> entries =
            ItemsGeneratedBatch2Catalog.PersistenceEntries;

        Assert.Equal(14, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        HashSet<string> tags = new(StringComparer.Ordinal);
        HashSet<int> assetIds = new();

        foreach (GeneratedItemPersistenceBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/Items/_Generated_/", entry.AssetPath, StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith("Online.Item.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
            Assert.True(tags.Add(entry.IdentifierTag));
            Assert.True(assetIds.Add(entry.AssetId));
        }

        Assert.Equal(
            "Online.Item.Payload.Launcher.ImpactGrenade_Small",
            ItemsGeneratedBatch2Catalog.PersistenceImpactExplosionSmall.IdentifierTag);
        Assert.Equal(1354735086, ItemsGeneratedBatch2Catalog.PersistenceImpactExplosionSmall.AssetId);
        Assert.Equal(
            "Online.Item.Misc.Salvage_GoldenBurgerman",
            ItemsGeneratedBatch2Catalog.PersistenceSalvageGoldenBurgerman.IdentifierTag);
        Assert.Equal(634481484, ItemsGeneratedBatch2Catalog.PersistenceSalvageGoldenBurgerman.AssetId);
        Assert.Equal(
            "Online.Item.Gadget.Consumable.HealthPack_01",
            ItemsGeneratedBatch2Catalog.PersistenceHealthPack01.IdentifierTag);
        Assert.Equal(2041238290, ItemsGeneratedBatch2Catalog.PersistenceHealthPack01.AssetId);
    }

    [Fact]
    public void UiMetaDataEntries_PreserveDecodedFieldsAndNullUndecodedFields()
    {
        IReadOnlyList<GeneratedItemUiMetaDataBatch2Entry> entries =
            ItemsGeneratedBatch2Catalog.UiMetaDataEntries;

        Assert.Equal(2, entries.Count);

        foreach (GeneratedItemUiMetaDataBatch2Entry entry in entries)
        {
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Equal(ExpectedUiMetaDataError, entry.OuterDecodeError);
        }

        GeneratedItemUiMetaDataBatch2Entry gadget =
            ItemsGeneratedBatch2Catalog.UiMetaDataKineticLeapGadget;
        Assert.Equal("UIGameplayItemMetaDataItem_4", gadget.InnerExportName);
        Assert.Equal("ID_COMMON_DEPRECATED_DATA", gadget.ItemNameKey);
        Assert.Equal("ID_COMMON_DEPRECATED_DATA", gadget.DescriptionKey);
        Assert.Equal(1, gadget.QualityLevel);
        Assert.NotNull(gadget.DisplayTags);
        Assert.Contains("UI.ItemClassification.Category.Gadget", gadget.DisplayTags);
        Assert.NotNull(gadget.IconPath);

        GeneratedItemUiMetaDataBatch2Entry stats =
            ItemsGeneratedBatch2Catalog.UiMetaDataKineticLeapGadgetStats;
        Assert.Equal("UIStatsMetaDataItem_4", stats.InnerExportName);
        Assert.Null(stats.ItemNameKey);
        Assert.Null(stats.DescriptionKey);
        Assert.Null(stats.QualityLevel);
        Assert.Null(stats.DisplayTags);
        Assert.Null(stats.IconPath);
        Assert.Null(stats.BigIconPath);
    }
}
