using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ares.Host.Services.Inventory;

/// <summary>An item entry in <c>content/free-loadout.json</c>.</summary>
public sealed record FreeLoadoutItem(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("quantity")] long Quantity = 1);

/// <summary>A weighted item option inside an extended free-loadout quick-use pool.</summary>
// ReSharper disable once ClassNeverInstantiated.Global -- deserialized from content/free-loadout.json
public sealed record FreeLoadoutItemOption(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("weight")] int Weight = 1);

/// <summary>A configurable quick-use roll pool for extended free loadout.</summary>
// ReSharper disable once ClassNeverInstantiated.Global -- deserialized from content/free-loadout.json
public sealed record FreeLoadoutQuickUsePool(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("minQuantity")] int MinQuantity,
    [property: JsonPropertyName("maxQuantity")] int MaxQuantity,
    [property: JsonPropertyName("items")] IReadOnlyList<FreeLoadoutItemOption> Items,
    [property: JsonPropertyName("chance")] int Chance = 1,
    [property: JsonPropertyName("outOf")] int OutOf = 1);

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

/// <summary>A weapon choice for extended free loadout with explicit tier and ammo stack range.</summary>
// ReSharper disable once ClassNeverInstantiated.Global -- deserialized from content/free-loadout.json
public sealed record FreeLoadoutExtendedWeapon(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("tier")] int Tier,
    [property: JsonPropertyName("ammoItem")] string AmmoItem,
    [property: JsonPropertyName("ammoQuantity")] long AmmoQuantity,
    [property: JsonPropertyName("minAmmoStacks")] int MinAmmoStacks = 1,
    [property: JsonPropertyName("maxAmmoStacks")] int MaxAmmoStacks = 3,
    [property: JsonPropertyName("weight")] int Weight = 1);

/// <summary>Extended free loadout pools loaded from <c>content/free-loadout.json</c>.</summary>
// ReSharper disable once ClassNeverInstantiated.Global -- deserialized from content/free-loadout.json
public sealed record FreeLoadoutExtendedConfig(
    [property: JsonPropertyName("quickUsePools")] IReadOnlyList<FreeLoadoutQuickUsePool> QuickUsePools,
    [property: JsonPropertyName("weapons")] IReadOnlyList<FreeLoadoutExtendedWeapon> Weapons);

/// <summary>Resolved weapon and ammo selection rolled from <see cref="FreeLoadoutConfig"/>.</summary>
public sealed record RolledFreeWeapon(string WeaponItem, string AmmoItem, long AmmoQuantity, int AmmoStacks = 1, int Tier = 1);

