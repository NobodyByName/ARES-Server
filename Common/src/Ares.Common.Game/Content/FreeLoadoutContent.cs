using System.Text.Json.Serialization;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Game.Content;

/// <summary>A stack of items in one slot of a free loadout.</summary>
public sealed record FreeLoadoutItem(string Item, long Quantity);

/// <summary>One free loadout a raider can get.</summary>
/// <param name="Weapon">The technical name of the weapon.</param>
/// <param name="Backpack">The backpack's stacks, one per slot.</param>
/// <param name="QuickUse">The quick use slots' stacks, one per slot.</param>
/// <param name="Weight">How likely the kit is, against the weights of the others.</param>
public sealed record FreeLoadoutKit(string Weapon, IReadOnlyList<FreeLoadoutItem> Backpack, IReadOnlyList<FreeLoadoutItem> QuickUse, int Weight);

/// <summary>A weighted item option inside an extended free-loadout quick-use pool.</summary>
public sealed record FreeLoadoutItemOption(string Item, int Weight = 1);

/// <summary>A configurable quick-use roll pool for extended free loadout.</summary>
public sealed record FreeLoadoutQuickUsePool(
    string Name,
    int MinQuantity,
    int MaxQuantity,
    IReadOnlyList<FreeLoadoutItemOption> Items,
    int Chance = 1,
    int OutOf = 1);

/// <summary>A weapon choice for extended free loadout with ammo stack range.</summary>
public sealed record FreeLoadoutExtendedWeapon(
    string Item,
    string AmmoItem,
    long AmmoQuantity,
    int MinAmmoStacks = 1,
    int MaxAmmoStacks = 3,
    int Weight = 1);

/// <summary>Extended free loadout pools from the optional <c>extended</c> section of <c>free-loadout.json</c>.</summary>
public sealed record FreeLoadoutExtendedRules(
    IReadOnlyList<FreeLoadoutQuickUsePool> QuickUsePools,
    IReadOnlyList<FreeLoadoutExtendedWeapon> Weapons,
    bool Enabled = false);

/// <summary>What a free loadout holds, from <c>free-loadout.json</c>: the augment and the shield of every kit, and the kits.</summary>
public sealed record FreeLoadoutRules(
    string Augment,
    string Shield,
    IReadOnlyList<FreeLoadoutKit> Kits,
    FreeLoadoutExtendedRules? Extended = null)
{
    /// <summary>Picks a kit by weight using <paramref name="nextInt"/> (defaults to <see cref="Random.Shared"/>).</summary>
    public FreeLoadoutKit RollKit(Func<int, int>? nextInt = null)
    {
        int roll = (nextInt ?? Random.Shared.Next)(Kits.Sum(kit => kit.Weight));
        foreach (FreeLoadoutKit kit in Kits)
        {
            roll -= kit.Weight;
            if (roll < 0)
            {
                return kit;
            }
        }

        return Kits[^1];
    }
}

/// <summary><c>free-loadout.json</c> (see <see cref="FreeLoadoutRules"/>).</summary>
internal sealed record FreeLoadoutDocument(
    [property: JsonPropertyName("augment")] string Augment,
    [property: JsonPropertyName("shield")] string Shield,
    [property: JsonPropertyName("kits")] IReadOnlyList<FreeLoadoutKitDocument> Kits,
    [property: JsonPropertyName("extended")] FreeLoadoutExtendedDocument? Extended = null);

internal sealed record FreeLoadoutExtendedDocument(
    [property: JsonPropertyName("quickUsePools")] IReadOnlyList<FreeLoadoutQuickUsePoolDocument> QuickUsePools,
    [property: JsonPropertyName("weapons")] IReadOnlyList<FreeLoadoutExtendedWeaponDocument> Weapons,
    [property: JsonPropertyName("enabled")] bool Enabled = false);

internal sealed record FreeLoadoutQuickUsePoolDocument(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("minQuantity")] int MinQuantity,
    [property: JsonPropertyName("maxQuantity")] int MaxQuantity,
    [property: JsonPropertyName("items")] IReadOnlyList<FreeLoadoutItemOptionDocument> Items,
    [property: JsonPropertyName("chance")] int Chance = 1,
    [property: JsonPropertyName("outOf")] int OutOf = 1);

internal sealed record FreeLoadoutItemOptionDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("weight")] int Weight = 1);

internal sealed record FreeLoadoutExtendedWeaponDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("minAmmoStacks")] int MinAmmoStacks = 1,
    [property: JsonPropertyName("maxAmmoStacks")] int MaxAmmoStacks = 3,
    [property: JsonPropertyName("weight")] int Weight = 1);

internal sealed record FreeLoadoutKitDocument(
    [property: JsonPropertyName("weapon")] string Weapon,
    [property: JsonPropertyName("backpack")] IReadOnlyList<FreeLoadoutItemDocument> Backpack,
    [property: JsonPropertyName("quickUse")] IReadOnlyList<FreeLoadoutItemDocument> QuickUse,
    [property: JsonPropertyName("weight")] int Weight = 1);

