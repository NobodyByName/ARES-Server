namespace Ares.Raid.World.Actors;

/// <summary>Server trigger definition extracted from a deployable world-item blueprint (<c>ServerTriggers</c>).</summary>
/// <param name="Name">Optional trigger name (<c>OptionalName</c>).</param>
/// <param name="TriggerType">Raw <c>TriggerType</c> enum value from the blueprint export.</param>
/// <param name="DelaySeconds">Trigger delay in seconds (<c>WithDelay</c>).</param>
/// <param name="DestroyItem">Whether the trigger destroys the actor (<c>bDestroyItem</c>).</param>
/// <param name="RequiredTags">Gameplay tags required for the trigger to fire (<c>RequiredTags</c>).</param>
/// <param name="TagsToAdd">Gameplay tags applied when the trigger fires (<c>TagsToAdd</c>).</param>
/// <param name="NextTriggers">Manual triggers chained after this one (<c>OtherManualTriggersToRun</c>).</param>
public sealed record DeployableTrapTriggerStep(
    string Name,
    int TriggerType,
    double DelaySeconds,
    bool DestroyItem,
    IReadOnlyList<string> RequiredTags,
    IReadOnlyList<string> TagsToAdd,
    IReadOnlyList<string> NextTriggers);

/// <summary>Verified <c>HealthWorldItemComponent</c> properties extracted from a deployable blueprint.</summary>
/// <param name="MaxHealth">Maximum health (<c>MaxHealth</c>).</param>
/// <param name="FriendlyFire">Whether friendly fire damages the item (<c>bFriendlyFire</c>), or null when absent.</param>
public sealed record DeployableTrapHealthSpec(
    double MaxHealth,
    bool? FriendlyFire = null);

/// <summary>Verified deployable placement strategy properties extracted from <c>BP_DeployablePlacement_*</c>.</summary>
/// <param name="AlignToSurface">Whether placement aligns to the surface normal (<c>bAlignToSurface</c>).</param>
/// <param name="AlignForwardWithCamera">Whether placement aligns forward with the camera (<c>bAlignForwardWithCamera</c>).</param>
/// <param name="LevelSurfacesOnly">Whether placement is restricted to level surfaces (<c>bLevelSurfacesOnly</c>).</param>
/// <param name="GroundTraceDistance">Ground trace distance in centimetres (<c>GroundTraceDistance</c>), or null when absent.</param>
/// <param name="BlockedPlacementClasses">Class paths that block placement (<c>BlockedPlacementClasses</c>).</param>
public sealed record DeployablePlacementSpec(
    bool AlignToSurface,
    bool AlignForwardWithCamera,
    bool LevelSurfacesOnly,
    double? GroundTraceDistance,
    IReadOnlyList<string> BlockedPlacementClasses);

/// <summary>Verified <c>SpawnWorldItemComponent</c> properties extracted from a laser-trap blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that spawns the grenade (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="PositionComponentName">Component name used as the spawn origin (<c>Server_PositionComponentName</c>).</param>
/// <param name="SpawnWithSimulatedPhysicsEnabled">Whether the spawned item simulates physics (<c>bSpawnWithSimulatedPhysicsEnabled</c>).</param>
public sealed record DeployableSpawnSpec(
    string ActivationTriggerName,
    string PositionComponentName,
    bool SpawnWithSimulatedPhysicsEnabled);

/// <summary>Verified <c>BP_Item_Zipline</c> and <c>BP_ItemActor_Zipline</c> placement/equip properties.</summary>
/// <param name="MaxDistanceFromPlayerToPlace">Maximum distance from the player to place an anchor (<c>MaxDistanceFromPlayerToPlace</c>).</param>
/// <param name="MinDistance">Minimum zipline anchor span (<c>ZiplinesDistanceLimit.Min</c>).</param>
/// <param name="MaxDistance">Maximum zipline anchor span (<c>ZiplinesDistanceLimit.Max</c>).</param>
/// <param name="ScaleOnEquip">Whether the item actor scales on equip (<c>bScaleOnEquip</c>).</param>
/// <param name="StartScale">Initial equip scale (<c>StartScale</c>).</param>
/// <param name="ScaleTimeHorizonSeconds">Scale interpolation duration in seconds (<c>ScaleTimeHorizon</c>).</param>
public sealed record ZiplineDeploySpec(
    double MaxDistanceFromPlayerToPlace,
    double MinDistance,
    double MaxDistance,
    bool ScaleOnEquip,
    double StartScale,
    double ScaleTimeHorizonSeconds);

