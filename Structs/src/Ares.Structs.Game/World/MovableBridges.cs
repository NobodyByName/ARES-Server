using System.Collections.Immutable;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// Bridges that move together, and the levers that move them. A bridge turns about one of its ends: it lies flat, or stands
/// upright and leaves a gap.
/// </summary>
/// <param name="DataLayer">Name of the data layer that streams them, or null when the map always has them.</param>
/// <param name="StartsRaised">Whether they stand upright when a raid starts.</param>
/// <param name="MoveSeconds">Seconds they take from flat to upright, and back.</param>
/// <param name="Bridges">The bridges, ordered by level and actor name (ordinal).</param>
/// <param name="Levers">The levers, ordered by level and actor name (ordinal).</param>
public sealed record BridgeGroup(string? DataLayer, bool StartsRaised, double MoveSeconds, ImmutableArray<MovableBridge> Bridges, ImmutableArray<PowerSwitchPlacement> Levers);

/// <summary>A bridge that moves.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
public sealed record MovableBridge(string Cell, string Actor);

/// <summary>Where a platform that moves between two places is, or goes (<c>EMovablePlatformState</c>).</summary>
public enum MovablePlatformState
{
    /// <summary>At the start of its animation: a bridge lies flat.</summary>
    Start = 0,

    /// <summary>At the end of its animation: a bridge stands upright.</summary>
    End = 1,

    /// <summary>On its way to the end.</summary>
    MovingToEnd = 2,

    /// <summary>On its way back to the start.</summary>
    MovingToStart = 3,
}

/// <summary>The classes of the bridges that move and their levers, their components and the script members the table reads.</summary>
public static class MovableBridgeClasses
{
    /// <summary>Class whose replication layout the bridges use: their Blueprint adds no replicated member.</summary>
    public const string BridgeClass = ClassPaths.MovablePlatform;

    /// <summary>Class whose replication layout the levers use: their Blueprint adds no replicated member.</summary>
    public const string LeverClass = PowerCircuitClasses.SwitchClass;

    /// <summary>Packages of the bridges' Blueprints.</summary>
    public static IReadOnlyList<string> Bridges { get; } = ["/Game/Pioneer/Interactables/MovingPlatforms/SpillwayBridge/BP_MovablePlatform_SpillwayBridge"];

    /// <summary>Packages of the levers' Blueprints.</summary>
    public static IReadOnlyList<string> Levers { get; } = ["/Game/Pioneer/Interactables/PoweredDevices/BP_PowerSwitch_Breaker_2"];

    /// <summary>The component that moves the bridge (<c>AMovablePlatform.PlatformAnimationComponent</c>). The bridge lies flat where its animation starts, however the level places it.</summary>
    public const string Animation = "PlatformAnimationComponent";

    /// <summary><c>AMovablePlatform.PlatformState</c>: the state it starts in (<see cref="MovablePlatformState"/>).</summary>
    public const string StartState = "PlatformState";

    /// <summary>The time and the progress of a platform that has not moved yet (<c>FMovablePlatformStateSnapshot</c>).</summary>
    public const double NeverMoved = -1;

    /// <summary>The platforms' state enum as replication needs it.</summary>
    public static EnumDefinition StateEnum { get; } = new(EnumPaths.EMovablePlatformState, 4, Enum.GetNames<MovablePlatformState>());
}
