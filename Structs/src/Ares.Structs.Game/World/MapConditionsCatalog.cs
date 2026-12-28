using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>String-table reference extracted from a map condition metadata asset.</summary>
/// <param name="Namespace">String table namespace path.</param>
/// <param name="Key">String table entry key.</param>
public sealed record MapConditionStringTableEntry(
    string Namespace,
    string Key);

/// <summary>Map marker filter configuration extracted from <c>MapMarkerFilter</c>.</summary>
/// <param name="FilterEnabled">Value of <c>bFilterEnabled</c>.</param>
/// <param name="AllowedMapMarkers">Allowed marker gameplay tags.</param>
public sealed record MapConditionMarkerFilter(
    bool FilterEnabled,
    ImmutableArray<string> AllowedMapMarkers);

/// <summary>Decoded <c>UIMapConditionMetaDataItem_0</c> export plus explicit undecoded wrapper metadata.</summary>
public sealed record MapConditionMetaDataEntry(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    string WrapperExportPath,
    int SerialSize,
    int WrapperSerialSize,
    int PersistenceDataAssetImportIndex,
    string? PersistenceDataAssetPath,
    MapConditionStringTableEntry Title,
    MapConditionStringTableEntry Description,
    string IconPath,
    string? IconMaterialPath,
    string? PreviewImagePath,
    int Difficulty,
    ImmutableArray<MapConditionStringTableEntry>? BulletPoints,
    bool? RaiderHatchesBlocked,
    string? StyleTag,
    MapConditionMarkerFilter? MapMarkerFilter,
    int? InGameMapPresentationMode,
    int? LoadoutRequirement,
    ImmutableArray<string>? MatchmakingFrontendAmbienceTags,
    string WrapperSchemaStatus,
    string? WrapperProperties);

/// <summary>Cold effect settings asset (<c>DA_Blizzard_ColdEffect_Settings</c> / <c>DA_ColdSnap_Default</c>).</summary>
public sealed record MapConditionColdEffectSettings(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    double? CoolDuration,
    double WarmupDuration,
    double SnowMeltDuration,
    double CoveredInSnowDuration,
    bool? ShouldPlayFreezingAnimationWhileCold,
    double? MinTemperatureForDamage,
    bool? UseFreezeLens,
    int GameplayEffectImportIndex,
    int ColdBreathingEffectImportIndex,
    string? GameplayEffectPath,
    string? ColdBreathingEffectPath);

/// <summary>Electromagnetic storm default settings (<c>DA_ElectroMagneticStorm_Default</c>).</summary>
public sealed record MapConditionElectromagneticStormSettings(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    int PlayerLightningGameplayEffectImportIndex,
    int GroundImpactGameplayEffectImportIndex,
    int LightningStrikeGroundImpactTargetTypeImportIndex,
    double LightningStrikeAnticipationDelay,
    double LightningCooldownWhenTargetAi,
    double MaxAnglePlayerPrediction,
    int LightningStrikeEffectDataAssetImportIndex,
    int LightningStrikeAnticipationEffectDataAssetImportIndex,
    int LightningStrikeGroundEffectDataAssetImportIndex,
    int ThunderSoundImportIndex,
    double DistanceThresholdForConcurrency,
    int ThunderCloseConcurrencyImportIndex,
    int ThunderDistantConcurrencyImportIndex,
    int LightningStrikeMixerImportIndex,
    int MaxDynamicLocalizedStorms,
    double LightingHitChancePlayer,
    int MaxAmountOfStrikes,
    int DirectionalLightClassImportIndex,
    int LightingIntensityTimeFalloffCurveImportIndex,
    int LightIntensityDistanceFalloffCurveImportIndex,
    int FossilizedItemDataAssetImportIndex,
    int FossilizedLightningComponentClassImportIndex,
    double FossilizedLightningSpawnInterval);

