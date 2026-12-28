using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsGadgetsBatchTwoCatalogTests
{
    [Fact]
    public void Persistence_assets_preserve_exact_tags_and_asset_ids()
    {
        Assert.Equal(5, ItemsGadgetsBatchTwoCatalog.PersistenceAssets.Length);
        GadgetsBatchTwoPersistenceDefinition spray = Assert.Single(
            ItemsGadgetsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_SprayCan_Fire");
        Assert.Equal("Online.Item.Gadget", spray.IdentifierTag);
        Assert.Equal(-88669682, spray.AssetId);

        GadgetsBatchTwoPersistenceDefinition md2 = Assert.Single(
            ItemsGadgetsBatchTwoCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_MetalDetector_02");
        Assert.Equal("Online.Item.Gadget.MetalDetector.Snow", md2.IdentifierTag);
        Assert.Equal(-497440258, md2.AssetId);
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_unresolved_refs_and_empty_strings_null()
    {
        Assert.Equal(5, ItemsGadgetsBatchTwoCatalog.UiMetaDataAssets.Length);
        foreach (GadgetsBatchTwoUiMetaDataDefinition asset in ItemsGadgetsBatchTwoCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Gadgets/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.ItemNameKey);
            Assert.Null(asset.ItemNameSource);
            Assert.NotNull(asset.DescriptionKey);
            Assert.Null(asset.DescriptionSource);
            Assert.Contains("UI.ItemClassification.Category.Gadget", asset.DisplayTags);
            Assert.NotNull(asset.IconPath);
            Assert.NotNull(asset.BigIconPath);
        }

        GadgetsBatchTwoUiMetaDataDefinition tether = Assert.Single(
            ItemsGadgetsBatchTwoCatalog.UiMetaDataAssets,
            a => a.Name == "DA_UIMetaData_TetherGun");
        Assert.Equal(2, tether.ItemEffectData.Length);
        Assert.Equal(30, tether.ItemEffectData[0].ModifierValue);
        Assert.Equal(10, tether.ItemEffectData[1].ModifierValue);
    }

    [Fact]
    public void Auxiliary_assets_keep_powered_descender_container_undecoded()
    {
        Assert.Equal(15, ItemsGadgetsBatchTwoCatalog.AuxiliaryAssets.Length);
        Assert.Equal(14, ItemsGadgetsBatchTwoCatalog.AuxiliaryAssets.Count(a => a.SchemaStatus == "complete" && a.DecodedPayloadJson is not null));

        GadgetsBatchTwoAuxiliaryAssetDefinition undecoded = Assert.Single(
            ItemsGadgetsBatchTwoCatalog.AuxiliaryAssets,
            a => a.Name == "DA_Animation_Container_PoweredDescender_01");
        Assert.Equal("error", undecoded.SchemaStatus);
        Assert.Null(undecoded.DecodedPayloadJson);
        Assert.NotNull(undecoded.ErrorMessage);
        Assert.Contains("BWABlendSettings", undecoded.ErrorMessage);
        Assert.Empty(undecoded.TopLevelProperties);
    }
}
