using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>The drop of an Emperor Beacon as one player sees it.</summary>
/// <param name="Drop">The drop.</param>
/// <param name="ItemContainer">Id of what is inside among the player's containers while they have it open, else null.</param>
internal readonly record struct BeaconDropShown(BeaconDropView Drop, int? ItemContainer = null)
{
    /// <summary>What the player sees of the search. An emptied drop stays open.</summary>
    public LootView Search => Drop.Container.Search(Drop.Usable, ItemContainer) with { OpenedAt = Drop.Container.OpenedAt };
}

/// <summary>
/// What clients are sent about the drops the Emperor Beacons call (<see cref="BeaconDrops"/>), and about the actors that land
/// them: each client works out from the start of the landing where on its way a drop is.
/// </summary>
/// <param name="replication">Replication context (knows the interaction and drop-state enums).</param>
/// <param name="exports">What the actors are spawned from.</param>
/// <param name="beacons">The raid's beacons.</param>
internal sealed class BeaconDropBunches(ReplicationContext replication, EmperorBeaconExports exports, WorldBeacons beacons) : ISpawnedActors<BeaconDropShown>, ISpawnedActors<BeaconDescent>
{
    // Dynamic ids, after those of the beacons. A drop's components and the actor that lands it take the ids after its own.
    private const ulong FirstGuid = 0x3D800000;
    private const ulong GuidStride = 8;
    private const ulong SearchOffset = 2;
    private const ulong ContainerOffset = 4;
    private const ulong DescentOffset = 6;

    // How far above its place a drop on its way down is spawned, in centimetres: out of sight until a client moves it.
    private const double ApproachHeight = 200000;

    /// <summary>Id of the search interaction of a drop.</summary>
    /// <param name="drop">Drop index.</param>
    /// <returns>The id.</returns>
    public static ulong Interaction(int drop) => Guid(drop) + SearchOffset;

    /// <summary>The drop an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <param name="drops">Number of drops.</param>
    /// <returns>Its index, or null when it is none of a drop.</returns>
    public static int? Find(ulong interaction, int drops) =>
        interaction > FirstGuid && (interaction - FirstGuid) % GuidStride == SearchOffset && (interaction - FirstGuid) / GuidStride is var drop && drop < (ulong)drops ? (int)drop : null;

    /// <summary>Id of the animation set a character plays when it breaches a drop, or 0 when it has none.</summary>
    /// <param name="drop">Drop index.</param>
    /// <returns>The id.</returns>
    public ulong Animation(int drop) => Design(drop).Container.AnimationContainer is { } container ? exports.Id(container) : 0;

    /// <inheritdoc />
    IReadOnlyList<ChannelBunch> ISpawnedActors<BeaconDropShown>.ExportBunches() => exports.Bunches(exports.Drops.Concat(exports.Animations));

    /// <inheritdoc />
    IReadOnlyList<ChannelBunch> ISpawnedActors<BeaconDescent>.ExportBunches() => exports.Bunches(exports.Descents);

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, BeaconDropShown state)
    {
        Vector3D place = beacons.All[actor].Place.Location;
        return new SpawnedWorldActor(channel, Guid(actor), exports.Id(Design(actor).ActorClass), [],
        [
            replication.Encode(ClassPaths.TransmitterDrop, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.TransmitterDropState] = (ulong)state.Drop.State,
            }),
        ])
        {
            Location = state.Drop.State == BeaconDropState.Falling ? place with { Z = place.Z + ApproachHeight } : place,
            Rotation = beacons.All[actor].DropRotation,
        }.Open(sequence);
    }

    /// <inheritdoc />
    /// <remarks>The client must have the drop.</remarks>
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, BeaconDescent state)
    {
        RaidBeacon beacon = beacons.All[actor];
        ActorContentBlock content = replication.Encode(ClassPaths.MultiStageSpawnOrchestrator, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.ActorOrchestratedAround}"] = Guid(actor),
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.StartTime}"] = state.StartsAt,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.CompleteTime}"] = beacon.LandsAt,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.FinalSpawnRotation}"] = beacon.DropRotation,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.IsSpawning}"] = true,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.OwnsActor}"] = true,
        }, new Dictionary<ulong, string> { [Guid(actor)] = ClassPaths.TransmitterDrop });
        return new SpawnedWorldActor(channel, Guid(actor) + DescentOffset, exports.Id(Design(actor).DescentClass), [], [content])
        {
            Location = beacon.Place.Location,
            Rotation = beacon.DropRotation,
        }.Open(sequence);
    }

    /// <inheritdoc />
    ChannelBunch ISpawnedActors<BeaconDropShown>.ComponentExportBunch(int actor)
    {
        BeaconContainer container = Design(actor).Container;
        StableSubobjectExport[] components =
        [
            new(Interaction(actor), Guid(actor), container.Interaction, 0),
            new(Guid(actor) + ContainerOffset, Guid(actor), container.Container, 0),
        ];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(Guid(actor)), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <inheritdoc />
    ChannelBunch ISpawnedActors<BeaconDropShown>.ComponentBunch(int actor, int channel, BeaconDropShown state)
    {
        List<StableSubobjectContent> components = Components(actor, null, state);
        return Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    /// <inheritdoc />
    public ChannelBunch? UpdateBunch(int actor, int channel, BeaconDropShown shown, BeaconDropShown state)
    {
        ActorContentBlock? drop = shown.Drop.State == state.Drop.State
            ? null
            : replication.Encode(ClassPaths.TransmitterDrop, new Dictionary<string, object?> { [PropertyNames.TransmitterDropState] = (ulong)state.Drop.State });
        List<StableSubobjectContent> components = Components(actor, shown, state);
        return drop is null && components.Count == 0 ? null : Bunches.Actor(channel, writer =>
        {
            drop?.Write(writer);
            components.ForEach(component => component.Write(writer));
        });
    }

    /// <inheritdoc />
    public ChannelBunch? UpdateBunch(int actor, int channel, BeaconDescent shown, BeaconDescent state) => null;

    private static ulong Guid(int drop) => FirstGuid + (GuidStride * (ulong)drop);

    private BeaconDrop Design(int drop) => beacons.All[drop].Beacon.Drop;

    // The search and the item container of a drop, as far as they differ from what a client shows.
    private List<StableSubobjectContent> Components(int drop, BeaconDropShown? shown, BeaconDropShown state)
    {
        LootView now = state.Search;
        LootView? before = shown?.Search;
        if (now == before && state.Drop.KeptSeconds.Equals(shown?.Drop.KeptSeconds))
        {
            return [];
        }

        Dictionary<string, object?> search = LootSearchValues.Interaction(now, before, holdsEverySearch: false);
        search[PropertyNames.PersistedTime] = state.Drop.KeptSeconds;
        Dictionary<string, object?> items = LootSearchValues.ItemContainer(now, before);
        if (now.OpenedAt is { } opened && before?.OpenedAt is null)
        {
            // The client blows the lid off when that was just now, and leaves it away otherwise.
            items[PropertyNames.OpenTime] = opened;
        }

        List<StableSubobjectContent> contents = [new(Interaction(drop), replication.Encode(LootContainerBlueprintMembers.InteractionClassPath, search))];
        if (items.Count > 0)
        {
            contents.Add(new StableSubobjectContent(Guid(drop) + ContainerOffset, replication.Encode(LootContainerBlueprintMembers.ItemContainerClassPath, items)));
        }

        return contents;
    }
}

/// <summary>The way down of a drop.</summary>
/// <param name="StartsAt">Server world time it starts.</param>
internal readonly record struct BeaconDescent(double StartsAt);
