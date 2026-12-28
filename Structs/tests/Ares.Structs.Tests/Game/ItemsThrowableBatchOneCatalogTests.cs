using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsThrowableBatchOneCatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_packages_with_expected_kind_counts()
    {
        Assert.Equal(25, ItemsThrowableBatchOneCatalog.Assets.Count);
        Assert.Equal(25, ItemsThrowableBatchOneCatalog.ByAssetName.Count);
        Assert.Equal(9, ItemsThrowableBatchOneCatalog.Assets.Count(a => a.Kind == "Persistence"));
        Assert.Equal(10, ItemsThrowableBatchOneCatalog.Assets.Count(a => a.Kind == "UIMetaData"));
        Assert.Equal(2, ItemsThrowableBatchOneCatalog.Assets.Count(a => a.Kind == "UIStatsMetaData"));
        Assert.Equal(3, ItemsThrowableBatchOneCatalog.Assets.Count(a => a.Kind == "Animation"));
        Assert.Equal(1, ItemsThrowableBatchOneCatalog.Assets.Count(a => a.Kind == "AoETemplate"));
        Assert.Equal(9, ItemsThrowableBatchOneCatalog.Assets.Where(a => a.AssetId is not null).Select(a => a.AssetId).Distinct().Count());

        foreach (ThrowableItemBatchOneAssetDefinition asset in ItemsThrowableBatchOneCatalog.Assets)
        {
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.Null(asset.OuterUiMetaDataProperties);
        }
    }

    [Fact]
    public void Verbatim_identifiers_typos_and_asset_ids_match_extraction()
    {
        ThrowableItemBatchOneAssetDefinition cometPart = ItemsThrowableBatchOneCatalog.ByAssetName["DA_Persistence_Salvage_CometPart"];
        Assert.Equal("Online.Item.Salvage.Boom_Part", cometPart.Identifier);
        Assert.Equal(-353362533, cometPart.AssetId);

        ThrowableItemBatchOneAssetDefinition homing = ItemsThrowableBatchOneCatalog.ByAssetName["DA_Persistence_HomingMissileGrenade"];
        Assert.Equal("Online.Item.Gadget.Throwable.HomingMissileGrenade_01", homing.Identifier);
        Assert.Equal(-922322200, homing.AssetId);

        ThrowableItemBatchOneAssetDefinition typoStats = ItemsThrowableBatchOneCatalog.ByAssetName["DA_UIMetaData_Throwabale_ImpactGrenade_Small_Stats"];
        Assert.Equal("/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/DA_UIMetaData_Throwabale_ImpactGrenade_Small_Stats", typoStats.PackagePath);
        Assert.Equal("UIStatsMetaData", typoStats.Kind);
        Assert.Null(typoStats.Identifier);
        Assert.Null(typoStats.AssetId);
    }
}
