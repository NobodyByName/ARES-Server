using System.Collections.Immutable;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>The menu item tables (see <c>GameTables.Menu…</c>).</summary>
internal sealed record MenuItemTables(
    ImmutableArray<MenuItem> Augments,
    ImmutableArray<MenuItem> Currency,
    ImmutableArray<MenuItem> Gadgets,
    ImmutableArray<MenuItem> Salvage,
    ImmutableArray<MenuItem> Shields,
    ImmutableArray<MenuItem> Weapons);

/// <summary>
/// Builds the menu definitions ARES gives the items its menus support today, from the install. The item sets are
/// ARES's choice; the definitions follow the shape of the backend's: an item is a <c>GameItem</c>
/// (<c>Generator</c> for outpost stations) with its menu asset id, base asset id, stack size, uniqueness and data asset
/// tags without the <c>Inventory.*</c> ones, quality 0, and child slots only for a weapon's mod slots; each higher
/// quality level of a weapon is a game item of its own, named after its quality redirector, with its quality level and
/// the quality-0 asset id as base asset id; an inventory structure is an <c>InventoryStructure</c> of one, without base
/// asset id, with the child slots of <see cref="InventoryStructures.SlotsOf"/>.
/// </summary>
internal static class MenuItems
{
    private const string GameItemType = "GameItem";
    private const string GeneratorType = "Generator";
    private const string StructureType = "InventoryStructure";
    private const string InventoryTagPrefix = "Inventory.";

    /// <summary>The structure that holds a raider's augment.</summary>
    private const string AugmentSlot = "DA_Inventory_ContainerSlot_Augment";

    /// <summary>The loadout frame of a raider without augment.</summary>
    private const string StandardFrame = "DA_Inventory_LF_Standard";

    /// <summary>The tier-1 augments; their frames' structures and the augment slot come with them.</summary>
    private static readonly string[] s_augments = ["DA_Item_Augment_Combat_T1", "DA_Item_Augment_Looting_T1", "DA_Item_Augment_Utility_T1"];

    private static readonly string[] s_currency = ["DA_Item_GrindCurrency"];
    private static readonly string[] s_gadgets = ["DA_Item_SnapHook"];
    private static readonly string[] s_shields = ["DA_Item_Armor_HeavyBody", "DA_Item_Armor_LightBody", "DA_Item_Armor_MediumBody"];

    /// <summary>The ammunition of the weapons table; every weapon of the catalogue joins it with its quality levels and mod slots.</summary>
    private static readonly string[] s_ammunition = ["DA_Item_HeavyAmmo"];

    private static readonly string[] s_salvage =
    [
        "Battery", "Canister", "Chemicals", "DuctTape", "ElectricalComponents", "ExplosiveMixture", "Fabric", "GunParts", "Magnet",
        "Mat_ARC_Metal", "MechanicalComponents", "Oil", "Planks", "Plastic", "Rubber", "ScrapMetal", "Seeds", "SheetMetal", "SteelSpring",
        "Wires", "WovenCloth",
    ];

    /// <summary>Builds the tables.</summary>
    /// <param name="items">The usable-item catalogue.</param>
    /// <param name="structures">The inventory structures.</param>
    /// <param name="modSlots">The asset ids of the mod slots a weapon class names, in slot order.</param>
    /// <exception cref="InvalidDataException">An item of the sets is not in the catalogue, or a structure does not decode.</exception>
    public static MenuItemTables Build(IReadOnlyList<ItemAsset> items, InventoryStructures structures, Func<ItemClass, IReadOnlyList<long>> modSlots)
    {
        Dictionary<string, ItemAsset> byName = items.ToDictionary(item => item.Row.TechnicalName, StringComparer.Ordinal);
        ItemAsset[] weapons =
        [
            .. items.Where(item => item.Row.Category is ItemCategory.Launcher or ItemCategory.Rifle).Concat(s_ammunition.Select(Item))
                .OrderBy(item => item.Row.UsableIndex),
        ];
        ImmutableArray<MenuItem> weaponRows =
        [
            .. weapons.Select(item => GameItem(item, modSlots)),
            .. weapons.SelectMany(item => QualityItems(item, modSlots)),
            .. weapons.Where(item => item.Row.HasChildSlots)
                .SelectMany(item => modSlots(item.Class))
                .Distinct()
                .Select(id => structures.PackagesOf(InventoryStructures.ModSlotClass).Select(structures.Get).Single(slot => slot.AssetId == id))
                .Select(slot => Structure(slot, structures)),
        ];
        return new MenuItemTables(
            Augments(s_augments.Select(Item), structures, modSlots),
            Items(s_currency),
            Items(s_gadgets),
            Items(s_salvage.Select(name => "DA_Item_Salvage_" + name)),
            Items(s_shields),
            weaponRows);

        ItemAsset Item(string name) => byName.TryGetValue(name, out ItemAsset? item) ? item : throw new InvalidDataException($"The usable-item catalogue has no {name}");
        ImmutableArray<MenuItem> Items(IEnumerable<string> names) => [.. names.Select(Item).OrderBy(item => item.Row.UsableIndex).Select(item => GameItem(item, modSlots))];
    }

