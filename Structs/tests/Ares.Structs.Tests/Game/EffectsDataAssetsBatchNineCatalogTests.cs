using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-9.json</c>.</summary>
public sealed class EffectsDataAssetsBatchNineCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchNineCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchNineCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchNineCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchNineCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.ResolvedHapticEffectPath);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(11, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.FolderCategory == "Explosions"));
        Assert.Equal(8, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.FolderCategory == "Explosions/Grenades"));
        Assert.Equal(5, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.FolderCategory == "Explosions/Payloads"));
        Assert.Equal(1, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.FolderCategory == "Gadgets"));
        Assert.Equal(23, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(22, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(19, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(17, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.DecalSettings is not null));
        Assert.Equal(3, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.ForceFeedbackSettings is not null));
        Assert.Equal(1, EffectsDataAssetsBatchNineCatalog.Effects.Count(e => e.HapticEffectImportIndex is not null));
    }

    [Fact]
    public void Spearmint_missile_preserves_force_feedback_and_unresolved_haptic_effect()
    {
        EffectDataAssetBatchNineDefinition missile = Assert.Single(
            EffectsDataAssetsBatchNineCatalog.Effects,
            e => e.ExportName == "DA_Explosion_SpearmintMissile");
        Assert.Equal(364, missile.SerialSize);
        Assert.NotNull(missile.ForceFeedbackSettings);
        Assert.Equal("/Game/Pioneer/Effects/ForceFeedback/FFE_Long.FFE_Long", missile.ForceFeedbackSettings.ForceFeedbackEffectPath);
        Assert.Equal("/Game/Pioneer/Effects/ForceFeedback/FFE_Attenuation_Short.FFE_Attenuation_Short", missile.ForceFeedbackSettings.AttenuationSettingsPath);
        Assert.Equal(-4, missile.HapticEffectImportIndex);
        Assert.Null(missile.ResolvedHapticEffectPath);
    }

    [Fact]
    public void All_camera_shake_class_paths_remain_explicitly_null()
    {
        IEnumerable<EffectBatchNineCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchNineCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake =>
        {
            Assert.NotNull(shake.CameraShakeClassImportIndex);
            Assert.Null(shake.ResolvedCameraShakeClassPath);
        });
    }
}