/// <summary>
/// Verified definition for Tesla Coil, LaserTrap variants, or Zipline derived solely from extracted
/// properties in <c>next-batch-traps-deployables.json</c>. Absent/undecoded fields remain explicitly null.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name.</param>
/// <param name="DialogueObjectTag">Dialogue object tag (<c>DialogueObjectTag.TagName</c>).</param>
/// <param name="ItemClassPath">Item blueprint class path (<c>ItemClass</c>).</param>
/// <param name="ItemActorClassPath">Item actor blueprint class path (<c>ItemActorClass</c>).</param>
/// <param name="ReleaseTag">Release tag (<c>Tags</c>).</param>
/// <param name="Weight">Extracted item weight (<c>Weight</c>).</param>
/// <param name="ItemCategory">Raw <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Raw <c>Purpose</c> enum value.</param>
/// <param name="EquipTimeSeconds">Extracted equip time (<c>EquipTime</c>).</param>
/// <param name="UnequipTimeSeconds">Extracted unequip time (<c>UnequipTimeToItems</c>).</param>
/// <param name="ReEquipTimeSeconds">Extracted re-equip time (<c>ReEquipTimeFromItem</c>).</param>
/// <param name="ConsumedOnUse">Whether the item is consumed on use (<c>bConsumedOnUse</c>).</param>
/// <param name="MaxStackCount">Extracted maximum stack count (<c>MaxStackCount</c>).</param>
/// <param name="ContextActionKey">Primary context action string-table key.</param>
/// <param name="DropTags">Drop tags (<c>DropTags</c>).</param>
/// <param name="QuestTags">Quest group tags (<c>QuestTags</c>), or null when absent.</param>
/// <param name="OnUseEffectPath">On-use effect data-asset path, or null when absent.</param>
/// <param name="DeployRange">Verified <c>DeployRange</c> in centimetres, or null when absent.</param>
/// <param name="DeploymentTimeSeconds">Verified <c>DeploymentTime</c> in seconds, or null when absent.</param>
/// <param name="DeploymentLocationMaxDivergence">Verified <c>DeploymentLocationMaxDivergence</c>, or null when absent.</param>
/// <param name="ChargeTimerDurationSeconds">Verified <c>ChargeTimerDuration</c> in seconds, or null when absent.</param>
/// <param name="UsePreviewMesh">Verified <c>bUsePreviewMesh</c>, or null when absent.</param>
/// <param name="WalkOnPrimaryUse">Verified <c>bWalkOnPrimaryUse</c>, or null when absent.</param>
/// <param name="AllowAttachingGoOffables">Verified <c>bAllowAttachingGoOffables</c>, or null when absent.</param>
/// <param name="ArmingTimeSeconds">Verified <c>ArmingTime</c> in seconds, or null when absent.</param>
/// <param name="EffectApplicationIntervalSeconds">Verified <c>EffectApplicationInterval</c> in seconds, or null when absent.</param>
/// <param name="ShouldTargetOwner">Verified <c>bShouldTargetOwner</c>, or null when absent.</param>
/// <param name="SelfDamagePerZap">Verified <c>SelfDamagePerZap</c>, or null when absent.</param>
/// <param name="ZapRadius">Verified <c>GETT_EmitterTrap_TeslaCoil.Radius</c>, or null when absent.</param>
/// <param name="SelfDamageAffectedByOcclusion">Verified <c>GETT_TeslaCoilSelfDamage.bAffectedByOcclusion</c>, or null when absent.</param>
/// <param name="CanDamageInstigator">Verified <c>DamageWorldItemComponent.bServer_CanDamageInstigator</c>, or null when absent.</param>
/// <param name="Placement">Verified placement strategy properties, or null when absent.</param>
/// <param name="Health">Verified health component properties, or null when absent.</param>
/// <param name="SpawnOnTrigger">Verified spawn-on-trigger component properties, or null when absent.</param>
/// <param name="ZiplineDeploy">Verified zipline placement/equip properties, or null when absent.</param>
/// <param name="ServerTriggers">Verified <c>ServerTriggers</c> sequence, or null when absent.</param>
public sealed record TrapTeslaZiplineDefinition(
    string TechnicalName,
    string DialogueObjectTag,
    string ItemClassPath,
    string ItemActorClassPath,
    string ReleaseTag,
    double Weight,
    int ItemCategory,
    int Purpose,
    double EquipTimeSeconds,
    double UnequipTimeSeconds,
    double ReEquipTimeSeconds,
    bool ConsumedOnUse,
    int MaxStackCount,
    string ContextActionKey,
    IReadOnlyList<string> DropTags,
    IReadOnlyList<string>? QuestTags = null,
    string? OnUseEffectPath = null,
    double? DeployRange = null,
    double? DeploymentTimeSeconds = null,
    double? DeploymentLocationMaxDivergence = null,
    double? ChargeTimerDurationSeconds = null,
    bool? UsePreviewMesh = null,
    bool? WalkOnPrimaryUse = null,
    bool? AllowAttachingGoOffables = null,
    double? ArmingTimeSeconds = null,
    double? EffectApplicationIntervalSeconds = null,
    bool? ShouldTargetOwner = null,
    double? SelfDamagePerZap = null,
    double? ZapRadius = null,
    bool? SelfDamageAffectedByOcclusion = null,
    bool? CanDamageInstigator = null,
    DeployablePlacementSpec? Placement = null,
    DeployableTrapHealthSpec? Health = null,
    DeployableSpawnSpec? SpawnOnTrigger = null,
    ZiplineDeploySpec? ZiplineDeploy = null,
    IReadOnlyList<DeployableTrapTriggerStep>? ServerTriggers = null);

