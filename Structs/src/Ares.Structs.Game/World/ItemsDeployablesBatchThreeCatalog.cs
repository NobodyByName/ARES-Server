using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a deployable item asset extracted from
/// <c>/Game/Pioneer/Items/Deployables/</c> in batch 3.
/// </summary>
public sealed record ItemDeployableBatchThreePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked UI metadata summary for a deployable item asset extracted from
/// <c>/Game/Pioneer/Items/Deployables/</c> in batch 3. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent fields are explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record ItemDeployableBatchThreeUiMetaDataDefinition(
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
/// in batch 3. Absent fields are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemDeployableBatchThreeEffectDefinition(
    string PackagePath,
    string AssetName,
    string? DefaultSoundPath,
    string? DefaultNiagaraPath,
    string? DefaultDecalMaterialPath,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

/// <summary>
/// Verified cooked ping info asset summary extracted from <c>/Game/Pioneer/Items/Deployables/</c>
/// in batch 3. Absent or empty fields (including empty <c>Source</c>) are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemDeployableBatchThreePingInfoDefinition(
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
/// in batch 3 (using <see cref="double"/> for exact fractional item sizes).
/// </summary>
public sealed record ItemDeployableBatchThreeAnimationContainerDefinition(
    string PackagePath,
    string AssetName,
    string AnimationTag,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    double RightHandItemSize,
    int LeftHandItemShape,
    double LeftHandItemSize);

