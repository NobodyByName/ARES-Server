using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Localized string reference extracted verbatim from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21LocalizedString(string? Namespace, string? Key, string? Source);

/// <summary>Persistence record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21PersistenceItem(string PackagePath, string AssetName, string ExportName, string? IdentifierTag, int? AssetId);

/// <summary>Redirector record extracted from items firearms batch 21 (unresolved import refs left null).</summary>
public sealed record ItemsFirearmsBatch21RedirectorItem(string PackagePath, string AssetName, string ExportName, string? PersistenceDataAssetPath, string? ActualItemPath, int? QualityLevel);

/// <summary>Item skin slot record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21SkinSlotItem(string PackagePath, string AssetName, string ExportName, string? PersistenceDataAssetPath, ImmutableArray<string> Tags, int? DevelopmentAvailability);

/// <summary>UI gameplay item metadata record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21UiGameplayItem(string PackagePath, string AssetName, string ExportName, string? PersistenceDataAssetPath, ItemsFirearmsBatch21LocalizedString? ItemName, ItemsFirearmsBatch21LocalizedString? Description, int? QualityLevel, int? UpgradeLevel, ImmutableArray<string> DisplayTags, string? TinyIconPackageName);

/// <summary>Floating-point stat record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21FloatingPointStat(string PackagePath, string AssetName, string ExportName, double? StatValue, ItemsFirearmsBatch21LocalizedString? DefaultFormat, int? CompareMode, ItemsFirearmsBatch21LocalizedString? StatName, long? PropertyHash);

/// <summary>Progress-bar stat record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21ProgressBarStat(string PackagePath, string AssetName, string ExportName, double? StatValue, double? StatMaximum, ItemsFirearmsBatch21LocalizedString? StatName, long? PropertyHash);

/// <summary>UI stats group record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21StatsGroup(string PackagePath, string AssetName, string ExportName, ImmutableArray<int> StatExportIndices);

/// <summary>UI stats metadata item record extracted from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21StatsMetaDataItem(string PackagePath, string AssetName, string ExportName, string? PersistenceDataAssetPath, ImmutableArray<string> StatGroups);

/// <summary>Complex decoded weapon/dispersion/recoil export preserved verbatim as JSON from items firearms batch 21.</summary>
public sealed record ItemsFirearmsBatch21RawDecodedExport(string PackagePath, string AssetName, string ExportName, string ClassName, string PropertiesJson);

/// <summary>Errored export from items firearms batch 21 with properties left explicitly null.</summary>
public sealed record ItemsFirearmsBatch21ErroredExport(string PackagePath, string AssetName, string ExportName, string ClassName, string SchemaStatus, string? Properties);

