using Ares.Raid.Transport;

namespace Ares.Raid.World.Players;

/// <summary>
/// A family whose use takes time or stays open: the player holds or goes through it over several frames (a breach, a search,
/// a descent). What each has to answer has no default; what only some have to do does nothing unless they say so.
/// </summary>
internal interface ITimedFamily : IUsableFamily
{
    /// <summary>
    /// Whether the character's own pawn frames wait now: the client plays the interaction itself, and a frame would end it.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <returns>True while the frames wait.</returns>
    bool HoldsFrames(IPlayerChannelsContext player);

    /// <summary>
    /// The character was stunned, pushed, went down or died: what it was using ends, unless the game lets it go on. When it went down
    /// or died, the caller tells the client that its interaction ended; a stunned or pushed client ends it by itself.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="cause">What happened to the character.</param>
    /// <param name="now">Raid clock.</param>
    /// <returns>What became of it.</returns>
    InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now);

    /// <summary>
    /// Follows the input of a committed packet: movement ends a hold (the client stops it on its side and sends no request).
    /// A family whose <see cref="IPlayerFamily.Service"/> sees to that leaves this out.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="now">Raid clock.</param>
    void FollowInput(IPlayerChannelsContext player, double now)
    {
    }

    /// <summary>
    /// The player's connection closed: what they had open or held is free for the others. Afterwards
    /// <see cref="RaidWorld.ReleaseHolds"/> also frees what the raid itself knows the player holds. When a round ends with the
    /// player's death this runs for what they loot only (<see cref="IPlayerChannelsContext.ReleaseLoot"/>); <see cref="Interrupt"/>
    /// has ended the rest by then. A way out leaves this out: the channels end it after the departure, since it may just have
    /// taken the player along.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    void Release(IPlayerChannelsContext player)
    {
    }
}