internal sealed record FreeLoadoutItemDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("quantity")] long Quantity = 1);

/// <summary>Turns <c>free-loadout.json</c> into the kits of free loadouts.</summary>
internal static class FreeLoadoutContent
{
    public static FreeLoadoutRules Rules(FreeLoadoutDocument document, Func<string, AresContentException> invalid)
    {
        if (document.Kits.Count == 0 || document.Kits.Any(kit => kit.Weight <= 0))
        {
            throw invalid("kits needs at least one kit, each with a positive weight");
        }

        return new FreeLoadoutRules(document.Augment, document.Shield,
            [.. document.Kits.Select(kit => new FreeLoadoutKit(kit.Weapon, Items(kit.Backpack), Items(kit.QuickUse), kit.Weight))],
            document.Extended is { } extended ? ExtendedRules(extended, invalid) : null);
    }

    private static FreeLoadoutExtendedRules ExtendedRules(FreeLoadoutExtendedDocument document, Func<string, AresContentException> invalid)
    {
        if (document.Weapons.Count == 0 || document.Weapons.Any(w =>
                string.IsNullOrWhiteSpace(w.Item) || string.IsNullOrWhiteSpace(w.AmmoItem)
                || w.Weight <= 0 || w.AmmoQuantity <= 0
                || w.MinAmmoStacks <= 0 || w.MaxAmmoStacks < w.MinAmmoStacks))
        {
            throw invalid("extended.weapons must contain valid entries with positive weights, quantities, and stack ranges");
        }

        if (document.QuickUsePools.FirstOrDefault(pool =>
                pool.Items.Count == 0 || pool.MinQuantity <= 0 || pool.MaxQuantity < pool.MinQuantity
                || pool.Chance < 0 || pool.OutOf <= 0 || pool.Chance > pool.OutOf
                || pool.Items.Any(i => string.IsNullOrWhiteSpace(i.Item) || i.Weight <= 0)) is { } badPool)
        {
            throw invalid($"extended.quickUsePools '{badPool.Name}' has invalid items, chance, or quantity range");
        }

        return new FreeLoadoutExtendedRules(
            [.. document.QuickUsePools.Select(p => new FreeLoadoutQuickUsePool(
                p.Name, p.MinQuantity, p.MaxQuantity,
                [.. p.Items.Select(i => new FreeLoadoutItemOption(i.Item, i.Weight))],
                p.Chance, p.OutOf))],
            [.. document.Weapons.Select(w => new FreeLoadoutExtendedWeapon(
                w.Item, w.AmmoItem, w.AmmoQuantity, w.MinAmmoStacks, w.MaxAmmoStacks, w.Weight))],
            document.Enabled);
    }

    public static void Check(FreeLoadoutRules rules, GameDataSet data, LoadoutDefinitions items, Func<string, AresContentException> invalid)
    {
        CheckItem(new FreeLoadoutItem(rules.Augment, 1), "augment");
        CheckItem(new FreeLoadoutItem(rules.Shield, 1), "shield");
        foreach (FreeLoadoutKit kit in rules.Kits)
        {
            CheckItem(new FreeLoadoutItem(kit.Weapon, 1), "weapon");
            foreach (FreeLoadoutItem item in kit.Backpack)
            {
                CheckItem(item, "backpack");
            }

            foreach (FreeLoadoutItem item in kit.QuickUse)
            {
                CheckItem(item, "quickUse");
            }
        }

        if (rules.Extended is not { } extended)
        {
            return;
        }

        foreach (FreeLoadoutExtendedWeapon weapon in extended.Weapons)
        {
            CheckItem(new FreeLoadoutItem(weapon.Item, 1), "extended.weapons.item");
            CheckItem(new FreeLoadoutItem(weapon.AmmoItem, weapon.AmmoQuantity), "extended.weapons.ammoItem");
        }

        foreach (FreeLoadoutQuickUsePool pool in extended.QuickUsePools)
        {
            foreach (FreeLoadoutItemOption option in pool.Items)
            {
                CheckItem(new FreeLoadoutItem(option.Item, pool.MaxQuantity), $"extended.quickUsePools.{pool.Name}");
            }
        }

        return;

        void CheckItem(FreeLoadoutItem item, string field)
        {
            if (!data.Items.ByTechnicalName.TryGetValue(item.Item, out ItemDefinition? gameItem)
                || !items.ByAsset.TryGetValue(gameItem.AssetId, out ItemDescription? description))
            {
                throw invalid($"{field} names {item.Item}, which is not an item players can own");
            }

            long most = description.Stackable ? description.MaxAmount : 1;
            if (item.Quantity <= 0 || item.Quantity > most)
            {
                throw invalid($"{field} has {item.Quantity} {item.Item} in one slot, which holds 1 to {most}");
            }
        }
    }

    private static IReadOnlyList<FreeLoadoutItem> Items(IReadOnlyList<FreeLoadoutItemDocument> items) =>
        [.. items.Select(item => new FreeLoadoutItem(item.Item, item.Quantity))];
}
