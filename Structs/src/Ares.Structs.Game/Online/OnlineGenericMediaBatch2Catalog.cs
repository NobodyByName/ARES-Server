namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_Persistence_GenericMedia_*</c> export from <c>/Game/Pioneer/Online/GenericMedia/</c>.
/// </summary>
public sealed record OnlineGenericMediaBatch2PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog for extracted batch 2 from <c>/Game/Pioneer/Online/GenericMedia/</c> (25 packages / 25 exports).
/// </summary>
public static class OnlineGenericMediaBatch2Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;

    public static IReadOnlyList<OnlineGenericMediaBatch2PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_GenericMedia_Codex_Apollo_Media_FreeForm", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Apollo_Media_FreeForm", "DA_Persistence_GenericMedia_Codex_Apollo_Media_FreeForm", "Online.GenericMedia.Image.Codex_Apollo_Media_FreeForm", -928599955),
        new("DA_Persistence_GenericMedia_Codex_ARCCourier_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARCCourier_EntryTile", "DA_Persistence_GenericMedia_Codex_ARCCourier_EntryTile", "Online.GenericMedia.Image.Codex_ARCCourier_EntryTile", -1596986663),
        new("DA_Persistence_GenericMedia_Codex_ARCCourier_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARCCourier_Landscape", "DA_Persistence_GenericMedia_Codex_ARCCourier_Landscape", "Online.GenericMedia.Image.Codex_ARCCourier_Landscape", 753039467),
        new("DA_Persistence_GenericMedia_Codex_ARC_Assessor_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Assessor_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Assessor_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Assessor_EntryTile", 99411743),
        new("DA_Persistence_GenericMedia_Codex_ARC_Assessor_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Assessor_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Assessor_Landscape", "Online.GenericMedia.Image.Codex_ARC_Assessor_Landscape", -801871154),
        new("DA_Persistence_GenericMedia_Codex_ARC_CategoryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_CategoryTile", "DA_Persistence_GenericMedia_Codex_ARC_CategoryTile", "Online.GenericMedia.Image.Codex_ARC_CategoryTile", -193905437),
        new("DA_Persistence_GenericMedia_Codex_ARC_Comet_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Comet_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Comet_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Comet_EntryTile", -1578259037),
        new("DA_Persistence_GenericMedia_Codex_ARC_Comet_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Comet_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Comet_Landscape", "Online.GenericMedia.Image.Codex_ARC_Comet_Landscape", -505154361),
        new("DA_Persistence_GenericMedia_Codex_ARC_Courier_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Courier_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Courier_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Courier_EntryTile", 96621004),
        new("DA_Persistence_GenericMedia_Codex_ARC_Courier_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Courier_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Courier_Landscape", "Online.GenericMedia.Image.Codex_ARC_Courier_Landscape", 1785144182),
        new("DA_Persistence_GenericMedia_Codex_ARC_Emperor_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Emperor_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Emperor_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Emperor_EntryTile", 383388671),
        new("DA_Persistence_GenericMedia_Codex_ARC_Emperor_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Emperor_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Emperor_Landscape", "Online.GenericMedia.Image.Codex_ARC_Emperor_Landscape", -2131041093),
        new("DA_Persistence_GenericMedia_Codex_ARC_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_EntryTile", "Online.GenericMedia.Image.Codex_ARC_EntryTile", 1837448349),
        new("DA_Persistence_GenericMedia_Codex_ARC_FireBall_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_FireBall_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_FireBall_EntryTile", "Online.GenericMedia.Image.Codex_ARC_FireBall_EntryTile", -1361410781),
        new("DA_Persistence_GenericMedia_Codex_ARC_Fireball_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Fireball_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Fireball_Landscape", "Online.GenericMedia.Image.Codex_ARC_Fireball_Landscape", -1550654410),
        new("DA_Persistence_GenericMedia_Codex_ARC_Firefly_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Firefly_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Firefly_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Firefly_EntryTile", -1202012233),
        new("DA_Persistence_GenericMedia_Codex_ARC_Firefly_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Firefly_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Firefly_Landscape", "Online.GenericMedia.Image.Codex_ARC_Firefly_Landscape", -210387100),
        new("DA_Persistence_GenericMedia_Codex_ARC_Frigates_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Frigates_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Frigates_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Frigates_EntryTile", 479841985),
        new("DA_Persistence_GenericMedia_Codex_ARC_Frigates_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Frigates_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Frigates_Landscape", "Online.GenericMedia.Image.Codex_ARC_Frigates_Landscape", -682553289),
        new("DA_Persistence_GenericMedia_Codex_ARC_Harvester_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Harvester_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Harvester_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Harvester_EntryTile", -884513042),
        new("DA_Persistence_GenericMedia_Codex_ARC_Harvester_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Harvester_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Harvester_Landscape", "Online.GenericMedia.Image.Codex_ARC_Harvester_Landscape", -1525001224),
        new("DA_Persistence_GenericMedia_Codex_ARC_Hornet_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Hornet_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Hornet_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Hornet_EntryTile", -579542719),
        new("DA_Persistence_GenericMedia_Codex_ARC_Hornet_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Hornet_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Hornet_Landscape", "Online.GenericMedia.Image.Codex_ARC_Hornet_Landscape", 2088700011),
        new("DA_Persistence_GenericMedia_Codex_ARC_Kebab_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Kebab_EntryTile", "DA_Persistence_GenericMedia_Codex_ARC_Kebab_EntryTile", "Online.GenericMedia.Image.Codex_ARC_Kebab_EntryTile", -1260433521),
        new("DA_Persistence_GenericMedia_Codex_ARC_Kebab_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_ARC_Kebab_Landscape", "DA_Persistence_GenericMedia_Codex_ARC_Kebab_Landscape", "Online.GenericMedia.Image.Codex_ARC_Kebab_Landscape", -1159446676),
    ];
}
