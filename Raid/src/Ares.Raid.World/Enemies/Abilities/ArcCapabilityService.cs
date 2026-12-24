using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// An ARC's capability service (<see cref="CapabilityService"/>) as clients see it: named inside the ARC the first time it
/// is used, then a reliable bunch per moment of fire carrying its calls, one content block per call, in order.
/// </summary>
public static class ArcCapabilityService
{
    // The service takes the id between the actor and its first attribute set, which nothing else sends.
    private const ulong GuidOffset = 2;

    /// <summary>The service's id.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The id.</returns>
    public static ulong Guid(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return arc.Guid + GuidOffset;
    }

    /// <summary>Names the service inside the ARC.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ExportBunch(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ObjectExports exports = new([
            new DynamicActorExport(arc.Guid),
            new StableSubobjectExport(Guid(arc), arc.Guid, CapabilityService.ComponentName, CapabilityService.ExportChecksum),
        ]);
        return Bunches.Exports(exports, [Guid(arc)]);
    }

    /// <summary>The calls of one moment of fire, each in a content block of its own, in order.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="channel">The ARC's channel.</param>
    /// <param name="messages">The capability messages (events, states, activations).</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch CallBunch(WorldArc arc, int channel, IReadOnlyList<ArcFireMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        ulong guid = Guid(arc);
        return Bunches.Actor(channel, writer =>
        {
            foreach (ArcFireMessage message in messages)
            {
                new StableSubobjectContent(guid, CapabilityService.Block(Call(message))).Write(writer);
            }
        });
    }

    /// <summary>Whether a message is a call on the capability service (the shots go as bullet effects instead).</summary>
    /// <param name="message">The message.</param>
    /// <returns>True for events, states and activations.</returns>
    public static bool IsCall(ArcFireMessage message) =>
        message is ArcCapabilityEventMessage or ArcCapabilityStatesMessage or ArcActivationMessage or ArcCustomActivationMessage;

    private static ActorFieldPayload Call(ArcFireMessage message) => message switch
    {
        ArcCapabilityEventMessage capabilityEvent => CapabilityService.Events([capabilityEvent.Event]),
        ArcCapabilityStatesMessage states => CapabilityService.States(states.States),
        ArcActivationMessage activation => CapabilityService.Activation(activation.Activation),
        ArcCustomActivationMessage activation => CapabilityService.CustomActivation(activation.CapabilityId),
        _ => throw new ArgumentException("Not a capability service call", nameof(message)),
    };
}
