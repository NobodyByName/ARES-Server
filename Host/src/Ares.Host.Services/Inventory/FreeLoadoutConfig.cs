using Ares.Common.Game.Content;

namespace Ares.Host.Services.Inventory;

/// <summary>Builds free-loadout states from validated <see cref="FreeLoadoutRules"/>.</summary>
public sealed class FreeLoadoutConfig(FreeLoadoutRules rules)
{
    /// <summary>Environment variable toggling extended free loadout mode (defaults to off / standard free loadout).</summary>
    public const string ExtendedEnvVar = "ARES_EXTENDED_FREE_LOADOUT";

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

    /// <summary>
    /// Builds a fresh, isolated <see cref="PlayerLoadoutState"/> of one kit, picked using <paramref name="nextInt"/>, with newly generated
    /// instance IDs.
    /// </summary>
    public PlayerLoadoutState BuildLoadoutState(DateTimeOffset now, Func<int, int>? nextInt = null, bool? extended = null)
    {
        bool useExtended = extended ?? IsExtendedEnabled();
        return useExtended && rules.Extended is not null
            ? BuildExtendedLoadoutState(now, rules.Extended, nextInt ?? Random.Shared.Next)
            : BuildStandardLoadoutState(now, nextInt);
    }

    private PlayerLoadoutState BuildStandardLoadoutState(DateTimeOffset now, Func<int, int>? nextInt)
    {
        long updatedAt = now.ToUnixTimeMilliseconds();
        const string ETag = "ares-free-loadout";

        FreeLoadoutKit kit = rules.RollKit(nextInt);

        return new PlayerLoadoutState(
            Augment: CreateItem(rules.Augment, 1),
            Shield: CreateItem(rules.Shield, 1),
            MainWeapon: CreateItem(kit.Weapon, 1),
            SecondaryWeapon: null,
            Backpack: CreateContainer(kit.Backpack),
            QuickUse: CreateContainer(kit.QuickUse),
            SafePockets: new PlayerItemContainer([]));

        PlayerItemContainer CreateContainer(IReadOnlyList<FreeLoadoutItem> items) =>
            new([.. items.Select((item, slot) => CreateItem(item.Item, item.Quantity, slot))]);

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

    private PlayerLoadoutState BuildExtendedLoadoutState(DateTimeOffset now, FreeLoadoutExtendedRules extended, Func<int, int> rng)
    {
        long updatedAt = now.ToUnixTimeMilliseconds();
        const string ETag = "ares-free-loadout-extended";

        FreeLoadoutExtendedWeapon weapon = PickWeighted(extended.Weapons, w => w.Weight, rng);
        int stacks = weapon.MinAmmoStacks + rng(weapon.MaxAmmoStacks - weapon.MinAmmoStacks + 1);
        OwnedItem[] backpack = [.. Enumerable.Range(0, stacks).Select(slot => CreateItem(weapon.AmmoItem, weapon.AmmoQuantity, slot))];

        OwnedItem[] quickUse = [.. extended.QuickUsePools
            .Where(pool => pool.Chance >= pool.OutOf || rng(pool.OutOf) < pool.Chance)
            .Select((pool, slot) =>
            {
                FreeLoadoutItemOption chosen = PickWeighted(pool.Items, i => i.Weight, rng);
                int quantity = pool.MinQuantity + rng(pool.MaxQuantity - pool.MinQuantity + 1);
                return CreateItem(chosen.Item, quantity, slot);
            })];

        return new PlayerLoadoutState(
            Augment: CreateItem(rules.Augment, 1),
            Shield: CreateItem(rules.Shield, 1),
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
