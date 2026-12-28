using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-11.json</c>.</summary>
public sealed class EffectsDataAssetsBatchElevenCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchElevenCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchElevenCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchElevenCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchElevenCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Equal("Gameplay", effect.FolderCategory);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(25, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(15, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.NiagaraSettings?.DefaultNiagaraSystemPath is not null));
        Assert.Equal(1, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.NiagaraSettings?.OverrideScale is true));
        Assert.Equal(25, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(15, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.AudioSettings?.DefaultSoundPath is not null));
        Assert.Equal(7, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(1, EffectsDataAssetsBatchElevenCatalog.Effects.Count(e => e.DecalSettings is not null));
    }

    [Fact]
    public void Power_core_explosion_preserves_default_decal_and_unresolved_camera_shake()
    {
        EffectDataAssetBatchElevenDefinition exp = Assert.Single(
            EffectsDataAssetsBatchElevenCatalog.Effects,
            e => e.ExportName == "DA_Frigate_PowerCore_Explosion");
        Assert.Equal(110, exp.SerialSize);
        Assert.NotNull(exp.DecalSettings);
        Assert.False(exp.DecalSettings.AttachToComponent);
        Assert.NotNull(exp.DecalSettings.DefaultDecal);
        Assert.Null(exp.DecalSettings.DefaultDecal.MaterialPath);
        Assert.Equal(16, exp.DecalSettings.DefaultDecal.RadiusX);
        Assert.Equal(256, exp.DecalSettings.DefaultDecal.RadiusY);
        Assert.Equal(256, exp.DecalSettings.DefaultDecal.RadiusZ);
        Assert.NotNull(exp.CameraShakeSettings);
        Assert.Equal(-2, exp.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(exp.CameraShakeSettings.ResolvedCameraShakeClassPath);
        Assert.Equal(300, exp.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Null(exp.CameraShakeSettings.CameraShakeOuterRadius);
    }

    [Fact]
    public void Camera_shake_settings_preserve_explicit_null_class_paths_and_ground_effects_audio_fields()
    {
        IEnumerable<EffectBatchElevenCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchElevenCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake => Assert.Null(shake.ResolvedCameraShakeClassPath));
        Assert.Equal(2, shakes.Count(s => s.CameraShakeClassImportIndex is not null));

        EffectDataAssetBatchElevenDefinition ground = Assert.Single(
            EffectsDataAssetsBatchElevenCatalog.Effects,
            e => e.ExportName == "DA_Frigate_IntroSequence_GroundEffects_Audio");
        Assert.NotNull(ground.CameraShakeSettings);
        Assert.True(ground.CameraShakeSettings.EnableCameraShake);
        Assert.True(ground.CameraShakeSettings.OnlyPlayForLocalPlayer);
        Assert.Equal(-2, ground.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Equal(10000, ground.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(450000, ground.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Equal(2, ground.CameraShakeSettings.CameraShakeFalloff);
    }
}
