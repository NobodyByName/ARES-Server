namespace Ares.Structs.Game.Inventory;

public sealed record FirearmsBatch8LocalizationText(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

public sealed record FirearmsBatch8SoftObjectPath(
    string? PackageName,
    string? AssetName,
    string? SubPath,
    string? Path);

public sealed record FirearmsBatch8Quat(double X, double Y, double Z, double W);

public sealed record FirearmsBatch8Vector3(double X, double Y, double Z);

public sealed record FirearmsBatch8Transform(
    FirearmsBatch8Quat? Rotation,
    FirearmsBatch8Vector3? Translation,
    FirearmsBatch8Vector3? Scale3D);

public sealed record FirearmsBatch8ItemTrait(
    int? DisplayType,
    FirearmsBatch8LocalizationText? HeaderText,
    FirearmsBatch8LocalizationText? DescriptionText,
    double? ModifierValue);

public sealed record FirearmsBatch8ItemEffect(
    bool? UseStaticTitle,
    FirearmsBatch8LocalizationText? StaticTitle,
    FirearmsBatch8LocalizationText? TextFormat,
    double? ModifierValue,
    bool? AlwaysShowSign,
    int? EffectType);

public sealed record FirearmsBatch8ModSlotModification(
    int? Type,
    int? Position,
    int? ModSlotAssetRef,
    int? DefaultVisualRef,
    int? UnlocksAtQuality);

public sealed record FirearmsBatch8ExportMetadata(
    int Index,
    string Name,
    string ExportPath,
    string Class,
    int SerialSize,
    string SchemaStatus);

public sealed record FirearmsBatch8PackageEntry(
    string PackagePath,
    bool Found,
    IReadOnlyList<FirearmsBatch8ExportMetadata> Exports);

public sealed record FirearmsBatch8PersistenceEntry(
    string PackagePath,
    string ExportName,
    string IdentifierTag,
    int AssetId);

public sealed record FirearmsBatch8RedirectorEntry(
    string PackagePath,
    string ExportName,
    int? PersistenceDataAssetRef,
    int? ActualItemRef);

public sealed record FirearmsBatch8UiMetaDataItem(
    string ExportName,
    int? PersistenceDataAssetRef,
    FirearmsBatch8LocalizationText? ItemName,
    FirearmsBatch8LocalizationText? Description,
    int? QualityLevel,
    int? UpgradeLevel,
    IReadOnlyList<string> DisplayTags,
    FirearmsBatch8SoftObjectPath? TinyIcon,
    FirearmsBatch8SoftObjectPath? Icon,
    FirearmsBatch8SoftObjectPath? BigIcon,
    FirearmsBatch8Transform? ItemCaptureCameraTransformSmall,
    FirearmsBatch8Transform? ItemCaptureCameraTransformBig,
    FirearmsBatch8Transform? ItemCaptureActorTransformSmall,
    FirearmsBatch8Transform? ItemCaptureActorTransformBig,
    IReadOnlyList<FirearmsBatch8ItemTrait> Traits,
    IReadOnlyList<FirearmsBatch8ItemEffect> ItemEffectData);

public sealed record FirearmsBatch8UiMetaDataEntry(
    string PackagePath,
    string OuterExportName,
    string OuterSchemaStatus,
    object? OuterProperties,
    IReadOnlyList<FirearmsBatch8UiMetaDataItem> InnerItems);

public sealed record FirearmsBatch8UiStatsMetaDataEntry(
    string PackagePath,
    string OuterExportName,
    string OuterSchemaStatus,
    object? OuterProperties,
    string InnerExportName,
    int? PersistenceDataAssetRef);

public sealed record FirearmsBatch8UpgradeEntry(
    string PackagePath,
    string ExportName,
    int? WeaponModRef,
    IReadOnlyList<FirearmsBatch8SoftObjectPath> Children,
    FirearmsBatch8LocalizationText? DisplayName,
    FirearmsBatch8LocalizationText? Description,
    FirearmsBatch8SoftObjectPath? Icon,
    bool? IsAscensionNode,
    IReadOnlyList<FirearmsBatch8ItemEffect> ItemEffectData,
    IReadOnlyList<FirearmsBatch8ModSlotModification> ModSlotModifications);

public sealed record FirearmsBatch8CurveKey(
    double Time,
    double Value,
    string? Interpolation,
    double? ArriveTangent,
    double? LeaveTangent);

public sealed record FirearmsBatch8StanceDispersion(
    double? Dispersion,
    int? ModifierMode,
    double? RecoverySpeed,
    double? ZoomRecoveryMultiplier,
    bool? OverrideZoomDispersion,
    double? ZoomDispersionScale,
    double? ZoomDuration,
    double? ZoomFireDispersionMultiplier);

public sealed record FirearmsBatch8DispersionStateEntry(
    string PackagePath,
    string ExportName,
    FirearmsBatch8StanceDispersion? Crouching,
    FirearmsBatch8StanceDispersion? CrouchMoving,
    FirearmsBatch8StanceDispersion? Standing,
    FirearmsBatch8StanceDispersion? StandMoving,
    FirearmsBatch8StanceDispersion? Sprinting,
    FirearmsBatch8StanceDispersion? Uncontrollable,
    FirearmsBatch8StanceDispersion? Falling,
    IReadOnlyList<FirearmsBatch8CurveKey> FireDispersionGainPatternKeys,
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

public sealed record FirearmsBatch8RecoilProfileEntry(
    string PackagePath,
    string ExportName,
    IReadOnlyList<FirearmsBatch8CurveKey> RecoilCurveYawKeys,
    IReadOnlyList<double> YawProceduralRange,
    IReadOnlyList<FirearmsBatch8CurveKey> RecoilCurvePitchKeys,
    IReadOnlyList<double> PitchProceduralRange,
    double? RecoverySpeed,
    double? RecoveryDelay,
    double? AdsGainMultiplier,
    double? LerpSpeed,
    int? SampleCount);

public sealed record FirearmsBatch8WeaponReloadAnimations(
    int? BaseReloadAnimSequenceRef,
    double? BlendOutPoint,
    double? ReloadActionTriggerTime,
    IReadOnlyList<double> PreferredSpeedScaleRange);

public sealed record FirearmsBatch8WeaponAnimationsEntry(
    string PackagePath,
    string ExportName,
    int? GunDownPoseRef,
    int? GunUpPoseRef,
    int? OneHandedItemPoseRef,
    int? LeftHandWeaponGripRef,
    int? RightHandWeaponGripRef,
    int? WeaponGripGunDownRef,
    int? WeaponGripGunDownBlendMaskRef,
    bool? UseGunDownGripAsRestGrip,
    int? GunUpToGunDownRef,
    int? GunDownToAdsRef,
    int? AdsToGunUpRef,
    FirearmsBatch8WeaponReloadAnimations Reload,
    IReadOnlyList<int?> SpawnInRefs,
    IReadOnlyList<int?> FireRefs,
    bool? UseCustomAdsFire,
    IReadOnlyList<int?> AdsFireRefs,
    int? FireEndAnimSequenceRef,
    double? FireEndBlendOutPoint,
    bool? UseCustomAdsFireEnd,
    int? AdsFireEndAnimSequenceRef,
    double? AdsFireEndBlendOutPoint);

public sealed record FirearmsBatch8ItemSkinSlotEntry(
    string PackagePath,
    string ExportName,
    int? PersistenceDataAssetRef,
    IReadOnlyList<string> Tags,
    int? DevelopmentAvailability);

public sealed record FirearmsBatch8AnimationContainerEntry(
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    object? Properties);

public static class ItemsFirearmsBatch8Catalog
{
    public static IReadOnlyList<FirearmsBatch8PackageEntry> Packages { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_DispersionState_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_DispersionState_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_DispersionState_BattleRifle_EnergyBurst_01.DA_DispersionState_BattleRifle_EnergyBurst_01", "ScriptImport:31ab7a844ffde292", 444, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01.DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01", "ScriptImport:1ba54361c5f646cc", 4229, "error: /Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1891: Struct BWABlendSettings has no known layout")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemSkinSlot_BattleRifleEnergyBurst01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_ItemSkinSlot_BattleRifleEnergyBurst01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemSkinSlot_BattleRifleEnergyBurst01.DA_ItemSkinSlot_BattleRifleEnergyBurst01", "ScriptImport:222f97ad8459bbca", 43, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_BattleRifle_EnergyBurst_01.DA_Persistence_BattleRifle_EnergyBurst_01", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01.DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_RecoilProfile_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_RecoilProfile_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_RecoilProfile_BattleRifle_EnergyBurst_01.DA_RecoilProfile_BattleRifle_EnergyBurst_01", "ScriptImport:394f717ae2f64067", 333, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "UIGameplayItemMetaDataItem_0", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01.DA_UIMetaData_BattleRifle_EnergyBurst_01:UIGameplayItemMetaDataItem_0", "ScriptImport:ebe6411796c0f47", 449, "complete"),
            new FirearmsBatch8ExportMetadata(1, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01.DA_UIMetaData_BattleRifle_EnergyBurst_01:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 792, "complete"),
            new FirearmsBatch8ExportMetadata(2, "DA_UIMetaData_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01.DA_UIMetaData_BattleRifle_EnergyBurst_01", "ScriptImport:2b79c39079edd6b7", 18, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats.DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
            new FirearmsBatch8ExportMetadata(1, "UIStatsMetaDataItem_0", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats.DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats:UIStatsMetaDataItem_0", "ScriptImport:2a13919f2d283d0d", 10, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_WeaponAnimations_BattleRifle_EnergyBurst_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_WeaponAnimations_BattleRifle_EnergyBurst_01", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_WeaponAnimations_BattleRifle_EnergyBurst_01.DA_WeaponAnimations_BattleRifle_EnergyBurst_01", "ScriptImport:206374d18944446", 141, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Persistence_BattleRifle_EnergyBurst_01_T0",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_EnergyBurst_01_T0", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Persistence_BattleRifle_EnergyBurst_01_T0.DA_Persistence_BattleRifle_EnergyBurst_01_T0", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Redirector_BattleRifle_EnergyBurst_01_T0",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Redirector_BattleRifle_EnergyBurst_01_T0", "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Redirector_BattleRifle_EnergyBurst_01_T0.DA_Redirector_BattleRifle_EnergyBurst_01_T0", "ScriptImport:1267e90b57013a1", 14, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_Persistence_BattleRifle_LeverAction_01_Ascended",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_LeverAction_01_Ascended", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_Persistence_BattleRifle_LeverAction_01_Ascended.DA_Persistence_BattleRifle_LeverAction_01_Ascended", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_UIMetaData_BattleRifle_LeverAction_01_Ascended",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_UIMetaData_BattleRifle_LeverAction_01_Ascended.DA_UIMetaData_BattleRifle_LeverAction_01_Ascended:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 869, "complete"),
            new FirearmsBatch8ExportMetadata(1, "DA_UIMetaData_BattleRifle_LeverAction_01_Ascended", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_UIMetaData_BattleRifle_LeverAction_01_Ascended.DA_UIMetaData_BattleRifle_LeverAction_01_Ascended", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped.DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped", "ScriptImport:1ba54361c5f646cc", 3298, "error: /Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped: WeaponItemAnimationContainer.WeaponLocoStates at offset 1627: Struct BWABlendSettings has no known layout")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_LeverAction_01_MoreReload", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload.DA_Persistence_BattleRifle_LeverAction_01_MoreReload", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped.DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Persistence_BattleRifle_LeverAction_01_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_Scoped.DA_Persistence_BattleRifle_LeverAction_01_Scoped", "ScriptImport:3a2e3362c240f94b", 24, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload.DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 869, "complete"),
            new FirearmsBatch8ExportMetadata(1, "DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload.DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped.DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 973, "complete"),
            new FirearmsBatch8ExportMetadata(1, "DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped.DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "UIGameplayItemMetaDataItem_1", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_Scoped.DA_UIMetaData_BattleRifle_LeverAction_01_Scoped:UIGameplayItemMetaDataItem_1", "ScriptImport:ebe6411796c0f47", 973, "complete"),
            new FirearmsBatch8ExportMetadata(1, "DA_UIMetaData_BattleRifle_LeverAction_01_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_Scoped.DA_UIMetaData_BattleRifle_LeverAction_01_Scoped", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Ascended",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Upgrade_BattleRifle_LeverAction_01_Ascended", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Ascended.DA_Upgrade_BattleRifle_LeverAction_01_Ascended", "ScriptImport:122287cbe193edf", 201, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_MoreReload",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Upgrade_BattleRifle_LeverAction_01_MoreReload", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_MoreReload.DA_Upgrade_BattleRifle_LeverAction_01_MoreReload", "ScriptImport:122287cbe193edf", 233, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Scoped",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_Upgrade_BattleRifle_LeverAction_01_Scoped", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Scoped.DA_Upgrade_BattleRifle_LeverAction_01_Scoped", "ScriptImport:122287cbe193edf", 156, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_DispersionState_BattleRifle_LeverAction_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_DispersionState_BattleRifle_LeverAction_01", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_DispersionState_BattleRifle_LeverAction_01.DA_DispersionState_BattleRifle_LeverAction_01", "ScriptImport:31ab7a844ffde292", 414, "complete")
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemAnimationContainer_BattleRifle_LeverAction_01",
            true,
            [
            new FirearmsBatch8ExportMetadata(0, "DA_ItemAnimationContainer_BattleRifle_LeverAction_01", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemAnimationContainer_BattleRifle_LeverAction_01.DA_ItemAnimationContainer_BattleRifle_LeverAction_01", "ScriptImport:1ba54361c5f646cc", 3298, "error: /Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemAnimationContainer_BattleRifle_LeverAction_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1579: Struct BWABlendSettings has no known layout")
            ]),
    ];

    public static IReadOnlyList<FirearmsBatch8PersistenceEntry> PersistenceEntries { get; } =
    [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_BattleRifle_EnergyBurst_01", "DA_Persistence_BattleRifle_EnergyBurst_01", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01", 582868715),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01", "DA_Persistence_ItemSkinSlot_BattleRifleEnergyBurst01", "Online.Item.ItemSkinSlot.BattleRifleEnergyBurst01", 586879420),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Persistence_BattleRifle_EnergyBurst_01_T0", "DA_Persistence_BattleRifle_EnergyBurst_01_T0", "Online.Item.Weapon.Firearm.BattleRifle.EnergyBurst_01.T0", -1483497543),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_Persistence_BattleRifle_LeverAction_01_Ascended", "DA_Persistence_BattleRifle_LeverAction_01_Ascended", "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended", -1941576392),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload", "DA_Persistence_BattleRifle_LeverAction_01_MoreReload", "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.MoreReload", 708929135),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped", "DA_Persistence_BattleRifle_LeverAction_01_MoreReload_Scoped", "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.MoreReload_Scoped", 1552741460),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_Persistence_BattleRifle_LeverAction_01_Scoped", "DA_Persistence_BattleRifle_LeverAction_01_Scoped", "Online.Item.Weapon.Rifle.BattleRifle_01.Ascended.Scoped", 765400921),
    ];

    public static FirearmsBatch8RedirectorEntry RedirectorEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/Qualities/DA_Redirector_BattleRifle_EnergyBurst_01_T0",
        "DA_Redirector_BattleRifle_EnergyBurst_01_T0",
        null,
        null);

    public static IReadOnlyList<FirearmsBatch8UiMetaDataEntry> UiMetaDataEntries { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01",
            "DA_UIMetaData_BattleRifle_EnergyBurst_01",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_0",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_BATTLERIFLE_ENERGYBURST_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_BATTLERIFLE_ENERGYBURST_01_SHORT", null),
                    5,
                    null,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy", "T_UI_Ammo_Energy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0", "T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0", "T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975142064012551, 0.30975100000008882, -0.63565299999923142, 0.63565213678736732), new FirearmsBatch8Vector3(-17.870625330651627, 160.03600760046521, 240.12189629716471), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch8Vector3(-32.261358596960704, 102.27776786835685, 144.98431296180732), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.41166441862404674, 0.073743278849501576, -0.90699622857772044, 0.049519456875475584), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.163085, -0.187437, 0.95773, 0.144999), null, new(1.2, -1.2, 1.2)),
                    [],
                    []),
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms", "ST_ITEMNAME_FIREARM_BATTLERIFLE_ENERGYBURST_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms", "ID_ITEMDESC_BATTLERIFLE_ENERGYBURST_01_SHORT", null),
                    5,
                    null,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy", "T_UI_Ammo_Energy", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0", "T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_A_T0"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0", "T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0.T_UI_Icon_BattleRifle_EnergyBurst_01_BigIcon_T0"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975142064012551, 0.30975100000008882, -0.63565299999923142, 0.63565213678736732), new FirearmsBatch8Vector3(-17.870625330651627, 160.03600760046521, 240.12189629716471), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129277479135, 0.30975129277479135, -0.63565252821360319, 0.63565252821360319), new FirearmsBatch8Vector3(-32.261358596960704, 102.27776786835685, 144.98431296180732), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.41166441862404674, 0.073743278849501576, -0.90699622857772044, 0.049519456875475584), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.163085, -0.187437, 0.95773, 0.144999), null, new(1.2, -1.2, 1.2)),
                    [new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_2ROUNDBURST", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_STRONG", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_EXPERIMENTAL", null), 0)],
                    []),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/DA_UIMetaData_BattleRifle_LeverAction_01_Ascended",
            "DA_UIMetaData_BattleRifle_LeverAction_01_Ascended",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium", "T_UI_Ammo_Medium", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3", "T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3.T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3", "T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3.T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new FirearmsBatch8Vector3(-25.484092362295495, 154.95640115275469, 229.31996736814131), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new FirearmsBatch8Vector3(-34.527842877820696, 101.49798108550137, 135.75812298072466), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.37510180727301579, 0.23890026484476259, -0.89486544175867566, -0.037962333748996185), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_LEVERACTION", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0)],
                    [new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null), 50, false, 0), new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 75, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload",
            "DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium", "T_UI_Ammo_Medium", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3", "T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3.T_UI_Icon_BattleRifle_LeverAction_01_Ascended_T3"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3", "T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3.T_UI_Icon_BattleRifle_LeverAction_01_Ascended_Big_A_T3"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new FirearmsBatch8Vector3(-25.484092362295495, 154.95640115275469, 229.31996736814131), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new FirearmsBatch8Vector3(-34.527842877820696, 101.49798108550137, 135.75812298072466), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.37510180727301579, 0.23890026484476259, -0.89486544175867566, -0.037962333748996185), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_LEVERACTION", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0)],
                    [new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null), 50, false, 0), new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 75, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped",
            "DA_UIMetaData_BattleRifle_LeverAction_01_MoreReload_Scoped",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium", "T_UI_Ammo_Medium", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0", "T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0.T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0", "T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0.T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new FirearmsBatch8Vector3(-25.484092362295495, 154.95640115275469, 229.31996736814131), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new FirearmsBatch8Vector3(-34.527842877820696, 101.49798108550137, 135.75812298072466), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.37510180727301579, 0.23890026484476259, -0.89486544175867566, -0.037962333748996185), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_LEVERACTION", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_SCOPED", null), 0)],
                    [new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null), 50, false, 0), new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 75, false, 0)]),
            ]),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_UIMetaData_BattleRifle_LeverAction_01_Scoped",
            "DA_UIMetaData_BattleRifle_LeverAction_01_Scoped",
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            null,
            [
                new FirearmsBatch8UiMetaDataItem(
                    "UIGameplayItemMetaDataItem_1",
                    null,
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended", "ST_ITEMNAME_FIREARM_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended", "ID_ITEMDESC_ASCENDED_BATTLERIFLE_LEVERACTION_01", null),
                    6,
                    5,
                    ["UI.ItemClassification.Category.Firearm.BattleRifle"],
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium", "T_UI_Ammo_Medium", null, "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0", "T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0.T_UI_Icon_BattleRifle_LeverAction_01_Scoped_T0"),
                    new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0", "T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0.T_UI_Icon_BattleRifle_LeverAction_01_Scoped_Big_A_T0"),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.309751294950262, 0.30975129495026277, -0.6356525271535034, 0.63565252715350384), new FirearmsBatch8Vector3(-25.484092362295495, 154.95640115275469, 229.31996736814131), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.30975129495026171, 0.30975129495026249, -0.63565252715350351, 0.635652527153504), new FirearmsBatch8Vector3(-34.527842877820696, 101.49798108550137, 135.75812298072466), null),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(-0.37510180727301579, 0.23890026484476259, -0.89486544175867566, -0.037962333748996185), null, new(1.2, -1.2, 1.2)),
                    new FirearmsBatch8Transform(new FirearmsBatch8Quat(0.14746110435698248, -0.28404827879624261, 0.93364618577035363, 0.16086204590014894), null, new(1.2, -1.2, 1.2)),
                    [new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_FIRINGMODE_LEVERACTION", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARCARMOREFFICIENCY_MODERATE", null), 0), new FirearmsBatch8ItemTrait(0, new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT", null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDisplayTags.ST_ItemDisplayTags", "ID_ITEMDISPLAYTAG_WEAPONTRAIT_SCOPED", null), 0)],
                    [new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null), 50, false, 0), new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null), 75, false, 0)]),
            ]),
    ];

    public static FirearmsBatch8UiStatsMetaDataEntry UiStatsMetaDataEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats",
        "DA_UIMetaData_BattleRifle_EnergyBurst_01_Stats",
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
        null,
        "UIStatsMetaDataItem_0",
        null);

    public static IReadOnlyList<FirearmsBatch8UpgradeEntry> UpgradeEntries { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Ascended",
            "DA_Upgrade_BattleRifle_LeverAction_01_Ascended",
            null,
            [new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_MoreReload", "DA_Upgrade_BattleRifle_LeverAction_01_MoreReload", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_MoreReload.DA_Upgrade_BattleRifle_LeverAction_01_MoreReload"), new FirearmsBatch8SoftObjectPath("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Scoped", "DA_Upgrade_BattleRifle_LeverAction_01_Scoped", null, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Scoped.DA_Upgrade_BattleRifle_LeverAction_01_Scoped")],
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null),
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null),
            new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified", "T_UI_Icon_Upgrade_Amplified", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified"),
            true,
            [],
            []),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_MoreReload",
            "DA_Upgrade_BattleRifle_LeverAction_01_MoreReload",
            null,
            [],
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_MORERELOAD", null),
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_MORERELOAD", null),
            new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_MoreBulletsReload", "T_UI_Icon_Upgrade_MoreBulletsReload", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_MoreBulletsReload.T_UI_Icon_Upgrade_MoreBulletsReload"),
            null,
            [new FirearmsBatch8ItemEffect(false, new FirearmsBatch8LocalizationText("None", null, null, null), new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_BULLETSLOADED_POSITIVE", null), 1, false, 0)],
            []),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Upgrades/DA_Upgrade_BattleRifle_LeverAction_01_Scoped",
            "DA_Upgrade_BattleRifle_LeverAction_01_Scoped",
            null,
            [],
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades", "ST_ITEMNAME_ACSENDEDUPGRADE_SCOPED", null),
            new FirearmsBatch8LocalizationText("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades", "ST_ITEMDESC_ACSENDEDUPGRADE_SCOPED", null),
            new FirearmsBatch8SoftObjectPath("/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ScopeVariant", "T_UI_Icon_Upgrade_ScopeVariant", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ScopeVariant.T_UI_Icon_Upgrade_ScopeVariant"),
            null,
            [],
            [new FirearmsBatch8ModSlotModification(1, 1, null, null, -1)]),
    ];

    public static IReadOnlyList<FirearmsBatch8DispersionStateEntry> DispersionStateEntries { get; } =
    [
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_DispersionState_BattleRifle_EnergyBurst_01",
            "DA_DispersionState_BattleRifle_EnergyBurst_01",
            new FirearmsBatch8StanceDispersion(2, 2, null, 0.65, true, 0.1, 1.9, 0.8),
            new FirearmsBatch8StanceDispersion(2, 2, null, 0.65, true, 0.1, 1.9, 0.8),
            new FirearmsBatch8StanceDispersion(3, 2, null, 0.75, true, 0.1, 1.9, 0.9),
            new FirearmsBatch8StanceDispersion(3, 2, null, 0.75, true, 0.1, 1.9, 0.9),
            new FirearmsBatch8StanceDispersion(4, 2, null, null, null, null, null, null),
            new FirearmsBatch8StanceDispersion(4, 2, null, null, null, null, null, null),
            new FirearmsBatch8StanceDispersion(4, null, null, null, null, null, null, null),
            [new FirearmsBatch8CurveKey(0, 0.05, "Linear", 0, 0), new FirearmsBatch8CurveKey(2, 0.15, "Linear", 0, 0), new FirearmsBatch8CurveKey(8, 0.35, "Linear", 0, 0), new FirearmsBatch8CurveKey(10.023164, 0.35, "Linear", 0, 0)],
            10,
            2,
            8,
            0.05,
            3,
            null,
            0.8,
            1.9,
            0.75,
            3.25,
            2.75,
            3,
            0.15,
            0.1),
        new(
            "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_DispersionState_BattleRifle_LeverAction_01",
            "DA_DispersionState_BattleRifle_LeverAction_01",
            new FirearmsBatch8StanceDispersion(2, 2, null, 0.7, true, 0.1, 2.7, 0.75),
            new FirearmsBatch8StanceDispersion(2, 2, null, 0.7, true, 0.1, 2.7, 0.75),
            new FirearmsBatch8StanceDispersion(2.5, 2, null, 0.8, true, 0.15, 2.7, 0.85),
            new FirearmsBatch8StanceDispersion(2.5, 2, null, 0.8, true, 0.15, 2.7, 0.85),
            new FirearmsBatch8StanceDispersion(3, 2, null, 0.8, null, null, null, null),
            new FirearmsBatch8StanceDispersion(3, 2, null, 0.8, null, null, null, null),
            new FirearmsBatch8StanceDispersion(3, null, null, 0.8, null, null, null, null),
            [new FirearmsBatch8CurveKey(1, 2, "Linear", 0, 0), new FirearmsBatch8CurveKey(8, 2, "Cubic", 14.410254, 14.410301)],
            8,
            null,
            10,
            0.05000000074505806,
            3.5,
            null,
            0.2,
            2.7,
            0.8,
            3,
            2.5,
            5.5,
            1,
            0.20000000298023224),
    ];

    public static FirearmsBatch8RecoilProfileEntry RecoilProfileEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_RecoilProfile_BattleRifle_EnergyBurst_01",
        "DA_RecoilProfile_BattleRifle_EnergyBurst_01",
        [new FirearmsBatch8CurveKey(0, 0, "Cubic", 0.09388064, 0), new FirearmsBatch8CurveKey(2, 0.1, "Cubic", -0.025, -0.025), new FirearmsBatch8CurveKey(4, -0.1, "Cubic", -0.012499999, -0.012499999), new FirearmsBatch8CurveKey(6, 0.05, "Cubic", 0.0006499435, 0.0006499435), new FirearmsBatch8CurveKey(7.948535, -0.05, "Cubic", -0.0131768705, -0.0131768705), new FirearmsBatch8CurveKey(10, -0.0027074814, "Cubic", 0, -0.8763083)],
        [-0.1, 0.1],
        [new FirearmsBatch8CurveKey(0, 0, "Linear", 2.676612, 0), new FirearmsBatch8CurveKey(1, 0.25, "Linear", 0, 0), new FirearmsBatch8CurveKey(10, 2.5, "Linear", 0.835413, 0.835414)],
        [0.25, 0.5],
        2,
        0.35,
        0.699999988079071,
        0.25,
        null);

    public static FirearmsBatch8WeaponAnimationsEntry WeaponAnimationsEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_WeaponAnimations_BattleRifle_EnergyBurst_01",
        "DA_WeaponAnimations_BattleRifle_EnergyBurst_01",
        null, null, null, null, null, null, null,
        false,
        null, null, null,
        new FirearmsBatch8WeaponReloadAnimations(null, 3.5, 3.5, [1, 1]),
        [null],
        [null],
        true,
        [null],
        null, 0,
        true,
        null, 0);

    public static FirearmsBatch8ItemSkinSlotEntry ItemSkinSlotEntry { get; } = new(
        "/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemSkinSlot_BattleRifleEnergyBurst01",
        "DA_ItemSkinSlot_BattleRifleEnergyBurst01",
        null,
        ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.BattleRifleEnergyBurst01", "Online.Release.2.0"],
        2);

    public static IReadOnlyList<FirearmsBatch8AnimationContainerEntry> AnimationContainerEntries { get; } =
    [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01", "DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01", 4229, "error: /Game/Pioneer/Items/Firearms/BattleRifle_EnergyBurst_01/DA_ItemAnimationContainer_BattleRifle_EnergyBurst_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1891: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped", "DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped", 3298, "error: /Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Ascended/Permutations/DA_ItemAnimationContainer_BattleRifle_LeverAction_01_Scoped: WeaponItemAnimationContainer.WeaponLocoStates at offset 1627: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemAnimationContainer_BattleRifle_LeverAction_01", "DA_ItemAnimationContainer_BattleRifle_LeverAction_01", 3298, "error: /Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemAnimationContainer_BattleRifle_LeverAction_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1579: Struct BWABlendSettings has no known layout", null),
    ];
}
