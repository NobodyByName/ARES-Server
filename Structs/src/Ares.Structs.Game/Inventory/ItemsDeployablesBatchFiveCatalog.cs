using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> asset in items deployables batch 5.</summary>
public sealed record ItemsDeployablesBatch5PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_Animation_Container_*</c> asset in items deployables batch 5.
/// Unresolved import references and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsDeployablesBatch5AnimationDefinition(
    string Name,
    string DataAssetPackage,
    string AnimationTag,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    double RightHandItemSize,
    int LeftHandItemShape,
    double LeftHandItemSize,
    double SwagTransFrequency,
    double? SwagWeightScale,
    double? SwagRotFrequency,
    double SwagRotationAlpha,
    string? BasePosePath,
    string? PrimaryUseAnimationsPath,
    string? ArchetypeLocoStateAssetPath);

/// <summary>Verified cooked properties for a <c>DA_PingInfo_*</c> asset in items deployables batch 5.</summary>
public sealed record ItemsDeployablesBatch5PingInfoDefinition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string? TitleSource,
    string IconPath,
    string DialogueTag);

/// <summary>Verified cooked properties for a <c>DA_Effect_*</c> asset in items deployables batch 5.</summary>
public sealed record ItemsDeployablesBatch5EffectAssetDefinition(
    string Name,
    string DataAssetPackage,
    bool AttachToComponent,
    double NormalOffset,
    string DefaultSoundPath,
    double FadeOutTime);

