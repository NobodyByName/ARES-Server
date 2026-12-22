using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The flare a raider fires on going down: a launcher (<c>ADBNOFlareLauncher</c>) attached above the downed character,
/// which launches the flare (<c>ADBNOFlareActor</c>) a moment later. The flare's flight runs on the server only; clients
/// follow its replicated movement. A character fires at most one flare per <see cref="Cooldown"/>.
/// </summary>
public static class DownedFlares
{
    /// <summary>The launcher class the server spawns, with its class default.</summary>
    public static ArchetypeClass Launcher { get; } = Archetype(ClassPaths.BpDbnoFlareLauncherC, GameNames.DownedActors.FlareLauncher);

    /// <summary>The flare class the server spawns, with its class default.</summary>
    public static ArchetypeClass Flare { get; } = Archetype(ClassPaths.BpDbnoFlareActorC, GameNames.DownedActors.Flare);

    /// <summary>Class whose replication layout the spawned launcher uses.</summary>
    public const string LauncherActorClass = ClassPaths.DbnoFlareLauncher;

    /// <summary>Class whose replication layout the spawned flare uses.</summary>
    public const string FlareActorClass = ClassPaths.DbnoFlareActor;

    /// <summary>
    /// Both classes' own net cull distance, in centimetres: the square root of their net cull distance squared (3e10). A
    /// server's replication policy may make them relevant farther than this.
    /// </summary>
    public const double NetCullDistance = 173205;

    /// <summary>Where the launcher sits relative to the downed character's root (its attachment's location offset), in centimetres.</summary>
    public static Vector3D LauncherOffset { get; } = new(0, 0, 100);

    /// <summary>The launcher's relative scale in its attachment.</summary>
    public static Vector3D LauncherScale { get; } = new(1, 1, 1);

    /// <summary>The scale a flare spawns with.</summary>
    public static Vector3D FlareScale { get; } = new(0.01, 0.01, 0.01);

    /// <summary>
    /// The flare's burning time both actors replicate (<c>TotalTime</c>), in seconds: how long the flare's effect plays on
    /// the clients.
    /// </summary>
    public const double TotalTime = 35;

    /// <summary>Seconds from the launcher's spawn to its flare's launch (the launcher's <c>SpawnDelay</c>).</summary>
    public const double FlareDelay = 0.5;

    /// <summary>Seconds from the launcher's spawn to its destruction (<c>ADBNOFlareLauncher.CleanupTime</c>).</summary>
    public const double LauncherLifetime = 3;

    /// <summary>
    /// Least seconds between two flares of one character (<c>APioneerPlayerCharacter.DBNOFlareCooldownTime</c>): going down
    /// again sooner fires none.
    /// </summary>
    public const double Cooldown = 15;

    /// <summary>Seconds a flare stuck under a ceiling waits before it fizzles out (<c>ADBNOFlareActor.TimeStuckThreshold</c>).</summary>
    public const double TimeStuckThreshold = 2;

    /// <summary>Seconds a flare takes to fizzle out (<c>ADBNOFlareActor.FizzleOutTime</c>); it is destroyed then.</summary>
    public const double FizzleOutTime = 3;

    /// <summary>
    /// The flare light's intensity (the class default of <c>FlarePointLight</c>), where its fizzle-out value
    /// (<c>FizzleOutValue</c>) starts before it falls to 0.
    /// </summary>
    public const double LightIntensity = 3000;

    // A Blueprint class path's class default: "Default__" and the class name, in the class's package.
    private static ArchetypeClass Archetype(string classPath, string className) =>
        new(classPath, $"{classPath[..classPath.LastIndexOf('.')]}.Default__{className}");
}

