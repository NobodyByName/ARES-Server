namespace Ares.Raid.World.Actors;

/// <summary>Server trigger definition extracted from <c>BP_WItem_HEGrenade</c> (<c>ServerTriggers</c>).</summary>
/// <param name="Name">Optional trigger name (<c>OptionalName</c>).</param>
/// <param name="TriggerType">Raw <c>TriggerType</c> enum value from the blueprint export (0 = Timed/Start, 2 = Manual).</param>
/// <param name="DelaySeconds">Trigger delay in seconds (<c>WithDelay</c>).</param>
/// <param name="Repeatable">Whether the trigger can fire more than once (<c>bRepeatable</c>).</param>
/// <param name="DestroyItem">Whether the trigger destroys the actor (<c>bDestroyItem</c>).</param>
/// <param name="NextTriggers">Manual triggers chained after this one (<c>OtherManualTriggersToRun</c>).</param>
public sealed record HeavyFuzeTriggerStep(
    string Name,
    int TriggerType,
    double DelaySeconds,
    bool Repeatable,
    bool DestroyItem,
    IReadOnlyList<string> NextTriggers);

/// <summary>Verified <c>RadialForceWorldItemComponent</c> properties extracted from <c>BP_WItem_HEGrenade</c>.</summary>
/// <param name="ActivationTriggerName">Server trigger name that applies radial force (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="ForceMagnitude">Raw <c>ForceMagnitude</c> enum byte value from the export (3).</param>
/// <param name="RadiusMagnitude">Raw <c>RadiusMagnitude</c> enum byte value from the export (2).</param>
public sealed record HeavyFuzeRadialForceSpec(
    string ActivationTriggerName,
    int ForceMagnitude,
    int RadiusMagnitude);

/// <summary>Verified <c>DamageWorldItemComponent</c> properties extracted from <c>BP_WItem_HEGrenade</c>.</summary>
/// <param name="ActivationTriggerName">Server trigger name that applies damage (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="CanDamageInstigator">Whether the damage component can hit the thrower (<c>bServer_CanDamageInstigator</c>).</param>
/// <param name="DamageMagnitude">Decoded <c>GE_HEGrenade_Init_Damage</c> magnitude, or <see langword="null"/> until GameplayEffect decoding is supported.</param>
public sealed record HeavyFuzeDamageSpec(
    string ActivationTriggerName,
    bool CanDamageInstigator,
    double? DamageMagnitude = null);

/// <summary>Verified <c>NoiseWorldItemComponent</c> properties extracted from <c>BP_WItem_HEGrenade</c>.</summary>
/// <param name="SoundTag">Gameplay tag emitted for AI audio perception (<c>Sound.TagName</c>).</param>
public sealed record HeavyFuzeNoiseSpec(
    string SoundTag);

