using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 35 exports from <c>next-batch-items-weaponmod-3.json</c> and explicit nulls.</summary>
public sealed class ItemsWeaponModBatchThreeCatalogTests
{
    [Fact]
    public void All_exports_match_package_and_schema_counts_with_explicit_nulls()
    {
        Assert.Equal(35, ItemsWeaponModBatchThreeCatalog.AllExports.Length);
        string[] packages = ItemsWeaponModBatchThreeCatalog.AllExports
            .Select(e => e.PackagePath)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(25, packages.Length);

        WeaponModBatchThreeExportRecord[] complete = ItemsWeaponModBatchThreeCatalog.AllExports
            .Where(e => e.DataAssetReadComplete)
            .ToArray();
        WeaponModBatchThreeExportRecord[] undecoded = ItemsWeaponModBatchThreeCatalog.AllExports
            .Where(e => !e.DataAssetReadComplete)
            .ToArray();

        Assert.Equal(25, complete.Length);
        Assert.Equal(10, undecoded.Length);
        Assert.All(complete, e => Assert.Null(e.SchemaError));
        Assert.All(undecoded, e =>
        {
            Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", e.SchemaError);
            Assert.Null(e.TrailingUnverifiedPayload);
        });
        Assert.All(ItemsWeaponModBatchThreeCatalog.AllExports, e => Assert.Null(e.TrailingUnverifiedPayload));

        Assert.Equal(2, ItemsWeaponModBatchThreeCatalog.VisualMags.Length);
        Assert.Equal(13, ItemsWeaponModBatchThreeCatalog.PersistenceItems.Length);
        Assert.Equal(10, ItemsWeaponModBatchThreeCatalog.UIMetaDataItems.Length);
    }

    [Fact]
    public void Visual_mags_and_persistence_items_preserve_exact_values_and_nulls()
    {
        WeaponModBatchThreeVisualRecord shotgun02 = ItemsWeaponModBatchThreeCatalog.VisualMags
            .Single(v => v.ExportName == "DA_Visual_Mag_Shotgun_Extended_02_A");
        Assert.Null(shotgun02.Audio);
        Assert.Null(shotgun02.SoundUpdateParamsLayerImportIndices);
        Assert.Null(shotgun02.WeaponAnimationsImportIndex);
        Assert.Equal(85, shotgun02.SerialSize);

        WeaponModBatchThreeVisualRecord shotgun03 = ItemsWeaponModBatchThreeCatalog.VisualMags
            .Single(v => v.ExportName == "DA_Visual_Mag_Shotgun_Extended_03_A");
        Assert.Equal(true, shotgun03.Audio);
        Assert.NotNull(shotgun03.SoundUpdateParamsLayerImportIndices);
        Assert.Equal(96, shotgun03.SerialSize);

        Assert.Equal(13, ItemsWeaponModBatchThreeCatalog.PersistenceItems.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(13, ItemsWeaponModBatchThreeCatalog.PersistenceItems.Select(p => p.AssetId).Distinct().Count());
        Assert.All(ItemsWeaponModBatchThreeCatalog.PersistenceItems, p =>
        {
            Assert.Equal(24, p.SerialSize);
            Assert.True(p.DataAssetReadComplete);
            Assert.Null(p.TrailingUnverifiedPayload);
        });

        WeaponModBatchThreePersistenceRecord muzzleBrake = ItemsWeaponModBatchThreeCatalog.PersistenceItems
            .Single(p => p.ExportName == "DA_Persistence_WeaponMod_Muzzle_Brake_01");
        Assert.Equal("Online.Item.WeaponMod.Muzzle_Brake_01", muzzleBrake.IdentifierTag);
        Assert.Equal(-450689218, muzzleBrake.AssetId);
    }

    [Fact]
    public void UI_metadata_items_preserve_exact_keys_and_explicit_nulls()
    {
        Assert.All(ItemsWeaponModBatchThreeCatalog.UIMetaDataItems, item =>
        {
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.ResolvedPersistenceDataAssetPath);
            Assert.Null(item.OuterUIMetaDataPayload);
            Assert.Null(item.ItemName.Source);
            Assert.Null(item.Description.Source);
            Assert.All(item.ItemEffectData, ef =>
            {
                Assert.Null(ef.StaticTitle.Source);
                Assert.Null(ef.TextFormat.Source);
            });
        });

        WeaponModBatchThreeUIMetaDataRecord muzzleBrakeUi = ItemsWeaponModBatchThreeCatalog.UIMetaDataItems
            .Single(i => i.PackagePath.EndsWith("/DA_UIMetaData_WeaponMod_Muzzle_Brake_01", StringComparison.Ordinal));
        Assert.Equal("ID_ITEMNAMES_FIREARMMODS_MUZZLE_BRAKE_I", muzzleBrakeUi.ItemName.Key);
        Assert.Equal(1, muzzleBrakeUi.QualityLevel);
        Assert.Equal(2, muzzleBrakeUi.ItemEffectData.Length);
        Assert.Equal(15, muzzleBrakeUi.ItemEffectData[0].ModifierValue);
        Assert.Equal(15, muzzleBrakeUi.ItemEffectData[1].ModifierValue);
    }
}
