using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatchFourCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_nine_extracted_packages()
    {
        Assert.Equal(9, OnlineItemsBatchFourCatalog.PersistenceAssets.Length);
        foreach (OnlineItemBatchFourPersistenceDefinition asset in OnlineItemsBatchFourCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.StartsWith("Online.Item.Unlock.", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
        }
    }

    [Fact]
    public void Online_item_assets_match_all_eight_extracted_packages_and_leave_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchFourCatalog.OnlineItemAssets.Length);
        int withRequiredLevel = 0;
        foreach (OnlineItemBatchFourItemDefinition asset in OnlineItemsBatchFourCatalog.OnlineItemAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotEmpty(asset.Tags);
            if (asset.RequiredLevel is not null)
            {
                withRequiredLevel++;
            }
        }

        Assert.Equal(2, withRequiredLevel);
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_and_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchFourCatalog.UiMetaDataAssets.Length);
        int celebrating = 0;
        foreach (OnlineItemBatchFourUiMetaDataDefinition asset in OnlineItemsBatchFourCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.UnlockDescriptionKey);
            if (asset.ShouldCelebrateUnlock == true)
            {
                celebrating++;
            }
        }

        Assert.Equal(5, celebrating);
    }
}
