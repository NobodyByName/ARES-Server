using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_*</c> entry from <c>next-batch-items-launchers-3.json</c>.</summary>
public sealed record ItemsLaunchersBatch3PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_Redirector_*</c> entry from <c>next-batch-items-launchers-3.json</c>.</summary>
public sealed record ItemsLaunchersBatch3RedirectorDefinition(
    string Name,
    string DataAssetPath,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int ActualItemImport,
    string? ActualItemPath,
    int? QualityLevel);

/// <summary>Cooked material override entry from <c>DA_WeaponVisuals_*</c>.</summary>
public sealed record ItemsLaunchersBatch3MaterialOverride(
    string SlotName,
    int MaterialImport,
    string? MaterialPath);

/// <summary>Cooked weapon part entry from <c>DA_WeaponVisuals_*</c>.</summary>
public sealed record ItemsLaunchersBatch3WeaponPart(
    int MeshImport,
    string? MeshPath,
    string AttachmentSocket,
    bool CastShadow,
    bool CastContactShadow,
    bool CanBeMerged,
    bool LimitMergedLod,
    int MaxMergedLodIndex);

/// <summary>Cooked <c>DA_WeaponVisuals_*</c> entry from <c>next-batch-items-launchers-3.json</c>.</summary>
public sealed record ItemsLaunchersBatch3WeaponVisualsDefinition(
    string Name,
    string DataAssetPath,
    string ParentVisualsPath,
    ImmutableArray<string>? PartsToRemove,
    ImmutableArray<ItemsLaunchersBatch3MaterialOverride> MaterialOverrides,
    ImmutableArray<ItemsLaunchersBatch3WeaponPart>? WeaponParts);

/// <summary>Cooked UI trait entry from <c>UIGameplayItemMetaDataItem_16</c>.</summary>
public sealed record ItemsLaunchersBatch3UiTrait(
    int DisplayType,
    string HeaderNamespace,
    string HeaderKey,
    string? HeaderSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    double ModifierValue);

/// <summary>Cooked <c>ItemEffectData</c> modifier entry from <c>UIGameplayItemMetaDataItem_16</c>.</summary>
public sealed record ItemsLaunchersBatch3UiEffect(
    bool UseStaticTitle,
    string? StaticTitleKey,
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_16</c> sub-export from <c>next-batch-items-launchers-3.json</c>.</summary>
public sealed record ItemsLaunchersBatch3UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int QualityLevel,
    int UpgradeLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    ImmutableArray<ItemsLaunchersBatch3UiTrait> Traits,
    ImmutableArray<ItemsLaunchersBatch3UiEffect> Effects);

/// <summary>Cooked <c>DA_UIMetaData_*</c> package from <c>next-batch-items-launchers-3.json</c>. Undecoded primary export remains <see langword="null"/>.</summary>
public sealed record ItemsLaunchersBatch3UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsLaunchersBatch3UiMetaDataItem> Items);

