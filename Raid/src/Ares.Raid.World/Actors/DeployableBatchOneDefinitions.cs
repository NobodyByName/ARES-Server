namespace Ares.Raid.World.Actors;

/// <summary>Server trigger definition extracted from a deployable world-item blueprint (<c>ServerTriggers</c>).</summary>
/// <param name="Name">Optional trigger name (<c>OptionalName</c>).</param>
/// <param name="TriggerType">Raw <c>TriggerType</c> enum value from the blueprint export.</param>
/// <param name="DelaySeconds">Trigger delay in seconds (<c>WithDelay</c>).</param>
/// <param name="DestroyItem">Whether the trigger destroys the actor (<c>bDestroyItem</c>).</param>
/// <param name="RequiredTags">Gameplay tags required for the trigger to fire (<c>RequiredTags</c>).</param>
/// <param name="TagsToAdd">Gameplay tags applied when the trigger fires (<c>TagsToAdd</c>).</param>
/// <param name="NextTriggers">Manual triggers chained after this one (<c>OtherManualTriggersToRun</c>).</param>
public sealed record DeployableTriggerStep(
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
public sealed record DeployableHealthSpec(
    double MaxHealth,
    bool? FriendlyFire = null);

/// <summary>Verified <c>DamageWorldItemComponent</c> properties extracted from a deployable blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that activates damage (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="CanDamageInstigator">Whether the damage component can hit the placer (<c>bServer_CanDamageInstigator</c>).</param>
public sealed record DeployableDamageSpec(
    string ActivationTriggerName,
    bool CanDamageInstigator);

/// <summary>Verified <c>RadialForceWorldItemComponent</c> properties extracted from a deployable blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that applies radial force (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="ForceMagnitude">Verified <c>ForceMagnitude</c> value.</param>
/// <param name="RadiusMagnitude">Verified <c>RadiusMagnitude</c> value.</param>
public sealed record DeployableRadialForceSpec(
    string ActivationTriggerName,
    double ForceMagnitude,
    double RadiusMagnitude);

/// <summary>Verified instant gameplay effect modifier extracted from a deployable init effect.</summary>
/// <param name="DurationPolicy">Duration policy string (<c>DurationPolicy</c>).</param>
/// <param name="Attribute">Target attribute name (<c>Attribute</c>).</param>
/// <param name="Operation">Modifier operation name (<c>Operation</c>).</param>
/// <param name="MagnitudeKind">Magnitude calculation kind (<c>MagnitudeKind</c>).</param>
/// <param name="Coefficient">Extracted scalable-float coefficient (<c>Coefficient</c>).</param>
/// <param name="IsPeriodic">Whether the effect ticks periodically (<c>IsPeriodic</c>).</param>
public sealed record DeployableInitEffectSpec(
    string DurationPolicy,
    string Attribute,
    string Operation,
    string MagnitudeKind,
    double Coefficient,
    bool IsPeriodic);

/// <summary>
/// Verified definition for a deployable or trap derived solely from extracted properties in
/// <c>next-batch-gadgets.json</c>. Absent/undecoded fields remain explicitly null.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name.</param>
/// <param name="ItemClassPath">Item blueprint class path (<c>ItemClass</c>).</param>
/// <param name="ItemActorClassPath">Item actor blueprint class path (<c>ItemActorClass</c>).</param>
/// <param name="ReleaseTag">Release tag (<c>Tags</c>).</param>
/// <param name="Weight">Extracted item weight (<c>Weight</c>).</param>
/// <param name="EquipTimeSeconds">Extracted equip time (<c>EquipTime</c>).</param>
/// <param name="UnequipTimeSeconds">Extracted unequip time (<c>UnequipTimeToItems</c>).</param>
/// <param name="ReEquipTimeSeconds">Extracted re-equip time (<c>ReEquipTimeFromItem</c>).</param>
/// <param name="ConsumedOnUse">Whether the item is consumed on use (<c>bConsumedOnUse</c>).</param>
/// <param name="MaxStackCount">Extracted maximum stack count (<c>MaxStackCount</c>), or null when absent.</param>
/// <param name="SecondaryUsableWhileConsumed">Verified <c>bSecondaryUsableWhileConsumed</c>, or null when absent.</param>
/// <param name="DeployRange">Verified <c>DeployRange</c> in centimetres, or null when absent.</param>
/// <param name="DeploymentTimeSeconds">Verified <c>DeploymentTime</c> in seconds, or null when absent.</param>
/// <param name="ChargeTimerDurationSeconds">Verified <c>ChargeTimerDuration</c> in seconds, or null when absent.</param>
/// <param name="UsePreviewMesh">Verified <c>bUsePreviewMesh</c>, or null when absent.</param>
/// <param name="WalkOnPrimaryUse">Verified <c>bWalkOnPrimaryUse</c>, or null when absent.</param>
/// <param name="DamagedMeshThreshold">Verified first <c>HealthPercentageThreshold</c>, or null when absent.</param>
/// <param name="InteractionPromptKey">Verified interaction prompt string-table key, or null when absent.</param>
/// <param name="Health">Verified health component spec, or null when absent.</param>
/// <param name="Damage">Verified damage component spec, or null when absent.</param>
/// <param name="RadialForce">Verified radial-force component spec, or null when absent.</param>
/// <param name="InitEffect">Verified init gameplay effect spec, or null when absent.</param>
/// <param name="ServerTriggers">Verified <c>ServerTriggers</c> sequence.</param>
public sealed record DeployableBatchOneDefinition(
    string TechnicalName,
    string ItemClassPath,
    string ItemActorClassPath,
    string ReleaseTag,
    double Weight,
    double EquipTimeSeconds,
    double UnequipTimeSeconds,
    double ReEquipTimeSeconds,
    bool ConsumedOnUse,
    int? MaxStackCount = null,
    bool? SecondaryUsableWhileConsumed = null,
    double? DeployRange = null,
    double? DeploymentTimeSeconds = null,
    double? ChargeTimerDurationSeconds = null,
    bool? UsePreviewMesh = null,
    bool? WalkOnPrimaryUse = null,
    double? DamagedMeshThreshold = null,
    string? InteractionPromptKey = null,
    DeployableHealthSpec? Health = null,
    DeployableDamageSpec? Damage = null,
    DeployableRadialForceSpec? RadialForce = null,
    DeployableInitEffectSpec? InitEffect = null,
    IReadOnlyList<DeployableTriggerStep>? ServerTriggers = null);

/// <summary>
/// Registry of the six extracted deployables/traps from <c>next-batch-gadgets.json</c>.
/// Absent properties remain explicitly null rather than receiving guessed defaults.
/// </summary>
public static class DeployableBatchOneCatalog
{
    private const string DeployableBarricadeTechnicalName = "DA_Item_DeployableBarricade";
    private const string DoorBlockerTechnicalName = "DA_Item_DoorBlocker";
    private const string RemoteFlareTrapTechnicalName = "DA_Item_Deployable_RemoteFlareTrap";
    private const string SoundTrapTechnicalName = "DA_Item_Deployable_SoundTrap";
    private const string TimedMineExplosiveTechnicalName = "DA_Item_TimedMine_Explosive";
    private const string WhiteFlagTechnicalName = "DA_Item_WhiteFlag";

    /// <summary>Extracted definition for Barricade Kit (<c>DA_Item_DeployableBarricade</c>).</summary>
    public static DeployableBatchOneDefinition DeployableBarricade { get; } = new(
        TechnicalName: DeployableBarricadeTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_Item_DeployableBarricade.BP_Item_DeployableBarricade_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_ItemActor_DeployableBarricade.BP_ItemActor_DeployableBarricade_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.4,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        DeployRange: 500,
        DeploymentTimeSeconds: 1,
        UsePreviewMesh: true,
        WalkOnPrimaryUse: true,
        DamagedMeshThreshold: 0.5,
        Health: new DeployableHealthSpec(MaxHealth: 500, FriendlyFire: true),
        ServerTriggers:
        [
            new DeployableTriggerStep("OnHealthDepleted", TriggerType: 3, DelaySeconds: 0, DestroyItem: false, ["WorldItem.Status.Dead"], [], ["OnDestroy"]),
            new DeployableTriggerStep("OnDestroy", TriggerType: 2, DelaySeconds: 0.1, DestroyItem: true, [], [], []),
            new DeployableTriggerStep("OnDismantle", TriggerType: 2, DelaySeconds: 0, DestroyItem: true, [], [], []),
        ]);

    /// <summary>Extracted definition for Door Blocker (<c>DA_Item_DoorBlocker</c>).</summary>
    public static DeployableBatchOneDefinition DoorBlocker { get; } = new(
        TechnicalName: DoorBlockerTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/DoorBlocker/BP_Item_DoorBlocker.BP_Item_DoorBlocker_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/DoorBlocker/BP_ItemActor_DoorBlocker.BP_ItemActor_DoorBlocker_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.2,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3);

    /// <summary>Extracted definition for Remote Raider Flare (<c>DA_Item_Deployable_RemoteFlareTrap</c>).</summary>
    public static DeployableBatchOneDefinition RemoteFlareTrap { get; } = new(
        TechnicalName: RemoteFlareTrapTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/BP_Item_Deployable_RemoteFlareTrap.BP_Item_Deployable_RemoteFlareTrap_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/BP_Actor_Deployable_RemoteFlareTrap.BP_Actor_Deployable_RemoteFlareTrap_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.2,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        SecondaryUsableWhileConsumed: true,
        DeployRange: 400,
        WalkOnPrimaryUse: true,
        Health: new DeployableHealthSpec(MaxHealth: 15),
        ServerTriggers:
        [
            new DeployableTriggerStep("OnDetonationEnd", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, [], [], []),
            new DeployableTriggerStep("WORLDITEM_RemoteUse", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, [], [], ["OnDetonationStart"]),
            new DeployableTriggerStep("OnDetonationStart", TriggerType: 2, DelaySeconds: 0.5, DestroyItem: false, [], [], ["OnDetonationEnd", "OnEffectSpawn"]),
            new DeployableTriggerStep("OnEffectSpawn", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, [], [], []),
            new DeployableTriggerStep("OnDead", TriggerType: 3, DelaySeconds: 0, DestroyItem: true, ["WorldItem.Status.Dead"], [], []),
            new DeployableTriggerStep("OnDisarmed", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, [], ["WorldItem.Status.Disarmed"], []),
        ]);

    /// <summary>Extracted definition for Noisemaker (<c>DA_Item_Deployable_SoundTrap</c>).</summary>
    public static DeployableBatchOneDefinition SoundTrap { get; } = new(
        TechnicalName: SoundTrapTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/SoundTrap/BP_Item_Deployable_SoundTrap.BP_Item_Deployable_SoundTrap_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/SoundTrap/BP_ItemActor_Deployable_SoundTrap.BP_ItemActor_Deployable_SoundTrap_C",
        ReleaseTag: "Online.Release.Base",
        Weight: 0.3,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 3,
        InteractionPromptKey: "ID_INTERACTION_DISARM");

    /// <summary>Extracted definition for Deadline (<c>DA_Item_TimedMine_Explosive</c>).</summary>
    public static DeployableBatchOneDefinition TimedMineExplosive { get; } = new(
        TechnicalName: TimedMineExplosiveTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/TimedMine_Explosive/BP_Item_TimedMine_Explosive.BP_Item_TimedMine_Explosive_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/TimedMine_Explosive/BP_ItemActor_TimedMine_Explosive.BP_ItemActor_TimedMine_Explosive_C",
        ReleaseTag: "Online.Release.1.2",
        Weight: 1,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        DeployRange: 300,
        DeploymentTimeSeconds: 2,
        ChargeTimerDurationSeconds: 2,
        UsePreviewMesh: true,
        Damage: new DeployableDamageSpec(
            ActivationTriggerName: "Detonate_Server",
            CanDamageInstigator: true),
        RadialForce: new DeployableRadialForceSpec(
            ActivationTriggerName: "Detonate_Server",
            ForceMagnitude: 4,
            RadiusMagnitude: 4),
        InitEffect: new DeployableInitEffectSpec(
            DurationPolicy: "Instant",
            Attribute: "ExplosiveDamage",
            Operation: "Override",
            MagnitudeKind: "ScalableFloat",
            Coefficient: 1000,
            IsPeriodic: false));

    /// <summary>Extracted definition for White Flag (<c>DA_Item_WhiteFlag</c>).</summary>
    public static DeployableBatchOneDefinition WhiteFlag { get; } = new(
        TechnicalName: WhiteFlagTechnicalName,
        ItemClassPath: "/Game/Pioneer/Items/Deployables/WhiteFlag/BP_Item_WhiteFlag.BP_Item_WhiteFlag_C",
        ItemActorClassPath: "/Game/Pioneer/Items/Deployables/WhiteFlag/BP_Actor_WhiteFlag.BP_Actor_WhiteFlag_C",
        ReleaseTag: "Online.Release.1.26",
        Weight: 0.2,
        EquipTimeSeconds: 0.25,
        UnequipTimeSeconds: 0.3,
        ReEquipTimeSeconds: 0.25,
        ConsumedOnUse: true,
        MaxStackCount: 5,
        DeployRange: 400,
        WalkOnPrimaryUse: true);

    /// <summary>All six extracted deployable definitions keyed by technical name.</summary>
    public static IReadOnlyDictionary<string, DeployableBatchOneDefinition> All { get; } =
        new Dictionary<string, DeployableBatchOneDefinition>(StringComparer.Ordinal)
        {
            [DeployableBarricadeTechnicalName] = DeployableBarricade,
            [DoorBlockerTechnicalName] = DoorBlocker,
            [RemoteFlareTrapTechnicalName] = RemoteFlareTrap,
            [SoundTrapTechnicalName] = SoundTrap,
            [TimedMineExplosiveTechnicalName] = TimedMineExplosive,
            [WhiteFlagTechnicalName] = WhiteFlag,
        };

    /// <summary>Looks up a deployable definition by its technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string technicalName, out DeployableBatchOneDefinition? definition) =>
        All.TryGetValue(technicalName, out definition);
}
