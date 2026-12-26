using System.Collections.Frozen;
using Ares.Common.Maps;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Game.Collision;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Raid.World.Navigation;

/// <summary>
/// Where the bridges that move lie on a map's ground. A <see cref="GroundMesh"/> leads over them as if they always lay flat,
/// so a search has to ask for each step whether it goes over one (<see cref="Crosses"/>). Built once and shared by every raid
/// on the map; read-only.
/// </summary>
public sealed class GroundDecks
{
    // How far from the ends of a bridge a step is still on the bank, and how far below and above it the ground is still the
    // bridge's, in centimetres.
    private const double Bank = 100;
    private const double Below = 50;
    private const double Above = 100;

    // The bridges that each polygon near one may lead over.
    private readonly FrozenDictionary<int, Deck[]> _decks;

    private GroundDecks(GroundMesh mesh, IReadOnlyList<Deck> decks) =>
        _decks = decks.SelectMany(deck => mesh.Touching(deck.WorldLow, deck.WorldHigh), (deck, polygon) => (deck, polygon))
            .GroupBy(entry => entry.polygon, entry => entry.deck).ToFrozenDictionary(entry => entry.Key, entry => entry.ToArray());

    /// <summary>The bridges of a map on each of its meshes.</summary>
    /// <param name="map">The map's collision, which knows where the bridges lie.</param>
    /// <param name="devices">The map's bridges.</param>
    /// <param name="meshes">The map's ground for each body size.</param>
    /// <returns>The bridges by body size, without the meshes that lead over none.</returns>
    public static IReadOnlyDictionary<string, GroundDecks> Of(MapCollision map, BridgeDevices devices, IReadOnlyDictionary<string, GroundMesh> meshes)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(devices);
        ArgumentNullException.ThrowIfNull(meshes);
        Deck[] decks =
        [
            .. from part in map.DoorParts
               where part.Kind == DoorPartKind.FlatBridge
               let placement = map.Placements[part.Placement]
               let bridge = devices.Find(map.Cells[placement.CellIndex].PackageName, part.Door)
               where bridge is not null
               select Deck.Of(placement, map.LocalBounds(part.Placement), devices.Bridges[bridge.Value].Group),
        ];
        return meshes.Select(mesh => (mesh.Key, Decks: new GroundDecks(mesh.Value, decks))).Where(mesh => mesh.Decks._decks.Count > 0)
            .ToFrozenDictionary(mesh => mesh.Key, mesh => mesh.Decks, StringComparer.Ordinal);
    }

    /// <summary>Whether a polygon may lead over a bridge.</summary>
    /// <param name="polygon">The polygon.</param>
    /// <returns>True when it does; the rest of it is solid ground.</returns>
    internal bool LiesOn(int polygon) => _decks.ContainsKey(polygon);

    /// <summary>Whether a step goes over a bridge that is not there.</summary>
    /// <param name="polygon">The polygon the step is on.</param>
    /// <param name="from">Where it starts.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="isFlat">Whether the bridges of a group lie flat.</param>
    /// <returns>True when it does; a step that only touches the end of a bridge does not.</returns>
    internal bool Crosses(int polygon, Double3 from, Double3 to, Func<int, bool> isFlat) =>
        _decks.TryGetValue(polygon, out Deck[]? decks) && AnyGone(decks, from, to, isFlat);

    // Apart from the look at the polygon, which a search does for each of its steps: only this costs memory.
    private static bool AnyGone(Deck[] decks, Double3 from, Double3 to, Func<int, bool> isFlat) =>
        Array.Exists(decks, deck => !isFlat(deck.Group) && deck.IsOn(from, to));

    // The space over a flat bridge that belongs to it, in the bridge's own axes.
    private readonly record struct Deck(int Group, Double3 Origin, Quaternion Rotation, Double3 Low, Double3 High)
    {
        public Double3 WorldLow => Corners().Aggregate(Double3.Min);

        public Double3 WorldHigh => Corners().Aggregate(Double3.Max);

        public static Deck Of(BodyPlacement placement, BoundingBox bounds, int group)
        {
            (Double3 low, Double3 high) = (Double3.From(bounds.Minimum), Double3.From(bounds.Maximum));
            Double3 size = high - low;
            Double3 bank = size.X > size.Y ? new Double3(Math.Min(Bank, size.X / 2), 0, 0) : new Double3(0, Math.Min(Bank, size.Y / 2), 0);
            return new Deck(group, Double3.From(placement.Translation), placement.Rotation, low + bank - new Double3(0, 0, Below), high - bank + new Double3(0, 0, Above));
        }

        // Cuts the step down to what is between each pair of sides; something is left when it passes through.
        public bool IsOn(Double3 from, Double3 to)
        {
            Double3 start = (from - Origin).RotateInverse(Rotation);
            Double3 way = (to - Origin).RotateInverse(Rotation) - start;
            (double first, double last) = (0, 1);
            return Cut(start.X, way.X, Low.X, High.X, ref first, ref last) && Cut(start.Y, way.Y, Low.Y, High.Y, ref first, ref last)
                && Cut(start.Z, way.Z, Low.Z, High.Z, ref first, ref last);
        }

        private static bool Cut(double start, double way, double low, double high, ref double first, ref double last)
        {
            if (way == 0)
            {
                return start >= low && start <= high;
            }

            (double enters, double leaves) = ((low - start) / way, (high - start) / way);
            first = Math.Max(first, Math.Min(enters, leaves));
            last = Math.Min(last, Math.Max(enters, leaves));
            return first <= last;
        }

        private IEnumerable<Double3> Corners()
        {
            for (int corner = 0; corner < 8; corner++)
            {
                Double3 local = new((corner & 1) == 0 ? Low.X : High.X, (corner & 2) == 0 ? Low.Y : High.Y, (corner & 4) == 0 ? Low.Z : High.Z);
                yield return Origin + local.Rotate(Rotation);
            }
        }
    }
}
