using System.Text.Json.Serialization;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// What a firearm does between the press of its trigger and its shot, for the firearm classes that do more than fire: each
/// kind is a script class of its own.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(DoubleActionMechanism), "doubleAction")]
[JsonDerivedType(typeof(ChargedBurstMechanism), "chargedBurst")]
[JsonDerivedType(typeof(RailgunMechanism), "railgun")]
[JsonDerivedType(typeof(BeamMechanism), "beam")]
[JsonDerivedType(typeof(EnergyShotgunMechanism), "energyShotgun")]
public abstract record FirearmMechanism;

/// <summary>The trigger of a double action revolver (<c>UDoubleActionFirearm</c>), which cocks the hammer before the shot.</summary>
/// <param name="TriggerSeconds">Time from the press to the shot (<c>TriggerDelay</c>).</param>
/// <param name="AimedTriggerSeconds">The same while aiming (<c>TriggerDelayADS</c>).</param>
/// <param name="AimedSettleSeconds">Time an aimed shot adds before the next one (<c>PostFireSettleDelayADS</c>).</param>
public sealed record DoubleActionMechanism(double TriggerSeconds, double AimedTriggerSeconds, double AimedSettleSeconds) : FirearmMechanism;

/// <summary>A burst that grows while the trigger is held and fires when it is released (<c>UChargedBurstWeapon</c>).</summary>
/// <param name="MinBurst">Shots of the shortest burst (<c>MinBurstSize</c>); the longest is the firearm's burst size.</param>
/// <param name="FirstChargeSeconds">Time to charge the shortest burst (<c>FirstChargeDelaySec</c>); an earlier release fires nothing.</param>
/// <param name="SecondsPerExtraShot">Time to charge each further shot (<c>ChargeTimePerExtraShot</c>).</param>
/// <param name="HipWindupSeconds">Time before the charge starts when not aiming (<c>ExtraNotAdsWindupSec</c>).</param>
/// <param name="NoWindupInCombat">Whether the time before the charge falls away in combat (<c>bNoExtraWindupWhenCombat</c>).</param>
public sealed record ChargedBurstMechanism(int MinBurst, double FirstChargeSeconds, double SecondsPerExtraShot, double HipWindupSeconds, bool NoWindupInCombat)
    : FirearmMechanism;

/// <summary>A shot that fires once the held trigger has charged it, and goes through what it hits (<c>URailgunItem</c>).</summary>
/// <param name="ChargeSeconds">Time to charge a shot (<c>FirstChargeDelay</c>).</param>
/// <param name="HipWindupSeconds">Time before the charge starts when not aiming (<c>ExtraNotAdsWindupSec</c>).</param>
/// <param name="NoWindupInCombat">Whether the time before the charge falls away in combat (<c>bNoExtraWindupWhenCombat</c>).</param>
/// <param name="MaxHits">The most targets a shot goes through (<c>MaxHits</c>).</param>
/// <param name="DamagePerHit">Ratio of the damage each target takes to the one before it (<c>PerHitDamageMultipier</c>).</param>
public sealed record RailgunMechanism(double ChargeSeconds, double HipWindupSeconds, bool NoWindupInCombat, int MaxHits, double DamagePerHit) : FirearmMechanism;

/// <summary>A beam that starts once the held trigger has charged it (<c>UBeamFirearm</c>).</summary>
/// <param name="ChargeSeconds">Time to charge the beam (<c>FirstChargeDelay</c>).</param>
/// <param name="RampPerHit">What each hit adds to the damage ramp, which runs from 0 to 1 (<c>DamageRampPerHit</c>).</param>
/// <param name="RampDecayPerSecond">What the damage ramp loses each second (<c>DamageRampDecayPerSecond</c>).</param>
public sealed record BeamMechanism(double ChargeSeconds, double RampPerHit, double RampDecayPerSecond) : FirearmMechanism;

/// <summary>A shotgun whose shot is one spread of traces that narrows with the aim (<c>UAdjustableEnergyShotgunItem</c>).</summary>
/// <param name="HitsForFullDamage">Traces on one target that deal it the whole damage of the shot (<c>HitsForFullDamage</c>).</param>
/// <param name="WideDispersion">Spread of the widest shot, in degrees (<c>HighDispersionValue</c>).</param>
/// <param name="WideRange">Range of the widest shot, in centimetres (<c>MaxRangeHighDispersion</c>).</param>
/// <param name="NarrowDispersion">Spread of the narrowest shot, in degrees (<c>LowDispersionValue</c>).</param>
/// <param name="NarrowRange">Range of the narrowest shot, in centimetres (<c>MaxRangeLowDispersion</c>).</param>
public sealed record EnergyShotgunMechanism(int HitsForFullDamage, double WideDispersion, double WideRange, double NarrowDispersion, double NarrowRange) : FirearmMechanism;

/// <summary>The class defaults of the firearm scripts of each <see cref="FirearmMechanism"/>, for a class that sets none of them.</summary>
public static class FirearmMechanismDefaults
{
    /// <summary><c>UDoubleActionFirearm</c>.</summary>
    public static DoubleActionMechanism DoubleAction { get; } = new(0, 0, 0);

    /// <summary><c>UChargedBurstWeapon</c>.</summary>
    public static ChargedBurstMechanism ChargedBurst { get; } = new(2, 0.1, 0.2, 0.2, true);

    /// <summary><c>URailgunItem</c>.</summary>
    public static RailgunMechanism Railgun { get; } = new(0.5, 0.2, true, 6, 0.75);

    /// <summary><c>UBeamFirearm</c>.</summary>
    public static BeamMechanism Beam { get; } = new(0.5, 0.1, 0.1);

    /// <summary><c>UAdjustableEnergyShotgunItem</c>.</summary>
    public static EnergyShotgunMechanism EnergyShotgun { get; } = new(5, 15, 2000, 1.5, 15000);
}
