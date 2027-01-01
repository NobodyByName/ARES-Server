namespace Ares.Host.Services.Inventory;

/// <summary>
/// What a player has that the content or the game data does not know, as after an operator took something out again, or that has no room, such as
/// coins Trials gave to a full wallet. It is only stored: nothing shows, counts or spends it. <see cref="InventoryFit"/> gives it back once it is
/// known and has room.
/// </summary>
public sealed record PlayerSetAside
{
    /// <summary>Items, currencies, and what of a stack is over the limit and has no room.</summary>
    public IReadOnlyList<OwnedItem> Items { get; init; } = [];

    /// <summary>Unlock items.</summary>
    public IReadOnlyList<long> Unlocks { get; init; } = [];

    /// <summary>Workshop stations.</summary>
    public IReadOnlyList<PlayerStation> Stations { get; init; } = [];

    /// <summary>Purchases of limited offers.</summary>
    public IReadOnlyList<PlayerOfferTransaction> OfferTransactions { get; init; } = [];

    internal int Count => Items.Count + Unlocks.Count + Stations.Count + OfferTransactions.Count;

    internal PlayerSetAside With(PlayerSetAside more) => new()
    {
        Items = [.. Items, .. more.Items],
        Unlocks = [.. Unlocks, .. more.Unlocks],
        Stations = [.. Stations, .. more.Stations],
        OfferTransactions = [.. OfferTransactions, .. more.OfferTransactions],
    };
}
