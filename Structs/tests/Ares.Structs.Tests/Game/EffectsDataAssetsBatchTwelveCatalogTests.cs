using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted effects data asset definitions in batch 12.</summary>
public sealed class EffectsDataAssetsBatchTwelveCatalogTests
{
    [Fact]
    public void CatalogCountsAndCategoriesMatchExtractedBatch()
    {
        Assert.Equal(25, EffectsDataAssetsBatchTwelveCatalog.All.Length);
        Assert.Equal(25, EffectsDataAssetsBatchTwelveCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, EffectsDataAssetsBatchTwelveCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.All(EffectsDataAssetsBatchTwelveCatalog.All, static item => Assert.Equal("Gameplay", item.Category));
    }

    [Fact]
    public void EmptyAndPartialSettingGroupsPreserveExplicitNulls()
    {
        EffectsDataAssetsBatch12Definition nightclub = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_NightclubCompletionEffect");
        Assert.Null(nightclub.NiagaraSettings);
        Assert.Null(nightclub.AudioSettings);
        Assert.Null(nightclub.CameraShakeSettings);

        EffectsDataAssetsBatch12Definition terminalActivate = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_TubeRequestTerminal_Activate");
        Assert.Null(terminalActivate.NiagaraSettings);
        Assert.NotNull(terminalActivate.AudioSettings);
        Assert.Null(terminalActivate.AudioSettings.DefaultSoundPath);
        Assert.Equal(1, terminalActivate.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch12Definition relayActivate = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_PuzzleRelay_Activate");
        Assert.NotNull(relayActivate.NiagaraSettings);
        Assert.True(relayActivate.NiagaraSettings.AttachToComponent);
        Assert.Equal(2, relayActivate.NiagaraSettings.AttachmentRule);
        Assert.Null(relayActivate.NiagaraSettings.DefaultNiagaraSystemPath);
        Assert.Equal(50, relayActivate.AudioSettings!.NormalOffset);

        EffectsDataAssetsBatch12Definition harmlessDebris = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_Redirection_TransmitterBeacon_HarmlessDebris");
        Assert.NotNull(harmlessDebris.AudioSettings);
        Assert.Equal(2, harmlessDebris.AudioSettings.AttachmentRule);
        Assert.Null(harmlessDebris.AudioSettings.DefaultSoundPath);
    }

    [Fact]
    public void CameraShakeTimingsAndShadowSettingsMatchExtractedJson()
    {
        EffectsDataAssetsBatch12Definition[] withShake = EffectsDataAssetsBatchTwelveCatalog.All
            .Where(static x => x.CameraShakeSettings is not null)
            .ToArray();
        Assert.Equal(3, withShake.Length);

        EffectsDataAssetsBatch12Definition parachute = withShake.Single(static x => x.Name == "DA_ResupplyDrop_ParachuteLoop");
        Assert.True(parachute.CameraShakeSettings!.EnableCameraShake);
        Assert.Equal(-2, parachute.CameraShakeSettings.CameraShakeClassImport);
        Assert.Null(parachute.CameraShakeSettings.CameraShakeClassPath);
        Assert.Equal(300, parachute.CameraShakeSettings.CameraShakeInnerRadius);
        Assert.Equal(3000, parachute.CameraShakeSettings.CameraShakeOuterRadius);
        Assert.Equal(2, parachute.AudioSettings!.FadeInTime);
        Assert.Equal(1.5, parachute.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch12Definition contrail = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_ResupplyDrop_Contrail");
        Assert.Equal(1, contrail.AudioSettings!.FadeInTime);
        Assert.Equal(1, contrail.AudioSettings.FadeOutTime);
        Assert.Equal(2, contrail.AudioSettings.RandomMaxStartTime);

        EffectsDataAssetsBatch12Definition tetherBreak = EffectsDataAssetsBatchTwelveCatalog.All.Single(static x => x.Name == "DA_ResupplyDrop_TetherLineBreak");
        Assert.True(tetherBreak.NiagaraSettings!.CastShadow);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Gameplay/NS_ResupplyDrop_Balloon.NS_ResupplyDrop_Balloon", tetherBreak.NiagaraSettings.DefaultNiagaraSystemPath);
    }
}
