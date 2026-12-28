using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_ARCProbeDrop_*</c> asset in core gameplay batch 1.</summary>
public sealed record ArcProbeDropBatch1Definition(
    string Name,
    string DataAssetPackage,
    double MinTimeBetweenDrops,
    double MaxTimeBetweenDrops,
    double? TimeToDrop,
    double TimeBeforeSelfDestructWithoutInteraction,
    double TimeBeforeSelfDestructAfterInteraction,
    double SpawnEffectDuration,
    double AnnouncementDisplayTime,
    string AnnouncementTitleKey,
    string AnnouncementTitleSource,
    string? CargoDropActorClassPath,
    string? SpawnOrchestratorClassPath,
    string? SpawnEffectClassPath);

/// <summary>Verified cooked transform/animation properties for a <c>DA_AttachmentInformation_*</c> asset.</summary>
public sealed record AttachmentInfoBatch1Definition(
    string Name,
    string DataAssetPackage,
    double RotationX,
    double RotationY,
    double RotationZ,
    double RotationW,
    double TranslationX,
    double TranslationY,
    double TranslationZ,
    int AttachmentAnimation,
    string? BaseAnimationPath);

/// <summary>Verified cooked localization and dialogue properties for a <c>DA_ExtractionPoint_*</c> asset.</summary>
public sealed record ExtractionPointBatch1Definition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string DescriptionNamespace,
    string DescriptionKey,
    string DialogueTag);

