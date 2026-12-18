using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

/// <summary>
/// Places a batch's parent moves on the inventory its quantity operations left. Every moving item is lifted out
/// first, so swaps and capacity reductions are checked against the final layout rather than an intermediate one.
/// </summary>
internal static class ParentMoveLayout
{
    /// <summary>
    /// Moves each item named by <paramref name="parentMoves"/> to its first requested parent, skipping items the batch
    /// consumed; the last move of an item wins. <paramref name="augmentSlotId"/> is the augment slot's structural id, whose
    /// augment decides the carried containers the other moves see. Items whose position changes are stamped with
    /// <paramref name="etag"/> and <paramref name="updatedAt"/>, and <paramref name="moved"/> says whether any did. Returns
    /// null when a move names an item the player does not own, leaves a split stack unplaced, or targets a slot that is
    /// occupied, full, inactive or does not accept the item; throws <see cref="InvalidDataException"/> for an unknown
    /// destination.
    /// </summary>
    internal static PlayerInventory? Apply(InventoryCatalog catalog, long userId, AppliedOperations applied, IEnumerable<SetItemParents> parentMoves, string augmentSlotId,
        string etag, long updatedAt, out bool moved)
    {
        moved = false;
        PlayerInventory candidate = applied.Inventory;
        // Owned items include the mods nested in weapons; a mod's source area is its weapon's.
        Dictionary<string, (InventoryArea Area, OwnedItem Item)> owned = new(StringComparer.Ordinal);
        foreach (InventoryArea area in Enum.GetValues<InventoryArea>())
        {
            foreach (OwnedItem item in InventoryAreas.Items(candidate, area))
            {
                owned[item.InstanceId] = (area, item);
                foreach (OwnedItem mod in item.Mods ?? [])
                {
                    owned[mod.InstanceId] = (area, mod);
                }
            }
        }

        Dictionary<string, SetItemParents> moves = new(StringComparer.Ordinal);
        foreach (SetItemParents operation in parentMoves.Where(operation => !applied.Consumed.Contains(operation.ItemInstanceId)))
        {
            if (!owned.ContainsKey(operation.ItemInstanceId))
            {
                return null;
            }

            moves[operation.ItemInstanceId] = operation;
        }

        if (!applied.Created.All(moves.ContainsKey))
        {
            return null;
        }

        // Lift every moving item out of its area, and every moving mod out of its weapon.
        candidate = Enum.GetValues<InventoryArea>().Aggregate(candidate, (state, area) => InventoryAreas.WithItems(state, area,
            [.. InventoryAreas.Items(state, area).Where(item => !moves.ContainsKey(item.InstanceId))
                .Select(item => item.Mods is { } mods && mods.Any(mod => moves.ContainsKey(mod.InstanceId))
                    ? item with { Mods = mods.Where(mod => !moves.ContainsKey(mod.InstanceId)).ToArray() } : item)]));

        OwnedItem? finalAugment = candidate.Loadout.Augment;
        foreach (SetItemParents move in moves.Values.Where(move => move.ParentInstanceIds[0] == augmentSlotId))
        {
            if (finalAugment is not null)
            {
                return null;
            }

            finalAugment = owned[move.ItemInstanceId].Item with { Slot = null };
        }

        InventoryProjection projection = InventoryProjection.ForOperations(catalog, userId, candidate with { Loadout = candidate.Loadout with { Augment = finalAugment } });
        foreach (SetItemParents move in moves.Values)
        {
            InventoryPosition target = projection.Position(move.ParentInstanceIds[0]);
            (InventoryArea source, OwnedItem item) = owned[move.ItemInstanceId];
            if (target.FrameAssetId is { } targetFrame && targetFrame != catalog.FrameAssetId(projection.Inventory.Loadout)
                || !projection.Allows(move.ParentInstanceIds[0], item.Type))
            {
                return null;
            }

            // A move into a weapon's mod slot installs the mod in that weapon, in the slot the position names.
            if (target.ParentItemId is { } weaponId)
            {
                if (InstallMod(candidate, weaponId, target.Index, item with { Slot = target.Index, ETag = etag, UpdatedAt = updatedAt }) is not { } withMod)
                {
                    return null;
                }

                candidate = withMod;
                moved = true;
                continue;
            }

            IReadOnlyList<OwnedItem> destination = InventoryAreas.Items(candidate, target.Area);
            if (target.Area == InventoryArea.Stash ? destination.Count >= catalog.StashCapacity(candidate.Stash)
                : InventoryAreas.UsesSlots(target.Area) ? destination.Any(occupied => occupied.Slot == target.Index) : destination.Count > 0)
            {
                return null;
            }

            bool changed = source != target.Area || InventoryAreas.UsesSlots(source) && item.Slot != target.Index;
            OwnedItem placed = changed ? item with
            {
                Slot = InventoryAreas.UsesSlots(target.Area) ? target.Index : null,
                ETag = etag,
                UpdatedAt = updatedAt,
            } : item;
            candidate = InventoryAreas.WithItems(candidate, target.Area, [.. destination, placed]);
            moved |= changed;
        }

        return candidate;
    }

    // Installs a mod in a weapon's mod slot, wherever the weapon is carried; null when the weapon is gone or the slot is taken.
    private static PlayerInventory? InstallMod(PlayerInventory inventory, string weaponId, int slot, OwnedItem mod)
    {
        foreach (InventoryArea area in Enum.GetValues<InventoryArea>())
        {
            IReadOnlyList<OwnedItem> items = InventoryAreas.Items(inventory, area);
            int at = -1;
            for (int index = 0; index < items.Count; index++)
            {
                if (items[index].InstanceId == weaponId)
                {
                    at = index;
                    break;
                }
            }

            if (at < 0)
            {
                continue;
            }

            OwnedItem weapon = items[at];
            if (weapon.Mods?.Any(existing => existing.Slot == slot) == true)
            {
                return null;
            }

            OwnedItem[] updated = [.. items];
            updated[at] = weapon with { Mods = [.. weapon.Mods ?? [], mod] };
            return InventoryAreas.WithItems(inventory, area, updated);
        }

        return null;
    }
}
