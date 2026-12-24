using Ares.Raid.Transport;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Characters;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

// An ARC's flame on its channel: a gameplay cue on its ability system for as long as the flame burns.
internal sealed partial class PlayerArcs
{
    // Brings the flame a client is shown up to date: the one it has goes out when it no longer burns, and the one that burns
    // now comes on, also for a client that got the ARC in the middle of it.
    private static ArcLink SendFlame(ReliableSender sender, WorldArcs arcs, WorldArc arc, ArcLink link)
    {
        int burning = arcs.FlameOf(arc);
        if (burning == link.FlameShown || arcs.FlameCue(arc.Class) is not { } cue)
        {
            return link;
        }

        ActiveEffectKeys keys = link.FlameKeys;
        if (link.FlameShown != 0)
        {
            ActiveEffectKeys removed = keys.Next;
            Send(ActiveGameplayCues.Removed(removed.Key, keys.BaseKey, keys.LastId));
            keys = removed;
        }

        if (burning == 0)
        {
            return link with { FlameShown = 0, FlameKeys = keys };
        }

        ActiveEffectKeys added = keys.Next with { LastId = keys.LastId + 1 };
        Send(ActiveGameplayCues.Added(cue, added.Key, keys.BaseKey, added.LastId));
        return link with { FlameShown = burning, FlameKeys = added };

        void Send(ActorContentBlock block) => sender.Queue(Bunches.Actor(link.Channel, new StableSubobjectContent(arc.AbilitySystem, block).Write));
    }
}
