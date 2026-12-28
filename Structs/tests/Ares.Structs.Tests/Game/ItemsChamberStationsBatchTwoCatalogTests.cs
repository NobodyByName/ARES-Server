using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsChamberStationsBatchTwoCatalogTests
{
    [Fact]
    public void Persistence_assets_preserve_underscore_and_non_underscore_tags_verbatim()
    {
        Assert.Equal(11, ItemsChamberStationsBatchTwoCatalog.PersistenceAssets.Length);

        ChamberStationsBatchTwoPersistenceDefinition wb4 = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_ChamberStation_WeaponBench_04");
        Assert.Equal("Online.Item.ChamberStation.WeaponBench_04", wb4.IdentifierTag);
        Assert.Equal(-1491724845, wb4.AssetId);

        ChamberStationsBatchTwoPersistenceDefinition wb3 = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_WeaponBench_03");
        Assert.Equal("Online.Item.ChamberStation.WeaponBench03", wb3.IdentifierTag);
        Assert.Equal(-1091338374, wb3.AssetId);

        ChamberStationsBatchTwoPersistenceDefinition sm2 = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_ChamberStation_Smelter_02");
        Assert.Equal("Online.Item.ChamberStation.Smelter_02", sm2.IdentifierTag);
        Assert.Equal(1990871592, sm2.AssetId);

        ChamberStationsBatchTwoPersistenceDefinition sm1 = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_Smelter_01");
        Assert.Equal("Online.Item.ChamberStation.Smelter01", sm1.IdentifierTag);
        Assert.Equal(-834400146, sm1.AssetId);
    }

    [Fact]
    public void Station_ui_assets_keep_outer_exports_unresolved_refs_and_empty_strings_null()
    {
        Assert.Equal(9, ItemsChamberStationsBatchTwoCatalog.StationUiAssets.Length);
        foreach (ChamberStationsBatchTwoStationUiDefinition asset in ItemsChamberStationsBatchTwoCatalog.StationUiAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.ItemNameKey);
            Assert.Null(asset.ItemNameSource);
            Assert.Null(asset.DescriptionSource);
            Assert.Contains("UI.ItemClassification.Category.Generator", asset.DisplayTags);
        }

        ChamberStationsBatchTwoStationUiDefinition smelter = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.StationUiAssets,
            a => a.Name == "DA_UIMetaData_Smelter_01");
        Assert.Null(smelter.DescriptionNamespace);
        Assert.Null(smelter.DescriptionKey);

        ChamberStationsBatchTwoStationUiDefinition rg5 = Assert.Single(
            ItemsChamberStationsBatchTwoCatalog.StationUiAssets,
            a => a.Name == "DA_UIMetaData_ResourceGenerator_05");
        Assert.Null(rg5.GeneratorFlags);
    }

    [Fact]
    public void Unlock_ui_assets_keep_outer_exports_and_empty_sources_null()
    {
        Assert.Equal(5, ItemsChamberStationsBatchTwoCatalog.UnlockUiAssets.Length);
        foreach (ChamberStationsBatchTwoUnlockUiDefinition asset in ItemsChamberStationsBatchTwoCatalog.UnlockUiAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.UnlockDescriptionKey);
            Assert.Null(asset.UnlockDescriptionSource);
        }
    }
}
