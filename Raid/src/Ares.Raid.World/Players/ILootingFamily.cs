using Ares.Raid.World.Movement;

namespace Ares.Raid.World.Players;

/// <summary>A family with something to loot, which opens the client's looting menu (containers, bodies, wrecks).</summary>
internal interface ILootingFamily : ITimedFamily
{
    /// <summary>Sees every interaction request before the families take it: the client closing its looting menu ends there.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="request">The request.</param>
    /// <returns>True when the request closed the looting menu.</returns>
    bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request);
}
