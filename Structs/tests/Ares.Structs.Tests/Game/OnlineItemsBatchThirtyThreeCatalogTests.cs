using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatchThirtyThreeCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_eight_extracted_packages()
    {
        Assert.Equal(8, OnlineItemsBatchThirtyThreeCatalog.PersistenceAssets.Length);
        Assert.DoesNotContain(
            OnlineItemsBatchThirtyThreeCatalog.PersistenceAssets,
            a => a.Name.Contains("CraftLightweightStock", StringComparison.Ordinal));
        foreach (OnlineItemBatchThirtyThreePersistenceDefinition asset in OnlineItemsBatchThirtyThreeCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/Unlocks/", asset.PackagePath);
            Assert.StartsWith("Online.Item.Unlock.", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
        }
    }

    [Fact]
    public void Online_item_assets_match_all_eight_extracted_packages_and_leave_unresolved_refs_null()
    {
        Assert.Equal(8, OnlineItemsBatchThirtyThreeCatalog.OnlineItemAssets.Length);
        Assert.DoesNotContain(
            OnlineItemsBatchThirtyThreeCatalog.OnlineItemAssets,
            a => a.Name.Contains("CraftLightweightStock", StringComparison.Ordinal));
        foreach (OnlineItemBatchThirtyThreeItemDefinition asset in OnlineItemsBatchThirtyThreeCatalog.OnlineItemAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/Unlocks/", asset.PackagePath);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotEmpty(asset.Tags);
        }
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_unresolved_refs_and_empty_source_null()
    {
        Assert.Equal(9, OnlineItemsBatchThirtyThreeCatalog.UiMetaDataAssets.Length);
        Assert.Contains(
            "DA_UIMetaData_Unlock_CraftLootingAgumentT3DBNO",
            OnlineItemsBatchThirtyThreeCatalog.UiMetaDataAssets.Select(a => a.Name));
        foreach (OnlineItemBatchThirtyThreeUiMetaDataDefinition asset in OnlineItemsBatchThirtyThreeCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/Unlocks/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.UnlockDescriptionKey);
            Assert.Null(asset.UnlockDescriptionSource);
        }
    }
}
