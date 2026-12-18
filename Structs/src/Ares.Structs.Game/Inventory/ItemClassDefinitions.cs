using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The authored values of a firearm item class (a Blueprint deriving from <c>UFirearmItem</c>): its class default
/// object's members, inherited from its parent Blueprint classes, or <see cref="WeaponItemDefaults"/> where none sets them.
/// </summary>
/// <param name="ItemClass">Class path of the firearm item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ClipSize">Rounds the magazine holds (<c>BaseClipSize</c>).</param>
/// <param name="FireRate">Shots per minute (<c>BaseFireRate</c>); the time between shots is 60 / FireRate seconds.</param>
/// <param name="BaseReloadSeconds">Full reload time before quality modifiers, in seconds (<c>BaseReloadTime</c>).</param>
/// <param name="ReloadModifierSeconds">
/// Seconds the firearm's fixed quality set adds to the reload time, by quality level from 0 (its
/// <c>Reload Time Modifier Set</c>); empty when it has none. A quality's reload time is
/// <paramref name="BaseReloadSeconds"/> plus its modifier.
/// </param>
/// <param name="ZoomSeconds">Zoom time, in seconds (<c>BaseCameraZoomTime</c>).</param>
/// <param name="PartialReloadSeconds">Authored partial reload time, in seconds (<c>PartialReloadDuration</c>).</param>
/// <param name="ReloadGraceSeconds">
/// A reload interrupted with less than this left completes instead (<c>ReloadGraceTime</c>), in seconds.
/// </param>
/// <param name="AutoReloadDelaySeconds">Wait between a dry fire and the reload it starts (<c>AutoReloadDelay</c>), in seconds.</param>
/// <param name="PartialReload">
/// Whether an interrupted reload keeps the last step it passed and resumes from it (<c>bPartialReload</c>).
/// </param>
/// <param name="PartialReloadSteps">The steps of a partial reload, in order (<c>PartialReloadSteps</c>).</param>
/// <param name="PartialReloadAnimationScale">Speed of the partial reload timeline (<c>PartialReloadAnimationScale</c>).</param>
/// <param name="ModSlots">Asset ids of the firearm's mod slots, in slot order.</param>
/// <param name="BasePhysicalDamage">Physical damage of one bullet before modifiers (<c>BasePhysicalDamage</c>).</param>
/// <param name="AiArmorDamageMultiplier">
/// How much of an ARC armor part's resistance the bullet goes through (<c>AIArmorDamageMultiplier</c>): an armor part's
/// resistance becomes <c>1 - AiArmorDamageMultiplier × (1 - resistance)</c>, clamped to 0..1.
/// </param>
/// <param name="AiArmorPropagationMultiplier">
/// Share of the damage an ARC armor part passes on to the frame and its parent part (<c>AIArmorPropagationMultiplier</c>,
/// at most 1 applies).
/// </param>
/// <param name="AiWeakSpotDamageMultiplier">Damage multiplier on an ARC's weak and critical parts (<c>AIWeakSpotDamageMultiplier</c>).</param>
/// <param name="DamageFalloff">
/// The damage multiplier by distance (<c>DamageFalloff</c>, a float curve over centimetres), keys in increasing distance;
/// empty when the firearm has none (a multiplier of 1).
/// </param>
/// <param name="AmmoType">
/// Technical name of the ammunition item the firearm loads (<c>AmmoType</c>, resolved along the class chain); null when
/// the class chain sets none.
/// </param>
/// <param name="FiringMode">The firearm's firing mode (<c>FiringMode</c>, <c>EFiringMode</c>): 0 Single, 1 Burst, 2 Auto, 3 Charged, 4 SingleHold, 5 BoltAction.</param>
/// <param name="BurstSize">Rounds one burst fires (<c>BurstSize</c>); 0 when the firearm has no burst.</param>
/// <param name="ProjectilesPerShot">Projectiles one shot fires (<c>ProjectilesPerShot</c>); 1 for a single bullet.</param>
public sealed record FirearmDefinition(
    string ItemClass,
    double ClipSize,
    double FireRate,
    double BaseReloadSeconds,
    IReadOnlyList<double> ReloadModifierSeconds,
    double ZoomSeconds,
    double PartialReloadSeconds,
    double ReloadGraceSeconds,
    double AutoReloadDelaySeconds,
    bool PartialReload,
    IReadOnlyList<PartialReloadStep> PartialReloadSteps,
    double PartialReloadAnimationScale,
    IReadOnlyList<long> ModSlots,
    double BasePhysicalDamage,
    double AiArmorDamageMultiplier,
    double AiArmorPropagationMultiplier,
    double AiWeakSpotDamageMultiplier,
    IReadOnlyList<FloatCurveKey> DamageFalloff,
    string? AmmoType = null,
    int FiringMode = 0,
    int BurstSize = 0,
    int ProjectilesPerShot = 1);

