namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A decoded gameplay effect attached to a gadget (<c>GE_*</c>), captured from the game archives.
/// </summary>
/// <param name="EffectClass">Object path of the gameplay effect class.</param>
/// <param name="DurationPolicy">Duration policy (for example, <c>Infinite</c>).</param>
/// <param name="DurationSeconds">Duration in seconds, or <see langword="null"/> when infinite or absent.</param>
/// <param name="PeriodSeconds">Seconds between periodic executions.</param>
/// <param name="ExecutePeriodicOnApplication">Whether the effect fires immediately upon application.</param>
/// <param name="PeriodInhibitionPolicy">Period inhibition policy (for example, <c>NeverReset</c>).</param>
/// <param name="IsPeriodic">Whether the effect executes periodically.</param>
/// <param name="GrantedTags">Gameplay tags granted while the effect is active.</param>
public sealed record GadgetEffectDefinition(
    string EffectClass,
    string DurationPolicy,
    double? DurationSeconds,
    double PeriodSeconds,
    bool ExecutePeriodicOnApplication,
    string PeriodInhibitionPolicy,
    bool IsPeriodic,
    IReadOnlyList<string> GrantedTags);

/// <summary>
/// Extracted catalog entry for the Tether Launcher's world-item anchor (<c>BP_WItem_TetherAnchor</c>).
/// Undecoded default-object fields remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="BlueprintPath">Package path of the anchor blueprint.</param>
/// <param name="ClassPath">Full class path of the anchor blueprint generated class.</param>
/// <param name="MaxHealth">Maximum health from <c>HealthWorldItemComponent_GEN_VARIABLE</c>.</param>
/// <param name="FriendlyFire">Whether friendly fire damages the anchor (<c>bFriendlyFire</c>).</param>
/// <param name="BreakLength">Tether break length from <c>TetherComponent.Config.BreakLength</c>.</param>
/// <param name="TimeToLiveSeconds">Anchor lifetime in seconds from <c>TetherComponent.Config.TimeToLive</c>.</param>
/// <param name="Springiness">Tether springiness from <c>TetherComponent.Config.Springiness</c>.</param>
/// <param name="HealthLossPerMetre">Health lost per metre from <c>TetherComponent.Config.HealthLossPerMetre</c>.</param>
/// <param name="EndACharacterSurfaceOffset">End-A character surface offset from <c>TetherComponent</c>.</param>
/// <param name="EndBCharacterSurfaceOffset">End-B character surface offset from <c>TetherComponent</c>.</param>
/// <param name="DefaultObjectDecoded">Whether the blueprint CDO itself decoded cleanly (<see langword="null"/> when undecoded).</param>
public sealed record TetherAnchorDefinition(
    string BlueprintPath,
    string ClassPath,
    double? MaxHealth,
    bool? FriendlyFire,
    double? BreakLength,
    double? TimeToLiveSeconds,
    double? Springiness,
    double? HealthLossPerMetre,
    double? EndACharacterSurfaceOffset,
    double? EndBCharacterSurfaceOffset,
    bool? DefaultObjectDecoded);

