using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Enemies;

/// <summary>What clients are sent about an ARC that drops in (see <see cref="ArcArrivals"/>).</summary>
public static class ArcArrivalBunches
{
    // Static ids of the trails' packages and class defaults: clear of the other static ranges.
    private const ulong FirstExportGuid = 0x3D8001;

    private static readonly string[] s_trails = [ArcArrivals.Trail, ArcArrivals.HeavyTrail];

    private static readonly ObjectExports s_exports = new([.. s_trails.SelectMany((path, index) =>
    {
        int dot = path.LastIndexOf('.');
        return (ObjectExport[])[
            new StaticObjectExport(Package(index), 0, path[..dot], 0, false),
            new StaticObjectExport(Package(index) + 2, Package(index), path[(dot + 1)..], 0, false),
        ];
    })]);

    /// <summary>Static id of the class default of the trail an ARC arrives with.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The id.</returns>
    public static ulong Archetype(ArcClass arc) => Package(Array.IndexOf(s_trails, ArcArrivals.TrailOf(arc))) + 2;

    /// <summary>Names a trail's class default.</summary>
    /// <param name="archetype">Its id (see <see cref="Archetype"/>).</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ExportBunch(ulong archetype) => Bunches.Exports(s_exports, [archetype]);

    /// <summary>Names a trail's component. Send it just before the open, whose content already refers to it.</summary>
    /// <param name="arrival">The arrival.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(WorldArrival arrival)
    {
        ArgumentNullException.ThrowIfNull(arrival);
        ObjectExports exports = new([
            new DynamicActorExport(arrival.Guid),
            new StableSubobjectExport(arrival.Spline, arrival.Guid, ArcArrivals.SplineComponent, ArcArrivals.SplineExportChecksum),
        ]);
        return Bunches.Exports(exports, [arrival.Spline]);
    }

    /// <summary>Opens a trail's channel at the place it falls to.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="arrival">The arrival.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch OpenBunch(ReplicationContext replication, WorldArrival arrival, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(arrival);
        ActorContentBlock actor = replication.Encode(ArcArrivals.ActorClass, new Dictionary<string, object?>
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.Role] = (ulong)NetRole.Authority,
        });
        return new ActorInitialization(new ActorSpawn(arrival.Guid, Archetype(arrival.Class), 0, arrival.Location), null, [actor])
        {
            Components = [new StableSubobjectContent(arrival.Spline, ArcArrivals.SplineContent(arrival.Location))],
        }.ToBunch(channel, sequence, []);
    }

    /// <summary>Starts a trail on its open channel.</summary>
    /// <param name="channel">Channel index.</param>
    /// <param name="seconds">Seconds until it hits.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch StartBunch(int channel, double seconds) => Bunches.Actor(channel, ArcArrivals.Start(seconds));

    private static ulong Package(int trail) => FirstExportGuid + (4 * (ulong)trail);
}
