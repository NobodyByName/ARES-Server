namespace Ares.Structs.Game.World;

/// <summary>The verified Blueprint packages and Angelscript super classes for traps inside <c>LI_Walker_01_Int_04</c>.</summary>
public static class WalkerInteriorClasses
{
    /// <summary>Script super class of the interior laser traps (<c>BP_Collector_Laser_01</c>, <c>BP_Collector_Laser_02</c>).</summary>
    public const string LaserClass = "/Script/Angelscript.WalkerLaser";

    /// <summary>Script super class of the interior compactor traps (<c>BP_Collector_Compactor_01</c>, <c>BP_Collector_Compactor_02</c>).</summary>
    public const string CompactorClass = "/Script/Angelscript.WalkerCompactor";

    /// <summary>Script super class of the interior electrofield trap (<c>BP_Collector_Electrofield_01</c>).</summary>
    public const string ElectrofieldClass = "/Script/Angelscript.WalkerElectrofield";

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
}
