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
/// for it. The bridges that move are such parts too: one is where it lies flat or where it stands upright, and nowhere on its
/// way (<see cref="BridgeStates"/>).
/// </summary>
public sealed class DoorCollision
{
    // The door of a part that the raid has no state of, a puzzle's: never barricaded, and always closed. A bridge without a
    // state stays as the map places it: flat.
    private const int Unknown = -1;

    private readonly FrozenDictionary<int, (int Door, DoorPartKind Kind)> _parts;
    private readonly ILookup<(int Door, DoorPartKind Kind), int> _placements;
    private readonly DoorStates _states;
    private readonly BridgeStates? _bridges;

    // Which placements are parts of doors: asked for every body near a moving shape, where a dictionary would be slow.
    private readonly BitArray _isPart;

    /// <summary>Finds the doors of the map's door parts, and its bridges that move.</summary>
    /// <param name="map">The map's collision.</param>
    /// <param name="doors">The map's doors, by index.</param>
    /// <param name="states">Their states in the raid.</param>
    /// <param name="bridges">The raid's bridges that move, or null when it has none. The door of a bridge's part is then the group it moves with.</param>
    public DoorCollision(MapCollision map, IReadOnlyList<DoorPlacement> doors, DoorStates states, BridgeStates? bridges = null)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(doors);
        _states = states ?? throw new ArgumentNullException(nameof(states));
        _bridges = bridges;
        Dictionary<(string Cell, string Actor), int> indexes = doors.Index().ToDictionary(door => (door.Item.Cell, door.Item.Actor), door => door.Index);
        _parts = map.DoorParts.ToFrozenDictionary(part => part.Placement, part =>
        {
            string cell = map.Cells[map.Placements[part.Placement].CellIndex].PackageName;
            return (part.Kind is DoorPartKind.FlatBridge or DoorPartKind.RaisedBridge ? Group(cell, part.Door) : indexes.GetValueOrDefault((cell, part.Door), Unknown), part.Kind);
        });
        _placements = _parts.ToLookup(part => part.Value, part => part.Key);
        _isPart = new BitArray(map.Placements.Length);
        foreach (DoorPart part in map.DoorParts)
        {
            _isPart[part.Placement] = true;
        }

        return;

        int Group(string cell, string actor) => bridges?.Devices.Find(cell, actor) is { } bridge ? bridges.Devices.Bridges[bridge].Group : Unknown;
    }

    /// <summary>
    /// The placed bodies that went away since the last call, by index in <see cref="MapCollision.Placements"/>: barricades
    /// that came off, and leaves and bridges that moved. What rested on them has to fall.
    /// </summary>
    /// <returns>The placements; empty when nothing changed.</returns>
    public IReadOnlyList<int> TakeGone()
    {
        IReadOnlyList<(int Door, DoorPartKind Kind)> parts = _states.TakeGone();
        IReadOnlyList<(int Group, DoorPartKind Place)> bridges = _bridges?.TakeGone() ?? [];
        return parts.Count + bridges.Count == 0 ? [] : [.. parts.Concat(bridges).SelectMany(part => _placements[part])];
    }

    /// <summary>Whether a placed body is there: true for everything but the parts of doors.</summary>
    /// <param name="placement">Index in <see cref="MapCollision.Placements"/>.</param>
    /// <returns>False for the barricade of a door that is not barricaded, and for a leaf or a bridge that is not at that place of its two.</returns>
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
            DoorPartKind.Barricade => known && _states.Barricaded(part.Door),
            DoorPartKind.OpenLeaf => known && _states.IsOpen(part.Door),
            DoorPartKind.FlatBridge => !known || _bridges!.IsFlat(part.Door),
            DoorPartKind.RaisedBridge => known && _bridges!.IsRaised(part.Door),
            _ => !known || !_states.IsOpen(part.Door),
        };
    }
}
