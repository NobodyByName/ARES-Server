using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// A part of an ARC that its debris list (<see cref="ArcDebrisList"/>) names once it has come off. The client leaves such
/// a part where it was, whole, until the list names it, and then places it where the list says.
/// </summary>
/// <param name="PartId">The part.</param>
/// <param name="Body">How it falls, or null for a part that is only named: it goes without a place of its own.</param>
public sealed record ArcPiece(int PartId, ArcPieceBody? Body)
{
    /// <summary>Whether it comes off with the wreck when the ARC dies; else it does only when it is broken off before.</summary>
    public bool WithWreck { get; init; } = true;

    /// <summary>
    /// The part it carries, listed after it: its wreck names it only when that part was still on it. Null for a part named
    /// whatever else came off.
    /// </summary>
    public int? Carries { get; init; }
}

/// <summary>The body of a part that falls by itself.</summary>
/// <param name="Offset">Where the part sits on the ARC, in the ARC's own axes, in centimetres.</param>
/// <param name="Rotation">How the part is turned on the ARC.</param>
/// <param name="Center">The middle of the part, in the part's own axes, in centimetres.</param>
/// <param name="Radius">The radius of the ball it collides as, around its middle, in centimetres.</param>
public sealed record ArcPieceBody(Vector3D Offset, Quaternion Rotation, Vector3D Center, double Radius);
