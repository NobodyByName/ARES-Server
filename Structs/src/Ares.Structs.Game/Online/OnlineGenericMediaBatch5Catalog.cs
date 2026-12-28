namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_Persistence_GenericMedia_*</c> export from <c>/Game/Pioneer/Online/GenericMedia/</c>.
/// </summary>
public sealed record OnlineGenericMediaBatch5PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog for extracted batch 5 from <c>/Game/Pioneer/Online/GenericMedia/</c> (25 packages / 25 exports).
/// </summary>
public static class OnlineGenericMediaBatch5Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;

    public static IReadOnlyList<OnlineGenericMediaBatch5PersistenceEntry> PersistenceEntries { get; } =
    [
        new("DA_Persistence_GenericMedia_Codex_History_CategoryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_CategoryTile", "DA_Persistence_GenericMedia_Codex_History_CategoryTile", "Online.GenericMedia.Image.Codex_History_CategoryTile", 210908777),
        new("DA_Persistence_GenericMedia_Codex_History_Deforester_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Deforester_EntryTile", "DA_Persistence_GenericMedia_Codex_History_Deforester_EntryTile", "Online.GenericMedia.Image.Codex_History_Deforester_EntryTile", -849255627),
        new("DA_Persistence_GenericMedia_Codex_History_Deforester_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Deforester_Landscape", "DA_Persistence_GenericMedia_Codex_History_Deforester_Landscape", "Online.GenericMedia.Image.Codex_History_Deforester_Landscape", -774008973),
        new("DA_Persistence_GenericMedia_Codex_History_MajorAiva_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_MajorAiva_EntryTile", "DA_Persistence_GenericMedia_Codex_History_MajorAiva_EntryTile", "Online.GenericMedia.Image.Codex_History_MajorAiva_EntryTile", 75039200),
        new("DA_Persistence_GenericMedia_Codex_History_MajorAiva_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_MajorAiva_Landscape", "DA_Persistence_GenericMedia_Codex_History_MajorAiva_Landscape", "Online.GenericMedia.Image.Codex_History_MajorAiva_Landscape", -747292226),
        new("DA_Persistence_GenericMedia_Codex_History_MANTIKOR_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_MANTIKOR_EntryTile", "DA_Persistence_GenericMedia_Codex_History_MANTIKOR_EntryTile", "Online.GenericMedia.Image.Codex_History_MANTIKOR_EntryTile", 1462142245),
        new("DA_Persistence_GenericMedia_Codex_History_RaiderCamps_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_RaiderCamps_EntryTile", "DA_Persistence_GenericMedia_Codex_History_RaiderCamps_EntryTile", "Online.GenericMedia.Image.Codex_History_RaiderCamps_EntryTile", -1837307801),
        new("DA_Persistence_GenericMedia_Codex_History_RaiderCamps_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_RaiderCamps_Landscape", "DA_Persistence_GenericMedia_Codex_History_RaiderCamps_Landscape", "Online.GenericMedia.Image.Codex_History_RaiderCamps_Landscape", -1746723886),
        new("DA_Persistence_GenericMedia_Codex_History_Settlers_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Settlers_EntryTile", "DA_Persistence_GenericMedia_Codex_History_Settlers_EntryTile", "Online.GenericMedia.Image.Codex_History_Settlers_EntryTile", -1163702706),
        new("DA_Persistence_GenericMedia_Codex_History_Settlers_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Settlers_Landscape", "DA_Persistence_GenericMedia_Codex_History_Settlers_Landscape", "Online.GenericMedia.Image.Codex_History_Settlers_Landscape", 958164154),
        new("DA_Persistence_GenericMedia_Codex_History_Sunrise_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Sunrise_EntryTile", "DA_Persistence_GenericMedia_Codex_History_Sunrise_EntryTile", "Online.GenericMedia.Image.Codex_History_Sunrise_EntryTile", -888526520),
        new("DA_Persistence_GenericMedia_Codex_History_Sunrise_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_Sunrise_Landscape", "DA_Persistence_GenericMedia_Codex_History_Sunrise_Landscape", "Online.GenericMedia.Image.Codex_History_Sunrise_Landscape", 1311428796),
        new("DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_EntryTile", "DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_EntryTile", "Online.GenericMedia.Image.Codex_History_TheBattlesOfVictory_EntryTile", -1931214558),
        new("DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_Landscape", "DA_Persistence_GenericMedia_Codex_History_TheBattlesOfVictory_Landscape", "Online.GenericMedia.Image.Codex_History_TheBattlesOfVictory_Landscape", -65337537),
        new("DA_Persistence_GenericMedia_Codex_History_TheCollapse_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheCollapse_EntryTile", "DA_Persistence_GenericMedia_Codex_History_TheCollapse_EntryTile", "Online.GenericMedia.Image.Codex_History_TheCollapse_EntryTile", 1763422064),
        new("DA_Persistence_GenericMedia_Codex_History_TheCollapse_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheCollapse_Landscape", "DA_Persistence_GenericMedia_Codex_History_TheCollapse_Landscape", "Online.GenericMedia.Image.Codex_History_TheCollapse_Landscape", 1841599022),
        new("DA_Persistence_GenericMedia_Codex_History_TheFirstWave_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheFirstWave_EntryTile", "DA_Persistence_GenericMedia_Codex_History_TheFirstWave_EntryTile", "Online.GenericMedia.Image.Codex_History_TheFirstWave_EntryTile", -1190514378),
        new("DA_Persistence_GenericMedia_Codex_History_TheFirstWave_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheFirstWave_Landscape", "DA_Persistence_GenericMedia_Codex_History_TheFirstWave_Landscape", "Online.GenericMedia.Image.Codex_History_TheFirstWave_Landscape", 1572461426),
        new("DA_Persistence_GenericMedia_Codex_History_TheSecondWave_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheSecondWave_EntryTile", "DA_Persistence_GenericMedia_Codex_History_TheSecondWave_EntryTile", "Online.GenericMedia.Image.Codex_History_TheSecondWave_EntryTile", 1329507660),
        new("DA_Persistence_GenericMedia_Codex_History_TheSecondWave_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_History_TheSecondWave_Landscape", "DA_Persistence_GenericMedia_Codex_History_TheSecondWave_Landscape", "Online.GenericMedia.Image.Codex_History_TheSecondWave_Landscape", 104507909),
        new("DA_Persistence_GenericMedia_Codex_Lance", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Lance", "DA_Persistence_GenericMedia_Codex_Lance", "Online.GenericMedia.Image.Codex_Lance", 241835016),
        new("DA_Persistence_GenericMedia_Codex_Lance_Media_FreeForm", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Lance_Media_FreeForm", "DA_Persistence_GenericMedia_Codex_Lance_Media_FreeForm", "Online.GenericMedia.Image.Codex_Lance_Media_FreeForm", 744730967),
        new("DA_Persistence_GenericMedia_Codex_Matriatch_EntryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Matriatch_EntryTile", "DA_Persistence_GenericMedia_Codex_Matriatch_EntryTile", "Online.GenericMedia.Image.Codex_Matriatch_EntryTile", 908790522),
        new("DA_Persistence_GenericMedia_Codex_Matriatch_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_Matriatch_Landscape", "DA_Persistence_GenericMedia_Codex_Matriatch_Landscape", "Online.GenericMedia.Image.Codex_Matriatch_Landscape", -1420450604),
        new("DA_Persistence_GenericMedia_Codex_People_CategoryTile", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Codex_People_CategoryTile", "DA_Persistence_GenericMedia_Codex_People_CategoryTile", "Online.GenericMedia.Image.Codex_People_CategoryTile", -1949205660),
    ];
}
