using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchElevenCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchElevenCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchElevenCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchElevenCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchElevenCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8219, ItemsCharactersBatchElevenCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchElevenOutfitItemDefinition> outfits = ItemsCharactersBatchElevenCatalog.OutfitItems;
        Assert.Equal(9, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchElevenOutfitItemDefinition enamel = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_Enamel_01_A");
        Assert.Equal("Character.Skin.Enamel01A", enamel.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchElevenPersistenceDefinition> persistence = ItemsCharactersBatchElevenCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchElevenPersistenceDefinition coffeeP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_CoffeePot_01_A");
        Assert.Equal("Online.Character.BackpackCharm.CoffeePot_01_A", coffeeP.IdentifierTagName);
        Assert.Equal(1543288288, coffeeP.AssetId);

        ImmutableArray<ItemsCharactersBatchElevenUiMetaDataDefinition> ui = ItemsCharactersBatchElevenCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchElevenUiMetaDataDefinition divingUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_DivingGoggles", StringComparison.Ordinal));
        Assert.Equal("ID_CUSTOMIZATION_CHARM_MASTERYMEDAL_DIVINGGOGGLES", divingUi.DisplayNameKey);
    }
}
