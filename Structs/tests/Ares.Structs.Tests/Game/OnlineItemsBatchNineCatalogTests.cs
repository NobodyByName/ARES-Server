using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatchNineCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_nine_extracted_packages()
    {
        Assert.Equal(9, OnlineItemsBatchNineCatalog.PersistenceAssets.Length);
        foreach (OnlineItemBatchNinePersistenceDefinition asset in OnlineItemsBatchNineCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.StartsWith("Online.Item.Unlock.OutpostFurniture.", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
        }
    }

    [Fact]
    public void Online_item_assets_match_all_eight_extracted_packages_and_leave_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchNineCatalog.OnlineItemAssets.Length);
        foreach (OnlineItemBatchNineItemDefinition asset in OnlineItemsBatchNineCatalog.OnlineItemAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotEmpty(asset.Tags);
        }
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_and_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchNineCatalog.UiMetaDataAssets.Length);
        foreach (OnlineItemBatchNineUiMetaDataDefinition asset in OnlineItemsBatchNineCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.UnlockDescriptionKey);
        }
    }
}