/// <summary>
/// Registry of extracted Tesla Coil, LaserTrap variants, and Zipline definitions from
/// <c>next-batch-traps-deployables.json</c>. Absent/undecoded properties remain explicitly null.
/// </summary>
public static class TrapTeslaZiplineCatalog
{
    private const string TeslaCoilTechnicalName = "DA_Item_EmitterTrap_TeslaCoil";
    private const string LaserTrapDoTGrenadeTechnicalName = "DA_Item_LaserTrap_DoTGrenade";
    private const string LaserTrapSmokeGrenadeTechnicalName = "DA_Item_LaserTrap_SmokeGrenade";
    private const string LaserTrapStaminaDoTTechnicalName = "DA_Item_LaserTrap_StaminaDoT";
    private const string LaserTrapThrowableDecoyTechnicalName = "DA_Item_LaserTrap_ThrowableDecoy";
    private const string ZiplineTechnicalName = "DA_Item_Zipline";

    private static readonly string[] s_sharedBlockedPlacementClasses =
    [
        "/Script/Angelscript.Pickup",
        "/Script/EmbarkCharacter.EmbarkCharacterBase",
        "/Script/Angelscript.CarryableBase",
        "/Script/Angelscript.LandedExtractor",
    ];

    /// <summary>Shared placement spec from <c>BP_DeployablePlacement_LaserTrap_Base</c>.</summary>
    public static DeployablePlacementSpec LaserTrapBasePlacement { get; } = new(
        AlignToSurface: true,
        AlignForwardWithCamera: true,
        LevelSurfacesOnly: false,
        GroundTraceDistance: null,
        BlockedPlacementClasses: s_sharedBlockedPlacementClasses);

    /// <summary>Shared spawn-on-trigger spec used by all four LaserTrap variants.</summary>
    private static readonly DeployableSpawnSpec s_laserTrapSpawnSpec = new(
        ActivationTriggerName: "OnTriggered_Server",
        PositionComponentName: "Grenade",
        SpawnWithSimulatedPhysicsEnabled: true);

