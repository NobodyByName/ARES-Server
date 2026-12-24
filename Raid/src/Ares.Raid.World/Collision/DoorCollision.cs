using System.Collections;
using System.Collections.Frozen;
using Ares.Common.Maps;
using Ares.Raid.World.Actors;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Collision;

/// <summary>
/// Which parts of the map's doors are there right now: the boards and bars of a barricade only while its door is barricaded,
/// and each leaf either where it is closed or where it is open (<see cref="DoorStates.IsOpen"/>). The door's state is asked for
/// when a query of the <see cref="CollisionWorld"/> gets to such a part, so a change counts at once and no other query pays
/// for it.
/// </summary>
public sealed class DoorCollision
{
    // The door of a part that the raid has no state of, a puzzle's: never barricaded, and always closed.
    private const int Unknown = -1;

    private readonly FrozenDictionary<int, (int Door, DoorPartKind Kind)> _parts;
    private readonly ILookup<(int Door, DoorPartKind Kind), int> _placements;
    private readonly DoorStates _states;

    // Which placements are parts of doors: asked for every body near a moving shape, where a dictionary would be slow.
    private readonly BitArray _isPart;

    /// <summary>Finds the doors of the map's door parts.</summary>
    /// <param name="map">The map's collision.</param>
    /// <param name="doors">The map's doors, by index.</param>
    /// <param name="states">Their states in the raid.</param>
    public DoorCollision(MapCollision map, IReadOnlyList<DoorPlacement> doors, DoorStates states)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(doors);
        _states = states ?? throw new ArgumentNullException(nameof(states));
        Dictionary<(string Cell, string Actor), int> indexes = doors.Index().ToDictionary(door => (door.Item.Cell, door.Item.Actor), door => door.Index);
        _parts = map.DoorParts.ToFrozenDictionary(part => part.Placement,
            part => (indexes.GetValueOrDefault((map.Cells[map.Placements[part.Placement].CellIndex].PackageName, part.Door), Unknown), part.Kind));
        _placements = _parts.ToLookup(part => part.Value, part => part.Key);
        _isPart = new BitArray(map.Placements.Length);
        foreach (DoorPart part in map.DoorParts)
        {
            _isPart[part.Placement] = true;
        }
    }

    /// <summary>
    /// The placed bodies that went away since the last call, by index in <see cref="MapCollision.Placements"/>: barricades
    /// that came off and leaves that moved. What rested on them has to fall.
    /// </summary>
    /// <returns>The placements; empty when no door changed.</returns>
    public IReadOnlyList<int> TakeGone()
    {
        IReadOnlyList<(int Door, DoorPartKind Kind)> parts = _states.TakeGone();
        return parts.Count == 0 ? [] : [.. parts.SelectMany(part => _placements[part])];
    }

    /// <summary>Whether a placed body is there: true for everything but the parts of doors.</summary>
    /// <param name="placement">Index in <see cref="MapCollision.Placements"/>.</param>
    /// <returns>False for the barricade of a door that is not barricaded, and for a leaf that is at its other place.</returns>
    public bool Stands(int placement)
    {
        if (!_isPart[placement])
        {
            return true;
        }

        (int Door, DoorPartKind Kind) part = _parts[placement];
        bool known = part.Door != Unknown;
        return part.Kind switch
        {
            DoorPartKind.Barricade => known && _states.Breachable(part.Door),
            DoorPartKind.OpenLeaf => known && _states.IsOpen(part.Door),
            _ => !known || !_states.IsOpen(part.Door),
        };
    }
}
