using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch9CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch9Catalog.PackageCount);
        Assert.Equal(36, ItemsOutpostBatch9Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch9Catalog.CompleteExportCount);
        Assert.Equal(11, ItemsOutpostBatch9Catalog.UndecodedExportCount);

        Assert.Equal(7, ItemsOutpostBatch9Catalog.PersistenceEntries.Count);
        Assert.Equal(7, ItemsOutpostBatch9Catalog.FurnitureEntries.Count);
        Assert.Equal(11, ItemsOutpostBatch9Catalog.UiMetadataEntries.Count);
        Assert.Equal(11, ItemsOutpostBatch9Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch9Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch9Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch9Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch9Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch9Catalog.ExportCount,
            completeCount + ItemsOutpostBatch9Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimSpellingsAndIds()
    {
        ItemsOutpostBatch9PersistenceEntry greenGrometry = ItemsOutpostBatch9Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_Sofa_01_Y300_A_Patterns_Green_Grometry_Persistence");
        Assert.Equal("Online.Outpost.Furniture.Res_Sofa_01_Y300_A_Patterns_Green_Grometry", greenGrometry.IdentifierTagName);
        Assert.Equal(-434119966, greenGrometry.AssetId);

        ItemsOutpostBatch9PersistenceEntry tvUnit = ItemsOutpostBatch9Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Res_TvUnit_01_A");
        Assert.Equal("Online.Item.OutpostFurniture.SM_Res_TvUnit_01_A", tvUnit.IdentifierTagName);
        Assert.Equal(1635523061, tvUnit.AssetId);

        ItemsOutpostBatch9PersistenceEntry sofa03 = ItemsOutpostBatch9Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Res_Sofa_03_A");
        Assert.Equal("Online.Item.OutpostFurniture.Res_Sofa_03_A", sofa03.IdentifierTagName);
        Assert.Equal(1457589142, sofa03.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsMaterialsAndNullAbsentValues()
    {
        Assert.All(ItemsOutpostBatch9Catalog.FurnitureEntries, entry =>
        {
            Assert.NotNull(entry.OffsetTransform);
            Assert.NotNull(entry.SlotAlignment);
            Assert.NotNull(entry.RandomYawRange);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        Assert.All(
            ItemsOutpostBatch9Catalog.FurnitureEntries.Where(e => e.AssetName.Contains("Res_Sofa_01_Y300_A", StringComparison.Ordinal)),
            sofa =>
            {
                Assert.Null(sofa.ItemType);
                Assert.NotNull(sofa.MeshPath);
                Assert.Null(sofa.ActorClassPath);
                Assert.Single(sofa.MaterialOverrides);
                Assert.Equal(4, sofa.Slots.Count);
                Assert.NotNull(sofa.AnimationOffset);
                Assert.NotNull(sofa.CharacterAnimationsPath);
            });

        ItemsOutpostBatch9FurnitureEntry sofa03 = ItemsOutpostBatch9Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_Sofa_03_A");
        Assert.NotNull(sofa03.MeshPath);
        Assert.Empty(sofa03.Slots);
        Assert.NotNull(sofa03.AnimationOffset);
        Assert.NotNull(sofa03.CharacterAnimationsPath);

        ItemsOutpostBatch9FurnitureEntry tvUnit = ItemsOutpostBatch9Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Res_TvUnit_01_A");
        Assert.Equal(1, tvUnit.ItemType);
        Assert.Null(tvUnit.MeshPath);
        Assert.NotNull(tvUnit.ActorClassPath);
        Assert.Equal(2, tvUnit.Slots.Count);
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndEmptySourcesAsNull()
    {
        Assert.All(ItemsOutpostBatch9Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
            Assert.NotNull(entry.IconPath);
            Assert.Contains("UI.ItemClassification.Category.Furniture.Seating", entry.DisplayTags);
        });

        ItemsOutpostBatch9UiMetadataEntry y150Base = ItemsOutpostBatch9Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Res_Sofa_01_Y150_A");
        Assert.Equal(2, y150Base.QualityLevel);

        ItemsOutpostBatch9UiMetadataEntry sofa03 = ItemsOutpostBatch9Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Res_Sofa_03_A");
        Assert.Equal(4, sofa03.QualityLevel);

        Assert.Equal(9, ItemsOutpostBatch9Catalog.UiMetadataEntries.Count(e => e.QualityLevel == 3));
        Assert.Contains(
            ItemsOutpostBatch9Catalog.UiMetadataEntries,
            e => e.AssetName == "DA_UIMetaData_Outpost_Res_Sofa_01_Y150_A_Patterns_Green_Grometry");
        Assert.Contains(
            ItemsOutpostBatch9Catalog.UiMetadataEntries,
            e => e.AssetName == "DA_UIMetaData_Outpost_Res_Sofa_01_Y300_A_Patterns_Green_Grometry");
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch9Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