/// <summary>A step of a partial reload (<c>FPartialReloadStep</c>).</summary>
/// <param name="EntrySeconds">Time the reload resumed from this step spends before its point (<c>EntryTime</c>; negative skips ahead).</param>
/// <param name="PartialSeconds">The step's point on the partial reload timeline, in seconds (<c>PartialTime</c>).</param>
/// <param name="Resizes">Whether the step takes a share of the time a longer full reload adds (<c>bResizes</c>).</param>
/// <param name="ResizeWeight">The step's weight in that share (<c>ResizeWeight</c>).</param>
public sealed record PartialReloadStep(double EntrySeconds, double PartialSeconds, bool Resizes, double ResizeWeight);

/// <summary>
/// The class defaults of the weapon item scripts (<c>UWeaponItem</c>, and <c>UItemBase</c> for the zoom time) that a
/// firearm item class whose class default object sets none of them takes.
/// </summary>
public static class WeaponItemDefaults
{
    /// <summary><c>BaseClipSize</c>.</summary>
    public const double ClipSize = 5;

    /// <summary><c>BaseFireRate</c>, in shots per minute.</summary>
    public const double FireRate = 120;

    /// <summary><c>BaseReloadTime</c>, in seconds.</summary>
    public const double BaseReloadSeconds = 1;

    /// <summary><c>BaseCameraZoomTime</c>, in seconds.</summary>
    public const double ZoomSeconds = 0.35;

    /// <summary><c>PartialReloadDuration</c>, in seconds.</summary>
    public const double PartialReloadSeconds = 1;

    /// <summary><c>ReloadGraceTime</c>, in seconds.</summary>
    public const double ReloadGraceSeconds = 0.5;

    /// <summary><c>AutoReloadDelay</c>, in seconds.</summary>
    public const double AutoReloadDelaySeconds = 0.4;

    /// <summary><c>bPartialReload</c>.</summary>
    public const bool PartialReload = false;

    /// <summary><c>PartialReloadAnimationScale</c>.</summary>
    public const double PartialReloadAnimationScale = 1;

    /// <summary><c>BasePhysicalDamage</c>.</summary>
    public const double BasePhysicalDamage = 20;

    /// <summary><c>AIArmorDamageMultiplier</c>.</summary>
    public const double AiArmorDamageMultiplier = 1;

    /// <summary><c>AIArmorPropagationMultiplier</c>.</summary>
    public const double AiArmorPropagationMultiplier = 0.4;

    /// <summary><c>AIWeakSpotDamageMultiplier</c>.</summary>
    public const double AiWeakSpotDamageMultiplier = 1;
}

