using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsUnlocksBatchTenCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsUnlocksBatchTenCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchTenCatalog.ByTechnicalName.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchTenCatalog.Unlocks.Select(u => u.AssetId).Distinct().Count());

        foreach (OnlineItemUnlockBatchTenDefinition unlock in OnlineItemsUnlocksBatchTenCatalog.Unlocks)
        {
            Assert.Equal($"Online.Item.Unlock.{unlock.TechnicalName}", unlock.Identifier);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }

        Assert.Equal(8, OnlineItemsUnlocksBatchTenCatalog.Unlocks.Count(u => u.OnlineItemPackagePath is not null));
        Assert.Equal(8, OnlineItemsUnlocksBatchTenCatalog.Unlocks.Count(u => u.UiMetaDataPackagePath is not null));
    }

    [Fact]
    public void Nullable_fields_and_asset_ids_match_extraction()
    {
        OnlineItemUnlockBatchTenDefinition snubnose = OnlineItemsUnlocksBatchTenCatalog.ByTechnicalName["Snubnose01Craft"];
        Assert.Equal(-487031458, snubnose.AssetId);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"], snubnose.Tags);
        Assert.Null(snubnose.UiMetaDataPackagePath);
        Assert.Null(snubnose.ShouldCelebrateUnlock);
        Assert.Null(snubnose.UnlockDescriptionKey);

        OnlineItemUnlockBatchTenDefinition riven = OnlineItemsUnlocksBatchTenCatalog.ByTechnicalName["RivenTidesRounds"];
        Assert.Equal(-990509864, riven.AssetId);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.26"], riven.Tags);
        Assert.True(riven.ShouldCelebrateUnlock);
        Assert.Equal("ID_FRONTEND_ROUNDS_PLAYED", riven.UnlockDescriptionKey);

        OnlineItemUnlockBatchTenDefinition ramping = OnlineItemsUnlocksBatchTenCatalog.ByTechnicalName["Research_Ascended_RampingDamage"];
        Assert.Equal(819811771, ramping.AssetId);
        Assert.Null(ramping.OnlineItemPackagePath);
        Assert.Null(ramping.DevelopmentAvailability);
        Assert.Null(ramping.Tags);
        Assert.Null(ramping.ShouldCelebrateUnlock);
        Assert.Equal("ID_CHAMBERSTATIONS_RESEARCH_STATION_STEP_REQUIREMENT", ramping.UnlockDescriptionKey);
    }
}
