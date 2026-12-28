using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsUnlocksBatchSixCatalogTests
{
    [Fact]
    public void Catalog_contains_the_nine_unlock_entries_covering_twenty_five_packages()
    {
        Assert.Equal(9, OnlineItemsUnlocksBatchSixCatalog.Unlocks.Count);
        Assert.Equal(9, OnlineItemsUnlocksBatchSixCatalog.ByTechnicalName.Count);

        foreach (OnlineItemUnlockBatchSixDefinition unlock in OnlineItemsUnlocksBatchSixCatalog.Unlocks)
        {
            Assert.Equal(2, unlock.DevelopmentAvailability);
            Assert.Equal(["Item.Flag.Unlock", "Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"], unlock.Tags);
            Assert.Null(unlock.PersistenceDataAssetPath);
        }

        OnlineItemUnlockBatchSixDefinition unlock9 = OnlineItemsUnlocksBatchSixCatalog.ByTechnicalName["Unlock9Rounds"];
        Assert.Null(unlock9.PersistencePackagePath);
        Assert.Null(unlock9.Identifier);
        Assert.Null(unlock9.AssetId);
        Assert.Null(unlock9.UiMetaDataPackagePath);
        Assert.Null(unlock9.UnlockDescriptionTable);
        Assert.Null(unlock9.UnlockDescriptionKey);
    }

    [Fact]
    public void Persistence_asset_ids_and_ui_metadata_match_extraction()
    {
        (string Name, int AssetId)[] expected =
        [
            ("Unlock8Rounds", -654814578),
            ("Unlock7Rounds", 702257828),
            ("Unlock6Rounds", -1663566435),
            ("Unlock5Rounds", -1356312230),
            ("Unlock4Rounds", 1632907849),
            ("Unlock3Rounds", -294046270),
            ("Unlock2Rounds", 838464867),
            ("Unlock1Round", -725866263),
        ];

        foreach ((string name, int assetId) in expected)
        {
            OnlineItemUnlockBatchSixDefinition unlock = OnlineItemsUnlocksBatchSixCatalog.ByTechnicalName[name];
            Assert.Equal($"Online.Item.Unlock.{name}", unlock.Identifier);
            Assert.Equal(assetId, unlock.AssetId);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend", unlock.UnlockDescriptionTable);
            Assert.Equal("ID_FRONTEND_ROUNDS_PLAYED", unlock.UnlockDescriptionKey);
        }
    }
}