/// <summary>
/// Verbatim catalog of the 25 packages (48 exports: 40 complete, 8 decode errors left explicitly null)
/// extracted from <c>/Game/Pioneer/Items/Firearms/</c> in <c>next-batch-items-firearms-21.json</c>.
/// </summary>
public static class ItemsFirearmsBatchTwentyOneCatalog
{
    /// <summary>All 10 <c>DA_Persistence_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21PersistenceItem> PersistenceItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Persistence_Shotgun_PumpAction_01_T0", "DA_Persistence_Shotgun_PumpAction_01_T0", "DA_Persistence_Shotgun_PumpAction_01_T0", "Online.Item.Weapon.Rifle.Shotgun_02.0", -1123417641),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Persistence_Shotgun_PumpAction_01_T1", "DA_Persistence_Shotgun_PumpAction_01_T1", "DA_Persistence_Shotgun_PumpAction_01_T1", "Online.Item.Weapon.Rifle.Shotgun_02.1", 269867465),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Persistence_Shotgun_PumpAction_01_T2", "DA_Persistence_Shotgun_PumpAction_01_T2", "DA_Persistence_Shotgun_PumpAction_01_T2", "Online.Item.Weapon.Rifle.Shotgun_02.2", 226834931),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Persistence_Shotgun_PumpAction_01_T3", "DA_Persistence_Shotgun_PumpAction_01_T3", "DA_Persistence_Shotgun_PumpAction_01_T3", "Online.Item.Weapon.Rifle.Shotgun_02.3", 331271227),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_Persistence_ItemSkinSlot_ShotgunSemiAuto01", "DA_Persistence_ItemSkinSlot_ShotgunSemiAuto01", "DA_Persistence_ItemSkinSlot_ShotgunSemiAuto01", "Online.Item.ItemSkinSlot.ShotgunSemiAuto01", -568820750),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_Persistence_Shotgun_SemiAuto_01", "DA_Persistence_Shotgun_SemiAuto_01", "DA_Persistence_Shotgun_SemiAuto_01", "Online.Item.Weapon.Rifle.Rifle_Shotgun_01", 970327905),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Persistence_Shotgun_SemiAuto_01_T0", "DA_Persistence_Shotgun_SemiAuto_01_T0", "DA_Persistence_Shotgun_SemiAuto_01_T0", "Online.Item.Weapon.Rifle.Rifle_Shotgun_01.0", 1123609629),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Persistence_Shotgun_SemiAuto_01_T1", "DA_Persistence_Shotgun_SemiAuto_01_T1", "DA_Persistence_Shotgun_SemiAuto_01_T1", "Online.Item.Weapon.Rifle.Rifle_Shotgun_01.1", -131543983),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Persistence_Shotgun_SemiAuto_01_T2", "DA_Persistence_Shotgun_SemiAuto_01_T2", "DA_Persistence_Shotgun_SemiAuto_01_T2", "Online.Item.Weapon.Rifle.Rifle_Shotgun_01.2", 737182316),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Persistence_Shotgun_SemiAuto_01_T3", "DA_Persistence_Shotgun_SemiAuto_01_T3", "DA_Persistence_Shotgun_SemiAuto_01_T3", "Online.Item.Weapon.Rifle.Rifle_Shotgun_01.3", -630279513),
    ];

    /// <summary>All 7 <c>DA_Redirector_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21RedirectorItem> RedirectorItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Redirector_Shotgun_PumpAction_01_T0", "DA_Redirector_Shotgun_PumpAction_01_T0", "DA_Redirector_Shotgun_PumpAction_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Redirector_Shotgun_PumpAction_01_T1", "DA_Redirector_Shotgun_PumpAction_01_T1", "DA_Redirector_Shotgun_PumpAction_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Redirector_Shotgun_PumpAction_01_T2", "DA_Redirector_Shotgun_PumpAction_01_T2", "DA_Redirector_Shotgun_PumpAction_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Qualities/DA_Redirector_Shotgun_PumpAction_01_T3", "DA_Redirector_Shotgun_PumpAction_01_T3", "DA_Redirector_Shotgun_PumpAction_01_T3", null, null, 3),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Redirector_Shotgun_SemiAuto_01_T0", "DA_Redirector_Shotgun_SemiAuto_01_T0", "DA_Redirector_Shotgun_SemiAuto_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Redirector_Shotgun_SemiAuto_01_T1", "DA_Redirector_Shotgun_SemiAuto_01_T1", "DA_Redirector_Shotgun_SemiAuto_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Qualities/DA_Redirector_Shotgun_SemiAuto_01_T2", "DA_Redirector_Shotgun_SemiAuto_01_T2", "DA_Redirector_Shotgun_SemiAuto_01_T2", null, null, 2),
    ];

    /// <summary>All 1 <c>DA_ItemSkinSlot_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21SkinSlotItem> SkinSlotItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_ItemSkinSlot_ShotgunSemiAuto01", "DA_ItemSkinSlot_ShotgunSemiAuto01", "DA_ItemSkinSlot_ShotgunSemiAuto01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.ShotgunSemiAuto01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 5 <c>UIGameplayItemMetaDataItem_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21UiGameplayItem> UiGameplayItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "UIGameplayItemMetaDataItem_250", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_SHOTGUN_SEMIAUTO_01", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SHOTGUN_SEMIAUTO_01_SHORT", null), null, null, ["UI.ItemClassification.Category.Firearm.Shotgun"], "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "UIGameplayItemMetaDataItem_251", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_SHOTGUN_SEMIAUTO_01", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SHOTGUN_SEMIAUTO_01_SHORT", null), 4, 1, ["UI.ItemClassification.Category.Firearm.Shotgun"], "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "UIGameplayItemMetaDataItem_252", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_SHOTGUN_SEMIAUTO_01", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SHOTGUN_SEMIAUTO_01_SHORT", null), 4, 2, ["UI.ItemClassification.Category.Firearm.Shotgun"], "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "UIGameplayItemMetaDataItem_253", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_SHOTGUN_SEMIAUTO_01", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SHOTGUN_SEMIAUTO_01_SHORT", null), 4, 3, ["UI.ItemClassification.Category.Firearm.Shotgun"], "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "UIGameplayItemMetaDataItem_254", null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_SHOTGUN_SEMIAUTO_01", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SHOTGUN_SEMIAUTO_01_SHORT", null), 4, 4, ["UI.ItemClassification.Category.Firearm.Shotgun"], "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun"),
    ];

    /// <summary>All 4 complete <c>UIFloatingPointStat_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21FloatingPointStat> FloatingPointStats { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIFloatingPointStat_1", 2.5d, new("/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_TIME", null), 1, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_RELOAD_TIME", null), 357935440L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIFloatingPointStat_2", 70d, new("/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RPM", null), null, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_FIRE_RATE", null), 1553116747L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIFloatingPointStat_1", 2.5d, new("/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_TIME", null), 1, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_RELOAD_TIME", null), 357935440L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIFloatingPointStat_2", 70d, new("/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RPM", null), null, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_FIRE_RATE", null), 1553116747L),
    ];

    /// <summary>All 6 complete <c>UIProgressBarStat_*</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21ProgressBarStat> ProgressBarStats { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIProgressBarStat_1", 1500d, 20000d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_DAMAGE_RANGE", null), 7023609L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIProgressBarStat_2", 4.0411620140075684d, 5d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_HANDLING", null), 1039726891L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIProgressBarStat_6", 4.25d, 10d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_ACCURACY", null), 1601760706L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIProgressBarStat_1", 1500d, 20000d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_DAMAGE_RANGE", null), 7023609L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIProgressBarStat_2", 4.0411620140075684d, 5d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_HANDLING", null), 1039726891L),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIProgressBarStat_6", 4.25d, 10d, new("/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_ACCURACY", null), 1601760706L),
    ];

    /// <summary>All 2 <c>UIStatsGroup_0</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21StatsGroup> StatsGroups { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIStatsGroup_0", [5, 1, 2, 3, 6, 7, 8]),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIStatsGroup_0", [5, 1, 2, 3, 6, 7, 8]),
    ];

    /// <summary>All 2 <c>UIStatsMetaDataItem_50</c> exports in batch 21.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21StatsMetaDataItem> StatsMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIStatsMetaDataItem_50", null, ["[Default, ObjectReference { Value = 9, IsNull = False }]"]),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIStatsMetaDataItem_50", null, ["[Default, ObjectReference { Value = 9, IsNull = False }]"]),
    ];

    /// <summary>All 3 complete weapon/dispersion/recoil exports preserved verbatim as JSON.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21RawDecodedExport> RawDecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_WeaponAnimations_Shotgun_SemiAuto_01", "DA_WeaponAnimations_Shotgun_SemiAuto_01", "DA_WeaponAnimations_Shotgun_SemiAuto_01", "ScriptImport:206374d18944446", "{\"CharacterWeaponAnimations\":{\"GunDownPose\":{\"Value\":-9,\"IsNull\":false},\"GunUpPose\":{\"Value\":-10,\"IsNull\":false},\"OneHandedItemPose\":{\"Value\":-11,\"IsNull\":false},\"LeftHandWeaponGrip\":{\"Value\":-10,\"IsNull\":false},\"RightHandWeaponGrip\":{\"Value\":-10,\"IsNull\":false},\"WeaponGripGunDown\":{\"Value\":-6,\"IsNull\":false},\"WeaponGripGunDownBlendMask\":{\"Value\":-13,\"IsNull\":false},\"bUseGunDownGripAsRestGrip\":false,\"GunUpToGunDown\":{\"Value\":-7,\"IsNull\":false},\"GunDownToADS\":{\"Value\":-3,\"IsNull\":false},\"ADSToGunUp\":{\"Value\":-5,\"IsNull\":false},\"SpawnIn\":[{\"Value\":-2,\"IsNull\":false}],\"Fire\":[{\"Value\":-8,\"IsNull\":false}],\"bUseCustomADSFire\":true,\"ADSFire\":[{\"Value\":-4,\"IsNull\":false}],\"FireEnd\":{\"AnimSequence\":{\"Value\":-1,\"IsNull\":false},\"BlendOutPoint\":0},\"ADSFireEnd\":{\"AnimSequence\":{\"Value\":-1,\"IsNull\":false},\"BlendOutPoint\":0}}}"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_DispersionState_Shotgun_SemiAuto_01", "DA_DispersionState_Shotgun_SemiAuto_01", "DA_DispersionState_Shotgun_SemiAuto_01", "ScriptImport:31ab7a844ffde292", "{\"Settings\":{\"Crouching\":{\"Dispersion\":4,\"ModifierMode\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.9,\"ZoomFireDispersionMultiplier\":0.8},\"CrouchMoving\":{\"Dispersion\":4,\"ModifierMode\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.9,\"ZoomFireDispersionMultiplier\":0.8},\"Standing\":{\"Dispersion\":4,\"ModifierMode\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.9,\"ZoomFireDispersionMultiplier\":0.8},\"StandMoving\":{\"Dispersion\":4,\"ModifierMode\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.9,\"ZoomFireDispersionMultiplier\":0.8},\"Sprinting\":{\"Dispersion\":4.5,\"ModifierMode\":2,\"ZoomDispersionScale\":0.8},\"Uncontrollable\":{\"Dispersion\":4.5,\"ModifierMode\":2,\"ZoomDispersionScale\":0.8},\"Falling\":{\"Dispersion\":4.5,\"ZoomDispersionScale\":0.8},\"FireDispersionGainPattern\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0.5,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":0.5,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"SampleCount\":4,\"FireDispersionMax\":2,\"MaxDispersion\":6,\"MinDispersion\":1.5,\"DispersionSampleCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0.3328996,\"LeaveTangent\":0},{\"Time\":0.5775342,\"Value\":0.42360973,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":0.9,\"Interpolation\":\"Linear\",\"ArriveTangent\":1.5293677,\"LeaveTangent\":1.5293663}]}},\"RecoverySpeed\":3.5,\"ZoomDispersionScale\":0.9,\"VelocityDispersionMax\":0,\"VelocityDispersion\":0,\"VelocityDispersionRecovery\":10,\"DispersionPopMax\":1,\"PopRecoverySpeed\":0.15}}"),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_RecoilProfile_Shotgun_SemiAuto_01", "DA_RecoilProfile_Shotgun_SemiAuto_01", "DA_RecoilProfile_Shotgun_SemiAuto_01", "ScriptImport:394f717ae2f64067", "{\"Profile\":{\"RecoilCurveYaw\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0.693051,\"LeaveTangent\":0},{\"Time\":0.982044,\"Value\":1.2,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0.10385805,\"LeaveTangent\":0.10385805},{\"Time\":1.9579546,\"Value\":0.20334935,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0.79653704,\"LeaveTangent\":0.79653704},{\"Time\":2.9907389,\"Value\":2.8,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0.28647158,\"LeaveTangent\":0.28647158},{\"Time\":3.8755121,\"Value\":0.75267506,\"Interpolation\":\"Cubic\",\"ArriveTangent\":-0.15421522,\"LeaveTangent\":-0.15421522},{\"Time\":4.936072,\"Value\":2.5,\"Interpolation\":\"Cubic\",\"ArriveTangent\":-0.3523267,\"LeaveTangent\":-0.3523267},{\"Time\":6.011811,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":-0.876308}]}},\"YawProceduralRange\":[-0.5,-1.5],\"RecoilCurvePitch\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":2.676612,\"LeaveTangent\":0},{\"Time\":3.0184255,\"Value\":9.055276,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":6,\"Value\":22,\"Interpolation\":\"Linear\",\"ArriveTangent\":0.835413,\"LeaveTangent\":0.835414}]}},\"PitchProceduralRange\":[1,1],\"RecoverySpeed\":3,\"AdsGainMultiplier\":0.8,\"LerpSpeed\":0.3,\"SampleCount\":6}}"),
    ];

    /// <summary>All 8 decode-errored exports in batch 21 with properties explicitly null.</summary>
    public static ImmutableArray<ItemsFirearmsBatch21ErroredExport> ErroredExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIFloatingPointStat_0", "ScriptImport:dbbcb1ee8530c4e", "error: /Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2284: String length 1331734580 at offset 2340 is too large", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats", "DA_UIMetaData_Shotgun_PumpAction_01_Stats", "UIProgressBarStat_0", "ScriptImport:1dfcbae73a1029b0", "error: /Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01_Stats: UIProgressBarStat.Modifiers at offset 2600: Count -1934671434 at offset 2659 is outside 0..1048576", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_ItemAnimationContainer_Shotgun_SemiAuto_01", "DA_ItemAnimationContainer_Shotgun_SemiAuto_01", "DA_ItemAnimationContainer_Shotgun_SemiAuto_01", "ScriptImport:1ba54361c5f646cc", "error: /Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_ItemAnimationContainer_Shotgun_SemiAuto_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1803: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "DA_UIMetaData_Shotgun_SemiAuto_01", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIFloatingPointStat_0", "ScriptImport:dbbcb1ee8530c4e", "error: /Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2272: String length 1331734580 at offset 2328 is too large", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new("/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "DA_UIMetaData_Shotgun_SemiAuto_01_Stats", "UIProgressBarStat_0", "ScriptImport:1dfcbae73a1029b0", "error: /Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/DA_UIMetaData_Shotgun_SemiAuto_01_Stats: UIProgressBarStat.Modifiers at offset 2588: Count -1934671434 at offset 2647 is outside 0..1048576", null),
    ];
}
