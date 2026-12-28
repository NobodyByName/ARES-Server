using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchTenCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchTenCatalog.PackageCount);
        Assert.Equal(34, ItemsCharactersBatchTenCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchTenCatalog.CompleteExportCount);
        Assert.Equal(9, ItemsCharactersBatchTenCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8244, ItemsCharactersBatchTenCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchTenOutfitItemDefinition> outfits = ItemsCharactersBatchTenCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchTenOutfitItemDefinition christmasHorn = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_ChristmasHorn_01_A");
        Assert.Equal("Character.Skin.ChristmasHorn01A", christmasHorn.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchTenPersistenceDefinition> persistence = ItemsCharactersBatchTenCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchTenPersistenceDefinition burgerP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_BurgerPlushie_01_A");
        Assert.Equal("Online.Character.BackpackCharm.BurgerPlushie_01_A", burgerP.IdentifierTagName);
        Assert.Equal(242422773, burgerP.AssetId);

        ImmutableArray<ItemsCharactersBatchTenUiMetaDataDefinition> ui = ItemsCharactersBatchTenCatalog.UiMetaDataItems;
        Assert.Equal(9, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchTenUiMetaDataDefinition brassTapUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_BrassTap_01", StringComparison.Ordinal));
        Assert.Equal("ID_CUSTOMIZATION_CHARM_BRASSTAP", brassTapUi.DisplayNameKey);
    }
}
