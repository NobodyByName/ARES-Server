using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchFourCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchFourCatalog.PackageCount);
        Assert.Equal(34, ItemsCharactersBatchFourCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchFourCatalog.CompleteExportCount);
        Assert.Equal(9, ItemsCharactersBatchFourCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8394, ItemsCharactersBatchFourCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchFourOutfitItemDefinition> outfits = ItemsCharactersBatchFourCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Single(item.Parts);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchFourOutfitItemDefinition hose = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_HoseBundle");
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Attachments/HoseBunde_01/DA_VP_BackpackAttachment_HoseBundle.DA_VP_BackpackAttachment_HoseBundle", hose.Parts[0]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchFourPersistenceDefinition> persistence = ItemsCharactersBatchFourCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchFourPersistenceDefinition hookahP = Assert.Single(persistence, p => p.AssetName == "DA_OI_BackpackAttachment_Hookah_Persistence");
        Assert.Equal("Online.Character.BackpackAttachment.Hookah", hookahP.IdentifierTagName);
        Assert.Equal(-1744266696, hookahP.AssetId);

        ImmutableArray<ItemsCharactersBatchFourUiMetaDataDefinition> ui = ItemsCharactersBatchFourCatalog.UiMetaDataItems;
        Assert.Equal(9, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchFourUiMetaDataDefinition gasCan = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_GasolineCan_01_A", StringComparison.Ordinal));
        Assert.Null(gasCan.DisplayNameNamespace);
        Assert.Equal("15F65D75434F95BA09ED63899CF845D5", gasCan.DisplayNameKey);
        Assert.Equal("GasolineCan_01_A", gasCan.DisplayNameSource);
    }
}
