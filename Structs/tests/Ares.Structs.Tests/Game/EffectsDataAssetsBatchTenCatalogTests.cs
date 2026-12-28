using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-10.json</c>.</summary>
public sealed class EffectsDataAssetsBatchTenCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchTenCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchTenCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchTenCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchTenCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(24, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.FolderCategory == "Gameplay"));
        Assert.Equal(1, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.FolderCategory == "Gadgets"));
        Assert.Equal(21, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(19, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.NiagaraSettings?.DefaultNiagaraSystemPath is not null));
        Assert.Equal(21, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(20, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.AudioSettings?.DefaultSoundPath is not null));
        Assert.Equal(6, EffectsDataAssetsBatchTenCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
    }

    [Fact]
    public void ZipLine_attach_preserves_surface_type_mapping_count_and_audio_settings()
    {
        EffectDataAssetBatchTenDefinition zip = Assert.Single(
            EffectsDataAssetsBatchTenCatalog.Effects,
            e => e.ExportName == "DA_ZipLineAttach");
        Assert.Equal(983, zip.SerialSize);
        Assert.Null(zip.NiagaraSettings);
        Assert.Null(zip.CameraShakeSettings);
        Assert.NotNull(zip.AudioSettings);
        Assert.Equal(33, zip.AudioSettings.SurfaceTypeMappingCount);
        Assert.Equal(15, zip.AudioSettings.NormalOffset);
        Assert.Equal(1.5, zip.AudioSettings.FadeOutTime);
        Assert.Equal("/Game/Pioneer/Audio/Gadgets/ZipLine/ZipLine_Attach_Concrete.ZipLine_Attach_Concrete", zip.AudioSettings.DefaultSoundPath);
    }

    [Fact]
    public void Camera_shake_settings_preserve_explicit_null_class_paths_and_cloud_separation_fields()
    {
        IEnumerable<EffectBatchTenCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchTenCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake => Assert.Null(shake.ResolvedCameraShakeClassPath));
        Assert.Equal(3, shakes.Count(s => s.CameraShakeClassImportIndex is not null));

        EffectDataAssetBatchTenDefinition cloud = Assert.Single(
            EffectsDataAssetsBatchTenCatalog.Effects,
            e => e.ExportName == "DA_Frigate_IntroSequence_CloudSeparation");
        Assert.NotNull(cloud.CameraShakeSettings);
        Assert.True(cloud.CameraShakeSettings.EnableCameraShake);
        Assert.True(cloud.CameraShakeSettings.OnlyPlayForLocalPlayer);
        Assert.Equal(-2, cloud.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Equal(10000, cloud.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(450000, cloud.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Equal(2, cloud.CameraShakeSettings.CameraShakeFalloff);
    }
}
