using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-7.json</c>.</summary>
public sealed class EffectsDataAssetsBatchSevenCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchSevenCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchSevenCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchSevenCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchSevenCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.DecalSettings);
            Assert.Null(effect.CameraShakeSettings);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(8, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Exhaust"));
        Assert.Equal(6, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Parts"));
        Assert.Equal(5, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Snitch"));
        Assert.Equal(5, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.FolderCategory == "Enemies/VisionCone"));
        Assert.Equal(1, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.FolderCategory == "Enemies/Tick"));
        Assert.Equal(25, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(7, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(0, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.DecalSettings is not null));
        Assert.Equal(0, EffectsDataAssetsBatchSevenCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
    }

    [Fact]
    public void Tick_footplant_preserves_all_thirty_six_audio_surface_type_mappings()
    {
        EffectDataAssetBatchSevenDefinition tick = Assert.Single(
            EffectsDataAssetsBatchSevenCatalog.Effects,
            e => e.ExportName == "DA_Tick_FootPlant");
        Assert.Equal(1081, tick.SerialSize);
        Assert.Equal("Enemies/Tick", tick.FolderCategory);
        Assert.NotNull(tick.NiagaraSettings);
        Assert.Equal(
            "/Game/Pioneer/Effects/Systems/Enemies/Generic/Footplants/NS_Footplant_XSmall_Default.NS_Footplant_XSmall_Default",
            tick.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(tick.AudioSettings);
        Assert.Equal(30, tick.AudioSettings.NormalOffset);
        Assert.Equal(
            "/Game/Pioneer/Audio/Drones/Tick/Tick_Step_HardSurface.Tick_Step_HardSurface",
            tick.AudioSettings.DefaultSoundPath);
        Assert.Equal(36, tick.AudioSettings.SurfaceTypeMappings.Length);
        Assert.Equal(
            new EffectBatchSevenAudioSurfaceTypeMapping(
                "SurfaceType1",
                "/Game/Pioneer/Audio/Drones/Tick/Tick_Step_HardSurface.Tick_Step_HardSurface"),
            tick.AudioSettings.SurfaceTypeMappings[0]);
        Assert.Equal(
            new EffectBatchSevenAudioSurfaceTypeMapping(
                "SurfaceType36",
                "/Game/Pioneer/Audio/Drones/Tick/Tick_Step_Grass.Tick_Step_Grass"),
            tick.AudioSettings.SurfaceTypeMappings[35]);
    }

    [Fact]
    public void Verbatim_exhaust_spelling_is_preserved()
    {
        EffectDataAssetBatchSevenDefinition light = Assert.Single(
            EffectsDataAssetsBatchSevenCatalog.Effects,
            e => e.ExportName == "DA_Drone_Exhaust_LIght");
        Assert.Equal("Enemies/Exhaust", light.FolderCategory);
        Assert.NotNull(light.NiagaraSettings);
        Assert.Null(light.AudioSettings);
    }
}
