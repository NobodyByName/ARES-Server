namespace Ares.Raid.World.Players;

/// <summary>A family whose use takes time: the player holds or goes through it over several frames (a breach, a search, a descent).</summary>
internal interface ITimedFamily : IUsableFamily
{
    /// <summary>
    /// Whether the character's own pawn frames wait now: the client plays the interaction itself, and a frame would end it.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <returns>True while the frames wait.</returns>
    bool HoldsFrames(IPlayerChannelsContext player);
}