    /// <summary>
    /// The augments, the structures of their frames (container slots, containers, content slots) and the augment slot's,
    /// by asset id; the structures of the standard frame's tree are left out (the loadout definitions hold them).
    /// </summary>
    private static ImmutableArray<MenuItem> Augments(IEnumerable<ItemAsset> augments, InventoryStructures structures, Func<ItemClass, IReadOnlyList<long>> modSlots)
    {
        HashSet<long> standard = [];
        Queue<InventoryStructure> pending = new([structures.Named(StandardFrame)]);
        while (pending.TryDequeue(out InventoryStructure? structure))
        {
            if (!standard.Add(structure.AssetId))
            {
                continue;
            }

            foreach (InventoryStructure child in structures.Children(structure))
            {
                pending.Enqueue(child);
            }
        }

        SortedDictionary<long, MenuItem> rows = [];
        foreach (ItemAsset augment in augments)
        {
            rows[augment.Row.AssetId] = GameItem(augment, modSlots);
            pending.Enqueue(structures.Referenced(augment.Package, augment.Values, "LoadoutFrameDataAsset"));
        }

        pending.Enqueue(structures.Named(AugmentSlot));
        while (pending.TryDequeue(out InventoryStructure? structure))
        {
            if (standard.Contains(structure.AssetId) || !rows.TryAdd(structure.AssetId, Structure(structure, structures)))
            {
                continue;
            }

            foreach (InventoryStructure child in structures.Children(structure))
            {
                pending.Enqueue(child);
            }
        }

        return [.. rows.Values];
    }

    private static MenuItem GameItem(ItemAsset item, Func<ItemClass, IReadOnlyList<long>> modSlots)
    {
        ItemDefinition row = item.Row;
        ItemSlotConfiguration slots = row.HasChildSlots ? new StructuralItemSlots(modSlots(item.Class)) : new NoItemSlots();
        return new MenuItem(row.TechnicalName, new ItemDescription(
            row.AssetId, row.Category == ItemCategory.Generator ? GeneratorType : GameItemType, row.MaxStack, row.MaxStack > 1, row.Unique, MenuTags(row.Tags), [])
        {
            BaseGameAssetId = row.BaseAssetId,
            QualityLevel = 0,
            SlotConfig = slots,
        });
    }

    /// <summary>The game items of a weapon's quality levels above 0.</summary>
    private static IEnumerable<MenuItem> QualityItems(ItemAsset item, Func<ItemClass, IReadOnlyList<long>> modSlots)
    {
        MenuItem first = GameItem(item, modSlots);
        for (int level = 1; level < item.Row.QualityAssetIds.Count; level++)
        {
            yield return new MenuItem(item.QualityNames[level], first.Description with
            {
                GameAssetId = item.Row.QualityAssetIds[level],
                BaseGameAssetId = item.Row.AssetId,
                QualityLevel = level,
            });
        }
    }

    private static MenuItem Structure(InventoryStructure structure, InventoryStructures structures)
    {
        string[] tags = MenuTags(structure.Values.Get<string[]>("Tags", []));
        return new MenuItem(structure.Asset.AssetName, new ItemDescription(structure.AssetId, StructureType, 1, false, tags.Contains(ItemDataRules.UniqueTag), tags, [])
        {
            BaseGameAssetId = 0,
            QualityLevel = 0,
            SlotConfig = structures.SlotsOf(structure),
        });
    }

    private static string[] MenuTags(IEnumerable<string> tags) => [.. tags.Where(tag => !tag.StartsWith(InventoryTagPrefix, StringComparison.Ordinal))];
}
