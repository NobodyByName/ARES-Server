using Ares.Raid.Transport;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The stamina attributes one client has of a character, its own or another player's. They change several times a second,
/// so updates go unreliably: the next one replaces a lost one, and a lost last one goes again. The maximum, which rarely
/// changes, goes reliably.
/// </summary>
/// <param name="Attributes">The attributes sent last.</param>
internal readonly record struct ShownStamina(StaminaAttributes Attributes)
{
    // The newest unreliable update, when it went and whether it is known to have arrived.
    private (ReliableKey Key, double At, bool Arrived)? Update { get; init; }

    /// <summary>Sends the attributes when they changed or the update that had them was lost.</summary>
    /// <param name="state">The raid's world state.</param>
    /// <param name="sender">The client's sender.</param>
    /// <param name="player">The character's player.</param>
    /// <param name="channel">The character's channel on this client.</param>
    /// <param name="attributes">The character's attributes.</param>
    /// <param name="now">Raid clock.</param>
    /// <param name="interval">Seconds between two updates at least.</param>
    /// <returns>What the client has then.</returns>
    public ShownStamina Send(WorldState state, ReliableSender sender, WorldPlayer player, int channel, StaminaAttributes attributes, double now, double interval = 0)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(player);
        if (!attributes.MaxStamina.Equals(Attributes.MaxStamina))
        {
            sender.Queue(Bunches.Actor(channel, state.StaminaContent(player, attributes, maximum: true).Write));
            return new ShownStamina(attributes);
        }

        ShownStamina shown = Update is { } sent ? this with { Update = sent with { Arrived = sent.Arrived || sender.Arrived(sent.Key) is true } } : this;
        // The sender forgets outcomes after a while: an update that is neither under way nor known to have arrived counts as lost.
        bool lost = shown.Update is { Arrived: false } last && !sender.Pending(last.Key);
        if ((attributes == Attributes && !lost) || (Update is { } previous && now - previous.At < interval))
        {
            return shown;
        }

        ReliableKey key = sender.QueueUnreliable(Bunches.Actor(channel, state.StaminaContent(player, attributes, maximum: false).Write), UnreliableContent.Stamina);
        return new ShownStamina(attributes) { Update = (key, now, false) };
    }
}
