using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>An Emperor Beacon as clients see it.</summary>
/// <param name="State">What it does.</param>
internal readonly record struct BeaconView(EmperorBeaconState State);

/// <summary>What clients are sent about the Emperor Beacons raiders set down (<see cref="WorldBeacons"/>).</summary>
/// <param name="replication">Replication context (knows the beacon-state enum).</param>
/// <param name="exports">What the beacons are spawned from.</param>
/// <param name="beacons">The raid's beacons.</param>
internal sealed class BeaconBunches(ReplicationContext replication, EmperorBeaconExports exports, WorldBeacons beacons) : ISpawnedActors<BeaconView>
{
    // Dynamic ids, after those of the patches of fire.
    private const ulong FirstGuid = 0x3D000000;
    private const ulong GuidStride = 8;

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches() => exports.Bunches(exports.Beacons);

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, BeaconView state)
    {
        RaidBeacon beacon = beacons.All[actor];
        return new SpawnedWorldActor(channel, FirstGuid + (GuidStride * (ulong)actor), exports.Id(beacon.Beacon.ActorClass), [],
        [
            replication.Encode(ClassPaths.DeployableTransmitter, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.TransmitterState] = (ulong)state.State,
            }),
        ])
        {
            Location = beacon.Place.Location,
            Rotation = beacon.Place.Rotation,
        }.Open(sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int actor, int channel, BeaconView shown, BeaconView state) =>
        Bunches.Actor(channel, replication.Encode(ClassPaths.DeployableTransmitter, new Dictionary<string, object?> { [PropertyNames.TransmitterState] = (ulong)state.State }));
}
