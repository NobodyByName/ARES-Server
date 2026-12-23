namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Character-state fields of the hand items that the installed game does not hold: positions in the Pendulum field map
/// of the inventory state, read from a running client's memory during development. Written by hand; the authored hand
/// item values (classes, usable indices, equip times) are in the game data's usable-item table.
/// </summary>
public static class HandItemFields
{
    /// <summary>Unarmed item node field holding the item's usable index.</summary>
    public const int UnarmedAssetField = 7;

    /// <summary>Unarmed item node field linking the held item object.</summary>
    public const int UnarmedItemInstanceField = 11;

    /// <summary>Handle of the Raider Tool in the inventory state.</summary>
    public const int RaiderToolHandle = 5;

    /// <summary>Raider Tool item node field holding the item's usable index.</summary>
    public const int RaiderToolAssetField = 13;

    /// <summary>Raider Tool item node field linking the held item object.</summary>
    public const int RaiderToolItemInstanceField = 18;

    /// <summary>
    /// Raider Tool item node field holding the simulation time (biased, time units) at the end of the tick its latest attack
    /// started on (<c>LastAttackTimeStamp</c>).
    /// </summary>
    public const int RaiderToolAttackTimeField = 10;

    /// <summary>Raider Tool item node field holding how far into its animation that attack started (biased, time units; <c>StartTickOffset</c>).</summary>
    public const int RaiderToolAttackOffsetField = 11;

    /// <summary>Raider Tool item node field holding the node's booleans as flags.</summary>
    public const int RaiderToolFlagsField = 12;

    /// <summary>Raider Tool item node field holding the <see cref="MeleeAttackPhase"/> of the attack (<c>AttackPhase</c>).</summary>
    public const int RaiderToolAttackPhaseField = 17;

    /// <summary>Raider Tool item node field holding the name of the latest attack's tag (<c>CurrentActiveAttack</c>).</summary>
    public const int RaiderToolAttackField = 19;

    // The two bits follow from the order in which the client's node class declares its booleans, after the five of every item
    // node; no node that sets them has confirmed them.

    /// <summary>Flag set while a primary attack waits for the running one (<c>bBufferedNewPrimaryAttack</c>); derived.</summary>
    public const ulong RaiderToolBufferedPrimaryFlag = 1UL << 5;

    /// <summary>Flag set while a secondary attack waits for the running one (<c>bBufferedNewSecondaryAttack</c>); derived.</summary>
    public const ulong RaiderToolBufferedSecondaryFlag = 1UL << 6;
}

/// <summary>What a melee attack is doing (<c>EMeleeWeaponAttackPhase</c>).</summary>
public enum MeleeAttackPhase : byte
{
    /// <summary>A heavy attack charges up; no attack of the Raider Tool does.</summary>
    ChargeUp = 0,

    /// <summary>The weapon is drawn back; it does not hit yet.</summary>
    WindUp = 1,

    /// <summary>The weapon hits what it passes.</summary>
    Damage = 2,

    /// <summary>The weapon is brought back.</summary>
    Recovery = 3,

    /// <summary>No attack runs.</summary>
    Idle = 4,
}

/// <summary>
/// Firearm facts that the installed game's item assets do not hold, written by hand; the authored firearm values are in
/// the game data's firearm table.
/// </summary>
public static class FirearmProtocol
{
    /// <summary>Weapon state field holding the shots of the running burst (<c>ConsecutiveShots</c>).</summary>
    public const int ConsecutiveShotsField = WeaponProtocol.WeaponAmmoIndexField + 1;

    /// <summary>Weapon state flag set while a shot or aim press asks a looping reload to stop (<c>bWantExitReload</c>).</summary>
    public const ulong WantExitReloadMask = WeaponProtocol.ConsumeAmmoMask >> 1;

    // The bits of the secondary use and of the aim toggle follow from the order in which the client's input class declares
    // its flags, next to the known ones; no input that sets them has confirmed them.

    /// <summary>Weapon input flag: the client allows the held item's secondary use (<c>bAllowSecondaryUseItem</c>); derived.</summary>
    public const int AllowSecondaryBit = WeaponProtocol.AllowPrimaryBit + 1;

    /// <summary>Weapon input flag: the control that toggles the aim is held (<c>bToggleZoomDown</c>); derived.</summary>
    public const int ToggleAimDownBit = WeaponProtocol.ReloadOldBit + 3;

    /// <summary>Weapon input flag: that control was held on the previous input (<c>bToggleZoomDownOld</c>); derived.</summary>
    public const int ToggleAimOldBit = ToggleAimDownBit + 1;

    /// <summary>Weapon state (<c>EFireState</c>) waiting for the bolt cycle of a bolt-action firearm.</summary>
    public const int WaitForBoltActionState = 2;

    /// <summary>Weapon state (<c>EFireState</c>) of a looping reload's entry.</summary>
    public const int ReloadEnterState = 3;

