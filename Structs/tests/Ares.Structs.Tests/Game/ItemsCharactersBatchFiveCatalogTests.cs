using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchFiveCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchFiveCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchFiveCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchFiveCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchFiveCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8369, ItemsCharactersBatchFiveCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchFiveOutfitItemDefinition> outfits = ItemsCharactersBatchFiveCatalog.OutfitItems;
        Assert.Equal(9, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchFiveOutfitItemDefinition none = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_None");
        Assert.Empty(none.Parts);
        Assert.Equal("Character.Skin.None", none.ItemsQuery.TagDictionary[4]);

        Assert.Equal(3, outfits.Count(i => i.ItemsQuery.TagDictionary[4] == "None"));

        ItemsCharactersBatchFiveOutfitItemDefinition mine = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_Mine");
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Attachments/Mine/DA_VP_Mine_Mine.DA_VP_Mine_Mine", mine.Parts[0]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchFivePersistenceDefinition> persistence = ItemsCharactersBatchFiveCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchFivePersistenceDefinition mineP = Assert.Single(persistence, p => p.AssetName == "DA_OI_BackpackAttachment_Mine_Persistence");
        Assert.Equal("Online.Character.BackpackAttachment.Mine", mineP.IdentifierTagName);
        Assert.Equal(1601220944, mineP.AssetId);

        ImmutableArray<ItemsCharactersBatchFiveUiMetaDataDefinition> ui = ItemsCharactersBatchFiveCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchFiveUiMetaDataDefinition keyboard = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_Keyboard_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CHARACTER_BACKPACKATTACHMENT_KEYBOARDCORSAIR", keyboard.DisplayNameKey);
    }
}
