namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_Persistence_GenericMedia_*</c> export from <c>/Game/Pioneer/Online/GenericMedia/</c>.
/// </summary>
public sealed record OnlineGenericMediaBatch3PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog for extracted batch 3 from <c>/Game/Pioneer/Online/GenericMedia/</c> (25 packages / 25 exports).
/// </summary>
public static class OnlineGenericMediaBatch3Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;

    public static IReadOnlyList<OnlineGenericMediaBatch3PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_GenericMedia_Codex_ARC_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Landscape", "Online.GenericMedia.Image.Codex_ARC_Landscape", 1199304116),
        new("DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_EntryTile", "Online.GenericMedia.Image.Codex_ARC_LaserRocketeer_EntryTile", -1284732092),
        new("DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_LaserRocketeer_Landscape", "Online.GenericMedia.Image.Codex_ARC_LaserRocketeer_Landscape", 676528192),
        new("DA_Persistence_GenericMedia_Codex_ARC_Leaper_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Leaper_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Leaper_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Leaper_EntryTile", 114084203),
        new("DA_Persistence_GenericMedia_Codex_ARC_Leaper_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Leaper_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Leaper_Landscape", "Online.GenericMedia.Image.Codex_ARC_Leaper_Landscape", -1897453813),
        new("DA_Persistence_GenericMedia_Codex_ARC_Meerkat_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Meerkat_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Meerkat_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Meerkat_EntryTile", -261995873),
        new("DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape", "Online.GenericMedia.Image.Codex_ARC_Meerkat_Landscape", -993393461),
        new("DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape_2", "DA_Persistence_GenericMedia_Codex_ARC_Meerkat_Landscape_2", "Online.GenericMedia.Image.Codex_ARC_Meerkat_Landscape_2", -613520801),
        new("DA_Persistence_GenericMedia_Codex_ARC_Monolith_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Monolith_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Monolith_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Monolith_EntryTile", 358447414),
        new("DA_Persistence_GenericMedia_Codex_ARC_Monolith_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Monolith_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Monolith_Landscape", "Online.GenericMedia.Image.Codex_ARC_Monolith_Landscape", 1089202879),
        new("DA_Persistence_GenericMedia_Codex_ARC_Pop_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Pop_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Pop_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Pop_EntryTile", 2143741041),
        new("DA_Persistence_GenericMedia_Codex_ARC_Pop_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Pop_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Pop_Landscape", "Online.GenericMedia.Image.Codex_ARC_Pop_Landscape", 1516939749),
        new("DA_Persistence_GenericMedia_Codex_ARC_Probe_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Probe_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Probe_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Probe_EntryTile", 1067823904),
        new("DA_Persistence_GenericMedia_Codex_ARC_Probe_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Probe_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Probe_Landscape", "Online.GenericMedia.Image.Codex_ARC_Probe_Landscape", 610685240),
        new("DA_Persistence_GenericMedia_Codex_ARC_Queen_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Queen_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Queen_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Queen_EntryTile", 1150951587),
        new("DA_Persistence_GenericMedia_Codex_ARC_Queen_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Queen_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Queen_Landscape", "Online.GenericMedia.Image.Codex_ARC_Queen_Landscape", -1846717383),
        new("DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Reclaimer_EntryTile", -1777764432),
        new("DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Reclaimer_Landscape", "Online.GenericMedia.Image.Codex_ARC_Reclaimer_Landscape", -154888047),
        new("DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Rocketeer_EntryTile", -980625404),
        new("DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Rocketeer_Landscape", "Online.GenericMedia.Image.Codex_ARC_Rocketeer_Landscape", -1331287540),
        new("DA_Persistence_GenericMedia_Codex_ARC_Shredder_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Shredder_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Shredder_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Shredder_EntryTile", 1693950036),
        new("DA_Persistence_GenericMedia_Codex_ARC_Snitch_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Snitch_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Snitch_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Snitch_EntryTile", -389206442),
        new("DA_Persistence_GenericMedia_Codex_ARC_Snitch_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Snitch_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Snitch_Landscape", "Online.GenericMedia.Image.Codex_ARC_Snitch_Landscape", -1874538905),
        new("DA_Persistence_GenericMedia_Codex_ARC_Spotter_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Spotter_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Spotter_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Spotter_EntryTile", -994192230),
        new("DA_Persistence_GenericMedia_Codex_ARC_Spotter_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Spotter_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Spotter_Landscape", "Online.GenericMedia.Image.Codex_ARC_Spotter_Landscape", -601620525),
    ];
}
