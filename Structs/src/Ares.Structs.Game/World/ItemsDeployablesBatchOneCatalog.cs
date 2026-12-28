using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a deployable item asset extracted from
/// <c>/Game/Pioneer/Items/Deployables/</c> in batch 1.
/// </summary>
public sealed record ItemDeployablePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked UI metadata summary for a deployable item asset extracted from
/// <c>/Game/Pioneer/Items/Deployables/</c> in batch 1. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent fields are explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemDeployableUiMetaDataDefinition(
    string PackagePath,
    string InnerExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    ImmutableArray<string>? DisplayTags,
    string? IconPath);

/// <summary>
/// Verified cooked effect asset summary extracted from <c>/Game/Pioneer/Items/Deployables/</c>
/// in batch 1. Absent fields are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemDeployableEffectDefinition(
    string PackagePath,
    string AssetName,
    string? DefaultSoundPath,
    string? DefaultNiagaraPath,
    string? DefaultDecalMaterialPath,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

/// <summary>
/// Verified cooked ping info asset summary extracted from <c>/Game/Pioneer/Items/Deployables/</c>
/// in batch 1. Absent or empty fields (including empty <c>Source</c>) are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemDeployablePingInfoDefinition(
    string PackagePath,
    string AssetName,
    string TitleNamespace,
    string TitleKey,
    string? TitleSource,
    string IconPath,
    string? ObjectTag,
    string DialogueTag);

/// <summary>
/// Verified cooked animation container asset summary extracted from <c>/Game/Pioneer/Items/Deployables/</c>
/// in batch 1.
/// </summary>
public sealed record ItemDeployableAnimationContainerDefinition(
    string PackagePath,
    string AssetName,
    string AnimationTag,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    int RightHandItemSize,
    int LeftHandItemShape,
    int LeftHandItemSize);

