using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsWeaponModBatchFiveCatalogTests
{
    [Fact]
    public void Persistence_assets_preserve_exact_tags_and_asset_ids()
    {
        Assert.Equal(7, ItemsWeaponModBatchFiveCatalog.PersistenceAssets.Length);
        WeaponModBatchFivePersistenceDefinition stable3 = Assert.Single(
            ItemsWeaponModBatchFiveCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_WeaponMod_Stock_Stable_03");
        Assert.Equal("Online.Item.WeaponMod.Stock_Stable_03", stable3.IdentifierTag);
        Assert.Equal(-123856886, stable3.AssetId);

        WeaponModBatchFivePersistenceDefinition choke3 = Assert.Single(
            ItemsWeaponModBatchFiveCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_WeaponMod_ShotgunMuzzle_Choke_03");
        Assert.Equal("Online.Item.WeaponMod.ShotgunMuzzle_Choke_03", choke3.IdentifierTag);
        Assert.Equal(-1295139142, choke3.AssetId);
    }

    [Fact]
    public void Ui_metadata_assets_preserve_kinetic_converter_key_and_keep_outer_exports_null()
    {
        Assert.Equal(9, ItemsWeaponModBatchFiveCatalog.UiMetaDataAssets.Length);
        foreach (WeaponModBatchFiveUiMetaDataDefinition asset in ItemsWeaponModBatchFiveCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/WeaponMod/", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.ItemNameKey);
            Assert.Null(asset.ItemNameSource);
            Assert.Null(asset.DescriptionSource);
        }

        WeaponModBatchFiveUiMetaDataDefinition kinetic = Assert.Single(
            ItemsWeaponModBatchFiveCatalog.UiMetaDataAssets,
            a => a.Name == "DA_UIMetaData_WeaponMod_Stock_ActiveStabilizer_01");
        Assert.Equal("ID_ITEMNAMES_FIREARMMODS_KINETIC_CONVERTER", kinetic.ItemNameKey);
        Assert.Equal(5, kinetic.QualityLevel);
        Assert.Equal(3, kinetic.ItemEffectData.Length);
        Assert.Null(kinetic.ItemEffectData[0].StaticTitleKey);
    }

    [Fact]
    public void Visual_assets_preserve_sockets_and_optional_audio_fields()
    {
        Assert.Equal(9, ItemsWeaponModBatchFiveCatalog.VisualAssets.Length);

        WeaponModBatchFiveVisualDefinition stock = Assert.Single(
            ItemsWeaponModBatchFiveCatalog.VisualAssets,
            a => a.Name == "DA_Visual_WeaponMod_Stock_Stable_02");
        Assert.True(stock.VisualPart);
        Assert.Null(stock.Audio);
        Assert.Equal("Stock", stock.AttachmentSocket);
        Assert.Contains("Weapon.Visual.Part.Stock", stock.ReplacesPartUsingTags);

        WeaponModBatchFiveVisualDefinition silencer = Assert.Single(
            ItemsWeaponModBatchFiveCatalog.VisualAssets,
            a => a.Name == "DA_Visual_WeaponMod_ShotgunMuzzle_Silencer_01");
        Assert.True(silencer.VisualPart);
        Assert.True(silencer.Audio);
        Assert.Equal("Muzzle", silencer.AttachmentSocket);
    }
}
