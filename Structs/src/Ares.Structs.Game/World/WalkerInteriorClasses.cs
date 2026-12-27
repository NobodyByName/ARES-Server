using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>The kind of placed actor inside a fallen Emperor interior (<c>LI_Walker_01_Int_04</c>).</summary>
public enum WalkerInteriorKind
{
    /// <summary>Laser trap deriving from <see cref="WalkerInteriorClasses.LaserClass"/>.</summary>
    Laser,

    /// <summary>Compactor trap deriving from <see cref="WalkerInteriorClasses.CompactorClass"/>.</summary>
    Compactor,

    /// <summary>Electrofield trap deriving from <see cref="WalkerInteriorClasses.ElectrofieldClass"/>.</summary>
    Electrofield,

    /// <summary>Piston lift deriving from <see cref="WalkerInteriorClasses.PlatformClass"/>.</summary>
    Lift,

    /// <summary>Movable payload platform deriving from <see cref="WalkerInteriorClasses.PlatformClass"/>.</summary>
    Platform,

    /// <summary>Interior door placed in the fallen Emperor.</summary>
    Door,
}

/// <summary>A placed lift, platform, door, or trap recognized in a fallen Emperor interior level without guessing runtime damage or timer defaults.</summary>
/// <param name="Cell">Level package that places the actor.</param>
/// <param name="Actor">The actor's name in the level.</param>
/// <param name="DataLayer">Name of the data layer that streams it, or null when the level always has it.</param>
/// <param name="Kind">Which interior actor category the Blueprint belongs to.</param>
/// <param name="Blueprint">The actor's Blueprint package path.</param>
public sealed record WalkerInteriorActor(string Cell, string Actor, string? DataLayer, WalkerInteriorKind Kind, string Blueprint);

/// <summary>The verified Blueprint packages and Angelscript super classes placed inside <c>LI_Walker_01_Int_04</c>.</summary>
public static class WalkerInteriorClasses
{
    /// <summary>Script super class of the interior laser traps (<c>BP_Collector_Laser_01</c>, <c>BP_Collector_Laser_02</c>).</summary>
    public const string LaserClass = "/Script/Angelscript.WalkerLaser";

    /// <summary>Script super class of the interior compactor traps (<c>BP_Collector_Compactor_01</c>, <c>BP_Collector_Compactor_02</c>).</summary>
    public const string CompactorClass = "/Script/Angelscript.WalkerCompactor";

    /// <summary>Script super class of the interior electrofield trap (<c>BP_Collector_Electrofield_01</c>).</summary>
    public const string ElectrofieldClass = "/Script/Angelscript.WalkerElectrofield";

    /// <summary>Script super class of the interior piston lift and payload magazine platforms.</summary>
    public const string PlatformClass = ClassPaths.MovablePlatform;

    /// <summary>Blueprint packages of the laser traps.</summary>
    public static IReadOnlyList<string> Lasers { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Laser_01",
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Laser_02",
    ];

    /// <summary>Blueprint packages of the compactor traps.</summary>
    public static IReadOnlyList<string> Compactors { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Compactor_01",
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Compactor_02",
    ];

    /// <summary>Blueprint packages of the electrofield traps.</summary>
    public static IReadOnlyList<string> Electrofields { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Electrofield_01",
    ];

    /// <summary>Blueprint packages of the piston lifts.</summary>
    public static IReadOnlyList<string> Lifts { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Piston_01",
    ];

    /// <summary>Blueprint packages of the movable payload magazine platforms.</summary>
    public static IReadOnlyList<string> Platforms { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_PayloadMagazine_01",
    ];

    /// <summary>Blueprint packages of the fallen Emperor interior doors (the game spells motion as <c>Montion</c>).</summary>
    public static IReadOnlyList<string> Doors { get; } =
    [
        "/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/CarrierCoupler/BP_MontionSensorDoor_PowerEnabled",
        "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_Walker_01",
        "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_Walker_02",
    ];
}