/// <summary>
/// Verified Heavy Fuze Grenade (<c>DA_Item_HEGrenade</c>) definition derived solely from
/// <c>heavy-fuze-pushback.json</c>. Undecoded gameplay-effect damage magnitude remains <see langword="null"/>.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name (<c>DA_Item_HEGrenade</c>).</param>
/// <param name="DataAssetPath">Item data-asset package path.</param>
/// <param name="WorldItemPath">World-item blueprint package path.</param>
/// <param name="ItemClassPath">Inventory item blueprint package path.</param>
/// <param name="ItemActorClassPath">Item actor blueprint package path.</param>
/// <param name="TargetTypePath">Target type blueprint package path (<c>GETT_HEGrenade</c>).</param>
/// <param name="BlastRadiusCm">Verified blast radius in centimetres from <c>GETT_HEGrenade.Radius</c>.</param>
/// <param name="FuseDelaySeconds">Verified fuse delay in seconds from <c>OnDetonationStart.WithDelay</c>.</param>
/// <param name="MaxLaunchVelocity">Verified <c>MaxLaunchVelocity</c> from <c>BP_Item_HEGrenade</c>.</param>
/// <param name="Weight">Verified item weight from <c>DA_Item_HEGrenade.Weight</c>.</param>
/// <param name="MaxStackCount">Verified stack limit from <c>DA_Item_HEGrenade.MaxStackCount</c>.</param>
/// <param name="ConsumedOnUse">Verified <c>bConsumedOnUse</c> flag.</param>
/// <param name="EquipTime">Verified equip time in seconds.</param>
/// <param name="UnequipTime">Verified unequip time in seconds.</param>
/// <param name="UnequipTimeToItems">Verified unequip time to items in seconds.</param>
/// <param name="RemoteAudioEffect">Verified <c>bRemoteAudioEffect</c> flag on <c>BP_WItem_HEGrenade</c>.</param>
/// <param name="ServerTriggers">Verified <c>ServerTriggers</c> sequence.</param>
/// <param name="RadialForce">Verified <c>RadialForceWorldItemComponent</c> properties.</param>
/// <param name="Damage">Verified <c>DamageWorldItemComponent</c> properties (damage magnitude undecoded).</param>
/// <param name="Noise">Verified <c>NoiseWorldItemComponent</c> properties.</param>
public sealed record HeavyFuzeGrenadeDefinition(
    string TechnicalName,
    string DataAssetPath,
    string WorldItemPath,
    string ItemClassPath,
    string ItemActorClassPath,
    string TargetTypePath,
    double BlastRadiusCm,
    double FuseDelaySeconds,
    double MaxLaunchVelocity,
    double Weight,
    int MaxStackCount,
    bool ConsumedOnUse,
    double EquipTime,
    double UnequipTime,
    double UnequipTimeToItems,
    bool RemoteAudioEffect,
    IReadOnlyList<HeavyFuzeTriggerStep> ServerTriggers,
    HeavyFuzeRadialForceSpec RadialForce,
    HeavyFuzeDamageSpec Damage,
    HeavyFuzeNoiseSpec Noise);

/// <summary>
/// Registry of the extracted Heavy Fuze Grenade (<c>DA_Item_HEGrenade</c>) pushback, fuse, and blast-radius values.
/// Only verified exported properties are populated; undecoded <c>GE_HEGrenade_Init_Damage</c> magnitude remains <see langword="null"/>.
/// </summary>
public static class HeavyFuzeGrenadeCatalog
{
    /// <summary>Extracted definition for <c>DA_Item_HEGrenade</c>.</summary>
    public static HeavyFuzeGrenadeDefinition HeavyFuzeGrenade { get; } = new(
        TechnicalName: "DA_Item_HEGrenade",
        DataAssetPath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/DA_Item_HEGrenade",
        WorldItemPath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_WItem_HEGrenade",
        ItemClassPath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_Item_HEGrenade",
        ItemActorClassPath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/BP_ItemActor_HEGrenade",
        TargetTypePath: "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/GETT_HEGrenade",
        BlastRadiusCm: 750,
        FuseDelaySeconds: 3,
        MaxLaunchVelocity: 2160,
        Weight: 0.2,
        MaxStackCount: 3,
        ConsumedOnUse: true,
        EquipTime: 0.2,
        UnequipTime: 0.2,
        UnequipTimeToItems: 0.2,
        RemoteAudioEffect: true,
        ServerTriggers:
        [
            new HeavyFuzeTriggerStep(
                Name: "OnDetonationEnd",
                TriggerType: 2,
                DelaySeconds: 0,
                Repeatable: false,
                DestroyItem: true,
                NextTriggers: []),
            new HeavyFuzeTriggerStep(
                Name: "OnDetonationStart",
                TriggerType: 0,
                DelaySeconds: 3,
                Repeatable: false,
                DestroyItem: false,
                NextTriggers: ["OnDetonationEnd"]),
        ],
        RadialForce: new HeavyFuzeRadialForceSpec(
            ActivationTriggerName: "OnDetonationEnd",
            ForceMagnitude: 3,
            RadiusMagnitude: 2),
        Damage: new HeavyFuzeDamageSpec(
            ActivationTriggerName: "OnDetonationEnd",
            CanDamageInstigator: true,
            DamageMagnitude: null),
        Noise: new HeavyFuzeNoiseSpec(
            SoundTag: "AI.Audio.Explosion.Medium"));
}
