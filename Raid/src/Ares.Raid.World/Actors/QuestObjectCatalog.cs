using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The objects a map places for quests as clients get them. A client offers their interactions to everyone until it hears that
/// only characters whose interactor lists them may use them (<see cref="InteractionAccess.AllowedById"/>). That is the same for
/// every player and never changes, so each object needs one short visit; who may use one after all is up to
/// <see cref="Players.SpecialAccess"/>.
/// </summary>
public sealed class QuestObjectCatalog
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly (ulong Actor, ImmutableArray<ulong> Interactions)[] _objects;
    private readonly ILookup<string, ulong> _byQuest;

    /// <summary>Names the objects.</summary>
    /// <param name="replication">Replication context (knows the access enum).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data: its quest objects.</param>
    public QuestObjectCatalog(ReplicationContext replication, MapPaths paths, MapData map)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        _objects =
        [
            .. map.QuestObjects.Select(placed =>
            {
                ulong actor = paths.MapObject(paths.Level(placed.Cell), placed.Actor);
                return (actor, placed.Interactions.Select(interaction => paths.MapObject(actor, interaction.Component)).ToImmutableArray());
            }),
        ];
        Cells = [.. map.QuestObjects.Index().GroupBy(entry => entry.Item.Cell, entry => entry.Index, StringComparer.Ordinal).Select(cell => (cell.Key, cell.ToImmutableArray()))];
        _byQuest = map.QuestObjects.Zip(_objects)
            .SelectMany(entry => entry.First.Interactions.Zip(entry.Second.Interactions))
            .SelectMany(entry => entry.First.Quests.Select(quest => (Quest: quest, Interaction: entry.Second)))
            .ToLookup(entry => entry.Quest, entry => entry.Interaction, StringComparer.Ordinal);
        _exports = paths.Exports();
    }

    /// <summary>Number of objects.</summary>
    public int Count => _objects.Length;

    /// <summary>The levels with quest objects, each with the indices of those in it.</summary>
    public ImmutableArray<(string Cell, ImmutableArray<int> Objects)> Cells { get; }

    /// <summary>The interactions of an object that only players on a quest may use.</summary>
    /// <param name="index">The object's index.</param>
    /// <returns>Their ids.</returns>
    public ImmutableArray<ulong> Interactions(int index) => _objects[index].Interactions;

    /// <summary>The interactions whose use counts for a quest: those a player on it may use.</summary>
    /// <param name="quest">Asset name of what the use counts as (<see cref="QuestInteraction.Quests"/>).</param>
    /// <returns>Their ids; none for one the map has no object for.</returns>
    public IEnumerable<ulong> ForQuest(string quest) => _byQuest[quest];

    /// <summary>Names an object's interactions, with the object and its level.</summary>
    /// <param name="index">The object's index.</param>
    /// <returns>A bunch for each: every name repeats the whole path, and those of an object with several do not fit in one packet.</returns>
    public IEnumerable<ChannelBunch> ExportBunches(int index) => _objects[index].Interactions.Select(interaction => Bunches.Exports(_exports, [interaction]));

    /// <summary>Opens an object's channel with who may use its interactions.</summary>
    /// <param name="index">The object's index.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(int index, int channel, int sequence)
    {
        // The objects are of many classes, whose own members the server says nothing of.
        ActorContentBlock actor = _replication.Encode(ClassPaths.Actor, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
        });
        return new StaticActorInitialization(new StaticActorReference(_objects[index].Actor), [actor])
        {
            Components =
            [
                .. _objects[index].Interactions.Select(interaction => new StaticSubobjectContent(interaction, _replication.Encode(ClassPaths.StandardInteractionComponent,
                    new Dictionary<string, object?> { [PropertyNames.InteractionAccess] = (ulong)InteractionAccess.AllowedById }))),
            ],
        }.ToBunch(channel, sequence);
    }
}
