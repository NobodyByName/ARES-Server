using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// A part of an ARC that its debris list (<see cref="ArcDebrisList"/>) names once it has come off. The client leaves such
/// a part where it was, whole, until the list names it, and then places it where the list says.
/// </summary>
/// <param name="PartId">The part.</param>
/// <param name="Body">
/// How it falls, or null for a part the server never moves: the client lets it fall by itself from the start, and the list
/// names it without a place.
/// </param>
public sealed record ArcPiece(int PartId, ArcPieceBody? Body)
{
    /// <summary>
    /// What keeps the server moving it, for a part with a <see cref="Body"/> that is the client's once nothing sits on it any
    /// more; the list then keeps its last place. Null for a part the server moves until it lies still.
    /// </summary>
    public ArcPieceHold? Held { get; init; }

    /// <summary>Whether it comes off with the wreck when the ARC dies; else it does only when it is broken off before.</summary>
    public bool WithWreck { get; init; } = true;

    /// <summary>
    /// The part it carries, listed after it: its wreck names it only when that part was still on it. Null for a part named
    /// whatever else came off.
    /// </summary>
    public int? Carries { get; init; }
}

/// <summary>
/// The parts that sit on a part that comes off (<see cref="ArcPiece.Held"/>). Each of them goes at once with it, or some time
/// after it; the last one to go lets the part go. When all go at once, the server never moves the part.
/// </summary>
/// <param name="Parts">How many there are.</param>
/// <param name="Chance">The chance of each to go later, from 0 to 1.</param>
/// <param name="Least">The shortest time after which one goes later, in seconds.</param>
/// <param name="Most">The longest, in seconds.</param>
public sealed record ArcPieceHold(int Parts, double Chance, double Least, double Most)
{
    /// <summary>How long the part is held, for one that comes off.</summary>
    /// <param name="random">What draws it.</param>
    /// <returns>The time in seconds, or null when nothing holds it.</returns>
    public double? Draw(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        double? held = null;
        for (int part = 0; part < Parts; part++)
        {
            if (random.NextDouble() < Chance)
            {
                held = Math.Max(held ?? 0, Least + (random.NextDouble() * (Most - Least)));
            }
        }

        return held;
    }
}

/// <summary>The body of a part that falls by itself.</summary>
/// <param name="Offset">Where the part sits on the ARC, in the ARC's own axes, in centimetres.</param>
/// <param name="Rotation">How the part is turned on the ARC.</param>
/// <param name="Center">The middle of the part, in the part's own axes, in centimetres.</param>
/// <param name="Radius">The radius of the ball it collides as, around its middle, in centimetres; 0 for a part nothing stops.</param>
public sealed record ArcPieceBody(Vector3D Offset, Quaternion Rotation, Vector3D Center, double Radius);
