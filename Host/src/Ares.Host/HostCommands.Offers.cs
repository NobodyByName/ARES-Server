using System.Globalization;
using Ares.Common.Terminal;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host;

internal sealed partial class HostCommands
{
    private const string ResetOffers = "reset";
    private static readonly string[] s_offerCommands = [ResetOffers];

    // The offers command: a player's purchases of limited trader offers, and restocking them.
    private ConsoleCommand Offers => new("offers",
    [
        "offers <account>  List the limited trader offers the player bought in their current period, and when they restock",
        "offers <account> reset [offer-id|title]  Give the player the full stock of one limited offer, or of all of them (the client shows it from its next sign-in)",
    ], (words, line, reply) => RunGuarded("Offers command", reply, services => OfferCommand(services, words, line, reply)), MinimumWords: 2,
        Complete: preceding => preceding switch
        {
            [_, _] => s_offerCommands,
            [_, _, var subcommand] when subcommand.Equals(ResetOffers, StringComparison.OrdinalIgnoreCase) && Services is { } services =>
                services.Players.Catalog.LimitedOffers(DateTimeOffset.UtcNow).Select(offer => offer.OfferId.ToString(CultureInfo.InvariantCulture)),
            _ => [],
        },
        Describe: (preceding, name) => preceding is [_, _, var subcommand] && subcommand.Equals(ResetOffers, StringComparison.OrdinalIgnoreCase)
            && long.TryParse(name, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long offerId)
                ? Services?.Players.Catalog.LimitedOffers(DateTimeOffset.UtcNow).FirstOrDefault(offer => offer.OfferId == offerId)?.Title
                : null);

    private static void OfferCommand(HostServices services, string[] words, string line, Action<string> reply)
    {
        if (services.Accounts.Find(words[1]) is not { } account || services.Players.Find(account.UserId) is not { } player)
        {
            reply($"No account {words[1]}.");
            return;
        }

        InventoryStore inventory = player.Inventory;
        switch (words.Length > 2 ? words[2].ToLowerInvariant() : "")
        {
            case "":
                ListBoughtOffers(inventory, reply);
                break;
            case ResetOffers when words.Length == 3:
                int restocked = inventory.RestockOffers();
                reply(restocked == 0 ? "Every limited offer already has its full stock."
                    : $"Restocked {restocked} limited offers. The client shows them from its next sign-in.");
                break;
            case ResetOffers:
                RestockOffer(inventory, Remainder(line, 3), reply);
                break;
            default:
                reply($"Use offers <account> [{string.Join('|', s_offerCommands)}]. Type help for details.");
                break;
        }
    }

    private static void ListBoughtOffers(InventoryStore inventory, Action<string> reply)
    {
        IReadOnlyList<OfferPurchases> bought = inventory.BoughtOffers(DateTimeOffset.UtcNow);
        foreach ((OfferDescription offer, long amount, DateTimeOffset? restock) in bought)
        {
            string restocks = restock is { } time ? $"restocks {time.UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)} UTC"
                : "never restocks";
            reply($"{offer.OfferId}  {OperatorConsole.SafeText(offer.Title)}  {offer.Limited.MaxAmount - amount}/{offer.Limited.MaxAmount} left, {restocks}");
        }

        int full = inventory.Catalog.LimitedOffers(DateTimeOffset.UtcNow).Count - bought.Count;
        reply(bought.Count == 0 ? $"All {full} limited offers have their full stock." : $"The other {full} limited offers have their full stock.");
    }

    // Restocks the one limited offer with that id, or else with that title (ignoring case).
    private static void RestockOffer(InventoryStore inventory, string argument, Action<string> reply)
    {
        IReadOnlyList<OfferDescription> offers = inventory.Catalog.LimitedOffers(DateTimeOffset.UtcNow);
        OfferDescription[] matches = long.TryParse(argument, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long offerId)
            ? [.. offers.Where(offer => offer.OfferId == offerId)]
            : [.. offers.Where(offer => offer.Title.Equals(argument, StringComparison.OrdinalIgnoreCase))];
        switch (matches)
        {
            case []:
                reply($"No limited offer {OperatorConsole.SafeText(argument)}.");
                break;
            case [var offer]:
                string title = OperatorConsole.SafeText(offer.Title);
                reply(inventory.RestockOffers(offer.OfferId) == 0 ? $"{title} already has its full stock."
                    : $"Restocked {title}. The client shows it from its next sign-in.");
                break;
            default:
                reply($"{OperatorConsole.SafeText(argument)} names {matches.Length} limited offers: "
                    + $"{string.Join(", ", matches.Select(offer => offer.OfferId.ToString(CultureInfo.InvariantCulture)))}. Restock one by its id.");
                break;
        }
    }
}
