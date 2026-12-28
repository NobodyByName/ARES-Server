namespace Ares.Structs.Game.Inventory;

public sealed record FirearmsBatch2LocalizationText(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

public sealed record FirearmsBatch2SoftObjectPath(
    string? PackageName,
    string? AssetName,
    string? SubPath,
    string? Path);

public sealed record FirearmsBatch2Quat(double X, double Y, double Z, double W);

public sealed record FirearmsBatch2Vector3(double X, double Y, double Z);

public sealed record FirearmsBatch2Transform(
    FirearmsBatch2Quat? Rotation,
    FirearmsBatch2Vector3? Translation,
    FirearmsBatch2Vector3? Scale3D);

public sealed record FirearmsBatch2ItemTrait(
    int? DisplayType,
    FirearmsBatch2LocalizationText? HeaderText,
    FirearmsBatch2LocalizationText? DescriptionText,
    double? ModifierValue);

public sealed record FirearmsBatch2ItemEffect(
    bool? UseStaticTitle,
    FirearmsBatch2LocalizationText? StaticTitle,
    FirearmsBatch2LocalizationText? TextFormat,
    double? ModifierValue,
    bool? AlwaysShowSign,
    int? EffectType);

public sealed record FirearmsBatch2ExportMetadata(
    int Index,
    string Name,
    string ExportPath,
    string Class,
    int SerialSize,
    string SchemaStatus);

public sealed record FirearmsBatch2PackageEntry(
    string PackagePath,
    bool Found,
    IReadOnlyList<FirearmsBatch2ExportMetadata> Exports);

public sealed record FirearmsBatch2PersistenceEntry(
    string PackagePath,
    string ExportName,
    string IdentifierTag,
    int AssetId);

public sealed record FirearmsBatch2RedirectorEntry(
    string PackagePath,
    string ExportName,
    int? PersistenceDataAssetRef,
    int? ActualItemRef,
    int? QualityLevel);

public sealed record FirearmsBatch2UiMetaDataItem(
    int? PersistenceDataAssetRef,
    FirearmsBatch2LocalizationText? ItemName,
    FirearmsBatch2LocalizationText? Description,
    int? QualityLevel,
    int? UpgradeLevel,
    IReadOnlyList<string> DisplayTags,
    FirearmsBatch2SoftObjectPath? TinyIcon,
    FirearmsBatch2SoftObjectPath? Icon,
    FirearmsBatch2SoftObjectPath? BigIcon,
    FirearmsBatch2Transform? ItemCaptureCameraTransformSmall,
    FirearmsBatch2Transform? ItemCaptureCameraTransformBig,
    FirearmsBatch2Transform? ItemCaptureActorTransformSmall,
    FirearmsBatch2Transform? ItemCaptureActorTransformBig,
    IReadOnlyList<FirearmsBatch2ItemTrait> Traits,
    IReadOnlyList<FirearmsBatch2ItemEffect> ItemEffectData);

public sealed record FirearmsBatch2UiMetaDataEntry(
    string PackagePath,
    string OuterExportName,
    string OuterSchemaStatus,
    object? OuterProperties,
    FirearmsBatch2UiMetaDataItem InnerItem);

public sealed record FirearmsBatch2UpgradeEntry(
    string PackagePath,
    string ExportName,
    int? WeaponModRef,
    IReadOnlyList<FirearmsBatch2SoftObjectPath> Children,
    IReadOnlyList<IReadOnlyList<FirearmsBatch2SoftObjectPath>> IncompatibleNodeGroups,
    FirearmsBatch2LocalizationText? DisplayName,
    FirearmsBatch2LocalizationText? Description,
    FirearmsBatch2SoftObjectPath? Icon,
    bool? IsAscensionNode,
    IReadOnlyList<FirearmsBatch2ItemEffect> ItemEffectData);

public sealed record FirearmsBatch2VisualsEntry(
    string PackagePath,
    string ExportName,
    int? WeaponAnimationsRef);

public sealed record FirearmsBatch2WeaponAnimationsModEntry(
    string PackagePath,
    string ExportName,
    IReadOnlyList<int?> FireRefs,
    bool? UseCustomAdsFire,
    IReadOnlyList<int?> AdsFireRefs);

public sealed record FirearmsBatch2CurveKey(
    double Time,
    double Value,
    string? Interpolation,
    double? ArriveTangent,
    double? LeaveTangent);

public sealed record FirearmsBatch2StanceDispersion(
    double? Dispersion,
    int? ModifierMode,
    double? ZoomRecoveryMultiplier,
    bool? OverrideZoomDispersion,
    double? ZoomDispersionScale,
    double? ZoomDuration,
    double? ZoomFireDispersionMultiplier);

public sealed record FirearmsBatch2DispersionStateEntry(
    string PackagePath,
    string ExportName,
    FirearmsBatch2StanceDispersion? Crouching,
    FirearmsBatch2StanceDispersion? CrouchMoving,
    FirearmsBatch2StanceDispersion? Standing,
    FirearmsBatch2StanceDispersion? StandMoving,
    FirearmsBatch2StanceDispersion? Sprinting,
    FirearmsBatch2StanceDispersion? Uncontrollable,
    FirearmsBatch2StanceDispersion? Falling,
    IReadOnlyList<FirearmsBatch2CurveKey> FireDispersionGainPatternKeys,
    int? SampleCount,
    double? FireDispersionMax,
    double? MaxDispersion,
    double? MinDispersion,
    double? RecoverySpeed,
    bool? LinearRecovery,
    double? ZoomDispersionScale,
    double? ZoomDuration,
    double? ZoomRecoveryMultiplier,
    double? VelocityDispersionMax,
    double? VelocityDispersion,
    double? VelocityDispersionRecovery,
    double? DispersionPopMax,
    double? PopRecoverySpeed);

public sealed record FirearmsBatch2ItemSkinSlotEntry(
    string PackagePath,
    string ExportName,
    int? PersistenceDataAssetRef,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability);

public sealed record FirearmsBatch2AnimationContainerEntry(
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    object? Properties);

public static class ItemsFirearmsBatch2Catalog
{
    public static IReadOnlyList<FirearmsBatch2PackageEntry> Packages { get; } =
    [
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T0",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Burst_01_T0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T0.DA_Persistence_AssaultRifle_Burst_01_T0", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T1",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Burst_01_T1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T1.DA_Persistence_AssaultRifle_Burst_01_T1", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T2",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Burst_01_T2", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T2.DA_Persistence_AssaultRifle_Burst_01_T2", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T3",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Burst_01_T3", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T3.DA_Persistence_AssaultRifle_Burst_01_T3", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T0",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Redirector_AssaultRifle_Burst_01_T0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T0.DA_Redirector_AssaultRifle_Burst_01_T0", "ScriptImport:1267e90b57013a1", 14, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T1",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Redirector_AssaultRifle_Burst_01_T1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T1.DA_Redirector_AssaultRifle_Burst_01_T1", "ScriptImport:1267e90b57013a1", 18, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T2",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Redirector_AssaultRifle_Burst_01_T2", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T2.DA_Redirector_AssaultRifle_Burst_01_T2", "ScriptImport:1267e90b57013a1", 18, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T3",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Redirector_AssaultRifle_Burst_01_T3", "/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T3.DA_Redirector_AssaultRifle_Burst_01_T3", "ScriptImport:1267e90b57013a1", 18, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_Visuals_AssaultRifle_Heavy_01_SingleFire",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Visuals_AssaultRifle_Heavy_01_SingleFire", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_Visuals_AssaultRifle_Heavy_01_SingleFire.DA_Visuals_AssaultRifle_Heavy_01_SingleFire", "ScriptImport:2dfa4497a2f44c5b", 10, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire.DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire", "ScriptImport:206374d18944446", 27, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_Persistence_AssaultRifle_Heavy_01_Ascended",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Heavy_01_Ascended", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_Persistence_AssaultRifle_Heavy_01_Ascended.DA_Persistence_AssaultRifle_Heavy_01_Ascended", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_UIMetaData_AssaultRifle_Heavy_01_Ascended",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "UIGameplayItemMetaDataItem_0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_UIMetaData_AssaultRifle_Heavy_01_Ascended.DA_UIMetaData_AssaultRifle_Heavy_01_Ascended:UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", 871, "complete"),
            new FirearmsBatch2ExportMetadata(1, "DA_UIMetaData_AssaultRifle_Heavy_01_Ascended", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_UIMetaData_AssaultRifle_Heavy_01_Ascended.DA_UIMetaData_AssaultRifle_Heavy_01_Ascended", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_BiggerMag",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Heavy_01_BiggerMag", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_BiggerMag.DA_Persistence_AssaultRifle_Heavy_01_BiggerMag", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto.DA_Persistence_AssaultRifle_Heavy_01_SemiAuto", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds.DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "UIGameplayItemMetaDataItem_0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag.DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag:UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", 871, "complete"),
            new FirearmsBatch2ExportMetadata(1, "DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag.DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "UIGameplayItemMetaDataItem_0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto.DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto:UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", 870, "complete"),
            new FirearmsBatch2ExportMetadata(1, "DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto.DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "UIGameplayItemMetaDataItem_0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds.DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds:UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", 874, "complete"),
            new FirearmsBatch2ExportMetadata(1, "DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds.DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_Ascended",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Upgrade_AssaultRifle_Heavy_01_Ascended", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_Ascended.DA_Upgrade_AssaultRifle_Heavy_01_Ascended", "ScriptImport:122287cbe193edf", 251, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag.DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", "ScriptImport:122287cbe193edf", 226, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto.DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", "ScriptImport:122287cbe193edf", 418, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_XRounds",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_Upgrade_AssaultRifle_Heavy_01_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_XRounds.DA_Upgrade_AssaultRifle_Heavy_01_XRounds", "ScriptImport:122287cbe193edf", 639, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_DispersionState_AssaultRifle_Heavy_01",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_DispersionState_AssaultRifle_Heavy_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_DispersionState_AssaultRifle_Heavy_01.DA_DispersionState_AssaultRifle_Heavy_01", "ScriptImport:31ab7a844ffde292", 463, "complete")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemAnimationContainer_AssaultRifle_Heavy_01",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_ItemAnimationContainer_AssaultRifle_Heavy_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemAnimationContainer_AssaultRifle_Heavy_01.DA_ItemAnimationContainer_AssaultRifle_Heavy_01", "ScriptImport:1ba54361c5f646cc", 4544, "error: /Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemAnimationContainer_AssaultRifle_Heavy_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1933: Struct BWABlendSettings has no known layout")
            ]),
        new FirearmsBatch2PackageEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemSkinSlot_AssaultRifleHeavy01",
            true,
            [
            new FirearmsBatch2ExportMetadata(0, "DA_ItemSkinSlot_AssaultRifleHeavy01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemSkinSlot_AssaultRifleHeavy01.DA_ItemSkinSlot_AssaultRifleHeavy01", "ScriptImport:222f97ad8459bbca", 43, "complete")
            ]),
    ];

    public static IReadOnlyList<FirearmsBatch2PersistenceEntry> PersistenceEntries { get; } =
    [
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T0", "DA_Persistence_AssaultRifle_Burst_01_T0", "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T0", -1174500500),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T1", "DA_Persistence_AssaultRifle_Burst_01_T1", "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T1", -1010165368),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T2", "DA_Persistence_AssaultRifle_Burst_01_T2", "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T2", -868064320),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Persistence_AssaultRifle_Burst_01_T3", "DA_Persistence_AssaultRifle_Burst_01_T3", "Online.Item.Weapon.Firearm.AssaultRifle.Burst_01.T3", 1657712312),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_Persistence_AssaultRifle_Heavy_01_Ascended", "DA_Persistence_AssaultRifle_Heavy_01_Ascended", "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended", 1543921826),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_BiggerMag", "DA_Persistence_AssaultRifle_Heavy_01_BiggerMag", "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.BiggerMag", 1690849950),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto", "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto", "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.SemiAuto", 1298944170),
        new FirearmsBatch2PersistenceEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds", "DA_Persistence_AssaultRifle_Heavy_01_SemiAuto_XRounds", "Online.Item.Weapon.Firearm.AssaultRifle.Heavy_01.Ascended.SemiAuto_XRounds", 1979977597),
    ];

    public static IReadOnlyList<FirearmsBatch2RedirectorEntry> RedirectorEntries { get; } =
    [
        new FirearmsBatch2RedirectorEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T0", "DA_Redirector_AssaultRifle_Burst_01_T0", null, null, null),
        new FirearmsBatch2RedirectorEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T1", "DA_Redirector_AssaultRifle_Burst_01_T1", null, null, 1),
        new FirearmsBatch2RedirectorEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T2", "DA_Redirector_AssaultRifle_Burst_01_T2", null, null, 2),
        new FirearmsBatch2RedirectorEntry("/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Qualities/DA_Redirector_AssaultRifle_Burst_01_T3", "DA_Redirector_AssaultRifle_Burst_01_T3", null, null, 3),
    ];

    public static IReadOnlyList<FirearmsBatch2UiMetaDataEntry> UiMetaDataEntries { get; } =
    [
        new FirearmsBatch2UiMetaDataEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/DA_UIMetaData_AssaultRifle_Heavy_01_Ascended",
            "DA_UIMetaData_AssaultRifle_Heavy_01_Ascended",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            new FirearmsBatch2UiMetaDataItem(
                null,
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                6,
                5,
                ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy", "T_UI_Ammo_Heavy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3"),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.32121767698277853, 0.29784380259639964, -0.65918313577296139, 0.611216710145616), new FirearmsBatch2Vector3(0.28832055206309981, 141.87807592587745, 212.38813104677843), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch2Vector3(-33.898883725322236, 95.278718939958765, 136.03893506468805), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(-0.40379347979141961, 0.18813342504994163, -0.89516453086592618, -0.015398140683233544), new FirearmsBatch2Vector3(8.6964057154594343, -1.2284952007539689, -7.2877541677854367), new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.14746110375309324, -0.28404828278762367, 0.93364618381193043, 0.16086205077252042), null, new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                [new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_STRONG", null), 0)],
                [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 15, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 33.3, false, 0)])),
        new FirearmsBatch2UiMetaDataEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag",
            "DA_UIMetaData_AssaultRifle_Heavy_01_BiggerMag",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            new FirearmsBatch2UiMetaDataItem(
                null,
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                6,
                5,
                ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy", "T_UI_Ammo_Heavy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3"),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.32121767698277853, 0.29784380259639964, -0.65918313577296139, 0.611216710145616), new FirearmsBatch2Vector3(0.28832055206309981, 141.87807592587745, 212.38813104677843), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch2Vector3(-33.898883725322236, 95.278718939958765, 136.03893506468805), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(-0.40379347979141961, 0.18813342504994163, -0.89516453086592618, -0.015398140683233544), new FirearmsBatch2Vector3(8.6964057154594343, -1.2284952007539689, -7.2877541677854367), new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.14746110375309324, -0.28404828278762367, 0.93364618381193043, 0.16086205077252042), null, new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                [new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_STRONG", null), 0)],
                [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 15, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 33.3, false, 0)])),
        new FirearmsBatch2UiMetaDataEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto",
            "DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            new FirearmsBatch2UiMetaDataItem(
                null,
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                6,
                5,
                ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy", "T_UI_Ammo_Heavy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3"),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.32121767698277853, 0.29784380259639964, -0.65918313577296139, 0.611216710145616), new FirearmsBatch2Vector3(0.28832055206309981, 141.87807592587745, 212.38813104677843), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch2Vector3(-33.898883725322236, 95.278718939958765, 136.03893506468805), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(-0.40379347979141961, 0.18813342504994163, -0.89516453086592618, -0.015398140683233544), new FirearmsBatch2Vector3(8.6964057154594343, -1.2284952007539689, -7.2877541677854367), new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.14746110375309324, -0.28404828278762367, 0.93364618381193043, 0.16086205077252042), null, new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                [new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_STRONG", null), 0)],
                [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 15, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 33.3, false, 0)])),
        new FirearmsBatch2UiMetaDataEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            "DA_UIMetaData_AssaultRifle_Heavy_01_SemiAuto_XRounds",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            new FirearmsBatch2UiMetaDataItem(
                null,
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_HEAVY_01", null),
                6,
                5,
                ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy", "T_UI_Ammo_Heavy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_T3"),
                new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", "T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3.T_UI_Icon_AssaultRifle_Heavy_01_Ascended_BigIcon_T3"),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.32121767698277853, 0.29784380259639964, -0.65918313577296139, 0.611216710145616), new FirearmsBatch2Vector3(0.28832055206309981, 141.87807592587745, 212.38813104677843), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch2Vector3(-33.898883725322236, 95.278718939958765, 136.03893506468805), null),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(-0.40379347979141961, 0.18813342504994163, -0.89516453086592618, -0.015398140683233544), new FirearmsBatch2Vector3(8.6964057154594343, -1.2284952007539689, -7.2877541677854367), new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                new FirearmsBatch2Transform(new FirearmsBatch2Quat(0.14746110375309324, -0.28404828278762367, 0.93364618381193043, 0.16086205077252042), null, new FirearmsBatch2Vector3(1.2, -1.2, 1.2)),
                [new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new FirearmsBatch2ItemTrait(0, new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYSTRONG", null), 0)],
                [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 15, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 33.3, false, 0)])),
    ];

    public static IReadOnlyList<FirearmsBatch2UpgradeEntry> UpgradeEntries { get; } =
    [
        new FirearmsBatch2UpgradeEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_Ascended",
            "DA_Upgrade_AssaultRifle_Heavy_01_Ascended",
            null,
            [new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", "DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag.DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag"), new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", "DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto.DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto")],
            [[new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", "DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag.DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag"), new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", "DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto.DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto")]],
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null),
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null),
            new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified", "T_UI_Icon_Upgrade_Amplified", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified"),
            true,
            []),
        new FirearmsBatch2UpgradeEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag",
            "DA_Upgrade_AssaultRifle_Heavy_01_BiggerMag",
            null,
            [],
            [],
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_BIGGERMAG", null),
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_BIGGERMAG", null),
            new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreaseMag", "T_UI_Icon_Upgrade_IncreaseMag", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreaseMag.T_UI_Icon_Upgrade_IncreaseMag"),
            null,
            [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null), 15, false, 0)]),
        new FirearmsBatch2UpgradeEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto",
            "DA_Upgrade_AssaultRifle_Heavy_01_SemiAuto",
            null,
            [new FirearmsBatch2SoftObjectPath("/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_XRounds", "DA_Upgrade_AssaultRifle_Heavy_01_XRounds", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_XRounds.DA_Upgrade_AssaultRifle_Heavy_01_XRounds")],
            [],
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_SEMIAUTO", null),
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_SEMIAUTO", null),
            new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SemiAuto", "T_UI_Icon_Upgrade_SemiAuto", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SemiAuto.T_UI_Icon_Upgrade_SemiAuto"),
            null,
            [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_POSITIVE", null), 3, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null), 20, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_NEGATIVE", null), 20, false, 1)]),
        new FirearmsBatch2UpgradeEntry(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Heavy_01_XRounds",
            "DA_Upgrade_AssaultRifle_Heavy_01_XRounds",
            null,
            [],
            [],
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_XROUNDS", null),
            new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_XROUNDS", null),
            new FirearmsBatch2SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ExplosiveRounds", "T_UI_Icon_Upgrade_ExplosiveRounds", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ExplosiveRounds.T_UI_Icon_Upgrade_ExplosiveRounds"),
            null,
            [new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_POSITIVE", null), 3, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ARCARMORDAMAGE_POSITIVE", null), 25, false, 0), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null), 20, false, 1), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null), 20, false, 1), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_NEGATIVE", null), 30, false, 1), new FirearmsBatch2ItemEffect(false, new FirearmsBatch2LocalizationText("None", null, null, null), new FirearmsBatch2LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_NEGATIVE", null), 4, false, 1)]),
    ];

    public static FirearmsBatch2VisualsEntry VisualsEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_Visuals_AssaultRifle_Heavy_01_SingleFire",
        "DA_Visuals_AssaultRifle_Heavy_01_SingleFire",
        null);

    public static FirearmsBatch2WeaponAnimationsModEntry WeaponAnimationsModEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Ascended/Animations/DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire",
        "DA_WeaponAnimations_Mod_AssaultRifle_Heavy_01_SingleFire",
        [null],
        true,
        [null]);

    public static FirearmsBatch2DispersionStateEntry DispersionStateEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_DispersionState_AssaultRifle_Heavy_01",
        "DA_DispersionState_AssaultRifle_Heavy_01",
        new FirearmsBatch2StanceDispersion(1.4, 2, 0.75, true, 0.1, 2.2, 0.65),
        new FirearmsBatch2StanceDispersion(1.4, 2, 0.75, true, 0.1, 2.2, 0.65),
        new FirearmsBatch2StanceDispersion(1.9, 2, 0.85, true, 0.1, 2.2, 0.75),
        new FirearmsBatch2StanceDispersion(1.9, 2, 0.85, true, 0.1, 2.2, 0.75),
        new FirearmsBatch2StanceDispersion(3, 2, 0.85, null, null, null, null),
        new FirearmsBatch2StanceDispersion(3, 2, 0.85, null, null, null, null),
        new FirearmsBatch2StanceDispersion(3, null, null, null, null, null, null),
        [new FirearmsBatch2CurveKey(0, 0.025, "Linear", 0, 0), new FirearmsBatch2CurveKey(3, 0.025, "Cubic", 0.045833334, 0.045833334), new FirearmsBatch2CurveKey(6, 0.3, "Cubic", 0, 0), new FirearmsBatch2CurveKey(20, 0.3, "Linear", 0, 0)],
        20,
        2,
        6,
        0.05,
        2.5,
        true,
        0.4,
        2.2,
        0.85,
        3.25,
        2.75,
        5.75,
        0.3,
        0.05);

    public static FirearmsBatch2ItemSkinSlotEntry ItemSkinSlotEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemSkinSlot_AssaultRifleHeavy01",
        "DA_ItemSkinSlot_AssaultRifleHeavy01",
        null,
        ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRifleHeavy01", "Online.Release.2.0"],
        2);

    public static FirearmsBatch2AnimationContainerEntry AnimationContainerEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemAnimationContainer_AssaultRifle_Heavy_01",
        "DA_ItemAnimationContainer_AssaultRifle_Heavy_01",
        4544,
        "error: /Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/DA_ItemAnimationContainer_AssaultRifle_Heavy_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1933: Struct BWABlendSettings has no known layout",
        null);
}
