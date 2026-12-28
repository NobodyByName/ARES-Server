using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked <c>/Script/Angelscript.PersistenceDataAsset</c> entry extracted from
/// <c>/Game/Pioneer/Online/GenericMedia/</c> in batch 1.
/// </summary>
public sealed record GenericMediaBatchOnePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Exact cooked generic media persistence catalog entries extracted from
/// <c>/Game/Pioneer/Online/GenericMedia/</c> in batch 1
/// (<c>next-batch-online-genericmedia-1.json</c>: 25 packages / 25 complete
/// <c>/Script/Angelscript.PersistenceDataAsset</c> exports, 226 remaining of 251).
/// </summary>
public static class OnlineGenericMediaBatchOneCatalog
{
    public const int PackageCount = 25;
    public const int TotalExportCount = 25;
    public const int CompleteExportCount = 25;
    public const int RemainingUnextractedCount = 226;

    public static ImmutableArray<GenericMediaBatchOnePersistenceDefinition> PersistenceItems { get; } =
    [
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Bombardier_EntryTile",
            "DA_Persistence_GenericMedia_ARC_Bombardier_EntryTile",
            "Online.GenericMedia.Image.ARC_Bombardier_EntryTile",
            -1918890564),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Bombardier_Landscape",
            "DA_Persistence_GenericMedia_ARC_Bombardier_Landscape",
            "Online.GenericMedia.Image.ARC_Bombardier_Landscape",
            517187844),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Hornet",
            "DA_Persistence_GenericMedia_ARC_Hornet",
            "Online.GenericMedia.Image.ARC_Hornet",
            969299433),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Rocketeer",
            "DA_Persistence_GenericMedia_ARC_Rocketeer",
            "Online.GenericMedia.Image.ARC_Rocketeer",
            -1870669852),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Sentinel_EntryTile",
            "DA_Persistence_GenericMedia_ARC_Sentinel_EntryTile",
            "Online.GenericMedia.Image.ARC_Sentinel_EntryTile",
            2006174652),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Sentinel_Landscape",
            "DA_Persistence_GenericMedia_ARC_Sentinel_Landscape",
            "Online.GenericMedia.Image.ARC_Sentinel_Landscape",
            69747047),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Shredder_Landscape",
            "DA_Persistence_GenericMedia_ARC_Shredder_Landscape",
            "Online.GenericMedia.Image.ARC_Shredder_Landscape",
            -1426096689),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Snitch_EntryTile",
            "DA_Persistence_GenericMedia_ARC_Snitch_EntryTile",
            "Online.GenericMedia.Image.ARC_Snitch_EntryTile",
            -1077958662),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_StellaMontis_EntryTile",
            "DA_Persistence_GenericMedia_ARC_StellaMontis_EntryTile",
            "Online.GenericMedia.Image.ARC_StellaMontis_EntryTile",
            -1880716855),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_StellaMontis_Landscape",
            "DA_Persistence_GenericMedia_ARC_StellaMontis_Landscape",
            "Online.GenericMedia.Image.ARC_StellaMontis_Landscape",
            342560930),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Vaporizer_EntryTile",
            "DA_Persistence_GenericMedia_ARC_Vaporizer_EntryTile",
            "Online.GenericMedia.Image.ARC_Vaporizer_EntryTile",
            1231288812),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_Vaporizer_Landscape",
            "DA_Persistence_GenericMedia_ARC_Vaporizer_Landscape",
            "Online.GenericMedia.Image.ARC_Vaporizer_Landscape",
            283518005),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_WaterWorks_EntryTile",
            "DA_Persistence_GenericMedia_ARC_WaterWorks_EntryTile",
            "Online.GenericMedia.Image.ARC_WaterWorks_EntryTile",
            287387502),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_ARC_WaterWorks_Landscape",
            "DA_Persistence_GenericMedia_ARC_WaterWorks_Landscape",
            "Online.GenericMedia.Image.ARC_WaterWorks_Landscape",
            873823191),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Celeste_Landscape",
            "DA_Persistence_GenericMedia_Celeste_Landscape",
            "Online.GenericMedia.Image.Celeste_Landscape",
            -850034219),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Celeste_Portrait",
            "DA_Persistence_GenericMedia_Celeste_Portrait",
            "Online.GenericMedia.Image.Celeste_Portrait",
            -936329290),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Celeste_Square",
            "DA_Persistence_GenericMedia_Celeste_Square",
            "Online.GenericMedia.Image.Celeste_Square",
            -1301807680),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_AcerraSpaceport_EntryTile",
            "DA_Persistence_GenericMedia_Codex_AcerraSpaceport_EntryTile",
            "Online.GenericMedia.Image.Codex_AcerraSpaceport_EntryTile",
            2055237781),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_AcerraSpaceport_Landscape",
            "DA_Persistence_GenericMedia_Codex_AcerraSpaceport_Landscape",
            "Online.GenericMedia.Image.Codex_AcerraSpaceport_Landscape",
            -1476676118),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_AlcantaraDam_EntryTile",
            "DA_Persistence_GenericMedia_Codex_AlcantaraDam_EntryTile",
            "Online.GenericMedia.Image.Codex_AlcantaraDam_EntryTile",
            -1884771443),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_AlcantaraDam_Landscape",
            "DA_Persistence_GenericMedia_Codex_AlcantaraDam_Landscape",
            "Online.GenericMedia.Image.Codex_AlcantaraDam_Landscape",
            399809120),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Androids_EntryTile",
            "DA_Persistence_GenericMedia_Codex_Androids_EntryTile",
            "Online.GenericMedia.Image.Codex_Androids_EntryTile",
            1068853025),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Androids_Landscape",
            "DA_Persistence_GenericMedia_Codex_Androids_Landscape",
            "Online.GenericMedia.Image.Codex_Androids_Landscape",
            -187149184),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Apollo",
            "DA_Persistence_GenericMedia_Codex_Apollo",
            "Online.GenericMedia.Image.Codex_Apollo",
            432548954),
        new(
            "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Apollo_Alt",
            "DA_Persistence_GenericMedia_Codex_Apollo_Alt",
            "Online.GenericMedia.Image.Codex_Apollo_Alt",
            -2106962698),
    ];
}
