using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>What a client was shown of a character's hands.</summary>
/// <param name="Object">Index of the object in them, or null for empty ones.</param>
/// <param name="Changes">The last change of the hands it was shown (<see cref="CarryingHands.Changes"/>).</param>
internal readonly record struct ShownHands(int? Object, int Changes)
{
    /// <summary>The last bunch that showed a change.</summary>
    public ReliableKey? Sent { get; private init; }

    /// <summary>A character that just showed up: its hands are empty, and what it put down before is not played.</summary>
    /// <param name="hands">What it has in its hands.</param>
    /// <returns>What the client was shown.</returns>
    public static ShownHands Opened(CarryingHands hands) => new(null, hands.Changes);

    /// <summary>Shows the client the character's hands once they changed: the object in them, and that it is being let go.</summary>
    /// <param name="raid">The raid.</param>
    /// <param name="sender">The client's sender.</param>
    /// <param name="carrier">The character's player, whose component the client has named.</param>
    /// <param name="player">Their user id.</param>
    /// <param name="channel">The character's channel on this client.</param>
    /// <returns>What the client was shown now.</returns>
    public ShownHands Show(RaidWorld raid, ReliableSender sender, WorldPlayer carrier, long player, int channel)
    {
        CarryingHands hands = raid.Carryables.Hands(player);
        ReliableKey? sent = null;
        if (hands.Object != Object)
        {
            sent = sender.Queue(Bunches.Actor(channel, raid.State.Carries(carrier, hands.Object).Write));
        }

        if (hands.Dropping && hands.Changes != Changes)
        {
            sent = sender.Queue(Bunches.Actor(channel, raid.State.LetsGo(carrier, hands.Changes).Write));
        }

        return new ShownHands(hands.Object, hands.Changes) { Sent = sent ?? Sent };
    }
}