/// <summary>
/// Verified catalog of all 21 remaining cooked assets (24 exports) in <c>next-batch-items-launchers-3.json</c>
/// (9 <c>DA_Persistence_*</c>, 4 <c>DA_Redirector_*</c>, 5 <c>DA_WeaponVisuals_*</c>, 3 <c>DA_UIMetaData_*</c>).
/// All undecoded outer <c>UIMetaDataAsset</c> exports, unresolved imports, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsLaunchersBatch3Catalog
{
    private const string ParentMediumVisuals = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A";
    private const string MediumSlotName = "Launcher_AntiArc_Medium_01_A";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string AscendedNameKey = "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_SINGLESHOT_01";
    private const string AscendedDescKey = "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_SINGLESHOT_01";
    private const string SpecialTag = "UI.ItemClassification.Category.Firearm.Special";
    private const string TinyIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Launcher.T_UI_Ammo_Launcher";
    private const string AscendedIcon = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_T0";
    private const string AscendedBigIcon = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_BigIcon_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_BigIcon_T0";
    private const string DisplayTagsNs = "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags";
    private const string StaticStatsNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static";
    private const string ModifiersStatsNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";

    private static readonly ImmutableArray<ItemsLaunchersBatch3UiTrait> s_ascendedTraits =
    [
        new ItemsLaunchersBatch3UiTrait(0, DisplayTagsNs, "ID_ITEMDISPLAYTAG_FIRINGMODE", null, DisplayTagsNs, "ID_ITEMDISPLAYTAG_FIRINGMODE_BREAKACTION", null, 0),
        new ItemsLaunchersBatch3UiTrait(0, StaticStatsNs, "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null, StaticStatsNs, "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null, 0),
    ];

    private static readonly ImmutableArray<ItemsLaunchersBatch3UiEffect> s_ascendedEffects =
    [
        new ItemsLaunchersBatch3UiEffect(false, null, ModifiersStatsNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 20, false, 0),
    ];

    /// <summary>All 9 persistence identifier definitions in final batch 3.</summary>
    public static ImmutableArray<ItemsLaunchersBatch3PersistenceDefinition> PersistenceEntries { get; } =
    [
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_Medium_01_T3", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Persistence_Launcher_AntiArc_Medium_01_T3", "Online.Item.Weapon.Launcher.AntiARC_01.T3", 1343472835),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_Ascended", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/DA_Persistence_Launcher_AntiArc_SingleShot_01_Ascended", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended", 1877975004),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.HighVelocity", -323832101),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.HighVelocity_IncendiaryRounds", -175424615),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.HighVelocity_SprintShooting", 1405711333),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.HighVelocity_SprintShooting_IncendiaryRounds", 1089253156),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.IncendiaryRounds", 748113121),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_SprintShooting", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_SprintShooting", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.SprintShooting", -655092666),
        new ItemsLaunchersBatch3PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_Persistence_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.Ascended.SprintShooting_IncendiaryRounds", 733706452),
    ];

    /// <summary>All 4 redirector definitions in final batch 3.</summary>
    public static ImmutableArray<ItemsLaunchersBatch3RedirectorDefinition> Redirectors { get; } =
    [
        new ItemsLaunchersBatch3RedirectorDefinition("DA_Redirector_Launcher_AntiArc_Medium_01_T0", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Redirector_Launcher_AntiArc_Medium_01_T0", -10, null, -4, null, null),
        new ItemsLaunchersBatch3RedirectorDefinition("DA_Redirector_Launcher_AntiArc_Medium_01_T1", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Redirector_Launcher_AntiArc_Medium_01_T1", -10, null, -4, null, 1),
        new ItemsLaunchersBatch3RedirectorDefinition("DA_Redirector_Launcher_AntiArc_Medium_01_T2", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Redirector_Launcher_AntiArc_Medium_01_T2", -10, null, -4, null, 2),
        new ItemsLaunchersBatch3RedirectorDefinition("DA_Redirector_Launcher_AntiArc_Medium_01_T3", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Qualities/DA_Redirector_Launcher_AntiArc_Medium_01_T3", -10, null, -4, null, 3),
    ];

    /// <summary>All 5 weapon visuals definitions in final batch 3.</summary>
    public static ImmutableArray<ItemsLaunchersBatch3WeaponVisualsDefinition> WeaponVisuals { get; } =
    [
        new ItemsLaunchersBatch3WeaponVisualsDefinition("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonBlue", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonBlue/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonBlue", ParentMediumVisuals, null, [new ItemsLaunchersBatch3MaterialOverride(MediumSlotName, -2, null)], null),
        new ItemsLaunchersBatch3WeaponVisualsDefinition("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonGreen", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonGreen/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonGreen", ParentMediumVisuals, null, [new ItemsLaunchersBatch3MaterialOverride(MediumSlotName, -2, null)], null),
        new ItemsLaunchersBatch3WeaponVisualsDefinition("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonRed", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonRed/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonRed", ParentMediumVisuals, null, [new ItemsLaunchersBatch3MaterialOverride(MediumSlotName, -2, null)], null),
        new ItemsLaunchersBatch3WeaponVisualsDefinition("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonYellow", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonYellow/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonYellow", ParentMediumVisuals, null, [new ItemsLaunchersBatch3MaterialOverride(MediumSlotName, -2, null)], null),
        new ItemsLaunchersBatch3WeaponVisualsDefinition("DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A_Outlander", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/Outlander/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_A_Outlander", ParentMediumVisuals, ["Weapon.Visual.Part.Sensor"], [new ItemsLaunchersBatch3MaterialOverride(MediumSlotName, -2, null)],
        [
            new ItemsLaunchersBatch3WeaponPart(-12, null, "weapon_root", true, true, true, false, 3),
            new ItemsLaunchersBatch3WeaponPart(-11, null, "weapon_root", true, true, true, false, 3),
            new ItemsLaunchersBatch3WeaponPart(-13, null, "weapon_root", true, true, true, false, 3),
        ]),
    ];

    /// <summary>All 3 UI metadata asset packages (3 complete sub-exports, 3 undecoded outer exports) in final batch 3.</summary>
    public static ImmutableArray<ItemsLaunchersBatch3UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new ItemsLaunchersBatch3UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_Ascended", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_Ascended", null,
        [
            new ItemsLaunchersBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, 5, AscendedNameNs, AscendedNameKey, null, AscendedDescNs, AscendedDescKey, null, [SpecialTag], TinyIcon, AscendedIcon, AscendedBigIcon, s_ascendedTraits, s_ascendedEffects),
        ]),
        new ItemsLaunchersBatch3UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity", null,
        [
            new ItemsLaunchersBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, 5, AscendedNameNs, AscendedNameKey, null, AscendedDescNs, AscendedDescKey, null, [SpecialTag], TinyIcon, AscendedIcon, AscendedBigIcon, s_ascendedTraits, s_ascendedEffects),
        ]),
        new ItemsLaunchersBatch3UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_IncendiaryRounds", null,
        [
            new ItemsLaunchersBatch3UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, 5, AscendedNameNs, AscendedNameKey, null, AscendedDescNs, AscendedDescKey, null, [SpecialTag], TinyIcon, AscendedIcon, AscendedBigIcon, s_ascendedTraits, s_ascendedEffects),
        ]),
    ];
}
