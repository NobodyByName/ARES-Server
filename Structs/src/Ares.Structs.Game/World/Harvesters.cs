using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>A Harvester a map places for a round: a machine raiders enter through its doors (<see cref="HeldDoor"/>) to loot it.</summary>
/// <param name="DataLayer">Name of the data layer that streams it, or null when the map always has it.</param>
/// <param name="Cell">Level that places it.</param>
/// <param name="Lockers">The lockers inside, ordered by actor name (ordinal).</param>
/// <param name="Core">Its core, which opens once raiders powered it and shot its weak points.</param>
public sealed record Harvester(string? DataLayer, string Cell, ImmutableArray<HarvesterLocker> Lockers, HarvesterCore Core);

/// <summary>A locker of a Harvester (<c>AHarvesterLocker</c>): a raider breaches its hatch, then anyone can search it.</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="BreachLocation">Where the interaction of its hatch is; a player has to be near.</param>
/// <param name="Breach">The interaction that breaches the hatch.</param>
/// <param name="AlignmentLocation">What the character turns to for the breach; its height decides how they pry the hatch open.</param>
/// <param name="AlignmentYaw">Yaw of that place, in degrees.</param>
/// <param name="KeepsProgress">Whether a breach goes on where the last one stopped.</param>
/// <param name="SearchLocation">Where the interaction is that searches it; a player has to be near.</param>
/// <param name="SearchOffset">Where that is relative to the locker.</param>
/// <param name="SearchAlignmentSeconds">Seconds the character takes to line up for the search.</param>
/// <param name="LootType">Tag of what is inside.</param>
/// <param name="SlotCount">Slots of its item container.</param>
public sealed record HarvesterLocker(
    string Actor,
    Vector3D BreachLocation,
    BunkerInteraction Breach,
    Vector3D AlignmentLocation,
    double AlignmentYaw,
    bool KeepsProgress,
    Vector3D SearchLocation,
    Vector3D SearchOffset,
    double SearchAlignmentSeconds,
    string LootType,
    int SlotCount);

/// <summary>What there is to loot at something raiders open first (<c>ESimpleLootActivityState</c>).</summary>
public enum LootActivityState : byte
{
    /// <summary>Not set up yet.</summary>
    Uninitialized = 0,

    /// <summary>It is closed.</summary>
    Idle = 1,

    /// <summary>Someone opens it.</summary>
    Unlocking = 2,

    /// <summary>It is about to open.</summary>
    PostUnlockingWait = 3,

    /// <summary>It is open; nobody has looked inside.</summary>
    Unlocked = 4,

    /// <summary>Someone has looked inside.</summary>
    LootOpened = 5,
}

/// <summary>The classes of a Harvester's lockers, their components and the script members the tables read.</summary>
public static class HarvesterClasses
{
    private const string Folder = "/Game/Pioneer/Environment/Props/Interactables/Harvester_01/";

    /// <summary>Class whose replication layout the lockers use: their Blueprints add no replicated member.</summary>
    public const string LockerClass = ClassPaths.HarvesterLocker;

    /// <summary>Packages of the lockers' Blueprints.</summary>
    public static IReadOnlyList<string> Lockers { get; } =
        [$"{Folder}BP_HarvesterLocker", $"{Folder}BP_HarvesterLocker_01_B", $"{Folder}BP_HarvesterLocker_02_A", $"{Folder}BP_HarvesterLocker_02_B", $"{Folder}BP_HarvesterLocker_03_A"];

    /// <summary>The interaction that breaches a locker's hatch.</summary>
    public const string BreachInteraction = "BreachInteractionComponent";

    /// <summary>The component a character lines up with for the breach (its <c>AnimationAlignmentTransformComponent</c>).</summary>
    public const string BreachAlignment = "BreachAlignment";

    /// <summary>The interaction that searches a locker.</summary>
    public const string SearchInteraction = "LootInteractionComponent";

    /// <summary>Class of that interaction.</summary>
    public const string SearchClass = LootContainerBlueprintMembers.InteractionClassPath;

    /// <summary>The item container of a locker.</summary>
    public const string Container = "ItemContainerComponent";

    /// <summary>Class of the item container.</summary>
    public const string ContainerClass = LootContainerBlueprintMembers.ItemContainerClassPath;

    /// <summary>The component that tells clients whether a locker is open.</summary>
    public const string LootState = "LootStateMachineComponent";

    /// <summary>Class of that component.</summary>
    public const string LootStateClass = ClassPaths.LootStateMachineComponent;

    /// <summary>The state enum (<see cref="LootActivityState"/>) as replication needs it.</summary>
    public static EnumDefinition LootStateEnum { get; } = new(EnumPaths.ESimpleLootActivityState, 6, Enum.GetNames<LootActivityState>());
}