/// <summary>
/// Extracted catalog entry for a gadget from <c>DA_Item_*</c>, <c>BP_Item_*</c>, <c>BP_Actor_*</c>, <c>GA_*</c>, and
/// decoded <c>GE_*</c> assets. Any property not present or not decodable in the current extraction is explicitly
/// <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_*</c>).</param>
/// <param name="ItemClass">Full class path of the item blueprint (<c>BP_Item_*</c> / <c>BP_Gadget_*</c>).</param>
/// <param name="ItemActorClass">Full class path of the item actor blueprint (<c>BP_Actor_*</c> / <c>BP_ItemActor_*</c>).</param>
/// <param name="DefaultPickupMesh">Object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="DialogueObjectTag">Dialogue object tag from <c>DA_Item_*</c>.</param>
/// <param name="Weight">Item weight from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value from <c>DA_Item_*</c>.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeToItemsSeconds">Unequip-to-items time in seconds from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedOnUse">Durability consumed per single use, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedPerSecondWhileUsed">Durability drained per second during primary use, or <see langword="null"/> when omitted.</param>
/// <param name="DurabilityConsumedPerSecondWhileSecondaryUsed">Durability drained per second during secondary use, or <see langword="null"/> when omitted.</param>
/// <param name="EnablesZoom">Whether <c>bEnablesZoom</c> is set on <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="EnablesPrediction">Whether <c>bEnablesPrediction</c> is set on <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DevelopmentAvailability">Raw <c>DevelopmentAvailability</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="ReleaseTag">Release tag from <c>DA_Item_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="DropTags">Drop tags from <c>DA_Item_*</c>.</param>
/// <param name="DisplayTags">HUD display tags from <c>DA_Item_*</c>.</param>
/// <param name="InventoryItemTypeTags">Inventory item type tags from <c>DA_Item_*</c>.</param>
/// <param name="QuestTags">Quest tags from <c>DA_Item_*</c>.</param>
/// <param name="OnUsePositionSource">Raw <c>OnUseEffect.PositionSource</c>, or <see langword="null"/> when omitted.</param>
/// <param name="OnUseEffectDataAsset">Object path of <c>OnUseEffect.EffectDataAsset</c>, or <see langword="null"/> when omitted.</param>
/// <param name="OnUseEndedEffectDataAsset">Object path of <c>OnUseEffect.UseEndedEffectDataAsset</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ActivationCost">Activation energy cost from the item blueprint, or <see langword="null"/> when undecoded/omitted.</param>
/// <param name="FailedAttemptActivationCostFraction">Fraction of activation cost charged on failed attempt, or <see langword="null"/> when omitted.</param>
/// <param name="DestroyWhenConsumed">Whether the item is destroyed when consumed, or <see langword="null"/> when undecoded/omitted.</param>
/// <param name="EnableChargeTimer">Whether the charge timer is enabled (<c>bEnableChargeTimer</c>), or <see langword="null"/> when omitted.</param>
/// <param name="ChargeTimerDurationSeconds">Charge timer duration in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="BaseCameraZoomTimeSeconds">Base camera zoom time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="WalkOnSecondaryUse">Whether secondary use forces walking (<c>bWalkOnSecondaryUse</c>), or <see langword="null"/> when omitted.</param>
/// <param name="BlockSprintAfterPrimaryUseDurationSeconds">Duration sprint is blocked after primary use, or <see langword="null"/> when omitted.</param>
/// <param name="SprayCollisionScale">Spray collision scale from <c>BP_Item_SprayCan_Fire</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ForwardSprayOffset">Forward spray offset vector (X, Y, Z) from <c>BP_ItemActor_SprayCan_Fire</c>, or <see langword="null"/> when omitted.</param>
/// <param name="ScaleOnEquip">Whether the actor scales on equip (<c>bScaleOnEquip</c>), or <see langword="null"/> when undecoded/omitted.</param>
/// <param name="GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds">Maximum expected time before error from <c>GA_*</c>, or <see langword="null"/> when omitted.</param>
/// <param name="Effects">Decoded gameplay effects (<c>GE_*</c>), or <see langword="null"/> when none were decoded.</param>
/// <param name="UndecodedEffectPaths">Package paths of <c>GE_*</c> assets that could not be decoded.</param>
/// <param name="TetherAnchor">Extracted tether anchor world-item definition, or <see langword="null"/> for non-tether gadgets.</param>
public sealed record GadgetBatchTwoEntry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    string DialogueObjectTag,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    double? UnequipTimeToItemsSeconds,
    double? DurabilityConsumedOnUse,
    double? DurabilityConsumedPerSecondWhileUsed,
    double? DurabilityConsumedPerSecondWhileSecondaryUsed,
    bool? EnablesZoom,
    bool? EnablesPrediction,
    int? DevelopmentAvailability,
    string? ReleaseTag,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string> DisplayTags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string> QuestTags,
    int? OnUsePositionSource,
    string? OnUseEffectDataAsset,
    string? OnUseEndedEffectDataAsset,
    double? ActivationCost,
    double? FailedAttemptActivationCostFraction,
    bool? DestroyWhenConsumed,
    bool? EnableChargeTimer,
    double? ChargeTimerDurationSeconds,
    double? BaseCameraZoomTimeSeconds,
    bool? WalkOnSecondaryUse,
    double? BlockSprintAfterPrimaryUseDurationSeconds,
    double? SprayCollisionScale,
    (double X, double Y, double Z)? ForwardSprayOffset,
    bool? ScaleOnEquip,
    double? GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds,
    IReadOnlyList<GadgetEffectDefinition>? Effects,
    IReadOnlyList<string> UndecodedEffectPaths,
    TetherAnchorDefinition? TetherAnchor);

