using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchEightCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchEightCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchEightCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchEightCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchEightCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8294, ItemsCharactersBatchEightCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchEightOutfitItemDefinition> outfits = ItemsCharactersBatchEightCatalog.OutfitItems;
        Assert.Equal(9, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        Assert.Equal(7, outfits.Count(i => i.Parts.Length == 1));
        Assert.Equal(2, outfits.Count(i => i.Parts.Length == 2));

        ItemsCharactersBatchEightOutfitItemDefinition trainWhistle = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_TrainWhistle_01_A");
        Assert.Equal("None", trainWhistle.ItemsQuery.TagDictionary[4]);

        ItemsCharactersBatchEightOutfitItemDefinition anchor = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackCharm_Anchor_01_A");
        Assert.Equal(2, anchor.Parts.Length);
        Assert.Equal("Character.Skin.Anchor01A", anchor.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchEightPersistenceDefinition> persistence = ItemsCharactersBatchEightCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchEightPersistenceDefinition anchorP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackCharm_Anchor_01_A");
        Assert.Equal("Online.Character.BackpackCharm.Anchor_01_A", anchorP.IdentifierTagName);
        Assert.Equal(872801003, anchorP.AssetId);

        ImmutableArray<ItemsCharactersBatchEightUiMetaDataDefinition> ui = ItemsCharactersBatchEightCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
        });

        Assert.Equal(7, ui.Count(i => i.TypeTag == "UI.CharacterCustomization.SkinType.Backpack.Attachment"));
        ItemsCharactersBatchEightUiMetaDataDefinition anchorUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackCharm_Anchor_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CUSTOMIZATION_CHARM_ANCHOR", anchorUi.DisplayNameKey);
    }
}
