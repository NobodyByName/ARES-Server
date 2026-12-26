using System.Collections.Immutable;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The objects placed for quests as one player sees them (<see cref="QuestObjectCatalog"/>): once the client shows the level one is
/// in, it hears that the object's interactions are not for everyone, and drops their prompts. The object's channel closes
/// (dormant) right after, so nothing is left to do until the client shows other levels. A client that unloads a level forgets
/// what it heard of the objects in it, and hears it again when the level is back.
/// </summary>
internal sealed class PlayerQuestObjects : IPlayerFamily
{
    private readonly ChannelRange _channels;
    private ActorChannelPool<ObjectLink> _links;

    // The objects in the levels the client shows: those it has heard of or is hearing of, and those still to come.
    private HashSet<int> _told = [];
    private Queue<int> _waiting = [];

    // The client's levels these are for (IPlayerChannelsContext.LevelRevision).
    private int? _levels;

    /// <summary>Creates the objects of a connection that has heard of none.</summary>
    /// <param name="channels">The channels the objects share.</param>
    public PlayerQuestObjects(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<ObjectLink>(channels);
    }

    /// <summary>Objects in the levels the client shows whose prompts it has switched off.</summary>
    public int Ready => _told.Count(index => !_links.Contains(index));

    /// <summary>Channels in use.</summary>
    public int ChannelsInUse => _links.Count;

    /// <summary>Channels the client closed because it did not find the object.</summary>
    public int Failed { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerQuestObjects copy = (PlayerQuestObjects)MemberwiseClone();
        copy._links = _links.Copy();
        copy._told = [.. _told];
        copy._waiting = new Queue<int>(_waiting);
        return copy;
    }

    /// <inheritdoc />
    /// <remarks>It is not sent again, unless the client loads the object's level anew.</remarks>
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (!_channels.Contains(channel))
        {
            return false;
        }

        Failed++;
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        QuestObjectCatalog catalog = player.Raid.QuestObjects;
        if (_levels != player.LevelRevision)
        {
            _levels = player.LevelRevision;
            int[] shown = [.. catalog.Cells.Where(level => player.LevelVisible(level.Cell)).SelectMany(level => level.Objects)];
            _told.IntersectWith(shown);
            _waiting = new Queue<int>(shown.Where(index => !_told.Contains(index)));
        }

        if (_links.Count > 0)
        {
            _links.Advance(sender, new ObjectSteps(this, catalog));
        }

        // An object still on a channel from before its level was unloaded waits until that one is closed.
        while (_waiting.TryPeek(out int index) && !_links.Contains(index) && _links.FreeChannel() is { } channel)
        {
            _waiting.Dequeue();
            _told.Add(index);
            _links.Set(index, new ObjectLink(ActorChannelStage.Exporting, channel, [.. catalog.ExportBunches(index).Select(sender.Queue)]));
        }
    }

    // An object's channel on this connection: its stage and the bunches it waits for.
    private readonly record struct ObjectLink(ActorChannelStage Stage, int Channel, ImmutableArray<ReliableKey> Keys) : IActorChannelLink;

    // What an object's channel sends: who may use its interactions, then its end.
    private readonly struct ObjectSteps(PlayerQuestObjects owner, QuestObjectCatalog catalog) : IActorChannelSteps<ObjectLink>
    {
        public bool Waits(ReliableSender sender, int index, ObjectLink link) => link.Keys.Any(sender.Pending);

        // Its level went before the channel opened: the client would not find the object.
        public bool Abandons(int index, ObjectLink link) => link.Stage == ActorChannelStage.Exporting && !owner._told.Contains(index);

        public ObjectLink Spawn(ReliableSender sender, int index, ObjectLink link) =>
            Opened(link, sender.Queue(catalog.OpenBunch(index, link.Channel, sender.NextSequence(link.Channel))));

        public ObjectLink Name(ReliableSender sender, int index, ObjectLink link) => Opened(link);

        public ObjectLink Fill(ReliableSender sender, int index, ObjectLink link) => Opened(link);

        public ObjectLink Update(ReliableSender sender, int index, ObjectLink link, bool waiting) => waiting
            ? link
            : link with { Stage = ActorChannelStage.Closing, Keys = [sender.Queue(Bunches.Close(link.Channel, Bunches.Dormancy))] };

        public void Closed(int index, ObjectLink link)
        {
        }

        private static ObjectLink Opened(ObjectLink link, params ImmutableArray<ReliableKey> keys) => link with { Stage = ActorChannelStage.Open, Keys = keys };
    }
}
