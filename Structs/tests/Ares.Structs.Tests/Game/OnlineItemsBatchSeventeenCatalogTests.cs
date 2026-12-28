using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 34 exports from <c>next-batch-online-items-17.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatchSeventeenCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_thirty_four_exports()
    {
        Assert.Equal(34, OnlineItemsBatchSeventeenCatalog.Exports.Length);
        Assert.Equal(25, OnlineItemsBatchSeventeenCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        OnlineItemBatchSeventeenExportDefinition[] complete =
        [
            .. OnlineItemsBatchSeventeenCatalog.Exports
                .Where(e => e.DataAssetReadComplete),
        ];
        OnlineItemBatchSeventeenExportDefinition[] noSchema =
        [
            .. OnlineItemsBatchSeventeenCatalog.Exports
                .Where(e => !e.DataAssetReadComplete),
        ];

        Assert.Equal(25, complete.Length);
        Assert.Equal(9, noSchema.Length);

        foreach (OnlineItemBatchSeventeenExportDefinition entry in OnlineItemsBatchSeventeenCatalog.Exports)
        {
            Assert.True(entry.SerialSize > 0);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.UnlockDescriptionSource);
            Assert.Null(entry.TrailingUnverifiedPayload);
        }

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
    public void Outpost_furniture_persistence_and_online_item_exports_preserve_decoded_values()
    {
        OnlineItemBatchSeventeenExportDefinition[] oiExports =
        [
            .. OnlineItemsBatchSeventeenCatalog.Exports
                .Where(e => e.ExportName.StartsWith("DA_OI_OutpostFurnitureRecipeUnlock_", StringComparison.Ordinal)),
        ];
        Assert.Equal(8, oiExports.Length);
        Assert.All(oiExports, entry =>
        {
            Assert.Equal(51, entry.SerialSize);
            Assert.Equal(-7, entry.PersistenceDataAssetImportIndex);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.True(entry.Tags.HasValue);
            Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Outpost.ItemType.Unlock", "Online.Release.2.0"], entry.Tags.Value);
        });

        OnlineItemBatchSeventeenExportDefinition shelves1 = OnlineItemsBatchSeventeenCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_OutpostFurnitureRecipeUnlock_RaiderDen_Shelves_01");
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.RaiderDen_Shelves_01", shelves1.IdentifierTag);
        Assert.Equal(1222318452, shelves1.AssetId);

        OnlineItemBatchSeventeenExportDefinition chair3 = OnlineItemsBatchSeventeenCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Chair_03_A");
        Assert.Equal("Online.Item.Unlock.OutpostFurniture.Res_Chair_03_A", chair3.IdentifierTag);
        Assert.Equal(-1218820991, chair3.AssetId);
    }

    [Fact]
    public void Outpost_furniture_ui_metadata_items_preserve_blueprint_keys()
    {
        OnlineItemBatchSeventeenExportDefinition[] uiItems =
        [
            .. OnlineItemsBatchSeventeenCatalog.Exports
                .Where(e => e.ExportName == "UIUnlockMetaDataItem_0"),
        ];
        Assert.Equal(9, uiItems.Length);
        Assert.All(uiItems, entry =>
        {
            Assert.Equal(69, entry.SerialSize);
            Assert.Equal(-8, entry.PersistenceDataAssetImportIndex);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", entry.UnlockDescriptionKey);
            Assert.Null(entry.ShouldCelebrateUnlock);
        });
    }
}