/// <summary>Frigate AI manager settings (<c>DA_FrigateAIManager</c>).</summary>
public sealed record MapConditionFrigateAiManagerSettings(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    int FlyingReinforcementsImportIndex,
    int FlyingReinforcementsEscalationImportIndex,
    ImmutableArray<string> FrigateSpaceNavQueryTags,
    ImmutableArray<int> FrigateSpaceNavQueryTokenStream,
    string FrigateSpaceNavQueryAutoDescription,
    double FlyingRespawnCooldownEscalation,
    int ChargeToEventFlyingAgentOrderImportIndex,
    int SpawnOrderImportIndex,
    int AboutToStartOrderImportIndex,
    int CourierReinforcementsImportIndex,
    int MaxNumActiveCouriers,
    int TurretReinforcementsImportIndex,
    int TurretHatchClassImportIndex,
    int AirToGroundEnemyImportIndex);

/// <summary>Frigate cargo descent path and timing settings (<c>DA_FrigateCargoDescent_LowSpeed</c>).</summary>
public sealed record MapConditionFrigateCargoDescentSettings(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    double CornerSmoothing,
    double TangentScale,
    double MaxSpeed,
    double SlowdownStartFraction,
    double SlowdownSpeed,
    double SlowdownBlendTime,
    double SecondSlowdownStartFraction,
    double SecondSlowdownSpeed,
    double SecondSlowdownBlendTime);

/// <summary>Required item table row extracted from picnic prototype tables.</summary>
public sealed record MapConditionRequiredItemRow(
    int RequiredItemImportIndex,
    string? RequiredItemPath,
    int MinAmount,
    int MaxAmount,
    double Weight);

/// <summary>Required item table asset (<c>DA_RequiredItemTable_Picnic_*</c>).</summary>
public sealed record MapConditionRequiredItemTable(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    ImmutableArray<MapConditionRequiredItemRow> Entries);

/// <summary>Shield flicker effect settings (<c>DA_ShieldFlicker_1p</c> / <c>DA_ShieldFlicker_3p</c>).</summary>
public sealed record MapConditionShieldFlickerSettings(
    string AssetName,
    string DataAssetPackage,
    string ExportPath,
    int SerialSize,
    string DefaultNiagaraSystemPath,
    bool? AudioAttachToComponent,
    int? AudioAttachmentRule,
    string? DefaultSoundPath);

/// <summary>
/// Verified catalog of all 31 extracted <c>DA_*</c> assets under <c>/Game/Pioneer/MapConditions/</c>
/// from <c>next-batch-map-conditions.json</c> (Arc Raiders 2.3.0, UE 5.7.4, CL1438640).
/// Absent fields, unresolved import paths, and undecoded <c>UIMetaDataAsset</c> wrapper payloads remain explicitly <see langword="null"/>.
/// </summary>
public static class MapConditionsCatalog
{
    private const string MapConditionLocNs = "/Game/Pioneer/UI/Localization/ST_MapCondition.ST_MapCondition";
    private const string OnboardingLocNs = "/Game/Pioneer/UI/Localization/ST_Onboarding.ST_Onboarding";
    private const string InteractionsLocNs = "/Game/Pioneer/UI/Localization/ST_IngameInteractions.ST_IngameInteractions";
    private const string WrapperError = "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary><c>DA_Blizzard_ColdEffect_Settings</c>.</summary>
    public static MapConditionColdEffectSettings BlizzardColdEffectSettings { get; } = new(
        AssetName: "DA_Blizzard_ColdEffect_Settings",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Blizzard/DA_Blizzard_ColdEffect_Settings",
        ExportPath: "/Game/Pioneer/MapConditions/Blizzard/DA_Blizzard_ColdEffect_Settings.DA_Blizzard_ColdEffect_Settings",
        SerialSize: 60,
        CoolDuration: 180,
        WarmupDuration: 8,
        SnowMeltDuration: 8,
        CoveredInSnowDuration: 60,
        ShouldPlayFreezingAnimationWhileCold: false,
        MinTemperatureForDamage: 0.3,
        UseFreezeLens: true,
        GameplayEffectImportIndex: -4,
        ColdBreathingEffectImportIndex: -6,
        GameplayEffectPath: null,
        ColdBreathingEffectPath: null);

