using Ares.Common.Game.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

/// <summary>What <see cref="InventoryStore.Settle"/> did with a raid result.</summary>
public enum RaidSettlement
{
    /// <summary>The carried items replaced the reserved loadout and the reservation was released.</summary>
    Saved,

    /// <summary>The inventory is not reserved for the result's ticket, because it was settled or released before. Nothing changed.</summary>
    NotReserved,
}

public sealed partial class InventoryStore
{
    /// <summary>
    /// Replaces the reserved loadout with what the player carried home, keeps the stash and releases the
    /// reservation in one save. Brought items that are unchanged and in the same place keep their version;
    /// changed, moved and new items are stamped with the new revision. Releasing the reservation in the same
    /// save makes a repeated result a no-op.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The result is malformed, stale, belongs to another player or does not fit the inventory. Nothing is
    /// saved and the reservation is kept.
    /// </exception>
    public RaidSettlement Settle(RaidResult result, DateTimeOffset now)
    {
        RaidResults.Validate(result);
        lock (_lock)
        {
            Refresh();
            if (_state.RaidTicketId != result.TicketId)
            {
                return RaidSettlement.NotReserved;
            }

            if (result.UserId != _userId)
            {
                throw new InvalidDataException("The raid result belongs to another player");
            }

            if (result.Revision != _database.ReadReservation(Catalog, _userId, result.TicketId)!.Loadout.Revision)
            {
                throw new InvalidDataException("The raid result does not match the reserved loadout revision");
            }

            HashSet<string> stashIds = _state.Stash.Items.Select(item => item.InstanceId).ToHashSet(StringComparer.Ordinal);
            Dictionary<string, (InventoryArea Area, OwnedItem Item)> brought = Enum.GetValues<InventoryArea>()
                .Where(area => area is not (InventoryArea.Stash or InventoryArea.Wallet))
                .SelectMany(area => InventoryAreas.Items(_state, area).Select(item => (Area: area, Item: item)))
                .ToDictionary(entry => entry.Item.InstanceId, StringComparer.Ordinal);
            long revision = checked(_state.Revision + 1);
            string etag = ItemETag(revision);
            long updatedAt = now.ToUnixTimeMilliseconds();
            Dictionary<InventoryArea, List<OwnedItem>> placed = [];
            foreach (CarriedItem carried in result.Items)
            {
                if (stashIds.Contains(carried.Item.InstanceId))
                {
                    throw new InvalidDataException("A carried item has the id of a stash item");
                }

                InventoryArea area = CarriedArea(carried.Place);
                OwnedItem item = new(carried.Item.InstanceId, Catalog.TechnicalName(carried.Item.GameAssetId), carried.Item.Amount,
                    carried.Item.Durability, carried.Item.MaxDurability, etag, updatedAt)
                {
                    Slot = InventoryAreas.UsesSlots(area) ? carried.Slot : null,
                    Mods = ReportedMods(carried, etag, updatedAt),
                };
                if (brought.TryGetValue(item.InstanceId, out (InventoryArea Area, OwnedItem Item) previous))
                {
                    // A raid that reports no mod layout (an older raid server) leaves the one the weapon went in with;
                    // a reported layout, an empty one included, replaces it.
                    item = item with { Mods = item.Mods ?? previous.Item.Mods };
                    if (previous.Area == area
                        && previous.Item == item with { ETag = previous.Item.ETag, UpdatedAt = previous.Item.UpdatedAt })
                    {
                        item = previous.Item;
                    }
                }

                if (!placed.TryGetValue(area, out List<OwnedItem>? items))
                {
                    placed[area] = items = [];
                }

                items.Add(item);
            }

            PlayerInventory candidate = _state with { Revision = revision, Loadout = PlayerInventory.Empty.Loadout, RaidTicketId = null };
            foreach ((InventoryArea area, List<OwnedItem> items) in placed)
            {
                candidate = InventoryAreas.WithItems(candidate, area, items);
            }

            Save(candidate);
            return RaidSettlement.Saved;
        }
    }

    private static InventoryArea CarriedArea(string place) => place switch
    {
        CarriedPlaces.Augment => InventoryArea.Augment,
        CarriedPlaces.Shield => InventoryArea.Shield,
        CarriedPlaces.MainWeapon => InventoryArea.MainWeapon,
        CarriedPlaces.SecondaryWeapon => InventoryArea.SecondaryWeapon,
        CarriedPlaces.Backpack => InventoryArea.Backpack,
        CarriedPlaces.QuickUse => InventoryArea.QuickUse,
        CarriedPlaces.SafePockets => InventoryArea.SafePockets,
        _ => throw new InvalidDataException("Invalid carried item place"),
    };

    /// <summary>
    /// The mods a carried item reports, as owned items in their mod slots; null when the raid reports no layout.
    /// Each mod must sit in a mod slot the carrying item has and that accepts it.
    /// </summary>
    /// <exception cref="InvalidDataException">A reported mod does not fit the carrying item's mod slots.</exception>
    private IReadOnlyList<OwnedItem>? ReportedMods(CarriedItem carried, string etag, long updatedAt)
    {
        if (carried.Mods is not { } reported)
        {
            return null;
        }

        ItemDescription definition = Catalog.ByAsset[carried.Item.GameAssetId];
        List<OwnedItem> mods = [];
        foreach (CarriedMod mod in reported)
        {
            if (definition.SlotConfig is not StructuralItemSlots slots || mod.Slot >= slots.SlotAssetIds.Count
                || Catalog.ByAsset[slots.SlotAssetIds[mod.Slot]].SlotConfig is not SingleItemSlot single
                || !single.AllowedSlotAssetIds.Contains(mod.Item.GameAssetId))
            {
                throw new InvalidDataException("A carried mod does not fit its weapon's mod slot");
            }

            mods.Add(new OwnedItem(mod.Item.InstanceId, Catalog.TechnicalName(mod.Item.GameAssetId), mod.Item.Amount,
                mod.Item.Durability, mod.Item.MaxDurability, etag, updatedAt)
            {
                Slot = mod.Slot,
            });
        }

        return mods;
    }
}
