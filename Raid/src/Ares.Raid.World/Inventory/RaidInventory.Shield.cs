using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The equipped shield's active and stored health, capacity and mitigation, and its wear. A shield's stored charge is
/// its item's <see cref="ContainerItem.ArmorValue"/>, so it keeps it while unequipped, dropped or picked up by another
/// player. A shield worn at raid start protects with its stored charge immediately; a shield equipped during a raid
/// starts at 0 active charge and climbs back to its stored charge via <see cref="ShieldDefinition.EquipChargeUp"/>.
/// </summary>
public sealed partial class RaidInventory
{
    private bool _shieldInitialized;
    private Guid? _activeShieldId;
    private double _activeShieldHealth;

    /// <summary>
    /// Incremented whenever the equipped shield changes (including unequipping and re-equipping the same item), so
    /// equip charge-up starts cleanly even when a shield is swapped out and back in between ticks.
    /// </summary>
    internal int ShieldEquipGeneration { get; private set; }

    /// <summary>
    /// Active shield health protecting the raider right now while the equipped shield's durability is positive; otherwise 0.
    /// </summary>
    public double ShieldHealth => UsableShield() is not null ? _activeShieldHealth : 0;

    /// <summary>
    /// Charge stored on the equipped shield item (<see cref="ContainerItem.ArmorValue"/>, full until drained) while its
    /// durability is positive; otherwise 0.
    /// </summary>
    public double StoredShieldHealth => UsableShield() is { } shield ? ShieldHealthOf(shield.Item, shield.Type) : 0;

    /// <summary>Shield health of the equipped shield when full, while its durability is positive; otherwise 0.</summary>
    public double ShieldMaxHealth => UsableShield()?.Type.MaxArmorHealth ?? 0;

    /// <summary>Fraction of incoming damage the equipped shield absorbs while its durability is positive; otherwise 0.</summary>
    public double ShieldMitigation => UsableShield()?.Type.DamageMitigationPerPlate ?? 0;

    /// <summary>The equipped shield's type while its durability is positive; otherwise null.</summary>
    public ShieldDefinition? ShieldType => UsableShield()?.Type;

    /// <summary>Sets both the active and stored shield health, limited to full health; the shield keeps the stored charge while unequipped.</summary>
    /// <param name="health">The new shield health.</param>
    /// <returns>False when no shield with positive durability is equipped.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The health is not a finite number.</exception>
    public bool SetShieldHealth(double health)
    {
        if (!double.IsFinite(health))
        {
            throw new ArgumentOutOfRangeException(nameof(health), health, "The shield health must be a finite number.");
        }

        if (UsableShield() is not { } shield)
        {
            return false;
        }

        double clamped = Math.Clamp(health, 0, shield.Type.MaxArmorHealth);
        _activeShieldHealth = clamped;
        return ReplaceShield(shield.Item, clamped, shield.Item.Durability);
    }

    /// <summary>
    /// Sets only the active protecting shield charge (capped at the shield's stored charge) without altering the stored
    /// charge on the item. Used by equip charge-up.
    /// </summary>
    /// <param name="health">The new active shield health.</param>
    /// <returns>False when no shield with positive durability is equipped.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The health is not a finite number.</exception>
    public bool SetActiveShieldHealth(double health)
    {
        if (!double.IsFinite(health))
        {
            throw new ArgumentOutOfRangeException(nameof(health), health, "The shield health must be a finite number.");
        }

        if (UsableShield() is not { } shield)
        {
            return false;
        }

        double cap = Math.Min(shield.Type.MaxArmorHealth, ShieldHealthOf(shield.Item, shield.Type));
        _activeShieldHealth = Math.Clamp(health, 0, cap);
        return true;
    }

    /// <summary>Adds shield charge to both the active protecting charge and the stored charge on the item, each capped at full health.</summary>
    /// <param name="amount">The non-negative charge to add.</param>
    /// <returns>False when no shield with positive durability is equipped.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The amount is negative or not a finite number.</exception>
    public bool RestoreShieldHealth(double amount)
    {
        if (!double.IsFinite(amount) || amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "The shield restore amount must be a finite, non-negative number.");
        }

        if (UsableShield() is not { } shield)
        {
            return false;
        }

        double max = shield.Type.MaxArmorHealth;
        _activeShieldHealth = Math.Clamp(_activeShieldHealth + amount, 0, max);
        double stored = Math.Clamp(ShieldHealthOf(shield.Item, shield.Type) + amount, 0, max);
        return ReplaceShield(shield.Item, stored, shield.Item.Durability);
    }

    private void InitializeActiveShield()
    {
        _shieldInitialized = true;
        if (UsableShield() is not { } shield)
        {
            return;
        }

        _activeShieldId = shield.Item.Id;
        _activeShieldHealth = ShieldHealthOf(shield.Item, shield.Type);
    }

    private void SyncActiveShield()
    {
        if (UsableShield() is not { } shield)
        {
            if (_activeShieldId is null)
            {
                return;
            }

            _activeShieldId = null;
            _activeShieldHealth = 0;
            ShieldEquipGeneration++;
            return;
        }

        if (shield.Item.Id == _activeShieldId)
        {
            return;
        }

        _activeShieldId = shield.Item.Id;
        _activeShieldHealth = 0;
        ShieldEquipGeneration++;
    }

    /// <summary>
    /// Wears the equipped shield: lowers its durability (a fraction of its maximum durability) by an amount, down to 0,
    /// where the shield breaks and has no shield health left. The worn shield is what the player carries home.
    /// </summary>
    /// <param name="fraction">Durability lost at the official rate, as a fraction of maximum durability.</param>
    /// <returns>Whether the durability changed: false without an equipped shield with positive durability, or for no wear.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The amount is negative or not a finite number.</exception>
    public bool WearShield(double fraction)
    {
        double lost = DurabilityLost(fraction);
        return lost > 0 && Shield is { Durability: > 0 } shield && ReplaceShield(shield, shield.ArmorValue, Math.Max(0, shield.Durability - lost));
    }

    // Shield health of a shield item: its own value, else full.
    private static double ShieldHealthOf(ContainerItem item, ShieldDefinition type) => item.ArmorValue ?? type.MaxArmorHealth;

    // Every change of the equipped shield item's shield health and durability. A durability change is part of the item
    // state the pawn blackboard carries, so it counts as an inventory change; shield health alone is not.
    private bool ReplaceShield(ContainerItem shield, double? armorValue, double durability)
    {
        if (armorValue.Equals(shield.ArmorValue) && durability.Equals(shield.Durability))
        {
            return true;
        }

        ItemContainerState[] updated = [.. Containers];
        ContainerItem?[] loadout = [.. updated[Loadout].Items];
        loadout[InventoryBlackboard.ArmorSlot] = shield with { ArmorValue = armorValue, Durability = durability };
        updated[Loadout] = updated[Loadout] with { Items = Array.AsReadOnly(loadout) };
        Containers = Array.AsReadOnly(updated);
        if (durability.Equals(shield.Durability))
        {
            return true;
        }

        Version++;
        Blackboard = EncodeContainers(Version);
        return true;
    }

    // The equipped shield and its type while its durability is positive.
    private (ContainerItem Item, ShieldDefinition Type)? UsableShield() =>
        Shield is { Durability: > 0 } shield && Items.Shields.TryGetValue(shield.AssetIndex, out ShieldDefinition? type) ? (shield, type) : null;
}