    /// <summary>Weapon state (<c>EFireState</c>) of a looping reload's exit.</summary>
    public const int ReloadExitState = 5;

    /// <summary>Weapon state (<c>EFireState</c>) of a bolt cycle.</summary>
    public const int BoltActionState = 7;

    /// <summary>Weapon state (<c>EFireState</c>) of the wait before a charge starts.</summary>
    public const int ChargeEnterState = 8;

    /// <summary>Weapon state (<c>EFireState</c>) of a running charge.</summary>
    public const int ChargeState = 9;

    /// <summary>Weapon state field holding how far the weapon is charged, 0 to 1 (<c>ChargeProgress</c>, see <see cref="ChargeProgress"/>).</summary>
    public const int ChargeProgressField = WeaponProtocol.WeaponFireRateField - 1;

    /// <summary>Weapon state field holding the cooldown after a burst or bolt cycle (<c>CooldownTime</c>, see <see cref="CooldownTime"/>).</summary>
    public const int CooldownTimeField = WeaponProtocol.WeaponFireRateField + 1;

    /// <summary>
    /// Weapon state field counting the changes of the installed mods, over <see cref="ModStatesVersions"/>
    /// (<c>ModSlotStatesVersion</c>).
    /// </summary>
    public const int ModStatesVersionField = WeaponProtocol.WeaponReloadStepField - 1;

    /// <summary>Values the count of mod changes runs through.</summary>
    public const int ModStatesVersions = 4;

    private const double MaximumCooldownSeconds = 10;
    private const int CooldownSteps = 127;
    private const int ChargeSteps = 255;

    /// <summary>The value of <see cref="CooldownTimeField"/>.</summary>
    /// <param name="seconds">The cooldown, in seconds.</param>
    /// <returns>The field's value.</returns>
    public static ulong CooldownTime(double seconds) => (ulong)Math.Round(Math.Clamp(seconds / MaximumCooldownSeconds, 0, 1) * CooldownSteps);

    /// <summary>The value of <see cref="ChargeProgressField"/>.</summary>
    /// <param name="progress">The charge, 0 to 1.</param>
    /// <returns>The field's value.</returns>
    public static ulong ChargeProgress(double progress) => (ulong)Math.Round(Math.Clamp(progress, 0, 1) * ChargeSteps);
}

/// <summary>
/// Shield facts that the installed game's item assets do not hold, written by hand; the authored shield values are in
/// the game data's shield table.
/// </summary>
public static class ShieldProtocol
{
    /// <summary>The character component that replicates shield health (from the replication schema).</summary>
    public const string ComponentName = "HealthComponent";
}

/// <summary>
/// Inventory state fields (<see cref="WeaponProtocol.InventoryDescriptor"/>, <c>UPendulumInventoryNode</c>) that the held
/// item's movement and fire buffer rules decide, written by hand.
/// </summary>
public static class InventoryStateFields
{
    /// <summary>Field holding the inventory state's booleans as flags.</summary>
    public const int FlagsField = 44;

    /// <summary>Flag set while a press of the primary control waits for the held item to start its use (<c>bBufferedPrimaryFire</c>).</summary>
    public const ulong BufferedPrimaryFireFlag = 1UL << 3;

    /// <summary>Flag set while a press of the secondary control is held (<c>bBufferedSecondaryFire</c>).</summary>
    public const ulong BufferedSecondaryFireFlag = 1UL << 4;

    /// <summary>Flag set while the character aims (<c>bZoom</c>).</summary>
    public const ulong ZoomFlag = 1UL << 5;

    /// <summary>Flag set while the held item forces its holder to walk (<c>bItemForceWalk</c>).</summary>
    public const ulong ItemForceWalkFlag = 1UL << 6;

    /// <summary>
    /// Field holding the simulation time (biased, time units) at the end of the latest tick that buffered the primary
    /// control (<c>BufferedFireStartTick</c>); it keeps its value once the buffer is taken.
    /// </summary>
    public const int BufferedFireStartTickField = 40;

    /// <summary>Field holding the same time for the secondary control (<c>BufferedSecondaryFireStartTick</c>).</summary>
    public const int BufferedSecondaryFireStartTickField = 41;

    /// <summary>
    /// Field holding the simulation time (biased, time units) at the end of the tick the latest aim ended on
    /// (<c>ZoomCancelledTick</c>).
    /// </summary>
    public const int ZoomCancelledTickField = 42;

    /// <summary>
    /// Time units a buffered press of the primary control lasts after its latest buffering tick once the control is
    /// released (<c>MaxFireBufferTimeInt</c>).
    /// </summary>
    public const int MaxFireBufferTime = 300;

    /// <summary>
    /// Field holding the timer (simulation time units, one byte) that blocks sprinting during and after a use of the held
    /// item (<c>BlockSprintFromFireTimer</c>).
    /// </summary>
    public const int BlockSprintFromFireTimerField = 56;
}
