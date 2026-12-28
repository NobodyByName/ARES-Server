using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsUnlocksBatchTwentyNineCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsUnlocksBatchTwentyNineCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchTwentyNineCatalog.ByTechnicalName.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchTwentyNineCatalog.Unlocks.Select(u => u.AssetId).Distinct().Count());
        Assert.Equal(8, OnlineItemsUnlocksBatchTwentyNineCatalog.Unlocks.Count(u => u.OnlineItemPackagePath is not null));
        Assert.Equal(8, OnlineItemsUnlocksBatchTwentyNineCatalog.Unlocks.Count(u => u.UiMetaDataPackagePath is not null));

        foreach (OnlineItemUnlockBatchTwentyNineDefinition unlock in OnlineItemsUnlocksBatchTwentyNineCatalog.Unlocks)
        {
            Assert.Equal($"Online.Item.Unlock.{unlock.TechnicalName}", unlock.Identifier);
            Assert.Null(unlock.UnlockDescriptionSource);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }
    }

    [Fact]
    public void Nullable_fields_tags_and_asset_ids_match_extraction()
    {
        OnlineItemUnlockBatchTwentyNineDefinition silencer = OnlineItemsUnlocksBatchTwentyNineCatalog.ByTechnicalName["CraftSilencerI"];
        Assert.Equal(-1010295066, silencer.AssetId);
        Assert.Equal(2, silencer.DevelopmentAvailability);
        Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.Base"], silencer.Tags);
        Assert.Null(silencer.UiMetaDataPackagePath);
        Assert.Null(silencer.UnlockDescriptionKey);

        OnlineItemUnlockBatchTwentyNineDefinition showstopper = OnlineItemsUnlocksBatchTwentyNineCatalog.ByTechnicalName["CraftShowstopper"];
        Assert.Equal(466149401, showstopper.AssetId);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", showstopper.UnlockDescriptionKey);

        OnlineItemUnlockBatchTwentyNineDefinition flare = OnlineItemsUnlocksBatchTwentyNineCatalog.ByTechnicalName["CraftRemoteRaiderFlare"];
        Assert.Equal(123865075, flare.AssetId);
        Assert.Null(flare.OnlineItemPackagePath);
        Assert.Null(flare.DevelopmentAvailability);
        Assert.Null(flare.Tags);
        Assert.Equal("ID_INVENTORY_MISSING_RECIPE", flare.UnlockDescriptionKey);
    }
}