/// <summary>
/// The authored values of a shield (armor) item class: its class default object's members, or the script class
/// defaults where it sets none.
/// </summary>
/// <param name="ItemClass">Class path of the shield item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="MaxArmorHealth">Shield health of a full shield (<c>MaxArmorHealth</c>).</param>
/// <param name="DamageMitigationPerPlate">Fraction of incoming damage the shield absorbs (<c>DamageMitigationPerPlate</c>).</param>
/// <param name="DurabilityLossFromArmorDamage">
/// Durability the shield item loses when its whole shield health is taken (<c>DurabilityLossFromArmorDamage</c>): a hit
/// taking <c>d</c> shield health costs <c>DurabilityLossFromArmorDamage × d / MaxArmorHealth</c> durability.
/// </param>
/// <param name="ArmorZones">The zones of the body the shield covers (<c>ArmorZones</c>), in stored order.</param>
/// <param name="EquipChargeUp">How the shield charges up after it is equipped (<c>EquipChargeUpConfig</c>).</param>
public sealed record ShieldDefinition(
    string ItemClass,
    double MaxArmorHealth,
    double DamageMitigationPerPlate,
    double DurabilityLossFromArmorDamage,
    IReadOnlyList<ArmorZone> ArmorZones,
    ShieldChargeUp EquipChargeUp);

/// <summary>Shield health given over time (<c>FArmorOverTimeConfig</c>).</summary>
/// <param name="ArmorPerSecond">Shield health given per second (<c>ArmorPerSecond</c>).</param>
/// <param name="ReceivePeriod">Seconds between two gifts (<c>ReceivePeriod</c>).</param>
/// <param name="InitialExtraDelay">Seconds before the first gift (<c>InitialExtraDelay</c>).</param>
public sealed record ShieldChargeUp(double ArmorPerSecond, double ReceivePeriod, double InitialExtraDelay);

/// <summary>A zone of a raider's body a shield can cover (<c>EArmorZone</c>).</summary>
public enum ArmorZone : byte
{
    /// <summary>The head.</summary>
    Head = 0,

    /// <summary>The body.</summary>
    Body = 1,

    /// <summary>The legs.</summary>
    Legs = 2,
}

/// <summary>
/// The class defaults of the armor item script (<c>UArmorItemBase</c>) and its over-time struct that a shield item class
/// whose class default objects set none of them takes.
/// </summary>
public static class ShieldItemDefaults
{
    /// <summary><c>DurabilityLossFromArmorDamage</c>.</summary>
    public const double DurabilityLossFromArmorDamage = 0.2;

    /// <summary><c>ArmorPerSecond</c> of <c>EquipChargeUpConfig</c>.</summary>
    public const double ChargeUpArmorPerSecond = 2;

    /// <summary><c>ReceivePeriod</c> of <c>EquipChargeUpConfig</c>, in seconds.</summary>
    public const double ChargeUpReceivePeriod = 1;

    /// <summary><c>InitialExtraDelay</c> of <c>EquipChargeUpConfig</c>, in seconds.</summary>
    public const double ChargeUpInitialExtraDelay = 1;

    /// <summary><c>ArmorZones</c>: the body only.</summary>
    public static IReadOnlyList<ArmorZone> ArmorZones { get; } = [ArmorZone.Body];
}

/// <summary>An augment: the loadout frame it gives the raider and its carrying limit.</summary>
/// <param name="TechnicalName">Name of the augment's item data asset.</param>
/// <param name="AssetId">The augment's menu asset id (<see cref="ItemDefinition.AssetId"/>).</param>
/// <param name="FrameAssetId">Asset id of the loadout frame it selects.</param>
/// <param name="MaxWeight">Carrying limit while it is equipped (<c>MaxWeight</c>).</param>
public sealed record AugmentDefinition(string TechnicalName, long AssetId, long FrameAssetId, double MaxWeight);

/// <summary>A loadout frame: the container slots of a raider's equipment, one per container type.</summary>
/// <param name="TechnicalName">Name of the frame's data asset.</param>
/// <param name="AssetId">The frame's asset id.</param>
/// <param name="Containers">Its container slots, in the frame's order.</param>
public sealed record LoadoutFrameDefinition(string TechnicalName, long AssetId, IReadOnlyList<LoadoutFrameContainer> Containers);

/// <summary>A container slot of a loadout frame.</summary>
/// <param name="Type">Container type (<c>EInventoryContainerType</c>); slots of the same type in different frames hold the same equipment.</param>
/// <param name="ContainerSlotAssetId">Asset id of the frame's container slot of that type.</param>
public sealed record LoadoutFrameContainer(int Type, long ContainerSlotAssetId);
