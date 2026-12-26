using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The crashed ARC Couriers and Probes as clients get them. Each is spawned from its class default, then its components are named
/// and get their state: the smoke is part of the class, and the client blows off the hatch once the wreck is breached.
/// </summary>
public sealed class CrashedArcCatalog : ISpawnedActors<HuskView>, IWreckNames
{
    // Static ids of the exports, between those of the landed extractors and of the panels with an Emperor Beacon, and dynamic ids
    // of the wrecks, between those of the hatches and of the launched ziplines: room for 256, and no raid has 100. A wreck's
    // components take the ids after its own.
    private const ulong FirstExportGuid = 0x3BE801;
    private const ulong FirstGuid = 0x371000;
    private const ulong GuidStride = 16;
    private const ulong LootStateOffset = 2;
    private const ulong BreachOffset = 4;
    private const ulong FirstSearchOffset = 6;
    private const ulong SearchStride = 4;
    private const ulong ItemsOffset = 2;

    private readonly ReplicationContext _replication;
    private readonly CrashedArcs _wrecks;
    private readonly ObjectExports _exports;
    private readonly ulong[] _archetypes;
    private readonly Dictionary<string, ulong> _animations;

    /// <summary>The crashed ARCs of a raid.</summary>
    /// <param name="replication">Replication context (knows the interaction and loot-state enums).</param>
    /// <param name="wrecks">The wrecks.</param>
    public CrashedArcCatalog(ReplicationContext replication, CrashedArcs wrecks)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        _wrecks = wrecks ?? throw new ArgumentNullException(nameof(wrecks));
        NamedExports exports = new(FirstExportGuid);
        _archetypes = [.. wrecks.Models.Select(model => exports.AddClassDefault(model.Class))];
        _animations = WreckContents.Export(wrecks.Models, exports);
        _exports = exports.Build();
    }

    /// <inheritdoc />
    public ulong Interaction(HuskTarget target) => Guid(target.Husk) + (target.Container is { } container ? Search(container) : BreachOffset);

    /// <inheritdoc />
    public HuskTarget? Find(ulong interaction)
    {
        if (interaction < FirstGuid || (interaction - FirstGuid) / GuidStride >= (ulong)_wrecks.States.Count)
        {
            return null;
        }

        int wreck = (int)((interaction - FirstGuid) / GuidStride);
        ulong offset = (interaction - FirstGuid) % GuidStride;
        if (offset == BreachOffset)
        {
            return new HuskTarget(wreck, null);
        }

        int container = offset >= FirstSearchOffset && (offset - FirstSearchOffset) % SearchStride == 0 ? (int)((offset - FirstSearchOffset) / SearchStride) : -1;
        return container >= 0 && container < _wrecks.States.Model(wreck).Containers.Length ? new HuskTarget(wreck, container) : null;
    }

    /// <inheritdoc />
    public ulong Animation(string? container) => container is null ? 0 : _animations.GetValueOrDefault(container);

    /// <inheritdoc />
    public IReadOnlyList<ChannelBunch> ExportBunches() => [.. _archetypes.Concat(_animations.Values).Select(guid => Bunches.Exports(_exports, [guid]))];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, HuskView state)
    {
        DynamicLootPlacement place = _wrecks.Place(actor);
        ActorContentBlock content = _replication.Encode(HuskClasses.HuskClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
        });
        return new SpawnedWorldActor(channel, Guid(actor), _archetypes[_wrecks.States.Design(actor).Model], [], [content]) { Location = place.Location, Rotation = place.Rotation }.Open(sequence);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentExportBunch(int actor)
    {
        ulong guid = Guid(actor);
        StableSubobjectExport[] components =
        [
            new(guid + LootStateOffset, guid, HarvesterClasses.LootState, 0),
            new(guid + BreachOffset, guid, HuskClasses.BreachInteraction, 0),
            .. _wrecks.States.Model(actor).Containers.Index().SelectMany(entry => (StableSubobjectExport[])
            [
                new StableSubobjectExport(guid + Search(entry.Index), guid, entry.Item.Container.Interaction, 0),
                new StableSubobjectExport(guid + Search(entry.Index) + ItemsOffset, guid, entry.Item.Container.Container, 0),
            ]),
        ];
        return Bunches.Exports(new ObjectExports([new DynamicActorExport(guid), .. components]), [.. components.Select(component => component.Guid)]);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentBunch(int actor, int channel, HuskView state)
    {
        List<StableSubobjectContent> components = Components(actor, null, state);
        return Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    /// <inheritdoc />
    public ChannelBunch? UpdateBunch(int actor, int channel, HuskView shown, HuskView state)
    {
        List<StableSubobjectContent> components = Components(actor, shown, state);
        return components.Count == 0 ? null : Bunches.Actor(channel, writer => components.ForEach(component => component.Write(writer)));
    }

    private static ulong Guid(int wreck) => FirstGuid + (GuidStride * (ulong)wreck);

    private static ulong Search(int container) => FirstSearchOffset + (SearchStride * (ulong)container);

    // The components of a wreck that differ from what a client shows, or all of them for a client that has none yet.
    private List<StableSubobjectContent> Components(int wreck, HuskView? shown, HuskView state) =>
    [
        .. WreckContents.Of(_replication, _wrecks.States.Model(wreck), shown, state).Select(entry => new StableSubobjectContent(Guid(wreck) + entry.Part switch
        {
            WreckPart.LootState => LootStateOffset,
            WreckPart.Breach => BreachOffset,
            WreckPart.Search => Search(entry.Container),
            WreckPart.Items => Search(entry.Container) + ItemsOffset,
            _ => throw new InvalidOperationException($"A wreck has no {entry.Part}"),
        }, entry.Content)),
    ];
}
