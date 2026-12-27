using System.Collections.Immutable;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// Lifts or other moving platforms that move together, and the switches that move them. Each moves between its
/// <see cref="MovablePlatformState.Start"/> and <see cref="MovablePlatformState.End"/> positions using
/// <see cref="MovableBridgeClasses.BridgeClass"/> (<c>AMovablePlatform</c>).
/// </summary>
/// <param name="DataLayer">Name of the data layer that streams them, or null when the map always has them.</param>
/// <param name="StartState">Whether they start at <see cref="MovablePlatformState.Start"/> or <see cref="MovablePlatformState.End"/>.</param>
/// <param name="MoveSeconds">Seconds they take from one end to the other, and back.</param>
/// <param name="Lifts">The lifts, ordered by level and actor name (ordinal).</param>
/// <param name="Switches">The switches that operate them, ordered by level and actor name (ordinal).</param>
public sealed record LiftGroup(
    string? DataLayer,
    MovablePlatformState StartState,
    double MoveSeconds,
    ImmutableArray<MovableLift> Lifts,
    ImmutableArray<PowerSwitchPlacement> Switches);

/// <summary>A lift or moving platform placed in a level.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
public sealed record MovableLift(string Cell, string Actor);

/// <summary>The classes of the lifts and moving platforms, their switches, and the shared replication members.</summary>
public static class MovableLiftClasses
{
    /// <summary>Class whose replication layout the lifts use: their Blueprints add no replicated member.</summary>
    public const string PlatformClass = MovableBridgeClasses.BridgeClass;

    /// <summary>Class whose replication layout the switches use: their Blueprint adds no replicated member.</summary>
    public const string SwitchClass = MovableBridgeClasses.LeverClass;

    /// <summary>Verified packages of lift and moving platform Blueprints (excluding spillway bridges).</summary>
    public static IReadOnlyList<string> Lifts { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/MastLift/BP_MovablePlatform_MastLift",
        "/Game/Pioneer/Interactables/MovingPlatforms/MastLift/BP_MovablePlatform_MastLift_Damaged",
        "/Game/Pioneer/Environment/Props/Interactables/Quests/Release2_0/BP_MovablePlatform_Cargo",
    ];

    /// <summary>Packages of the switches' Blueprints.</summary>
    public static IReadOnlyList<string> Switches { get; } = MovableBridgeClasses.Levers;

    /// <summary>The component that moves the platform (<c>AMovablePlatform.PlatformAnimationComponent</c>).</summary>
    public const string Animation = MovableBridgeClasses.Animation;

    /// <summary><c>AMovablePlatform.PlatformState</c>: the state it starts in (<see cref="MovablePlatformState"/>).</summary>
    public const string StartState = MovableBridgeClasses.StartState;

    /// <summary>The time and progress of a platform that has not moved yet (<c>FMovablePlatformStateSnapshot</c>).</summary>
    public const double NeverMoved = MovableBridgeClasses.NeverMoved;

    /// <summary>The platforms' state enum as replication needs it.</summary>
    public static EnumDefinition StateEnum => MovableBridgeClasses.StateEnum;
}
