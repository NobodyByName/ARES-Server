using Ares.Common.GameData;
using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The inside of the fallen Emperor on Pendola Pass.</content>
public sealed partial class RaidWorld
{
    /// <summary>What works inside the fallen Emperor, or null on a map without it. Used on the game loop only.</summary>
    public EmperorInteriorStates? Emperor { get; }

    /// <summary>How clients get that, or null on a map without it.</summary>
    public EmperorInteriorCatalog? EmperorCatalog { get; }

    /// <summary>The weak points inside the fallen Emperor, or null on a map without it.</summary>
    internal WeakPointGroup? EmperorWeakPoints => field ??= Emperor is { } emperor && EmperorCatalog is { } catalog
        ? new WeakPointGroup(Collision, emperor, emperor.WeakPoint(0), emperor.Places, catalog.WeakPoint, emperor.Vulnerable, emperor.Hurt)
        : null;

    // The devices of a raid that begins. They wait for a raider to unlock the gate, one of the map's doors.
    private static EmperorInteriorStates? OpenEmperor(MapData map, DoorStates doors)
    {
        if (map.EmperorInterior is not { } design)
        {
            return null;
        }

        int gate = map.Doors.Index().First(door => door.Item.Cell == design.Cell && door.Item.Actor == design.Gate).Index;
        return new EmperorInteriorStates(design, () => !doors.RoomLocked(gate));
    }
}
