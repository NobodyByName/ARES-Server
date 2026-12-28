using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch8CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch8Catalog.PackageCount);
        Assert.Equal(30, ItemsOutpostBatch8Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch8Catalog.CompleteExportCount);
        Assert.Equal(5, ItemsOutpostBatch8Catalog.UndecodedExportCount);

        Assert.Equal(10, ItemsOutpostBatch8Catalog.PersistenceEntries.Count);
        Assert.Equal(10, ItemsOutpostBatch8Catalog.FurnitureEntries.Count);
        Assert.Equal(5, ItemsOutpostBatch8Catalog.UiMetadataEntries.Count);
        Assert.Equal(5, ItemsOutpostBatch8Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch8Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch8Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch8Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch8Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch8Catalog.ExportCount,
            completeCount + ItemsOutpostBatch8Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimSpellingsAndIds()
    {
        ItemsOutpostBatch8PersistenceEntry greenGrometry = ItemsOutpostBatch8Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_Sofa_01_Y150_A_Patterns_Green_Grometry_Persistence");
        Assert.Equal("Online.Outpost.Furniture.Res_Sofa_01_Y150_A_Patterns_Green_Grometry", greenGrometry.IdentifierTagName);
        Assert.Equal(2043518144, greenGrometry.AssetId);

        ItemsOutpostBatch8PersistenceEntry closet = ItemsOutpostBatch8Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Res_Closet_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.SM_Res_Closet_01_A", closet.IdentifierTagName);
        Assert.Equal(-1997972866, closet.AssetId);

        ItemsOutpostBatch8PersistenceEntry piano = ItemsOutpostBatch8Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Res_Piano_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.Res_Piano_01_A", piano.IdentifierTagName);
        Assert.Equal(868114690, piano.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsOverridesMaterialsAndNullAbsentValues()
    {
        Assert.All(ItemsOutpostBatch8Catalog.FurnitureEntries, entry =>
        {
            Assert.NotNull(entry.MeshPath);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        ItemsOutpostBatch8FurnitureEntry closet = ItemsOutpostBatch8Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_Closet_01_A");
        Assert.Equal(7, closet.Slots.Count);
        Assert.True(closet.OverrideSlotCameraTransformFlag);
        Assert.NotNull(closet.OverrideSlotCameraTransform);

        ItemsOutpostBatch8FurnitureEntry piano = ItemsOutpostBatch8Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_Piano_01_A");
        Assert.Equal(3, piano.Slots.Count);
        Assert.True(piano.OverrideSlotCameraTransformFlag);
        Assert.NotNull(piano.OverrideSlotCameraTransform);

        ItemsOutpostBatch8FurnitureEntry ceilingLamp = ItemsOutpostBatch8Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_CeilingLamp_01_A");
        Assert.Empty(ceilingLamp.Slots);
        Assert.Null(ceilingLamp.OverrideSlotCameraTransformFlag);
        Assert.Null(ceilingLamp.OverrideSlotCameraTransform);

        Assert.Equal(5, ItemsOutpostBatch8Catalog.FurnitureEntries.Count(e => e.MaterialOverrides.Count == 1));
        Assert.All(
            ItemsOutpostBatch8Catalog.FurnitureEntries.Where(e => e.AssetName.Contains("Res_Sofa_01_Y150_A", StringComparison.Ordinal)),
            sofa =>
            {
                Assert.Equal(2, sofa.Slots.Count);
                Assert.NotNull(sofa.OffsetTransform);
                Assert.NotNull(sofa.AnimationOffset);
                Assert.NotNull(sofa.CharacterAnimationsPath);
                Assert.Single(sofa.MaterialOverrides);
            });
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndEmptySourcesAsNull()
    {
        Assert.All(ItemsOutpostBatch8Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
            Assert.NotNull(entry.IconPath);
        });

        ItemsOutpostBatch8UiMetadataEntry piano = ItemsOutpostBatch8Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Res_Piano_01_A");
        Assert.Equal(5, piano.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Furniture.Decoration", piano.DisplayTags);

        ItemsOutpostBatch8UiMetadataEntry drawerMed = ItemsOutpostBatch8Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Res_DrawerMedical_01_A");
        Assert.Equal(2, drawerMed.QualityLevel);
        Assert.Contains("UI.ItemClassification.Category.Furniture.Storage", drawerMed.DisplayTags);
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch8Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
