using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The supply depots, which take field crates and give loot for them.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's supply depots, or null in a raid without any. Advanced on the game loop only.</summary>
    public SupplyDepotStates? SupplyDepots { get; }

    /// <summary>How clients get the supply depots, or null on a map without any.</summary>
    public SupplyDepotCatalog? SupplyDepotCatalog { get; }

    /// <summary>Whether a player has a crate in their hands that a supply depot takes.</summary>
    /// <param name="player">User id of the player.</param>
    /// <param name="depot">Depot index.</param>
    /// <returns>True when they have.</returns>
    internal bool CarriesSupplies(long player, int depot) => AcceptedSupplies(player, depot) is not null;

    // Takes the crate out of the hands of the player who puts it into a depot, unless they hold none by now.
    private bool TakeSupplies(long player, int depot) => AcceptedSupplies(player, depot) is { } tag && Carryables.Take(player, tag) is not null;

    // The tag for which a depot takes the object a player holds, or null when it does not.
    private string? AcceptedSupplies(long player, int depot) =>
        SupplyDepots!.Design.Placed[depot].Hatch.Accepts.FirstOrDefault(tag => Carryables.HeldBy(player, tag) is not null);
}
