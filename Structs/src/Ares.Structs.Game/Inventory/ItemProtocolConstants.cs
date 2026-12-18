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
}

/// <summary>
/// Firearm facts that the installed game's item assets do not hold, written by hand; the authored firearm values are in
/// the game data's firearm table.
/// </summary>
public static class FirearmProtocol
{
    /// <summary>
    /// The script class of the firearms whose state is the plain weapon node (<see cref="WeaponProtocol.WeaponDescriptor"/>,
    /// <c>UPendulumWeaponNode</c>) and whose fire and reload are <c>UWeaponItem</c>'s. Its subclasses (beam, railgun, charged
    /// burst, energy shotgun, double action) have their own node or fire states. Between such a firearm's Blueprint and
    /// <c>UItemBase</c> no class declares replicated members, so its item class exports with <c>UItemBase</c>'s checksum.
    /// </summary>
    public const string WeaponNodeScriptClass = "UFirearmItem";

    /// <summary>Weapon state field holding the shots of the running burst (<c>ConsecutiveShots</c>).</summary>
    public const int ConsecutiveShotsField = WeaponProtocol.WeaponAmmoIndexField + 1;

    /// <summary>Weapon state flag set while a shot or aim press asks a looping reload to stop (<c>bWantExitReload</c>).</summary>
    public const ulong WantExitReloadMask = WeaponProtocol.ConsumeAmmoMask >> 1;

    /// <summary>Weapon state (<c>EFireState</c>) waiting for the bolt cycle of a bolt-action firearm.</summary>
    public const int WaitForBoltActionState = 2;

    /// <summary>Weapon state (<c>EFireState</c>) of a looping reload's entry.</summary>
    public const int ReloadEnterState = 3;

    /// <summary>Weapon state (<c>EFireState</c>) of a looping reload's exit.</summary>
    public const int ReloadExitState = 5;

    /// <summary>Weapon state (<c>EFireState</c>) of a bolt cycle.</summary>
    public const int BoltActionState = 7;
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

    /// <summary>Flag set while the held item forces its holder to walk (<c>bItemForceWalk</c>).</summary>
    public const ulong ItemForceWalkFlag = 1UL << 6;

    /// <summary>
    /// Field holding the simulation time (biased, time units) at the end of the latest tick that buffered the primary
    /// control (<c>BufferedFireStartTick</c>); it keeps its value once the buffer is taken.
    /// </summary>
    public const int BufferedFireStartTickField = 40;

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
