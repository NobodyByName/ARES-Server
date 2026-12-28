using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsWeaponModBatch2CatalogTests
{
    private const string ExpectedUiMetaDataError =
        "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    [Fact]
    public void PersistenceEntries_ContainAllEightExtractedEntries()
    {
        IReadOnlyList<WeaponModPersistenceBatch2Entry> entries =
            ItemsWeaponModBatch2Catalog.PersistenceEntries;

        Assert.Equal(8, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);
        HashSet<string> tags = new(StringComparer.Ordinal);
        HashSet<int> assetIds = new();

        foreach (WeaponModPersistenceBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetPath));
            Assert.StartsWith("/Game/Pioneer/Items/WeaponMod/", entry.AssetPath, StringComparison.Ordinal);
            Assert.StartsWith("Online.Item.WeaponMod.", entry.IdentifierTag, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
            Assert.True(tags.Add(entry.IdentifierTag));
            Assert.True(assetIds.Add(entry.AssetId));
        }

        Assert.Equal(
            "Online.Item.WeaponMod.UnderBarrel_FoldableGrip_01",
            ItemsWeaponModBatch2Catalog.PersistenceUnderBarrelHorizontalGrip01.IdentifierTag);
        Assert.Equal(
            1013182792,
            ItemsWeaponModBatch2Catalog.PersistenceUnderBarrelHorizontalGrip01.AssetId);
        Assert.Equal(
            -2130292638,
            ItemsWeaponModBatch2Catalog.PersistenceTechProjectileSplitter.AssetId);
    }

    [Fact]
    public void UiMetaDataEntries_PreserveVerbatimKeysAndNullUnresolvedFields()
    {
        IReadOnlyList<WeaponModUiMetaDataBatch2Entry> entries =
            ItemsWeaponModBatch2Catalog.UiMetaDataEntries;

        Assert.Equal(8, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);

        foreach (WeaponModUiMetaDataBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetPath));
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Equal(ExpectedUiMetaDataError, entry.OuterDecodeError);
            Assert.False(string.IsNullOrWhiteSpace(entry.ItemNameNamespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.ItemNameKey));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptionNamespace));
            Assert.False(string.IsNullOrWhiteSpace(entry.DescriptionKey));
            Assert.True(entry.QualityLevel >= 1);
            Assert.True(entry.EffectCount >= 0);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
        }

        WeaponModUiMetaDataBatch2Entry horizontal =
            ItemsWeaponModBatch2Catalog.UiMetaDataUnderBarrelHorizontalGrip01;
        Assert.Equal("ID_ITEMNAMES_FIREARMMODS_HORIZONTAL_GRIP", horizontal.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_UNDERBARREL_FOLDABLEGRIP_01", horizontal.DescriptionKey);
        Assert.Equal(4, horizontal.QualityLevel);
        Assert.Equal(3, horizontal.EffectCount);

        WeaponModUiMetaDataBatch2Entry splitter =
            ItemsWeaponModBatch2Catalog.UiMetaDataTechProjectileSplitter;
        Assert.Equal("ID_ITEMNAMES_FIREARMMODS_ANVIL_SPLITTER_LEGACY_ALT1", splitter.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_TECH_PROJECTILESPLITTER_LEGACY", splitter.DescriptionKey);
        Assert.Equal(5, splitter.QualityLevel);
        Assert.Equal(0, splitter.EffectCount);
    }

    [Fact]
    public void VisualEntries_ContainAllNineExtractedEntries()
    {
        IReadOnlyList<WeaponModVisualBatch2Entry> entries =
            ItemsWeaponModBatch2Catalog.VisualEntries;

        Assert.Equal(9, entries.Count);

        HashSet<string> packageNames = new(StringComparer.Ordinal);
        HashSet<string> assetPaths = new(StringComparer.Ordinal);

        foreach (WeaponModVisualBatch2Entry entry in entries)
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.PackageName));
            Assert.StartsWith("/Game/Pioneer/Items/WeaponMod/", entry.AssetPath, StringComparison.Ordinal);
            Assert.True(packageNames.Add(entry.PackageName));
            Assert.True(assetPaths.Add(entry.AssetPath));
        }

        Assert.Equal(
            "DA_Visual_WeaponMod_Stock_Stable_03",
            ItemsWeaponModBatch2Catalog.VisualStockStable03.PackageName);
    }
}
