using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 27 cooked assets (27 exports) from <c>next-batch-ui-movies-3.json</c> and explicit nulls.</summary>
public sealed class UiMoviesBatch3CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_seven_assets_across_two_groups()
    {
        int total =
            UiMoviesBatch3Catalog.VideoEntries.Length +
            UiMoviesBatch3Catalog.UndecodedSubtitleEntries.Length;

        Assert.Equal(27, total);
        Assert.Equal(24, UiMoviesBatch3Catalog.VideoEntries.Length);
        Assert.Equal(3, UiMoviesBatch3Catalog.UndecodedSubtitleEntries.Length);
    }

    [Fact]
    public void Video_entries_preserve_exact_casing_and_verbatim_quest_intro_tags()
    {
        UiMoviesBatch3VideoDefinition whenFalls = UiMoviesBatch3Catalog.VideoEntries
            .Single(v => v.Name == "DA_Video_QuestOutro_WhenEverythingFalls");
        Assert.Equal("DA_Video_QuestOutro_WHenEverythingFalls", whenFalls.ExportName);
        Assert.Equal("UI.Video.QuestOutro.WhenEverythingFalls", whenFalls.VideoTag);
        Assert.Equal(0.9, whenFalls.AudioVolume);
        Assert.Null(whenFalls.MixerReleaseTimeFromEnd);

        string[] questOutroWithIntroTag =
        [
            "DA_Video_QuestOutro_Communication_Hideout",
            "DA_Video_QuestOutro_Echoes_of_Victory_Ridge",
            "DA_Video_QuestOutro_Into_The_Fray",
            "DA_Video_QuestOutro_Switching_The_Supply",
            "DA_Video_QuestOutro_Symbol_Of_Unification",
            "DA_Video_QuestOutro_The_Root_of_the_Matter",
        ];

        Assert.All(questOutroWithIntroTag, assetName =>
        {
            UiMoviesBatch3VideoDefinition entry = UiMoviesBatch3Catalog.VideoEntries.Single(v => v.Name == assetName);
            Assert.StartsWith("UI.Video.QuestIntro.", entry.VideoTag, StringComparison.Ordinal);
            Assert.NotNull(entry.VideoPersistenceTag);
            Assert.StartsWith("UI.PersistentPlayerKey.QuestIntro.", entry.VideoPersistenceTag, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Videos_and_subtitles_leave_undecoded_exports_and_unresolved_refs_null()
    {
        Assert.All(UiMoviesBatch3Catalog.VideoEntries, v =>
        {
            Assert.Null(v.SoundMixerPath);
            Assert.Null(v.SubtitlesPath);
            Assert.Equal(2, v.DevelopmentAvailability);
            Assert.Single(v.CookTags);
        });

        Assert.Equal(
            ["Online.Release.1.17"],
            UiMoviesBatch3Catalog.VideoEntries.Single(v => v.Name == "DA_Video_QuestOutro_GroundBreaking").CookTags);
        Assert.Equal(
            ["Online.Release.2.9"],
            UiMoviesBatch3Catalog.VideoEntries.Single(v => v.Name == "DA_Video_StartInformation_Background_FlickeringFlames").CookTags);
        Assert.Equal(
            ["Online.Release.2.0"],
            UiMoviesBatch3Catalog.VideoEntries.Single(v => v.Name == "DA_Video_StartInformation_Takeover_PendolaPass").CookTags);

        Assert.All(UiMoviesBatch3Catalog.UndecodedSubtitleEntries, s =>
        {
            Assert.Contains("SubtitleCue has no known layout", s.SchemaStatus, StringComparison.Ordinal);
            Assert.Null(s.Properties);
        });
    }
}
