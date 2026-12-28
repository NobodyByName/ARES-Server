using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 33 exports from <c>next-batch-online-items-21.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatchTwentyOneCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_thirty_three_exports()
    {
        Assert.Equal(33, OnlineItemsBatchTwentyOneCatalog.Exports.Length);
        Assert.Equal(25, OnlineItemsBatchTwentyOneCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        OnlineItemBatchTwentyOneExportDefinition[] complete = OnlineItemsBatchTwentyOneCatalog.Exports
            .Where(e => e.DataAssetReadComplete)
            .ToArray();
        OnlineItemBatchTwentyOneExportDefinition[] noSchema = OnlineItemsBatchTwentyOneCatalog.Exports
            .Where(e => !e.DataAssetReadComplete)
            .ToArray();

        Assert.Equal(25, complete.Length);
        Assert.Equal(8, noSchema.Length);

        Assert.All(OnlineItemsBatchTwentyOneCatalog.Exports, entry =>
        {
            Assert.True(entry.SerialSize > 0);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.UnlockDescriptionSource);
            Assert.Null(entry.TrailingUnverifiedPayload);
        });

        Assert.All(complete, entry => Assert.Null(entry.SchemaError));
        Assert.All(noSchema, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaError);
            Assert.Equal(14, entry.SerialSize);
            Assert.Null(entry.IdentifierTag);
            Assert.Null(entry.AssetId);
            Assert.Null(entry.DevelopmentAvailability);
            Assert.Null(entry.PersistenceDataAssetImportIndex);
            Assert.Null(entry.UnlockDescriptionNamespace);
            Assert.Null(entry.UnlockDescriptionKey);
            Assert.Null(entry.ShouldCelebrateUnlock);
            Assert.Null(entry.Tags);
        });
    }

    [Fact]
    public void Sofa_and_table_exports_preserve_unique_tag_and_exact_source_spellings()
    {
        OnlineItemBatchTwentyOneExportDefinition sofa3Oi = OnlineItemsBatchTwentyOneCatalog.Exports
            .Single(e => e.ExportName == "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_03_A");
        Assert.Equal(59, sofa3Oi.SerialSize);
        Assert.Equal(-7, sofa3Oi.PersistenceDataAssetImportIndex);
        Assert.Equal(2, sofa3Oi.DevelopmentAvailability);
        Assert.True(sofa3Oi.Tags.HasValue);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0", "Item.Flag.Unique"], sofa3Oi.Tags.Value);

        OnlineItemBatchTwentyOneExportDefinition[] standardOi = OnlineItemsBatchTwentyOneCatalog.Exports
            .Where(e => e.ExportName.StartsWith("DA_OI_OutpostFurnitureRecipeUnlock_", StringComparison.Ordinal) && e.ExportName != "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_03_A")
            .ToArray();
        Assert.Equal(7, standardOi.Length);
        Assert.All(standardOi, entry =>
        {
            Assert.Equal(51, entry.SerialSize);
            Assert.Equal(-7, entry.PersistenceDataAssetImportIndex);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.True(entry.Tags.HasValue);
            Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], entry.Tags.Value);
        });

        OnlineItemBatchTwentyOneExportDefinition greenGrometry = OnlineItemsBatchTwentyOneCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y300_A_Patterns_Green_Grometry");
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y300_A_Patterns_Green_Grometry", greenGrometry.IdentifierTag);
        Assert.Equal(-850996627, greenGrometry.AssetId);
    }

    [Fact]
    public void Ui_metadata_items_preserve_blueprint_keys()
    {
        OnlineItemBatchTwentyOneExportDefinition[] uiItems = OnlineItemsBatchTwentyOneCatalog.Exports
            .Where(e => e.ExportName == "UIUnlockMetaDataItem_0")
            .ToArray();
        Assert.Equal(8, uiItems.Length);
        Assert.All(uiItems, entry =>
        {
            Assert.Equal(69, entry.SerialSize);
            Assert.Equal(-8, entry.PersistenceDataAssetImportIndex);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", entry.UnlockDescriptionKey);
            Assert.Null(entry.ShouldCelebrateUnlock);
        });
    }
}