/// <summary>
/// Verified catalog definitions for extracted gadgets (batch 2).
/// </summary>
public static class GadgetsBatchTwoCatalog
{
    /// <summary>Photoelectric Cloak (<c>DA_Item_ARCFriendifierGadgetV2</c>).</summary>
    public static GadgetBatchTwoEntry PhotoelectricCloak { get; } = new GadgetBatchTwoEntry(
        AssetKey: "ARCFriendifierGadgetV2",
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/DA_Item_ARCFriendifierGadgetV2",
        ItemClass: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/BP_Gadget_ARCFriendifierV2.BP_Gadget_ARCFriendifierV2_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/BP_Actor_ARCFriendifierV2.BP_Actor_ARCFriendifierV2_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/SM_ARCFriendifier_01_A.SM_ARCFriendifier_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.PhotoelectricCloak",
        Weight: 3.0,
        ItemCategory: 9,
        Purpose: 1,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: 0.00115,
        DurabilityConsumedPerSecondWhileSecondaryUsed: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        DevelopmentAvailability: 2,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Type.Equipment.Gadget"],
        DisplayTags: [],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        QuestTags: [],
        OnUsePositionSource: 5,
        OnUseEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ARCFriendifier_Use.DA_ARCFriendifier_Use",
        OnUseEndedEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_ARCFriendifier_EndUse.DA_ARCFriendifier_EndUse",
        ActivationCost: null,
        FailedAttemptActivationCostFraction: null,
        DestroyWhenConsumed: null,
        EnableChargeTimer: null,
        ChargeTimerDurationSeconds: null,
        BaseCameraZoomTimeSeconds: null,
        WalkOnSecondaryUse: null,
        BlockSprintAfterPrimaryUseDurationSeconds: null,
        SprayCollisionScale: null,
        ForwardSprayOffset: null,
        ScaleOnEquip: null,
        GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds: 60.0,
        Effects: null,
        UndecodedEffectPaths: ["/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/GE_ContinuousPowerDrain_ARCFriendifierV2"],
        TetherAnchor: null);

    /// <summary>Powered Descender (<c>DA_Item_PoweredDescender</c>).</summary>
    public static GadgetBatchTwoEntry PoweredDescender { get; } = new GadgetBatchTwoEntry(
        AssetKey: "PoweredDescender",
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/PoweredDescender/DA_Item_PoweredDescender",
        ItemClass: "/Game/Pioneer/Items/Gadgets/PoweredDescender/BP_Gadget_PoweredDescender.BP_Gadget_PoweredDescender_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/PoweredDescender/BP_Actor_PoweredDescender.BP_Actor_PoweredDescender_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/PoweredDescender/SM_PoweredDescender_01_A.SM_PoweredDescender_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.PoweredDescender",
        Weight: 5.0,
        ItemCategory: 9,
        Purpose: 1,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: 0.005,
        DurabilityConsumedPerSecondWhileSecondaryUsed: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        DevelopmentAvailability: 2,
        ReleaseTag: "Online.Release.1.26",
        DropTags: ["Item.Drop.Type.Equipment.Gadget.Traversal"],
        DisplayTags: [],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        QuestTags: [],
        OnUsePositionSource: 5,
        OnUseEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_PoweredDescender_Start.DA_PoweredDescender_Start",
        OnUseEndedEffectDataAsset: "/Game/Pioneer/Effects/DataAssets/Items/DA_PoweredDescender_Stop.DA_PoweredDescender_Stop",
        ActivationCost: null,
        FailedAttemptActivationCostFraction: null,
        DestroyWhenConsumed: null,
        EnableChargeTimer: null,
        ChargeTimerDurationSeconds: null,
        BaseCameraZoomTimeSeconds: null,
        WalkOnSecondaryUse: null,
        BlockSprintAfterPrimaryUseDurationSeconds: null,
        SprayCollisionScale: null,
        ForwardSprayOffset: null,
        ScaleOnEquip: true,
        GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds: null,
        Effects: null,
        UndecodedEffectPaths: [],
        TetherAnchor: null);

