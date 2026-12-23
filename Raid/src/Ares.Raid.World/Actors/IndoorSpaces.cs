using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>
/// Tells indoors from outdoors by the boxes a map places: inside an override box, that box decides; elsewhere a point in
/// any indoor box is indoors. The boxes are looked up by a grid over the ground, so a query only tests the ones nearby.
/// </summary>
public sealed class IndoorSpaces
{
    // Side of a grid square, in centimetres: most boxes are a room or a house.
    private const double SquareSize = 2000;

    // Height above the feet of the point that decides whether a character is indoors: its capsule's centre.
    private const double StandingCentre = 92;
    private const double CrouchedCentre = 60;

    private readonly Dictionary<(int X, int Y), IndoorVolumePlacement[]> _squares;

    /// <summary>Indexes the boxes a raid has.</summary>
    /// <param name="volumes">The map's boxes.</param>
    /// <param name="activeDataLayers">The raid's active data layers: a box of another layer is not there.</param>
    public IndoorSpaces(IReadOnlyList<IndoorVolumePlacement> volumes, IReadOnlyCollection<string> activeDataLayers)
    {
        ArgumentNullException.ThrowIfNull(volumes);
        ArgumentNullException.ThrowIfNull(activeDataLayers);
        Dictionary<(int X, int Y), List<IndoorVolumePlacement>> squares = [];

        // The override boxes come first in each square, so the first box that holds a point decides.
        foreach (IndoorVolumePlacement volume in volumes.Where(volume => volume.DataLayer is null || activeDataLayers.Contains(volume.DataLayer))
            .OrderBy(volume => volume.Kind == IndoorVolumeKind.Indoor))
        {
            (Vector3D low, Vector3D high) = Bounds(volume);
            for (int x = Square(low.X); x <= Square(high.X); x++)
            {
                for (int y = Square(low.Y); y <= Square(high.Y); y++)
                {
                    if (!squares.TryGetValue((x, y), out List<IndoorVolumePlacement>? square))
                    {
                        squares[(x, y)] = square = [];
                    }

                    square.Add(volume);
                }
            }
        }

        _squares = squares.ToDictionary(square => square.Key, square => square.Value.ToArray());
    }

    /// <summary>The point that decides whether a character is indoors.</summary>
    /// <param name="feet">Where it stands.</param>
    /// <param name="crouched">Whether its capsule is the crouched one.</param>
    /// <returns>The point to ask <see cref="IsIndoors"/> for.</returns>
    public static Vector3D BodyOf(Vector3D feet, bool crouched) => feet with { Z = feet.Z + (crouched ? CrouchedCentre : StandingCentre) };

    /// <summary>Whether a point is indoors.</summary>
    /// <param name="point">World location, in centimetres.</param>
    /// <returns>True indoors.</returns>
    public bool IsIndoors(Vector3D point)
    {
        if (!_squares.TryGetValue((Square(point.X), Square(point.Y)), out IndoorVolumePlacement[]? square))
        {
            return false;
        }

        int first = 0;
        while (first < square.Length && !Contains(square[first], point))
        {
            first++;
        }

        return first < square.Length && square[first].Kind != IndoorVolumeKind.ColdOverride;
    }

    private static int Square(double coordinate) => (int)Math.Floor(coordinate / SquareSize);

    private static bool Contains(IndoorVolumePlacement volume, Vector3D point)
    {
        Vector3D local = volume.Rotation.Unrotate(new Vector3D(point.X - volume.Center.X, point.Y - volume.Center.Y, point.Z - volume.Center.Z));
        return Math.Abs(local.X) <= volume.HalfExtent.X && Math.Abs(local.Y) <= volume.HalfExtent.Y && Math.Abs(local.Z) <= volume.HalfExtent.Z;
    }

    // The upright box around a volume.
    private static (Vector3D Low, Vector3D High) Bounds(IndoorVolumePlacement volume)
    {
        Vector3D x = volume.Rotation.Rotate(new Vector3D(volume.HalfExtent.X, 0, 0));
        Vector3D y = volume.Rotation.Rotate(new Vector3D(0, volume.HalfExtent.Y, 0));
        Vector3D z = volume.Rotation.Rotate(new Vector3D(0, 0, volume.HalfExtent.Z));
        Vector3D reach = new(Math.Abs(x.X) + Math.Abs(y.X) + Math.Abs(z.X), Math.Abs(x.Y) + Math.Abs(y.Y) + Math.Abs(z.Y), Math.Abs(x.Z) + Math.Abs(y.Z) + Math.Abs(z.Z));
        return (new Vector3D(volume.Center.X - reach.X, volume.Center.Y - reach.Y, volume.Center.Z - reach.Z),
            new Vector3D(volume.Center.X + reach.X, volume.Center.Y + reach.Y, volume.Center.Z + reach.Z));
    }
}
