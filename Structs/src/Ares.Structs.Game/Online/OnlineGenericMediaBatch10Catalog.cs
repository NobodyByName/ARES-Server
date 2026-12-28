namespace Ares.Structs.Game.Online;

/// <summary>
/// Extracted <c>DA_Persistence_GenericMedia_*</c> export from <c>/Game/Pioneer/Online/GenericMedia/</c>.
/// </summary>
public sealed record OnlineGenericMediaBatch10PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog for extracted batch 10 from <c>/Game/Pioneer/Online/GenericMedia/</c> (26 packages / 26 exports).
/// </summary>
public static class OnlineGenericMediaBatch10Catalog
{
    public const int PackageCount = 26;
    public const int ExportCount = 26;
    public const int CompleteExportCount = 26;

    public static IReadOnlyList<OnlineGenericMediaBatch10PersistenceEntry> PersistenceEntries { get; } = new OnlineGenericMediaBatch10PersistenceEntry[]
    {
        new("DA_Persistence_GenericMedia_Mastery2_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery2_2", "DA_Persistence_GenericMedia_Mastery2_2", "Online.GenericMedia.Image.Mastery2_2", -615982829),
        new("DA_Persistence_GenericMedia_Mastery2_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery2_3", "DA_Persistence_GenericMedia_Mastery2_3", "Online.GenericMedia.Image.Mastery2_3", 1276491330),
        new("DA_Persistence_GenericMedia_Mastery3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery3", "DA_Persistence_GenericMedia_Mastery3", "Online.GenericMedia.Image.Mastery3", -1531785940),
        new("DA_Persistence_GenericMedia_Mastery3_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery3_2", "DA_Persistence_GenericMedia_Mastery3_2", "Online.GenericMedia.Image.Mastery3_2", -185543819),
        new("DA_Persistence_GenericMedia_Mastery3_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery3_3", "DA_Persistence_GenericMedia_Mastery3_3", "Online.GenericMedia.Image.Mastery3_3", 11381594),
        new("DA_Persistence_GenericMedia_Mastery4", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery4", "DA_Persistence_GenericMedia_Mastery4", "Online.GenericMedia.Image.Mastery4", -1803286369),
        new("DA_Persistence_GenericMedia_Mastery4_2", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery4_2", "DA_Persistence_GenericMedia_Mastery4_2", "Online.GenericMedia.Image.Mastery4_2", -1265601291),
        new("DA_Persistence_GenericMedia_Mastery4_3", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery4_3", "DA_Persistence_GenericMedia_Mastery4_3", "Online.GenericMedia.Image.Mastery4_3", 1488921811),
        new("DA_Persistence_GenericMedia_Mastery5", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery5", "DA_Persistence_GenericMedia_Mastery5", "Online.GenericMedia.Image.Mastery5", -976413022),
        new("DA_Persistence_GenericMedia_Mastery6", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Mastery6", "DA_Persistence_GenericMedia_Mastery6", "Online.GenericMedia.Image.Mastery6", -648133768),
        new("DA_Persistence_GenericMedia_Project_FlickeringFlames_1_CompletionVideo", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_FlickeringFlames_1_CompletionVideo", "DA_Persistence_GenericMedia_Project_FlickeringFlames_1_CompletionVideo", "Online.GenericMedia.Video.Project.Completion.FlickeringFlames_Part1", -652015667),
        new("DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_CompletionVideo", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_CompletionVideo", "DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_CompletionVideo", "Online.GenericMedia.Video.Project.Completion.FlickeringFlames_Part2", 1022327571),
        new("DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_IntroVideo", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_IntroVideo", "DA_Persistence_GenericMedia_Project_FlickeringFlames_Part2_IntroVideo", "Online.GenericMedia.Video.Project.Intro.FlickeringFlames_Part2", -413216163),
        new("DA_Persistence_GenericMedia_Project_GlitchedArc_Video", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_GlitchedArc_Video", "DA_Persistence_GenericMedia_Project_GlitchedArc_Video", "Online.GenericMedia.Video.Project.GlitchedArc", 682426761),
        new("DA_Persistence_GenericMedia_Project_Nomad_Video", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_Nomad_Video", "DA_Persistence_GenericMedia_Project_Nomad_Video", "Online.GenericMedia.Video.Project.Nomad", -70876845),
        new("DA_Persistence_GenericMedia_Project_Outpost_Video", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_Outpost_Video", "DA_Persistence_GenericMedia_Project_Outpost_Video", "Online.GenericMedia.Video.Project.Outpost", -134917660),
        new("DA_Persistence_GenericMedia_Project_SoulsOffering_Video", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_Project_SoulsOffering_Video", "DA_Persistence_GenericMedia_Project_SoulsOffering_Video", "Online.GenericMedia.Video.Project.SoulsOffering", 1383642463),
        new("DA_Persistence_GenericMedia_RaiderCamps_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_RaiderCamps_Landscape", "DA_Persistence_GenericMedia_RaiderCamps_Landscape", "Online.GenericMedia.Image.RaiderCamps_Landscape", 1774167503),
        new("DA_Persistence_GenericMedia_RaiderCamps_Portrait", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_RaiderCamps_Portrait", "DA_Persistence_GenericMedia_RaiderCamps_Portrait", "Online.GenericMedia.Image.RaiderCamps_Portrait", -785229802),
        new("DA_Persistence_GenericMedia_RaiderCamps_Square", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_RaiderCamps_Square", "DA_Persistence_GenericMedia_RaiderCamps_Square", "Online.GenericMedia.Image.RaiderCamps_Square", -274463207),
        new("DA_Persistence_GenericMedia_SupplyDrops_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_SupplyDrops_Landscape", "DA_Persistence_GenericMedia_SupplyDrops_Landscape", "Online.GenericMedia.Image.SupplyDrops_Landscape", -486374688),
        new("DA_Persistence_GenericMedia_SupplyDrops_Portrait", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_SupplyDrops_Portrait", "DA_Persistence_GenericMedia_SupplyDrops_Portrait", "Online.GenericMedia.Image.SupplyDrops_Portrait", -1701712309),
        new("DA_Persistence_GenericMedia_SupplyDrops_Square", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_SupplyDrops_Square", "DA_Persistence_GenericMedia_SupplyDrops_Square", "Online.GenericMedia.Image.SupplyDrops_Square", -1718430097),
        new("DA_Persistence_GenericMedia_TheRaiders_Landscape", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_TheRaiders_Landscape", "DA_Persistence_GenericMedia_TheRaiders_Landscape", "Online.GenericMedia.Image.TheRaiders_Landscape", -455321890),
        new("DA_Persistence_GenericMedia_TheRaiders_Portrait", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_TheRaiders_Portrait", "DA_Persistence_GenericMedia_TheRaiders_Portrait", "Online.GenericMedia.Image.TheRaiders_Portrait", -192736909),
        new("DA_Persistence_GenericMedia_TheRaiders_Square", "/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_TheRaiders_Square", "DA_Persistence_GenericMedia_TheRaiders_Square", "Online.GenericMedia.Image.TheRaiders_Square", 1174102475),
    };
}
