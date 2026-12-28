using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-1.json</c> and explicit nulls.</summary>
public sealed class EffectsDataAssetsBatchOneCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchOneCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchOneCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchOneCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchOneCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Effects_preserve_folder_category_counts_and_setting_group_presence()
    {
        Assert.Equal(1, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Artillery"));
        Assert.Equal(3, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Character"));
        Assert.Equal(4, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Character/Footsteps"));
        Assert.Equal(1, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Character/Roll"));
        Assert.Equal(2, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Character/Slide"));
        Assert.Equal(14, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.FolderCategory == "Collision"));

        Assert.Equal(14, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(24, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(4, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.DecalSettings is not null));
        Assert.Equal(2, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(1, EffectsDataAssetsBatchOneCatalog.Effects.Count(e => e.ForceFeedbackSettings is not null));
    }

    [Fact]
    public void Representative_effects_preserve_verbatim_paths_and_attach_flags()
    {
        EffectDataAssetBatchOneDefinition shockwave = EffectsDataAssetsBatchOneCatalog.Effects
            .Single(e => e.ExportName == "DA_FX_Artillery_Shockwave");
        Assert.NotNull(shockwave.NiagaraSettings);
        Assert.Null(shockwave.NiagaraSettings.AttachToComponent);
        Assert.Equal(
            "/Game/Pioneer/Effects/Systems/Items/Artillery/NS_Artillery_Shockwave_Default.NS_Artillery_Shockwave_Default",
            shockwave.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(shockwave.AudioSettings);
        Assert.True(shockwave.AudioSettings.AttachToComponent);
        Assert.Null(shockwave.AudioSettings.DefaultSoundPath);
        Assert.NotNull(shockwave.CameraShakeSettings);
        Assert.Null(shockwave.DecalSettings);
        Assert.Null(shockwave.ForceFeedbackSettings);

        EffectDataAssetBatchOneDefinition coldBreath = EffectsDataAssetsBatchOneCatalog.Effects
            .Single(e => e.ExportName == "DA_Player_ColdBreath");
        Assert.NotNull(coldBreath.NiagaraSettings);
        Assert.Null(coldBreath.AudioSettings);

        EffectDataAssetBatchOneDefinition footPlant = EffectsDataAssetsBatchOneCatalog.Effects
            .Single(e => e.ExportName == "DA_Constructable_Collision_FootPlant_Large");
        Assert.NotNull(footPlant.ForceFeedbackSettings);
        Assert.True(footPlant.ForceFeedbackSettings.AttachToComponent);
    }
}
