using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchTwelveCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchTwelveCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchTwelveCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchTwelveCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchTwelveCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8194, ItemsCharactersBatchTwelveCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchTwelveOutfitItemDefinition> outfits = ItemsCharactersBatchTwelveCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchTwelveOutfitItemDefinition gourd = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_Gourd_01_A");
        Assert.Equal("Character.Skin.Gourd01A", gourd.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchTwelvePersistenceDefinition> persistence = ItemsCharactersBatchTwelveCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchTwelvePersistenceDefinition enamelP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_Enamel_01_A");
        Assert.Equal("Online.Character.BackpackCharm.Enamel_01_A", enamelP.IdentifierTagName);
        Assert.Equal(-2007993821, enamelP.AssetId);

        ImmutableArray<ItemsCharactersBatchTwelveUiMetaDataDefinition> ui = ItemsCharactersBatchTwelveCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchTwelveUiMetaDataDefinition glowUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_GlowstickBundle_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CUSTOMIZATION_CHARM_GLOWSTICKBUNDLE", glowUi.DisplayNameKey);
    }
}
