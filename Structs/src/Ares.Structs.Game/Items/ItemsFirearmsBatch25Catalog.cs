using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>Export entry from <c>next-batch-items-firearms-25.json</c>. Undecoded exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain <see langword="null"/>.</summary>
public sealed record ItemsFirearmsBatch25Export(
    string PackageName,
    string PackagePath,
    string ExportName,
    string ClassId,
    string SchemaStatus,
    string? IdentifierTagName,
    int? AssetId,
    int? QualityLevel,
    string? DisplayNameNamespace,
    string? DisplayNameKey,
    string? DisplayNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    string? IconPath,
    int? PersistenceDataAssetImport,
    int? ActualItemImport,
    bool? IsAscensionNode);

/// <summary>Decoded dispersion settings for <c>DA_DispersionState_Special_Railgun_01</c>.</summary>
public sealed record SpecialRailgun01DispersionSettings(
    double Crouching,
    double CrouchMoving,
    double Standing,
    double StandMoving,
    double Sprinting,
    double Uncontrollable,
    double Falling,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    double ZoomDispersionScale,
    double ZoomDuration,
    double DispersionPopMax);

/// <summary>Decoded recoil profile for <c>DA_RecoilProfile_Special_Railgun_01</c>.</summary>
public sealed record SpecialRailgun01RecoilProfile(
    double PitchProceduralMin,
    double PitchProceduralMax,
    double RecoverySpeed,
    double RecoveryDelay,
    double AdsGainMultiplier,
    double LerpSpeed,
    int SampleCount);