    /// <summary>Extracted definition for Surge Coil (<c>DA_Item_EmitterTrap_TeslaCoil</c>).</summary>
    public static TrapTeslaZiplineDefinition TeslaCoil { get; } = new(
        TechnicalName: TeslaCoilTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.SurgeCoil",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/BP_Item_EmitterTrap_TeslaCoil.BP_Item_EmitterTrap_TeslaCoil_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/EmitterTrap_TeslaCoil_01/BP_ItemActor_EmitterTrap_TeslaCoil.BP_ItemActor_EmitterTrap_TeslaCoil_C",
        ReleaseTag: "Online.Release.1.22",
        Weight: 0.4,
        ItemCategory: 7,
        Purpose: 4,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_DEPLOY",
        DropTags: ["Item.Drop.Type.Consumable.Deployable", "Item.Drop.Tier.High"],
        QuestTags: ["Quest.Groups.Items.Deployable.AllTrapsAndMines"],
        DeployRange: 300,
        DeploymentTimeSeconds: 1,
        DeploymentLocationMaxDivergence: 100,
        UsePreviewMesh: true,
        WalkOnPrimaryUse: true,
        ArmingTimeSeconds: 3,
        EffectApplicationIntervalSeconds: 0.5,
        ShouldTargetOwner: true,
        SelfDamagePerZap: 1,
        ZapRadius: 50,
        SelfDamageAffectedByOcclusion: false,
        CanDamageInstigator: true,
        Placement: new DeployablePlacementSpec(
            AlignToSurface: true,
            AlignForwardWithCamera: true,
            LevelSurfacesOnly: false,
            GroundTraceDistance: 300,
            BlockedPlacementClasses: s_sharedBlockedPlacementClasses),
        Health: new DeployableTrapHealthSpec(MaxHealth: 40, FriendlyFire: true),
        ServerTriggers:
        [
            new DeployableTrapTriggerStep("OnHealthDepleted_Server", TriggerType: 3, DelaySeconds: 0, DestroyItem: false, ["WorldItem.Status.Dead"], [], ["DestroyActor_Server"]),
            new DeployableTrapTriggerStep("DestroyActor_Server", TriggerType: 2, DelaySeconds: 0.1, DestroyItem: true, [], [], []),
            new DeployableTrapTriggerStep("OnDisarmed", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, [], ["WorldItem.Status.Disarmed"], []),
        ]);

    /// <summary>Extracted definition for Blaze Grenade Trap (<c>DA_Item_LaserTrap_DoTGrenade</c>).</summary>
    public static TrapTeslaZiplineDefinition LaserTrapDoTGrenade { get; } = new(
        TechnicalName: LaserTrapDoTGrenadeTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.LaserTrapFire",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/BP_Item_LaserTrap_DoTGrenade.BP_Item_LaserTrap_DoTGrenade_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_DoTGrenade/BP_Actor_LaserTrap_DoTGrenade.BP_Actor_LaserTrap_DoTGrenade_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.3,
        ItemCategory: 7,
        Purpose: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_DEPLOY",
        DropTags: ["Item.Drop.Type.Consumable.Deployable"],
        QuestTags: ["Quest.Groups.Items.Deployable.AllTrapsAndMines", "Quest.Groups.Items.FireDamageItems"],
        DeployRange: 500,
        DeploymentTimeSeconds: 1,
        DeploymentLocationMaxDivergence: 100,
        UsePreviewMesh: true,
        AllowAttachingGoOffables: false,
        Placement: LaserTrapBasePlacement,
        Health: new DeployableTrapHealthSpec(MaxHealth: 5),
        SpawnOnTrigger: s_laserTrapSpawnSpec);

    /// <summary>Extracted definition for Smoke Grenade Trap (<c>DA_Item_LaserTrap_SmokeGrenade</c>).</summary>
    public static TrapTeslaZiplineDefinition LaserTrapSmokeGrenade { get; } = new(
        TechnicalName: LaserTrapSmokeGrenadeTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.LaserTrapSmoke",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/BP_Item_LaserTrap_SmokeGrenade.BP_Item_LaserTrap_SmokeGrenade_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_SmokeGrenade/BP_Actor_LaserTrap_SmokeGrenade.BP_Actor_LaserTrap_SmokeGrenade_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.3,
        ItemCategory: 7,
        Purpose: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_DEPLOY",
        DropTags: ["Item.Drop.Type.Consumable.Deployable"],
        QuestTags: ["Quest.Groups.Items.Deployable.AllTrapsAndMines"],
        DeployRange: 500,
        DeploymentTimeSeconds: 1,
        DeploymentLocationMaxDivergence: 100,
        UsePreviewMesh: true,
        AllowAttachingGoOffables: false,
        Placement: LaserTrapBasePlacement,
        Health: new DeployableTrapHealthSpec(MaxHealth: 5),
        SpawnOnTrigger: s_laserTrapSpawnSpec);

