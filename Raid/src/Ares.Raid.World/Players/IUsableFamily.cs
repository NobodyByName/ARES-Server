using Ares.Raid.World.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>A family with interactions the player can use (a door's button, a container's search, a pickup).</summary>
internal interface IUsableFamily : IPlayerFamily
{
    /// <summary>Takes an interaction request the families before it left.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="request">The request.</param>
    /// <param name="repeated">Whether it repeats the request of the previous input frame (a held press).</param>
    /// <param name="now">Raid clock.</param>
    /// <returns>True when the request ends here; false passes it on to the next family.</returns>
    bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now);

    /// <summary>Whether the client may use an interaction target it focuses: pawn frames keep it as their focus.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The focused object.</param>
    /// <returns>True when the target is one of the family's and usable now.</returns>
    bool Usable(IPlayerChannelsContext player, ulong target);

    /// <summary>
    /// From how far the player may press one of the family's interactions: a press from farther away never reaches
    /// <see cref="TryHandle"/>.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The interaction.</param>
    /// <returns>The reach; <see langword="null"/> when the target is not one of the family's, or the family itself decides.</returns>
    PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) => null;

    /// <summary>
    /// Whether an interaction is one of the family's in this raid now, usable or not (that of a raider who is down goes when
    /// they get up). A request that no family took on one that none knows is logged as unknown.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The interaction.</param>
    /// <returns>True when it is one of the family's.</returns>
    bool Knows(IPlayerChannelsContext player, ulong target);

    /// <summary>Whether an interaction is one of the family's that the game lets a downed character use (<see cref="DownedInteractable"/>).</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The interaction.</param>
    /// <returns>True when a downed character may use it.</returns>
    bool UsableWhileDowned(IPlayerChannelsContext player, ulong target);

    /// <summary>
    /// Whether an interaction is one of the family's that a character with an object in its hands may not use. The game lets it
    /// use only the interactions the object allows: none of those that breach, search or pick something up.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The interaction.</param>
    /// <returns>True when it needs free hands.</returns>
    bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => false;

    /// <summary>
    /// Whether this client has one of the family's interactions, so that another player's character may be shown using it. A
    /// family whose use is not shown to the other players answers false.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="target">The interaction another player uses.</param>
    /// <returns>True when the client has it.</returns>
    bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target);
}
