using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-5.json</c>.</summary>
public sealed class EffectsDataAssetsBatchFiveCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchFiveCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchFiveCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchFiveCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchFiveCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("Enemies/Capabilities", effect.FolderCategory);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(24, EffectsDataAssetsBatchFiveCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(21, EffectsDataAssetsBatchFiveCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(10, EffectsDataAssetsBatchFiveCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(2, EffectsDataAssetsBatchFiveCatalog.Effects.Count(e => e.DecalSettings is not null));
    }

    [Fact]
    public void Monolith_lightning_trail_ignition_preserves_all_four_setting_groups_and_surface_mappings()
    {
        EffectDataAssetBatchFiveDefinition ignition = Assert.Single(
            EffectsDataAssetsBatchFiveCatalog.Effects,
            e => e.ExportName == "DA_Monolith_LightningTrail_Ignition");
        Assert.Equal(271, ignition.SerialSize);
        Assert.NotNull(ignition.NiagaraSettings);
        Assert.Equal(1, ignition.NiagaraSettings.SurfaceTypeMappingCount);
        Assert.NotNull(ignition.AudioSettings);
        Assert.True(ignition.AudioSettings.AttachToComponent);
        Assert.Equal(100, ignition.AudioSettings.NormalOffset);
        Assert.Equal(1, ignition.AudioSettings.SurfaceTypeMappingCount);
        Assert.NotNull(ignition.DecalSettings);
        Assert.False(ignition.DecalSettings.AttachToComponent);
        Assert.Equal(1, ignition.DecalSettings.SurfaceTypeMappingCount);
        Assert.NotNull(ignition.CameraShakeSettings);
        Assert.True(ignition.CameraShakeSettings.EnableCameraShake);
        Assert.Equal(-2, ignition.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(ignition.CameraShakeSettings.ResolvedCameraShakeClassPath);
        Assert.Equal(300, ignition.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(3000, ignition.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Null(ignition.CameraShakeSettings.CameraShakeFalloff);
    }

    [Fact]
    public void All_camera_shake_class_paths_remain_explicitly_null()
    {
        IEnumerable<EffectBatchFiveCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchFiveCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake =>
        {
            Assert.NotNull(shake.CameraShakeClassImportIndex);
            Assert.Null(shake.ResolvedCameraShakeClassPath);
        });
    }
}
