using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted outpost item packages (33 exports) in batch 12.</summary>
public sealed class ItemsOutpostBatchTwelveCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(9, ItemsOutpostBatchTwelveCatalog.PersistenceEntries.Length);
        Assert.Equal(8, ItemsOutpostBatchTwelveCatalog.UiMetaDataEntries.Length);
        Assert.Equal(8, ItemsOutpostBatchTwelveCatalog.FurnitureEntries.Length);

        HashSet<string> allPackages = ItemsOutpostBatchTwelveCatalog.PersistenceEntries
            .Select(static x => x.DataAssetPackage)
            .Concat(ItemsOutpostBatchTwelveCatalog.UiMetaDataEntries.Select(static x => x.DataAssetPackage))
            .Concat(ItemsOutpostBatchTwelveCatalog.FurnitureEntries.Select(static x => x.DataAssetPackage))
            .ToHashSet(StringComparer.Ordinal);
        Assert.Equal(25, allPackages.Count);
    }

    [Fact]
    public void UiMetaDataEntriesPreserveUndecodedNullsAndOptionalQualityLevel()
    {
        Assert.All(
            ItemsOutpostBatchTwelveCatalog.UiMetaDataEntries,
            static item =>
            {
                Assert.Null(item.OuterMetaData);
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.NotNull(item.PersistenceDataAssetImport);
            });

        ItemsOutpostBatch12UiMetaDataDefinition weaponDisplayA = ItemsOutpostBatchTwelveCatalog.UiMetaDataEntries
            .Single(static x => x.Name == "DA_UIMetaData_OutpostFurniture_WeaponDisplay_01_A");
        Assert.Null(weaponDisplayA.QualityLevel);

        ItemsOutpostBatch12UiMetaDataDefinition wardrobeB = ItemsOutpostBatchTwelveCatalog.UiMetaDataEntries
            .Single(static x => x.Name == "DA_UIMetaData_OutpostFurniture_Wardrobe_01_B");
        Assert.Equal(1, wardrobeB.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_WARDROBE_01_B", wardrobeB.DisplayNameKey);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsActorClassesAndUnresolvedImportNulls()
    {
        Assert.All(
            ItemsOutpostBatchTwelveCatalog.FurnitureEntries,
            static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.NotNull(item.PersistenceDataAssetImport);
                if (item.Slots.HasValue)
                {
                    Assert.All(item.Slots.Value, static slot => Assert.Null(slot.SlotDataAssetPath));
                }
            });

        ItemsOutpostBatch12FurnitureDefinition wardrobeB = ItemsOutpostBatchTwelveCatalog.FurnitureEntries
            .Single(static x => x.Name == "DA_OutpostFurniture_Wardrobe_01_B");
        Assert.Equal(1, wardrobeB.ItemType);
        Assert.NotNull(wardrobeB.ActorClassPath);
        Assert.Null(wardrobeB.MeshPath);
        Assert.Equal(new ItemsOutpostBatch12Vector3(-15, 0, 0), wardrobeB.OffsetTranslation);

        ItemsOutpostBatch12FurnitureDefinition weaponDisplayC = ItemsOutpostBatchTwelveCatalog.FurnitureEntries
            .Single(static x => x.Name == "DA_OutpostFurniture_WeaponDisplay_01_C");
        Assert.False(weaponDisplayC.AutomaticallyCalculateSizeTags);
        Assert.NotNull(weaponDisplayC.Slots);
        Assert.Equal(4, weaponDisplayC.Slots.Value.Length);
        Assert.Equal(-5, weaponDisplayC.Slots.Value[0].SlotDataAssetImport);
        Assert.Equal(new ItemsOutpostBatch12Rotator(0, -90, 90), weaponDisplayC.Slots.Value[0].Rotation);
    }
}
