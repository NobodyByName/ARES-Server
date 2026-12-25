using System.Text.Json.Serialization;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Game.Content;

/// <summary>An item entry in <c>free-loadout.json</c>.</summary>
public sealed record FreeLoadoutItem(string Item, long Quantity);

/// <summary>
/// A weighted rare replacement for a starter weapon in <c>free-loadout.json</c>.
/// When rolled against <see cref="OutOf"/>, a roll below the cumulative <see cref="Weight"/> replaces the base weapon.
/// </summary>
public sealed record FreeLoadoutWeaponReplacement(string Item, string AmmoItem, long AmmoQuantity, int Weight, int OutOf);

/// <summary>A starter weapon choice in <c>free-loadout.json</c>, with its matching ammo and optional rare replacements.</summary>
public sealed record FreeLoadoutWeapon(
    string Item,
    string AmmoItem,
    long AmmoQuantity,
    int Weight,
    IReadOnlyList<FreeLoadoutWeaponReplacement> RareReplacements);

/// <summary>Resolved weapon and ammo selection rolled from <see cref="FreeLoadoutRules"/>.</summary>
public sealed record RolledFreeWeapon(string WeaponItem, string AmmoItem, long AmmoQuantity);

/// <summary>Starter kit rules loaded from <c>free-loadout.json</c>.</summary>
public sealed record FreeLoadoutRules(
    string Augment,
    string Shield,
    IReadOnlyList<FreeLoadoutItem> QuickUse,
    IReadOnlyList<FreeLoadoutWeapon> Weapons)
{
    /// <summary>Rolls a starter weapon and its matching ammo using <paramref name="nextInt"/> (defaults to <see cref="Random.Shared"/>).</summary>
    public RolledFreeWeapon RollWeapon(Func<int, int>? nextInt = null)
    {
        Func<int, int> rng = nextInt ?? Random.Shared.Next;
        FreeLoadoutWeapon selected = PickWeighted(Weapons, w => w.Weight, rng);
        if (selected.RareReplacements.Count == 0)
        {
            return new RolledFreeWeapon(selected.Item, selected.AmmoItem, selected.AmmoQuantity);
        }

        int outOf = selected.RareReplacements[0].OutOf;
        int rareRoll = rng(outOf);
        int rareCursor = 0;
        foreach (FreeLoadoutWeaponReplacement replacement in selected.RareReplacements)
        {
            rareCursor += replacement.Weight;
            if (rareRoll < rareCursor)
            {
                return new RolledFreeWeapon(replacement.Item, replacement.AmmoItem, replacement.AmmoQuantity);
            }
        }

        return new RolledFreeWeapon(selected.Item, selected.AmmoItem, selected.AmmoQuantity);
    }

    private static T PickWeighted<T>(IReadOnlyList<T> items, Func<T, int> weight, Func<int, int> rng)
    {
        int totalWeight = items.Sum(weight);
        int roll = rng(totalWeight);
        int cursor = 0;
        foreach (T item in items)
        {
            cursor += weight(item);
            if (roll < cursor)
            {
                return item;
            }
        }

        return items[^1];
    }
}

/// <summary><c>free-loadout.json</c> (see <see cref="FreeLoadoutRules"/>).</summary>
internal sealed record FreeLoadoutDocument(
    [property: JsonPropertyName("augment")] string Augment,
    [property: JsonPropertyName("shield")] string Shield,
    [property: JsonPropertyName("quickUse")] IReadOnlyList<FreeLoadoutItemDocument> QuickUse,
    [property: JsonPropertyName("weapons")] IReadOnlyList<FreeLoadoutWeaponDocument> Weapons);

internal sealed record FreeLoadoutItemDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("quantity")] long Quantity = 1);

internal sealed record FreeLoadoutWeaponReplacementDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("weight")] int Weight = 1,
    [property: JsonPropertyName("outOf")] int OutOf = 10);

internal sealed record FreeLoadoutWeaponDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("weight")] int Weight = 1,
    [property: JsonPropertyName("rareReplacements")] IReadOnlyList<FreeLoadoutWeaponReplacementDocument>? RareReplacements = null);

