namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_Persistence_GenericMedia_*</c> export from <c>/Game/Pioneer/Online/GenericMedia/</c>.
/// </summary>
public sealed record OnlineGenericMediaBatch9PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog for extracted batch 9 from <c>/Game/Pioneer/Online/GenericMedia/</c> (25 packages / 25 exports).
/// </summary>
public static class OnlineGenericMediaBatch9Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;

    public static IReadOnlyList<OnlineGenericMediaBatch9PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_GenericMedia_Codex_Topside_RivenTides_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Topside_RivenTides_Landscape", "DA_Persistence_GenericMedia_Codex_Topside_RivenTides_Landscape", "Online.GenericMedia.Image.Codex_Topside_RivenTides_Landscape", 493275232),
        new("DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile", "DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile", "Online.GenericMedia.Image.Codex_Topside_TheStorm_EntryTile", -780092840),
        new("DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile2", "DA_Persistence_GenericMedia_Codex_Topside_TheStorm_EntryTile2", "Online.GenericMedia.Image.Codex_Topside_TheStorm_EntryTile2", -919695029),
        new("DA_Persistence_GenericMedia_Codex_Topside_TheStorm_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Topside_TheStorm_Landscape", "DA_Persistence_GenericMedia_Codex_Topside_TheStorm_Landscape", "Online.GenericMedia.Image.Codex_Topside_TheStorm_Landscape", -918113992),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_1", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_1", "DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_1", "Online.GenericMedia.Image.Codex_WinterEvent_EntryTile_1", 1953902241),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_2", "DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_2", "Online.GenericMedia.Image.Codex_WinterEvent_EntryTile_2", -632398615),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_3", "DA_Persistence_GenericMedia_Codex_WinterEvent_EntryTile_3", "Online.GenericMedia.Image.Codex_WinterEvent_EntryTile_3", 1190376609),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_FreeForm", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_FreeForm", "DA_Persistence_GenericMedia_Codex_WinterEvent_FreeForm", "Online.GenericMedia.Image.Codex_WinterEvent_FreeForm", -1738363296),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_1", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_1", "DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_1", "Online.GenericMedia.Image.Codex_WinterEvent_Landscape_1", -220055674),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_2", "DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_2", "Online.GenericMedia.Image.Codex_WinterEvent_Landscape_2", 1456492464),
        new("DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_3", "DA_Persistence_GenericMedia_Codex_WinterEvent_Landscape_3", "Online.GenericMedia.Image.Codex_WinterEvent_Landscape_3", 559159532),
        new("DA_Persistence_GenericMedia_Hornet_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Hornet_Landscape", "DA_Persistence_GenericMedia_Hornet_Landscape", "Online.GenericMedia.Image.Hornet_Landscape", 1064864600),
        new("DA_Persistence_GenericMedia_Hornet_Portrait", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Hornet_Portrait", "DA_Persistence_GenericMedia_Hornet_Portrait", "Online.GenericMedia.Image.Hornet_Portrait", -2139022397),
        new("DA_Persistence_GenericMedia_Hornet_Square", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Hornet_Square", "DA_Persistence_GenericMedia_Hornet_Square", "Online.GenericMedia.Image.Hornet_Square", -1042393345),
        new("DA_Persistence_GenericMedia_LiveEvent05", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent05", "DA_Persistence_GenericMedia_LiveEvent05", "Online.GenericMedia.Image.LiveEvents_ForgottenRelics", -213711104),
        new("DA_Persistence_GenericMedia_LiveEvent_03", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_03", "DA_Persistence_GenericMedia_LiveEvent_03", "Online.GenericMedia.Image.LiveEvents_03", -1343870140),
        new("DA_Persistence_GenericMedia_LiveEvent_03_Phase", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_03_Phase", "DA_Persistence_GenericMedia_LiveEvent_03_Phase", "Online.GenericMedia.Image.LiveEvents_03.PhaseImage", -406200372),
        new("DA_Persistence_GenericMedia_LiveEvent_MapUnlock", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_MapUnlock", "DA_Persistence_GenericMedia_LiveEvent_MapUnlock", "Online.GenericMedia.Image.LiveEvents_MapUnlock", -1993154976),
        new("DA_Persistence_GenericMedia_LiveEvent_MiniatureVoyages", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_MiniatureVoyages", "DA_Persistence_GenericMedia_LiveEvent_MiniatureVoyages", "Online.GenericMedia.Image.LiveEvents_MiniatureVoyages", 415186473),
        new("DA_Persistence_GenericMedia_LiveEvent_TheTunnels", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_TheTunnels", "DA_Persistence_GenericMedia_LiveEvent_TheTunnels", "Online.GenericMedia.Image.LiveEvents_Tunnels", 499530154),
        new("DA_Persistence_GenericMedia_LiveEvent_WinterEvent", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_LiveEvent_WinterEvent", "DA_Persistence_GenericMedia_LiveEvent_WinterEvent", "Online.GenericMedia.Image.LiveEvents_WinterEvent", 1358875572),
        new("DA_Persistence_GenericMedia_Mastery1", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery1", "DA_Persistence_GenericMedia_Mastery1", "Online.GenericMedia.Image.Mastery1", -1616679009),
        new("DA_Persistence_GenericMedia_Mastery1_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery1_2", "DA_Persistence_GenericMedia_Mastery1_2", "Online.GenericMedia.Image.Mastery1_2", -1456152419),
        new("DA_Persistence_GenericMedia_Mastery1_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery1_3", "DA_Persistence_GenericMedia_Mastery1_3", "Online.GenericMedia.Image.Mastery1_3", 50445772),
        new("DA_Persistence_GenericMedia_Mastery2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery2", "DA_Persistence_GenericMedia_Mastery2", "Online.GenericMedia.Image.Mastery2", -988336942),
    ];
}
