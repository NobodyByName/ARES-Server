using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Players;

/// <summary>
/// Builds the <c>FEndOfRoundInventoryData</c> payload for <c>ClientFinalizeInventory</c> from a player's start-of-round
/// loadout and what remains at the end of a raid.
/// </summary>
internal static class EndOfRoundInventory
{
    private const int EmptySlotIndex = -1;

    /// <summary>Serializes the start-of-round and post-extraction loadout snapshots for <c>ClientFinalizeInventory</c>.</summary>
    public static Dictionary<string, object?> ForExtraction(IPlayerChannelsContext player)
    {
        RaidInventory inventory = player.Member.Inventory;
        LoadoutDefinitions rules = inventory.Items.Definitions;
        return new Dictionary<string, object?>
        {
            ["LoadoutStartOfRound"] = StartSnapshot(player.Member.Loadout, inventory.Items, rules),
            ["LoadoutEndOfRound"] = ExtractionSnapshot(player, inventory, rules),
        };
    }

    /// <summary>Serializes the start-of-round and post-defeat loadout snapshots for <c>ClientFinalizeInventory</c>.</summary>
    public static Dictionary<string, object?> ForDefeat(IPlayerChannelsContext player)
    {
        RaidInventory inventory = player.Member.Inventory;
        LoadoutDefinitions rules = inventory.Items.Definitions;
        PlayerDownedDefinition death = player.Raid.GameData.Data.PlayerDowned;
        ItemCatalog catalog = player.Raid.GameData.Data.Items;
        return new Dictionary<string, object?>
        {
            ["LoadoutStartOfRound"] = StartSnapshot(player.Member.Loadout, inventory.Items, rules),
            ["LoadoutEndOfRound"] = DefeatSnapshot(player, inventory, rules, death, catalog),
        };
    }

    private static Dictionary<string, object?> StartSnapshot(PlayerLoadout loadout, RaidItems raidItems, LoadoutDefinitions rules)
    {
        LoadoutContents parsed = LoadoutTree.Parse(rules, loadout);
        long frameAssetId = parsed.FrameAssetId(rules);
        long? augmentAssetId = parsed.Augment?.GameAssetId;
        LoadoutBranches places = raidItems.LoadoutBranches;

        List<object?> trees = [];
        double weight = 0;

        int weapon0 = parsed.Branches.TryGetValue(places.MainWeapon, out IReadOnlyList<InventoryItem?>? main) && main.Count > 0 ? AddTree(main[0]) : EmptySlotIndex;
        int weapon1 = parsed.Branches.TryGetValue(places.SecondaryWeapon, out IReadOnlyList<InventoryItem?>? secondary) && secondary.Count > 0 ? AddTree(secondary[0]) : EmptySlotIndex;
        int armor = parsed.Branches.TryGetValue(places.Shield, out IReadOnlyList<InventoryItem?>? shield) && shield.Count > 0 ? AddTree(shield[0]) : EmptySlotIndex;
        object?[] backpack = AddBranch(places.Backpack);
        object?[] belt = AddBranch(places.QuickUse);
        IReadOnlyList<long> extra = rules.ExtraBranches(frameAssetId);
        object?[] auxiliary = extra.Count > 0 ? AddBranch(extra[0]) : [];
        object?[] safePockets = AddBranch(places.SafePockets);

        return Snapshot(frameAssetId, augmentAssetId ?? 0L, [.. trees], weapon0, weapon1, armor, backpack, belt, auxiliary, safePockets,
            weight, rules.MaximumWeight(augmentAssetId));

        int AddTree(InventoryItem? item)
        {
            if (item is null)
            {
                return EmptySlotIndex;
            }

            IReadOnlyList<InventoryItem?>? mods = parsed.Mods.GetValueOrDefault(item.InstanceId);
            int index = trees.Count;
            trees.Add(BuildTree(item, mods, rules, ref weight));
            return index;
        }

        object?[] AddBranch(long branchAsset)
        {
            if (!parsed.Branches.TryGetValue(branchAsset, out IReadOnlyList<InventoryItem?>? branch))
            {
                return [];
            }

            return [.. branch.Where(static item => item is not null).Select(object? (item) => AddTree(item))];
        }
    }

