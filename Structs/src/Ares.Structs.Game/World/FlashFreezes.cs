using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The flash freezes of a map (<c>AFlashFreeze</c>): blizzards that come and go during a raid, each over one of the map's areas.
/// They belong to the map, not to a map condition; the conditions they don't go with exclude their data layer.
/// </summary>
/// <param name="DataLayer">Name of the data layer they are in, or null when every raid on the map has them.</param>
/// <param name="Cell">Level that places the actor that brings them.</param>
/// <param name="Actor">That actor's name.</param>
/// <param name="StartSeconds">Seconds into the raid the first one starts.</param>
/// <param name="StormSeconds">Seconds one lasts.</param>
/// <param name="WaitSeconds">Seconds between the end of one and the start of the next.</param>
/// <param name="FewestStorms">Fewest in a raid.</param>
/// <param name="MostStorms">Most in a raid.</param>
/// <param name="Cold">What the cold does to whoever is outdoors in the area.</param>
/// <param name="Areas">The areas they come over, ordered by level and actor name (ordinal).</param>
public sealed record FlashFreezes(
    string? DataLayer,
    string Cell,
    string Actor,
    NumberRange StartSeconds,
    NumberRange StormSeconds,
    NumberRange WaitSeconds,
    int FewestStorms,
    int MostStorms,
    ColdExposure Cold,
    ImmutableArray<FlashFreezeArea> Areas);

/// <summary>An area a flash freeze comes over (<c>AFlashFreezeArea</c>): an upright capsule.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Center">Its middle, in centimetres.</param>
/// <param name="Radius">Its radius, in centimetres.</param>
/// <param name="HalfHeight">Half its height with its round ends, in centimetres.</param>
/// <param name="Shelters">The doors of its shelters, which get power when a flash freeze is on its way.</param>
/// <param name="Lamps">The lamps on its shelters.</param>
public sealed record FlashFreezeArea(
    string Cell,
    string Actor,
    Vector3D Center,
    double Radius,
    double HalfHeight,
    ImmutableArray<PoweredDoor> Shelters,
    ImmutableArray<FlashFreezeLamp> Lamps)
{
    /// <summary>Whether a point is in the area.</summary>
    /// <param name="point">World location, in centimetres.</param>
    /// <returns>True inside.</returns>
    public bool Contains(Vector3D point)
    {
        double straight = Math.Max(0, HalfHeight - Radius);
        double x = point.X - Center.X;
        double y = point.Y - Center.Y;
        double z = Math.Max(0, Math.Abs(point.Z - Center.Z) - straight);
        return (x * x) + (y * y) + (z * z) <= Radius * Radius;
    }
}

/// <summary>A lamp on a shelter (<c>BP_FlashFreezeLight</c>): while it is on it turns, sounds an alarm and marks the shelter on the map.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
public sealed record FlashFreezeLamp(string Cell, string Actor);

/// <summary>The classes of the flash freezes and the script members the tables read.</summary>
public static class FlashFreezeClasses
{
    private const string Folder = "/Game/Pioneer/GameMode/DynamicEvents/";

    /// <summary>Package of the Blueprint of the actor that brings them.</summary>
    public static IReadOnlyList<string> Freezes { get; } = [$"{Folder}BP_FlashFreeze"];

    /// <summary>Class whose replication layout it uses: its Blueprint adds no replicated member.</summary>
    public const string FreezeClass = ClassPaths.FlashFreeze;

    /// <summary>Package of the areas' Blueprint.</summary>
    public static IReadOnlyList<string> Areas { get; } = [$"{Folder}BP_FlashFreezeArea"];

    /// <summary>Class of the areas, as the actor names the one there is a flash freeze over.</summary>
    public const string AreaClass = ClassPaths.FlashFreezeArea;

    /// <summary>Package of the lamps' Blueprint.</summary>
    public static IReadOnlyList<string> Lamps { get; } = [$"{Folder}BP_FlashFreezeLight"];

    /// <summary>Class of the lamps, whose Blueprint adds the only replicated member.</summary>
    public const string LampClass = ClassPaths.BpFlashFreezeLightC;

    /// <summary>Package of the Blueprint of the shelters' doors.</summary>
    public static IReadOnlyList<string> ShelterDoors { get; } = ["/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_FlashFreezeRoom"];

    /// <summary>Component of a door that opens it for a flash freeze (<c>UFlashFreezeAreaDoorOpener</c>).</summary>
    public const string DoorOpener = "FlashFreezeAreaDoorOpener";

    /// <summary><c>UFlashFreezeAreaDoorOpener.bOpenDoor</c>.</summary>
    public const string OpensDoor = "bOpenDoor";

    /// <summary><c>UFlashFreezeAreaDoorOpener.bOpenDoor</c> when nothing sets it.</summary>
    public const bool DefaultOpensDoor = true;

    /// <summary><c>UFlashFreezeAreaDoorOpener.bPowerUpDoor</c>, which is off when nothing sets it.</summary>
    public const string PowersDoor = "bPowerUpDoor";

    /// <summary><c>AFlashFreeze.StartAfterSeconds</c>.</summary>
    public const string StartAfter = "StartAfterSeconds";

    /// <summary><c>AFlashFreeze.DurationSeconds</c>.</summary>
    public const string Duration = "DurationSeconds";

    /// <summary><c>AFlashFreeze.WaitBetweenSeconds</c>.</summary>
    public const string WaitBetween = "WaitBetweenSeconds";

    /// <summary><c>AFlashFreeze.NumFlashFreezes</c>.</summary>
    public const string Number = "NumFlashFreezes";

    /// <summary>The members of <c>AFlashFreeze</c> the tables read, which the map sets.</summary>
    public static IReadOnlyList<string> Times { get; } = [StartAfter, Duration, WaitBetween, Number];

    /// <summary>The lower end of an interval (<c>FFloatInterval.Min</c>, <c>FInt32Interval.Min</c>).</summary>
    public const string Least = "Min";

    /// <summary>The upper end of an interval.</summary>
    public const string Most = "Max";

    /// <summary>The capsule of an area.</summary>
    public const string AreaCapsule = "MainCapsule";

    /// <summary><c>AFlashFreezeArea.EventListeners_Server</c>: the shelters' doors and lamps.</summary>
    public const string Listeners = "EventListeners_Server";

    /// <summary>The radius of an area whose map doesn't set it, in centimetres (<c>AFlashFreezeArea</c>).</summary>
    public const double DefaultRadius = 10000;

    /// <summary>Half the height of one, in centimetres.</summary>
    public const double DefaultHalfHeight = 20000;

    /// <summary>Seconds between the shelters' doors getting power and their lamps turning on, which the lamps' Blueprint holds.</summary>
    public const double LampDelaySeconds = 5;

    /// <summary><c>AFlashFreeze.StormEndServerTime</c> before the first one has ended.</summary>
    public const double NotEndedTimestamp = -1;
}
