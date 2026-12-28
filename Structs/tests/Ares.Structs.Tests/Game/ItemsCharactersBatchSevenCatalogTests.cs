using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharactersBatchSevenCatalogTests
{
    [Fact]
    public void BatchCountsAndOutfitItemsMatchExtractedData()
    {
        Assert.Equal(25, ItemsCharactersBatchSevenCatalog.PackageCount);
        Assert.Equal(34, ItemsCharactersBatchSevenCatalog.TotalExportCount);
        Assert.Equal(25, ItemsCharactersBatchSevenCatalog.CompleteExportCount);
        Assert.Equal(9, ItemsCharactersBatchSevenCatalog.UndecodedOuterUIMetaDataAssetCount);
        Assert.Equal(8319, ItemsCharactersBatchSevenCatalog.RemainingUnextractedCount);

        ImmutableArray<ItemsCharactersBatchSevenOutfitItemDefinition> outfits = ItemsCharactersBatchSevenCatalog.OutfitItems;
        Assert.Equal(8, outfits.Length);
        Assert.All(outfits, item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(5, item.ItemsQuery.TagDictionary.Length);
            Assert.Equal(9, item.ItemsQuery.QueryTokenStream.Length);
            Assert.Single(item.Parts);
        });

        ItemsCharactersBatchSevenOutfitItemDefinition spacecraft = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_SpacecraftModule_01_A");
        Assert.Equal("None", spacecraft.ItemsQuery.TagDictionary[4]);

        ItemsCharactersBatchSevenOutfitItemDefinition rocket = Assert.Single(outfits, i => i.AssetName == "DA_OI_BackpackAttachment_RocketShip");
        Assert.Equal("Character.Skin.RocketShip", rocket.ItemsQuery.TagDictionary[4]);
    }

    [Fact]
    public void PersistenceAndUiMetaDataPreserveExactValuesAndNulls()
    {
        ImmutableArray<ItemsCharactersBatchSevenPersistenceDefinition> persistence = ItemsCharactersBatchSevenCatalog.PersistenceItems;
        Assert.Equal(8, persistence.Length);
        Assert.Equal(persistence.Length, persistence.Select(p => p.AssetId).Distinct().Count());

        ItemsCharactersBatchSevenPersistenceDefinition rocketP = Assert.Single(persistence, p => p.AssetName == "DA_OI_BackpackAttachment_RocketShip_Persistence");
        Assert.Equal("Online.Character.BackpackAttachment.RocketShip", rocketP.IdentifierTagName);
        Assert.Equal(-1539991902, rocketP.AssetId);

        ItemsCharactersBatchSevenPersistenceDefinition topP = Assert.Single(persistence, p => p.AssetName == "DA_Persistence_BackpackAttachment_Spinning_Top_01_A");
        Assert.Equal("Online.Character.BackpackAttachment.Spinning_Top_01_A", topP.IdentifierTagName);
        Assert.Equal(828500010, topP.AssetId);

        ImmutableArray<ItemsCharactersBatchSevenUiMetaDataDefinition> ui = ItemsCharactersBatchSevenCatalog.UiMetaDataItems;
        Assert.Equal(9, ui.Length);
        Assert.All(ui, item =>
        {
            Assert.Equal("UICharacterVisualSkinMetaDataItem_0", item.ExportName);
            Assert.Null(item.OuterUIMetaDataAsset);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.DisplayNameSource);
            Assert.Equal("UI.CharacterCustomization.SkinType.Backpack.Attachment", item.TypeTag);
        });

        ItemsCharactersBatchSevenUiMetaDataDefinition sampleBoxUi = Assert.Single(ui, i => i.PackagePath.EndsWith("/DA_UIMetaData_BackpackAttachment_SampleBox_01_A", StringComparison.Ordinal));
        Assert.Equal("ID_CHARACTER_BACKPACKATTACHMENT_AIRTIGHTCONTAINER", sampleBoxUi.DisplayNameKey);
    }
}
