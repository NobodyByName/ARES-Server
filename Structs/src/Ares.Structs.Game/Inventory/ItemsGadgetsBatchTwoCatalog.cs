using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked persistence data asset (<c>DA_Persistence_*</c>) in items gadgets batch 2.
/// </summary>
public sealed record GadgetsBatchTwoPersistenceDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked <c>ItemEffectData</c> entry on a gadget UI metadata item.
/// Empty localization strings remain explicitly <see langword="null"/>.
/// </summary>
public sealed record GadgetsBatchTwoEffectDataDefinition(
    bool UseStaticTitle,
    string? StaticTitleNamespace,
    string? StaticTitleKey,
    string? StaticTitleSource,
    string? TextFormatNamespace,
    string? TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>
/// Verified cooked UI gameplay item metadata asset (<c>DA_UIMetaData_*</c>) in items gadgets batch 2.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> paths, and empty localization strings remain <see langword="null"/>.
/// </summary>
public sealed record GadgetsBatchTwoUiMetaDataDefinition(
    string Name,
    string PackagePath,
    string OuterClassImport,
    long OuterSerialSize,
    string? OuterProperties,
    string InnerExportName,
    string InnerClassImport,
    long InnerSerialSize,
    int? PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    int QualityLevel,
    ImmutableArray<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    ImmutableArray<GadgetsBatchTwoEffectDataDefinition> ItemEffectData);

/// <summary>
/// Verified cooked animation, state, or dispersion data asset in items gadgets batch 2.
/// Undecoded exports (such as <c>DA_Animation_Container_PoweredDescender_01</c>) keep <see cref="DecodedPayloadJson"/> explicitly <see langword="null"/>.
/// </summary>
public sealed record GadgetsBatchTwoAuxiliaryAssetDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string SchemaStatus,
    string? ErrorMessage,
    ImmutableArray<string> TopLevelProperties,
    string? DecodedPayloadJson);

