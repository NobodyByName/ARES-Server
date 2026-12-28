using System.Collections.Immutable;
using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiMoviesBatch1Catalog"/>.
/// </summary>
public sealed class UiMoviesBatch1CatalogTests
{
    [Fact]
    public void StreamingVideoSettings_MatchesExtractedCdnDomain()
    {
        UiMovieStreamingVideoSettingsDefinition settings = UiMoviesBatch1Catalog.StreamingVideoSettings;

        Assert.Equal("DA_StreamingVideoSettings", settings.Name);
        Assert.Equal("/Game/Pioneer/UI/Movies/DA_StreamingVideoSettings", settings.DataAssetPackage);
        Assert.Equal("content-cdn.es-pio.net", settings.VideoCdnDomain);
    }

    [Fact]
    public void AllVideos_ContainsNineEntriesWithExactValuesAndNullRefs()
    {
        ImmutableArray<UiMovieVideoDefinition> videos = UiMoviesBatch1Catalog.AllVideos;

        Assert.Equal(9, videos.Length);
        Assert.Equal(9, videos.Select(v => v.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, videos.Select(v => v.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (UiMovieVideoDefinition video in videos)
        {
            Assert.StartsWith("/Game/Pioneer/UI/Movies/", video.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(video.SoundMixer);
            Assert.Null(video.Subtitles);
            Assert.Equal(2, video.DevelopmentAvailability);
            Assert.Single(video.CookTags);
        }

        UiMovieVideoDefinition sunset = videos.Single(v => v.Name == "DA_Expeditions_Sunset_01");
        Assert.Equal("UI.Video.Expeditions.Sunset_01", sunset.VideoTag);
        Assert.Equal("MusicEvents.ExpeditionsSunset", sunset.MusicTag);
        Assert.Null(sunset.VideoPersistenceTag);
        Assert.Null(sunset.MixerReleaseTimeFromEnd);
        Assert.Equal(0.57d, sunset.AudioVolume);

        UiMovieVideoDefinition pendola = videos.Single(v => v.Name == "DA_Video_MapUnlock_PendolaPass");
        Assert.Null(pendola.VideoPersistenceTag);
        Assert.Null(pendola.AudioVolume);
        Assert.Equal(2d, pendola.MixerReleaseTimeFromEnd);

        UiMovieVideoDefinition riven = videos.Single(v => v.Name == "DA_Video_MapUnlock_RivenTides");
        Assert.Equal("Online.Release.1.26", riven.CookTags[0]);
        Assert.Equal(0.7d, riven.AudioVolume);

        UiMovieVideoDefinition juanito = videos.Single(v => v.Name == "DA_Video_NPC_Juanito_Unlock");
        Assert.Equal("Online.Release.1.29", juanito.CookTags[0]);
        Assert.Equal(0.68d, juanito.AudioVolume);
        Assert.Equal(0.5d, juanito.MixerReleaseTimeFromEnd);
    }

    [Fact]
    public void AllOnscreenTitlesAndUndecodedSubtitles_MatchExtractedData()
    {
        ImmutableArray<UiMovieOnscreenTitlesDefinition> titles = UiMoviesBatch1Catalog.AllOnscreenTitles;

        Assert.Equal(3, titles.Length);
        Assert.Equal(3, titles.Select(t => t.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (UiMovieOnscreenTitlesDefinition asset in titles)
        {
            foreach (UiMovieOnscreenTitleCue cue in asset.Titles)
            {
                Assert.Null(cue.Widget);
                Assert.Null(cue.Text.Source);
                Assert.True(cue.EndTime > cue.StartTime);
                foreach (UiMovieOnscreenTitleTextEntry entry in cue.Texts)
                {
                    Assert.Null(entry.Text.Source);
                }
            }
        }

        UiMovieOnscreenTitlesDefinition shani = titles.Single(t => t.Name == "DA_FTUE_Meeting_Shani_OnscreenTitles");
        Assert.Single(shani.Titles);
        Assert.Equal(0d, shani.Titles[0].StartTime);
        Assert.Equal(20d, shani.Titles[0].EndTime);
        Assert.Equal(0.7d, shani.Titles[0].RampUpTime);
        Assert.Equal(0.7d, shani.Titles[0].RampDownTime);

        UiMovieOnscreenTitlesDefinition wanderer = titles.Single(t => t.Name == "DA_FTUE_The_Wanderer_OnscreenTitles");
        Assert.Equal(5, wanderer.Titles.Length);
        Assert.Equal("None", wanderer.Titles[0].Texts[1].Text.History);
        Assert.Null(wanderer.Titles[0].Texts[1].Text.Namespace);
        Assert.Null(wanderer.Titles[0].Texts[1].Text.Key);
        Assert.Equal(1.4d, wanderer.Titles[4].RampDownTime);

        UiMovieOnscreenTitlesDefinition speranza = titles.Single(t => t.Name == "DA_Welcome_to_Speranza_OnscreenTitles");
        Assert.Single(speranza.Titles);
        Assert.Equal(2.8d, speranza.Titles[0].StartTime);
        Assert.Equal(6.5d, speranza.Titles[0].EndTime);

        ImmutableArray<UiMovieUndecodedSubtitleDefinition> undecoded = UiMoviesBatch1Catalog.UndecodedSubtitles;
        Assert.Equal(12, undecoded.Length);
        Assert.Equal(12, undecoded.Select(u => u.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Contains(undecoded, u => u.Name == "DA_Projects_Outpost_Completition_Subtitles");
        foreach (UiMovieUndecodedSubtitleDefinition entry in undecoded)
        {
            Assert.Null(entry.DecodedData);
            Assert.Contains("SubtitleCue", entry.DecodeError, StringComparison.Ordinal);
        }
    }
}
