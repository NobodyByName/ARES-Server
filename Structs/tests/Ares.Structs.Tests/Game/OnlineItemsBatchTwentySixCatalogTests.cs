using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatchTwentySixCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_nine_extracted_packages()
    {
        Assert.Equal(9, OnlineItemsBatchTwentySixCatalog.PersistenceAssets.Length);
        foreach (OnlineItemBatchTwentySixPersistenceDefinition asset in OnlineItemsBatchTwentySixCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.StartsWith("Online.Item.Unlock.OutpostFurniture.", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
        }
    }

    [Fact]
    public void Online_item_assets_match_all_eight_extracted_packages_and_leave_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchTwentySixCatalog.OnlineItemAssets.Length);
        Assert.DoesNotContain(
            OnlineItemsBatchTwentySixCatalog.OnlineItemAssets,
            a => a.Name.Contains("Sofa_01_A", StringComparison.Ordinal));
        foreach (OnlineItemBatchTwentySixItemDefinition asset in OnlineItemsBatchTwentySixCatalog.OnlineItemAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotEmpty(asset.Tags);
        }
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_unresolved_refs_and_empty_source_null()
    {
        Assert.Equal(8, OnlineItemsBatchTwentySixCatalog.UiMetaDataAssets.Length);
        Assert.DoesNotContain(
            OnlineItemsBatchTwentySixCatalog.UiMetaDataAssets,
            a => a.Name.Contains("Wardrobe_01_C", StringComparison.Ordinal));
        foreach (OnlineItemBatchTwentySixUiMetaDataDefinition asset in OnlineItemsBatchTwentySixCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.UnlockDescriptionKey);
            Assert.Null(asset.UnlockDescriptionSource);
        }
    }
}
