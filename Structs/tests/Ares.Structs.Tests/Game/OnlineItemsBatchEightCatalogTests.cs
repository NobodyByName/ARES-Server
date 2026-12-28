using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 34 exports from <c>next-batch-online-items-8.json</c> and explicit nulls.</summary>
public sealed class OnlineItemsBatchEightCatalogTests
{
    [Fact]
    public void Exports_contains_twenty_five_packages_and_thirty_four_exports()
    {
        Assert.Equal(34, OnlineItemsBatchEightCatalog.Exports.Length);
        Assert.Equal(25, OnlineItemsBatchEightCatalog.Exports.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());

        OnlineItemBatchEightExportDefinition[] complete =
        [
            .. OnlineItemsBatchEightCatalog.Exports
                .Where(e => e.DataAssetReadComplete),
        ];
        OnlineItemBatchEightExportDefinition[] noSchema =
        [
            .. OnlineItemsBatchEightCatalog.Exports
                .Where(e => !e.DataAssetReadComplete),
        ];

        Assert.Equal(25, complete.Length);
        Assert.Equal(9, noSchema.Length);

        foreach (OnlineItemBatchEightExportDefinition entry in OnlineItemsBatchEightCatalog.Exports)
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
    public void Persistence_and_online_item_exports_preserve_exact_decoded_values()
    {
        OnlineItemBatchEightExportDefinition unlock12Pers = OnlineItemsBatchEightCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_Unlock_Unlock12Rounds");
        Assert.Equal("Online.Item.Unlock.Unlock12Rounds", unlock12Pers.IdentifierTag);
        Assert.Equal(1738689812, unlock12Pers.AssetId);

        OnlineItemBatchEightExportDefinition unlock10Pers = OnlineItemsBatchEightCatalog.Exports
            .Single(e => e.ExportName == "DA_Persistence_Unlock_Unlock10Rounds");
        Assert.Equal("Online.Item.Unlock.Unlock10Rounds", unlock10Pers.IdentifierTag);
        Assert.Equal(-2022071887, unlock10Pers.AssetId);

        OnlineItemBatchEightExportDefinition tetherMineOi = OnlineItemsBatchEightCatalog.Exports
            .Single(e => e.ExportName == "DA_OI_Unlock_TetherMineCraft");
        Assert.Equal(-7, tetherMineOi.PersistenceDataAssetImportIndex);
        Assert.Equal(2, tetherMineOi.DevelopmentAvailability);
        Assert.True(tetherMineOi.Tags.HasValue);
        Assert.Contains("Online.Release.2.0", tetherMineOi.Tags.Value);
    }

    [Fact]
    public void Unlock_ui_metadata_items_preserve_keys_and_celebration_flags()
    {
        OnlineItemBatchEightExportDefinition stellaUi = OnlineItemsBatchEightCatalog.Exports
            .Single(e => e is { PackagePath: "/Game/Pioneer/Online/Items/Unlocks/StellaMontis_Rounds/DA_UIMetaData_Unlock_StellaMontis_Rounds", ExportIndex: 1 });
        Assert.Equal(-8, stellaUi.PersistenceDataAssetImportIndex);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", stellaUi.UnlockDescriptionNamespace);
        Assert.Equal("ID_FRONTEND_ROUNDS_PLAYED", stellaUi.UnlockDescriptionKey);
        Assert.True(stellaUi.ShouldCelebrateUnlock);

        OnlineItemBatchEightExportDefinition snubUi = OnlineItemsBatchEightCatalog.Exports
            .Single(e => e is { PackagePath: "/Game/Pioneer/Online/Items/Unlocks/Snubnose01Craft/DA_UIMetaData_Unlock_Snubnose01Craft", ExportIndex: 1 });
        Assert.Equal(-8, snubUi.PersistenceDataAssetImportIndex);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", snubUi.UnlockDescriptionKey);
        Assert.Null(snubUi.ShouldCelebrateUnlock);
    }
}
