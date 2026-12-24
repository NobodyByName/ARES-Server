using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The boxes on the roofs of a map's launch towers (<c>BP_LaunchTowerLootActivity</c>), in rounds with the Launch Tower Loot
/// condition. A raider turns one on, it makes noise and brings ARCs for a while, and then it opens.
/// </summary>
/// <param name="Unlock">How a raider turns one on.</param>
/// <param name="UnlockLocation">Where that interaction is, relative to the box.</param>
/// <param name="WaitSeconds">Seconds between that and the box opening.</param>
/// <param name="Waves">The ARCs that come, at a place relative to the box.</param>
/// <param name="Container">What it holds and how raiders search it.</param>
/// <param name="Spots">Where the boxes stand, ordered by cell, then by actor name (ordinal).</param>
public sealed record LaunchTowerBoxes(
    BunkerInteraction Unlock,
    Vector3D UnlockLocation,
    double WaitSeconds,
    BunkerWaves Waves,
    BeaconContainer Container,
    ImmutableArray<LaunchTowerBoxSpot> Spots);

/// <summary>Where a box of a launch tower stands.</summary>
/// <param name="Cell">Package of the level its spawner is in.</param>
/// <param name="Actor">Name of the spawner.</param>
/// <param name="Location">Where it stands.</param>
/// <param name="Rotation">How it is turned.</param>
public sealed record LaunchTowerBoxSpot(string Cell, string Actor, Vector3D Location, Rotator Rotation)
{
    /// <summary>A place given relative to the box, in the world.</summary>
    /// <param name="offset">The place, relative to the box.</param>
    /// <returns>The place in world centimetres.</returns>
    public Vector3D Place(Vector3D offset)
    {
        Vector3D turned = Rotation.Rotate(offset);
        return new Vector3D(Location.X + turned.X, Location.Y + turned.Y, Location.Z + turned.Z);
    }
}

/// <summary>The class of the boxes on the launch towers, their components and the script members the tables read.</summary>
public static class LaunchTowerBoxClasses
{
    /// <summary>Package of the box's Blueprint.</summary>
    public const string Package = "/Game/Pioneer/Interactables/LootActivity/BP_LaunchTowerLootActivity";

    /// <summary>The box's Blueprint, with its class default.</summary>
    public static ArchetypeClass Box { get; } = new($"{Package}.BP_LaunchTowerLootActivity_C", $"{Package}.Default__BP_LaunchTowerLootActivity_C");

    /// <summary>Class whose replication layout a box uses: its Blueprint adds no replicated member.</summary>
    public const string BoxClass = ClassPaths.SimpleLootActivity;

    /// <summary>Script class of the actors that spawn the boxes.</summary>
    public const string SpawnerClass = "/Script/Angelscript.ActorSpawner";

    /// <summary><c>AActorSpawner.RotationMethod</c>: 0 places an actor turned like its spawner.</summary>
    public const string SpawnerRotation = "RotationMethod";

    /// <summary>Tag of what a box holds.</summary>
    public const string LootType = "Loot.Container.LaunchTowerLootActivity";

    /// <summary>The interaction that turns a box on.</summary>
    public const string UnlockInteraction = "UnlockInteraction";

    /// <summary>The interaction that searches an open box.</summary>
    public const string SearchInteraction = "LootInteraction";

    /// <summary>The component that says what a search counts as.</summary>
    public const string Quests = "LootQuestComponent";

    /// <summary>The component that opens the box (<see cref="LootActivityState"/>).</summary>
    public const string LootState = "LootStateMachineComponent";

    /// <summary><c>ULootStateMachineComponent.bGoToPostUnlockingWaitState</c>: whether the box waits before it opens.</summary>
    public const string Waits = "bGoToPostUnlockingWaitState";

    /// <summary><c>ULootStateMachineComponent.PostUnlockingWaitTime</c>, in seconds.</summary>
    public const string WaitSeconds = "PostUnlockingWaitTime";

    /// <summary>The component that brings the ARCs.</summary>
    public const string WaveComponent = "SpawnEnemySequenceComponent";

    /// <summary>The component that stands where they come.</summary>
    public const string WaveLocation = "EnemySpawnLocation";
}