    private static Dictionary<string, object?> ExtractionSnapshot(
        IPlayerChannelsContext player,
        RaidInventory inventory,
        LoadoutDefinitions rules)
    {
        if (player.Member.End is not { Items: { } carried })
        {
            return Snapshot(
                inventory.FrameAssetId,
                0L,
                [],
                EmptySlotIndex,
                EmptySlotIndex,
                EmptySlotIndex,
                [],
                [],
                [],
                [],
                0,
                rules.MaximumWeight(null));
        }

        List<object?> trees = [];
        long? survivingAugment = null;
        int weapon0 = EmptySlotIndex;
        int weapon1 = EmptySlotIndex;
        int armor = EmptySlotIndex;
        List<object?> backpack = [];
        List<object?> belt = [];
        List<object?> safePockets = [];
        double weight = 0;

        foreach (CarriedItem entry in carried)
        {
            if (entry.Place == CarriedPlaces.Augment)
            {
                survivingAugment = entry.Item.GameAssetId;
                continue;
            }

            InventoryItem?[]? mods = entry.Mods.Count > 0 ? [.. entry.Mods.Select(InventoryItem? (mod) => mod.Item)] : null;
            int index = trees.Count;
            trees.Add(BuildTree(entry.Item, mods, rules, ref weight));

            switch (entry.Place)
            {
                case CarriedPlaces.MainWeapon:
                    weapon0 = index;
                    break;
                case CarriedPlaces.SecondaryWeapon:
                    weapon1 = index;
                    break;
                case CarriedPlaces.Shield:
                    armor = index;
                    break;
                case CarriedPlaces.Backpack:
                    backpack.Add(index);
                    break;
                case CarriedPlaces.QuickUse:
                    belt.Add(index);
                    break;
                case CarriedPlaces.SafePockets:
                    safePockets.Add(index);
                    break;
            }
        }

        return Snapshot(
            inventory.FrameAssetId,
            survivingAugment ?? 0L,
            [.. trees],
            weapon0,
            weapon1,
            armor,
            [.. backpack],
            [.. belt],
            [],
            [.. safePockets],
            weight,
            rules.MaximumWeight(survivingAugment));
    }

    private static Dictionary<string, object?> DefeatSnapshot(
        IPlayerChannelsContext player,
        RaidInventory inventory,
        LoadoutDefinitions rules,
        PlayerDownedDefinition death,
        ItemCatalog catalog)
    {
        // Respect player-downed.json rules: the augment breaks on death and is transformed by deathBrokenItemTransforms
        // (e.g. Inventory.ItemType.Augment -> DA_Item_Salvage_RuinedAugment), so it is no longer equipped.
        long? survivingAugment = null;
        if (inventory.AugmentAssetId is { } augmentId)
        {
            ushort usableIndex = checked((ushort)rules.UsableIndex(augmentId));
            ContainerItem brokenAugment = new(usableIndex, Guid.Empty, 1, 0);
            IReadOnlyList<ContainerItem> afterDeath = RaidInventory.DeathTransform(brokenAugment, death, catalog);
            if (afterDeath.Count == 1 && afterDeath[0].AssetIndex == usableIndex)
            {
                survivingAugment = augmentId;
            }
        }

        bool keepSafePocket = player.Raid.GameData.PlayerDowned.KeepSafePocketOnDeath || player.Member.Left;
        if (!keepSafePocket || player.Member.End is not { Items: { } carried })
        {
            return Snapshot(
                inventory.FrameAssetId,
                survivingAugment ?? 0L,
                [],
                EmptySlotIndex,
                EmptySlotIndex,
                EmptySlotIndex,
                [],
                [],
                [],
                [],
                0,
                rules.MaximumWeight(survivingAugment));
        }

        List<object?> trees = [];
        List<object?> safePocketIndices = [];
        double weight = 0;

        foreach (CarriedItem entry in carried)
        {
            if (entry.Place != CarriedPlaces.SafePockets)
            {
                continue;
            }

            // Never include items marked destroyed with their owner in player-downed.json.
            ushort usableIndex = checked((ushort)rules.UsableIndex(entry.Item.GameAssetId));
            if (usableIndex < catalog.All.Length
                && death.ItemsDestroyedWithOwner.Contains(catalog.All[usableIndex].TechnicalName, StringComparer.Ordinal))
            {
                continue;
            }

            InventoryItem?[]? mods = entry.Mods.Count > 0 ? [.. entry.Mods.Select(InventoryItem? (mod) => mod.Item)] : null;
            safePocketIndices.Add(trees.Count);
            trees.Add(BuildTree(entry.Item, mods, rules, ref weight));
        }

        return Snapshot(
            inventory.FrameAssetId,
            survivingAugment ?? 0L,
            [.. trees],
            EmptySlotIndex,
            EmptySlotIndex,
            EmptySlotIndex,
            [],
            [],
            [],
            [.. safePocketIndices],
            weight,
            rules.MaximumWeight(survivingAugment));
    }

