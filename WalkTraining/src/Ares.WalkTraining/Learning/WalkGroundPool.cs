using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.WalkTraining.Places;

namespace Ares.WalkTraining.Learning;

/// <summary>The grounds ARCs learn on. Each is built once, when one first gets there, and shared by all.</summary>
/// <param name="variants">How many grounds there are of each kind and level.</param>
/// <param name="seed">Seed of the grounds: other ones than those a walk is measured at.</param>
/// <param name="maps">Finds the ground of the maps, for each level, once one first gets there; none without it.</param>
internal sealed class WalkGroundPool(int variants, int seed, Func<IReadOnlyList<IReadOnlyList<WalkPlace>>>? maps = null)
{
    // Far from the seeds of the grounds a walk is measured at (WalkLadder).
    private const int FirstSeed = 1000000;

    // So many places where somebody fell are kept at most, and a new try starts so far before one, in centimetres.
    private const int MostFalls = 1000;
    private const double Before = 1000;

    private readonly List<WalkPlace> _falls = [];

    private readonly Lazy<IReadOnlyList<IReadOnlyList<WalkPlace>>> _maps = new(maps ?? (static () => throw new InvalidOperationException("These ARCs have no maps to learn on")));

    private readonly Lazy<(WalkPlace Place, CollisionWorld? World)>[] _grounds =
    [
        .. from kind in WalkGrounds.Kinds
           from level in Enumerable.Range(0, WalkGrounds.Levels)
           from variant in Enumerable.Range(0, variants)
           select new Lazy<(WalkPlace, CollisionWorld?)>(() =>
           {
               WalkPlace place = WalkGrounds.Make(kind, level, FirstSeed + (seed * 1000) + (variant * WalkGrounds.Levels) + level);
               return (place, place.Ground());
           }),
    ];

    // Level ground by its name among the kinds.
    private const string Level = "open";

    // The ground of the maps.
    private const string Maps = "maps";

    /// <summary>The kinds of hard ground to learn on: those that are made up, and the maps.</summary>
    public static IReadOnlyList<string> Kinds { get; } = [.. WalkGrounds.Kinds, Maps];

    /// <summary>Whether a kind of ground is that of the maps.</summary>
    /// <param name="kind">The index of the kind.</param>
    /// <returns><see langword="true"/> for the maps.</returns>
    public static bool IsMap(int kind) => kind == WalkGrounds.Kinds.Count;

    /// <summary>Whether level ground comes next.</summary>
    /// <param name="shares">How often each kind comes, against the others; <c>open</c> is level ground.</param>
    /// <param name="random">By chance.</param>
    /// <returns><see langword="true"/> for level ground.</returns>
    public static bool IsOpen(IReadOnlyDictionary<string, double> shares, Random random) => random.NextDouble() * shares.Values.Sum() < shares.GetValueOrDefault(Level);

    /// <summary>Picks a kind of hard ground.</summary>
    /// <param name="shares">How often each kind comes, against the others.</param>
    /// <param name="random">Which.</param>
    /// <returns>Its index, or -1 when there is only level ground.</returns>
    public static int Pick(IReadOnlyDictionary<string, double> shares, Random random)
    {
        double left = random.NextDouble() * (shares.Values.Sum() - shares.GetValueOrDefault(Level));
        for (int kind = 0; kind < Kinds.Count; kind++)
        {
            left -= shares.GetValueOrDefault(Kinds[kind]);
            if (left < 0)
            {
                return kind;
            }
        }

        return -1;
    }

    /// <summary>A ground.</summary>
    /// <param name="kind">The index of its kind.</param>
    /// <param name="level">How hard it is.</param>
    /// <param name="random">Which one.</param>
    /// <returns>The place and its ground.</returns>
    public (WalkPlace Place, CollisionWorld? World) Get(int kind, int level, Random random)
    {
        if (kind < WalkGrounds.Kinds.Count)
        {
            return _grounds[(((kind * WalkGrounds.Levels) + level) * variants) + random.Next(variants)].Value;
        }

        IReadOnlyList<WalkPlace> stretches = _maps.Value[level];
        WalkPlace stretch = stretches[random.Next(stretches.Count)];
        return (stretch, stretch.World);
    }

    /// <summary>Keeps where somebody fell on a map, to try it again from a little before.</summary>
    /// <param name="stretch">The stretch.</param>
    /// <param name="where">Where it fell.</param>
    /// <param name="random">Which one is forgotten when there are too many.</param>
    public void Fell(WalkPlace stretch, Double3 where, Random random)
    {
        WalkPlace rest = stretch with { Way = From(stretch.Way, where) };
        lock (_falls)
        {
            if (_falls.Count < MostFalls)
            {
                _falls.Add(rest);
            }
            else
            {
                _falls[random.Next(MostFalls)] = rest;
            }
        }
    }

    /// <summary>One of the places where somebody fell.</summary>
    /// <param name="random">Which.</param>
    /// <returns>The rest of the stretch from a little before it, or null while there is none.</returns>
    public WalkPlace? Again(Random random)
    {
        lock (_falls)
        {
            return _falls.Count == 0 ? null : _falls[random.Next(_falls.Count)];
        }
    }

    /// <summary>Forgets a place where somebody fell, as now one got over it.</summary>
    /// <param name="rest">What <see cref="Again"/> gave.</param>
    public void Passed(WalkPlace rest)
    {
        lock (_falls)
        {
            int index = _falls.FindIndex(one => ReferenceEquals(one, rest));
            if (index < 0)
            {
                return;
            }

            _falls[index] = _falls[^1];
            _falls.RemoveAt(_falls.Count - 1);
        }
    }

    // The rest of a way from so far before the place on it that is the nearest to another.
    private static Vector3D[] From(IReadOnlyList<Vector3D> way, Double3 where)
    {
        (double nearest, double at, double sum) = (double.MaxValue, 0, 0);
        for (int corner = 1; corner < way.Count; corner++)
        {
            (Double3 from, Double3 piece) = (Double3.From(way[corner - 1]), Double3.From(way[corner]) - Double3.From(way[corner - 1]));
            double length = piece.Length();
            double share = Math.Clamp(Double3.Dot(where - from, piece) / Math.Max(1, length * length), 0, 1);
            double off = (where - from - (piece * share)).Length();
            (nearest, at) = off < nearest ? (off, sum + (share * length)) : (nearest, at);
            sum += length;
        }

        double left = at - Before;
        for (int corner = 1; corner < way.Count && left > 0; corner++)
        {
            (Double3 from, Double3 piece) = (Double3.From(way[corner - 1]), Double3.From(way[corner]) - Double3.From(way[corner - 1]));
            double length = piece.Length();
            if (left < length)
            {
                return [(from + (piece * (left / length))).ToVector3D(), .. way.Skip(corner)];
            }

            left -= length;
        }

        return [.. way];
    }
}