    /// <summary><c>DA_ColdSnap_Default</c>.</summary>
    public static MapConditionColdEffectSettings ColdSnapDefault { get; } = new(
        AssetName: "DA_ColdSnap_Default",
        DataAssetPackage: "/Game/Pioneer/MapConditions/ColdSnap/DA_ColdSnap_Default",
        ExportPath: "/Game/Pioneer/MapConditions/Coldsnap/DA_ColdSnap_Default.DA_ColdSnap_Default",
        SerialSize: 40,
        CoolDuration: null,
        WarmupDuration: 30,
        SnowMeltDuration: 30,
        CoveredInSnowDuration: 45,
        ShouldPlayFreezingAnimationWhileCold: null,
        MinTemperatureForDamage: null,
        UseFreezeLens: null,
        GameplayEffectImportIndex: -4,
        ColdBreathingEffectImportIndex: -6,
        GameplayEffectPath: null,
        ColdBreathingEffectPath: null);

    /// <summary><c>DA_ElectroMagneticStorm_Default</c>.</summary>
    public static MapConditionElectromagneticStormSettings ElectromagneticStormDefault { get; } = new(
        AssetName: "DA_ElectroMagneticStorm_Default",
        DataAssetPackage: "/Game/Pioneer/MapConditions/ElectromagneticStorm/DA_ElectroMagneticStorm_Default",
        ExportPath: "/Game/Pioneer/MapConditions/ElectromagneticStorm/DA_ElectroMagneticStorm_Default.DA_ElectroMagneticStorm_Default",
        SerialSize: 140,
        PlayerLightningGameplayEffectImportIndex: -7,
        GroundImpactGameplayEffectImportIndex: -6,
        LightningStrikeGroundImpactTargetTypeImportIndex: -8,
        LightningStrikeAnticipationDelay: 2.1,
        LightningCooldownWhenTargetAi: 45,
        MaxAnglePlayerPrediction: 30,
        LightningStrikeEffectDataAssetImportIndex: -16,
        LightningStrikeAnticipationEffectDataAssetImportIndex: -15,
        LightningStrikeGroundEffectDataAssetImportIndex: -14,
        ThunderSoundImportIndex: -43,
        DistanceThresholdForConcurrency: 10000,
        ThunderCloseConcurrencyImportIndex: -41,
        ThunderDistantConcurrencyImportIndex: -42,
        LightningStrikeMixerImportIndex: -44,
        MaxDynamicLocalizedStorms: 6,
        LightingHitChancePlayer: 80,
        MaxAmountOfStrikes: 8,
        DirectionalLightClassImportIndex: -4,
        LightingIntensityTimeFalloffCurveImportIndex: -11,
        LightIntensityDistanceFalloffCurveImportIndex: -12,
        FossilizedItemDataAssetImportIndex: -22,
        FossilizedLightningComponentClassImportIndex: -5,
        FossilizedLightningSpawnInterval: 45);

    /// <summary><c>DA_FrigateAIManager</c>.</summary>
    public static MapConditionFrigateAiManagerSettings FrigateAiManager { get; } = new(
        AssetName: "DA_FrigateAIManager",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Frigate/DA_FrigateAIManager",
        ExportPath: "/Game/Pioneer/MapConditions/Frigate/DA_FrigateAIManager.DA_FrigateAIManager",
        SerialSize: 126,
        FlyingReinforcementsImportIndex: -15,
        FlyingReinforcementsEscalationImportIndex: -16,
        FrigateSpaceNavQueryTags: ["Enemy.Navigation.Frigate"],
        FrigateSpaceNavQueryTokenStream: [0, 1, 1, 1, 0],
        FrigateSpaceNavQueryAutoDescription: " ANY( Enemy.Navigation.Frigate )",
        FlyingRespawnCooldownEscalation: 240,
        ChargeToEventFlyingAgentOrderImportIndex: -8,
        SpawnOrderImportIndex: -9,
        AboutToStartOrderImportIndex: -10,
        CourierReinforcementsImportIndex: -17,
        MaxNumActiveCouriers: 15,
        TurretReinforcementsImportIndex: -18,
        TurretHatchClassImportIndex: -11,
        AirToGroundEnemyImportIndex: -19);

