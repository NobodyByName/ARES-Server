using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Players;

/// <summary>The searches of wrecks: this player's own (<see cref="PlayerWreckLoot"/>), and everyone's on the wrecks this client has.</summary>
internal sealed partial class PlayerArcs
{
    // Sounds of a wreck's search one bunch carries: more than a search makes, and far from filling a bunch.
    private const int MostSoundsAtOnce = 8;

    private PlayerWreckLoot _wrecks = new();

    /// <summary>Whether the player lines up to a wreck to search it.</summary>
    public bool SearchingWreck => _wrecks.Searching;

    /// <summary>Sees every interaction request first: the client closing its looting menu while a wreck is open ends there.</summary>
    /// <param name="request">The request.</param>
    /// <returns>True when the request closed the looting menu.</returns>
    public bool ClosesMenu(InteractionRequest request) => _wrecks.ClosesMenu(request);

    /// <summary>Whether a request is a press while the player searches a wreck, which starts nothing.</summary>
    /// <param name="request">The request.</param>
    /// <returns>True when the request ends here.</returns>
    public bool KeepsBusy(InteractionRequest request) => _wrecks.Busy && (request.Request & PendulumInput.PressRequest) != 0;

    /// <summary>The player's connection closed, or their character went down or died: their search of a wreck ends.</summary>
    /// <param name="player">The player's channels.</param>
    public void ReleaseWreck(IPlayerChannelsContext player) => _wrecks.Release(player);

    /// <summary>The character went down: its search of a wreck ends unsuccessfully.</summary>
    /// <param name="player">The player's channels.</param>
    /// <returns>Whether one was under way.</returns>
    public bool InterruptWreck(IPlayerChannelsContext player)
    {
        if (!_wrecks.Release(player))
        {
            return false;
        }

        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return true;
    }

    // The wreck whose search interaction this client has, when there is something inside.
    private WorldArc? Wreck(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid.Arcs.ByWreckInteraction(interaction) is { } arc && _links.TryGet(arc.Index, out ArcLink link) && link is { Stage: ActorChannelStage.Open, DeathSent: true }
            ? arc
            : null;

    private void ServiceWrecks(IPlayerChannelsContext player, ReliableSender sender, double now) =>
        _wrecks.Service(player, sender, now, arc =>
        {
            if (_links.TryGet(arc.Index, out ArcLink link) && link is { Stage: ActorChannelStage.Open, DeathSent: true })
            {
                _links.Set(arc.Index, SendSearch(player.Raid.Arcs, sender, arc, link));
            }
        });

    // A wreck's search as this client shows it already once it has its death: what it stands at, and the sound playing.
    private static ArcLink WithSearch(WorldArcs arcs, WorldArc arc, ArcLink link)
    {
        IReadOnlyList<(ItemContainerSoundState State, double Volume)> sounds = arcs.WreckLoot?.Sounds(arc.Index) ?? [];
        return link with
        {
            Search = arcs.WreckLoot?.ViewOf(arc.Index) ?? ArcWreckView.Untouched,
            Sounds = sounds.Count == 0 || sounds[^1].State == ItemContainerSoundState.None ? sounds.Count : sounds.Count - 1,
        };
    }

    // Sends what changed of a wreck's search since this client's last bunch of it: of the sounds, the latest ones, since any
    // number of searches may have passed while the client left a bunch unanswered.
    private static ArcLink SendSearch(WorldArcs arcs, ReliableSender sender, WorldArc arc, ArcLink link)
    {
        if (arcs.WreckLoot is not { } loot)
        {
            return link;
        }

        ArcWreckView view = loot.ViewOf(arc.Index);
        IReadOnlyList<(ItemContainerSoundState State, double Volume)> sounds = loot.Sounds(arc.Index);
        if (view == link.Search && sounds.Count == link.Sounds)
        {
            return link;
        }

        sender.Queue(arcs.WreckSearchBunch(arc, link.Channel, [.. sounds.Skip(Math.Max(link.Sounds, sounds.Count - MostSoundsAtOnce))], view == link.Search ? null : view));
        return link with { Search = view, Sounds = sounds.Count };
    }
}
