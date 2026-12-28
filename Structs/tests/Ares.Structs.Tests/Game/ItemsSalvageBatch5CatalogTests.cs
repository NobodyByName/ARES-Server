using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-salvage-5.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch5CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(13, ItemsSalvageBatch5Catalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsSalvageBatch5Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch5Catalog.PersistenceEntries.Length + ItemsSalvageBatch5Catalog.UiMetaDataAssets.Length);
        Assert.Equal(12, ItemsSalvageBatch5Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
        Assert.Equal(13, ItemsSalvageBatch5Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(1608603820, ItemsSalvageBatch5Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(2022140331, ItemsSalvageBatch5Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch5Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch5UiMetaDataItem bunkerKey = ItemsSalvageBatch5Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_Salvage_Community_Event_TT1_Bunker_Key")
            .Items[0];
        Assert.Equal(4, bunkerKey.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_SALVAGE_OUTSKIRTS_BUNKER_KEY", bunkerKey.ItemNameKey);
        Assert.Equal("/Game/Pioneer/Items/Salvage/SpaceportUtilityKey3/T_UI_Icon_Salvage_SpaceportUtilityKey3.T_UI_Icon_Salvage_SpaceportUtilityKey3", bunkerKey.IconPath);

        ItemsSalvageBatch5UiMetaDataItem arcPart5 = ItemsSalvageBatch5Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_Salvage_Corrupted_ARC_Part_05")
            .Items[0];
        Assert.Equal(-9, arcPart5.PersistenceDataAssetImport);
        Assert.Equal(5, arcPart5.QualityLevel);
        Assert.Equal("ID_TRINKET_CORRUPTEDARCPART_05", arcPart5.ItemNameKey);
    }
}
