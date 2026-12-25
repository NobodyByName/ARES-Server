using Ares.Common.Game.Content;

namespace Ares.Host.Services.Inventory;

/// <summary>Builds free-loadout states from validated <see cref="FreeLoadoutRules"/>.</summary>
public sealed class FreeLoadoutConfig(FreeLoadoutRules rules)
{
    /// <summary>Validated rules loaded from <c>free-loadout.json</c>.</summary>
    public FreeLoadoutRules Rules { get; } = rules ?? throw new ArgumentNullException(nameof(rules));

    /// <summary>Rolls a starter weapon and its matching ammo using <paramref name="nextInt"/> (defaults to <see cref="Random.Shared"/>).</summary>
    public RolledFreeWeapon RollWeapon(Func<int, int>? nextInt = null) => Rules.RollWeapon(nextInt);

    /// <summary>Builds a fresh, isolated <see cref="PlayerLoadoutState"/> with newly generated instance IDs.</summary>
    public PlayerLoadoutState BuildLoadoutState(DateTimeOffset now, Func<int, int>? nextInt = null)
    {
        long updatedAt = now.ToUnixTimeMilliseconds();
        const string ETag = "ares-free-loadout";

        RolledFreeWeapon rolled = Rules.RollWeapon(nextInt);
        OwnedItem[] quickUse = [.. Rules.QuickUse.Select((entry, index) => CreateItem(entry.Item, entry.Quantity, index))];
        OwnedItem[] backpack = [CreateItem(rolled.AmmoItem, rolled.AmmoQuantity, 0)];

        return new PlayerLoadoutState(
            Augment: CreateItem(Rules.Augment, 1),
            Shield: CreateItem(Rules.Shield, 1),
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
}
