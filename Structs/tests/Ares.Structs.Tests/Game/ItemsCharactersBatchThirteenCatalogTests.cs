using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchThirteenCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchThirteenCatalog.PackageCount);
        Assert.Equal(34, ItemsCharactersBatchThirteenCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchThirteenCatalog.CompleteExportCount);
        Assert.Equal(9, ItemsCharactersBatchThirteenCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8169, ItemsCharactersBatchThirteenCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchThirteenOutfitItemDefinition> outfits = ItemsCharactersBatchThirteenCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(2, item.Parts.Length);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchThirteenOutfitItemDefinition joystick = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_Joystick_01_A");
        Assert.Equal("Character.Skin.Joystick01A", joystick.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchThirteenPersistenceDefinition> persistence = ItemsCharactersBatchThirteenCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchThirteenPersistenceDefinition lampP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_HandheldLamp_01");
        Assert.Equal("Online.Character.BackpackCharm.HandheldLamp_01", lampP.IdentifierTagName);
        Assert.Equal(655704445, lampP.AssetId);

        ImmutableArray<ItemsCharactersBatchThirteenUiMetaDataDefinition> ui = ItemsCharactersBatchThirteenCatalog.UiMetaDataItems;
        Assert.Equal(9, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Charm", item.TypeTag);
        });

        ItemsCharactersBatchThirteenUiMetaDataDefinition gourdUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_Gourd_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CUSTOMIZATION_CHARM_JAPANESEGOURD", gourdUi.DisplayNameKey);
    }
}