    /// <summary><c>DA_FrigateCargoDescent_LowSpeed</c>.</summary>
    public static MapConditionFrigateCargoDescentSettings FrigateCargoDescentLowSpeed { get; } = new(
        AssetName: "DA_FrigateCargoDescent_LowSpeed",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Frigate/DA_FrigateCargoDescent_LowSpeed",
        ExportPath: "/Game/Pioneer/MapConditions/Frigate/DA_FrigateCargoDescent_LowSpeed.DA_FrigateCargoDescent_LowSpeed",
        SerialSize: 86,
        CornerSmoothing: 1,
        TangentScale: 1,
        MaxSpeed: 1200,
        SlowdownStartFraction: 0.7,
        SlowdownSpeed: 1400,
        SlowdownBlendTime: 4,
        SecondSlowdownStartFraction: 0.9,
        SecondSlowdownSpeed: 1400,
        SecondSlowdownBlendTime: 4);

    /// <summary><c>DA_RequiredItemTable_Picnic_A</c>.</summary>
    public static MapConditionRequiredItemTable RequiredItemTablePicnicA { get; } = new(
        AssetName: "DA_RequiredItemTable_Picnic_A",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_A",
        ExportPath: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_A.DA_RequiredItemTable_Picnic_A",
        SerialSize: 34,
        Entries:
        [
            new MapConditionRequiredItemRow(-2, null, 1, 1, 1),
        ]);

    /// <summary><c>DA_RequiredItemTable_Picnic_B</c>.</summary>
    public static MapConditionRequiredItemTable RequiredItemTablePicnicB { get; } = new(
        AssetName: "DA_RequiredItemTable_Picnic_B",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_B",
        ExportPath: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_B.DA_RequiredItemTable_Picnic_B",
        SerialSize: 34,
        Entries:
        [
            new MapConditionRequiredItemRow(-2, null, 3, 5, 1),
        ]);

    /// <summary><c>DA_RequiredItemTable_Picnic_C</c>.</summary>
    public static MapConditionRequiredItemTable RequiredItemTablePicnicC { get; } = new(
        AssetName: "DA_RequiredItemTable_Picnic_C",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_C",
        ExportPath: "/Game/Pioneer/MapConditions/Picnic/Prototype/DataAssets/DA_RequiredItemTable_Picnic_C.DA_RequiredItemTable_Picnic_C",
        SerialSize: 82,
        Entries:
        [
            new MapConditionRequiredItemRow(-4, null, 10, 20, 1),
            new MapConditionRequiredItemRow(-2, null, 10, 20, 1),
            new MapConditionRequiredItemRow(-3, null, 10, 20, 1),
        ]);

    /// <summary><c>DA_ShieldFlicker_1p</c>.</summary>
    public static MapConditionShieldFlickerSettings ShieldFlicker1P { get; } = new(
        AssetName: "DA_ShieldFlicker_1p",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Turbulence/DA_ShieldFlicker_1p",
        ExportPath: "/Game/Pioneer/MapConditions/Turbulence/DA_ShieldFlicker_1p.DA_ShieldFlicker_1p",
        SerialSize: 56,
        DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/Turbulence/NS_Turbulence_ShieldFlicker_1p.NS_Turbulence_ShieldFlicker_1p",
        AudioAttachToComponent: true,
        AudioAttachmentRule: 2,
        DefaultSoundPath: "/Game/Pioneer/Audio/Character/Damage/Armor/Player_Armor_Flicker.Player_Armor_Flicker");

    /// <summary><c>DA_ShieldFlicker_3p</c>.</summary>
    public static MapConditionShieldFlickerSettings ShieldFlicker3P { get; } = new(
        AssetName: "DA_ShieldFlicker_3p",
        DataAssetPackage: "/Game/Pioneer/MapConditions/Turbulence/DA_ShieldFlicker_3p",
        ExportPath: "/Game/Pioneer/MapConditions/Turbulence/DA_ShieldFlicker_3p.DA_ShieldFlicker_3p",
        SerialSize: 30,
        DefaultNiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Gameplay/Turbulence/NS_Turbulence_ShieldFlicker_3p.NS_Turbulence_ShieldFlicker_3p",
        AudioAttachToComponent: null,
        AudioAttachmentRule: null,
        DefaultSoundPath: null);

