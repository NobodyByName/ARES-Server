using System.Globalization;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// Logs where the raid's ARCs are when they get into trouble with the map: backing out of a tight spot, overlapping
/// something solid, or with their body's centre passing through a surface, which must not happen.
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each spot an ARC backs out to, and of when it goes on to its goal.</summary>
    public const string BackOutEventName = "raid_arc_back_out";

    /// <summary>Name of the log line of an ARC overlapping something solid or passing through a surface.</summary>
    public const string InsideEventName = "raid_arc_inside";

    // An ARC clear of everything for this long (seconds) is logged anew when it next overlaps something; one that keeps
    // passing through surfaces is logged this often (seconds).
    private const double InsideSeconds = 1;

    // Notes where an ARC on its body is after an advance, and logs what is worth knowing about it.
    private void Watch(WorldArc arc, ArcMotion motion, ArcHitFlight hit, double now)
    {
        ArcWatch watch = motion.Watch;
        Vector3D center = hit.Body.Position;
        Vector3D? before = watch.Body == hit ? watch.Center : null;
        (watch.Body, watch.Center) = (hit, center);

        Vector3D? spot = motion.Engaged?.BackingOut;
        if (spot != watch.BackingOut)
        {
            watch.BackingOut = spot;
            string goal = motion.Engaged?.Goal is { } heads ? $", heading for {Place(heads)}" : "";
            string leaning = hit.Overlap is { } leans ? string.Create(CultureInfo.InvariantCulture, $", {leans.Depth:0} cm inside {leans.Name}") : "";
            Note(BackOutEventName, spot is { } open
                ? $"{Describe(arc)} at {Place(center)} backs out to {Place(open)}{goal}, stuck for {hit.StuckSeconds.ToString("0.0", CultureInfo.InvariantCulture)} s{leaning}"
                : $"{Describe(arc)} at {Place(center)} goes on{goal}{leaning}");
        }

        if (hit.Overlap is { } overlap)
        {
            if (now - watch.OverlappedAt > InsideSeconds)
            {
                Note(InsideEventName, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} at {Place(center)} overlaps {overlap.Name} by {overlap.Depth:0} cm"));
            }

            watch.OverlappedAt = now;
        }

        if (before is not { } from || now - watch.ThroughAt <= InsideSeconds || Through(motion.Collision, from, center) is not { } surface)
        {
            return;
        }

        watch.ThroughAt = now;
        Note(InsideEventName, $"{Describe(arc)} went through {surface} from {Place(from)} to {Place(center)}");
    }

    // What lies between two places of an ARC's centre, foliage aside, or null.
    private static string? Through(CollisionWorld? collision, Vector3D from, Vector3D to)
    {
        Double3 way = Double3.From(to) - Double3.From(from);
        double length = way.Length();
        return length > 0 && collision?.WithoutFoliage.Raycast(from, (way * (1 / length)).ToVector3(), length, GameCollisionChannels.Minion, CollisionComplexity.Simple) is { } hit
            ? collision.WithoutFoliage.HitName(hit)
            : null;
    }

    private void Note(string name, string entry) => DamageEvents.Add(new ArcDamageLogEntry(name, entry));

    private static string Place(Vector3D at) => string.Create(CultureInfo.InvariantCulture, $"({at.X:0}, {at.Y:0}, {at.Z:0})");

    // What was last noted of an ARC's whereabouts.
    private sealed class ArcWatch
    {
        // The body it was on, and where that body's centre was.
        public ArcHitFlight? Body { get; set; }

        public Vector3D Center { get; set; }

        public Vector3D? BackingOut { get; set; }

        public double OverlappedAt { get; set; } = double.NegativeInfinity;

        public double ThroughAt { get; set; } = double.NegativeInfinity;
    }
}
