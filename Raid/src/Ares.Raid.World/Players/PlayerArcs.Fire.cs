using Ares.Raid.Transport;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;

namespace Ares.Raid.World.Players;

// An ARC's weapon fire on its channel: the calls on its capability service, in the order the ARC made them.
internal sealed partial class PlayerArcs
{
    // The ARC's capability calls the client lacks, as reliable bunches, one per moment of fire with its calls in order.
    // A call that names a target waits until the client can resolve it; the service itself was named while the channel
    // opened. Shots go as bullet effects (ServiceShots) and are passed over here.
    private ArcLink SendFire(IPlayerChannelsContext player, ReliableSender sender, WorldArc arc, ArcLink link)
    {
        ArcFireLog log = player.Raid.Arcs.FireLog(arc);
        if (link.FireCursor >= log.End)
        {
            return link;
        }

        ArcFireMessage[] pending = [.. log.Since(link.FireCursor)];
        // Messages the log dropped before the client took them are skipped.
        long cursor = log.End - pending.Length;
        int index = 0;
        while (index < pending.Length)
        {
            double time = pending[index].Time;
            int end = index;
            while (end < pending.Length && pending[end].Time.Equals(time))
            {
                end++;
            }

            ArcFireMessage[] calls = [.. pending[index..end].Where(ArcCapabilityService.IsCall)];
            if (calls.Length > 0)
            {
                if (!calls.OfType<ArcCapabilityEventMessage>().Aggregate(true, (all, call) => all & TargetNamed(player, sender, call.Event.Target)))
                {
                    break;
                }

                sender.Queue(ArcCapabilityService.CallBunch(arc, link.Channel, calls));
            }

            cursor += end - index;
            index = end;
        }

        return link with { FireCursor = cursor };
    }
}