/// <summary>
/// Catalog of the 25 extracted <c>/Game/Pioneer/Items/Gadgets/</c> packages (30 exports)
/// sourced from <c>next-batch-items-gadgets-2.json</c>.
/// </summary>
public static class ItemsGadgetsBatchTwoCatalog
{
    /// <summary>All 5 extracted <c>DA_Persistence_*</c> definitions.</summary>
    public static ImmutableArray<GadgetsBatchTwoPersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            "DA_Persistence_TetherGun",
            "/Game/Pioneer/Items/Gadgets/TetherGun/DA_Persistence_TetherGun",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Gadget.TetherGun",
            -1776135328),
        new(
            "DA_Persistence_SprayCan_Fire",
            "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/DA_Persistence_SprayCan_Fire",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Gadget",
            -88669682),
        new(
            "DA_Persistence_PoweredDescender",
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/DA_Persistence_PoweredDescender",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Gadget.PoweredDescender",
            -287542830),
        new(
            "DA_Persistence_MetalDetector_02",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_Persistence_MetalDetector_02",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Gadget.MetalDetector.Snow",
            -497440258),
        new(
            "DA_Persistence_MetalDetector_01",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_01/DA_Persistence_MetalDetector_01",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Gadget.MetalDetector",
            -28450091)
    ];

    /// <summary>All 5 extracted <c>DA_UIMetaData_*</c> definitions.</summary>
    public static ImmutableArray<GadgetsBatchTwoUiMetaDataDefinition> UiMetaDataAssets { get; } =
    [
        new(
            "DA_UIMetaData_TetherGun",
            "/Game/Pioneer/Items/Gadgets/TetherGun/DA_UIMetaData_TetherGun",
            "ScriptImport:2b79c39079edd6b7",
            14L,
            null,
            "UIGameplayItemMetaDataItem_45",
            "ScriptImport:ebe6411796c0f47",
            376L,
            -12,
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
            "ID_ITEMNAMES_GADGETS_TETHERGUN",
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
            "ID_ITEMDESC_TETHERGUN",
            null,
            3,
            ["UI.ItemClassification.Category.Gadget"],
            "/Game/Pioneer/Items/Gadgets/TetherGun/T_UI_Icon_TetherGun.T_UI_Icon_TetherGun",
            "/Game/Pioneer/Items/Gadgets/TetherGun/T_UI_Icon_TetherGun.T_UI_Icon_TetherGun",
            [
                new(
                    true,
                    "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static",
                    "ID_ITEMSTATS_STATIC_TETHERDISTANCE",
                    null,
                    "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format",
                    "ID_STATS_FORMAT_RADIUS_METERS",
                    null,
                    30,
                    false,
                    2),
                new(
                    true,
                    "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static",
                    "ID_ITEMSTATS_STATIC_TETHERDURATION",
                    null,
                    "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format",
                    "ID_STATS_FORMAT_TIME",
                    null,
                    10,
                    false,
                    0)
            ]),
        new(
            "DA_UIMetaData_SprayCan_Fire",
            "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/DA_UIMetaData_SprayCan_Fire",
            "ScriptImport:2b79c39079edd6b7",
            14L,
            null,
            "UIGameplayItemMetaDataItem_75",
            "ScriptImport:ebe6411796c0f47",
            276L,
            -12,
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
            "ID_ITEMNAMES_GADGETS_SPRAYCAN_FIRE",
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
            "ID_ITEMDESC_FLAMESPRAY",
            null,
            2,
            ["UI.ItemClassification.Category.Gadget"],
            "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/T_UI_Icon_SprayCan_Fire.T_UI_Icon_SprayCan_Fire",
            "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/T_UI_Icon_SprayCan_Fire.T_UI_Icon_SprayCan_Fire",
            [
                new(
                    true,
                    "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static",
                    "ID_ITEMSTATS_STATIC_DAMAGEOVERTIME",
                    null,
                    "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format",
                    "ID_STATS_FORMAT_PERSECONDS",
                    null,
                    13,
                    false,
                    2)
            ]),
        new(
            "DA_UIMetaData_PoweredDescender",
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/DA_UIMetaData_PoweredDescender",
            "ScriptImport:2b79c39079edd6b7",
            14L,
            null,
            "UIGameplayItemMetaDataItem_45",
            "ScriptImport:ebe6411796c0f47",
            170L,
            -10,
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
            "ID_ITEMNAMES_GADGETS_POWEREDDESCENDER",
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
            "ID_ITEMDESC_POWEREDDESCENDER",
            null,
            4,
            ["UI.ItemClassification.Category.Gadget"],
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/T_UI_Icon_PoweredDescender.T_UI_Icon_PoweredDescender",
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/T_UI_Icon_PoweredDescender.T_UI_Icon_PoweredDescender",
            []),
        new(
            "DA_UIMetaData_MetalDetector_02",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_UIMetaData_MetalDetector_02",
            "ScriptImport:2b79c39079edd6b7",
            14L,
            null,
            "UIGameplayItemMetaDataItem_45",
            "ScriptImport:ebe6411796c0f47",
            170L,
            -10,
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
            "ID_ITEMNAMES_GADGETS_METALDETECTOR_02",
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
            "ID_ITEMDESC_METALDETECTOR_02",
            null,
            3,
            ["UI.ItemClassification.Category.Gadget"],
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/T_UI_Icon_MetalDetector_02.T_UI_Icon_MetalDetector_02",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/T_UI_Icon_MetalDetector_02.T_UI_Icon_MetalDetector_02",
            []),
        new(
            "DA_UIMetaData_MetalDetector_01",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_01/DA_UIMetaData_MetalDetector_01",
            "ScriptImport:2b79c39079edd6b7",
            14L,
            null,
            "UIGameplayItemMetaDataItem_45",
            "ScriptImport:ebe6411796c0f47",
            164L,
            -10,
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
            "ID_ITEMNAMES_GADGETS_METALDETECTOR",
            null,
            "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
            "ID_ITEMDESC_METALDETECTOR",
            null,
            2,
            ["UI.ItemClassification.Category.Gadget"],
            "/Game/Pioneer/Items/Gadgets/MetalDetector_01/T_UI_Icon_MetalDetector_01.T_UI_Icon_MetalDetector_01",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_01/T_UI_Icon_MetalDetector_01.T_UI_Icon_MetalDetector_01",
            [])
    ];

    /// <summary>All 15 extracted animation, state, and dispersion asset definitions (14 complete, 1 undecoded).</summary>
    public static ImmutableArray<GadgetsBatchTwoAuxiliaryAssetDefinition> AuxiliaryAssets { get; } =
    [
        new(
            "DA_DispersionState_TetherLauncher",
            "/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/DA_DispersionState_TetherLauncher",
            "ScriptImport:31ab7a844ffde292",
            167L,
            "complete",
            null,
            ["Settings"],
            "{\"Settings\":{\"Crouching\":{\"Dispersion\":1.2,\"ModifierMode\":2,\"RecoverySpeed\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.6},\"CrouchMoving\":{\"Dispersion\":1.6,\"ModifierMode\":2},\"Standing\":{\"Dispersion\":1.2,\"ModifierMode\":2,\"RecoverySpeed\":2,\"bOverrideZoomDispersion\":true,\"ZoomDispersionScale\":0.6},\"StandMoving\":{\"Dispersion\":1.2,\"ModifierMode\":2,\"RecoverySpeed\":2},\"Sprinting\":{\"Dispersion\":2.4,\"ModifierMode\":2},\"Uncontrollable\":{\"Dispersion\":5,\"ModifierMode\":2},\"MaxDispersion\":3.5,\"ZoomDispersionScale\":0.4,\"VelocityDispersionMax\":1.5,\"VelocityDispersion\":1,\"DispersionPopMax\":0}}"),
        new(
            "DA_Animation_Gadget_TetherGun_Secondary",
            "/Game/Pioneer/Items/Gadgets/TetherGun/DA_Animation_Gadget_TetherGun_Secondary",
            "ScriptImport:1e6fbfdc95715811",
            45L,
            "complete",
            null,
            ["CharacterGadgetAnimations"],
            "{\"CharacterGadgetAnimations\":{\"Action\":{\"Value\":-4,\"IsNull\":false},\"Loop\":{\"Value\":-6,\"IsNull\":false},\"AimPoses\":{\"AimFwd\":{\"Value\":-1,\"IsNull\":false},\"AimRight\":{\"Value\":-3,\"IsNull\":false},\"AimBwdRight\":{\"Value\":-3,\"IsNull\":false},\"AimLeft\":{\"Value\":-2,\"IsNull\":false},\"AimBwdLeft\":{\"Value\":-2,\"IsNull\":false}},\"AdditiveRun\":{\"Value\":-5,\"IsNull\":false},\"BlendMode\":1}}"),
        new(
            "DA_Animation_Gadget_TetherGun_Primary",
            "/Game/Pioneer/Items/Gadgets/TetherGun/DA_Animation_Gadget_TetherGun_Primary",
            "ScriptImport:1e6fbfdc95715811",
            39L,
            "complete",
            null,
            ["CharacterGadgetAnimations"],
            "{\"CharacterGadgetAnimations\":{\"Release\":{\"Value\":-5,\"IsNull\":false},\"AimPoses\":{\"AimFwd\":{\"Value\":-1,\"IsNull\":false},\"AimRight\":{\"Value\":-3,\"IsNull\":false},\"AimBwdRight\":{\"Value\":-3,\"IsNull\":false},\"AimLeft\":{\"Value\":-2,\"IsNull\":false},\"AimBwdLeft\":{\"Value\":-2,\"IsNull\":false}},\"AdditiveRun\":{\"Value\":-4,\"IsNull\":false},\"BlendMode\":1}}"),
        new(
            "DA_Animation_Container_TetherGun",
            "/Game/Pioneer/Items/Gadgets/TetherGun/DA_Animation_Container_TetherGun",
            "ScriptImport:3e5eb6173cc15f29",
            41L,
            "complete",
            null,
            ["BasePose", "PrimaryUseAnimations", "SecondaryUseAnimations", "AnimationTag", "CombatLocomotionStyle", "RightHandItemSize"],
            "{\"BasePose\":{\"Value\":-1,\"IsNull\":false},\"PrimaryUseAnimations\":{\"Value\":-5,\"IsNull\":false},\"SecondaryUseAnimations\":{\"Value\":-6,\"IsNull\":false},\"AnimationTag\":{\"TagName\":\"Animation.Item.Gadget.Handheld.TetherLauncher\"},\"CombatLocomotionStyle\":1,\"RightHandItemSize\":2}"),
        new(
            "DA_Animation_Container_Spray_Offensive",
            "/Game/Pioneer/Items/Gadgets/Shared/SprayCan/DA_Animation_Container_Spray_Offensive",
            "ScriptImport:3e5eb6173cc15f29",
            42L,
            "complete",
            null,
            ["BasePose", "PrimaryUseAnimations", "AnimationTag", "CombatLocomotionStyle", "RightHandItemShape", "RightHandItemSize"],
            "{\"BasePose\":{\"Value\":-1,\"IsNull\":false},\"PrimaryUseAnimations\":{\"Value\":-5,\"IsNull\":false},\"AnimationTag\":{\"TagName\":\"Animation.Item.Gadget.Handheld.Spray\"},\"CombatLocomotionStyle\":1,\"RightHandItemShape\":1,\"RightHandItemSize\":1}"),
        new(
            "DA_Animation_Container_Spray_01",
            "/Game/Pioneer/Items/Gadgets/Shared/SprayCan/DA_Animation_Container_Spray_01",
            "ScriptImport:3e5eb6173cc15f29",
            44L,
            "complete",
            null,
            ["BasePose", "PrimaryUseAnimations", "SecondaryUseAnimations", "AnimationTag", "CombatLocomotionStyle", "RightHandItemShape", "RightHandItemSize"],
            "{\"BasePose\":{\"Value\":-1,\"IsNull\":false},\"PrimaryUseAnimations\":{\"Value\":-5,\"IsNull\":false},\"SecondaryUseAnimations\":{\"Value\":-6,\"IsNull\":false},\"AnimationTag\":{\"TagName\":\"Animation.Item.Gadget.Handheld.Spray\"},\"CombatLocomotionStyle\":1,\"RightHandItemShape\":1,\"RightHandItemSize\":1}"),
        new(
            "DA_Animation_Gadget_Trigger_Secondary",
            "/Game/Pioneer/Items/Gadgets/Shared/Animation/DA_Animation_Gadget_Trigger_Secondary",
            "ScriptImport:1e6fbfdc95715811",
            38L,
            "complete",
            null,
            ["CharacterGadgetAnimations"],
            "{\"CharacterGadgetAnimations\":{\"Release\":{\"Value\":-1,\"IsNull\":false},\"AimPoses\":{\"AimFwd\":{\"Value\":-5,\"IsNull\":false},\"AimRight\":{\"Value\":-7,\"IsNull\":false},\"AimBwdRight\":{\"Value\":-4,\"IsNull\":false},\"AimLeft\":{\"Value\":-6,\"IsNull\":false},\"AimBwdLeft\":{\"Value\":-3,\"IsNull\":false}},\"AdditiveRun\":{\"Value\":-2,\"IsNull\":false}}}"),
        new(
            "DA_Animation_Gadget_PoweredDescender_Primary",
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/DA_Animation_Gadget_PoweredDescender_Primary",
            "ScriptImport:1e6fbfdc95715811",
            45L,
            "complete",
            null,
            ["CharacterGadgetAnimations"],
            "{\"CharacterGadgetAnimations\":{\"Action\":{\"Value\":-1,\"IsNull\":false},\"Loop\":{\"Value\":-3,\"IsNull\":false},\"Release\":{\"Value\":-2,\"IsNull\":false},\"AimPoses\":{\"AimFwd\":{\"Value\":-4,\"IsNull\":false},\"AimRight\":{\"Value\":-6,\"IsNull\":false},\"AimBwdRight\":{\"Value\":-6,\"IsNull\":false},\"AimLeft\":{\"Value\":-5,\"IsNull\":false},\"AimBwdLeft\":{\"Value\":-5,\"IsNull\":false}},\"BlendMode\":1}}"),
        new(
            "DA_Animation_Container_PoweredDescender_01",
            "/Game/Pioneer/Items/Gadgets/PoweredDescender/DA_Animation_Container_PoweredDescender_01",
            "ScriptImport:3e5eb6173cc15f29",
            1673L,
            "error",
            "error: /Game/Pioneer/Items/Gadgets/PoweredDescender/DA_Animation_Container_PoweredDescender_01: GadgetAnimationContainer.WeaponLocoStates at offset 1495: Struct BWABlendSettings has no known layout",
            [],
            null),
        new(
            "DA_MetalDetector_02_Ping",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_MetalDetector_02_Ping",
            "ScriptImport:8161d736ce20790",
            68L,
            "complete",
            null,
            ["NiagaraSettings", "AudioSettings"],
            "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_AngleLight\",\"AssetName\":\"NS_BuriedDetector_AngleLight\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_AngleLight.NS_BuriedDetector_AngleLight\"}}},\"AudioSettings\":{\"bAttachToComponent\":true,\"DefaultSound\":{\"PackageName\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_Mountaineer_Ping\",\"AssetName\":\"MetalDetector_Mountaineer_Ping\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_Mountaineer_Ping.MetalDetector_Mountaineer_Ping\"},\"FadeOutTime\":0.10000000149011612}}"),
        new(
            "DA_MetalDetector_02_Equipped",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_MetalDetector_02_Equipped",
            "ScriptImport:8161d736ce20790",
            33L,
            "complete",
            null,
            ["NiagaraSettings"],
            "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Equipped\",\"AssetName\":\"NS_BuriedDetector_Equipped\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Equipped.NS_BuriedDetector_Equipped\"}}}}"),
        new(
            "DA_MetalDetector_02_Detected",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_MetalDetector_02_Detected",
            "ScriptImport:8161d736ce20790",
            68L,
            "complete",
            null,
            ["NiagaraSettings", "AudioSettings"],
            "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Detected\",\"AssetName\":\"NS_BuriedDetector_Detected\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Detected.NS_BuriedDetector_Detected\"}}},\"AudioSettings\":{\"bAttachToComponent\":true,\"DefaultSound\":{\"PackageName\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_01_Detected\",\"AssetName\":\"MetalDetector_01_Detected\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_01_Detected.MetalDetector_01_Detected\"},\"FadeOutTime\":0.10000000149011612}}"),
        new(
            "DA_MetalDetector_02_Active",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_MetalDetector_02_Active",
            "ScriptImport:8161d736ce20790",
            44L,
            "complete",
            null,
            ["NiagaraSettings", "AudioSettings"],
            "{\"NiagaraSettings\":{\"bAttachToComponent\":true},\"AudioSettings\":{\"bAttachToComponent\":true,\"DefaultSound\":{\"PackageName\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_Active\",\"AssetName\":\"MetalDetector_Active\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Audio/Gadgets/MetalDetector/MetalDetector_Active.MetalDetector_Active\"},\"FadeOutTime\":0.10000000149011612}}"),
        new(
            "DA_Animation_Container_MetalDetector_02",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_02/DA_Animation_Container_MetalDetector_02",
            "ScriptImport:3e5eb6173cc15f29",
            111L,
            "complete",
            null,
            ["BasePose", "EquipAnimation", "PrimaryUseAnimations", "SecondaryUseAnimations", "AnimationTag", "CombatLocomotionStyle", "WeaponSwagSettings", "ArchetypeLocoStateAsset", "RightHandItemSize"],
            "{\"BasePose\":{\"Value\":-4,\"IsNull\":false},\"EquipAnimation\":{\"EquipToItemAnim\":{\"Value\":-3,\"IsNull\":false},\"EquipBlendOutPoint\":0.85},\"PrimaryUseAnimations\":{\"Value\":-9,\"IsNull\":false},\"SecondaryUseAnimations\":{\"Value\":-9,\"IsNull\":false},\"AnimationTag\":{\"TagName\":\"Animation.Item.Gadget.TwoHanded\"},\"CombatLocomotionStyle\":1,\"WeaponSwagSettings\":{\"TransFrequency\":7,\"WeightScale\":0.8,\"RotFrequency\":10,\"RotResponse\":1,\"RotationAlpha\":0.5},\"ArchetypeLocoStateAsset\":{\"Value\":-1,\"IsNull\":false},\"RightHandItemSize\":2.5}"),
        new(
            "DA_MetalDetector_Equipped",
            "/Game/Pioneer/Items/Gadgets/MetalDetector_01/DA_MetalDetector_Equipped",
            "ScriptImport:8161d736ce20790",
            33L,
            "complete",
            null,
            ["NiagaraSettings"],
            "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Equipped\",\"AssetName\":\"NS_BuriedDetector_Equipped\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Gadgets/NS_BuriedDetector_Equipped.NS_BuriedDetector_Equipped\"}}}}")
    ];
}
