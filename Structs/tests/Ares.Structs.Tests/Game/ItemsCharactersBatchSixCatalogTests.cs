using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchSixCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchSixCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchSixCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchSixCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchSixCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8344, ItemsCharactersBatchSixCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchSixOutfitItemDefinition> outfits = ItemsCharactersBatchSixCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
            Assert.Single(item.Parts);
        });

        ItemsCharactersBatchSixOutfitItemDefinition oxygen = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_OxygenRespirator_01_A");
        Assert.Equal("None", oxygen.ItemsQuery.TagDictionary[4]);
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Attachments/OxygenRespirator_01/DA_VP_BackpackAttachment_OxygenRespirator_01_A.DA_VP_BackpackAttachment_OxygenRespirator_01_A", oxygen.Parts[0]);

        ItemsCharactersBatchSixOutfitItemDefinition recordPlayer = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_RecordPlayer_01");
        Assert.Equal("Character.Skin.Recorder01", recordPlayer.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchSixPersistenceDefinition> persistence = ItemsCharactersBatchSixCatalog.PersistenceItems;
        Assert.Equal(9, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchSixPersistenceDefinition noneP = Assert.Single(persistence, p => p.AssetName == "DA_OI_BackpackAttachment_None_Persistence");
        Assert.Equal("Online.Character.BackpackAttachment.None", noneP.IdentifierTagName);
        Assert.Equal(338295859, noneP.AssetId);

        ItemsCharactersBatchSixPersistenceDefinition censerP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackAttachment_RenegadeCenser_01_A");
        Assert.Equal("Online.Character.BackpackAttachment.RenegadeCenser_01_A", censerP.IdentifierTagName);
        Assert.Equal(1801337378, censerP.AssetId);

        ImmutableArray<ItemsCharactersBatchSixUiMetaDataDefinition> ui = ItemsCharactersBatchSixCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchSixUiMetaDataDefinition noneUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_None", StringComparison.Ordinal));
        Assert.True(noneUi.TextureRequiresContrastColorOnBrightBackgrounds);
        Assert.Equal(10000, noneUi.SortingPriority);

        Assert.All(ui.Where(i => !i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_None", StringComparison.Ordinal)), item =>
        {
            Assert.Null(item.TextureRequiresContrastColorOnBrightBackgrounds);
            Assert.Null(item.SortingPriority);
        });
    }
}
