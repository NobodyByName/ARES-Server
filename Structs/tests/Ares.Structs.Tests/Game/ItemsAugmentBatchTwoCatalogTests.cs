using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsAugmentBatchTwoCatalogTests
{
    [Fact]
    public void Catalog_contains_all_thirty_two_packages_with_expected_kind_counts()
    {
        Assert.Equal(32, ItemsAugmentBatchTwoCatalog.Assets.Count);
        Assert.Equal(32, ItemsAugmentBatchTwoCatalog.ByAssetName.Count);
        Assert.Equal(15, ItemsAugmentBatchTwoCatalog.Assets.Count(a => a.Kind == "Persistence"));
        Assert.Equal(11, ItemsAugmentBatchTwoCatalog.Assets.Count(a => a.Kind == "UIMetaData"));
        Assert.Equal(3, ItemsAugmentBatchTwoCatalog.Assets.Count(a => a.Kind == "UICharacterSkillMetaData"));
        Assert.Equal(2, ItemsAugmentBatchTwoCatalog.Assets.Count(a => a.Kind == "UIStatsMetaData"));
        Assert.Equal(1, ItemsAugmentBatchTwoCatalog.Assets.Count(a => a.Kind == "CharacterSkill"));
        Assert.Equal(15, ItemsAugmentBatchTwoCatalog.Assets.Where(a => a.AssetId is not null).Select(a => a.AssetId).Distinct().Count());

        foreach (AugmentItemBatchTwoAssetDefinition asset in ItemsAugmentBatchTwoCatalog.Assets)
        {
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.Null(asset.OuterUiMetaDataProperties);
        }
    }

    [Fact]
    public void Verbatim_identifiers_and_asset_ids_match_extraction()
    {
        AugmentItemBatchTwoAssetDefinition defib = ItemsAugmentBatchTwoCatalog.ByAssetName["DA_Persistence_IntegratedDefibrillator"];
        Assert.Equal("Online.Item.Gadget.IntegratedDefibrilator", defib.Identifier);
        Assert.Equal(1289134227, defib.AssetId);

        AugmentItemBatchTwoAssetDefinition safekeeper = ItemsAugmentBatchTwoCatalog.ByAssetName["DA_Persistence_Augment_Raider_T4_Safekeeper"];
        Assert.Equal("Online.Item.Augment.Raider_T4_Safekeeper", safekeeper.Identifier);
        Assert.Equal(947411243, safekeeper.AssetId);

        AugmentItemBatchTwoAssetDefinition dbno = ItemsAugmentBatchTwoCatalog.ByAssetName["DA_Persistence_Augment_Looting_T3_DBNO"];
        Assert.Equal("Online.Item.Augment.Looting_T3_DBNO", dbno.Identifier);
        Assert.Equal(303567898, dbno.AssetId);
    }
}