    /// <summary>Flame Spray (<c>DA_Item_SprayCan_Fire</c>).</summary>
    public static GadgetBatchTwoEntry FlameSpray { get; } = new GadgetBatchTwoEntry(
        AssetKey: "SprayCan_Fire",
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/DA_Item_SprayCan_Fire",
        ItemClass: "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/BP_Item_SprayCan_Fire.BP_Item_SprayCan_Fire_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/BP_ItemActor_SprayCan_Fire.BP_ItemActor_SprayCan_Fire_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/SM_SprayCan_Fire_01_A.SM_SprayCan_Fire_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.FlameSpray",
        Weight: 1.0,
        ItemCategory: 9,
        Purpose: null,
        EquipTimeSeconds: 0.2,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: null,
        DurabilityConsumedPerSecondWhileUsed: 0.05,
        DurabilityConsumedPerSecondWhileSecondaryUsed: 0.10000000149011612,
        EnablesZoom: null,
        EnablesPrediction: null,
        DevelopmentAvailability: 2,
        ReleaseTag: "Online.Release.Base",
        DropTags: ["Item.Drop.Category.Area.Raider"],
        DisplayTags: ["UI.HUD.Durability"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        QuestTags: ["Quest.Groups.Items.FireDamageItems"],
        OnUsePositionSource: 3,
        OnUseEffectDataAsset: "/Game/Pioneer/Audio/Gadgets/FireSpray/DA_FireSpray_Use.DA_FireSpray_Use",
        OnUseEndedEffectDataAsset: "/Game/Pioneer/Audio/Gadgets/FireSpray/DA_FireSpray_EndUse.DA_FireSpray_EndUse",
        ActivationCost: null,
        FailedAttemptActivationCostFraction: null,
        DestroyWhenConsumed: false,
        EnableChargeTimer: null,
        ChargeTimerDurationSeconds: null,
        BaseCameraZoomTimeSeconds: null,
        WalkOnSecondaryUse: null,
        BlockSprintAfterPrimaryUseDurationSeconds: null,
        SprayCollisionScale: 4.5,
        ForwardSprayOffset: (10.0, 0.0, 8.5),
        ScaleOnEquip: null,
        GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds: null,
        Effects:
        [
            new GadgetEffectDefinition(
                EffectClass: "/Game/Pioneer/Items/Gadgets/SprayCan_Fire/GE_SprayCan_Fire.GE_SprayCan_Fire_C",
                DurationPolicy: "Infinite",
                DurationSeconds: null,
                PeriodSeconds: 0.10000000149011612,
                ExecutePeriodicOnApplication: true,
                PeriodInhibitionPolicy: "NeverReset",
                IsPeriodic: true,
                GrantedTags: ["Status.Burning"]),
        ],
        UndecodedEffectPaths: [],
        TetherAnchor: null);

    /// <summary>Tether Launcher (<c>DA_Item_TetherGun</c>) and its anchor world item (<c>BP_WItem_TetherAnchor</c>).</summary>
    public static GadgetBatchTwoEntry TetherLauncher { get; } = new GadgetBatchTwoEntry(
        AssetKey: "TetherGun",
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/TetherGun/DA_Item_TetherGun",
        ItemClass: "/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_Item_TetherLauncher.BP_Item_TetherLauncher_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_Actor_TetherLauncher.BP_Actor_TetherLauncher_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/TetherGun/SM_TetherGun_01_A.SM_TetherGun_01_A",
        DialogueObjectTag: "DialogueBucketParameter.Item.TetherLauncher",
        Weight: 5.0,
        ItemCategory: 9,
        Purpose: 2,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: 0.03,
        DurabilityConsumedPerSecondWhileUsed: null,
        DurabilityConsumedPerSecondWhileSecondaryUsed: null,
        EnablesZoom: true,
        EnablesPrediction: true,
        DevelopmentAvailability: 2,
        ReleaseTag: "Online.Release.2.0",
        DropTags: ["Item.Drop.Type.Equipment.Gadget"],
        DisplayTags: ["UI.Crosshair.TetherLauncher"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        QuestTags: [],
        OnUsePositionSource: null,
        OnUseEffectDataAsset: null,
        OnUseEndedEffectDataAsset: null,
        ActivationCost: 55.0,
        FailedAttemptActivationCostFraction: 0.3,
        DestroyWhenConsumed: false,
        EnableChargeTimer: null,
        ChargeTimerDurationSeconds: 1.0,
        BaseCameraZoomTimeSeconds: 0.2,
        WalkOnSecondaryUse: true,
        BlockSprintAfterPrimaryUseDurationSeconds: null,
        SprayCollisionScale: null,
        ForwardSprayOffset: null,
        ScaleOnEquip: null,
        GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds: null,
        Effects: null,
        UndecodedEffectPaths: [],
        TetherAnchor: new TetherAnchorDefinition(
            BlueprintPath: "/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_WItem_TetherAnchor",
            ClassPath: "/Game/Pioneer/Items/Gadgets/TetherGun/Launcher/BP_WItem_TetherAnchor.BP_WItem_TetherAnchor_C",
            MaxHealth: 10.0,
            FriendlyFire: true,
            BreakLength: 1000.0,
            TimeToLiveSeconds: 10.0,
            Springiness: 2.0,
            HealthLossPerMetre: 17.0,
            EndACharacterSurfaceOffset: -6.0,
            EndBCharacterSurfaceOffset: -10.0,
            DefaultObjectDecoded: null));

    /// <summary>Grappling Hook (<c>DA_Item_GrapplingHook</c>).</summary>
    public static GadgetBatchTwoEntry GrapplingHook { get; } = new GadgetBatchTwoEntry(
        AssetKey: "GrapplingHook",
        DataAssetPath: "/Game/Pioneer/Items/Gadgets/GrapplingHook/DA_Item_GrapplingHook",
        ItemClass: "/Game/Pioneer/Items/Gadgets/GrapplingHook/BP_Item_Gadget_GrapplingHook.BP_Item_Gadget_GrapplingHook_C",
        ItemActorClass: "/Game/Pioneer/Items/Gadgets/GrapplingHook/BP_Actor_GrapplingHook.BP_Actor_GrapplingHook_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Gadgets/GrapplingHook/SM_GrapplingHook_01_DropItem.SM_GrapplingHook_01_DropItem",
        DialogueObjectTag: "DialogueBucketParameter.Item.GrapplingHook",
        Weight: 5.0,
        ItemCategory: 9,
        Purpose: 2,
        EquipTimeSeconds: 0.35,
        UnequipTimeSeconds: 0.2,
        UnequipTimeToItemsSeconds: 0.2,
        DurabilityConsumedOnUse: 0.02,
        DurabilityConsumedPerSecondWhileUsed: null,
        DurabilityConsumedPerSecondWhileSecondaryUsed: null,
        EnablesZoom: null,
        EnablesPrediction: null,
        DevelopmentAvailability: 2,
        ReleaseTag: "Online.Release.2.0",
        DropTags: [],
        DisplayTags: ["UI.Crosshair.Snaphook"],
        InventoryItemTypeTags: ["Inventory.ItemType.Gadget"],
        QuestTags: [],
        OnUsePositionSource: null,
        OnUseEffectDataAsset: null,
        OnUseEndedEffectDataAsset: null,
        ActivationCost: 0.0,
        FailedAttemptActivationCostFraction: null,
        DestroyWhenConsumed: false,
        EnableChargeTimer: true,
        ChargeTimerDurationSeconds: 5.0,
        BaseCameraZoomTimeSeconds: null,
        WalkOnSecondaryUse: null,
        BlockSprintAfterPrimaryUseDurationSeconds: 0.425,
        SprayCollisionScale: null,
        ForwardSprayOffset: null,
        ScaleOnEquip: null,
        GrantedAbilityMaximumExpectedTimeBeforeErrorSeconds: null,
        Effects: null,
        UndecodedEffectPaths: [],
        TetherAnchor: null);

    /// <summary>All five extracted gadgets in this catalog batch.</summary>
    public static IReadOnlyList<GadgetBatchTwoEntry> All { get; } =
    [
        PhotoelectricCloak,
        PoweredDescender,
        FlameSpray,
        TetherLauncher,
        GrapplingHook,
    ];
}