    /// <summary>Extracted definition for Gas Grenade Trap (<c>DA_Item_LaserTrap_StaminaDoT</c>).</summary>
    public static TrapTeslaZiplineDefinition LaserTrapStaminaDoT { get; } = new(
        TechnicalName: LaserTrapStaminaDoTTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.LaserTrapGas",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/BP_Item_LaserTrap_StaminaDoT.BP_Item_LaserTrap_StaminaDoT_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_StaminaDoT/BP_Actor_LaserTrap_StaminaDoT.BP_Actor_LaserTrap_StaminaDoT_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.25,
        ItemCategory: 7,
        Purpose: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_DEPLOY",
        DropTags: ["Item.Drop.Type.Consumable.Deployable"],
        QuestTags: ["Quest.Groups.Items.Deployable.AllTrapsAndMines"],
        DeployRange: 500,
        DeploymentTimeSeconds: 1,
        DeploymentLocationMaxDivergence: 100,
        UsePreviewMesh: true,
        AllowAttachingGoOffables: false,
        Placement: LaserTrapBasePlacement,
        Health: new DeployableTrapHealthSpec(MaxHealth: 5),
        SpawnOnTrigger: s_laserTrapSpawnSpec);

    /// <summary>Extracted definition for Lure Grenade Trap (<c>DA_Item_LaserTrap_ThrowableDecoy</c>).</summary>
    public static TrapTeslaZiplineDefinition LaserTrapThrowableDecoy { get; } = new(
        TechnicalName: LaserTrapThrowableDecoyTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.LaserTrapLure",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/BP_Item_LaserTrap_ThrowableDecoy.BP_Item_LaserTrap_ThrowableDecoy_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/LaserTrap_ThrowableDecoy/BP_Actor_LaserTrap_ThrowableDecoy.BP_Actor_LaserTrap_ThrowableDecoy_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.25,
        ItemCategory: 7,
        Purpose: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_DEPLOY",
        DropTags: ["Item.Drop.Type.Consumable.Deployable"],
        QuestTags: ["Quest.Groups.Items.Deployable.LaserTrap.Decoy", "Quest.Groups.Items.Deployable.AllTrapsAndMines"],
        DeployRange: 500,
        DeploymentTimeSeconds: 1,
        DeploymentLocationMaxDivergence: 100,
        UsePreviewMesh: true,
        AllowAttachingGoOffables: false,
        Placement: LaserTrapBasePlacement,
        Health: new DeployableTrapHealthSpec(MaxHealth: 5),
        SpawnOnTrigger: s_laserTrapSpawnSpec);

    /// <summary>Extracted definition for Zipline (<c>DA_Item_Zipline</c>).</summary>
    public static TrapTeslaZiplineDefinition Zipline { get; } = new(
        TechnicalName: ZiplineTechnicalName,
        DialogueObjectTag: "DialogueBucketParameter.Item.Zipline",
        ItemClassPath: "/Game/Pioneer/Items/Deployables/Zipline/BP_Item_Zipline.BP_Item_Zipline_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/Zipline/BP_ItemActor_Zipline.BP_ItemActor_Zipline_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.4,
        ItemCategory: 7,
        Purpose: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        ContextActionKey: "ID_INGAMEINTERACTIONS_PLACE_FAR_ANCHOR",
        DropTags: ["Item.Drop.Type.Consumable.Deployable.Traversal", "Item.Drop.Tier.Mid"],
        OnUseEffectPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_ItemDeploymentMarker.DA_ItemDeploymentMarker",
        ChargeTimerDurationSeconds: 3,
        ZiplineDeploy: new ZiplineDeploySpec(
            MaxDistanceFromPlayerToPlace: 6000,
            MinDistance: 500,
            MaxDistance: 6000,
            ScaleOnEquip: true,
            StartScale: 0.3,
            ScaleTimeHorizonSeconds: 0.5));

    /// <summary>All six extracted Tesla Coil, LaserTrap, and Zipline definitions keyed by technical name.</summary>
    public static IReadOnlyDictionary<string, TrapTeslaZiplineDefinition> All { get; } =
        new Dictionary<string, TrapTeslaZiplineDefinition>(StringComparer.Ordinal)
        {
            [TeslaCoilTechnicalName] = TeslaCoil,
            [LaserTrapDoTGrenadeTechnicalName] = LaserTrapDoTGrenade,
            [LaserTrapSmokeGrenadeTechnicalName] = LaserTrapSmokeGrenade,
            [LaserTrapStaminaDoTTechnicalName] = LaserTrapStaminaDoT,
            [LaserTrapThrowableDecoyTechnicalName] = LaserTrapThrowableDecoy,
            [ZiplineTechnicalName] = Zipline,
        };

    /// <summary>Looks up a definition by its technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string technicalName, out TrapTeslaZiplineDefinition? definition) =>
        All.TryGetValue(technicalName, out definition);
}
