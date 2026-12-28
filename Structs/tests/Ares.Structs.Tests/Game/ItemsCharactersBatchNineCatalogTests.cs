using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchNineCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchNineCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchNineCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchNineCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchNineCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8269, ItemsCharactersBatchNineCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchNineOutfitItemDefinition> outfits = ItemsCharactersBatchNineCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchNineOutfitItemDefinition brassTap = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_BrassTap_01");
        Assert.Equal("Character.Skin.BrassTap01", brassTap.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchNinePersistenceDefinition> persistence = ItemsCharactersBatchNineCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchNinePersistenceDefinition anemometerP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_Anemometer_01");
        Assert.Equal("Online.Character.BackpackCharm.Anemometer_01", anemometerP.IdentifierTagName);
        Assert.Equal(824767767, anemometerP.AssetId);

        ImmutableArray<ItemsCharactersBatchNineUiMetaDataDefinition> ui = ItemsCharactersBatchNineCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchNineUiMetaDataDefinition binocularsUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_Binoculars_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_OUTFITTOGGLE_BINOCULARS", binocularsUi.DisplayNameKey);
    }
}
