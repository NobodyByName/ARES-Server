using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// Switches players turn on around a map and what they power together: a relay counts them and, once enough are on, gives
/// power to its doors. The Locked Gate is one: a console per security code, and the gate with the doors behind it.
/// </summary>
/// <param name="DataLayer">Name of the data layer that streams it, or null when the map always has it.</param>
/// <param name="Relay">The relay between the switches and the doors.</param>
/// <param name="Switches">The switches, ordered by level and actor name (ordinal).</param>
/// <param name="Doors">The doors the relay powers, in its order.</param>
public sealed record PowerCircuit(string? DataLayer, PowerRelay Relay, ImmutableArray<PowerSwitchPlacement> Switches, ImmutableArray<PoweredDoor> Doors);

/// <summary>The relay of a power circuit.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="ActivationsRequired">Number of switches that must be on, in any order, before it gives power.</param>
public sealed record PowerRelay(string Cell, string Actor, int ActivationsRequired);

/// <summary>A switch of a power circuit.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="InteractionLocation">Where its interaction is; a player has to be near.</param>
/// <param name="Interaction">The interaction that turns it on.</param>
/// <param name="RequiredItems">The items a player must carry to turn it on; empty when it asks for none.</param>
public sealed record PowerSwitchPlacement(string Cell, string Actor, Vector3D InteractionLocation, BunkerInteraction Interaction, ImmutableArray<DoorUnlockItem> RequiredItems);

/// <summary>A door a relay powers.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="OpensWithPower">Whether it opens by itself when it gets power; otherwise only its buttons work.</param>
public sealed record PoweredDoor(string Cell, string Actor, bool OpensWithPower);

/// <summary>The classes of the power circuits ARES serves, their components and the script members the tables read.</summary>
public static class PowerCircuitClasses
{
    /// <summary>Class whose replication layout the switches use: their Blueprints add no replicated member.</summary>
    public const string SwitchClass = ClassPaths.PowerSwitch;

    /// <summary>Class whose replication layout the relays use.</summary>
    public const string RelayClass = ClassPaths.SequencePuzzleRelay;

    /// <summary>Packages of the switch Blueprints: the consoles of the Locked Gate.</summary>
    public static IReadOnlyList<string> Switches { get; } = ["/Game/Pioneer/Interactables/PoweredDevices/BP_UnlockConsole_LockedGate"];

    /// <summary>The switch's interaction.</summary>
    public const string InteractionComponent = "ActivationInteraction";

    /// <summary>The component by which a switch powers others.</summary>
    public const string SwitchPower = "PowerComponent";

    /// <summary><c>ADoorBase.bTryOpenWhenActivationSignaled</c>.</summary>
    public const string OpensWithPower = "bTryOpenWhenActivationSignaled";

    /// <summary><c>ADoorBase.bTryOpenWhenActivationSignaled</c> of a door that sets no other.</summary>
    public const bool DefaultOpensWithPower = true;
}
