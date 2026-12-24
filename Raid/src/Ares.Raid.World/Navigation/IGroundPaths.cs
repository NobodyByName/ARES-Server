using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Navigation;

/// <summary>A place on a map's ground.</summary>
/// <param name="Place">The place, in world centimetres.</param>
/// <param name="Piece">The connected piece of the ground it is on: no way leads from one piece to another.</param>
public readonly record struct GroundSpot(Vector3D Place, int Piece);

/// <summary>Finds ways over a map's ground for an ARC that rolls or walks.</summary>
public interface IGroundPaths
{
    /// <summary>The highest step these ways lead over, in centimetres.</summary>
    double StepHeight => 0;

    /// <summary>Finds a way between two places.</summary>
    /// <param name="from">Where the ARC is, in world centimetres.</param>
    /// <param name="to">Where it wants to go, in world centimetres.</param>
    /// <returns>
    /// The corners to steer through in order, the last one as near to <paramref name="to"/> as the ground allows; empty when
    /// there is no ground near either place or no way between them. Their heights are only approximate: the map's collision
    /// says where the floor is.
    /// </returns>
    IReadOnlyList<Vector3D> Find(Vector3D from, Vector3D to);

    /// <summary>
    /// Finds a way for a large ARC, whose ground ends far from walls: it may itself be off that ground, such as after a jump,
    /// and most places players are at are.
    /// </summary>
    /// <param name="from">Where the ARC is, in world centimetres.</param>
    /// <param name="to">Where it wants to go, in world centimetres.</param>
    /// <param name="reach">How far from there the way may end, in centimetres.</param>
    /// <returns>The corners, as <see cref="Find"/> gives them; the first is where it comes back onto the ground when it is off it.</returns>
    IReadOnlyList<Vector3D> Approach(Vector3D from, Vector3D to, double reach) => Find(from, to);

    /// <summary>The place on the ground nearest a point.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="maxDistance">How far to look, in centimetres.</param>
    /// <returns>The place, or null when there is no ground that near.</returns>
    Vector3D? Nearest(Vector3D point, double maxDistance);

    /// <summary>The place nearest a point as seen from above, on one connected piece of the ground, not far above or below it.</summary>
    /// <param name="point">The point, in world centimetres.</param>
    /// <param name="maxDistance">How far to look, in centimetres.</param>
    /// <param name="piece">The piece (<see cref="GroundSpot.Piece"/>), or null for any.</param>
    /// <returns>The place, or null when there is no such ground that near.</returns>
    GroundSpot? Spot(Vector3D point, double maxDistance, int? piece);

    /// <summary>Whether a piece of the ground is large enough for the ARC to walk around on, unlike the top of a rock.</summary>
    /// <param name="piece">The piece (<see cref="GroundSpot.Piece"/>).</param>
    /// <returns>Whether it is.</returns>
    bool IsRoomy(int piece) => true;

    /// <summary>
    /// Where to start among places to walk between: ground can be cut off from the rest of the map, such as the top of a rock,
    /// and what starts there never gets away.
    /// </summary>
    /// <param name="near">Where the ARC would start, in world centimetres.</param>
    /// <param name="places">The places it is to walk between.</param>
    /// <param name="maxDistance">How far from a point its place on the ground may be, in centimetres.</param>
    /// <returns>The place nearest to <paramref name="near"/> from which most of the places can be reached, or null when none of them is near the ground.</returns>
    Vector3D? Start(Vector3D near, IReadOnlyList<Vector3D> places, double maxDistance);
}
