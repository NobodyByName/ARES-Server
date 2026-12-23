using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Content;

/// <summary>
/// The two prices of an offer or upgrade: <c>costPackage</c>, which some of the game's menus show, and <c>cost</c>, which
/// Host charges.
/// </summary>
internal static class ShownPrice
{
    /// <summary>What a file with two different prices has to change, after the name of the offer or upgrade.</summary>
    public const string Rule = "must list the same item amounts in costPackage (the price the game shows) as in cost (the price Host charges), "
        + "or none for a scrap value";

    /// <summary>Whether players are charged what they are shown, in whatever order and parts the items are listed.</summary>
    /// <param name="shown">The price the game shows.</param>
    /// <param name="charged">The price Host charges.</param>
    /// <returns>Whether both ask for the same.</returns>
    public static bool Matches(OfferCostPackage shown, OfferCost charged) => charged is ItemAmountsOfferCost amounts
        ? Totals(shown.CostItems.Select(item => (item.GameAssetId, item.Amount))).SequenceEqual(Totals(amounts.ItemAmounts.Select(item => (item.GameAssetId, item.Amount))))
        : shown.CostItems.Count == 0;

    // What a price asks for of each item, by item.
    private static IEnumerable<(long Item, long Amount)> Totals(IEnumerable<(long Item, long Amount)> price) =>
        price.GroupBy(part => part.Item, (item, parts) => (item, parts.Sum(part => part.Amount))).Order();
}
