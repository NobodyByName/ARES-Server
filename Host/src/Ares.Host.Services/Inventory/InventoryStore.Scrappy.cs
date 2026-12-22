using System.Globalization;
using System.Text.Json.Nodes;
using Ares.Common.Game.Content;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

public sealed partial class InventoryStore
{
    // The last log line about unknown Scrappy content, so that reading the same save again logs nothing.
    private string? _leftOutOfScrappy;

    /// <summary>
    /// Moves what Scrappy gathered to the stash, all or nothing. When there is nothing, as after a repeated request, the reply
    /// has no changes.
    /// </summary>
    public ServiceReply CollectScrappy(DateTimeOffset now)
    {
        lock (_lock)
        {
            Refresh();
            if (_state.RaidTicketId is not null)
            {
                return ServiceReply.Error(409, "inventory_reserved_for_raid");
            }

            if (_state.Scrappy is not { } scrappy || scrappy.Finds.Count == 0 && !scrappy.Food.Any(food => food.Eaten))
            {
                return ServiceReply.Ok(new ClaimRoundCraftingOffersResponse(Changeset.Empty));
            }

            long revision = checked(_state.Revision + 1);
            if (_rules.Collect(_state, scrappy, ItemETag(revision), now.ToUnixTimeMilliseconds()) is not { } collected)
            {
                return ServiceReply.Error(400, "stash_full");
            }

            Dictionary<string, InventoryItem> before = _projection.Snapshot.Items.ToDictionary(item => item.InstanceId, StringComparer.Ordinal);
            Save(collected with { Revision = revision });
            IReadOnlyList<InventoryItem> after = _projection.Snapshot.Items;
            return ServiceReply.Ok(new ClaimRoundCraftingOffersResponse(Changeset.Empty with
            {
                Items = new ItemChanges([.. after.Where(item => !before.ContainsKey(item.InstanceId))],
                    [.. after.Where(item => before.TryGetValue(item.InstanceId, out InventoryItem? previous) && previous.ETag != item.ETag)], []),
            }));
        }
    }

    // Leaves out the finds and food the content no longer has, and puts Scrappy back at his first level when his own is gone.
    // The save itself changes with the player's next inventory change.
    private PlayerInventory WithKnownScrappy(PlayerInventory inventory)
    {
        ScrappyContent content = Catalog.Scrappy;
        if (inventory.Scrappy is not { } scrappy)
        {
            return inventory;
        }

        ILookup<bool, ScrappyFind> finds = scrappy.Finds.ToLookup(find => content.IsFind(find.OfferId));
        ILookup<bool, ScrappyFood> food = scrappy.Food.ToLookup(piece => content.IsFood(piece.OfferId));
        bool knownLevel = content.Levels.Contains(scrappy.Level);
        if (knownLevel && !finds[false].Any() && !food[false].Any())
        {
            return inventory;
        }

        LogOnce(new JsonObject
        {
            ["scrappy"] = "left_out_unknown_content",
            ["player"] = _userId,
            ["level"] = knownLevel ? null : scrappy.Level,
            ["finds"] = new JsonArray([.. finds[false].Select(find => JsonValue.Create(find.OfferId))]),
            ["food"] = new JsonArray([.. food[false].Select(piece => JsonValue.Create(piece.OfferId))]),
        });
        return inventory with { Scrappy = new PlayerScrappy(knownLevel ? scrappy.Level : content.Levels[0], [.. finds[true]], [.. food[true]]) };

        void LogOnce(JsonObject leftOut)
        {
            string line = leftOut.ToJsonString();
            if (line == _leftOutOfScrappy)
            {
                return;
            }

            _leftOutOfScrappy = line;
            _log?.Write(leftOut);
        }
    }

    // Sets Scrappy's level from the operator console; what he gathered stays.
    private void SetScrappyLevel(long level, long quantity)
    {
        lock (_lock)
        {
            Refresh();
            if (quantity != 1 || _state.Scrappy is not { } scrappy)
            {
                throw new InvalidDataException("Invalid Scrappy level");
            }

            if (_state.RaidTicketId is not null)
            {
                throw new InvalidOperationException("The inventory is reserved for a raid");
            }

            Save(_state with { Revision = checked(_state.Revision + 1), Scrappy = scrappy with { Level = level } });
        }
    }

    // Scrappy's finds and food as the game reads them: a find's amount is how many raids gave it, the amount of food is 0
    // until he ate it.
    private IEnumerable<OfferTransaction> Transactions(PlayerScrappy scrappy)
    {
        string owner = InventoryProjection.ScrappyInstanceId(_userId);
        return scrappy.Finds.Select(find => new OfferTransaction(find.Rounds, Catalog.Scrappy.Offer(find.OfferId).DurationInSeconds, find.OfferId, owner, find.FoundAt,
                InventoryProjection.StructuralId(_userId, "scrappy/finds/" + find.OfferId.ToString(CultureInfo.InvariantCulture))))
            .Concat(scrappy.Food.Select(food => new OfferTransaction(food.Eaten ? 1 : 0, Catalog.Scrappy.Offer(food.OfferId).DurationInSeconds, food.OfferId, owner, food.FedAt, food.Id)));
    }
}
