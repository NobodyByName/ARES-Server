using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets from <c>next-batch-effects-dataassets-17.json</c> and explicit nulls.</summary>
public sealed class EffectsDataAssetsBatch17CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_items_assets_and_expected_groups()
    {
        Assert.Equal(25, EffectsDataAssetsBatch17Catalog.Entries.Length);
        Assert.Equal(20, EffectsDataAssetsBatch17Catalog.Entries.Count(static e => e.Name.StartsWith("DA_Grab_", StringComparison.Ordinal)));
        Assert.Equal(4, EffectsDataAssetsBatch17Catalog.Entries.Count(static e => e.Name.StartsWith("DA_Pickup", StringComparison.Ordinal)));
        Assert.Equal(1, EffectsDataAssetsBatch17Catalog.Entries.Count(static e => e.NiagaraSettings is not null));
        Assert.All(EffectsDataAssetsBatch17Catalog.Entries, static e =>
        {
            Assert.Equal("Items", e.Category);
            Assert.NotNull(e.AudioSettings);
            Assert.Null(e.DecalSettings);
            Assert.Null(e.CameraShakeSettings);
            Assert.Null(e.ForceFeedbackSettings);
        });
    }

    [Fact]
    public void Verbatim_sound_and_niagara_paths_match_extracted_json()
    {
        EffectsDataAssetsBatch17Entry plastics = EffectsDataAssetsBatch17Catalog.Entries
            .Single(static e => e.Name == "DA_Grab_Plastics");
        Assert.Contains("Grab_PlasticTrash", plastics.AudioSettings!.DefaultSoundPath);

        EffectsDataAssetsBatch17Entry shield = EffectsDataAssetsBatch17Catalog.Entries
            .Single(static e => e.Name == "DA_ShieldChargerSmall_Complete");
        Assert.Contains("ShieldChargerSmall_Complete", shield.AudioSettings!.DefaultSoundPath);
        Assert.Contains("NS_Armor_Recharge_Small", shield.NiagaraSettings!.DefaultNiagaraSystemPath);
    }
}