/// <summary>Configurable starter kit definition loaded from <c>content/free-loadout.json</c>.</summary>
public sealed record FreeLoadoutConfig(
    [property: JsonPropertyName("augment")] string Augment,
    [property: JsonPropertyName("shield")] string Shield,
    [property: JsonPropertyName("quickUse")] IReadOnlyList<FreeLoadoutItem> QuickUse,
    [property: JsonPropertyName("weapons")] IReadOnlyList<FreeLoadoutWeapon> Weapons,
    [property: JsonPropertyName("extended")] FreeLoadoutExtendedConfig? Extended = null)
{
    /// <summary>File name inside the content directory.</summary>
    public const string FileName = "free-loadout.json";

    /// <summary>Environment variable toggling extended free loadout mode (defaults to off / standard free loadout).</summary>
    public const string ExtendedEnvVar = "ARES_EXTENDED_FREE_LOADOUT";

    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    /// <summary>Returns true when <see cref="ExtendedEnvVar"/> enables extended free loadout mode.</summary>
    public static bool IsExtendedEnabled() => ParseToggle(Environment.GetEnvironmentVariable(ExtendedEnvVar));

    /// <summary>Parses a boolean toggle value matching the <c>ARES_WEAPON_WEAR=0</c> / <c>1</c> pattern.</summary>
    public static bool ParseToggle(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string trimmed = value.Trim();
        return trimmed is "1"
            || trimmed.Equals("true", StringComparison.OrdinalIgnoreCase)
            || trimmed.Equals("yes", StringComparison.OrdinalIgnoreCase)
            || trimmed.Equals("on", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Default free loadout configuration matching <c>content/free-loadout.json</c>.</summary>
    public static FreeLoadoutConfig Default { get; } = new(
        "DA_Item_Augment_Looting_FreeLoadout",
        "DA_Item_Armor_LightBody",
        [
            new FreeLoadoutItem("DA_Item_HealingHoT_Small", 2),
            new FreeLoadoutItem("DA_Item_Consumable_ShieldOverTimePack"),
        ],
        [
            new FreeLoadoutWeapon("DA_Item_AssaultRifle_Pneumatic_01", "DA_Item_LightAmmo", 50),
            new FreeLoadoutWeapon(
                "DA_Item_SMG_LowTier_01",
                "DA_Item_LightAmmo",
                50,
                RareReplacements: [new FreeLoadoutWeaponReplacement("DA_Item_SMG_01", "DA_Item_LightAmmo", 50)]),
            new FreeLoadoutWeapon(
                "DA_Item_AssaultRifle_LowTier_01",
                "DA_Item_MediumAmmo",
                40,
                RareReplacements: [new FreeLoadoutWeaponReplacement("DA_Item_AssaultRifle_Bullpup_01", "DA_Item_MediumAmmo", 40)]),
        ]);

    /// <summary>Loads and validates <c>free-loadout.json</c> from <paramref name="contentDirectory"/>, or falls back to <see cref="Default"/> if absent.</summary>
    public static FreeLoadoutConfig LoadOrDefault(string? contentDirectory)
    {
        if (string.IsNullOrWhiteSpace(contentDirectory))
        {
            return Default;
        }

        string path = Path.Combine(contentDirectory, FileName);
        if (!File.Exists(path))
        {
            return Default;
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

        if (Extended is not null)
        {
            ValidateExtended(Extended);
        }
    }

    private static void ValidateExtended(FreeLoadoutExtendedConfig extended)
    {
        if (extended.Weapons.Count == 0 || extended.Weapons.Any(w =>
                string.IsNullOrWhiteSpace(w.Item) || string.IsNullOrWhiteSpace(w.AmmoItem)
                || w.Tier is < 1 or > 5 || w.Weight <= 0 || w.AmmoQuantity <= 0
                || w.MinAmmoStacks <= 0 || w.MaxAmmoStacks < w.MinAmmoStacks))
        {
            throw new InvalidDataException($"{FileName}: extended.weapons must contain valid tier 1-5 entries with positive weights, quantities, and stack ranges.");
        }

        if (extended.QuickUsePools.FirstOrDefault(pool =>
                pool.Items.Count == 0 || pool.MinQuantity <= 0 || pool.MaxQuantity < pool.MinQuantity
                || pool.Chance < 0 || pool.OutOf <= 0 || pool.Chance > pool.OutOf
                || pool.Items.Any(i => string.IsNullOrWhiteSpace(i.Item) || i.Weight <= 0)) is { } invalidPool)
        {
            throw new InvalidDataException($"{FileName}: extended.quickUsePools '{invalidPool.Name}' has invalid items, chance, or quantity range.");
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
    public PlayerLoadoutState BuildLoadoutState(DateTimeOffset now, Func<int, int>? nextInt = null, bool? extended = null)
    {
        Validate();
        bool useExtended = extended ?? IsExtendedEnabled();
        return useExtended && Extended is not null
            ? BuildExtendedLoadoutState(now, Extended, nextInt ?? Random.Shared.Next)
            : BuildStandardLoadoutState(now, nextInt);
    }

    private PlayerLoadoutState BuildStandardLoadoutState(DateTimeOffset now, Func<int, int>? nextInt)
    {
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

    private PlayerLoadoutState BuildExtendedLoadoutState(DateTimeOffset now, FreeLoadoutExtendedConfig extended, Func<int, int> rng)
    {
        long updatedAt = now.ToUnixTimeMilliseconds();
        const string ETag = "ares-free-loadout-extended";

        FreeLoadoutExtendedWeapon weapon = PickWeighted(extended.Weapons, w => w.Weight, rng);
        int stacks = weapon.MinAmmoStacks + rng(weapon.MaxAmmoStacks - weapon.MinAmmoStacks + 1);
        OwnedItem[] backpack = [.. Enumerable.Range(0, stacks).Select(slot => CreateItem(weapon.AmmoItem, weapon.AmmoQuantity, slot))];

        List<OwnedItem> quickUse = [];
        int quickSlot = 0;
        foreach (FreeLoadoutQuickUsePool pool in extended.QuickUsePools)
        {
            if (pool.Chance < pool.OutOf && rng(pool.OutOf) >= pool.Chance)
            {
                continue;
            }

            FreeLoadoutItemOption chosen = PickWeighted(pool.Items, i => i.Weight, rng);
            int quantity = pool.MinQuantity + rng(pool.MaxQuantity - pool.MinQuantity + 1);
            quickUse.Add(CreateItem(chosen.Item, quantity, quickSlot++));
        }

        return new PlayerLoadoutState(
            Augment: CreateItem(Augment, 1),
            Shield: CreateItem(Shield, 1),
            MainWeapon: CreateItem(weapon.Item, 1),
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
