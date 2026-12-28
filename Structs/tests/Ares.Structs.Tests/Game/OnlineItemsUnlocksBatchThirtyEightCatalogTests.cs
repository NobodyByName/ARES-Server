using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsUnlocksBatchThirtyEightCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_six_packages()
    {
        Assert.Equal(9, OnlineItemsUnlocksBatchThirtyEightCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchThirtyEightCatalog.ByTechnicalName.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchThirtyEightCatalog.Unlocks.Select(u => u.AssetId).Distinct().Count());
        Assert.Equal(8, OnlineItemsUnlocksBatchThirtyEightCatalog.Unlocks.Count(u => u.OnlineItemPackagePath is not null));

        foreach (OnlineItemUnlockBatchThirtyEightDefinition unlock in OnlineItemsUnlocksBatchThirtyEightCatalog.Unlocks)
        {
            Assert.Equal($"Online.Item.Unlock.{unlock.TechnicalName}", unlock.Identifier);
            Assert.Equal("ID_INVENTORY_MISSING_RECIPE", unlock.UnlockDescriptionKey);
            Assert.Null(unlock.UnlockDescriptionSource);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void Release_tags_nullable_fields_and_asset_ids_match_extraction()
    {
        OnlineItemUnlockBatchThirtyEightDefinition barrel = OnlineItemsUnlocksBatchThirtyEightCatalog.ByTechnicalName["CraftExtendedBarrel"];
        Assert.Equal(-12855733, barrel.AssetId);
        Assert.Null(barrel.OnlineItemPackagePath);
        Assert.Null(barrel.DevelopmentAvailability);
        Assert.Null(barrel.Tags);

        OnlineItemUnlockBatchThirtyEightDefinition barrel02 = OnlineItemsUnlocksBatchThirtyEightCatalog.ByTechnicalName["CraftExtendedBarrel02"];
        Assert.Equal(-151136134, barrel02.AssetId);
        Assert.Equal(2, barrel02.DevelopmentAvailability);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.1.29"], barrel02.Tags);

        OnlineItemUnlockBatchThirtyEightDefinition shotgunMag = OnlineItemsUnlocksBatchThirtyEightCatalog.ByTechnicalName["CraftExtendedShotgunMagII"];
        Assert.Equal(1237171517, shotgunMag.AssetId);
        Assert.Equal(2, shotgunMag.DevelopmentAvailability);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], shotgunMag.Tags);
    }
}
