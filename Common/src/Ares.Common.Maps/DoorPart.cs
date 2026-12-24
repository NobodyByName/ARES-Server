namespace Ares.Common.Maps;

/// <summary>What a placed body is of the door it belongs to.</summary>
public enum DoorPartKind : byte
{
    /// <summary>A board or bar nailed over the door: it is there only while the door is barricaded.</summary>
    Barricade = 0,

    /// <summary>A moving part of the door, where it is while the door is closed.</summary>
    ClosedLeaf = 1,

    /// <summary>A moving part of the door, where it is once the door is open.</summary>
    OpenLeaf = 2,
}

/// <summary>A placed body that collides only while its door is in some state.</summary>
/// <param name="Placement">Index in <see cref="MapCollision.Placements"/>; the door is in the placement's cell.</param>
/// <param name="Door">Name of the door's actor in that cell.</param>
/// <param name="Kind">What the body is of the door.</param>
public readonly record struct DoorPart(int Placement, string Door, DoorPartKind Kind);
