using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-effects-dataassets-13.json</c> and explicit nulls.</summary>
public sealed class EffectsDataAssetsBatch13CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_category_counts()
    {
        Assert.Equal(25, EffectsDataAssetsBatch13Catalog.Entries.Length);
        Assert.Equal(3, EffectsDataAssetsBatch13Catalog.Entries.Count(static e => e.Category == "Gameplay"));
        Assert.Equal(22, EffectsDataAssetsBatch13Catalog.Entries.Count(static e => e.Category == "Impacts"));
        Assert.Equal(25, EffectsDataAssetsBatch13Catalog.Entries.Select(static e => e.Name).Distinct().Count());
    }

    [Fact]
    public void Verbatim_paths_setting_groups_and_explicit_nulls_match_extracted_json()
    {
        EffectsDataAssetsBatch13Entry walkerExplosion = EffectsDataAssetsBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_WalkerPayload_Explosion");
        Assert.Equal("/Game/Pioneer/Effects/Systems/Gameplay/NS_WalkerPayload_Explosion.NS_WalkerPayload_Explosion", walkerExplosion.NiagaraSettings!.DefaultNiagaraSystemPath);
        Assert.Equal("/Game/Pioneer/Audio/Explosions/Explosion_Large.Explosion_Large", walkerExplosion.AudioSettings!.DefaultSoundPath);
        Assert.Equal(-2, walkerExplosion.CameraShakeSettings!.CameraShakeClassImport);
        Assert.Null(walkerExplosion.CameraShakeSettings.CameraShakeClassPath);
        Assert.Null(walkerExplosion.ForceFeedbackSettings);

        EffectsDataAssetsBatch13Entry xRounds = EffectsDataAssetsBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_Impact_XRounds");
        Assert.True(xRounds.NiagaraSettings!.UseNiagaraDataChannel);
        Assert.Equal("/Game/Pioneer/Effects/DataChannels/NDC_BulletImpacts.NDC_BulletImpacts", xRounds.NiagaraSettings.NiagaraDataChannelPath);
        Assert.Equal("/Game/Pioneer/Effects/ForceFeedback/FFE_Short.FFE_Short", xRounds.ForceFeedbackSettings!.ForceFeedbackEffectPath);
        Assert.Null(xRounds.CameraShakeSettings!.CameraShakeClassPath);

        EffectsDataAssetsBatch13Entry energyShotgun = EffectsDataAssetsBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_Impacts_EnergyShotgun");
        Assert.Null(energyShotgun.NiagaraSettings);
        Assert.NotNull(energyShotgun.AudioSettings);
        Assert.Null(energyShotgun.DecalSettings);
        Assert.Null(energyShotgun.CameraShakeSettings);
        Assert.Null(energyShotgun.ForceFeedbackSettings);

        EffectsDataAssetsBatch13Entry fireAddon = EffectsDataAssetsBatch13Catalog.Entries
            .Single(static e => e.Name == "DA_Impacts_Incendiary_FireAddon");
        Assert.NotNull(fireAddon.NiagaraSettings);
        Assert.Null(fireAddon.AudioSettings);
        Assert.Null(fireAddon.DecalSettings);
        Assert.Null(fireAddon.CameraShakeSettings);
        Assert.Null(fireAddon.ForceFeedbackSettings);
    }
}
