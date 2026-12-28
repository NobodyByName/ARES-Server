using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatchTwentyOneCatalogTests
{
    [Fact]
    public void PersistenceEntries_MatchExtractedBatchCountsAndValues()
    {
        IReadOnlyList<ItemsOutpostBatchTwentyOnePersistenceEntry> entries = ItemsOutpostBatchTwentyOneCatalog.PersistenceEntries;
        Assert.Equal(12, entries.Count);

        ItemsOutpostBatchTwentyOnePersistenceEntry weaponDisplayB = Assert.Single(entries, e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_WeaponDisplay_01_B");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.WeaponDisplay_01_B", weaponDisplayB.IdentifierTagName);
        Assert.Equal(-264043335, weaponDisplayB.AssetId);

        ItemsOutpostBatchTwentyOnePersistenceEntry wrhDrawers = Assert.Single(entries, e => e.AssetName == "DA_Persistence_OutpostFurnitureRecipe_Wrh_Drawers_01_A");
        Assert.Equal("Online.Item.Recipes.OutpostFurniture.Wrh_Drawers_01_A", wrhDrawers.IdentifierTagName);
        Assert.Equal(759834985, wrhDrawers.AssetId);

        ItemsOutpostBatchTwentyOnePersistenceEntry charmPersistence = Assert.Single(entries, e => e.AssetName == "DA_OI_Mannequin_BackpackCharm_Persistence");
        Assert.Equal("Online.Item.OutpostMannequin.BackpackCharm", charmPersistence.IdentifierTagName);
        Assert.Equal(1548164039, charmPersistence.AssetId);
    }

    [Fact]
    public void UiMetadataEntries_PreserveNullOuterExportsAndDecodedFields()
    {
        IReadOnlyList<ItemsOutpostBatchTwentyOneUiMetadataEntry> entries = ItemsOutpostBatchTwentyOneCatalog.UiMetadataEntries;
        Assert.Equal(7, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Null(e.OuterExportImportRef);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", e.OuterExportStatus);
            Assert.Null(e.PersistenceDataAssetTargetPath);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture_Recipes.ST_Outpost_Furniture_Recipes", e.ItemName.Namespace);
            Assert.Null(e.ItemName.Source);
            Assert.Equal(new[] { "UI.ItemClassification.Category.Recipe.OutpostFurniture" }, e.DisplayTags);
            Assert.Equal("/Game/Pioneer/Items/Outpost/FurnitureRecipes/Shared/T_UI_Icon_FurnitureRecipes_01.T_UI_Icon_FurnitureRecipes_01", e.IconPath);
            Assert.Equal(e.IconPath, e.BigIconPath);
        });

        ItemsOutpostBatchTwentyOneUiMetadataEntry weatherChair = Assert.Single(entries, e => e.AssetName == "DA_UIMetaData_OutpostFurnitureRecipe_WeatherMonitor_01_Chair");
        Assert.Equal("ID_OUTPOST_FURNITURE_RECIPE_WEATHERMONITOR_01_CHAIR", weatherChair.ItemName.Key);
    }

    [Fact]
    public void MannequinEntries_PreserveOptionalSlotQueriesAndSkinNulls()
    {
        IReadOnlyList<ItemsOutpostBatchTwentyOneMannequinEntry> entries = ItemsOutpostBatchTwentyOneCatalog.MannequinEntries;
        Assert.Equal(6, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal(-7, e.PersistenceDataAssetImportIndex);
            Assert.Null(e.PersistenceDataAssetTargetPath);
            Assert.Equal(2, e.DevelopmentAvailability);
        });

        ItemsOutpostBatchTwentyOneMannequinEntry[] skins = entries.Where(e => e.AssetName.EndsWith("_None", StringComparison.Ordinal)).ToArray();
        Assert.Equal(4, skins.Length);
        Assert.All(skins, s =>
        {
            Assert.Equal("ScriptImport:2c88cc9988f4c967", s.ExportClass);
            Assert.Null(s.AttachToSocket);
            Assert.Null(s.ItemsQuery);
            Assert.Null(s.DefaultItemQuery);
        });

        ItemsOutpostBatchTwentyOneMannequinEntry attachSlot = Assert.Single(entries, e => e.AssetName == "DA_OI_Mannequin_BackpackAttachment");
        Assert.Equal("ScriptImport:1fe682d017d7e269", attachSlot.ExportClass);
        Assert.Equal("slot_backpackattachment", attachSlot.AttachToSocket);
        Assert.NotNull(attachSlot.ItemsQuery);
        Assert.NotNull(attachSlot.DefaultItemQuery);
        Assert.Equal(4, attachSlot.ItemsQuery.TagDictionary.Count);
        Assert.Equal(12, attachSlot.ItemsQuery.QueryTokenStream.Count);

        ItemsOutpostBatchTwentyOneMannequinEntry charmSlot = Assert.Single(entries, e => e.AssetName == "DA_OI_Mannequin_BackpackCharm");
        Assert.Equal("slot_backpackcharm", charmSlot.AttachToSocket);
        Assert.NotNull(charmSlot.DefaultItemQuery);
        Assert.Equal(4, charmSlot.DefaultItemQuery.TagDictionary.Count);
        Assert.Equal(8, charmSlot.DefaultItemQuery.QueryTokenStream.Count);
    }
}