/// <summary>Verified cooked item effect stat entry inside a deployable UI metadata export.</summary>
public sealed record ItemsDeployablesBatch5UiEffectDefinition(
    bool UseStaticTitle,
    string StaticTitleNamespace,
    string StaticTitleKey,
    string? StaticTitleSource,
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>
/// Verified cooked properties for a nested <c>UIGameplayItemMetaDataItem_*</c> export inside a
/// <c>DA_UIMetaData_*</c> package in items deployables batch 5. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> imports, empty localized
/// source strings, and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsDeployablesBatch5MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath,
    ImmutableArray<ItemsDeployablesBatch5UiEffectDefinition>? ItemEffectData,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch of deployable item definitions (batch 5, 17 packages / 21 exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Items/Deployables/</c>.
/// Undecoded, absent, unresolved, or empty fields remain explicitly <c>null</c>.
/// </summary>
public static class ItemsDeployablesBatchFiveCatalog
{
    private const string NsNamesDeployables = "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables";
    private const string NsDescDeployables = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables";
    private const string NsNamesSalvage = "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage";
    private const string NsDescSalvage = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Salvage.ST_ItemDescriptions_Salvage";
    private const string NsStatsStatic = "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static";
    private const string NsStatsFormat = "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format";

    /// <summary><c>DA_Persistence_LaserTrap_SmokeGrenade</c>.</summary>
    public static ItemsDeployablesBatch5PersistenceDefinition PersistenceLaserTrapSmokeGrenade { get; } = new(
        Name: "DA_Persistence_LaserTrap_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/DA_Persistence_LaserTrap_SmokeGrenade",
        IdentifierTag: "Online.Item.Gadget.Deployable.LaserTrap_SmokeGrenade",
        AssetId: 1117674957);

    /// <summary><c>DA_Persistence_LaserTrap_StaminaDoT</c>.</summary>
    public static ItemsDeployablesBatch5PersistenceDefinition PersistenceLaserTrapStaminaDoT { get; } = new(
        Name: "DA_Persistence_LaserTrap_StaminaDoT",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/DA_Persistence_LaserTrap_StaminaDoT",
        IdentifierTag: "Online.Item.Gadget.Deployable.LaserTrap_StaminaDoT",
        AssetId: -871523219);

    /// <summary><c>DA_Persistence_LaserTrap_ThrowableDecoy</c>.</summary>
    public static ItemsDeployablesBatch5PersistenceDefinition PersistenceLaserTrapThrowableDecoy { get; } = new(
        Name: "DA_Persistence_LaserTrap_ThrowableDecoy",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/DA_Persistence_LaserTrap_ThrowableDecoy",
        IdentifierTag: "Online.Item.Gadget.Deployable.LaserTrap_ThrowableDecoy",
        AssetId: 305351814);

    /// <summary><c>DA_Persistence_LaunchPad</c>.</summary>
    public static ItemsDeployablesBatch5PersistenceDefinition PersistenceLaunchPad { get; } = new(
        Name: "DA_Persistence_LaunchPad",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaunchPad/DA_Persistence_LaunchPad",
        IdentifierTag: "Online.Item.Gadget.Deployable.LaunchPad",
        AssetId: 1071164706);

    /// <summary><c>DA_Persistence_Salvage_Meerkat_Part</c> (verbatim <c>Meercat</c> spelling in cooked tag).</summary>
    public static ItemsDeployablesBatch5PersistenceDefinition PersistenceSalvageMeerkatPart { get; } = new(
        Name: "DA_Persistence_Salvage_Meerkat_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/MeerkatPart_01/DA_Persistence_Salvage_Meerkat_Part",
        IdentifierTag: "Online.Item.Salvage.Mat_Meercat_Part",
        AssetId: -1407886517);

    /// <summary><c>DA_Animation_Container_LaserTrap_SmokeGrenade</c>.</summary>
    public static ItemsDeployablesBatch5AnimationDefinition AnimationLaserTrapSmokeGrenade { get; } = new(
        Name: "DA_Animation_Container_LaserTrap_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/DA_Animation_Container_LaserTrap_SmokeGrenade",
        AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 2,
        RightHandItemSize: 6.800001,
        LeftHandItemShape: 1,
        LeftHandItemSize: 4.3,
        SwagTransFrequency: 4.0,
        SwagWeightScale: null,
        SwagRotFrequency: null,
        SwagRotationAlpha: 0.3,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null,
        ArchetypeLocoStateAssetPath: null);

    /// <summary><c>DA_Animation_Container_LaserTrap_StaminaDoT</c>.</summary>
    public static ItemsDeployablesBatch5AnimationDefinition AnimationLaserTrapStaminaDoT { get; } = new(
        Name: "DA_Animation_Container_LaserTrap_StaminaDoT",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/DA_Animation_Container_LaserTrap_StaminaDoT",
        AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 6.8,
        LeftHandItemShape: 1,
        LeftHandItemSize: 3.5,
        SwagTransFrequency: 4.0,
        SwagWeightScale: null,
        SwagRotFrequency: null,
        SwagRotationAlpha: 0.3,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null,
        ArchetypeLocoStateAssetPath: null);

    /// <summary><c>DA_Animation_Container_LaserTrap_ThrowableDecoy</c>.</summary>
    public static ItemsDeployablesBatch5AnimationDefinition AnimationLaserTrapThrowableDecoy { get; } = new(
        Name: "DA_Animation_Container_LaserTrap_ThrowableDecoy",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/DA_Animation_Container_LaserTrap_ThrowableDecoy",
        AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 2,
        RightHandItemSize: 6.8,
        LeftHandItemShape: 2,
        LeftHandItemSize: 6.56,
        SwagTransFrequency: 4.0,
        SwagWeightScale: null,
        SwagRotFrequency: null,
        SwagRotationAlpha: 0.3,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null,
        ArchetypeLocoStateAssetPath: null);

    /// <summary><c>DA_Animation_Container_Salvage_Meerkat_Part_Turret</c>.</summary>
    public static ItemsDeployablesBatch5AnimationDefinition AnimationSalvageMeerkatPartTurret { get; } = new(
        Name: "DA_Animation_Container_Salvage_Meerkat_Part_Turret",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_Animation_Container_Salvage_Meerkat_Part_Turret",
        AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 3,
        RightHandItemSize: 8.0,
        LeftHandItemShape: 3,
        LeftHandItemSize: 6.0,
        SwagTransFrequency: 4.0,
        SwagWeightScale: 0.3,
        SwagRotFrequency: 3.0,
        SwagRotationAlpha: 0.7,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null,
        ArchetypeLocoStateAssetPath: null);

    /// <summary><c>DA_PingInfo_LaserTrap_SmokeGrenade</c>.</summary>
    public static ItemsDeployablesBatch5PingInfoDefinition PingLaserTrapSmokeGrenade { get; } = new(
        Name: "DA_PingInfo_LaserTrap_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/DA_PingInfo_LaserTrap_SmokeGrenade",
        TitleNamespace: NsNamesDeployables,
        TitleKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_SMOKEGRENADE",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/T_UI_Icon_LaserTrap_SmokeGrenade.T_UI_Icon_LaserTrap_SmokeGrenade",
        DialogueTag: "DialogueBucketParameter.Item.LaserTrapSmoke");

    /// <summary><c>DA_PingInfo_LaserTrap_StaminaDoT</c>.</summary>
    public static ItemsDeployablesBatch5PingInfoDefinition PingLaserTrapStaminaDoT { get; } = new(
        Name: "DA_PingInfo_LaserTrap_StaminaDoT",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/DA_PingInfo_LaserTrap_StaminaDoT",
        TitleNamespace: NsNamesDeployables,
        TitleKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_STAMINADOT",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/T_UI_Icon_LaserTrap_StaminaDoT.T_UI_Icon_LaserTrap_StaminaDoT",
        DialogueTag: "DialogueBucketParameter.Item.LaserTrapGas");

    /// <summary><c>DA_PingInfo_LaserTrap_ThrowableDecoy</c>.</summary>
    public static ItemsDeployablesBatch5PingInfoDefinition PingLaserTrapThrowableDecoy { get; } = new(
        Name: "DA_PingInfo_LaserTrap_ThrowableDecoy",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/DA_PingInfo_LaserTrap_ThrowableDecoy",
        TitleNamespace: NsNamesDeployables,
        TitleKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_THROWABLEDECOY",
        TitleSource: null,
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/T_UI_Icon_LaserTrap_ThrowableDecoy.T_UI_Icon_LaserTrap_ThrowableDecoy",
        DialogueTag: "DialogueBucketParameter.Item.LaserTrapLure");

    /// <summary><c>DA_Effect_MeerkatPart_Deployed</c>.</summary>
    public static ItemsDeployablesBatch5EffectAssetDefinition EffectMeerkatPartDeployed { get; } = new(
        Name: "DA_Effect_MeerkatPart_Deployed",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_Effect_MeerkatPart_Deployed",
        AttachToComponent: true,
        NormalOffset: 25.0,
        DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/MeerkatPart/MeerkatPart_Deploy.MeerkatPart_Deploy",
        FadeOutTime: 1.0);

    /// <summary><c>DA_UIMetaData_LaserTrap_SmokeGrenade</c>.</summary>
    public static ItemsDeployablesBatch5MetaDataDefinition UiLaserTrapSmokeGrenade { get; } = new(
        Name: "DA_UIMetaData_LaserTrap_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/DA_UIMetaData_LaserTrap_SmokeGrenade",
        ItemNameNamespace: NsNamesDeployables,
        ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_SMOKEGRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescDeployables,
        DescriptionKey: "ID_ITEMDESC_LASERTRAP_SMOKEGRENADE",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Mine",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/T_UI_Icon_LaserTrap_SmokeGrenade.T_UI_Icon_LaserTrap_SmokeGrenade",
        BigIconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/T_UI_Icon_LaserTrap_SmokeGrenade.T_UI_Icon_LaserTrap_SmokeGrenade",
        ItemEffectData: [
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 20.0, false, 2),
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 7.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_LaserTrap_StaminaDoT</c>.</summary>
    public static ItemsDeployablesBatch5MetaDataDefinition UiLaserTrapStaminaDoT { get; } = new(
        Name: "DA_UIMetaData_LaserTrap_StaminaDoT",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/DA_UIMetaData_LaserTrap_StaminaDoT",
        ItemNameNamespace: NsNamesDeployables,
        ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_STAMINADOT",
        ItemNameSource: null,
        DescriptionNamespace: NsDescDeployables,
        DescriptionKey: "ID_ITEMDESC_LASERTRAP_STAMINADOT",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Mine",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/T_UI_Icon_LaserTrap_StaminaDoT.T_UI_Icon_LaserTrap_StaminaDoT",
        BigIconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/T_UI_Icon_LaserTrap_StaminaDoT.T_UI_Icon_LaserTrap_StaminaDoT",
        ItemEffectData: [
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_STAMINADAMAGEOVERTIME", null, NsStatsFormat, "ID_STATS_FORMAT_PERSECONDS", null, 25.0, false, 2),
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 20.0, false, 2),
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 7.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_LaserTrap_ThrowableDecoy</c>.</summary>
    public static ItemsDeployablesBatch5MetaDataDefinition UiLaserTrapThrowableDecoy { get; } = new(
        Name: "DA_UIMetaData_LaserTrap_ThrowableDecoy",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/DA_UIMetaData_LaserTrap_ThrowableDecoy",
        ItemNameNamespace: NsNamesDeployables,
        ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_THROWABLEDECOY",
        ItemNameSource: null,
        DescriptionNamespace: NsDescDeployables,
        DescriptionKey: "ID_ITEMDESC_LASERTRAP_THROWABLEDECOY",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Mine",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/T_UI_Icon_LaserTrap_ThrowableDecoy.T_UI_Icon_LaserTrap_ThrowableDecoy",
        BigIconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/T_UI_Icon_LaserTrap_ThrowableDecoy.T_UI_Icon_LaserTrap_ThrowableDecoy",
        ItemEffectData: [
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 15.0, false, 2),
            new ItemsDeployablesBatch5UiEffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 50.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Salvage_Meerkat_Part</c> (verbatim leading <c>:</c> in cooked description key).</summary>
    public static ItemsDeployablesBatch5MetaDataDefinition UiSalvageMeerkatPart { get; } = new(
        Name: "DA_UIMetaData_Salvage_Meerkat_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Deployables/MeerkatPart_01/DA_UIMetaData_Salvage_Meerkat_Part",
        ItemNameNamespace: NsNamesSalvage,
        ItemNameKey: "ID_ITEMNAMES_SALVAGE_MEERKAT_DRIVER",
        ItemNameSource: null,
        DescriptionNamespace: NsDescSalvage,
        DescriptionKey: ":ID_ITEMDESCRIPTIONS_SALVAGE_MEERKAT_DRIVER",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "UI.ItemClassification.Theme.ARC",
            "UI.ItemClassification.Category.CraftingMaterial.Recyclable",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_01/T_UI_Icon_Salvage_Meerkat_Part.T_UI_Icon_Salvage_Meerkat_Part",
        BigIconPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_01/T_UI_Icon_Salvage_Meerkat_Part.T_UI_Icon_Salvage_Meerkat_Part",
        ItemEffectData: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 5 extracted <c>DA_Persistence_*</c> definitions in items deployables batch 5.</summary>
    public static ImmutableArray<ItemsDeployablesBatch5PersistenceDefinition> AllPersistence { get; } =
    [
        PersistenceLaserTrapSmokeGrenade,
        PersistenceLaserTrapStaminaDoT,
        PersistenceLaserTrapThrowableDecoy,
        PersistenceLaunchPad,
        PersistenceSalvageMeerkatPart,
    ];

    /// <summary>All 4 extracted <c>DA_Animation_Container_*</c> definitions in items deployables batch 5.</summary>
    public static ImmutableArray<ItemsDeployablesBatch5AnimationDefinition> AllAnimations { get; } =
    [
        AnimationLaserTrapSmokeGrenade,
        AnimationLaserTrapStaminaDoT,
        AnimationLaserTrapThrowableDecoy,
        AnimationSalvageMeerkatPartTurret,
    ];

    /// <summary>All 3 extracted <c>DA_PingInfo_*</c> definitions in items deployables batch 5.</summary>
    public static ImmutableArray<ItemsDeployablesBatch5PingInfoDefinition> AllPingInfos { get; } =
    [
        PingLaserTrapSmokeGrenade,
        PingLaserTrapStaminaDoT,
        PingLaserTrapThrowableDecoy,
    ];

    /// <summary>All 1 extracted <c>DA_Effect_*</c> definition in items deployables batch 5.</summary>
    public static ImmutableArray<ItemsDeployablesBatch5EffectAssetDefinition> AllEffects { get; } =
    [
        EffectMeerkatPartDeployed,
    ];

    /// <summary>All 4 extracted <c>DA_UIMetaData_*</c> definitions in items deployables batch 5.</summary>
    public static ImmutableArray<ItemsDeployablesBatch5MetaDataDefinition> AllMetaData { get; } =
    [
        UiLaserTrapSmokeGrenade,
        UiLaserTrapStaminaDoT,
        UiLaserTrapThrowableDecoy,
        UiSalvageMeerkatPart,
    ];
}
