using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>
/// A made-up Harvester on a map with nothing else on it, so its tests need no map that has one: the game's own tables, and of
/// the Dam only what a raid cannot start without.
/// </summary>
internal static class SyntheticHarvester
{
    /// <summary>The level that places the Harvester.</summary>
    public const string Cell = "/Game/Synthetic/Cells/Harvester";

    private const string PryAnimation = "DA_InteractionAnimation_PryFromAbove";

    private static readonly Lazy<RaidGameData> s_raid = new(Create, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// How far above the character's origin the lockers' hatches are, in their order: at its height, above its head and below
    /// its knees.
    /// </summary>
    public static IReadOnlyList<double> HatchHeights { get; } = [0, 100, -75];

    /// <summary>The raid rules of its map.</summary>
    public static RaidGameData Raid
    {
        get
        {
            _ = RealGameData.Require();
            return s_raid.Value;
        }
    }

    private static RaidGameData Create()
    {
        GameDataSet data = RealGameData.Data;
        MapData dam = RealGameData.Dam;
        Vector3D place = dam.PlayerStarts.First(start => start.ClassName == PlayerStartClassNames.Group).RootLocation;
        string animation = data.Movement.InteractNodeContainers.First(container => container.Path.EndsWith(PryAnimation, StringComparison.Ordinal)).Path;
        HarvesterLocker[] lockers = [.. HatchHeights.Select((height, index) => Locker($"Locker_{index}", new Vector3D(place.X + (500 * index), place.Y + 1000, place.Z), height, animation))];
        HarvesterCore core = HarvesterCoreStatesTests.Core with
        {
            Containers = [.. HarvesterCoreClasses.Containers.Select(names => new HarvesterCoreContainer(names.Interaction, names.Container, place, default, 0.2, "Loot.Activity.Harvester.Core.02", 4))],
        };
        MapData map = new SyntheticGameData().WithMap(content => content with
        {
            World = dam.World,
            GameMode = dam.GameMode,
            DataLayers = dam.DataLayers,
            PlayerStarts = dam.PlayerStarts,
            PlayableAreas = dam.PlayableAreas,
            Rounds = dam.Rounds,
            LightingScenarios = dam.LightingScenarios,
            RoundLightingGroups = [.. dam.RoundLightingGroups.Select(group => new RoundLightingGroup(group.Key, group.Value))],
            ExtractionHatch = dam.ExtractionHatch,
            StreamingCells = [.. content.StreamingCells, Cell],
            LootSocketMeshes = [],
            LootSockets = [],
            LooseItemSockets = [],
            PlacedLoot = [],
            Ladders = [],
            Doors = [.. content.Doors, Door(place)],
            Harvesters = [new Harvester(null, Cell, [.. lockers], core)],
        }).Build().Maps[0];
        return new RaidGameData(data, map, ShippedContent.Value);
    }

    private static DoorPlacement Door(Vector3D place) => new(Cell, "HarvesterDoor")
    {
        ButtonPlaces = new DoorButtonPlaces(Exterior: place, Interior: new Vector3D(place.X, place.Y + 100, place.Z)),
        OpeningSeconds = 1,
        Held = new HeldDoor(Exterior: new DoorHold(0.2, 3), Interior: new DoorHold(0.8, 3), OpenSeconds: 5),
    };

    private static HarvesterLocker Locker(string actor, Vector3D place, double hatchHeight, string animation) =>
        new(actor, place, new BunkerInteraction(StandardInteractionType.Hold, 5, 0.2, animation), new Vector3D(place.X + 50, place.Y, place.Z + hatchHeight), 90, KeepsProgress: true, place,
            default, 0.2, "Loot.Activity.Harvester.SimpleLootContainer_01", 4);
}