/// <summary>
/// Replicated properties of a downed flare launcher (<see cref="DownedFlares.LauncherActorClass"/>) or flare
/// (<see cref="DownedFlares.FlareActorClass"/>), as member paths and values for the property codec. A null member is not
/// sent. The attachment members belong to the launcher, the fizzle-out value to the flare.
/// </summary>
public sealed record DownedFlareProperties
{
    private const string AttachParentPath = $"{PropertyNames.AttachmentReplication}.{PropertyNames.AttachParent}";
    private const string LocationOffsetPath = $"{PropertyNames.AttachmentReplication}.{PropertyNames.LocationOffset}";
    private const string RelativeScalePath = $"{PropertyNames.AttachmentReplication}.{PropertyNames.RelativeScale3D}";

    /// <summary>The actor's role on the server.</summary>
    public NetRole? Role { get; init; }

    /// <summary>The actor's role on clients.</summary>
    public NetRole? RemoteRole { get; init; }

    /// <summary>Object id of the actor the launcher is attached to: the downed character.</summary>
    public ulong? AttachParent { get; init; }

    /// <summary>The launcher's location relative to its attach parent's root.</summary>
    public Vector3D? LocationOffset { get; init; }

    /// <summary>The launcher's scale relative to its attach parent's root.</summary>
    public Vector3D? RelativeScale { get; init; }

    /// <summary>The flare's location, velocity and physics state (<c>ReplicatedMovement</c>).</summary>
    public RepMovement? Movement { get; init; }

    /// <summary>The flare's burning time, in seconds (<c>TotalTime</c>).</summary>
    public double? TotalTime { get; init; }

    /// <summary>The flare light's intensity while it fizzles out (<c>FizzleOutValue</c>).</summary>
    public double? FizzleOutValue { get; init; }

    /// <summary>The values to send, by member path.</summary>
    /// <returns>Values typed for <see cref="ValueCodec"/>.</returns>
    public Dictionary<string, object?> ToValues()
    {
        Dictionary<string, object?> values = new(StringComparer.Ordinal);
        Add(values, PropertyNames.RemoteRole, (ulong?)RemoteRole);
        Add(values, AttachParentPath, AttachParent);
        Add(values, LocationOffsetPath, LocationOffset);
        Add(values, RelativeScalePath, RelativeScale);
        if (Movement is not null)
        {
            values[PropertyNames.ReplicatedMovement] = Movement;
        }

        Add(values, PropertyNames.Role, (ulong?)Role);
        Add(values, PropertyNames.TotalTime, TotalTime);
        Add(values, PropertyNames.FizzleOutValue, FizzleOutValue);
        return values;
    }

    /// <summary>Reads decoded values.</summary>
    /// <param name="values">Values by member path, as <see cref="ValueCodec"/> types them.</param>
    /// <returns>The properties.</returns>
    /// <exception cref="InvalidPacketException">A member is not a launcher or flare property, or has the wrong type.</exception>
    public static DownedFlareProperties FromValues(IReadOnlyDictionary<string, object?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        DownedFlareProperties result = new();
        foreach ((string path, object? value) in values)
        {
            result = path switch
            {
                PropertyNames.RemoteRole => result with { RemoteRole = (NetRole)Get<ulong>(value) },
                PropertyNames.Role => result with { Role = (NetRole)Get<ulong>(value) },
                AttachParentPath => result with { AttachParent = Get<ulong>(value) },
                LocationOffsetPath => result with { LocationOffset = Get<Vector3D>(value) },
                RelativeScalePath => result with { RelativeScale = Get<Vector3D>(value) },
                PropertyNames.ReplicatedMovement => result with { Movement = value as RepMovement ?? throw Invalid() },
                PropertyNames.TotalTime => result with { TotalTime = Get<double>(value) },
                PropertyNames.FizzleOutValue => result with { FizzleOutValue = Get<double>(value) },
                _ => throw new InvalidPacketException("Not a supported downed flare property"),
            };
        }

        return result;
    }

    private static void Add<T>(Dictionary<string, object?> values, string path, T? value)
        where T : struct
    {
        if (value is { } present)
        {
            values[path] = present;
        }
    }

    private static T Get<T>(object? value)
        where T : struct => value is T typed ? typed : throw Invalid();

    private static InvalidPacketException Invalid() => new("Downed flare value has the wrong type");
}
