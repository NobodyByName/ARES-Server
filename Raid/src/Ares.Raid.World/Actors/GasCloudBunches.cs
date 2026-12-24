using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>What clients are sent about the clouds of gas (<see cref="WorldGasClouds"/>).</summary>
public static class GasCloudBunches
{
    // Static ids of the classes' defaults: past that of the burning ground.
    private const ulong FirstExportGuid = 0x3DC801;

    // Dynamic ids: past any number of mines a raid can have.
    private const ulong FirstGuid = 0x3F800000;
    private const ulong GuidStride = 2;

    // Each class takes the id of its package, then that of its default.
    private const ulong ClassStride = 4;
    private const ulong DefaultOffset = 2;

    private static readonly ObjectExports s_exports = new([.. GasClouds.All.SelectMany(Records)]);

    /// <summary>The actor of a cloud.</summary>
    /// <param name="cloud">The cloud.</param>
    /// <returns>Its dynamic id.</returns>
    public static ulong Guid(RaidGasCloud cloud)
    {
        ArgumentNullException.ThrowIfNull(cloud);
        return FirstGuid + (GuidStride * (ulong)cloud.Number);
    }

    /// <summary>The class default a kind of cloud spawns from, which a client needs before the cloud.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>Its static id.</returns>
    public static ulong Archetype(GasCloudDefinition kind) => PackageOf(GasClouds.All.Index().First(entry => entry.Item == kind).Index) + DefaultOffset;

    /// <summary>Names the class default of a kind of cloud; the client loads it.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ExportBunch(GasCloudDefinition kind) => Bunches.Exports(s_exports, [Archetype(kind)]);

    /// <summary>Opens a cloud's channel; the client then shows the gas until the channel closes.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="cloud">The cloud.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch OpenBunch(ReplicationContext replication, RaidGasCloud cloud, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(cloud);
        ActorContentBlock actor = replication.Encode(GasClouds.ActorClass, new Dictionary<string, object?>
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.ReplicatedMovement] = new RepMovement(cloud.Location, default),
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [GasClouds.Middle] = cloud.Location,
            [GasClouds.HasSpread] = true,
        });
        return new ActorInitialization(new ActorSpawn(Guid(cloud), Archetype(cloud.Kind), 0, cloud.Location), null, [actor]).ToBunch(channel, sequence, []);
    }

    private static ulong PackageOf(int index) => FirstExportGuid + (ClassStride * (ulong)index);

    private static StaticObjectExport[] Records(GasCloudDefinition kind, int index)
    {
        int dot = kind.CloudClass.LastIndexOf('.');
        return
        [
            new StaticObjectExport(PackageOf(index), 0, kind.CloudClass[..dot], 0, false),
            new StaticObjectExport(PackageOf(index) + DefaultOffset, PackageOf(index), $"Default__{kind.CloudClass[(dot + 1)..]}", 0, false),
        ];
    }
}
