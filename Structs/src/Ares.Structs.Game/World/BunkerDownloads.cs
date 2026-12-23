using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The consoles in the Hidden Bunker that data is downloaded from: a player starts a download, someone stays near until it is
/// done, and the data is retrieved before the console reboots.
/// </summary>
/// <param name="Start">The interaction that starts a download.</param>
/// <param name="Retrieve">The interaction that retrieves the data.</param>
/// <param name="DownloadSeconds">Seconds a download takes.</param>
/// <param name="RetrieveSeconds">Seconds the data can be retrieved.</param>
/// <param name="RebootAfterRetrievalSeconds">Seconds the console reboots once the data was retrieved.</param>
/// <param name="RebootAfterFailureSeconds">Seconds it reboots after a download that failed.</param>
/// <param name="NoiseSeconds">Seconds ARCs hear a download, from its start.</param>
/// <param name="EnemyTable">Name of the enemy group table of the ARCs a download brings (<see cref="Enemies.EnemyTable"/>).</param>
/// <param name="EnemyCooldownSeconds">Seconds after a console brought ARCs before it brings any again.</param>
/// <param name="Points">The consoles, ordered by level and actor name (ordinal).</param>
public sealed record BunkerDownloads(
    BunkerInteraction Start,
    BunkerInteraction Retrieve,
    double DownloadSeconds,
    double RetrieveSeconds,
    double RebootAfterRetrievalSeconds,
    double RebootAfterFailureSeconds,
    double NoiseSeconds,
    string EnemyTable,
    double EnemyCooldownSeconds,
    ImmutableArray<BunkerDownloadPoint> Points);

/// <summary>A console data is downloaded from.</summary>
/// <param name="Cell">Level that places it.</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Location">Where it stands.</param>
/// <param name="Centre">Centre of the sphere someone has to stay in during a download.</param>
/// <param name="Radius">Radius of that sphere, in centimetres.</param>
/// <param name="EnemyLocation">Where the ARCs a download brings come to.</param>
/// <param name="InteractionLocation">Where its interactions are, which a player has to be near.</param>
public sealed record BunkerDownloadPoint(string Cell, string Actor, Vector3D Location, Vector3D Centre, double Radius, Vector3D EnemyLocation, Vector3D InteractionLocation);

/// <summary>State of a console (<c>EDownloadInteractionProximityState</c>).</summary>
public enum BunkerDownloadState
{
    /// <summary>A download can be started.</summary>
    Idle = 0,

    /// <summary>A download runs.</summary>
    Download = 1,

    /// <summary>The console reboots.</summary>
    Reboot = 2,

    /// <summary>The data can be retrieved.</summary>
    RetrieveData = 3,
}

/// <summary>The class of the consoles, their components and the script members the tables read.</summary>
public static class BunkerDownloadClasses
{
    /// <summary>Package of the consoles' Blueprint.</summary>
    public const string Package = "/Game/Pioneer/Interactables/DownloadInteractionProximity/BP_DownloadInteractionProximityItem";

    /// <summary>Class whose replication layout the consoles use: their Blueprint adds no replicated member.</summary>
    public const string ConsoleClass = ClassPaths.DownloadInteractionProximityItem;

    /// <summary>The interaction that starts a download.</summary>
    public const string StartComponent = "StartDownloadInteractionComponent";

    /// <summary>The interaction that retrieves the data.</summary>
    public const string RetrieveComponent = "RetrieveDownloadInteractionComponent";

    /// <summary>Name of a console's root component.</summary>
    public const string Root = "Root";

    /// <summary>The sphere someone has to stay in.</summary>
    public const string ProximitySphere = "ProximitySphere";

    /// <summary>The component that makes ARCs hear a download.</summary>
    public const string NoiseComponent = "NoiseComponent";

    /// <summary>Where the ARCs a download brings come to.</summary>
    public const string EnemyLocation = "AISpawnLocation";

    /// <summary>The component that brings ARCs.</summary>
    public const string EnemyComponent = "SpawnEnemySequenceComponent";

    /// <summary><c>USpawnEnemySequenceComponent.SneakyReinforcementSpawn</c>: the class that brings them.</summary>
    public const string EnemySequence = "SneakyReinforcementSpawn";

    /// <summary><c>USpawnEnemySequenceAbstractComponent.SpawnSequenceActivationCooldown</c>, from when it last brought ARCs.</summary>
    public const string EnemyCooldown = "SpawnSequenceActivationCooldown";

    /// <summary><c>USpawnEnemySequenceAbstractComponent.SpawnSequenceActivationCooldown</c> when nothing sets it.</summary>
    public const double DefaultEnemyCooldownSeconds = 120;

    /// <summary><c>ADownloadInteractionProximityItem.DownloadDuration</c>.</summary>
    public const string DownloadSeconds = "DownloadDuration";

    /// <summary><c>ADownloadInteractionProximityItem.DownloadDuration</c> when no Blueprint sets it.</summary>
    public const double DefaultDownloadSeconds = 120;

    /// <summary><c>ADownloadInteractionProximityItem.RetrieveDataDuration</c>.</summary>
    public const string RetrieveSeconds = "RetrieveDataDuration";

    /// <summary><c>ADownloadInteractionProximityItem.RetrieveDataDuration</c> when no Blueprint sets it.</summary>
    public const double DefaultRetrieveSeconds = 30;

    /// <summary><c>ADownloadInteractionProximityItem.RebootAfterRetrieveDataDuration</c>.</summary>
    public const string RebootAfterRetrievalSeconds = "RebootAfterRetrieveDataDuration";

    /// <summary><c>ADownloadInteractionProximityItem.RebootAfterRetrieveDataDuration</c> when no Blueprint sets it.</summary>
    public const double DefaultRebootAfterRetrievalSeconds = 300;

    /// <summary><c>ADownloadInteractionProximityItem.RebootAfterFailureDuration</c>.</summary>
    public const string RebootAfterFailureSeconds = "RebootAfterFailureDuration";

    /// <summary><c>ADownloadInteractionProximityItem.RebootAfterFailureDuration</c> when no Blueprint sets it.</summary>
    public const double DefaultRebootAfterFailureSeconds = 60;

    /// <summary><c>UAINoiseEventComponent.NoiseEvent</c>.</summary>
    public const string Noise = "NoiseEvent";

    /// <summary><c>FAINoiseEventData.NoiseTimeoutTime</c>.</summary>
    public const string NoiseSeconds = "NoiseTimeoutTime";

    /// <summary><c>FAINoiseEventData.NoiseTimeoutTime</c> when nothing sets it.</summary>
    public const double DefaultNoiseSeconds = 45;

    /// <summary>The consoles' Blueprint, with its class default.</summary>
    public static ArchetypeClass Console { get; } = new(
        $"{Package}.BP_DownloadInteractionProximityItem_C",
        $"{Package}.Default__BP_DownloadInteractionProximityItem_C");

    /// <summary>The console-state enum (<see cref="BunkerDownloadState"/>) as replication needs it.</summary>
    public static EnumDefinition ConsoleState { get; } = new(EnumPaths.EDownloadInteractionProximityState, 4, Enum.GetNames<BunkerDownloadState>());
}
