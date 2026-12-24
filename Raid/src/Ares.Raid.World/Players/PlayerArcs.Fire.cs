using Ares.Raid.Transport;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;

namespace Ares.Raid.World.Players;

// An ARC's weapon fire on its channel: the calls on its capability service, in the order the ARC made them.
internal sealed partial class PlayerArcs
{
    // The ARC's capability calls the client lacks, as reliable bunches, one per moment of fire with its calls in order.
    // Before the first call the service is named; calls wait until the client has the name, and a call that names a
    // target waits until the client can resolve it. Shots go as bullet effects (ServiceShots) and are passed over here.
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
                // Both are asked for, so that the service's name and the target's names travel together.
                bool named = ServiceNamed(sender, arc, ref link);
                bool resolvable = calls.OfType<ArcCapabilityEventMessage>().Aggregate(true, (all, call) => all & TargetNamed(player, sender, call.Event.Target));

                if (!named || !resolvable)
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

    // Whether the client has the ARC's capability service named; the first time, the name is queued.
    private static bool ServiceNamed(ReliableSender sender, WorldArc arc, ref ArcLink link)
    {
        if (link.ServiceKey is { } key)
        {
            return !sender.Pending(key);
        }

        link = link with { ServiceKey = sender.Queue(ArcCapabilityService.ExportBunch(arc)) };
        return false;
    }
}
