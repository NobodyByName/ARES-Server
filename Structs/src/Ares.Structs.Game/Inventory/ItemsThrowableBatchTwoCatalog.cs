using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_*</c> asset in items throwable batch 2.</summary>
public sealed record ItemsThrowableBatch2PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for a <c>DA_Animation_*</c> asset in items throwable batch 2.
/// Unresolved import references and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsThrowableBatch2AnimationDefinition(
    string Name,
    string DataAssetPackage,
    string? AnimationTag,
    int? CombatLocomotionStyle,
    int? RightHandItemShape,
    double? RightHandItemSize,
    int? LeftHandItemShape,
    double? LeftHandItemSize,
    int? GadgetBlendMode,
    string? BasePosePath,
    string? PrimaryUseAnimationsPath);

/// <summary>Verified cooked trait entry inside a throwable UI metadata export.</summary>
public sealed record ItemsThrowableBatch2TraitDefinition(
    int DisplayType,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    double ModifierValue);

/// <summary>Verified cooked item effect stat entry inside a throwable UI metadata export.</summary>
public sealed record ItemsThrowableBatch2EffectDefinition(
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
/// Verified cooked properties for a nested metadata export inside a <c>DA_UIMetaData_*</c> package
/// in items throwable batch 2. Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved
/// <c>PersistenceDataAsset</c> imports, empty localized source strings, and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public sealed record ItemsThrowableBatch2MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    int? QualityLevel,
    ImmutableArray<string>? DisplayTags,
    string? IconPath,
    string? BigIconPath,
    ImmutableArray<ItemsThrowableBatch2TraitDefinition>? Traits,
    ImmutableArray<ItemsThrowableBatch2EffectDefinition>? ItemEffectData,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Final batch of throwable persistence, animation, and UI metadata definitions (batch 2,
/// 29 packages / 43 exports) extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets
/// under <c>/Game/Pioneer/Items/Throwable/</c>. Undecoded, absent, unresolved, or empty fields
/// remain explicitly <c>null</c>.
/// </summary>
public static class ItemsThrowableBatchTwoCatalog
{
    private const string NsNames = "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames";
    private const string NsNamesThrowables = "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables";
    private const string NsDescThrowables = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Throwables.ST_ItemDescriptions_Throwables";
    private const string NsDescUseIndicators = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators";
    private const string NsDescSalvage = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Salvage.ST_ItemDescriptions_Salvage";
    private const string NsInfoFirearms = "/Game/Pioneer/UI/Localization/ST_InfoRows_Firearms.ST_InfoRows_Firearms";
    private const string NsStatsStatic = "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static";
    private const string NsStatsFormat = "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format";

    /// <summary><c>DA_Persistence_Throwable_Trailblazer</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceTrailblazer { get; } = new(
        Name: "DA_Persistence_Throwable_Trailblazer",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Trailblazer/DA_Persistence_Throwable_Trailblazer",
        IdentifierTag: "Online.Item.Gadget.Throwable.Trailblazer",
        AssetId: -153748567);

    /// <summary><c>DA_Persistence_Throwable_TempPhysicsSpread</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceTempPhysicsSpread { get; } = new(
        Name: "DA_Persistence_Throwable_TempPhysicsSpread",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TempPhysicsSpread/DA_Persistence_Throwable_TempPhysicsSpread",
        IdentifierTag: "Online.Item.Gadget.Throwable.TempPhysicsSpread",
        AssetId: 731672158);

    /// <summary><c>DA_Persistence_Salvage_Tarragon_Part</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceSalvageTarragonPart { get; } = new(
        Name: "DA_Persistence_Salvage_Tarragon_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TarragonPart_01/DA_Persistence_Salvage_Tarragon_Part",
        IdentifierTag: "Online.Item.Salvage.Mat_Tarragon_Part",
        AssetId: 545423693);

    /// <summary><c>DA_Persistence_Throwable_StaminaDoTGrenade</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceStaminaDoTGrenade { get; } = new(
        Name: "DA_Persistence_Throwable_StaminaDoTGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/DA_Persistence_Throwable_StaminaDoTGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.StaminaDoTGrenade",
        AssetId: 866643291);

    /// <summary><c>DA_Persistence_Throwable_SmokeGrenade_Small</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceSmokeGrenadeSmall { get; } = new(
        Name: "DA_Persistence_Throwable_SmokeGrenade_Small",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/DA_Persistence_Throwable_SmokeGrenade_Small",
        IdentifierTag: "Online.Item.Gadget.Throwable.SmokeGrenade_Small",
        AssetId: -1268138127);

    /// <summary><c>DA_Persistence_SmokeGrenade</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceSmokeGrenade { get; } = new(
        Name: "DA_Persistence_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/SmokeGrenade/DA_Persistence_SmokeGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.SmokeGrenade",
        AssetId: 984123027);

    /// <summary><c>DA_Persistence_Throwable_ShrapnelGrenade</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceShrapnelGrenade { get; } = new(
        Name: "DA_Persistence_Throwable_ShrapnelGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/DA_Persistence_Throwable_ShrapnelGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.ShrapnelGrenade",
        AssetId: 2121538320);

    /// <summary><c>DA_Persistence_ScatterMissileGrenade</c>.</summary>
    public static ItemsThrowableBatch2PersistenceDefinition PersistenceScatterMissileGrenade { get; } = new(
        Name: "DA_Persistence_ScatterMissileGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/DA_Persistence_ScatterMissileGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.ScatterMissileGrenade",
        AssetId: -1074160440);

    /// <summary><c>DA_Animation_Container_Salvage_Tarragon_Part</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerSalvageTarragonPart { get; } = new(
        Name: "DA_Animation_Container_Salvage_Tarragon_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TarragonPart_01/DA_Animation_Container_Salvage_Tarragon_Part",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 6.0,
        LeftHandItemShape: 3,
        LeftHandItemSize: null,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Container_SmokeGrenade_Small_01</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerSmokeGrenadeSmall01 { get; } = new(
        Name: "DA_Animation_Container_SmokeGrenade_Small_01",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/DA_Animation_Container_SmokeGrenade_Small_01",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 2.0,
        LeftHandItemShape: null,
        LeftHandItemSize: 2.0,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Container_ShrapnelGrenade_01</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerShrapnelGrenade01 { get; } = new(
        Name: "DA_Animation_Container_ShrapnelGrenade_01",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/DA_Animation_Container_ShrapnelGrenade_01",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 3.5,
        LeftHandItemShape: null,
        LeftHandItemSize: 3.5,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Container_GlowStick</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerGlowStick { get; } = new(
        Name: "DA_Animation_Container_GlowStick",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Shared/Glowstick_01/DA_Animation_Container_GlowStick",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 1.0,
        LeftHandItemShape: null,
        LeftHandItemSize: 1.0,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Gadget_Grenade_Primary</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationGadgetGrenadePrimary { get; } = new(
        Name: "DA_Animation_Gadget_Grenade_Primary",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Shared/Animation/DA_Animation_Gadget_Grenade_Primary",
        AnimationTag: null,
        CombatLocomotionStyle: null,
        RightHandItemShape: null,
        RightHandItemSize: null,
        LeftHandItemShape: null,
        LeftHandItemSize: null,
        GadgetBlendMode: 1,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Container_Trailblazer_01</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerTrailblazer01 { get; } = new(
        Name: "DA_Animation_Container_Trailblazer_01",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Shared/Animation/DA_Animation_Container_Trailblazer_01",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 4.0,
        LeftHandItemShape: null,
        LeftHandItemSize: 4.0,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_Animation_Container_GrenadeHomingMissile_01</c>.</summary>
    public static ItemsThrowableBatch2AnimationDefinition AnimationContainerGrenadeHomingMissile01 { get; } = new(
        Name: "DA_Animation_Container_GrenadeHomingMissile_01",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Shared/Animation/DA_Animation_Container_GrenadeHomingMissile_01",
        AnimationTag: "Animation.Item.Gadget.Throwable.Grenade",
        CombatLocomotionStyle: 1,
        RightHandItemShape: 1,
        RightHandItemSize: 4.0,
        LeftHandItemShape: null,
        LeftHandItemSize: 4.0,
        GadgetBlendMode: null,
        BasePosePath: null,
        PrimaryUseAnimationsPath: null);

    /// <summary><c>DA_UIMetaData_Throwable_VolcanicRock</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiVolcanicRock { get; } = new(
        Name: "DA_UIMetaData_Throwable_VolcanicRock",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/VolcanicRock/DA_UIMetaData_Throwable_VolcanicRock",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_VOLCANIC_ROCK",
        ItemNameSource: null,
        DescriptionNamespace: NsDescUseIndicators,
        DescriptionKey: "ID_ITEMDESC_THROW",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Theme.Nature",
            "UI.ItemClassification.Category.Misc",
            "UI.ItemClassification.Property.Usable",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/VolcanicRock/T_UI_Icon_Throwable_VolcanicRock.T_UI_Icon_Throwable_VolcanicRock",
        BigIconPath: "/Game/Pioneer/Items/Throwable/VolcanicRock/T_UI_Icon_Throwable_VolcanicRock.T_UI_Icon_Throwable_VolcanicRock",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_FLATDAMAGE", null, NsStatsFormat, "ID_STATS_FORMAT_DEFAULT", null, 10.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_Trailblazer</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiTrailblazer { get; } = new(
        Name: "DA_UIMetaData_Throwable_Trailblazer",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Trailblazer/DA_UIMetaData_Throwable_Trailblazer",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_TRAILBLAZER",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_TRAILBLAZER",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/Trailblazer/T_UI_Icon_Throwable_Trailblazer.T_UI_Icon_Throwable_Trailblazer",
        BigIconPath: "/Game/Pioneer/Items/Throwable/Trailblazer/T_UI_Icon_Throwable_Trailblazer.T_UI_Icon_Throwable_Trailblazer",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_FLATDAMAGE", null, NsStatsFormat, "ID_STATS_FORMAT_DEFAULT", null, 20.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 2.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ThrowableDecoy</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiThrowableDecoy { get; } = new(
        Name: "DA_UIMetaData_ThrowableDecoy",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ThrowableDecoy/DA_UIMetaData_ThrowableDecoy",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_LURE_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_THROWABLEDECOY",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/ThrowableDecoy/T_UI_Icon_ThrowableDecoy.T_UI_Icon_ThrowableDecoy",
        BigIconPath: "/Game/Pioneer/Items/Throwable/ThrowableDecoy/T_UI_Icon_ThrowableDecoy.T_UI_Icon_ThrowableDecoy",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 15.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 50.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_TetherGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiTetherGrenade { get; } = new(
        Name: "DA_UIMetaData_Throwable_TetherGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TetherGrenade/DA_UIMetaData_Throwable_TetherGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_TETHERGRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_TETHERGRENADE",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/TetherGrenade/T_UI_Icon_Throwable_TetherGrenade.T_UI_Icon_Throwable_TetherGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/TetherGrenade/T_UI_Icon_Throwable_TetherGrenade.T_UI_Icon_Throwable_TetherGrenade",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 8.5, false, 0),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_TETHERDURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 1.0, false, 0),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Salvage_Tarragon_Part</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiSalvageTarragonPart { get; } = new(
        Name: "DA_UIMetaData_Salvage_Tarragon_Part",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TarragonPart_01/DA_UIMetaData_Salvage_Tarragon_Part",
        ItemNameNamespace: NsNames,
        ItemNameKey: "ID_ITEMNAMES_TARRAGON_PART_ALT2",
        ItemNameSource: null,
        DescriptionNamespace: NsDescUseIndicators,
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: [
            "UI.ItemClassification.Theme.ARC",
            "UI.ItemClassification.Category.CraftingMaterial.Recyclable",
            "UI.ItemClassification.Property.Usable",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/TarragonPart_01/T_UI_Icon_Salvage_Tarragon_Part.T_UI_Icon_Salvage_Tarragon_Part",
        BigIconPath: "/Game/Pioneer/Items/Throwable/TarragonPart_01/T_UI_Icon_Salvage_Tarragon_Part.T_UI_Icon_Salvage_Tarragon_Part",
        Traits: [
            new ItemsThrowableBatch2TraitDefinition(1, NsDescSalvage, "ID_ITEMDESCRIPTIONS_SALVAGE_TARRAGON_PART", null, 0.0),
        ],
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_MULTIDAMAGE_SCATTERMISSILEGRENADE", null, NsStatsFormat, "ID_STATS_FORMAT_MULTIDAMAGE_TARRAGONPARTGRENADE", null, 40.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 5.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_TaggingGrenade_Stats</c> (<c>UIStatsMetaDataItem_0</c> has only unresolved <c>PersistenceDataAsset</c>).</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiTaggingGrenadeStats { get; } = new(
        Name: "DA_UIMetaData_Throwable_TaggingGrenade_Stats",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TaggingGrenade/DA_UIMetaData_Throwable_TaggingGrenade_Stats",
        ItemNameNamespace: null,
        ItemNameKey: null,
        ItemNameSource: null,
        DescriptionNamespace: null,
        DescriptionKey: null,
        DescriptionSource: null,
        QualityLevel: null,
        DisplayTags: null,
        IconPath: null,
        BigIconPath: null,
        Traits: null,
        ItemEffectData: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_TaggingGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiTaggingGrenade { get; } = new(
        Name: "DA_UIMetaData_Throwable_TaggingGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/TaggingGrenade/DA_UIMetaData_Throwable_TaggingGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_TAGGING_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_TAGGINGGRENADE",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/TaggingGrenade/T_UI_Icon_Throwable_TaggingGrenade.T_UI_Icon_Throwable_TaggingGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/TaggingGrenade/T_UI_Icon_Throwable_TaggingGrenade.T_UI_Icon_Throwable_TaggingGrenade",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 30.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 6.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_StaminaDoTGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiStaminaDoTGrenade { get; } = new(
        Name: "DA_UIMetaData_Throwable_StaminaDoTGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/DA_UIMetaData_Throwable_StaminaDoTGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_GAS_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_STAMINADOTGRENADE",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/T_UI_Icon_Throwable_StaminaDoTGrenade.T_UI_Icon_Throwable_StaminaDoTGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/T_UI_Icon_Throwable_StaminaDoTGrenade.T_UI_Icon_Throwable_StaminaDoTGrenade",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_STAMINADAMAGEOVERTIME", null, NsStatsFormat, "ID_STATS_FORMAT_PERSECONDS", null, 25.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 20.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 7.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Snowball</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiSnowball { get; } = new(
        Name: "DA_UIMetaData_Snowball",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/Snowball/DA_UIMetaData_Snowball",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_SNOWBALL",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_SNOWBALL",
        DescriptionSource: null,
        QualityLevel: null,
        DisplayTags: [
            "UI.ItemClassification.Category.Misc.Nature",
            "UI.ItemClassification.Property.Usable",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/Snowball/T_UI_Icon_Snowball.T_UI_Icon_Snowball",
        BigIconPath: "/Game/Pioneer/Items/Throwable/Snowball/T_UI_Icon_Snowball.T_UI_Icon_Snowball",
        Traits: null,
        ItemEffectData: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_SmokeGrenade_Small</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiSmokeGrenadeSmall { get; } = new(
        Name: "DA_UIMetaData_Throwable_SmokeGrenade_Small",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/DA_UIMetaData_Throwable_SmokeGrenade_Small",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_SMOKE_GRENADE_SMALL",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_SMOKEGRENADE_SMALL",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/T_UI_Icon_Throwable_SmokeGrenade_Small.T_UI_Icon_Throwable_SmokeGrenade_Small",
        BigIconPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/T_UI_Icon_Throwable_SmokeGrenade_Small.T_UI_Icon_Throwable_SmokeGrenade_Small",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 6.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 2.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_SmokeGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiSmokeGrenade { get; } = new(
        Name: "DA_UIMetaData_SmokeGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/SmokeGrenade/DA_UIMetaData_SmokeGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_SMOKE_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_SMOKEGRENADE",
        DescriptionSource: null,
        QualityLevel: 3,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/T_UI_Icon_SmokeGrenade.T_UI_Icon_SmokeGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/T_UI_Icon_SmokeGrenade.T_UI_Icon_SmokeGrenade",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_DURATION", null, NsStatsFormat, "ID_STATS_FORMAT_DURATION_SECONDS", null, 20.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 7.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_ShrapnelGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiShrapnelGrenade { get; } = new(
        Name: "DA_UIMetaData_Throwable_ShrapnelGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/DA_UIMetaData_Throwable_ShrapnelGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_SHRAPNEL_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ST_ITEMDESC_SHRAPNELGRENADE",
        DescriptionSource: null,
        QualityLevel: 2,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/T_UI_Icon_Throwable_ShrapnelGrenade.T_UI_Icon_Throwable_ShrapnelGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/ShrapnelGrenade/T_UI_Icon_Throwable_ShrapnelGrenade.T_UI_Icon_Throwable_ShrapnelGrenade",
        Traits: [
            new ItemsThrowableBatch2TraitDefinition(1, NsInfoFirearms, "ID_INFOROW_DMGBONUS_LIGHTAMMO", null, 0.0),
        ],
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_FLATDAMAGE", null, NsStatsFormat, "ID_STATS_FORMAT_DEFAULT", null, 60.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 6.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_ScatterMissileGrenade</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiScatterMissileGrenade { get; } = new(
        Name: "DA_UIMetaData_ScatterMissileGrenade",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/DA_UIMetaData_ScatterMissileGrenade",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_WOLFPACK",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_SCATTERMISSILEGRENADE",
        DescriptionSource: null,
        QualityLevel: 4,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/T_UI_Icon_ScatterMissileGrenade.T_UI_Icon_ScatterMissileGrenade",
        BigIconPath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/T_UI_Icon_ScatterMissileGrenade.T_UI_Icon_ScatterMissileGrenade",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_MULTIDAMAGE_SCATTERMISSILEGRENADE", null, NsStatsFormat, "ID_STATS_FORMAT_MULTIDAMAGE_SCATTERMISSILEGRENADE", null, 166.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_HOMINGRANGE", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 100.0, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_UIMetaData_Throwable_ImpactGrenade_Small</c>.</summary>
    public static ItemsThrowableBatch2MetaDataDefinition UiImpactGrenadeSmall { get; } = new(
        Name: "DA_UIMetaData_Throwable_ImpactGrenade_Small",
        DataAssetPackage: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/DA_UIMetaData_Throwable_ImpactGrenade_Small",
        ItemNameNamespace: NsNamesThrowables,
        ItemNameKey: "ID_ITEMNAMES_THROWABLES_LIGHT_IMPACT_GRENADE",
        ItemNameSource: null,
        DescriptionNamespace: NsDescThrowables,
        DescriptionKey: "ID_ITEMDESC_IMPACTGRENADE_SMALL",
        DescriptionSource: null,
        QualityLevel: 1,
        DisplayTags: [
            "UI.ItemClassification.Category.Utility.Grenade",
        ],
        IconPath: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/T_UI_Icon_Throwable_ImpactGrenade_Small.T_UI_Icon_Throwable_ImpactGrenade_Small",
        BigIconPath: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/T_UI_Icon_Throwable_ImpactGrenade_Small.T_UI_Icon_Throwable_ImpactGrenade_Small",
        Traits: null,
        ItemEffectData: [
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_FLATDAMAGE", null, NsStatsFormat, "ID_STATS_FORMAT_DEFAULT", null, 30.0, false, 2),
            new ItemsThrowableBatch2EffectDefinition(true, NsStatsStatic, "ID_ITEMSTATS_STATIC_RADIUS", null, NsStatsFormat, "ID_STATS_FORMAT_RADIUS_METERS", null, 2.5, false, 2),
        ],
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All 8 extracted <c>DA_Persistence_*</c> definitions in items throwable batch 2.</summary>
    public static ImmutableArray<ItemsThrowableBatch2PersistenceDefinition> AllPersistence { get; } =
    [
        PersistenceTrailblazer,
        PersistenceTempPhysicsSpread,
        PersistenceSalvageTarragonPart,
        PersistenceStaminaDoTGrenade,
        PersistenceSmokeGrenadeSmall,
        PersistenceSmokeGrenade,
        PersistenceShrapnelGrenade,
        PersistenceScatterMissileGrenade,
    ];

    /// <summary>All 7 extracted <c>DA_Animation_*</c> definitions in items throwable batch 2.</summary>
    public static ImmutableArray<ItemsThrowableBatch2AnimationDefinition> AllAnimations { get; } =
    [
        AnimationContainerSalvageTarragonPart,
        AnimationContainerSmokeGrenadeSmall01,
        AnimationContainerShrapnelGrenade01,
        AnimationContainerGlowStick,
        AnimationGadgetGrenadePrimary,
        AnimationContainerTrailblazer01,
        AnimationContainerGrenadeHomingMissile01,
    ];

    /// <summary>All 14 extracted <c>DA_UIMetaData_*</c> definitions in items throwable batch 2.</summary>
    public static ImmutableArray<ItemsThrowableBatch2MetaDataDefinition> AllMetaData { get; } =
    [
        UiVolcanicRock,
        UiTrailblazer,
        UiThrowableDecoy,
        UiTetherGrenade,
        UiSalvageTarragonPart,
        UiTaggingGrenadeStats,
        UiTaggingGrenade,
        UiStaminaDoTGrenade,
        UiSnowball,
        UiSmokeGrenadeSmall,
        UiSmokeGrenade,
        UiShrapnelGrenade,
        UiScatterMissileGrenade,
        UiImpactGrenadeSmall,
    ];
}
