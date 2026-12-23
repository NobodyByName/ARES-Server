using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The character's vitals and carried weight: its attribute sets, its health component's shield and the equipped shield's item object.</summary>
public sealed partial class WorldState
{
    /// <summary>
    /// The equipped shield's health and capacity on the character's health component, for the Raid HUD (its mitigation
    /// does not replicate).
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="vitals">The character's vitals.</param>
    /// <returns>The health component properties.</returns>
    public StableSubobjectContent ShieldContent(WorldPlayer player, PlayerVitals vitals)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(vitals);
        ShieldVitals shield = vitals.Shield;
        return new StableSubobjectContent(player.Health, Replication.Encode(ClassPaths.HealthComponent, new Dictionary<string, object?>
        {
            [PropertyNames.Replicates] = true,
            [PropertyNames.IsActive] = true,
            [$"{PropertyNames.Armor}.{PropertyNames.Health}"] = shield.Health,
            [$"{PropertyNames.Armor}.{PropertyNames.CurrentMaxArmor}"] = shield.MaxHealth,
        }, Objects([])));
    }

    /// <summary>
    /// The members of the character's health component shield that changed: its health, its capacity, or both (the client
    /// keeps the others).
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="before">The shield the client has.</param>
    /// <param name="after">The shield now.</param>
    /// <param name="healing">Healing fields sent in the same block (<see cref="HealingHealthValues"/>), or null.</param>
    /// <returns>The health component properties; null when nothing changed.</returns>
    public StableSubobjectContent? ShieldChangeContent(WorldPlayer player, ShieldVitals before, ShieldVitals after,
        IReadOnlyDictionary<string, object?>? healing = null)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> values = healing is null ? [] : new Dictionary<string, object?>(healing);
        if (!after.Health.Equals(before.Health))
        {
            values[$"{PropertyNames.Armor}.{PropertyNames.Health}"] = after.Health;
        }

        if (!after.MaxHealth.Equals(before.MaxHealth))
        {
            values[$"{PropertyNames.Armor}.{PropertyNames.CurrentMaxArmor}"] = after.MaxHealth;
        }

        return values.Count == 0
            ? null
            : new StableSubobjectContent(player.Health, Replication.Encode(ClassPaths.HealthComponent, values, Objects([])));
    }

    /// <summary>A new network id for a gameplay object the server creates for an item during the raid.</summary>
    /// <returns>The id.</returns>
    public ulong NewItemObject()
    {
        lock (_lock)
        {
            return Next();
        }
    }

    /// <summary>
    /// Creates the equipped shield's gameplay object, owned by the character, with its item base members. Its armor value is
    /// not an item base member: <see cref="ArmorItemProperties"/> sets it, with the durability, in the same bunch.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="shield">The equipped shield item.</param>
    /// <param name="itemObject">Network id of the object (<see cref="NewItemObject"/>).</param>
    /// <returns>The construction block.</returns>
    public DynamicSubobjectContent ArmorItemCreation(WorldPlayer player, ContainerItem shield, ulong itemObject)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(shield);
        return new DynamicSubobjectContent(itemObject, _imports.Classes[_imports.ShieldItemClasses[shield.AssetIndex]],
            Replication.Encode(ClassPaths.ItemBase, ItemObjectValues(shield), Objects([])), player.Pawn);
    }

    /// <summary>
    /// The inventory's item objects: the held items' and the equipped shield's objects are its known items, and the shield's
    /// is its equipped armor (<c>EquippedArmor</c>, the only way the client learns which object is the equipped shield; its
    /// HUD and shield items read it). Without a shield object the equipped armor is cleared.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="heldObjects">Network ids of the held items' objects the client has.</param>
    /// <param name="armorObject">Network id of the equipped shield's object, or null without one.</param>
    /// <returns>The component properties.</returns>
    public StableSubobjectContent ItemObjectReferences(WorldPlayer player, IEnumerable<ulong> heldObjects, ulong? armorObject)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(heldObjects);
        ulong[] known = [.. heldObjects, .. armorObject is { } armor ? (ulong[])[armor] : []];
        Dictionary<ulong, string> objects = Objects([]);
        foreach (ulong guid in known)
        {
            objects[guid] = ClassPaths.ItemBase;
        }

        return new StableSubobjectContent(player.Inventory, Replication.Encode(ClassPaths.InventoryComponent, new Dictionary<string, object?>
        {
            [PropertyNames.KnownReplicatedItems] = known.Select(guid => (object?)guid).ToArray(),
            [PropertyNames.EquippedArmor] = armorObject ?? 0UL,
        }, objects));
    }

    /// <summary>Creates the character's attribute sets with its health, its stamina and the selected loadout's carrying limit and weight.</summary>
    /// <param name="player">The player.</param>
    /// <param name="weight">The selected loadout's weight and carrying limit.</param>
    /// <param name="vitals">The character's vitals.</param>
    /// <param name="stamina">The character's stamina.</param>
    /// <param name="skills">The character's skills.</param>
    /// <returns>The construction blocks.</returns>
    public IReadOnlyList<DynamicSubobjectContent> AttributeSetCreation(WorldPlayer player, WeightAttributes weight, PlayerVitals vitals, StaminaAttributes stamina,
        CharacterSkills skills)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(vitals);
        ArgumentNullException.ThrowIfNull(skills);
        return
        [
            .. player.AttributeSets.Select((guid, index) =>
            {
                string classPath = CharacterDefaults.AttributeSets[index].Class;
                if (classPath != ClassPaths.PioneerCharacterAttributeSet)
                {
                    return new DynamicSubobjectContent(guid, _imports.Classes[classPath], new ActorContentBlock([], 0, false), null);
                }

                Dictionary<string, object?> values = [];
                SetCreatedWeight(values, weight);
                SetHealth(values, HealthAttributes.Of(vitals));
                SetCreatedStamina(values, stamina);
                SetSkillAttributes(values, skills);
                ActorContentBlock content = Replication.Encode(classPath, values, Objects([]));
                return new DynamicSubobjectContent(guid, _imports.Classes[classPath], content, null);
            }),
        ];
    }

    /// <summary>
    /// Replicates changed attributes to the existing character attribute set: the carried weight and carrying limit (an
    /// empty inventory sends 0, which the creation left at its default), the health values, or both. Given the health values
    /// the client has, only those that differ go.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="weight">The weight to send, or null to leave it.</param>
    /// <param name="health">The health to send, or null to leave it.</param>
    /// <param name="before">The health values the client has, or null to send them all.</param>
    /// <returns>The attribute set properties.</returns>
    public StableSubobjectContent CharacterAttributesContent(WorldPlayer player, WeightAttributes? weight, HealthAttributes? health, HealthAttributes? before = null)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> values = [];
        if (weight is { } carried)
        {
            SetAttribute(values, PropertyNames.MaxWeight, carried.BaseMaxWeight, carried.MaxWeight);
            SetAttribute(values, PropertyNames.Weight, carried.Weight);
        }

        if (health is { } vitals)
        {
            SetHealth(values, vitals, before);
        }

        int index = CharacterDefaults.AttributeSets.Select(set => set.Class).ToList().IndexOf(ClassPaths.PioneerCharacterAttributeSet);
        return new StableSubobjectContent(player.AttributeSets[index], Replication.Encode(ClassPaths.PioneerCharacterAttributeSet, values, Objects([])));
    }

    // A creation leaves a weight of 0 at its default.
    private static void SetCreatedWeight(Dictionary<string, object?> values, WeightAttributes weight)
    {
        SetAttribute(values, PropertyNames.MaxWeight, weight.BaseMaxWeight, weight.MaxWeight);
        if (weight.Weight != 0)
        {
            SetAttribute(values, PropertyNames.Weight, weight.Weight);
        }
    }

    // The health values, or those that differ from what the client has.
    private static void SetHealth(Dictionary<string, object?> values, HealthAttributes health, HealthAttributes? before = null)
    {
        foreach ((string attribute, float value, float? had) in ((string, float, float?)[])
        [
            (PropertyNames.MaxHealth, health.MaxHealth, before?.MaxHealth),
            (PropertyNames.Health, health.Health, before?.Health),
            (PropertyNames.DbnoMaxHealth, health.DbnoMaxHealth, before?.DbnoMaxHealth),
            (PropertyNames.DbnoHealth, health.DbnoHealth, before?.DbnoHealth),
        ])
        {
            if (had is not { } previous || !previous.Equals(value))
            {
                SetAttribute(values, attribute, value);
            }
        }
    }

    // An attribute no effect changes: its base and current values are equal.
    private static void SetAttribute(Dictionary<string, object?> values, string attribute, float value) => SetAttribute(values, attribute, value, value);

    // The client applies the effects it knows to the base value itself; the current value is the server's result.
    private static void SetAttribute(Dictionary<string, object?> values, string attribute, float baseValue, float currentValue)
    {
        values[$"{attribute}.{PropertyNames.BaseValue}"] = baseValue;
        values[$"{attribute}.{PropertyNames.CurrentValue}"] = currentValue;
    }
}
