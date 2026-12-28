using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch2CatalogTests
{
    private const string ExpectedUiMetaDataError =
        "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    [Fact]
    public void PersistenceEntries_PreserveAllThirteenVerbatimTagsAndAssetIds()
    {
        IReadOnlyList<SalvageItemPersistenceBatch2Entry> entries =
            ItemsSalvageBatch2Catalog.PersistenceEntries;

        Assert.Equal(13, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        HashSet<string> tags = new(StringComparer.Ordinal);
        HashSet<int> assetIds = new();

        foreach (SalvageItemPersistenceBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.AssetPath, StringComparison.OrdinalIgnoreCase);
            Assert.StartsWith("Online.Item.Salvage.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
            Assert.True(tags.Add(entry.IdentifierTag));
            Assert.True(assetIds.Add(entry.AssetId));
        }

        Assert.Equal(
            "Online.Item.Salvage.AscensionMaterial1",
            ItemsSalvageBatch2Catalog.PersistenceAscensionMaterial1.IdentifierTag);
        Assert.Equal(-262336922, ItemsSalvageBatch2Catalog.PersistenceAscensionMaterial1.AssetId);
        Assert.Equal(
            "Online.Item.Salvage.BlueGateUtilityKey3",
            ItemsSalvageBatch2Catalog.PersistenceBlueGateUtilityKey3.IdentifierTag);
        Assert.Equal(-844032381, ItemsSalvageBatch2Catalog.PersistenceBlueGateUtilityKey3.AssetId);
        Assert.Equal(1328830526, ItemsSalvageBatch2Catalog.PersistenceBellows.AssetId);
    }

    [Fact]
    public void UiMetaDataEntries_PreserveDecodedKeysAndNullUndecodedOrAbsentFields()
    {
        IReadOnlyList<SalvageItemUiMetaDataBatch2Entry> entries =
            ItemsSalvageBatch2Catalog.UiMetaDataEntries;

        Assert.Equal(12, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);

        foreach (SalvageItemUiMetaDataBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Equal(ExpectedUiMetaDataError, entry.OuterDecodeError);
            Assert.False(string.IsNullOrWhiteSpace(entry.ItemNameKey));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptionKey));
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
        }

        Assert.Null(ItemsSalvageBatch2Catalog.UiMetaDataBlizzardKeyItemExpired.QualityLevel);
        Assert.Equal(
            "ID_ITEMNAMES_BLIZZARD_KEY_ITEM_EXPIRED",
            ItemsSalvageBatch2Catalog.UiMetaDataBlizzardKeyItemExpired.ItemNameKey);
        Assert.Equal(
            "ID_ITEMNAMES_BLUE_GATE_CONFISCATION_ROOM_KEY",
            ItemsSalvageBatch2Catalog.UiMetaDataBlueGateUtilityKey1.ItemNameKey);
        Assert.Equal(4, ItemsSalvageBatch2Catalog.UiMetaDataBlueGateUtilityKey1.QualityLevel);
    }
}
