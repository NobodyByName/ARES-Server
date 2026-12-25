using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ares.Host.Services.Inventory;

/// <summary>An item entry in <c>content/free-loadout.json</c>.</summary>
public sealed record FreeLoadoutItem(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("quantity")] long Quantity = 1);

/// <summary>
/// A weighted rare replacement for a starter weapon in <c>content/free-loadout.json</c>.
/// When rolled against <see cref="OutOf"/>, a roll below the cumulative <see cref="Weight"/> replaces the base weapon.
/// </summary>
public sealed record FreeLoadoutWeaponReplacement(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("weight")] int Weight = 1,
    [property: JsonPropertyName("outOf")] int OutOf = 10);

/// <summary>A starter weapon choice in <c>content/free-loadout.json</c>, with its matching ammo and optional rare replacements.</summary>
public sealed record FreeLoadoutWeapon(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("weight")] int Weight = 1,
    [property: JsonPropertyName("rareReplacements")] IReadOnlyList<FreeLoadoutWeaponReplacement>? RareReplacements = null);

/// <summary>Resolved weapon and ammo selection rolled from <see cref="FreeLoadoutConfig"/>.</summary>
public sealed record RolledFreeWeapon(string WeaponItem, string AmmoItem, long AmmoQuantity);

/// <summary>Configurable starter kit definition loaded from <c>content/free-loadout.json</c>.</summary>
public sealed record FreeLoadoutConfig(
    [property: JsonPropertyName("augment")] string Augment,
    [property: JsonPropertyName("shield")] string Shield,
    [property: JsonPropertyName("quickUse")] IReadOnlyList<FreeLoadoutItem> QuickUse,
    [property: JsonPropertyName("weapons")] IReadOnlyList<FreeLoadoutWeapon> Weapons)
{
    /// <summary>File name inside the content directory.</summary>
    public const string FileName = "free-loadout.json";

    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>Loads and validates <c>free-loadout.json</c> from <paramref name="contentDirectory"/>.</summary>
    public static FreeLoadoutConfig Load(string contentDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentDirectory);

        string path = Path.Combine(contentDirectory, FileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Missing required content file: {FileName}", path);
        }

        string json = File.ReadAllText(path);
        FreeLoadoutConfig config = JsonSerializer.Deserialize<FreeLoadoutConfig>(json, s_serializerOptions)
            ?? throw new InvalidDataException($"Invalid {FileName}");
        config.Validate();
        return config;
    }

    /// <summary>Validates weights, quantities, and required entries.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Augment))
        {
            throw new InvalidDataException($"{FileName}: augment must be set.");
        }

        if (string.IsNullOrWhiteSpace(Shield))
        {
            throw new InvalidDataException($"{FileName}: shield must be set.");
        }

        if (Weapons.Count == 0 || Weapons.Any(w => string.IsNullOrWhiteSpace(w.Item) || string.IsNullOrWhiteSpace(w.AmmoItem) || w.Weight <= 0 || w.AmmoQuantity <= 0))
        {
            throw new InvalidDataException($"{FileName}: weapons must contain valid entries with positive weight and ammo quantity.");
        }

        foreach (FreeLoadoutWeapon weapon in Weapons)
        {
            if (weapon.RareReplacements is not { Count: > 0 } replacements)
            {
                continue;
            }

            if (replacements.Any(r => string.IsNullOrWhiteSpace(r.Item) || string.IsNullOrWhiteSpace(r.AmmoItem) || r.Weight <= 0 || r.OutOf <= 0 || r.AmmoQuantity <= 0))
            {
                throw new InvalidDataException($"{FileName}: rare replacement entries must be valid with positive weight, outOf, and ammo quantity.");
            }

            int outOf = replacements[0].OutOf;
            if (replacements.Any(r => r.OutOf != outOf) || replacements.Sum(r => (long)r.Weight) > outOf)
            {
                throw new InvalidDataException($"{FileName}: rare replacements for {weapon.Item} must share the same outOf and have total weight <= outOf.");
            }
        }

        if (QuickUse.Any(item => string.IsNullOrWhiteSpace(item.Item) || item.Quantity <= 0))
        {
            throw new InvalidDataException($"{FileName}: quickUse entries must have valid item names and positive quantities.");
        }
    }

    /// <summary>Rolls a starter weapon and its matching ammo using <paramref name="nextInt"/> (defaults to <see cref="Random.Shared"/>).</summary>
    public RolledFreeWeapon RollWeapon(Func<int, int>? nextInt = null)
    {
        Validate();
        Func<int, int> rng = nextInt ?? Random.Shared.Next;

        FreeLoadoutWeapon selected = PickWeighted(Weapons, w => w.Weight, rng);
        if (selected.RareReplacements is not { Count: > 0 } replacements)
        {
            return new RolledFreeWeapon(selected.Item, selected.AmmoItem, selected.AmmoQuantity);
        }

        int outOf = replacements[0].OutOf;
        int rareRoll = rng(outOf);
        int rareCursor = 0;
        foreach (FreeLoadoutWeaponReplacement replacement in replacements)
        {
            rareCursor += replacement.Weight;
            if (rareRoll < rareCursor)
            {
                return new RolledFreeWeapon(replacement.Item, replacement.AmmoItem, replacement.AmmoQuantity);
            }
        }

        return new RolledFreeWeapon(selected.Item, selected.AmmoItem, selected.AmmoQuantity);
    }

    /// <summary>Builds a fresh, isolated <see cref="PlayerLoadoutState"/> with newly generated instance IDs.</summary>
    public PlayerLoadoutState BuildLoadoutState(DateTimeOffset now, Func<int, int>? nextInt = null)
    {
        Validate();
        long updatedAt = now.ToUnixTimeMilliseconds();
        const string ETag = "ares-free-loadout";

        RolledFreeWeapon rolled = RollWeapon(nextInt);
        OwnedItem[] quickUse = [.. QuickUse.Select((entry, index) => CreateItem(entry.Item, entry.Quantity, index))];
        OwnedItem[] backpack = [CreateItem(rolled.AmmoItem, rolled.AmmoQuantity, 0)];

        return new PlayerLoadoutState(
            Augment: CreateItem(Augment, 1),
            Shield: CreateItem(Shield, 1),
            MainWeapon: CreateItem(rolled.WeaponItem, 1),
            SecondaryWeapon: null,
            Backpack: new PlayerItemContainer(backpack),
            QuickUse: new PlayerItemContainer(quickUse),
            SafePockets: new PlayerItemContainer([]));

        OwnedItem CreateItem(string type, long quantity, int? slot = null) => new(
            Guid.NewGuid().ToString("D"),
            type,
            quantity,
            OwnedItem.FullDurability,
            OwnedItem.FullDurability,
            ETag,
            updatedAt)
        {
            Slot = slot,
        };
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
