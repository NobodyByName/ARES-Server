using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The map's flocks of birds, by their index in <see cref="MapData.BirdFlocks"/>, as clients get them: whether someone is near.
/// The client does the rest itself. The map places them, so they are named by their map paths.
/// </summary>
public sealed class BirdFlockCatalog : IPlacedDevices<bool>
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _placed;
    private readonly ulong[] _actors;

    private BirdFlockCatalog(ReplicationContext replication, MapPaths paths, MapData map)
    {
        _replication = replication;
        _actors = [.. map.BirdFlocks.Select(flock => paths.MapObject(paths.Level(flock.Cell), flock.Actor))];
        _placed = paths.Exports();
    }

    /// <summary>The flocks of a map.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>How clients get them, or null on a map without any.</returns>
    public static BirdFlockCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.BirdFlocks.IsEmpty ? null : new BirdFlockCatalog(replication, paths, map);
    }

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_placed, [_actors[device]])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, bool state) =>
        new StaticActorInitialization(new StaticActorReference(_actors[device]),
        [
            _replication.Encode(BirdFlockClasses.LayoutClass, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.Overlapping] = state,
            }),
        ]).ToBunch(channel, sequence);

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, bool previous, bool state) =>
        Bunches.Actor(channel, _replication.Encode(BirdFlockClasses.LayoutClass, new Dictionary<string, object?> { [PropertyNames.Overlapping] = state }));
}