/// <summary>Turns <c>free-loadout.json</c> into validated starter kit rules.</summary>
internal static class FreeLoadoutContent
{
    public static FreeLoadoutRules Rules(FreeLoadoutDocument document, Func<string, AresContentException> invalid)
    {
        if (string.IsNullOrWhiteSpace(document.Augment))
        {
            throw invalid("augment must be set");
        }

        if (string.IsNullOrWhiteSpace(document.Shield))
        {
            throw invalid("shield must be set");
        }

        if (document.QuickUse is null || document.QuickUse.Any(item => item is null || string.IsNullOrWhiteSpace(item.Item) || item.Quantity <= 0))
        {
            throw invalid("quickUse entries must have valid item names and positive quantities");
        }

        if (document.Weapons is not { Count: > 0 } weapons
            || weapons.Any(w => w is null || string.IsNullOrWhiteSpace(w.Item) || string.IsNullOrWhiteSpace(w.AmmoItem) || w.Weight <= 0 || w.AmmoQuantity <= 0))
        {
            throw invalid("weapons must contain valid entries with positive weight and ammo quantity");
        }

        List<FreeLoadoutWeapon> parsedWeapons = new(weapons.Count);
        foreach (FreeLoadoutWeaponDocument weapon in weapons)
        {
            IReadOnlyList<FreeLoadoutWeaponReplacementDocument> rawReplacements = weapon.RareReplacements ?? [];
            if (rawReplacements.Any(r => r is null || string.IsNullOrWhiteSpace(r.Item) || string.IsNullOrWhiteSpace(r.AmmoItem) || r.Weight <= 0 || r.OutOf <= 0 || r.AmmoQuantity <= 0))
            {
                throw invalid($"rareReplacements for {weapon.Item} must have valid item names and positive weight, outOf, and ammoQuantity");
            }

            if (rawReplacements.Count > 0)
            {
                int outOf = rawReplacements[0].OutOf;
                if (rawReplacements.Any(r => r.OutOf != outOf) || rawReplacements.Sum(r => (long)r.Weight) > outOf)
                {
                    throw invalid($"rareReplacements for {weapon.Item} must share the same outOf and have total weight <= outOf");
                }
            }

            parsedWeapons.Add(new FreeLoadoutWeapon(
                weapon.Item,
                weapon.AmmoItem,
                weapon.AmmoQuantity,
                weapon.Weight,
                [.. rawReplacements.Select(r => new FreeLoadoutWeaponReplacement(r.Item, r.AmmoItem, r.AmmoQuantity, r.Weight, r.OutOf))]));
        }

        return new FreeLoadoutRules(
            document.Augment,
            document.Shield,
            [.. document.QuickUse.Select(item => new FreeLoadoutItem(item.Item, item.Quantity))],
            parsedWeapons);
    }

    public static void Check(FreeLoadoutRules rules, GameDataSet data, LoadoutDefinitions items, Func<string, AresContentException> invalid)
    {
        CheckItem(rules.Augment, "augment");
        CheckItem(rules.Shield, "shield");
        foreach (FreeLoadoutItem item in rules.QuickUse)
        {
            CheckItem(item.Item, "quickUse");
        }

        foreach (FreeLoadoutWeapon weapon in rules.Weapons)
        {
            CheckItem(weapon.Item, "weapons");
            CheckItem(weapon.AmmoItem, "weapons ammoItem");
            foreach (FreeLoadoutWeaponReplacement replacement in weapon.RareReplacements)
            {
                CheckItem(replacement.Item, "rareReplacements");
                CheckItem(replacement.AmmoItem, "rareReplacements ammoItem");
            }
        }

        void CheckItem(string technicalName, string field)
        {
            if (!data.Items.ByTechnicalName.TryGetValue(technicalName, out ItemDefinition? gameItem) || !items.ByAsset.ContainsKey(gameItem.AssetId))
            {
                throw invalid($"{field} names {technicalName}, which is not an item players can own");
            }
        }
    }
}
