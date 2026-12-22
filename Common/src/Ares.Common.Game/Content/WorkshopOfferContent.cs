using System.Globalization;
using System.Text.Json.Serialization;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Game.Content;

/// <summary>One seller of <see cref="AresContent.WorkshopOffersFile"/>: a station level with its recipes, the stations to build or the blueprints to learn.</summary>
/// <param name="OwnerGameAssetId">Item asset id of the seller; the menus list its offers there.</param>
/// <param name="Name">The seller's name, for the operator.</param>
/// <param name="OfferType">Where the game sells the offers, <c>Crafting</c> for recipes.</param>
/// <param name="Offers">The offers.</param>
internal sealed record WorkshopOfferGroup(
    [property: JsonPropertyName("owner")] long OwnerGameAssetId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("offerType")] string OfferType,
    [property: JsonPropertyName("offers")] IReadOnlyList<WorkshopOfferRow> Offers)
{
    /// <summary>The offers as the game reads them.</summary>
    public IEnumerable<OfferDescription> Descriptions() => Offers.Select(offer => offer.Description(OwnerGameAssetId, OfferType));
}

/// <summary>One offer of the workshop.</summary>
/// <param name="OfferId">Key the purchase operation names the offer by.</param>
/// <param name="Title">Internal title; the menus show the reward item's own name.</param>
/// <param name="OrderIndex">Position in the seller's list.</param>
/// <param name="Cost">What one purchase costs; empty for a free offer.</param>
/// <param name="Rewards">What one purchase gives.</param>
/// <param name="RequiredItems">Items the player must own, such as a learned blueprint; null for none.</param>
/// <param name="IsVisible">Listed even when the player lacks the required items.</param>
internal sealed record WorkshopOfferRow(
    [property: JsonPropertyName("offerId")] long OfferId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("orderIndex")] long OrderIndex,
    [property: JsonPropertyName("cost")] IReadOnlyList<ItemAssetAmount> Cost,
    [property: JsonPropertyName("rewards")] IReadOnlyList<ItemAssetAmount> Rewards,
    [property: JsonPropertyName("requiredItems")] IReadOnlyList<ItemAssetAmount>? RequiredItems = null,
    [property: JsonPropertyName("isVisible")] bool IsVisible = true)
{
    private const double FullDurability = 1.0;

    /// <summary>The offer as the game reads it: without a stock or dates, its rewards new.</summary>
    public OfferDescription Description(long owner, string offerType) => new(OfferId, offerType, Title, LocalizedDescription: "", owner, DurationInSeconds: 0, IsVisible,
        [.. (RequiredItems ?? []).Select(required => new OfferRequirement(required.GameAssetId, required.Amount))],
        new OfferCostPackage([.. Cost.Select(price => new OfferCostItem(price.GameAssetId, price.Amount, FullDurability))]),
        new ItemAmountsOfferCost(Cost),
        new OfferRewardPackage([.. Rewards.Select((reward, index) => new OfferRewardedItem(reward.GameAssetId, reward.Amount, FullDurability, [],
            index.ToString(CultureInfo.InvariantCulture), MaxAmount: 0, HideInUi: false))]),
        OrderIndex, OfferDescription.NoDate, OfferDescription.NoDate, new OfferLimit(RefreshInterval: 0, MaxAmount: 0));
}
