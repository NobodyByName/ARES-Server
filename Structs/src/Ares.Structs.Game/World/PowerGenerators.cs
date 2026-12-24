using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// A generator that gives doors power: a raider puts an object they carry into its drop box, then its switch can be used.
/// The launch towers of Launch Tower Loot have two, for fuel cells.
/// </summary>
/// <param name="DataLayer">Name of the data layer that streams it, or null when the map always has it.</param>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Box">Its drop box.</param>
/// <param name="SwitchLocation">Where the interaction of its switch is; a player has to be near.</param>
/// <param name="Switch">The interaction that turns it on once the box is full.</param>
/// <param name="Doors">The doors it powers, in its order.</param>
public sealed record PowerGenerator(string? DataLayer, string Cell, string Actor, DropBox Box, Vector3D SwitchLocation, BunkerInteraction Switch, ImmutableArray<PoweredDoor> Doors)
{
    /// <summary>One of its interactions.</summary>
    /// <param name="use">The box or the switch.</param>
    /// <returns>The interaction.</returns>
    public BunkerInteraction Interaction(GeneratorUse use) => use == GeneratorUse.Box ? Box.Interaction : Switch;

    /// <summary>Where one of its interactions is.</summary>
    /// <param name="use">The box or the switch.</param>
    /// <returns>The place.</returns>
    public Vector3D Location(GeneratorUse use) => use == GeneratorUse.Box ? Box.Location : SwitchLocation;
}

/// <summary>What a player uses at a generator.</summary>
public enum GeneratorUse
{
    /// <summary>The drop box: they put in the object they carry.</summary>
    Box = 0,

    /// <summary>The switch.</summary>
    Switch = 1,
}

/// <summary>A place that takes one object raiders carry in their hands (<c>UDropzoneComponent</c>).</summary>
/// <param name="Location">Where its interaction is; a player has to be near.</param>
/// <param name="Interaction">The interaction that puts the object in.</param>
/// <param name="Accepts">Names of the tags it takes; an object needs one of them, or one below it.</param>
/// <param name="Mesh">Object path of the mesh clients show in it once it is full.</param>
public sealed record DropBox(Vector3D Location, BunkerInteraction Interaction, ImmutableArray<string> Accepts, string Mesh);

/// <summary>Whether a generator is on (<c>EPowerSwitchBaseSwitchState</c>).</summary>
public enum GeneratorSwitchState
{
    /// <summary>Not known yet.</summary>
    Undefined = 0,

    /// <summary>On.</summary>
    Active = 1,

    /// <summary>Turning on.</summary>
    Activating = 2,

    /// <summary>Turning off.</summary>
    Deactivating = 3,

    /// <summary>Off.</summary>
    Inactive = 4,
}

/// <summary>Whether a generator's switch can be used (<c>EPowerSwitchBaseEnabledState</c>).</summary>
public enum GeneratorEnabledState
{
    /// <summary>Not known yet.</summary>
    Undefined = 0,

    /// <summary>It can.</summary>
    Enabled = 1,

    /// <summary>It can't.</summary>
    Disabled = 2,
}

/// <summary>The drop boxes ARES serves: their component and the script members the tables read.</summary>
public static class DropBoxClasses
{
    /// <summary>Class of the component.</summary>
    public const string ComponentClass = ClassPaths.DropzoneComponent;

    /// <summary><c>UDropzoneComponent.AcceptedCarryables</c>: the objects it takes.</summary>
    public const string AcceptedCarryables = "AcceptedCarryables";

    /// <summary><c>FDropZoneAcceptedCarryableInfo.AcceptedTags</c>.</summary>
    public const string AcceptedTags = "AcceptedTags";

    /// <summary><c>FDropZoneAcceptedCarryableInfo.PreviewStaticMesh</c>: also what clients show once the box is full.</summary>
    public const string PreviewMesh = "PreviewStaticMesh";
}

/// <summary>The classes of the generators ARES serves, their components and the script members the tables read.</summary>
public static class PowerGeneratorClasses
{
    /// <summary>Class whose replication layout the generators use: their Blueprints add no replicated member.</summary>
    public const string ActorClass = ClassPaths.PowerSwitchDropzoneActivatable;

    /// <summary>Packages of the generator Blueprints: the ones of the launch towers.</summary>
    public static IReadOnlyList<string> Generators { get; } = ["/Game/Pioneer/Interactables/PoweredDevices/BP_PowerGeneratorSwitch_LaunchTower"];

    /// <summary>The component of the drop box.</summary>
    public const string BoxComponent = "DropzoneComponent";

    /// <summary>The interaction that puts an object into the drop box.</summary>
    public const string BoxInteraction = "DropzoneInteractionComponent";

    /// <summary>The interaction of the switch.</summary>
    public const string SwitchInteraction = "SwitchInteractionComponent";

    /// <summary>The component by which the generator powers doors.</summary>
    public const string Power = "PowerComponent";

    /// <summary>Seconds the switch takes to move: the length of its lever's curve, <c>TransformCurve_BreakerSwitch</c>.</summary>
    public const double SwitchingSeconds = 0.8;

    /// <summary>The switch's state enum as replication needs it.</summary>
    public static EnumDefinition SwitchStateEnum { get; } = new(EnumPaths.EPowerSwitchBaseSwitchState, 5, Enum.GetNames<GeneratorSwitchState>());

    /// <summary>The enum that says whether the switch can be used, as replication needs it.</summary>
    public static EnumDefinition EnabledStateEnum { get; } = new(EnumPaths.EPowerSwitchBaseEnabledState, 3, Enum.GetNames<GeneratorEnabledState>());
}
