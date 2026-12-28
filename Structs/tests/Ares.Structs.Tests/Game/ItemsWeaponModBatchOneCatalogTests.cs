using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-items-weaponmod-1.json</c> and explicit nulls.</summary>
public sealed class ItemsWeaponModBatchOneCatalogTests
{
    [Fact]
    public void Catalog_contains_nineteen_visual_mags_and_six_weapon_animations()
    {
        Assert.Equal(19, ItemsWeaponModBatchOneCatalog.VisualMags.Length);
        Assert.Equal(6, ItemsWeaponModBatchOneCatalog.WeaponAnimations.Length);

        string[] allPaths =
        [
            .. ItemsWeaponModBatchOneCatalog.VisualMags
                .Select(v => v.PackagePath)
                .Concat(ItemsWeaponModBatchOneCatalog.WeaponAnimations.Select(a => a.PackagePath))
                .Distinct(StringComparer.Ordinal),
        ];
        Assert.Equal(25, allPaths.Length);

        foreach (WeaponModBatchOneVisualRecord v in ItemsWeaponModBatchOneCatalog.VisualMags)
        {
            Assert.True(v.DataAssetReadComplete);
            Assert.True(v.VisualPart);
            Assert.Null(v.TrailingUnverifiedPayload);
        }

        foreach (WeaponModBatchOneAnimationRecord a in ItemsWeaponModBatchOneCatalog.WeaponAnimations)
        {
            Assert.True(a.DataAssetReadComplete);
            Assert.Equal(12, a.SerialSize);
            Assert.True(a.ReloadMagPoseImportIndex < 0);
            Assert.Null(a.TrailingUnverifiedPayload);
        }
    }

    [Fact]
    public void Optional_audio_and_animation_fields_are_explicitly_null_when_absent()
    {
        WeaponModBatchOneVisualRecord withAudioAndAnim = ItemsWeaponModBatchOneCatalog.VisualMags
            .Single(v => v.ExportName == "DA_Visual_Mag_Light_Pistol_Extended_03_A");
        Assert.Equal(true, withAudioAndAnim.Audio);
        Assert.NotNull(withAudioAndAnim.SoundUpdateParamsLayerImportIndices);
        Assert.Single(withAudioAndAnim.SoundUpdateParamsLayerImportIndices.Value);
        Assert.Equal(-11, withAudioAndAnim.WeaponAnimationsImportIndex);
        Assert.Equal(53, withAudioAndAnim.SerialSize);

        WeaponModBatchOneVisualRecord minimal = ItemsWeaponModBatchOneCatalog.VisualMags
            .Single(v => v.ExportName == "DA_Visual_Mag_Light_SMG_Extended_01_A");
        Assert.Null(minimal.Audio);
        Assert.Null(minimal.SoundUpdateParamsLayerImportIndices);
        Assert.Null(minimal.WeaponAnimationsImportIndex);
        Assert.Null(minimal.LocalOffset);
        Assert.Null(minimal.LocalRotation);
        Assert.Equal(38, minimal.SerialSize);

        Assert.Equal(6, ItemsWeaponModBatchOneCatalog.VisualMags.Count(v => v.Audio == true));
        Assert.Equal(13, ItemsWeaponModBatchOneCatalog.VisualMags.Count(v => v.Audio is null));
        Assert.Equal(6, ItemsWeaponModBatchOneCatalog.VisualMags.Count(v => v.WeaponAnimationsImportIndex is not null));
        Assert.Equal(13, ItemsWeaponModBatchOneCatalog.VisualMags.Count(v => v.WeaponAnimationsImportIndex is null));
    }

    [Fact]
    public void Animation_entries_match_pistol_and_smg_extended_mag_tiers()
    {
        string[] expectedNames =
        [
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_01",
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_02",
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_03",
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_01_SMG",
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_02_SMG",
            "DA_WeaponAnimations_Mod_Pistol_ExtendedMag_03_SMG",
        ];
        string[] actualNames = [.. ItemsWeaponModBatchOneCatalog.WeaponAnimations
            .Select(a => a.ExportName)];
        Assert.Equal(expectedNames, actualNames);
    }
}
