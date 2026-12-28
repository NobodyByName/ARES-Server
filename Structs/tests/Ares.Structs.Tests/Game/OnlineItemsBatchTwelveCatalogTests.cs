using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 33 exports from <c>next-batch-online-items-12.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatchTwelveCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_thirty_three_exports()
    {
        Assert.Equal(33, OnlineItemsBatchTwelveCatalog.Exports.Length);
        Assert.Equal(25, OnlineItemsBatchTwelveCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        OnlineItemBatchTwelveExportDefinition[] complete =
        [
            .. OnlineItemsBatchTwelveCatalog.Exports
                .Where(e => e.DataAssetReadComplete),
        ];
        OnlineItemBatchTwelveExportDefinition[] noSchema =
        [
            .. OnlineItemsBatchTwelveCatalog.Exports
                .Where(e => !e.DataAssetReadComplete),
        ];

        Assert.Equal(25, complete.Length);
        Assert.Equal(8, noSchema.Length);

        foreach (OnlineItemBatchTwelveExportDefinition entry in OnlineItemsBatchTwelveCatalog.Exports)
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
    public void Research_ascended_persistence_and_online_item_exports_preserve_decoded_values()
    {
        OnlineItemBatchTwelveExportDefinition[] oiExports =
        [
            .. OnlineItemsBatchTwelveCatalog.Exports
                .Where(e => e.ExportName.StartsWith("DA_OI_Unlock_Research_Ascended_", StringComparison.Ordinal)),
        ];
        Assert.Equal(9, oiExports.Length);
        Assert.All(oiExports, entry =>
        {
            Assert.Equal(43, entry.SerialSize);
            Assert.Equal(-7, entry.PersistenceDataAssetImportIndex);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.True(entry.Tags.HasValue);
            Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], entry.Tags.Value);
        });

        OnlineItemBatchTwelveExportDefinition increasedBurst = OnlineItemsBatchTwelveCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_Unlock_Research_Ascended_IncreasedBurst");
        Assert.Equal("Online.Item.Unlock.Research_Ascended_IncreasedBurst", increasedBurst.IdentifierTag);
        Assert.Equal(1446323924, increasedBurst.AssetId);

        OnlineItemBatchTwelveExportDefinition antiShield = OnlineItemsBatchTwelveCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_Unlock_Research_Ascended_AntiShield");
        Assert.Equal("Online.Item.Unlock.Research_Ascended_AntiShield", antiShield.IdentifierTag);
        Assert.Equal(-1449613395, antiShield.AssetId);
    }

    [Fact]
    public void Research_ascended_ui_metadata_items_preserve_step_requirement_keys()
    {
        OnlineItemBatchTwelveExportDefinition[] uiItems =
        [
            .. OnlineItemsBatchTwelveCatalog.Exports
                .Where(e => e.ExportName == "UIUnlockMetaDataItem_0"),
        ];
        Assert.Equal(8, uiItems.Length);
        Assert.All(uiItems, entry =>
        {
            Assert.Equal(82, entry.SerialSize);
            Assert.Equal(-8, entry.PersistenceDataAssetImportIndex);
            Assert.Equal("ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT", entry.UnlockDescriptionKey);
            Assert.Null(entry.ShouldCelebrateUnlock);
        });
    }
}
