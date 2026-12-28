using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_*</c> entry from <c>next-batch-items-launchers-2.json</c>.</summary>
public sealed record ItemsLaunchersBatch2PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_Redirector_*</c> entry from <c>next-batch-items-launchers-2.json</c>.</summary>
public sealed record ItemsLaunchersBatch2RedirectorDefinition(
    string Name,
    string DataAssetPath,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int ActualItemImport,
    string? ActualItemPath,
    int? QualityLevel);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_*</c> sub-export from <c>next-batch-items-launchers-2.json</c>.</summary>
public sealed record ItemsLaunchersBatch2UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int QualityLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>Cooked <c>DA_UIMetaData_*</c> package from <c>next-batch-items-launchers-2.json</c>. Undecoded primary export remains <see langword="null"/>.</summary>
public sealed record ItemsLaunchersBatch2UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsLaunchersBatch2UiMetaDataItem> Items);

/// <summary>Cooked <c>ItemEffectData</c> modifier entry from <c>DA_Upgrade_*</c>.</summary>
public sealed record ItemsLaunchersBatch2UpgradeEffect(
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>Cooked <c>DA_Upgrade_*</c> entry from <c>next-batch-items-launchers-2.json</c>.</summary>
public sealed record ItemsLaunchersBatch2UpgradeDefinition(
    string Name,
    string DataAssetPath,
    int? WeaponModImport,
    string? WeaponModPath,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionKey,
    string? DescriptionSource,
    string IconPath,
    bool? IsAscensionNode,
    ImmutableArray<string> ChildrenPaths,
    ImmutableArray<ItemsLaunchersBatch2UpgradeEffect> Effects);

/// <summary>Cooked ballistics/animation support asset from <c>next-batch-items-launchers-2.json</c>.</summary>
public sealed record ItemsLaunchersBatch2SupportAsset(
    string Name,
    string DataAssetPath,
    bool IsComplete,
    string? UndecodedReason);

/// <summary>
/// Verified catalog of all 25 cooked assets (36 exports) in <c>next-batch-items-launchers-2.json</c>
/// (6 <c>DA_Persistence_*</c>, 4 <c>DA_Redirector_*</c>, 7 <c>DA_UIMetaData_*</c>, 4 <c>DA_Upgrade_*</c>, 4 support assets).
/// All undecoded exports, unresolved imports, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsLaunchersBatch2Catalog
{
    private const string BaseNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string BaseNameKey = "ST_ITEMNAME_FIREARM_LAUNCHER_ANTIARC_SINGLESHOT_01_ALTERNATIVE2";
    private const string BaseDescKey = "ID_ITEMDESC_LAUNCHER_ANTIARC_SINGLESHOT_01_SHORT";
    private const string AscendedNameKey = "ST_ITEMNAME_FIREARM_ASCENDED_LAUNCHER_ANTIARC_SINGLESHOT_01";
    private const string AscendedDescKey = "ID_ITEMDESC_ASCENDED_LAUNCHER_ANTIARC_SINGLESHOT_01";
    private const string AscendedIcon = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_T0";
    private const string AscendedBigIcon = "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_BigIcon_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_Ascended_BigIcon_T0";
    private const string SpecialTag = "UI.ItemClassification.Category.Firearm.Special";

    /// <summary>All 6 persistence identifier definitions in batch 2.</summary>
    public static ImmutableArray<ItemsLaunchersBatch2PersistenceDefinition> PersistenceEntries { get; } =
    [
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_LauncherAmmo", "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/DA_Persistence_LauncherAmmo", "Online.Item.Payload.Rifle.LauncherAmmo", 562831704),
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_T3", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Persistence_Launcher_AntiArc_SingleShot_01_T3", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.T3", -1446627584),
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_T2", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Persistence_Launcher_AntiArc_SingleShot_01_T2", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.T2", 1144930413),
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_T1", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Persistence_Launcher_AntiArc_SingleShot_01_T1", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.T1", 1472476772),
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01_T0", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Persistence_Launcher_AntiArc_SingleShot_01_T0", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01.T0", -641513441),
        new ItemsLaunchersBatch2PersistenceDefinition("DA_Persistence_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_Persistence_Launcher_AntiArc_SingleShot_01", "Online.Item.Weapon.Launcher.AntiARC_SingleShot_01", 979354624),
    ];

    /// <summary>All 4 redirector definitions in batch 2.</summary>
    public static ImmutableArray<ItemsLaunchersBatch2RedirectorDefinition> Redirectors { get; } =
    [
        new ItemsLaunchersBatch2RedirectorDefinition("DA_Redirector_Launcher_AntiArc_SingleShot_01_T3", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Redirector_Launcher_AntiArc_SingleShot_01_T3", -9, null, -4, null, 3),
        new ItemsLaunchersBatch2RedirectorDefinition("DA_Redirector_Launcher_AntiArc_SingleShot_01_T2", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Redirector_Launcher_AntiArc_SingleShot_01_T2", -9, null, -4, null, 2),
        new ItemsLaunchersBatch2RedirectorDefinition("DA_Redirector_Launcher_AntiArc_SingleShot_01_T1", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Redirector_Launcher_AntiArc_SingleShot_01_T1", -9, null, -4, null, 1),
        new ItemsLaunchersBatch2RedirectorDefinition("DA_Redirector_Launcher_AntiArc_SingleShot_01_T0", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Qualities/DA_Redirector_Launcher_AntiArc_SingleShot_01_T0", -9, null, -4, null, null),
    ];

    /// <summary>All 7 UI metadata asset packages (11 complete sub-exports, 7 undecoded outer exports) in batch 2.</summary>
    public static ImmutableArray<ItemsLaunchersBatch2UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_LauncherAmmo", "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/DA_UIMetaData_LauncherAmmo", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_4", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_LAUNCHER_AMMO", null, "ID_ITEMDESC_LAUNCHERAMMO", null, ["UI.ItemClassification.Category.RiflePayload"], "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/T_UI_Icon_LauncherAmmo.T_UI_Icon_LauncherAmmo", "/Game/Pioneer/Items/Launchers/Shared/Projectiles/LauncherAmmo/T_UI_Icon_LauncherAmmo.T_UI_Icon_LauncherAmmo"),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_UIMetaData_Launcher_AntiArc_SingleShot_01", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_0", -18, null, 3, BaseNameNs, BaseNameKey, null, BaseDescKey, null, [SpecialTag], "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_T0", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T0"),
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_1", -19, null, 3, BaseNameNs, BaseNameKey, null, BaseDescKey, null, [SpecialTag], "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_T1.T_UI_Icon_Launcher_AntiArc_SingleShot_01_T1", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T1.T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T1"),
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -17, null, 3, BaseNameNs, BaseNameKey, null, BaseDescKey, null, [SpecialTag], "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_T0", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T0.T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T0"),
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_2", -20, null, 3, BaseNameNs, BaseNameKey, null, BaseDescKey, null, [SpecialTag], "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_T2.T_UI_Icon_Launcher_AntiArc_SingleShot_01_T2", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T2.T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T2"),
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_3", -21, null, 3, BaseNameNs, BaseNameKey, null, BaseDescKey, null, [SpecialTag], "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_T3.T_UI_Icon_Launcher_AntiArc_SingleShot_01_T3", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T3.T_UI_Icon_Launcher_AntiArc_SingleShot_01_BigIcon_T3"),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_SprintShooting_IncendiaryRounds", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, AscendedNameNs, AscendedNameKey, null, AscendedDescKey, null, [SpecialTag], AscendedIcon, AscendedBigIcon),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_SprintShooting", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_SprintShooting", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, AscendedNameNs, AscendedNameKey, null, AscendedDescKey, null, [SpecialTag], AscendedIcon, AscendedBigIcon),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, AscendedNameNs, AscendedNameKey, null, AscendedDescKey, null, [SpecialTag], AscendedIcon, AscendedBigIcon),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting_IncendiaryRounds", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, AscendedNameNs, AscendedNameKey, null, AscendedDescKey, null, [SpecialTag], AscendedIcon, AscendedBigIcon),
        ]),
        new ItemsLaunchersBatch2UiMetaDataAsset("DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Permutations/DA_UIMetaData_Launcher_AntiArc_SingleShot_01_HighVelocity_SprintShooting", null,
        [
            new ItemsLaunchersBatch2UiMetaDataItem("UIGameplayItemMetaDataItem_16", -13, null, 6, AscendedNameNs, AscendedNameKey, null, AscendedDescKey, null, [SpecialTag], AscendedIcon, AscendedBigIcon),
        ]),
    ];

    /// <summary>All 4 ascended upgrade definitions in batch 2.</summary>
    public static ImmutableArray<ItemsLaunchersBatch2UpgradeDefinition> Upgrades { get; } =
    [
        new ItemsLaunchersBatch2UpgradeDefinition("DA_Upgrade_Launcher_AntiArc_SingleShot_01_SprintShooting", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_SprintShooting", -2, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_SPRINTSHOOTING", null, "ST_ITEMDESC_ACSENDEDUPGRADE_SPRINTSHOOTING", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SprintShooting.T_UI_Icon_Upgrade_SprintShooting", null, [], []),
        new ItemsLaunchersBatch2UpgradeDefinition("DA_Upgrade_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_IncendiaryRounds", -2, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYGRENADES", null, "ST_ITEMDESC_ACSENDEDUPGRADE_INCENDIARYGRENADES", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncendiaryGranadeAmmo.T_UI_Icon_Upgrade_IncendiaryGranadeAmmo", null, [],
        [
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_BURNDAMAGEOVERTIME_POSITIVE", null, 11.25, 0),
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_BURNDURATION_POSITIVE", null, 5, 0),
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_DAMAGE_NEGATIVE", null, 40, 1),
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_PROJECTILEFIREPOWER_NEGATIVE", null, 15, 1),
        ]),
        new ItemsLaunchersBatch2UpgradeDefinition("DA_Upgrade_Launcher_AntiArc_SingleShot_01_HighVelocity", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_HighVelocity", -2, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_HIGHVELOCITY", null, "ST_ITEMDESC_ACSENDEDUPGRADE_HIGHVELOCITY", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Increase_Velocity.T_UI_Icon_Upgrade_Increase_Velocity", null, [],
        [
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_PROJECTILEFIREPOWER_POSITIVE", null, 100, 0),
            new ItemsLaunchersBatch2UpgradeEffect("ID_ITEMSTATS_MODIFIERS_ZOOMDISPERSIONSCALE_POSITIVE", null, 50, 0),
        ]),
        new ItemsLaunchersBatch2UpgradeDefinition("DA_Upgrade_Launcher_AntiArc_SingleShot_01_Ascended", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_Ascended", null, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null, "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", true,
        [
            "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_HighVelocity.DA_Upgrade_Launcher_AntiArc_SingleShot_01_HighVelocity",
            "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_SprintShooting.DA_Upgrade_Launcher_AntiArc_SingleShot_01_SprintShooting",
            "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/Ascended/Upgrades/DA_Upgrade_Launcher_AntiArc_SingleShot_01_IncendiaryRounds.DA_Upgrade_Launcher_AntiArc_SingleShot_01_IncendiaryRounds",
        ], []),
    ];

    /// <summary>All 4 ballistics/animation support assets (3 complete, 1 undecoded) in batch 2.</summary>
    public static ImmutableArray<ItemsLaunchersBatch2SupportAsset> SupportAssets { get; } =
    [
        new ItemsLaunchersBatch2SupportAsset("DA_WeaponAnimations_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_WeaponAnimations_Launcher_AntiArc_SingleShot_01", true, null),
        new ItemsLaunchersBatch2SupportAsset("DA_RecoilProfile_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_RecoilProfile_Launcher_AntiArc_SingleShot_01", true, null),
        new ItemsLaunchersBatch2SupportAsset("DA_ItemAnimationContainer_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_ItemAnimationContainer_Launcher_AntiArc_SingleShot_01", false, "Struct BWABlendSettings has no known layout"),
        new ItemsLaunchersBatch2SupportAsset("DA_DispersionState_Launcher_AntiArc_SingleShot_01", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_SingleShot_01/DA_DispersionState_Launcher_AntiArc_SingleShot_01", true, null),
    ];
}