/// <summary>
/// Verified deployable item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 31 exports under <c>/Game/Pioneer/Items/Deployables/</c>
/// (7 <c>DA_Persistence_*</c>, 6 <c>DA_UIMetaData_*</c>, 8 <c>DA_Effect_*</c>, 3 <c>DA_PingInfo_*</c>,
/// 1 <c>DA_Animation_Container_*</c>).
/// </summary>
public static class ItemsDeployablesBatchOneCatalog
{
    /// <summary>All seven extracted <c>DA_Persistence_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemDeployablePersistenceDefinition> PersistenceAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/AnimationTesting_01/DA_Persistence_AnimationTesting_01",
            AssetName: "DA_Persistence_AnimationTesting_01",
            IdentifierTag: "Online.Item.Gadget.Deployable.AnimationTesting_01",
            AssetId: -968652828),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/Artillery_00/DA_Persistence_Artillery_00",
            AssetName: "DA_Persistence_Artillery_00",
            IdentifierTag: "Online.Item.Gadget.Deployable.Artillery",
            AssetId: 686508480),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/DA_Persistence_DeployableBarricade",
            AssetName: "DA_Persistence_DeployableBarricade",
            IdentifierTag: "Online.Item.Gadget.Deployable.Barricade_01",
            AssetId: 1671732587),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DoorBlocker/DA_Persistence_DoorBlocker",
            AssetName: "DA_Persistence_DoorBlocker",
            IdentifierTag: "Online.Item.Deployables.DoorBlocker",
            AssetId: -699310837),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_Persistence_EmitterTrap_TeslaCoil",
            AssetName: "DA_Persistence_EmitterTrap_TeslaCoil",
            IdentifierTag: "Online.Item.Gadget.Deployable.EmitterTrap_TeslaCoil",
            AssetId: -828273506),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/HealthEmitter/DA_Persistence_HealthEmitter",
            AssetName: "DA_Persistence_HealthEmitter",
            IdentifierTag: "Online.Item.Gadget.Deployable.HealthEmitter",
            AssetId: -1594617053),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_Persistence_Deployable_JumpMine_Explosive",
            AssetName: "DA_Persistence_Deployable_JumpMine_Explosive",
            IdentifierTag: "Online.Item.Gadget.Deployable.JumpMine_Explosive",
            AssetId: 1228913912),
    ];

    /// <summary>All six extracted <c>DA_UIMetaData_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemDeployableUiMetaDataDefinition> UiMetaDataAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/DA_UIMetaData_DeployableBarricade",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_BARRICADE_KIT",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_DEPLOYABLEBARRICADE",
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Tools"],
            IconPath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/T_UI_Icon_DeployableBarricade.T_UI_Icon_DeployableBarricade"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/DA_UIMetaData_DeployableBarricade_Stats",
            InnerExportName: "UIStatsMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: null,
            ItemNameKey: null,
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: null,
            IconPath: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DoorBlocker/DA_UIMetaData_DoorBlocker",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_DOORBLOCKER",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_DOORBLOCKER",
            QualityLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Tools"],
            IconPath: "/Game/Pioneer/Items/Deployables/DoorBlocker/T_UI_Icon_DoorBlocker.T_UI_Icon_DoorBlocker"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_UIMetaData_EmitterTrap_TeslaCoil",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_EMITTERTRAP_TESLACOIL",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_EMITTERTRAP_TESLACOIL",
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Tools"],
            IconPath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/T_UI_Icon_EmitterTrap_TeslaCoil.T_UI_Icon_EmitterTrap_TeslaCoil"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_UIMetaData_Deployable_JumpMine_Explosive",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables",
            ItemNameKey: "ID_ITEMNAMES_THROWABLES_JUMP_MINE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_EXPLOSIVEJUMPMINE",
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Mine"],
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/T_UI_Icon_Deployable_JumpMine_Explosive.T_UI_Icon_Deployable_JumpMine_Explosive"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_UIMetaData_Deployable_JumpMine_Explosive_Stats",
            InnerExportName: "UIStatsMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: null,
            ItemNameKey: null,
            DescriptionNamespace: null,
            DescriptionKey: null,
            QualityLevel: null,
            DisplayTags: null,
            IconPath: null),
    ];

    /// <summary>All eight extracted <c>DA_Effect_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemDeployableEffectDefinition> EffectAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_Effect_EmitterTrap_TeslaCoil_Deploy",
            AssetName: "DA_Effect_EmitterTrap_TeslaCoil_Deploy",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/TeslaCoil/TeslaCoil_Deploy.TeslaCoil_Deploy",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_Effect_EmitterTrap_TeslaCoil_EndExplosion",
            AssetName: "DA_Effect_EmitterTrap_TeslaCoil_EndExplosion",
            DefaultSoundPath: "/Game/Pioneer/Audio/Explosions/Stun/Explosion_StunDart.Explosion_StunDart",
            DefaultNiagaraPath: "/Game/Pioneer/Effects/Systems/Weapons/Throwable/StunGrenade/PSN_StunDart.PSN_StunDart",
            DefaultDecalMaterialPath: "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic",
            CameraShakeInnerRadius: 300,
            CameraShakeOuterRadius: 3000),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_Effect_EmitterTrap_TeslaCoil_Zap",
            AssetName: "DA_Effect_EmitterTrap_TeslaCoil_Zap",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/TeslaCoil/TeslaCoil_Zap.TeslaCoil_Zap",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: 300,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_Effect_JumpMine_Explosive_Armed",
            AssetName: "DA_Effect_JumpMine_Explosive_Armed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Armed.JumpMine_Armed",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_Effect_JumpMine_Explosive_Deployed",
            AssetName: "DA_Effect_JumpMine_Explosive_Deployed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Deploy.JumpMine_Deploy",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_Effect_JumpMine_Explosive_Explosion",
            AssetName: "DA_Effect_JumpMine_Explosive_Explosion",
            DefaultSoundPath: "/Game/Pioneer/Audio/Explosions/Explosion_Airburst_Small.Explosion_Airburst_Small",
            DefaultNiagaraPath: "/Game/Pioneer/Effects/Systems/Explosion/NS_Explosion_HEGrenade.NS_Explosion_HEGrenade",
            DefaultDecalMaterialPath: "/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_GrenadeScorchMark.MI_FX_GrenadeScorchMark",
            CameraShakeInnerRadius: 500,
            CameraShakeOuterRadius: 5000),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_Effect_JumpMine_Explosive_Triggered",
            AssetName: "DA_Effect_JumpMine_Explosive_Triggered",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Triggered.JumpMine_Triggered",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_Effect_JumpMine_Impulse_Armed",
            AssetName: "DA_Effect_JumpMine_Impulse_Armed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Impulse_Armed.JumpMine_Impulse_Armed",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
    ];

    /// <summary>All three extracted <c>DA_PingInfo_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemDeployablePingInfoDefinition> PingInfoAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/DA_PingInfo_BarricadeKit",
            AssetName: "DA_PingInfo_BarricadeKit",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            TitleKey: "ID_ITEMNAMES_DEPLOYABLES_BARRICADE_KIT",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/T_UI_Icon_DeployableBarricade.T_UI_Icon_DeployableBarricade",
            ObjectTag: "Item.Deployable.Defense.Barricade",
            DialogueTag: "DialogueBucketParameter.Item.BarricadeKit"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_PingInfo_EmitterTrap_TeslaCoil",
            AssetName: "DA_PingInfo_EmitterTrap_TeslaCoil",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            TitleKey: "ID_ITEMNAMES_DEPLOYABLES_EMITTERTRAP_TESLACOIL",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/T_UI_Icon_EmitterTrap_TeslaCoil.T_UI_Icon_EmitterTrap_TeslaCoil",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.SurgeCoil"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/DA_PingInfo_JumpMine_Explosive",
            AssetName: "DA_PingInfo_JumpMine_Explosive",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables",
            TitleKey: "ID_ITEMNAMES_THROWABLES_JUMP_MINE",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Explosive/T_UI_Icon_Deployable_JumpMine_Explosive.T_UI_Icon_Deployable_JumpMine_Explosive",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.JumpMine"),
    ];

    /// <summary>All extracted <c>DA_Animation_Container_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<ItemDeployableAnimationContainerDefinition> AnimationContainerAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/DA_Animation_Container_EmitterTrap_TeslaCoil",
            AssetName: "DA_Animation_Container_EmitterTrap_TeslaCoil",
            AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable.Barricade",
            CombatLocomotionStyle: 1,
            RightHandItemShape: 3,
            RightHandItemSize: 18,
            LeftHandItemShape: 3,
            LeftHandItemSize: 18),
    ];
}
