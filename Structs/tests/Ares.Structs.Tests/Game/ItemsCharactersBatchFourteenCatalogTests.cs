using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchFourteenCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchFourteenCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchFourteenCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchFourteenCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchFourteenCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8144, ItemsCharactersBatchFourteenCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchFourteenOutfitItemDefinition> outfits = ItemsCharactersBatchFourteenCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchFourteenOutfitItemDefinition moonLander = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_MoonLander_01_A");
        Assert.Equal("Character.Skin.MoonLander01A", moonLander.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchFourteenPersistenceDefinition> persistence = ItemsCharactersBatchFourteenCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchFourteenPersistenceDefinition dollsP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_MatryoshkaDolls");
        Assert.Equal("Online.Character.BackpackCharm.MatryoshkaDolls", dollsP.IdentifierTagName);
        Assert.Equal(1369985880, dollsP.AssetId);

        ImmutableArray<ItemsCharactersBatchFourteenUiMetaDataDefinition> ui = ItemsCharactersBatchFourteenCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchFourteenUiMetaDataDefinition killCounterUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_KillCounter_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CHARACTER_BACKPACKATTACHMENT_KILLCOUNTER", killCounterUi.DisplayNameKey);
    }
}