    /// <summary><c>DA_BirdCity_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry BirdCityMetaData { get; } = new(
        AssetName: "DA_BirdCity_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_BirdCity_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_BirdCity_MapConditionMetaData.DA_BirdCity_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_BirdCity_MapConditionMetaData.DA_BirdCity_MapConditionMetaData",
        SerialSize: 334,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BIRD_CITY"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BIRD_CITY_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_BirdCity.T_Icon_MapCondition_BirdCity",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_BirdCity.T_UI_MapCondition_BirdCity",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDTRINKETS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDBIRDS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDZIPLINES"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Blizzard_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry BlizzardMetaData { get; } = new(
        AssetName: "DA_Blizzard_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Blizzard_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Blizzard_MapConditionMetaData.DA_Blizzard_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Blizzard_MapConditionMetaData.DA_Blizzard_MapConditionMetaData",
        SerialSize: 361,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BLIZZARD"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BLIZZARD_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_Blizzard.T_Icon_MapCondition_Blizzard",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Blizzard.T_UI_MapCondition_Blizzard",
        Difficulty: 5,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_COLD"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_QUEENDEFENDSFALLENEMPEROR"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_SNOWHUTLOOTRESEARCH"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: new MapConditionMarkerFilter(true, ["UI.HUD.Map.Markers.Player", "UI.HUD.Map.Markers.ExtractionPoint"]),
        InGameMapPresentationMode: 2,
        LoadoutRequirement: 1,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_BuriedTreasure_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry BuriedTreasureMetaData { get; } = new(
        AssetName: "DA_BuriedTreasure_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_BuriedTreasure_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_BuriedTreasure_MapConditionMetaData.DA_BuriedTreasure_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_BuriedTreasure_MapConditionMetaData.DA_BuriedTreasure_MapConditionMetaData",
        SerialSize: 336,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BURIED_TREASURE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BURIED_TREASURE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_BuriedTreasure.T_Icon_MapCondition_BuriedTreasure",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_BuriedTreasure.T_UI_MapCondition_BuriedTreasure",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_BURIEDTREASURES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_DETECTORS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDBIRDS"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_CacheThemAll_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry CacheThemAllMetaData { get; } = new(
        AssetName: "DA_CacheThemAll_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_CacheThemAll_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_CacheThemAll_MapConditionMetaData.DA_CacheThemAll_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_CacheThemAll_MapConditionMetaData.DA_CacheThemAll_MapConditionMetaData",
        SerialSize: 219,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_CACHE_THEM_ALL"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_CACHE_THEM_ALL_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Raider-Cache.T_UI_Icon_Map_Raider-Cache",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_UncoveredCaches.T_UI_MapCondition_UncoveredCaches",
        Difficulty: 2,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_EXPLODINGCACHES"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Ceasefire_MapCondition_MetaData</c>.</summary>
    public static MapConditionMetaDataEntry CeasefireMetaData { get; } = new(
        AssetName: "DA_Ceasefire_MapCondition_MetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Ceasefire_MapCondition_MetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Ceasefire_MapCondition_MetaData.DA_Ceasefire_MapCondition_MetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Ceasefire_MapCondition_MetaData.DA_Ceasefire_MapCondition_MetaData",
        SerialSize: 330,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_CEASEFIRE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_CEASEFIRE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_PvE.T_UI_Icon_PvE",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Ceasefire.T_UI_MapCondition_Ceasefire",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_PVPDISABLED"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LOWERLOOTVALUE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_MOREARC"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: "UI.Style.MapSelectionCard.PvEOnly",
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_ColdSnap_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry ColdSnapMetaData { get; } = new(
        AssetName: "DA_ColdSnap_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_ColdSnap_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_ColdSnap_MapConditionMetaData.DA_ColdSnap_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_ColdSnap_MapConditionMetaData.DA_ColdSnap_MapConditionMetaData",
        SerialSize: 313,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_FROSTBITE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_FROSTBITE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_Frost.T_Icon_MapCondition_Frost",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_ColdSnap.T_UI_MapCondition_ColdSnap",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(InteractionsLocNs, "ID_INTERACTION_HARVEST_CANDLEBERRIES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_HIGHERLOOTVALUE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_COLD"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_ElectromagneticStorm_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry ElectromagneticStormMetaData { get; } = new(
        AssetName: "DA_ElectromagneticStorm_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_ElectromagneticStorm_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_ElectromagneticStorm_MapConditionMetaData.DA_ElectromagneticStorm_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_ElectromagneticStorm_MapConditionMetaData.DA_ElectromagneticStorm_MapConditionMetaData",
        SerialSize: 415,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_ELECTROMAGNETIC_STORM"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_ELECTROMAGNETIC_STORM_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Electrical.T_UI_Icon_Loot-Electrical",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_ElectromagneticStorm.T_UI_MapCondition_ElectromagneticStorm",
        Difficulty: 4,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LESSOPENEXTRACTIONS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOHATCHES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_HIGHERLOOTVALUE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LIGHTINGSTRIKES"),
        ],
        RaiderHatchesBlocked: true,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Extractor_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry ExtractorMetaData { get; } = new(
        AssetName: "DA_Extractor_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Extractor_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Extractor_MapConditionMetaData.DA_Extractor_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Extractor_MapConditionMetaData.DA_Extractor_MapConditionMetaData",
        SerialSize: 371,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_EXTRACTOR"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_EXTRACTOR_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Extractor.T_UI_Ping_Enemy_Extractor",
        IconMaterialPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/M_UI_Icon_Extractor.M_UI_Icon_Extractor",
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Extractor.T_UI_MapCondition_Extractor",
        Difficulty: 5,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOLOCKEDDOORS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_DECREASEDOVERALLLOOT"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDARCLOOT"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: "UI.Style.MapSelectionCard.ARCEscalation",
        MapMarkerFilter: null,
        InGameMapPresentationMode: 1,
        LoadoutRequirement: 1,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_FTUE_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry FtueMetaData { get; } = new(
        AssetName: "DA_FTUE_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_FTUE_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_FTUE_MapConditionMetaData.DA_FTUE_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_FTUE_MapConditionMetaData.DA_FTUE_MapConditionMetaData",
        SerialSize: 355,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(OnboardingLocNs, "ID_ONBOARDING_MAP_CONDITION_FTUE_SERVER_STORM_AFTERMATH"),
        Description: new MapConditionStringTableEntry(OnboardingLocNs, "ID_ONBOARDING_MAP_CONDITION_DESCRIPTION"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_StormAftermath.T_Icon_StormAftermath",
        IconMaterialPath: null,
        PreviewImagePath: null,
        Difficulty: 1,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_FEWERRAIDERS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LOWERTHREATARC"),
            new MapConditionStringTableEntry(OnboardingLocNs, "ID_ONBOARDING_MAP_CONDITION_EFFECTS_NEW_PLAYERS_ONLY"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Frigates_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry FrigatesMetaData { get; } = new(
        AssetName: "DA_Frigates_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Frigates_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Frigates_MapConditionMetaData.DA_Frigates_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Frigates_MapConditionMetaData.DA_Frigates_MapConditionMetaData",
        SerialSize: 359,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_FRIGATE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_FRIGATE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Frigate.T_UI_Ping_Enemy_Frigate",
        IconMaterialPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/M_UI_Icon_Frigate.M_UI_Icon_Frigate",
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Frigate.T_UI_MapCondition_Frigate",
        Difficulty: 5,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOLOCKEDDOORS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_DECREASEDOVERALLLOOT"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOHATCHES"),
        ],
        RaiderHatchesBlocked: true,
        StyleTag: "UI.Style.MapSelectionCard.ARCEscalation",
        MapMarkerFilter: null,
        InGameMapPresentationMode: 1,
        LoadoutRequirement: 1,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_HarvestSeason_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry HarvestSeasonMetaData { get; } = new(
        AssetName: "DA_HarvestSeason_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_HarvestSeason_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_HarvestSeason_MapConditionMetaData.DA_HarvestSeason_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_HarvestSeason_MapConditionMetaData.DA_HarvestSeason_MapConditionMetaData",
        SerialSize: 223,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HARVEST_SEASON"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HARVEST_SEASON_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Loot-Nature.T_UI_Icon_Loot-Nature",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_LushBlooms.T_UI_MapCondition_LushBlooms",
        Difficulty: 2,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDNATURELOOT"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_HiddenBunker_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry HiddenBunkerMetaData { get; } = new(
        AssetName: "DA_HiddenBunker_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_HiddenBunker_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_HiddenBunker_MapConditionMetaData.DA_HiddenBunker_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_HiddenBunker_MapConditionMetaData.DA_HiddenBunker_MapConditionMetaData",
        SerialSize: 403,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HIDDEN_BUNKER"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HIDDENBUNKER_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_System_Ping_Bunker.T_UI_Icon_System_Ping_Bunker",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_HiddenBunker.T_UI_MapCondition_HiddenBunker",
        Difficulty: 5,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LESSOPENEXTRACTIONS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOHATCHES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_ACTIVATEROOFTOPANTENNAS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_RETRIEVEDATA"),
        ],
        RaiderHatchesBlocked: true,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_HuskusPucus_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry HuskusPucusMetaData { get; } = new(
        AssetName: "DA_HuskusPucus_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_HuskusPucus_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_HuskusPucus_MapConditionMetaData.DA_HuskusPucus_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_HuskusPucus_MapConditionMetaData.DA_HuskusPucus_MapConditionMetaData",
        SerialSize: 216,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HUSKUS_POCUS"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_HUSKUS_POCUS_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Map_Arc-Wreckage.T_UI_Icon_Map_Arc-Wreckage",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_HuskGraveyard.T_UI_MapCondition_HuskGraveyard",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_ELECTRIFIEDHUSKS"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_LockedGate_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry LockedGateMetaData { get; } = new(
        AssetName: "DA_LockedGate_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_LockedGate_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_LockedGate_MapConditionMetaData.DA_LockedGate_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_LockedGate_MapConditionMetaData.DA_LockedGate_MapConditionMetaData",
        SerialSize: 332,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_LOCKED_GATE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_LOCKED_GATE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_UI_Icon_LockedGate.T_UI_Icon_LockedGate",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_LockedGate.T_UI_MapCondition_LockedGate",
        Difficulty: 4,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LESSOPENEXTRACTIONS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOHATCHES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_SECURITYCODES"),
        ],
        RaiderHatchesBlocked: true,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_NightRaid_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry NightRaidMetaData { get; } = new(
        AssetName: "DA_NightRaid_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_NightRaid_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_NightRaid_MapConditionMetaData.DA_NightRaid_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_NightRaid_MapConditionMetaData.DA_NightRaid_MapConditionMetaData",
        SerialSize: 333,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_NIGHTRAID"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_NIGHTRAID_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_Event.T_Icon_Event",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_NightRaid.T_UI_MapCondition_NightRaid",
        Difficulty: 4,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_LESSOPENEXTRACTIONS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOHATCHES"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_HIGHERLOOTVALUE"),
        ],
        RaiderHatchesBlocked: true,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: 1,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Peppermint_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry PeppermintMetaData { get; } = new(
        AssetName: "DA_Peppermint_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Peppermint_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Peppermint_MapConditionMetaData.DA_Peppermint_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Peppermint_MapConditionMetaData.DA_Peppermint_MapConditionMetaData",
        SerialSize: 146,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_PEPPERMINT"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_PEPPERMINT_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Harvester.T_UI_MapCondition_Harvester",
        Difficulty: 3,
        BulletPoints: null,
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_ProbeHeist_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry ProbeHeistMetaData { get; } = new(
        AssetName: "DA_ProbeHeist_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_ProbeHeist_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_ProbeHeist_MapConditionMetaData.DA_ProbeHeist_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_ProbeHeist_MapConditionMetaData.DA_ProbeHeist_MapConditionMetaData",
        SerialSize: 213,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_PROBE_HEIST"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_PROBE_HEIST_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Map/T_UI_Icon_Event-ARC-Probe.T_UI_Icon_Event-ARC-Probe",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_ProspectingProbes.T_UI_MapCondition_ProspectingProbes",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_INCREASEDPROBES"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Redirection_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry RedirectionMetaData { get; } = new(
        AssetName: "DA_Redirection_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Redirection_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Redirection_MapConditionMetaData.DA_Redirection_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Redirection_MapConditionMetaData.DA_Redirection_MapConditionMetaData",
        SerialSize: 336,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_REDIRECTION"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_REDIRECTION_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_Redirection.T_Icon_MapCondition_Redirection",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Redirection.T_UI_MapCondition_Redirection",
        Difficulty: 3,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_NOFLASHFREEZE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_EMPERORSIGNALSACTIVE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_FALLINGDEBRIS"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Spearmint_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry SpearmintMetaData { get; } = new(
        AssetName: "DA_Spearmint_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Spearmint_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Spearmint_MapConditionMetaData.DA_Spearmint_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Spearmint_MapConditionMetaData.DA_Spearmint_MapConditionMetaData",
        SerialSize: 144,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_SPEARMINT"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_SPEARMINT_DESC"),
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Spearmint.T_UI_Ping_Enemy_Spearmint",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Spearmint.T_UI_MapCondition_Spearmint",
        Difficulty: 4,
        BulletPoints: null,
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_TowerDefence_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry TowerDefenceMetaData { get; } = new(
        AssetName: "DA_TowerDefence_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_TowerDefence_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_TowerDefence_MapConditionMetaData.DA_TowerDefence_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_TowerDefence_MapConditionMetaData.DA_TowerDefence_MapConditionMetaData",
        SerialSize: 152,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -8,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_TOWER_DEFENCE"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_TOWER_DEFENCE_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_LaunchTower.T_Icon_MapCondition_LaunchTower",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_LaunchTowerLoot.T_UI_MapCondition_LaunchTowerLoot",
        Difficulty: 4,
        BulletPoints: null,
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: null,
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary><c>DA_Turbulence_MapConditionMetaData</c>.</summary>
    public static MapConditionMetaDataEntry TurbulenceMetaData { get; } = new(
        AssetName: "DA_Turbulence_MapConditionMetaData",
        DataAssetPackage: "/Game/Pioneer/MapConditions/DA_Turbulence_MapConditionMetaData",
        ExportPath: "/Game/Pioneer/MapConditions/DA_Turbulence_MapConditionMetaData.DA_Turbulence_MapConditionMetaData:UIMapConditionMetaDataItem_0",
        WrapperExportPath: "/Game/Pioneer/MapConditions/DA_Turbulence_MapConditionMetaData.DA_Turbulence_MapConditionMetaData",
        SerialSize: 340,
        WrapperSerialSize: 14,
        PersistenceDataAssetImportIndex: -9,
        PersistenceDataAssetPath: null,
        Title: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_WINDSTORMALT1"),
        Description: new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_WINDSTORM_DESC"),
        IconPath: "/Game/Pioneer/UI/Assets/Icons/Map_Conditions/T_Icon_MapCondition_Turbulence.T_Icon_MapCondition_Turbulence",
        IconMaterialPath: null,
        PreviewImagePath: "/Game/Pioneer/UI/Assets/MapConditions/T_UI_MapCondition_Turbulence.T_UI_MapCondition_Turbulence",
        Difficulty: 5,
        BulletPoints:
        [
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_HIGHERLOOTVALUE"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_DEBRIS"),
            new MapConditionStringTableEntry(MapConditionLocNs, "ID_MAPCONDITION_BULLETPOINT_HIGHERTHREATARC"),
        ],
        RaiderHatchesBlocked: null,
        StyleTag: null,
        MapMarkerFilter: null,
        InGameMapPresentationMode: null,
        LoadoutRequirement: null,
        MatchmakingFrontendAmbienceTags: ["FE.Ambience.Turbulence"],
        WrapperSchemaStatus: WrapperError,
        WrapperProperties: null);

    /// <summary>All 21 decoded <c>UIMapConditionMetaDataItem_0</c> metadata entries.</summary>
    public static ImmutableArray<MapConditionMetaDataEntry> AllMetaData { get; } =
    [
        BirdCityMetaData,
        BlizzardMetaData,
        BuriedTreasureMetaData,
        CacheThemAllMetaData,
        CeasefireMetaData,
        ColdSnapMetaData,
        ElectromagneticStormMetaData,
        ExtractorMetaData,
        FtueMetaData,
        FrigatesMetaData,
        HarvestSeasonMetaData,
        HiddenBunkerMetaData,
        HuskusPucusMetaData,
        LockedGateMetaData,
        NightRaidMetaData,
        PeppermintMetaData,
        ProbeHeistMetaData,
        RedirectionMetaData,
        SpearmintMetaData,
        TowerDefenceMetaData,
        TurbulenceMetaData,
    ];
}