/// <summary>
/// Verified deployable item definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 30 exports under <c>/Game/Pioneer/Items/Deployables/</c>
/// (11 <c>DA_Effect_*</c>, 4 <c>DA_Persistence_*</c>, 4 <c>DA_PingInfo_*</c>, 1 <c>DA_Animation_Container_*</c>,
/// 5 <c>DA_UIMetaData_*</c>). All undecoded outer <c>UIMetaDataAsset</c> exports, unresolved
/// <c>PersistenceDataAsset</c> refs, and absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsDeployablesBatchThreeCatalog
{
    /// <summary>All four extracted <c>DA_Persistence_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemDeployableBatchThreePersistenceDefinition> PersistenceAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_Persistence_JumpMine_Impulse",
            AssetName: "DA_Persistence_JumpMine_Impulse",
            IdentifierTag: "Online.Item.Gadget.Deployable.JumpMine_Impulse",
            AssetId: -100594742),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_Persistence_JumpMine_StaminaDoT",
            AssetName: "DA_Persistence_JumpMine_StaminaDoT",
            IdentifierTag: "Online.Item.Gadget.Deployable.JumpMine_StaminaDoT",
            AssetId: 458133629),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_Persistence_JoltMine",
            AssetName: "DA_Persistence_JoltMine",
            IdentifierTag: "Online.Item.Gadget.Deployable.JoltMine",
            AssetId: -643273323),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/DA_Persistence_LaserTrap_DoTGrenade",
            AssetName: "DA_Persistence_LaserTrap_DoTGrenade",
            IdentifierTag: "Online.Item.Gadget.Deployable.LaserTrap_DoTGrenade",
            AssetId: -1996442482),
    ];

    /// <summary>All five extracted <c>DA_UIMetaData_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemDeployableBatchThreeUiMetaDataDefinition> UiMetaDataAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_UIMetaData_JumpMine_Impulse",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_JUMPMINE_IMPULSE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_JUMPMINE_IMPULSE",
            QualityLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Mine"],
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/T_UI_Icon_JumpMine_Impulse.T_UI_Icon_JumpMine_Impulse"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_UIMetaData_JumpMine_StaminaDoT",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_JUMPMINE_STAMINADOT",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_JUMPMINE_STAMINADOT",
            QualityLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Mine"],
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/T_UI_Icon_JumpMine_StaminaDoT.T_UI_Icon_JumpMine_StaminaDoT"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_UIMetaData_JoltMine",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables",
            ItemNameKey: "ID_ITEMNAMES_THROWABLES_JOLT_MINE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_JOLTMINE",
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Mine"],
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/T_UI_Icon_JoltMine.T_UI_Icon_JoltMine"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_UIMetaData_JoltMine_Stats",
            InnerExportName: "UIStatsMetaDataItem_1",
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
            PackagePath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/DA_UIMetaData_LaserTrap_DoTGrenade",
            InnerExportName: "UIGameplayItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            ItemNameKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_DOTGRENADE",
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
            DescriptionKey: "ID_ITEMDESC_LASERTRAP_DOTGRENADE",
            QualityLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Utility.Mine"],
            IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/T_UI_Icon_LaserTrap_DoTGrenade_A.T_UI_Icon_LaserTrap_DoTGrenade_A"),
    ];

    /// <summary>All eleven extracted <c>DA_Effect_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemDeployableBatchThreeEffectDefinition> EffectAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_Effect_JumpMine_Impulse_Deployed",
            AssetName: "DA_Effect_JumpMine_Impulse_Deployed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Impulse_Deploy.JumpMine_Impulse_Deploy",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_Effect_JumpMine_Impulse_Explosion",
            AssetName: "DA_Effect_JumpMine_Impulse_Explosion",
            DefaultSoundPath: "/Game/Pioneer/Audio/Explosions/Explosion_XSmall.Explosion_XSmall",
            DefaultNiagaraPath: "/Game/Pioneer/Effects/Systems/Explosion/NS_Explosion_JumpMine_Impulse.NS_Explosion_JumpMine_Impulse",
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_Effect_JumpMine_Impulse_Triggered",
            AssetName: "DA_Effect_JumpMine_Impulse_Triggered",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Impulse_Triggered.JumpMine_Impulse_Triggered",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_Effect_JumpMine_StaminaDoT_Armed",
            AssetName: "DA_Effect_JumpMine_StaminaDoT_Armed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Gas_Armed.JumpMine_Gas_Armed",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_Effect_JumpMine_StaminaDoT_Deployed",
            AssetName: "DA_Effect_JumpMine_StaminaDoT_Deployed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JumpMine/JumpMine_Gas_Deploy.JumpMine_Gas_Deploy",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_Effect_JumpMine_StaminaDoT_Explosion",
            AssetName: "DA_Effect_JumpMine_StaminaDoT_Explosion",
            DefaultSoundPath: null,
            DefaultNiagaraPath: "/Game/Pioneer/Effects/Systems/Items/Smoke/NS_StaminaMine_Explosion.NS_StaminaMine_Explosion",
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_Effect_JumpMine_StaminaDoT_Triggered",
            AssetName: "DA_Effect_JumpMine_StaminaDoT_Triggered",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JoltMine/JoltMine_Triggered.JoltMine_Triggered",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_Effect_JumpMine_Stun_Armed",
            AssetName: "DA_Effect_JumpMine_Stun_Armed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JoltMine/JoltMine_Armed.JoltMine_Armed",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_Effect_JumpMine_Stun_Deployed",
            AssetName: "DA_Effect_JumpMine_Stun_Deployed",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JoltMine/JoltMine_Deploy.JoltMine_Deploy",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_Effect_JumpMine_Stun_Explosion",
            AssetName: "DA_Effect_JumpMine_Stun_Explosion",
            DefaultSoundPath: "/Game/Pioneer/Audio/Explosions/Stun/Explosion_Stun.Explosion_Stun",
            DefaultNiagaraPath: "/Game/Pioneer/Effects/Systems/Items/EMP/NS_Explosion_Medium_EMP.NS_Explosion_Medium_EMP",
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: 300,
            CameraShakeOuterRadius: 3000),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_Effect_JumpMine_Stun_Triggered",
            AssetName: "DA_Effect_JumpMine_Stun_Triggered",
            DefaultSoundPath: "/Game/Pioneer/Audio/Gadgets/JoltMine/JoltMine_Triggered.JoltMine_Triggered",
            DefaultNiagaraPath: null,
            DefaultDecalMaterialPath: null,
            CameraShakeInnerRadius: null,
            CameraShakeOuterRadius: null),
    ];

    /// <summary>All four extracted <c>DA_PingInfo_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemDeployableBatchThreePingInfoDefinition> PingInfoAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/DA_PingInfo_JumpMine_Impulse",
            AssetName: "DA_PingInfo_JumpMine_Impulse",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            TitleKey: "ID_ITEMNAMES_DEPLOYABLES_JUMPMINE_IMPULSE",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Impulse/T_UI_Icon_JumpMine_Impulse.T_UI_Icon_JumpMine_Impulse",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.JumpMineImpulse"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/DA_PingInfo_JumpMine_StaminaDoT",
            AssetName: "DA_PingInfo_JumpMine_StaminaDoT",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            TitleKey: "ID_ITEMNAMES_DEPLOYABLES_JUMPMINE_STAMINADOT",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_StaminaDoT/T_UI_Icon_JumpMine_StaminaDoT.T_UI_Icon_JumpMine_StaminaDoT",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.GasMine"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/DA_PingInfo_JoltMine",
            AssetName: "DA_PingInfo_JoltMine",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables",
            TitleKey: "ID_ITEMNAMES_THROWABLES_JOLT_MINE",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/JumpMine_Stun/T_UI_Icon_JoltMine.T_UI_Icon_JoltMine",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.JoltMine"),
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/DA_PingInfo_LaserTrap_DoTGrenade",
            AssetName: "DA_PingInfo_LaserTrap_DoTGrenade",
            TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
            TitleKey: "ID_ITEMNAMES_DEPLOYABLES_LASERTRAP_DOTGRENADE",
            TitleSource: null,
            IconPath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/T_UI_Icon_LaserTrap_DoTGrenade_A.T_UI_Icon_LaserTrap_DoTGrenade_A",
            ObjectTag: null,
            DialogueTag: "DialogueBucketParameter.Item.LaserTrapFire"),
    ];

    /// <summary>All extracted <c>DA_Animation_Container_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemDeployableBatchThreeAnimationContainerDefinition> AnimationContainerAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/DA_Animation_Container_LaserTrap_DoTGrenade",
            AssetName: "DA_Animation_Container_LaserTrap_DoTGrenade",
            AnimationTag: "Animation.Item.Gadget.TwoHanded.Deployable",
            CombatLocomotionStyle: 1,
            RightHandItemShape: 2,
            RightHandItemSize: 6.8,
            LeftHandItemShape: 1,
            LeftHandItemSize: 4.2),
    ];
}
