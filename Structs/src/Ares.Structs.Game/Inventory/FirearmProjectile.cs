using Ares.Structs.Core.Assets;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Inventory;

/// <summary>What one projectile of a firearm does to what it hits, before the weapon's modifiers.</summary>
/// <param name="Physical">Physical damage of one projectile (<c>BasePhysicalDamage</c>).</param>
/// <param name="CriticalMultiplier">Damage multiplier on a player's critical bone (<c>CriticalDamageMultiplier</c>).</param>
/// <param name="AiArmorMultiplier">
/// How much of an ARC armor part's resistance the projectile goes through (<c>AIArmorDamageMultiplier</c>): an armor part's
/// resistance becomes <c>1 - AiArmorMultiplier × (1 - resistance)</c>, clamped to 0..1.
/// </param>
/// <param name="AiArmorPropagation">
/// Share of the damage an ARC armor part passes on to the frame and its parent part (<c>AIArmorPropagationMultiplier</c>,
/// at most 1 applies).
/// </param>
/// <param name="AiWeakSpotMultiplier">Damage multiplier on an ARC's weak and critical parts (<c>AIWeakSpotDamageMultiplier</c>).</param>
/// <param name="SparesHealthWhileShielded">Whether a player's shield keeps all of the damage from their health (<c>bNoHealthDamageWhileArmored</c>).</param>
/// <param name="Falloff">
/// The damage multiplier by distance (<c>DamageFalloff</c>, a float curve over centimetres), keys in increasing distance;
/// empty when the firearm has none (a multiplier of 1).
/// </param>
/// <param name="ByCharge">
/// The damage multiplier by the charge of the shot or the ramp of the beam, from 0 to 1 (<c>ChargeToDamageMultiplier</c>);
/// empty when the firearm has none (a multiplier of 1).
/// </param>
public sealed record FirearmDamage(
    double Physical,
    double CriticalMultiplier,
    double AiArmorMultiplier,
    double AiArmorPropagation,
    double AiWeakSpotMultiplier,
    bool SparesHealthWhileShielded,
    IReadOnlyList<FloatCurveKey> Falloff,
    IReadOnlyList<FloatCurveKey> ByCharge);

/// <summary>The projectile of a firearm (a Blueprint deriving from <c>AModifiedProjectileBase</c>).</summary>
/// <param name="ProjectileClass">Class path of the projectile.</param>
/// <param name="Effects">What it does where it hits, besides the firearm's damage (<c>ImpactEffects</c>).</param>
/// <param name="ImpactItem">Class path of the actor it leaves where it hits (<c>ImpactWorldItem</c>), such as a fire; null for none.</param>
/// <param name="TaggingSeconds">Time a hit marks its target (<c>TaggingTime</c>).</param>
/// <param name="Launched">
/// How a launcher's projectile flies, which the server follows itself; null for a bullet, whose hits the shooter's game reports.
/// </param>
public sealed record FirearmProjectile(string ProjectileClass, IReadOnlyList<ProjectileEffect> Effects, string? ImpactItem, double TaggingSeconds, LaunchedProjectile? Launched);

/// <summary>The flight of the projectile of a launcher that explodes on ARCs only (<c>UAntiArcLauncher</c>).</summary>
/// <param name="Speed">Launch speed in cm/s (<c>BaseFirePower</c>), before the weapon's modifiers.</param>
/// <param name="GravityScale">Share of the world's gravity that pulls it down (<c>ProjectileGravityScale</c>).</param>
/// <param name="Radius">Radius of the projectile in cm (<c>BulletRadius</c>).</param>
/// <param name="MaxRange">Distance it flies at most, in cm (<c>BulletMaxRange</c>).</param>
/// <param name="DudDamage">Its damage to anything but an ARC, where it does not explode (<c>NonArcImpactDamage</c>).</param>
/// <param name="DudClass">Class path of the projectile whose effect shows there (<c>NonArcImpactProjectile</c>); null for its own.</param>
public sealed record LaunchedProjectile(double Speed, double GravityScale, double Radius, double MaxRange, double DudDamage, string? DudClass);

/// <summary>An effect of a projectile where it hits (<c>FPioneerTargetedWithByCallerEffect</c>).</summary>
/// <param name="EffectClass">Class path of the gameplay effect.</param>
/// <param name="ExplosiveDamage">Explosive damage the projectile gives the effect (<c>Attribute.Damage.Explosive</c>); 0 for none.</param>
/// <param name="Area">The sphere it reaches; null when it only reaches the target it hit.</param>
public sealed record ProjectileEffect(string EffectClass, double ExplosiveDamage, BlastArea? Area);
