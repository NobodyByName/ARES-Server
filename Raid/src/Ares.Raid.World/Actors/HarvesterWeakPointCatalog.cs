using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The weak points of the core of the map's Harvester as clients get them. The map places them: each is named by its map path,
/// and its channel opens with whether it can be shot. A destroyed one leaves the client's level.
/// </summary>
public sealed class HarvesterWeakPointCatalog : IPlacedDevices<HarvesterWeakPointView>
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly ulong[] _actors;

    /// <summary>The weak points of a Harvester's core, of all sectors in their order.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="harvester">The Harvester.</param>
    public HarvesterWeakPointCatalog(ReplicationContext replication, MapPaths paths, Harvester harvester)
    {
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(harvester);
        _replication = replication;
        Cell = harvester.Cell;
        _actors = [.. harvester.Core.Sectors.SelectMany(sector => sector.WeakPoints).Select(point => paths.MapObject(paths.Level(harvester.Cell), point.Actor))];
        _exports = paths.Exports();
    }

    /// <summary>Package of the level the weak points are in.</summary>
    public string Cell { get; }

    /// <summary>Network id of a weak point.</summary>
    /// <param name="weakPoint">Weak point index.</param>
    /// <returns>The id.</returns>
    public ulong Actor(int weakPoint) => _actors[weakPoint];

    /// <summary>The weak point a network id belongs to.</summary>
    /// <param name="actor">The id.</param>
    /// <returns>Its index, or null when it is none.</returns>
    public int? Find(ulong actor) => Array.IndexOf(_actors, actor) is >= 0 and var weakPoint ? weakPoint : null;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, [_actors[device]])];

    /// <inheritdoc />
    public bool Destroyed(HarvesterWeakPointView state) => state.Destroyed;

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, HarvesterWeakPointView state) =>
        new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(HarvesterCoreClasses.WeakPointClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.Active] = state.Active,
        })]).ToBunch(channel, sequence);

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, HarvesterWeakPointView previous, HarvesterWeakPointView state) =>
        Bunches.Actor(channel, _replication.Encode(HarvesterCoreClasses.WeakPointClass, new Dictionary<string, object?> { [PropertyNames.Active] = state.Active }));
}
