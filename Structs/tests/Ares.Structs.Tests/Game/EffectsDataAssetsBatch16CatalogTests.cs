using Ares.Structs.Game.Effects;

namespace Ares.Structs.Tests.Game;

public sealed class EffectsDataAssetsBatch16CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, EffectsDataAssetsBatch16Catalog.PackageCount);
        Assert.Equal(25, EffectsDataAssetsBatch16Catalog.ExportCount);
        Assert.Equal(25, EffectsDataAssetsBatch16Catalog.CompleteExportCount);
        Assert.Equal(25, EffectsDataAssetsBatch16Catalog.Entries.Count);
    }

    [Fact]
    public void EntriesPreserveVerbatimAudioSettingsAndNullAbsentFadeOutTime()
    {
        Assert.All(EffectsDataAssetsBatch16Catalog.Entries, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.True(entry.AudioSettings.AttachToComponent);
            Assert.Equal(2, entry.AudioSettings.AttachmentRule);
            Assert.False(string.IsNullOrWhiteSpace(entry.AudioSettings.DefaultSoundPath));
        });

        EffectsDataAssetsBatch16Entry pliars = EffectsDataAssetsBatch16Catalog.Entries
            .Single(e => e.AssetName == "DA_Grab_MetalPliars");
        Assert.Equal("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalPliars.Grab_MetalPliars", pliars.AudioSettings.DefaultSoundPath);
        Assert.Equal(1, pliars.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch16Entry shotgunMag = EffectsDataAssetsBatch16Catalog.Entries
            .Single(e => e.AssetName == "DA_Grab_Mag_Shotgun");
        Assert.Equal("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Mag_Medium.Grab_Mag_Medium", shotgunMag.AudioSettings.DefaultSoundPath);
        Assert.Equal(1, shotgunMag.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch16Entry metalScrap = EffectsDataAssetsBatch16Catalog.Entries
            .Single(e => e.AssetName == "DA_Grab_MetalScrap");
        Assert.Equal("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ScrapMetalBox.Grab_ScrapMetalBox", metalScrap.AudioSettings.DefaultSoundPath);
        Assert.Null(metalScrap.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch16Entry oldBatteries = EffectsDataAssetsBatch16Catalog.Entries
            .Single(e => e.AssetName == "DA_Grab_OldBatteries");
        Assert.Equal("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalBatteries.Grab_MetalBatteries", oldBatteries.AudioSettings.DefaultSoundPath);
        Assert.Null(oldBatteries.AudioSettings.FadeOutTime);

        EffectsDataAssetsBatch16Entry plant = EffectsDataAssetsBatch16Catalog.Entries
            .Single(e => e.AssetName == "DA_Grab_Plant");
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Complete.Scavenge_Plant_Complete", plant.AudioSettings.DefaultSoundPath);
        Assert.Null(plant.AudioSettings.FadeOutTime);

        Assert.Equal(13, EffectsDataAssetsBatch16Catalog.Entries.Count(e => e.AudioSettings.FadeOutTime == 1));
        Assert.Equal(12, EffectsDataAssetsBatch16Catalog.Entries.Count(e => e.AudioSettings.FadeOutTime is null));
    }
}
