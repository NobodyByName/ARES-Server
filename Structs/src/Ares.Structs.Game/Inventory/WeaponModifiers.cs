namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The weapon stats (<c>FWeaponModifiers</c>) the raid server simulates or deals damage with.
/// </summary>
public enum WeaponStat
{
    /// <summary>Damage of one projectile (<c>PhysicalDamage</c>).</summary>
    PhysicalDamage,

    /// <summary>Damage multiplier on a critical bone (<c>CriticalDamageMultiplier</c>).</summary>
    CriticalDamageMultiplier,

    /// <summary>Share of the damage a player's shield takes on top (<c>PlayerArmorDamageBonus</c>).</summary>
    PlayerArmorDamageBonus,

    /// <summary>Damage multiplier on an ARC's weak parts (<c>AIWeakSpotDamageMultiplier</c>).</summary>
    AiWeakSpotDamageMultiplier,

    /// <summary>Shots per minute (<c>FireRate</c>).</summary>
    FireRate,

    /// <summary>Reload time (<c>ReloadTime</c>).</summary>
    ReloadTime,

    /// <summary>Rounds the magazine holds (<c>ClipSize</c>).</summary>
    ClipSize,

    /// <summary>Wait after a burst or bolt cycle (<c>CooldownTime</c>).</summary>
    CooldownTime,

    /// <summary>Durability a shot takes (<c>BurnRate</c>).</summary>
    BurnRate,

    /// <summary>Speed of aiming down the sights (<c>ZoomSpeed</c>).</summary>
    ZoomSpeed,

    /// <summary>Distance the damage falloff is read at (<c>FalloffDistance</c>).</summary>
    FalloffDistance,

    /// <summary>The damage falloff below 1 (<c>FalloffDamageMultiplier</c>).</summary>
    FalloffDamageMultiplier,

    /// <summary>Time to draw the weapon (<c>EquipTime</c>).</summary>
    EquipTime,

    /// <summary>Time to holster the weapon (<c>UnequipTime</c>).</summary>
    UnequipTime,

    /// <summary>Rounds of each load of a round-by-round reload (<c>LoopingReloadAmount</c>).</summary>
    LoopingReloadAmount,

    /// <summary>Time a hit marks its target (<c>TaggingTime</c>).</summary>
    TaggingTime,

    /// <summary>Shots of a burst (<c>BurstSize</c>).</summary>
    BurstSize,

    /// <summary>Launch speed of a projectile (<c>LaunchSpeed</c>).</summary>
    LaunchSpeed,

    /// <summary>Spread at rest (<c>BaseDispersion</c>).</summary>
    BaseDispersion,

    /// <summary>Ratio of the spread at rest while aiming (<c>ZoomDispersionScale</c>).</summary>
    ZoomDispersionScale,

    /// <summary>The most spread moving adds (<c>VelocityDispersionMax</c>).</summary>
    VelocityDispersionMax,

    /// <summary>What the spread of moving loses per second (<c>VelocityDispersionRecovery</c>).</summary>
    VelocityDispersionRecovery,

    /// <summary>Spread a shot adds (<c>FireDispersionGain</c>).</summary>
    FireDispersionGain,

    /// <summary>The most spread shots add together (<c>FireDispersionMax</c>).</summary>
    FireDispersionMax,

    /// <summary>Time the spread of shots takes to go away (<c>DispersionRecoverySpeed</c>).</summary>
    DispersionRecoverySpeed,

    /// <summary>Ratio of that time while aiming (<c>ZoomDispersionRecoveryScale</c>).</summary>
    ZoomDispersionRecoveryScale,

    /// <summary>Upward recoil of a shot (<c>VerticalRecoil</c>).</summary>
    VerticalRecoil,

    /// <summary>Sideways recoil of a shot (<c>HorizontalRecoil</c>).</summary>
    HorizontalRecoil,

    /// <summary>Ratio of the recoil of a shot while aiming (<c>ZoomRecoilGainMultiplier</c>).</summary>
    ZoomRecoilGainMultiplier,

    /// <summary>Wait after a shot before the recoil goes away (<c>RecoilRecoveryDelay</c>).</summary>
    RecoilRecoveryDelay,

    /// <summary>Time the recoil takes to go away (<c>RecoilRecoveryTime</c>).</summary>
    RecoilRecoveryTime,

    /// <summary>Ratio of that time while aiming (<c>ZoomRecoilRecoveryScale</c>).</summary>
    ZoomRecoilRecoveryScale,
}

/// <summary>
/// The change of one weapon stat (<c>FWeaponStatModifier</c>): <paramref name="Add"/> is added to the stat, then both ratios
/// multiply it. Of several changes of a stat, the additions add up, what each <paramref name="AddMultiply"/> has over 1 adds
/// up, and the <paramref name="Multiply"/> ratios multiply.
/// </summary>
/// <param name="Add">Added to the stat (<c>Add</c>), for example the rounds an extended magazine adds.</param>
/// <param name="AddMultiply">Ratio the stat is multiplied by (<c>AddMultiply</c>), for example 1.15; 1 for none.</param>
/// <param name="Multiply">A second ratio the stat is multiplied by (<c>Multiply</c>); 1 for none.</param>
public readonly record struct WeaponStatModifier(double Add, double AddMultiply, double Multiply)
{
    /// <summary>A modifier that changes nothing.</summary>
    public static WeaponStatModifier None { get; } = new(0, 1, 1);
}

/// <summary>What a weapon's quality level, one of its upgrades or a mod changes about it (<c>FWeaponModifiers</c>).</summary>
/// <param name="Stats">The changed stats; one that is not there keeps its value.</param>
/// <param name="FiringMode">How the trigger fires instead (<c>FiringModeOverride</c>); null for no change.</param>
/// <param name="BlocksSprint">Whether firing keeps the shooter from sprinting instead (<c>BlockSprintOverride</c>); null for no change.</param>
/// <param name="AiNoise">What a shot is louder for ARCs, in decibels (<c>FiringNoiseAI</c>); below 0 for a silencer.</param>
public sealed record WeaponModifiers(IReadOnlyDictionary<WeaponStat, WeaponStatModifier> Stats, FiringMode? FiringMode, bool? BlocksSprint, double AiNoise)
{
    /// <summary>Modifiers that change nothing.</summary>
    public static WeaponModifiers None { get; } = new(new Dictionary<WeaponStat, WeaponStatModifier>(), null, null, 0);
}
