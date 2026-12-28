using System.Collections.Immutable;

namespace Ares.Structs.Game.UI;

/// <summary>
/// Verified cooked properties for <c>DA_StreamingVideoSettings</c>.
/// </summary>
public sealed record UiMovieStreamingVideoSettingsDefinition(
    string Name,
    string DataAssetPackage,
    string VideoCdnDomain);

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Video_*</c> or <c>DA_Expeditions_*</c> asset in
/// <c>/Game/Pioneer/UI/Movies/</c> batch 1. Unresolved object import references (<c>SoundMixer</c>, <c>Subtitles</c>)
/// and absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record UiMovieVideoDefinition(
    string Name,
    string DataAssetPackage,
    string VideoTag,
    string? VideoPersistenceTag,
    string? MusicTag,
    string? SoundMixer,
    double? MixerReleaseTimeFromEnd,
    string Video,
    double? AudioVolume,
    string? Subtitles,
    int DevelopmentAvailability,
    ImmutableArray<string> CookTags);

/// <summary>
/// Verified localization entry inside an onscreen title cue. Empty strings from cooked data are normalized to <c>null</c>.
/// </summary>
public sealed record UiMovieLocalizedText(
    string History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Verified keyed text entry inside an onscreen title cue's <c>Texts</c> map.
/// </summary>
public sealed record UiMovieOnscreenTitleTextEntry(
    string Slot,
    UiMovieLocalizedText Text);

/// <summary>
/// Verified cue inside an onscreen titles asset. Unresolved <c>Widget</c> import references remain explicitly <c>null</c>.
/// </summary>
public sealed record UiMovieOnscreenTitleCue(
    UiMovieLocalizedText Text,
    double StartTime,
    double EndTime,
    double RampUpTime,
    double RampDownTime,
    string? Widget,
    ImmutableArray<UiMovieOnscreenTitleTextEntry> Texts);

/// <summary>
/// Verified cooked properties for an onscreen titles data asset in <c>/Game/Pioneer/UI/Movies/</c> batch 1.
/// </summary>
public sealed record UiMovieOnscreenTitlesDefinition(
    string Name,
    string DataAssetPackage,
    ImmutableArray<UiMovieOnscreenTitleCue> Titles);

/// <summary>
/// Subtitle data asset whose schema decode failed on the unknown <c>SubtitleCue</c> struct layout; payload remains explicitly <c>null</c>.
/// </summary>
public sealed record UiMovieUndecodedSubtitleDefinition(
    string Name,
    string DataAssetPackage,
    string? DecodedData,
    string DecodeError);

/// <summary>
/// Extracted UI movie definitions (batch 1: 25 packages / 25 exports from <c>/Game/Pioneer/UI/Movies/</c>)
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class UiMoviesBatch1Catalog
{
    private const string SubtitleTable = "/Game/Pioneer/UI/Localization/ST_VideoSubtitles.ST_VideoSubtitles";

    /// <summary>Decoded <c>DA_StreamingVideoSettings</c> asset.</summary>
    public static UiMovieStreamingVideoSettingsDefinition StreamingVideoSettings { get; } = new(
        "DA_StreamingVideoSettings",
        "/Game/Pioneer/UI/Movies/DA_StreamingVideoSettings",
        "content-cdn.es-pio.net");

    /// <summary>All 9 decoded <c>DA_Video_*</c> and <c>DA_Expeditions_*</c> assets in batch 1.</summary>
    public static ImmutableArray<UiMovieVideoDefinition> AllVideos { get; } = ImmutableArray.Create<UiMovieVideoDefinition>(
        new UiMovieVideoDefinition(
            "DA_Expeditions_Sunset_01",
            "/Game/Pioneer/UI/Movies/Expeditions/DA_Expeditions_Sunset_01",
            "UI.Video.Expeditions.Sunset_01",
            null,
            "MusicEvents.ExpeditionsSunset",
            null,
            null,
            "/Game/Pioneer/UI/Movies/Expeditions/FMS_Expedition_Sunset_01.FMS_Expedition_Sunset_01",
            0.57d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_BlueGate",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_BlueGate",
            "UI.Video.MapUnlock.BlueGate",
            "UI.PersistentPlayerKey.MapUnlock.BlueGate",
            null,
            null,
            0.5d,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_BlueGate.FMS_MapUnlock_BlueGate",
            1.1d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_BuriedCity",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_BuriedCity",
            "UI.Video.MapUnlock.BuriedCity",
            "UI.PersistentPlayerKey.MapUnlock.BuriedCity",
            null,
            null,
            null,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_BuriedCity.FMS_MapUnlock_BuriedCity",
            1.5d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_PendolaPass",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_PendolaPass",
            "UI.Video.MapUnlock.PendolaPass",
            null,
            null,
            null,
            2d,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_PendolaPass.FMS_MapUnlock_PendolaPass",
            null,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_RivenTides",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_RivenTides",
            "UI.Video.MapUnlock.RivenTides",
            "UI.PersistentPlayerKey.MapUnlock.RivenTides",
            null,
            null,
            2d,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_RivenTides.FMS_MapUnlock_RivenTides",
            0.7d,
            null,
            2,
            ImmutableArray.Create("Online.Release.1.26")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_Spaceport",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_Spaceport",
            "UI.Video.MapUnlock.Spaceport",
            "UI.PersistentPlayerKey.MapUnlock.Spaceport",
            null,
            null,
            4d,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_Spaceport.FMS_MapUnlock_Spaceport",
            1.5d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_MapUnlock_StellaMontis",
            "/Game/Pioneer/UI/Movies/MapUnlock/DA_Video_MapUnlock_StellaMontis",
            "UI.Video.MapUnlock.StellaMontis",
            "UI.PersistentPlayerKey.MapUnlock.StellaMontis",
            null,
            null,
            2d,
            "/Game/Pioneer/UI/Movies/MapUnlock/FMS_MapUnlock_StellaMontis.FMS_MapUnlock_StellaMontis",
            1.5d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base")),
        new UiMovieVideoDefinition(
            "DA_Video_NPC_Juanito_Unlock",
            "/Game/Pioneer/UI/Movies/NPC/DA_Video_NPC_Juanito_Unlock",
            "UI.Video.NPC.Juanito.Unlock",
            "UI.PersistentPlayerKey.NPC.Juanito.Unlock.Video",
            null,
            null,
            0.5d,
            "/Game/Pioneer/UI/Movies/NPC/FMS_NPC_Juanito_Unlock.FMS_NPC_Juanito_Unlock",
            0.68d,
            null,
            2,
            ImmutableArray.Create("Online.Release.1.29")),
        new UiMovieVideoDefinition(
            "DA_Video_FlickeringFlames_Part1_Completion",
            "/Game/Pioneer/UI/Movies/Projects/DA_Video_FlickeringFlames_Part1_Completion",
            "UI.Video.Projects.Completion.FlickeringFlames_Part1",
            null,
            null,
            null,
            null,
            "/Game/Pioneer/UI/Movies/Projects/FMS_FlickeringFlames_Part1_Completion.FMS_FlickeringFlames_Part1_Completion",
            0.9d,
            null,
            2,
            ImmutableArray.Create("Online.Release.Base"))
    );

    /// <summary>All 3 decoded onscreen titles assets in batch 1.</summary>
    public static ImmutableArray<UiMovieOnscreenTitlesDefinition> AllOnscreenTitles { get; } = ImmutableArray.Create<UiMovieOnscreenTitlesDefinition>(
        item1: new UiMovieOnscreenTitlesDefinition(
            "DA_FTUE_Meeting_Shani_OnscreenTitles",
            "/Game/Pioneer/UI/Movies/FTUE/DA_FTUE_Meeting_Shani_OnscreenTitles",
            ImmutableArray.Create<UiMovieOnscreenTitleCue>(
                item: new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_MEETINGSHANI_ONSCREEN_TOLEDOSPERANZA", null),
                    0d,
                    20d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        new UiMovieOnscreenTitleTextEntry("Subtitle", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_MEETINGSHANI_ONSCREEN_TOLEDOSPERANZA", null)),
                        new UiMovieOnscreenTitleTextEntry("Title", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_MEETINGSHANI_ONSCREEN_SHANISECURITY", null)))))),
        item2: new UiMovieOnscreenTitlesDefinition(
            "DA_FTUE_The_Wanderer_OnscreenTitles",
            "/Game/Pioneer/UI/Movies/FTUE/DA_FTUE_The_Wanderer_OnscreenTitles",
            ImmutableArray.Create<UiMovieOnscreenTitleCue>(
                new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_RUSTBELTSOUTHCALABRETTA", null),
                    6d,
                    42d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        new UiMovieOnscreenTitleTextEntry("Subtitle", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_RUSTBELTSOUTHCALABRETTA", null)),
                        new UiMovieOnscreenTitleTextEntry("Title", new UiMovieLocalizedText("None", null, null, null)))),
                new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0011_ALT1", null),
                    42d,
                    48d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        new UiMovieOnscreenTitleTextEntry("Text", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0011_ALT1", null)),
                        new UiMovieOnscreenTitleTextEntry("Text_1", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0010_ALT1", null)))),
                new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0012_ALT2", null),
                    50d,
                    57d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        new UiMovieOnscreenTitleTextEntry("Text", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0012", null)),
                        new UiMovieOnscreenTitleTextEntry("Text_1", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0013", null)))),
                new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0014", null),
                    58d,
                    64d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        new UiMovieOnscreenTitleTextEntry("Text", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0014", null)),
                        new UiMovieOnscreenTitleTextEntry("Text_1", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0015", null)))),
                new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0016", null),
                    65d,
                    73d,
                    0.7d,
                    1.4d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        item: new UiMovieOnscreenTitleTextEntry("Text", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_TT2_THEWANDERER_ONSCREEN_0016", null)))))),
        item3: new UiMovieOnscreenTitlesDefinition(
            "DA_Welcome_to_Speranza_OnscreenTitles",
            "/Game/Pioneer/UI/Movies/FTUE/DA_Welcome_to_Speranza_OnscreenTitles",
            ImmutableArray.Create<UiMovieOnscreenTitleCue>(
                item: new UiMovieOnscreenTitleCue(
                    new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_ONSCREEN_EMBARKPRESENTS", null),
                    2.8d,
                    6.5d,
                    0.7d,
                    0.7d,
                    null,
                    ImmutableArray.Create<UiMovieOnscreenTitleTextEntry>(
                        item: new UiMovieOnscreenTitleTextEntry("Text", new UiMovieLocalizedText("StringTableEntry", SubtitleTable, "ID_VIDEOSUB_ONSCREEN_EMBARKPRESENTS", null))))))
    );

    /// <summary>All 12 subtitle exports whose <c>SubtitleCue</c> struct layout is undecoded (<c>null</c>).</summary>
    public static ImmutableArray<UiMovieUndecodedSubtitleDefinition> UndecodedSubtitles { get; } = ImmutableArray.Create<UiMovieUndecodedSubtitleDefinition>(
        new UiMovieUndecodedSubtitleDefinition("DA_FTUE_Meeting_Shani_Subtitles", "/Game/Pioneer/UI/Movies/FTUE/DA_FTUE_Meeting_Shani_Subtitles", null, "error: /Game/Pioneer/UI/Movies/FTUE/DA_FTUE_Meeting_Shani_Subtitles: MediaSubtitles.Titles at offset 605: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_FTUE_The_Wanderer", "/Game/Pioneer/UI/Movies/FTUE/DA_FTUE_The_Wanderer", null, "error: /Game/Pioneer/UI/Movies/FTUE/DA_FTUE_The_Wanderer: MediaSubtitles.Titles at offset 581: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_Welcome_to_Speranza_Subtitles", "/Game/Pioneer/UI/Movies/FTUE/DA_Welcome_to_Speranza_Subtitles", null, "error: /Game/Pioneer/UI/Movies/FTUE/DA_Welcome_to_Speranza_Subtitles: MediaSubtitles.Titles at offset 605: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_BlueGate_Subtitles", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_BlueGate_Subtitles", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_BlueGate_Subtitles: MediaSubtitles.Titles at offset 605: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_BuriedCity_Subtitles", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_BuriedCity_Subtitles", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_BuriedCity_Subtitles: MediaSubtitles.Titles at offset 613: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_PendolaPass_Subtitles_01", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_PendolaPass_Subtitles_01", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_PendolaPass_Subtitles_01: MediaSubtitles.Titles at offset 621: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_RivenTides_Subtitles", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_RivenTides_Subtitles", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_RivenTides_Subtitles: MediaSubtitles.Titles at offset 613: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_Spaceport_Subtitles", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_Spaceport_Subtitles", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_Spaceport_Subtitles: MediaSubtitles.Titles at offset 613: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_MapUnlock_StellaMontis_Subtitles", "/Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_StellaMontis_Subtitles", null, "error: /Game/Pioneer/UI/Movies/MapUnlock/DA_MapUnlock_StellaMontis_Subtitles: MediaSubtitles.Titles at offset 613: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_NPC_Juanito_Unlock_Subtitles", "/Game/Pioneer/UI/Movies/NPC/DA_NPC_Juanito_Unlock_Subtitles", null, "error: /Game/Pioneer/UI/Movies/NPC/DA_NPC_Juanito_Unlock_Subtitles: MediaSubtitles.Titles at offset 605: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_Projects_Outpost_Completition_Subtitles", "/Game/Pioneer/UI/Movies/Projects/DA_Projects_Outpost_Completition_Subtitles", null, "error: /Game/Pioneer/UI/Movies/Projects/DA_Projects_Outpost_Completition_Subtitles: MediaSubtitles.Titles at offset 629: Struct SubtitleCue has no known layout"),
        new UiMovieUndecodedSubtitleDefinition("DA_Projects_Outpost_Unlock_Subtitles", "/Game/Pioneer/UI/Movies/Projects/DA_Projects_Outpost_Unlock_Subtitles", null, "error: /Game/Pioneer/UI/Movies/Projects/DA_Projects_Outpost_Unlock_Subtitles: MediaSubtitles.Titles at offset 613: Struct SubtitleCue has no known layout")
    );
}
