using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 complete exports from <c>next-batch-effects-dataassets-4.json</c>.</summary>
public sealed class EffectsDataAssetsBatchFourCatalogTests
{
    [Fact]
    public void Effects_contains_twenty_five_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(25, EffectsDataAssetsBatchFourCatalog.Effects.Length);
        Assert.Equal(25, EffectsDataAssetsBatchFourCatalog.Effects.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchFourCatalog.Effects.Select(e => e.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(EffectsDataAssetsBatchFourCatalog.Effects, effect =>
        {
            Assert.True(effect.DataAssetReadComplete);
            Assert.Equal("Enemies/Capabilities", effect.FolderCategory);
            Assert.Equal("ScriptImport:8161d736ce20790", effect.ClassImport);
            Assert.Null(effect.DecalSettings);
            Assert.Null(effect.TrailingUnverifiedPayload);
        });

        Assert.Equal(22, EffectsDataAssetsBatchFourCatalog.Effects.Count(e => e.AudioSettings is not null));
        Assert.Equal(15, EffectsDataAssetsBatchFourCatalog.Effects.Count(e => e.NiagaraSettings is not null));
        Assert.Equal(9, EffectsDataAssetsBatchFourCatalog.Effects.Count(e => e.CameraShakeSettings is not null));
        Assert.Equal(0, EffectsDataAssetsBatchFourCatalog.Effects.Count(e => e.DecalSettings is not null));
    }

    [Fact]
    public void Courier_docking_and_hornet_taser_prepare_preserve_decoded_fields_and_unresolved_camera_shake_refs()
    {
        EffectDataAssetBatchFourDefinition docking = Assert.Single(
            EffectsDataAssetsBatchFourCatalog.Effects,
            e => e.ExportName == "DA_Courier_Docking");
        Assert.Equal(77, docking.SerialSize);
        Assert.NotNull(docking.NiagaraSettings);
        Assert.Null(docking.NiagaraSettings.AttachToComponent);
        Assert.Equal(2, docking.NiagaraSettings.AttachmentRule);
        Assert.Null(docking.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(docking.AudioSettings);
        Assert.True(docking.AudioSettings.AttachToComponent);
        Assert.Equal(2, docking.AudioSettings.AttachmentRule);
        Assert.Equal("/Game/Pioneer/Audio/Drones/Courier/Courier_Docking.Courier_Docking", docking.AudioSettings.DefaultSoundPath);
        Assert.Equal(10, docking.AudioSettings.FadeOutTime);
        Assert.NotNull(docking.CameraShakeSettings);
        Assert.Null(docking.CameraShakeSettings.EnableCameraShake);
        Assert.Equal(-2, docking.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(docking.CameraShakeSettings.ResolvedCameraShakeClassPath);
        Assert.Equal(500, docking.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(3500, docking.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Equal(0.2, docking.CameraShakeSettings.CameraShakeFalloff);

        EffectDataAssetBatchFourDefinition taser = Assert.Single(
            EffectsDataAssetsBatchFourCatalog.Effects,
            e => e.ExportName == "DA_Hornet_TaserPrepare");
        Assert.Equal(94, taser.SerialSize);
        Assert.NotNull(taser.NiagaraSettings);
        Assert.True(taser.NiagaraSettings.AttachToComponent);
        Assert.Equal(2, taser.NiagaraSettings.AttachmentRule);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Enemies/Drone/NS_Drone_Stun_Windup.NS_Drone_Stun_Windup", taser.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.NotNull(taser.AudioSettings);
        Assert.True(taser.AudioSettings.AttachToComponent);
        Assert.Equal(2, taser.AudioSettings.AttachmentRule);
        Assert.Equal("/Game/Pioneer/Audio/Drones/Hornet/Hornet_Taser_Prepare.Hornet_Taser_Prepare", taser.AudioSettings.DefaultSoundPath);
        Assert.Equal(0.15, taser.AudioSettings.FadeOutTime);
        Assert.NotNull(taser.CameraShakeSettings);
        Assert.True(taser.CameraShakeSettings.EnableCameraShake);
        Assert.Equal(-2, taser.CameraShakeSettings.CameraShakeClassImportIndex);
        Assert.Null(taser.CameraShakeSettings.ResolvedCameraShakeClassPath);
        Assert.Null(taser.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(2500, taser.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Null(taser.CameraShakeSettings.CameraShakeFalloff);
    }

    [Fact]
    public void All_camera_shake_class_paths_remain_explicitly_null()
    {
        IEnumerable<EffectBatchFourCameraShakeSettingsRecord> shakes =
            EffectsDataAssetsBatchFourCatalog.Effects
                .Where(e => e.CameraShakeSettings is not null)
                .Select(e => e.CameraShakeSettings!);
        Assert.All(shakes, shake =>
        {
            Assert.NotNull(shake.CameraShakeClassImportIndex);
            Assert.Null(shake.ResolvedCameraShakeClassPath);
        });
    }
}
