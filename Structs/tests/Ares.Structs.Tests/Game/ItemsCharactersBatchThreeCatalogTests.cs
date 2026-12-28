using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchThreeCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchThreeCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchThreeCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchThreeCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchThreeCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8419, ItemsCharactersBatchThreeCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchThreeOutfitItemDefinition> outfits = ItemsCharactersBatchThreeCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Single(item.Parts);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchThreeOutfitItemDefinition gameConsole = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_GameConsole_01_A");
        Assert.Equal("Character.Skin.GameConsole01A", gameConsole.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchThreePersistenceDefinition> persistence = ItemsCharactersBatchThreeCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchThreePersistenceDefinition faxDark = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackAttachment_FaxMachineDark_01_A");
        Assert.Equal("Online.Character.BackpackAttachment.FaxMachineDark_01_A", faxDark.IdentifierTagName);
        Assert.Equal(-1174882066, faxDark.AssetId);

        ImmutableArray<ItemsCharactersBatchThreeUiMetaDataDefinition> ui = ItemsCharactersBatchThreeCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchThreeUiMetaDataDefinition faxDarkUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_FaxMachineDark_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CHARACTER_BACKPACKATTACHMENT_FAXMACHINECORSAIR", faxDarkUi.DisplayNameKey);
    }
}
