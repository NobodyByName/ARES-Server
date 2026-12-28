using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked <c>DA_Grab_*</c> assets from <c>next-batch-effects-dataassets-15.json</c> and explicit nulls.</summary>
public sealed class EffectsDataAssetsBatch15CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_items_assets_with_audio_only()
    {
        Assert.Equal(25, EffectsDataAssetsBatch15Catalog.Entries.Length);
        Assert.All(EffectsDataAssetsBatch15Catalog.Entries, static e =>
        {
            Assert.Equal("Items", e.Category);
            Assert.Null(e.NiagaraSettings);
            Assert.NotNull(e.AudioSettings);
            Assert.Null(e.DecalSettings);
            Assert.Null(e.CameraShakeSettings);
            Assert.Null(e.ForceFeedbackSettings);
        });
        Assert.Equal(25, EffectsDataAssetsBatch15Catalog.Entries.Select(static e => e.Name).Distinct().Count());
    }

    [Fact]
    public void Verbatim_asset_and_sound_names_match_extracted_json()
    {
        EffectsDataAssetsBatch15Entry armourHead = EffectsDataAssetsBatch15Catalog.Entries
            .Single(static e => e.Name == "DA_Grab_ArmourHead");
        Assert.Contains("Grab_Armor_Head", armourHead.AudioSettings!.DefaultSoundPath);

        EffectsDataAssetsBatch15Entry battery = EffectsDataAssetsBatch15Catalog.Entries
            .Single(static e => e.Name == "DA_Grab_Battery");
        Assert.Contains("Grab_CarBattery", battery.AudioSettings!.DefaultSoundPath);

        EffectsDataAssetsBatch15Entry guitar = EffectsDataAssetsBatch15Catalog.Entries
            .Single(static e => e.Name == "DA_Grab_Guitar");
        Assert.Contains("Grab_GuitarAcoustic", guitar.AudioSettings!.DefaultSoundPath);
    }
}
