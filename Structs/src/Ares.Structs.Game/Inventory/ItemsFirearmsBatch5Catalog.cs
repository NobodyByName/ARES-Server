namespace Ares.Structs.Game.Inventory;

public sealed record FirearmsBatch5LocalizationText(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

public sealed record FirearmsBatch5SoftObjectPath(
    string? PackageName,
    string? AssetName,
    string? SubPath,
    string? Path);

public sealed record FirearmsBatch5Quat(double X, double Y, double Z, double W);

public sealed record FirearmsBatch5Vector3(double X, double Y, double Z);

public sealed record FirearmsBatch5Transform(
    FirearmsBatch5Quat? Rotation,
    FirearmsBatch5Vector3? Translation,
    FirearmsBatch5Vector3? Scale3D);

public sealed record FirearmsBatch5ItemTrait(
    int? DisplayType,
    FirearmsBatch5LocalizationText? HeaderText,
    FirearmsBatch5LocalizationText? DescriptionText,
    double? ModifierValue);

public sealed record FirearmsBatch5ItemEffect(
    bool? UseStaticTitle,
    FirearmsBatch5LocalizationText? StaticTitle,
    FirearmsBatch5LocalizationText? TextFormat,
    double? ModifierValue,
    bool? AlwaysShowSign,
    int? EffectType);

public sealed record FirearmsBatch5ExportMetadata(
    int Index,
    string Name,
    string ExportPath,
    string Class,
    int SerialSize,
    string SchemaStatus);

public sealed record FirearmsBatch5PackageEntry(
    string PackagePath,
    bool Found,
    IReadOnlyList<FirearmsBatch5ExportMetadata> Exports);

public sealed record FirearmsBatch5PersistenceEntry(
    string PackagePath,
    string ExportName,
    string IdentifierTag,
    int AssetId);

public sealed record FirearmsBatch5UiMetaDataItem(
    string ExportName,
    int? PersistenceDataAssetRef,
    FirearmsBatch5LocalizationText? ItemName,
    FirearmsBatch5LocalizationText? Description,
    int? QualityLevel,
    int? UpgradeLevel,
    IReadOnlyList<string> DisplayTags,
    FirearmsBatch5SoftObjectPath? TinyIcon,
    FirearmsBatch5SoftObjectPath? Icon,
    FirearmsBatch5SoftObjectPath? BigIcon,
    FirearmsBatch5Transform? ItemCaptureCameraTransformSmall,
    FirearmsBatch5Transform? ItemCaptureCameraTransformBig,
    FirearmsBatch5Transform? ItemCaptureActorTransformSmall,
    FirearmsBatch5Transform? ItemCaptureActorTransformBig,
    IReadOnlyList<FirearmsBatch5ItemTrait> Traits,
    IReadOnlyList<FirearmsBatch5ItemEffect> ItemEffectData);

public sealed record FirearmsBatch5UiMetaDataEntry(
    string PackagePath,
    string OuterExportName,
    string OuterSchemaStatus,
    object? OuterProperties,
    IReadOnlyList<FirearmsBatch5UiMetaDataItem> InnerItems);

public sealed record FirearmsBatch5UiStatsMetaDataEntry(
    string PackagePath,
    string OuterExportName,
    string OuterSchemaStatus,
    object? OuterProperties,
    string InnerExportName,
    int? PersistenceDataAssetRef);

public sealed record FirearmsBatch5UpgradeEntry(
    string PackagePath,
    string ExportName,
    int? WeaponModRef,
    IReadOnlyList<FirearmsBatch5SoftObjectPath> Children,
    IReadOnlyList<IReadOnlyList<FirearmsBatch5SoftObjectPath>> IncompatibleNodeGroups,
    FirearmsBatch5LocalizationText? DisplayName,
    FirearmsBatch5LocalizationText? Description,
    FirearmsBatch5SoftObjectPath? Icon,
    bool? IsAscensionNode,
    IReadOnlyList<FirearmsBatch5ItemEffect> ItemEffectData);

public sealed record FirearmsBatch5CurveKey(
    double Time,
    double Value,
    string? Interpolation,
    double? ArriveTangent,
    double? LeaveTangent);

public sealed record FirearmsBatch5StanceDispersion(
    double? Dispersion,
    int? ModifierMode,
    double? RecoverySpeed,
    double? ZoomRecoveryMultiplier,
    bool? OverrideZoomDispersion,
    double? ZoomDispersionScale,
    double? ZoomDuration,
    double? ZoomFireDispersionMultiplier);

public sealed record FirearmsBatch5DispersionStateEntry(
    string PackagePath,
    string ExportName,
    FirearmsBatch5StanceDispersion? Crouching,
    FirearmsBatch5StanceDispersion? CrouchMoving,
    FirearmsBatch5StanceDispersion? Standing,
    FirearmsBatch5StanceDispersion? StandMoving,
    FirearmsBatch5StanceDispersion? Sprinting,
    FirearmsBatch5StanceDispersion? Uncontrollable,
    FirearmsBatch5StanceDispersion? Falling,
    IReadOnlyList<FirearmsBatch5CurveKey> FireDispersionGainPatternKeys,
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

public sealed record FirearmsBatch5RecoilProfileEntry(
    string PackagePath,
    string ExportName,
    IReadOnlyList<FirearmsBatch5CurveKey> RecoilCurveYawKeys,
    IReadOnlyList<double> YawProceduralRange,
    IReadOnlyList<FirearmsBatch5CurveKey> RecoilCurvePitchKeys,
    IReadOnlyList<double> PitchProceduralRange,
    double? RecoverySpeed,
    double? AdsGainMultiplier,
    double? LerpSpeed,
    int? SampleCount);

public sealed record FirearmsBatch5WeaponReloadAnimations(
    int? BaseReloadAnimSequenceRef,
    double? BlendOutPoint,
    double? ReloadActionTriggerTime,
    IReadOnlyList<double> PreferredSpeedScaleRange,
    IReadOnlyList<int?> ReloadActionRefs);

public sealed record FirearmsBatch5WeaponAnimationsEntry(
    string PackagePath,
    string ExportName,
    int? GunUpPoseRef,
    int? LeftHandWeaponGripRef,
    int? RightHandWeaponGripRef,
    int? WeaponGripGunDownRef,
    int? WeaponGripGunDownBlendMaskRef,
    int? GunDownToAdsRef,
    int? AdsToGunUpRef,
    int? GunDownToRestPoseRef,
    int? RestPoseToGunDownRef,
    FirearmsBatch5WeaponReloadAnimations Reload,
    IReadOnlyList<int?> SpawnInRefs,
    IReadOnlyList<int?> FireRefs,
    IReadOnlyList<int?> AdsFireRefs,
    int? FireEndAnimSequenceRef,
    int? AdsFireEndAnimSequenceRef,
    int? HitWallRef);

public sealed record FirearmsBatch5ItemSkinSlotEntry(
    string PackagePath,
    string ExportName,
    int? PersistenceDataAssetRef,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability);

public sealed record FirearmsBatch5AnimationContainerEntry(
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    object? Properties);

public static class ItemsFirearmsBatch5Catalog
{
    public static IReadOnlyList<FirearmsBatch5PackageEntry> Packages { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield.DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto.DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto.DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_XRounds",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_XRounds.DA_Persistence_AssaultRifle_Pneumatic_01_XRounds", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield",
            true,
            [
            new(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield.DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 859, "complete"),
            new(1, "DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield.DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            true,
            [
            new(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto.DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 860, "complete"),
            new(1, "DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto.DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto",
            true,
            [
            new(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto.DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 860, "complete"),
            new(1, "DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto.DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds",
            true,
            [
            new(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds.DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 859, "complete"),
            new(1, "DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds.DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield",
            true,
            [
            new(0, "DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield.DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", "ScriptImport:122287cbe193edf", 313, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended",
            true,
            [
            new(0, "DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended.DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended", "ScriptImport:122287cbe193edf", 317, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto",
            true,
            [
            new(0, "DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto.DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", "ScriptImport:122287cbe193edf", 573, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds",
            true,
            [
            new(0, "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds.DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", "ScriptImport:122287cbe193edf", 736, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_DispersionState_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "DA_DispersionState_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_DispersionState_AssaultRifle_Pneumatic_01.DA_DispersionState_AssaultRifle_Pneumatic_01", "ScriptImport:31ab7a844ffde292", 479, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01.DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01", "ScriptImport:1ba54361c5f646cc", 4150, "error: /Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1864: Struct BWABlendSettings has no known layout")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemSkinSlot_AssaultRiflePneumatic01",
            true,
            [
            new(0, "DA_ItemSkinSlot_AssaultRiflePneumatic01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemSkinSlot_AssaultRiflePneumatic01.DA_ItemSkinSlot_AssaultRiflePneumatic01", "ScriptImport:222f97ad8459bbca", 43, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_AssaultRifle_Pneumatic_01.DA_Persistence_AssaultRifle_Pneumatic_01", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01",
            true,
            [
            new(0, "DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01.DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_RecoilProfile_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "DA_RecoilProfile_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_RecoilProfile_AssaultRifle_Pneumatic_01.DA_RecoilProfile_AssaultRifle_Pneumatic_01", "ScriptImport:394f717ae2f64067", 358, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 446, "complete"),
            new(1, "UIGameplayItemMetaDataItem_36", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01:UIGameplayItemMetaDataItem_36", "ScriptImport:ebe6411796c0f47", 683, "complete"),
            new(2, "UIGameplayItemMetaDataItem_43", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01:UIGameplayItemMetaDataItem_43", "ScriptImport:ebe6411796c0f47", 847, "complete"),
            new(3, "UIGameplayItemMetaDataItem_50", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01:UIGameplayItemMetaDataItem_50", "ScriptImport:ebe6411796c0f47", 847, "complete"),
            new(4, "UIGameplayItemMetaDataItem_57", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01:UIGameplayItemMetaDataItem_57", "ScriptImport:ebe6411796c0f47", 847, "complete"),
            new(5, "DA_UIMetaData_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01.DA_UIMetaData_AssaultRifle_Pneumatic_01", "ScriptImport:2b79c39079edd6b7", 30, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats",
            true,
            [
            new(0, "DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats.DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
            new(1, "UIStatsMetaDataItem_0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats.DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats:UIStatsMetaDataItem_0", "ScriptImport:2a13919f2d283d0d", 10, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_WeaponAnimations_AssaultRifle_Pneumatic_01",
            true,
            [
            new(0, "DA_WeaponAnimations_AssaultRifle_Pneumatic_01", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_WeaponAnimations_AssaultRifle_Pneumatic_01.DA_WeaponAnimations_AssaultRifle_Pneumatic_01", "ScriptImport:206374d18944446", 198, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T0",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_T0", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T0.DA_Persistence_AssaultRifle_Pneumatic_01_T0", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T1",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_T1", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T1.DA_Persistence_AssaultRifle_Pneumatic_01_T1", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T2",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_T2", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T2.DA_Persistence_AssaultRifle_Pneumatic_01_T2", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T3",
            true,
            [
            new(0, "DA_Persistence_AssaultRifle_Pneumatic_01_T3", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T3.DA_Persistence_AssaultRifle_Pneumatic_01_T3", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
    ];

    public static IReadOnlyList<FirearmsBatch5PersistenceEntry> PersistenceEntries { get; } =
    [
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield", "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.AntiShield", 1427950994),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "DA_Persistence_AssaultRifle_Pneumatic_01_AntiShield_FullAuto", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.AntiShield_FullAuto", -1554462158),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto", "DA_Persistence_AssaultRifle_Pneumatic_01_FullAuto", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.FullAuto", 650412891),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_Persistence_AssaultRifle_Pneumatic_01_XRounds", "DA_Persistence_AssaultRifle_Pneumatic_01_XRounds", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.Ascended.XRounds", 1276485143),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_AssaultRifle_Pneumatic_01", "DA_Persistence_AssaultRifle_Pneumatic_01", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01", 287628378),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01", "DA_Persistence_ItemSkinSlot_AssaultRiflePneumatic01", "Online.Item.ItemSkinSlot.AssaultRiflePneumatic01", -306187180),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T0", "DA_Persistence_AssaultRifle_Pneumatic_01_T0", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T0", 209734646),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T1", "DA_Persistence_AssaultRifle_Pneumatic_01_T1", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T1", -624801890),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T2", "DA_Persistence_AssaultRifle_Pneumatic_01_T2", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T2", -1374119783),
        new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Qualities/DA_Persistence_AssaultRifle_Pneumatic_01_T3", "DA_Persistence_AssaultRifle_Pneumatic_01_T3", "Online.Item.Weapon.Firearm.AssaultRifle.Pneumatic_01.T3", 1349673826),
    ];

    public static IReadOnlyList<FirearmsBatch5UiMetaDataEntry> UiMetaDataEntries { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield",
            "DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 75, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 40, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            "DA_UIMetaData_AssaultRifle_Pneumatic_01_AntiShield_FullAuto",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 75, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 40, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto",
            "DA_UIMetaData_AssaultRifle_Pneumatic_01_FullAuto",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 75, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 40, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Permutations/DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds",
            "DA_UIMetaData_AssaultRifle_Pneumatic_01_XRounds",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_ASSAULTRIFLE_PNEUMATIC_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_T0"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Ascended_Big_A_T0"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 75, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 40, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01",
            "DA_UIMetaData_AssaultRifle_Pneumatic_01",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_ASSAULTRIFLE_PNEUMATIC_01_SHORT", null),
                    null,
                    null,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T3", "T_UI_Icon_AssaultRifle_Pneumatic_01_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T3.T_UI_Icon_AssaultRifle_Pneumatic_01_T3"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3", "T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3.T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [],
                    []),
                new(
                    "UIGameplayItemMetaDataItem_36",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_ASSAULTRIFLE_PNEUMATIC_01_SHORT", null),
                    1,
                    1,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_T0"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T0", "T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T0.T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T0"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    []),
                new(
                    "UIGameplayItemMetaDataItem_43",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_ASSAULTRIFLE_PNEUMATIC_01_SHORT", null),
                    1,
                    2,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T1", "T_UI_Icon_AssaultRifle_Pneumatic_01_T1", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T1.T_UI_Icon_AssaultRifle_Pneumatic_01_T1"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T1", "T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T1", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T1.T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T1"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 25, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 13, false, 0)]),
                new(
                    "UIGameplayItemMetaDataItem_50",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_ASSAULTRIFLE_PNEUMATIC_01_SHORT", null),
                    1,
                    3,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T2", "T_UI_Icon_AssaultRifle_Pneumatic_01_T2", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T2.T_UI_Icon_AssaultRifle_Pneumatic_01_T2"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T2", "T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T2", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T2.T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T2"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 50, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 26, false, 0)]),
                new(
                    "UIGameplayItemMetaDataItem_57",
                    null,
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_ASSAULTRIFLE_PNEUMATIC_01", null),
                    new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_ASSAULTRIFLE_PNEUMATIC_01_SHORT", null),
                    1,
                    4,
                    ["UI.ItemClassification.Category.Firearm.AssaultRifle"],
                    new("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light", "T_UI_Ammo_Light", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T3", "T_UI_Icon_AssaultRifle_Pneumatic_01_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_T3.T_UI_Icon_AssaultRifle_Pneumatic_01_T3"),
                    new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3", "T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3.T_UI_Icon_AssaultRifle_Pneumatic_01_Big_A_T3"),
                    new(new(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new(-2.722331662904891, 112.06063672276332, 170.62807725494002), null),
                    new(new(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new(-14.387630620412668, 68.576735176425956, 103.5540113986966), null),
                    new(new(-0.39045627325326543, 0.23951857235122609, -0.888273281907349, -0.03384270712501207), null, new(1.2, -1.2, 1.2)),
                    new(new(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", null), 0), new(0, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_VERYWEAK", null), 0)],
                    [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_POSITIVE", null), 75, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null), 40, false, 0)]),
            ]),
    ];

    public static FirearmsBatch5UiStatsMetaDataEntry UiStatsMetaDataEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats",
        "DA_UIMetaData_AssaultRifle_Pneumatic_01_Stats",
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
        null,
        "UIStatsMetaDataItem_0",
        null);

    public static IReadOnlyList<FirearmsBatch5UpgradeEntry> UpgradeEntries { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield",
            "DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield",
            null,
            [],
            [],
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_ANTISHIELD", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_ANTISHIELD", null),
            new("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_AntiShieldRounds", "T_UI_Icon_Upgrade_AntiShieldRounds", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_AntiShieldRounds.T_UI_Icon_Upgrade_AntiShieldRounds"),
            null,
            [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_SHIELDDAMAGE_POSITIVE", null), 100, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_NEGATIVE", null), 2, false, 1)]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended",
            "DA_Upgrade_AssaultRifle_Pneumatic_01_Ascended",
            null,
            [new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", "DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield.DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield"), new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", "DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto.DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto"), new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds.DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds")],
            [[new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds.DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds"), new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", "DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield.DA_Upgrade_AssaultRifle_Pneumatic_01_AntiShield")], [new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds.DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds"), new("/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", "DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto", null, "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto.DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto")]],
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null),
            new("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified", "T_UI_Icon_Upgrade_Amplified", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified"),
            true,
            []),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto",
            "DA_Upgrade_AssaultRifle_Pneumatic_01_FullAuto",
            null,
            [],
            [],
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_FULLAUTO", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_FULLAUTO", null),
            new("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_FullAuto", "T_UI_Icon_Upgrade_FullAuto", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_FullAuto.T_UI_Icon_Upgrade_FullAuto"),
            null,
            [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 15, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HEADSHOTMULTIPLIER_NEGATIVE", null), 20, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null), 30, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null), 30, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_NEGATIVE", null), 30, false, 1)]),
        new(
            "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Ascended/Upgrades/DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds",
            "DA_Upgrade_AssaultRifle_Pneumatic_01_XRounds",
            null,
            [],
            [],
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_XROUNDS", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_XROUNDS", null),
            new("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ExplosiveRounds", "T_UI_Icon_Upgrade_ExplosiveRounds", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ExplosiveRounds.T_UI_Icon_Upgrade_ExplosiveRounds"),
            null,
            [new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_POSITIVE", null), 6.5, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_ARCARMORDAMAGE_POSITIVE", null), 400, false, 0), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null), 15, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null), 15, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIREPOWER_NEGATIVE", null), 30, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_NEGATIVE", null), 20, false, 1), new(false, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_NEGATIVE", null), 4, false, 1)]),
    ];

    public static FirearmsBatch5DispersionStateEntry DispersionStateEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_DispersionState_AssaultRifle_Pneumatic_01",
        "DA_DispersionState_AssaultRifle_Pneumatic_01",
        new(1.5, 2, null, 0.625, true, 0.1, 1.7, 0.7),
        new(1.5, 2, 3, 0.625, true, 0.1, 1.7, 0.7),
        new(2.5, 2, null, 0.725, true, 0.1, 1.7, 0.8),
        new(2.5, 2, 3, 0.725, true, 0.1, 1.7, 0.8),
        new(3, 2, null, 0.725, null, null, null, null),
        new(3, 2, null, 0.725, null, null, null, null),
        new(3, null, null, null, null, null, null, null),
        [new(0, 0.1, "Linear", 0, 0), new(3, 0.1, "Cubic", 0.14, 0.14), new(5, 0.8, "Cubic", 0, 0), new(20, 0.8, "Linear", 0, 0)],
        20,
        2,
        6,
        0.05,
        3.5,
        true,
        0.40000000596046448,
        1.7,
        0.725,
        3,
        2.5,
        6,
        0.1,
        0.05);

    public static FirearmsBatch5RecoilProfileEntry RecoilProfileEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_RecoilProfile_AssaultRifle_Pneumatic_01",
        "DA_RecoilProfile_AssaultRifle_Pneumatic_01",
        [new(0, 0, "Cubic", -0.009839253, -0.009840206), new(7.903513, -0.12433219, "Cubic", -0.24865048, -0.24865021), new(15.802044, 0.6794237, "Cubic", -0.017511474, -0.017511474), new(21.71209, -0.36614072, "Linear", 0, 0), new(27.98605, 0.30393875, "Cubic", 0, 0.14261085)],
        [-0.699999988079071, 0.699999988079071],
        [new(0, 0, "Linear", 2.8229413, 0), new(2, 0.2, "Linear", 0, 0), new(6, 2, "Linear", 0.07372187, 0.07372336), new(16, 7, "Linear", 0.031883117, 0.03188288), new(27.810873, 10, "Linear", 0, 0)],
        [0, 0.10000000149011612],
        0.6,
        0.6,
        0.40000000596046448,
        25);

    public static FirearmsBatch5WeaponAnimationsEntry WeaponAnimationsEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_WeaponAnimations_AssaultRifle_Pneumatic_01",
        "DA_WeaponAnimations_AssaultRifle_Pneumatic_01",
        null, null, null, null, null, null, null, null, null,
        new(null, 4.5, 3.2, [1.28, 1.28], [null, null, null, null, null, null]),
        [null],
        [null, null, null, null, null],
        [null, null, null, null, null],
        null, null, null);

    public static FirearmsBatch5ItemSkinSlotEntry ItemSkinSlotEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemSkinSlot_AssaultRiflePneumatic01",
        "DA_ItemSkinSlot_AssaultRiflePneumatic01",
        null,
        ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "Online.Release.2.0"],
        2);

    public static FirearmsBatch5AnimationContainerEntry AnimationContainerEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01",
        "DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01",
        4150,
        "error: /Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/DA_ItemAnimationContainer_AssaultRifle_Pneumatic_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1864: Struct BWABlendSettings has no known layout",
        null);
}