/// <summary>
/// Core gameplay definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class CoreGameplayBatch1Catalog
{
    /// <summary><c>DA_ARCProbeDrop_HighTier</c>.</summary>
    public static ArcProbeDropBatch1Definition ArcProbeDropHighTier { get; } = new(
        Name: "DA_ARCProbeDrop_HighTier",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/DA_ARCProbeDrop_HighTier",
        MinTimeBetweenDrops: 90,
        MaxTimeBetweenDrops: 120,
        TimeToDrop: 0.1,
        TimeBeforeSelfDestructWithoutInteraction: 9999999,
        TimeBeforeSelfDestructAfterInteraction: 9999999,
        SpawnEffectDuration: 10,
        AnnouncementDisplayTime: 5,
        AnnouncementTitleKey: "19DCFE6D49585368682330AF3F9F7D4C",
        AnnouncementTitleSource: "ARC Cargo Drop",
        CargoDropActorClassPath: null,
        SpawnOrchestratorClassPath: null,
        SpawnEffectClassPath: null);

    /// <summary><c>DA_ARCProbeDrop_Normal</c>.</summary>
    public static ArcProbeDropBatch1Definition ArcProbeDropNormal { get; } = new(
        Name: "DA_ARCProbeDrop_Normal",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/DA_ARCProbeDrop_Normal",
        MinTimeBetweenDrops: 190,
        MaxTimeBetweenDrops: 240,
        TimeToDrop: null,
        TimeBeforeSelfDestructWithoutInteraction: 9999999,
        TimeBeforeSelfDestructAfterInteraction: 9999999,
        SpawnEffectDuration: 10,
        AnnouncementDisplayTime: 5,
        AnnouncementTitleKey: "F4EAECB94DC1ED56B3685AB4F09A745D",
        AnnouncementTitleSource: "ARC Cargo Drop",
        CargoDropActorClassPath: null,
        SpawnOrchestratorClassPath: null,
        SpawnEffectClassPath: null);

    /// <summary><c>DA_ARCProbeDrop_ProbeHeist</c>.</summary>
    public static ArcProbeDropBatch1Definition ArcProbeDropProbeHeist { get; } = new(
        Name: "DA_ARCProbeDrop_ProbeHeist",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/DA_ARCProbeDrop_ProbeHeist",
        MinTimeBetweenDrops: 30,
        MaxTimeBetweenDrops: 60,
        TimeToDrop: 0.1,
        TimeBeforeSelfDestructWithoutInteraction: 9999999,
        TimeBeforeSelfDestructAfterInteraction: 9999999,
        SpawnEffectDuration: 10,
        AnnouncementDisplayTime: 5,
        AnnouncementTitleKey: "DCB70BB14531813C536917A1D8A4925C",
        AnnouncementTitleSource: "ARC Cargo Drop",
        CargoDropActorClassPath: null,
        SpawnOrchestratorClassPath: null,
        SpawnEffectClassPath: null);

    /// <summary><c>DA_AttachmentInformation_Ladder</c>.</summary>
    public static AttachmentInfoBatch1Definition AttachmentLadder { get; } = new(
        Name: "DA_AttachmentInformation_Ladder",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/DA_AttachmentInformation_Ladder",
        RotationX: -6.6174449004242214E-24,
        RotationY: 6.6174449004242214E-24,
        RotationZ: 0.70710676908493042,
        RotationW: 0.70710676908493042,
        TranslationX: 0,
        TranslationY: 55.860385894775391,
        TranslationZ: 1.5823959506546144E-14,
        AttachmentAnimation: 4,
        BaseAnimationPath: null);

    /// <summary><c>DA_AttachmentInformation_Zipline</c>.</summary>
    public static AttachmentInfoBatch1Definition AttachmentZipline { get; } = new(
        Name: "DA_AttachmentInformation_Zipline",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/DA_AttachmentInformation_Zipline",
        RotationX: 0,
        RotationY: 0,
        RotationZ: 0.70710676908493042,
        RotationW: 0.70710676908493042,
        TranslationX: 0,
        TranslationY: -4.9960036108132044E-14,
        TranslationZ: 225,
        AttachmentAnimation: 1,
        BaseAnimationPath: null);

    /// <summary><c>DA_ExtractionPoint_BuriedCity_East</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointBuriedCityEast { get; } = new(
        Name: "DA_ExtractionPoint_BuriedCity_East",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_BuriedCity_East",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_EASTERN_STATION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BURIEDCITY_EASTERN_STATION_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.East");

    /// <summary><c>DA_ExtractionPoint_BuriedCity_North</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointBuriedCityNorth { get; } = new(
        Name: "DA_ExtractionPoint_BuriedCity_North",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_BuriedCity_North",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_NORTHERN_STATION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BURIEDCITY_NORTHERN_STATION_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.North");

    /// <summary><c>DA_ExtractionPoint_BuriedCity_South</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointBuriedCitySouth { get; } = new(
        Name: "DA_ExtractionPoint_BuriedCity_South",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_BuriedCity_South",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_SOUTHERN_STATION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BURIEDCITY_SOUTHERN_STATION_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.South");

    /// <summary><c>DA_ExtractionPoint_BuriedCity_West</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointBuriedCityWest { get; } = new(
        Name: "DA_ExtractionPoint_BuriedCity_West",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_BuriedCity_West",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_WESTERN_STATION",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BURIEDCITY_WESTERN_STATION_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.West");

    /// <summary><c>DA_ExtractionPoint_CollapsedStore</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointCollapsedStore { get; } = new(
        Name: "DA_ExtractionPoint_CollapsedStore",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_CollapsedStore",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "BURIEDCITY_COLLAPSEDSTORE_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "BURIEDCITY_COLLAPSEDSTORE_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.CollapsedStore");

    /// <summary><c>DA_ExtractionPoint_Control</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointControl { get; } = new(
        Name: "DA_ExtractionPoint_Control",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Control",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_CONTROL_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_CONTROL_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Control");

    /// <summary><c>DA_ExtractionPoint_Departure</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointDeparture { get; } = new(
        Name: "DA_ExtractionPoint_Departure",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Departure",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_DEPARTURE_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_DEPARTURE_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Departures");

    /// <summary><c>DA_ExtractionPoint_FZT_River</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointFztRiver { get; } = new(
        Name: "DA_ExtractionPoint_FZT_River",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_FZT_River",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_RIVER",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_RIVER_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.MultiProbe.Glacial");

    /// <summary><c>DA_ExtractionPoint_FZT_Supermarket</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointFztSupermarket { get; } = new(
        Name: "DA_ExtractionPoint_FZT_Supermarket",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_FZT_Supermarket",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_SUPERMARKET",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_SUPERMARKET_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.MultiProbe.Supermarket");

    /// <summary><c>DA_ExtractionPoint_FZT_Tracks</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointFztTracks { get; } = new(
        Name: "DA_ExtractionPoint_FZT_Tracks",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_FZT_Tracks",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_TRACKS",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_TRACKS_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.MultiProbe.Northern");

    /// <summary><c>DA_ExtractionPoint_FZT_Village</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointFztVillage { get; } = new(
        Name: "DA_ExtractionPoint_FZT_Village",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_FZT_Village",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_VILLAGE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_FROZENTRAIL_VILLAGE_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.MultiProbe.Reckless");

    /// <summary><c>DA_ExtractionPoint_HighwayOverpass</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointHighwayOverpass { get; } = new(
        Name: "DA_ExtractionPoint_HighwayOverpass",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_HighwayOverpass",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "BURIEDCITY_OVERPASS_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "BURIEDCITY_OVERPASS_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.HighwayOverpass");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_EasternTunnel</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundEasternTunnel { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_EasternTunnel",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_EasternTunnel",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_EASTERNTUNNEL",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_EASTERNTUNNEL_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Tunnel");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_HatchAssembly</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundHatchAssembly { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_HatchAssembly",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_HatchAssembly",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_ASSEMBLY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_ASSEMBLY_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Assembly");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_HatchSandbox</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundHatchSandbox { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_HatchSandbox",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_HatchSandbox",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_SANDBOX",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_HATCH_SANDBOX_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Sandbox");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_LoadingBay</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundLoadingBay { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_LoadingBay",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_LoadingBay",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_LOADINGBAYMETRO",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_LOADINGBAYMETRO_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.LoadingBay");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_LobbyMetroStation</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundLobbyMetroStation { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_LobbyMetroStation",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_LobbyMetroStation",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_LOBBYMETRO",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_LOBBYMETRO_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Metro.Lobby");

    /// <summary><c>DA_ExtractionPoint_MountainCompound_SeedVaultAirshaft</c>.</summary>
    public static ExtractionPointBatch1Definition ExtractionPointMountainCompoundSeedVaultAirshaft { get; } = new(
        Name: "DA_ExtractionPoint_MountainCompound_SeedVaultAirshaft",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_MountainCompound_SeedVaultAirshaft",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_SEEDVAULTAIRSHAFT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_MOUNTAINCOMPOUND_SEEDVAULTAIRSHAFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Fan.SeedVault");

    /// <summary>All 3 extracted <c>DA_ARCProbeDrop_*</c> definitions.</summary>
    public static ImmutableArray<ArcProbeDropBatch1Definition> ArcProbeDrops { get; } =
    [
        ArcProbeDropHighTier,
        ArcProbeDropNormal,
        ArcProbeDropProbeHeist,
    ];

    /// <summary>All 2 extracted <c>DA_AttachmentInformation_*</c> definitions.</summary>
    public static ImmutableArray<AttachmentInfoBatch1Definition> Attachments { get; } =
    [
        AttachmentLadder,
        AttachmentZipline,
    ];

    /// <summary>All 18 extracted <c>DA_ExtractionPoint_*</c> definitions.</summary>
    public static ImmutableArray<ExtractionPointBatch1Definition> ExtractionPoints { get; } =
    [
        ExtractionPointBuriedCityEast,
        ExtractionPointBuriedCityNorth,
        ExtractionPointBuriedCitySouth,
        ExtractionPointBuriedCityWest,
        ExtractionPointCollapsedStore,
        ExtractionPointControl,
        ExtractionPointDeparture,
        ExtractionPointFztRiver,
        ExtractionPointFztSupermarket,
        ExtractionPointFztTracks,
        ExtractionPointFztVillage,
        ExtractionPointHighwayOverpass,
        ExtractionPointMountainCompoundEasternTunnel,
        ExtractionPointMountainCompoundHatchAssembly,
        ExtractionPointMountainCompoundHatchSandbox,
        ExtractionPointMountainCompoundLoadingBay,
        ExtractionPointMountainCompoundLobbyMetroStation,
        ExtractionPointMountainCompoundSeedVaultAirshaft,
    ];
}
