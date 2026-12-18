using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Ares.Common.Game.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Inventory;

/// <summary>Builds the game's inventory graph from owned items, the stash container tier and shared loadout definitions.</summary>
internal sealed class InventoryProjection
{
    /// <summary>Version of every unlock item, which never changes once owned.</summary>
    private const string UnlockETag = "ares-unlock";

    private readonly Dictionary<string, InventoryPosition> _positions = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyList<long>> _allowed = new(StringComparer.Ordinal);
    private readonly InventoryCatalog _catalog;

    private InventoryProjection(InventoryCatalog catalog, long userId, PlayerInventory inventory, bool allowOverflow = false)
    {
        _catalog = catalog;
        Inventory = Validate(catalog, inventory, allowOverflow);
        List<InventoryItem> items = [];
        if (inventory.Stash.ContainerAssetId != 0)
        {
            BuildNode(catalog.StashSlotAssetId, "stash", new InventoryPosition(InventoryArea.Stash, 0));
        }

        // The Bonus stash's slots hold the stash items past the stash container's slots.
        if (inventory.Stash.BonusContainerAssetId != 0)
        {
            BuildNode(catalog.BonusStashSlotAssetId, "bonus-stash", new InventoryPosition(InventoryArea.Stash, catalog.MainStashCapacity(inventory.Stash)));
        }

        // The stock menu looks up the next frame and migrates items locally before committing
        // operations. The tree keeps every supported frame present, with independent permanent slot IDs.
        LoadoutContents contents = new(InventoryAreas.Items(inventory, InventoryArea.Augment).SingleOrDefault() is { } augment ? Item(catalog, augment) : null,
            ((StructuralItemSlots)catalog.ByAsset[catalog.Items.StandardFrameAssetId].SlotConfig!).SlotAssetIds.ToDictionary(branch => branch,
                branch => catalog.Branch(branch) is { } location ? Contents(location.Area) : []))
        {
            Mods = WeaponMods(),
        };
        LoadoutTree tree = LoadoutTree.Build(catalog.Items, contents, Structure);
        items.AddRange(tree.Items);
        foreach ((string id, LoadoutSlot slot) in tree.Slots)
        {
            // Slots without a position stay empty: the default melee structure.
            InventoryPosition? position = slot.Branch == catalog.Items.AugmentSlotAssetId ? new InventoryPosition(InventoryArea.Augment, slot.Index)
                : catalog.Branch(slot.Branch) is { } location ? location with { Index = location.Index + slot.Index, FrameAssetId = slot.FrameAssetId }
                : null;
            if (position is null)
            {
                continue;
            }

            _positions.Add(id, position);
            _allowed.Add(id, slot.AllowedAssetIds);
        }

        // The mod slots of every carried weapon and armor accept the mods their structure allows.
        foreach (InventoryArea area in (InventoryArea[])[InventoryArea.MainWeapon, InventoryArea.SecondaryWeapon, InventoryArea.Shield,
            InventoryArea.Backpack, InventoryArea.QuickUse, InventoryArea.SafePockets])
        {
            foreach (OwnedItem weapon in InventoryAreas.Items(inventory, area))
            {
                RegisterModSlots(weapon, area);
            }
        }

        items.AddRange(inventory.Wallet.Select(owned => Item(catalog, owned)));
        // Unlock items sit at the top level, like the official inventory's, under an id derived from the player and the item.
        items.AddRange(inventory.Unlocks.Select(asset => new InventoryItem(UnlockInstanceId(userId, asset), asset, 1, [], OwnedItem.FullDurability,
            OwnedItem.FullDurability, "", UnlockETag, 0)));
        Cosmetics = new CosmeticBranches(catalog.CosmeticRules, inventory.Cosmetics, Structure);
        items.AddRange(Cosmetics.Items);
        Snapshot = InventorySnapshots.Copy(new InventorySnapshot(userId, inventory.Revision, items.AsReadOnly(), tree.Roots));
        return;

        // The owned items of a loadout area by slot index; a single-item area has one slot.
        IReadOnlyList<InventoryItem?> Contents(InventoryArea area)
        {
            IReadOnlyList<OwnedItem> owned = InventoryAreas.Items(inventory, area);
            return [.. Enumerable.Range(0, catalog.LoadoutCapacity(inventory.Loadout, area)).Select(index =>
                (InventoryAreas.UsesSlots(area) ? owned.SingleOrDefault(stored => stored.Slot == index) : owned.SingleOrDefault()) is { } item ? Item(catalog, item) : null)];
        }

        // The installed mods of every owned weapon, by weapon instance id and mod-slot index, for the loadout tree.
        IReadOnlyDictionary<string, IReadOnlyList<InventoryItem?>> WeaponMods()
        {
            Dictionary<string, IReadOnlyList<InventoryItem?>> mods = new(StringComparer.Ordinal);
            foreach (InventoryArea area in Enum.GetValues<InventoryArea>())
            {
                foreach (OwnedItem weapon in InventoryAreas.Items(inventory, area))
                {
                    if (weapon.Mods is not { Count: > 0 } installed
                        || catalog.ByAsset[catalog.AssetId(weapon.Type)].SlotConfig is not StructuralItemSlots slots)
                    {
                        continue;
                    }

                    InventoryItem?[] bySlot = new InventoryItem?[slots.SlotAssetIds.Count];
                    foreach (OwnedItem mod in installed)
                    {
                        if (mod.Slot is { } slot && slot >= 0 && slot < bySlot.Length)
                        {
                            bySlot[slot] = Item(catalog, mod);
                        }
                    }

                    mods[weapon.InstanceId] = bySlot;
                }
            }

            return mods;
        }

        // Registers the position and allowed mods of each of a weapon's mod slots, so a move can target them.
        void RegisterModSlots(OwnedItem weapon, InventoryArea area)
        {
            if (catalog.ByAsset[catalog.AssetId(weapon.Type)].SlotConfig is not StructuralItemSlots slots)
            {
                return;
            }

            for (int index = 0; index < slots.SlotAssetIds.Count; index++)
            {
                if (catalog.ByAsset[slots.SlotAssetIds[index]].SlotConfig is SingleItemSlot single)
                {
                    string id = StructuralId(userId, "items/" + weapon.InstanceId + "/" + index.ToString(CultureInfo.InvariantCulture));
                    _positions[id] = new InventoryPosition(area, index, ParentItemId: weapon.InstanceId);
                    _allowed[id] = single.AllowedSlotAssetIds;
                }
            }
        }

        // A stash weapon's mod-slot node, holding its installed mod when it has one.
        string StashModSlot(OwnedItem weapon, long slotAsset, int index)
        {
            List<string> modChildren = [];
            if (weapon.Mods?.FirstOrDefault(mod => mod.Slot == index) is { } mod)
            {
                items.Add(Item(catalog, mod));
                modChildren.Add(mod.InstanceId);
            }

            InventoryItem node = Structure(slotAsset, "items/" + weapon.InstanceId + "/" + index.ToString(CultureInfo.InvariantCulture), modChildren.AsReadOnly());
            items.Add(node);
            return node.InstanceId;
        }

        // A stash slot, its owned container tier and the stored items.
        string BuildNode(long asset, string path, InventoryPosition? position)
        {
            ItemDescription definition = catalog.ByAsset[asset];
            string id = StructuralId(userId, path);
            List<string> children = [];
            switch (definition.SlotConfig)
            {
                case SingleItemSlot { DefaultSlotAssetId: not 0, IsRequired: true } single:
                    // A stash slot holds the owned container tier; its structural id stays the same across upgrades.
                    children.Add(BuildNode(asset == catalog.StashSlotAssetId ? inventory.Stash.ContainerAssetId
                        : asset == catalog.BonusStashSlotAssetId ? inventory.Stash.BonusContainerAssetId
                        : single.DefaultSlotAssetId, path + "/container", position));
                    break;
                case ItemSlotArray array:
                    int count = checked((int)array.NumberOfSlots);
                    for (int index = 0; index < count; index++)
                    {
                        InventoryPosition? next = position is null ? null
                            : position with { Index = position.Index + index };
                        children.Add(BuildNode(array.SlotAssetId, path + "/" + index.ToString(CultureInfo.InvariantCulture), next));
                    }

                    break;
                case SingleItemSlot { IsRequired: false } single:
                    if (position is null)
                    {
                        // Slots without a position stay empty: weapon mod slots.
                        break;
                    }

                    _positions.Add(id, position);
                    _allowed.Add(id, single.AllowedSlotAssetIds);
                    OwnedItem? owned = InventoryAreas.Items(inventory, position.Area)
                        .OrderBy(item => item.Type, StringComparer.Ordinal).ThenBy(item => item.InstanceId, StringComparer.Ordinal).ElementAtOrDefault(position.Index);
                    if (owned is not null)
                    {
                        long itemAsset = catalog.AssetId(owned.Type);
                        if (!single.AllowedSlotAssetIds.Contains(itemAsset))
                        {
                            throw new InvalidDataException("Item is incompatible with its equipment slot");
                        }

                        // The menu shows a weapon's mod slots only from these child nodes; an installed mod rides in its slot.
                        RegisterModSlots(owned, InventoryArea.Stash);
                        List<string> modSlots = catalog.ByAsset[itemAsset].SlotConfig is StructuralItemSlots weaponSlots
                            ? [.. weaponSlots.SlotAssetIds.Select((slot, index) => StashModSlot(owned, slot, index))]
                            : [];
                        items.Add(Item(catalog, owned) with { Slots = modSlots.AsReadOnly() });
                        children.Add(owned.InstanceId);
                    }

                    break;
                default:
                    throw new InvalidDataException("Unsupported inventory structure");
            }

            InventoryItem node = Structure(asset, path, children.AsReadOnly());
            items.Add(node);
            return node.InstanceId;
        }

        InventoryItem Structure(long asset, string path, IReadOnlyList<string> children)
        {
            string etag = "ares-structure-" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('|', children))));
            return new InventoryItem(StructuralId(userId, path), asset, 1, children, OwnedItem.FullDurability, OwnedItem.FullDurability, "", etag, 0);
        }
    }

    internal PlayerInventory Inventory { get; }

    /// <summary>The customization branches, which hold no owned item stacks.</summary>
    internal CosmeticBranches Cosmetics { get; }

    internal InventorySnapshot Snapshot { get; }
    internal static InventoryProjection Create(InventoryCatalog catalog, long userId, PlayerInventory inventory) => new(catalog, userId, inventory);
    // A batch may temporarily remove an augment before moving items out of its larger containers.
    // Only the final projection is validated and saved; provisional over-capacity items stay owned.
    internal static InventoryProjection ForOperations(InventoryCatalog catalog, long userId, PlayerInventory inventory) =>
        new(catalog, userId, inventory, allowOverflow: true);

    internal InventoryPosition Position(string slotId) => _positions.GetValueOrDefault(slotId)
        ?? throw new InvalidDataException("Unknown inventory destination slot");

    internal bool Allows(string slotId, string itemType) => _allowed.TryGetValue(slotId, out IReadOnlyList<long>? assets)
        && assets.Contains(_catalog.AssetId(itemType));

    private static PlayerInventory Validate(InventoryCatalog catalog, PlayerInventory inventory, bool allowOverflow)
    {
        if (inventory is not
            {
                Revision: >= 0,
                Loadout:
                {
                    Backpack.Items.Count: <= InventorySnapshots.MaximumItems,
                    QuickUse.Items.Count: <= InventorySnapshots.MaximumItems,
                    SafePockets.Items.Count: <= InventorySnapshots.MaximumItems,
                },
                OperationReceipts.Count: <= 32,
            }
            || inventory.RaidTicketId is { } ticket && (!Guid.TryParseExact(ticket, "D", out Guid id) || id.ToString("D") != ticket)
            || inventory.OperationReceipts.Any(receipt => receipt is not { RequestId.Length: > 0 and <= 128, Sha256.Length: 64 }
                || receipt.RequestId.Any(character => char.IsControl(character) || char.IsWhiteSpace(character))
                || receipt.Sha256.Any(character => !char.IsAsciiHexDigitLower(character))
                || receipt.DeletedItemIds is not { Count: <= InventorySnapshots.MaximumItems }
                || receipt.DeletedItemIds.Any(deletedId => deletedId is not { Length: > 0 and <= 128 } || deletedId.Any(char.IsControl))
                || receipt.DeletedItemIds.Distinct(StringComparer.Ordinal).Count() != receipt.DeletedItemIds.Count)
            || inventory.OperationReceipts.Select(receipt => receipt.RequestId).Distinct(StringComparer.Ordinal).Count() != inventory.OperationReceipts.Count)
        {
            throw new InvalidDataException("Invalid player inventory");
        }

        if (inventory.Unlocks.Distinct().Count() != inventory.Unlocks.Count || inventory.Unlocks.Any(asset => !catalog.UnlockItems.Contains(asset)))
        {
            throw new InvalidDataException("Invalid unlock items");
        }

        if (inventory.OfferTransactions.DistinctBy(transaction => transaction.OfferId).Count() != inventory.OfferTransactions.Count
            || inventory.OfferTransactions.Any(transaction => transaction is not { StartTime: >= 0, Amount: > 0 }
                || catalog.Offer(transaction.OfferId) is not { Limited.MaxAmount: > 0 }))
        {
            throw new InvalidDataException("Invalid offer transactions");
        }

        HashSet<string> ids = [];
        foreach (InventoryArea area in Enum.GetValues<InventoryArea>())
        {
            IReadOnlyList<OwnedItem> contents = InventoryAreas.Items(inventory, area)
                ?? throw new InvalidDataException("Missing inventory item array");
            int capacity = catalog.Capacity(inventory, area);
            HashSet<int> slots = [];
            if (!allowOverflow && contents.Count > capacity)
            {
                throw new InvalidDataException("Inventory capacity exceeded");
            }

            foreach (OwnedItem item in contents)
            {
                if (item is not { InstanceId.Length: > 0 and <= 128, Type.Length: > 0 and <= 256, Quantity: > 0, ETag.Length: <= 128, UpdatedAt: >= 0 }
                    || item.InstanceId.Any(char.IsControl) || !ids.Add(item.InstanceId)
                    || !double.IsFinite(item.Durability) || !double.IsFinite(item.MaxDurability)
                    || item.Durability < 0 || item.MaxDurability < item.Durability
                    || !InventoryAreas.UsesSlots(area) && item.Slot is not null
                    || InventoryAreas.UsesSlots(area) && (item.Slot is not { } slot || slot < 0 || slot >= InventorySnapshots.MaximumItems || !allowOverflow && slot >= capacity || !slots.Add(slot)))
                {
                    throw new InvalidDataException("Invalid owned item or position");
                }

                ItemDescription definition = catalog.ByAsset[catalog.AssetId(item.Type)];
                if (item.Quantity > definition.MaxAmount || !definition.Stackable && item.Quantity != 1)
                {
                    throw new InvalidDataException("Invalid item quantity");
                }

                if ((area == InventoryArea.Wallet) != catalog.IsCurrency(item.Type)
                    || area == InventoryArea.Wallet && contents.Count(other => other.Type == item.Type) != 1)
                {
                    throw new InvalidDataException("Currencies belong in the wallet, one stack each");
                }

                // Installed mods: one per mod slot, an item the slot allows, with a unique identity.
                if (item.Mods is { } mods)
                {
                    int modSlotCount = definition.SlotConfig is StructuralItemSlots weaponSlots ? weaponSlots.SlotAssetIds.Count : 0;
                    HashSet<int> modSlots = [];
                    foreach (OwnedItem mod in mods)
                    {
                        if (mod is not { InstanceId.Length: > 0 and <= 128, Quantity: 1, Slot: { } modSlot }
                            || mod.InstanceId.Any(char.IsControl) || !ids.Add(mod.InstanceId)
                            || modSlot < 0 || modSlot >= modSlotCount || !modSlots.Add(modSlot)
                            || !double.IsFinite(mod.Durability) || !double.IsFinite(mod.MaxDurability)
                            || mod.Durability < 0 || mod.MaxDurability < mod.Durability
                            || definition.SlotConfig is not StructuralItemSlots modSlotDefs
                            || catalog.ByAsset[modSlotDefs.SlotAssetIds[modSlot]].SlotConfig is not SingleItemSlot single
                            || !single.AllowedSlotAssetIds.Contains(catalog.AssetId(mod.Type)))
                        {
                            throw new InvalidDataException("Invalid installed weapon mod");
                        }
                    }
                }
            }
        }

        return inventory;
    }

    private static InventoryItem Item(InventoryCatalog catalog, OwnedItem owned) => new(owned.InstanceId, catalog.AssetId(owned.Type), owned.Quantity, [],
        owned.Durability, owned.MaxDurability, "", owned.ETag, owned.UpdatedAt);

    /// <summary>The instance id of the player's unlock item <paramref name="assetId"/>.</summary>
    private static string UnlockInstanceId(long userId, long assetId) => StructuralId(userId, "unlocks/" + assetId.ToString(CultureInfo.InvariantCulture));

    /// <summary>A stable instance id (a GUID) for <paramref name="path"/> of the player's inventory.</summary>
    internal static string StructuralId(long userId, string path)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(userId.ToString(CultureInfo.InvariantCulture) + "/" + path));
        return new Guid(hash.AsSpan(0, 16)).ToString("D");
    }
}
