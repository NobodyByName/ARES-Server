using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-8.json</c>.</summary>
public sealed class EffectsDataAssetsBatchEightCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchEightCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchEightCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchEightCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchEightCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(18, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.FolderCategory == "Explosions"));
        Assert.Equal(6, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.FolderCategory == "Enemies/VisionCone"));
        Assert.Equal(1, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.FolderCategory == "Enviornment/Collector"));
        Assert.Equal(25, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(17, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(16, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(11, EffectsDataAssetsBatchEightCatalog.Effects.Count(e => e.DecalSettings is not null));
    }

    [Fact]
    public void Constructable_chonk_explosion_preserves_mixer_range_decal_and_unresolved_camera_shake()
    {
        EffectDataAssetBatchEightDefinition chonk = Assert.Single(
            EffectsDataAssetsBatchEightCatalog.Effects,
            e => e.ExportName == "DA_Explosion_Constructable_Chonk");
        Assert.Equal(277, chonk.SerialSize);
        Assert.NotNull(chonk.AudioSettings);
        Assert.Equal(10000, chonk.AudioSettings.MixerDistanceMin);
        Assert.Equal(25000, chonk.AudioSettings.MixerDistanceMax);
        Assert.NotNull(chonk.DecalSettings);
        Assert.False(chonk.DecalSettings.AttachToComponent);
        Assert.Equal(1, chonk.DecalSettings.SurfaceTypeMappingCount);
        Assert.NotNull(chonk.DecalSettings.DefaultDecal);
        Assert.Equal(650, chonk.DecalSettings.DefaultDecal.RadiusX);
        Assert.Equal(40, chonk.DecalSettings.DefaultDecal.LifeTime);
        Assert.Equal(5, chonk.DecalSettings.DefaultDecal.FadeOutTime);
        Assert.NotNull(chonk.CameraShakeSettings);
        Assert.Equal(-2, chonk.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(chonk.CameraShakeSettings.ResolvedCameraShakeClassPath);
    }

    [Fact]
    public void Collector_maindoor_preserves_verbatim_enviornment_folder_and_camera_shake_paths_stay_null()
    {
        EffectDataAssetBatchEightDefinition door = Assert.Single(
            EffectsDataAssetsBatchEightCatalog.Effects,
            e => e.ExportName == "DA_Collector_Maindoor_Open");
        Assert.Equal("Enviornment/Collector", door.FolderCategory);

        IEnumerable<EffectBatchEightCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchEightCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake =>
        {
            Assert.NotNull(shake.CameraShakeClassImportIndex);
            Assert.Null(shake.ResolvedCameraShakeClassPath);
        });
    }
}
