using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>Finds the doors a device powers among the map's.</summary>
internal static class PoweredDoors
{
    /// <summary>The doors a device powers, by index.</summary>
    /// <param name="device">The device's actor name, for the error.</param>
    /// <param name="doors">The doors it powers.</param>
    /// <param name="placements">The map's doors, by index.</param>
    /// <returns>Each door's index and whether it opens by itself when it gets power.</returns>
    /// <exception cref="WorldPreparationException">One of them is not a door of the map.</exception>
    public static (int Door, bool Opens)[] Of(string device, ImmutableArray<PoweredDoor> doors, ImmutableArray<DoorPlacement> placements) =>
    [
        .. doors.Select(door => placements.Index().Where(placed => placed.Item.Cell == door.Cell && placed.Item.Actor == door.Actor).Select(placed => (int?)placed.Index).FirstOrDefault() is { } index
            ? (index, door.OpensWithPower)
            : throw new WorldPreparationException($"{device} powers {door.Actor}, which is not a door of the map")),
    ];
}
