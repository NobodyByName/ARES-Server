using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchTwoCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchTwoCatalog.PackageCount);
        Assert.Equal(33, ItemsCharactersBatchTwoCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchTwoCatalog.CompleteExportCount);
        Assert.Equal(8, ItemsCharactersBatchTwoCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8444, ItemsCharactersBatchTwoCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchTwoOutfitItemDefinition> outfits = ItemsCharactersBatchTwoCatalog.OutfitItems;
        Assert.Equal(9, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Single(item.Parts);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
        });

        ItemsCharactersBatchTwoOutfitItemDefinition carbide = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_CarbideLamp_01_A");
        Assert.Equal("None", carbide.ItemsQuery.TagDictionary[4]);
        Assert.DoesNotContain(carbide.Tags, t => t.StartsWith("Character.Skin.", StringComparison.Ordinal));

        ItemsCharactersBatchTwoOutfitItemDefinition drum = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_Drum");
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Attachments/Drum/DA_VP_Drum.DA_VP_Drum", drum.Parts[0]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchTwoPersistenceDefinition> persistence = ItemsCharactersBatchTwoCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchTwoPersistenceDefinition drumP = Assert.Single(persistence, p => p.AssetName == "DA_OI_BackpackAttachment_Drum_Persistence");
        Assert.Equal("Online.Character.BackpackAttachment.Drum", drumP.IdentifierTagName);
        Assert.Equal(-1848363791, drumP.AssetId);

        ImmutableArray<ItemsCharactersBatchTwoUiMetaDataDefinition> ui = ItemsCharactersBatchTwoCatalog.UiMetaDataItems;
        Assert.Equal(8, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchTwoUiMetaDataDefinition fins = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_DivingFins", StringComparison.Ordinal));
        Assert.Equal("ID_OUTFITTOGGLE_FLIPPERS", fins.DisplayNameKey);
    }
}