/// <summary>
/// Verified catalog of the final 14 cooked assets (19 exports) in <c>next-batch-items-firearms-25.json</c>
/// from <c>/Game/Pioneer/Items/Firearms/</c> (14 <c>complete</c>, 5 undecoded [4 outer <c>/Script/EmbarkUI.UIMetaDataAsset</c>, 1 <c>DA_ItemAnimationContainer_Special_Railgun_01</c>]; 0 remaining — completes 919/919).
/// Preserves exact verbatim asset names, verbatim <c>ACSENDED</c> spelling in upgrade localization keys, <c>Identifier.TagName</c>, <c>AssetId</c>, <c>QualityLevel</c>, and decoded dispersion/recoil/upgrade/redirector properties.
/// </summary>
public static class ItemsFirearmsBatch25Catalog
{
    /// <summary>All 19 exports across the 14 packages in batch 25.</summary>
    public static ImmutableArray<ItemsFirearmsBatch25Export> Exports { get; } =
    [
        new("DA_UIMetaData_Special_Railgun_01_Scoped", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_Scoped", "UIGameplayItemMetaDataItem_250", "ScriptImport:ebe6411796c0f47", "complete", null, null, 6, null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_RAILGUN_01", null, "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/T_UI_Icon_Special_Railgun_01_Scoped_T0.T_UI_Icon_Special_Railgun_01_Scoped_T0", -12, null, null),
        new("DA_UIMetaData_Special_Railgun_01_Scoped", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_Scoped", "DA_UIMetaData_Special_Railgun_01_Scoped", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_UIMetaData_Special_Railgun_01_Scoped_StraightBolt", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_Scoped_StraightBolt", "UIGameplayItemMetaDataItem_250", "ScriptImport:ebe6411796c0f47", "complete", null, null, 6, null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_RAILGUN_01", null, "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/T_UI_Icon_Special_Railgun_01_Scoped_T0.T_UI_Icon_Special_Railgun_01_Scoped_T0", -12, null, null),
        new("DA_UIMetaData_Special_Railgun_01_Scoped_StraightBolt", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_Scoped_StraightBolt", "DA_UIMetaData_Special_Railgun_01_Scoped_StraightBolt", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_UIMetaData_Special_Railgun_01_StraightBolt", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_StraightBolt", "UIGameplayItemMetaDataItem_250", "ScriptImport:ebe6411796c0f47", "complete", null, null, 6, null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_SPECIAL_RAILGUN_01", null, "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/T_UI_Icon_Special_Railgun_01_Ascended_T0.T_UI_Icon_Special_Railgun_01_Ascended_T0", -12, null, null),
        new("DA_UIMetaData_Special_Railgun_01_StraightBolt", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Permutations/DA_UIMetaData_Special_Railgun_01_StraightBolt", "DA_UIMetaData_Special_Railgun_01_StraightBolt", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Upgrade_Special_Railgun_01_Ascended", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Upgrades/DA_Upgrade_Special_Railgun_01_Ascended", "DA_Upgrade_Special_Railgun_01_Ascended", "ScriptImport:122287cbe193edf", "complete", null, null, null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null, "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", null, null, true),
        new("DA_Upgrade_Special_Railgun_01_BiggerMag", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Upgrades/DA_Upgrade_Special_Railgun_01_BiggerMag", "DA_Upgrade_Special_Railgun_01_BiggerMag", "ScriptImport:122287cbe193edf", "complete", null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreaseMag.T_UI_Icon_Upgrade_IncreaseMag", null, null, null),
        new("DA_Upgrade_Special_Railgun_01_Scoped", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Upgrades/DA_Upgrade_Special_Railgun_01_Scoped", "DA_Upgrade_Special_Railgun_01_Scoped", "ScriptImport:122287cbe193edf", "complete", null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_SCOPED", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_SCOPED", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ScopeVariant.T_UI_Icon_Upgrade_ScopeVariant", null, null, null),
        new("DA_Upgrade_Special_Railgun_01_StraightBolt", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Ascended/Upgrades/DA_Upgrade_Special_Railgun_01_StraightBolt", "DA_Upgrade_Special_Railgun_01_StraightBolt", "ScriptImport:122287cbe193edf", "complete", null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_STRAIGHTBOLT", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_STRAIGHTBOLT", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_StraightBolt.T_UI_Icon_Upgrade_StraightBolt", null, null, null),
        new("DA_DispersionState_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_DispersionState_Special_Railgun_01", "DA_DispersionState_Special_Railgun_01", "ScriptImport:31ab7a844ffde292", "complete", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_ItemAnimationContainer_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_ItemAnimationContainer_Special_Railgun_01", "DA_ItemAnimationContainer_Special_Railgun_01", "ScriptImport:1ba54361c5f646cc", "error: /Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_ItemAnimationContainer_Special_Railgun_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1779: Struct BWABlendSettings has no known layout", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Persistence_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_Persistence_Special_Railgun_01", "DA_Persistence_Special_Railgun_01", "ScriptImport:3a2e3362c240f94b", "complete", "Online.Item.Weapon.Firearm.Special.Railgun_01", 1191072273, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_RecoilProfile_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_RecoilProfile_Special_Railgun_01", "DA_RecoilProfile_Special_Railgun_01", "ScriptImport:394f717ae2f64067", "complete", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_UIMetaData_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_UIMetaData_Special_Railgun_01", "UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", "complete", null, null, 5, null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SPECIAL_RAILGUN_01_SHORT", null, "/Game/Pioneer/Items/Firearms/Special_Railgun_01/T_UI_Icon_Special_Railgun_01_T0.T_UI_Icon_Special_Railgun_01_T0", -14, null, null),
        new("DA_UIMetaData_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_UIMetaData_Special_Railgun_01", "UIGameplayItemMetaDataItem_250", "ScriptImport:ebe6411796c0f47", "complete", null, null, null, null, null, null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_SPECIAL_RAILGUN_01_SHORT", null, "/Game/Pioneer/Items/Firearms/Special_Railgun_01/T_UI_Icon_Special_Railgun_01_T3.T_UI_Icon_Special_Railgun_01_T3", -13, null, null),
        new("DA_UIMetaData_Special_Railgun_01", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/DA_UIMetaData_Special_Railgun_01", "DA_UIMetaData_Special_Railgun_01", "ScriptImport:2b79c39079edd6b7", "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null, null, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Persistence_Special_Railgun_01_T0", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Qualities/DA_Persistence_Special_Railgun_01_T0", "DA_Persistence_Special_Railgun_01_T0", "ScriptImport:3a2e3362c240f94b", "complete", "Online.Item.Weapon.Firearm.Special.Railgun_01.T0", -537173438, null, null, null, null, null, null, null, null, null, null, null),
        new("DA_Redirector_Special_Railgun_01_T0", "/Game/Pioneer/Items/Firearms/Special_Railgun_01/Qualities/DA_Redirector_Special_Railgun_01_T0", "DA_Redirector_Special_Railgun_01_T0", "ScriptImport:1267e90b57013a1", "complete", null, null, null, null, null, null, null, null, null, null, -9, -4, null),
    ];

    /// <summary>Decoded dispersion settings for <c>DA_DispersionState_Special_Railgun_01</c>.</summary>
    public static SpecialRailgun01DispersionSettings Railgun01Dispersion { get; } =
        new(1.5, 1.5, 1.5, 1.5, 1.5, 1.5, 1.5, 0, 0.5, 0.2, 0.800000011920929, 0, 1.25, 0);

    /// <summary>Decoded recoil profile for <c>DA_RecoilProfile_Special_Railgun_01</c>.</summary>
    public static SpecialRailgun01RecoilProfile Railgun01Recoil { get; } =
        new(-0.10000000149011612, 1, 1, 0.5, 0.8, 0.25, 5);
}
