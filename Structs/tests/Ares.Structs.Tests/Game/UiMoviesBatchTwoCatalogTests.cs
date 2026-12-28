using Ares.Structs.Game.UI;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 exports from <c>next-batch-ui-movies-2.json</c> (12 complete videos, 13 undecoded subtitles).</summary>
public sealed class UiMoviesBatchTwoCatalogTests
{
    [Fact]
    public void Videos_contains_twelve_complete_unique_exports_with_explicit_nulls()
    {
        Assert.Equal(12, UiMoviesBatchTwoCatalog.Videos.Length);
        Assert.Equal(12, UiMoviesBatchTwoCatalog.Videos.Select(v => v.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, UiMoviesBatchTwoCatalog.Videos.Select(v => v.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(UiMoviesBatchTwoCatalog.Videos, video =>
        {
            Assert.True(video.DataAssetReadComplete);
            Assert.Null(video.ResolvedSoundMixerPath);
            Assert.Null(video.ResolvedSubtitlesPath);
            Assert.Null(video.TrailingUnverifiedPayload);
            Assert.NotNull(video.VideoTag);
            Assert.NotNull(video.VideoPackageName);
            Assert.NotNull(video.VideoAssetName);
            Assert.NotNull(video.VideoAssetPath);
            Assert.Equal(2, video.DevelopmentAvailability);
            Assert.Equal(["Online.Release.Base"], video.CookTags);
        });
    }

    [Fact]
    public void Videos_preserve_exact_verbatim_completition_spelling_and_optional_fields()
    {
        UiMovieVideoDefinition outpostCompletition = UiMoviesBatchTwoCatalog.Videos
            .Single(v => v.ExportName == "DA_Video_Projects_Outpost_Completition");
        Assert.Equal("UI.Video.Projects.Outpost.Completition", outpostCompletition.VideoTag);
        Assert.Equal("/Game/Pioneer/UI/Movies/Projects/FMS_Projects_Outpost_Completition.FMS_Projects_Outpost_Completition", outpostCompletition.VideoAssetPath);
        Assert.Equal(-10, outpostCompletition.SoundMixerImportIndex);
        Assert.Equal(1.0d, outpostCompletition.MixerReleaseTimeFromEnd);
        Assert.Equal(0.7d, outpostCompletition.AudioVolume);
        Assert.Equal(-3, outpostCompletition.SubtitlesImportIndex);
        Assert.Null(outpostCompletition.VideoPersistenceTag);

        UiMovieVideoDefinition outpostUnlock = UiMoviesBatchTwoCatalog.Videos
            .Single(v => v.ExportName == "DA_Video_Projects_Outpost_Unlock");
        Assert.Equal("UI.PersistentPlayerKey.RaiderProject.Outpost.Unlocked", outpostUnlock.VideoPersistenceTag);
        Assert.Equal(0.85d, outpostUnlock.AudioVolume);

        UiMovieVideoDefinition dormantBarons = UiMoviesBatchTwoCatalog.Videos
            .Single(v => v.ExportName == "DA_Video_QuestIntro_Dormant_Barons");
        Assert.Equal("UI.Video.QuestIntro.DormantBarons", dormantBarons.VideoTag);
        Assert.Equal(1.5d, dormantBarons.MixerReleaseTimeFromEnd);
        Assert.Null(dormantBarons.AudioVolume);

        UiMovieVideoDefinition glitchedArc = UiMoviesBatchTwoCatalog.Videos
            .Single(v => v.ExportName == "DA_Video_Projects_GlitchedArc_Completition");
        Assert.Equal(0.57d, glitchedArc.AudioVolume);
        Assert.Null(glitchedArc.MixerReleaseTimeFromEnd);
        Assert.Null(glitchedArc.SubtitlesImportIndex);
    }

    [Fact]
    public void Subtitles_contains_thirteen_undecoded_exports_with_explicit_null_titles()
    {
        Assert.Equal(13, UiMoviesBatchTwoCatalog.Subtitles.Length);
        Assert.Equal(13, UiMoviesBatchTwoCatalog.Subtitles.Select(s => s.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(13, UiMoviesBatchTwoCatalog.Subtitles.Select(s => s.ExportName).Distinct(StringComparer.Ordinal).Count());

        Assert.All(UiMoviesBatchTwoCatalog.Subtitles, sub =>
        {
            Assert.False(sub.DataAssetReadComplete);
            Assert.Null(sub.Titles);
            Assert.Null(sub.TrailingUnverifiedPayload);
            Assert.Equal("ScriptImport:136c12e1cd4cb092", sub.ClassImport);
            Assert.Contains("Struct SubtitleCue has no known layout", sub.DecodeError, StringComparison.Ordinal);
        });
    }
}