    private static Dictionary<string, object?> BuildTree(InventoryItem root, IReadOnlyList<InventoryItem?>? mods, LoadoutDefinitions rules, ref double weight)
    {
        // Reserve slot 0 for the root item so mod indices are 1..N.
        List<object?> items = [null];
        List<object?> slots = [];

        if (mods is not null)
        {
            foreach (InventoryItem? mod in mods)
            {
                if (mod is null)
                {
                    continue;
                }

                int modIndex = items.Count;
                Guid modGuid = ParseGuid(mod.InstanceId);
                items.Add(ItemData(mod, modGuid, []));
                slots.Add(new Dictionary<string, object?>
                {
                    ["SlotAsset"] = 0UL,
                    ["InstanceId"] = GuidStruct(modGuid),
                    ["ItemIndex"] = modIndex,
                });
                weight += rules.ItemWeight(mod.GameAssetId) * mod.Amount;
            }
        }

        Guid rootGuid = ParseGuid(root.InstanceId);
        items[0] = ItemData(root, rootGuid, [.. slots]);
        weight += rules.ItemWeight(root.GameAssetId) * root.Amount;

        object?[] itemArray = [.. items];
        return new Dictionary<string, object?>
        {
            ["Items"] = itemArray,
        };
    }

    private static Dictionary<string, object?> ItemData(InventoryItem item, Guid instanceId, object?[] slots) => new()
    {
        ["ItemDataAssetBase"] = 0UL,
        ["ItemAssetId"] = item.GameAssetId,
        ["ItemInstanceId"] = GuidStruct(instanceId),
        ["Amount"] = item.Amount,
        ["Durability"] = item.Durability,
        ["Slots"] = slots,
    };

    private static Dictionary<string, object?> Snapshot(
        long frameAssetId,
        long augmentAssetId,
        object?[] items,
        int weapon0Index,
        int weapon1Index,
        int armorIndex,
        object?[] backpackIndices,
        object?[] beltIndices,
        object?[] auxiliaryIndices,
        object?[] safePocketIndices,
        double loadoutWeight,
        double maxLoadoutWeight) => new()
        {
            ["LoadoutFrameItemAssetId"] = frameAssetId,
            ["AugmentItemAssetId"] = augmentAssetId,
            ["Items"] = items,
            ["Weapon0Index"] = weapon0Index,
            ["Weapon1Index"] = weapon1Index,
            ["ArmorIndex"] = armorIndex,
            ["BackpackIndices"] = backpackIndices,
            ["BeltIndices"] = beltIndices,
            ["AuxiliaryIndices"] = auxiliaryIndices,
            ["SafePocketIndices"] = safePocketIndices,
            ["LoadoutWeight"] = loadoutWeight,
            ["MaxLoadoutWeight"] = maxLoadoutWeight,
        };

    private static Guid ParseGuid(string id) => Guid.TryParse(id, out Guid guid) ? guid : Guid.Empty;

    private static Dictionary<string, object?> GuidStruct(Guid guid)
    {
        Span<byte> bytes = stackalloc byte[16];
        guid.TryWriteBytes(bytes);
        return new Dictionary<string, object?>
        {
            ["A"] = BitConverter.ToInt32(bytes[..4]),
            ["B"] = BitConverter.ToInt32(bytes.Slice(4, 4)),
            ["C"] = BitConverter.ToInt32(bytes.Slice(8, 4)),
            ["D"] = BitConverter.ToInt32(bytes.Slice(12, 4)),
        };
    }
}
