using Ares.Common.Game.Healing;
using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The replication keys of a character's active effects as one client has them. Every added or removed effect moves the
/// list's key on by one; element ids count up from 1 in the order effects are added.
/// </summary>
/// <param name="Key">The list's replication key after the latest change.</param>
/// <param name="Changed">Whether the client got a change of the list yet.</param>
/// <param name="LastId">Replication id of the latest added effect; 0 before the first.</param>
public readonly record struct ActiveEffectKeys(int Key, bool Changed, int LastId)
{
    /// <summary>The keys of a list the client has not had a change of.</summary>
    public static ActiveEffectKeys Initial { get; } = new(ActiveGameplayEffects.InitialKey, false, 0);

    /// <summary>The key the client last received, which the next change is based on (0 before the first change).</summary>
    public int BaseKey => Changed ? Key : 0;

    /// <summary>The keys after one more change.</summary>
    public ActiveEffectKeys Next => this with { Key = Key + 1, Changed = true };
}

/// <summary>The shield repair over time a character's health component shows (<c>RepairOverTimeState</c>) while it runs.</summary>
/// <param name="TargetValue">Shield charge the repair heads for (<c>ArmorHealTargetValue</c>).</param>
/// <param name="StartedAt">When the repair started (<c>StartDateTime</c>).</param>
/// <param name="UsedItemAssetId">Asset id of the item that started it (<c>UsedItemAssetId</c>).</param>
/// <param name="StartingArmorHealth">Shield charge when it started (<c>StartingArmorHealth</c>).</param>
/// <param name="MaxArmorHealth">The shield's maximum charge (<c>MaxArmorHealth</c>).</param>
public sealed record ShieldRepairShown(double TargetValue, DateTime StartedAt, long UsedItemAssetId, double StartingArmorHealth, double MaxArmorHealth);

/// <summary>Healing item use and healing as the client sees them: the item object's use state, heal-over-time effects and the health component's healing fields.</summary>
public sealed partial class WorldState
{
    /// <summary>
    /// The use state of a held item's object (<c>BeingUsedData</c>), which starts the client's use progress. Like every
    /// update of an item object it names the object's class and its owner, the character.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="itemObject">Network id of the item's object.</param>
    /// <param name="itemClass">Static id of the object's class.</param>
    /// <param name="state">The use state; only whether the use runs is sent.</param>
    /// <returns>The item object's content.</returns>
    public DynamicSubobjectContent ItemBeingUsedContent(WorldPlayer player, ulong itemObject, ulong itemClass, ItemUseState state)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> values = new()
        {
            [$"{PropertyNames.BeingUsedData}.{PropertyNames.IsBeingUsed}"] = state.BeingUsed,
        };
        return new DynamicSubobjectContent(itemObject, itemClass, Replication.Encode(ClassPaths.ItemBase, values, Objects([])), player.Pawn);
    }

    /// <summary>The class default a healing item's gameplay effect is exported as, or null for an item without one.</summary>
    /// <param name="item">The healing item.</param>
    /// <returns>The effect's class.</returns>
    public static AbilityGrant? HealingEffectClass(HealingItemDefinition item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.EffectClass is { } path ? EffectClass(path) : null;
    }

    /// <summary>The class default a gameplay effect class is exported as.</summary>
    /// <param name="path">The effect's class path.</param>
    /// <returns>The effect's class.</returns>
    public static AbilityGrant EffectClass(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        int dot = path.LastIndexOf('.');
        return dot > 0 ? new AbilityGrant(path[..dot], path[(dot + 1)..]) : throw new InvalidOperationException($"Effect class {path} has no package");
    }

    /// <summary>
    /// Adds a heal over time to the character's active effects: the item's effect, applied by the character itself at the
    /// default level, lasting the heal's duration and executing once per heal period.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="effect">The effect's exported class default (<see cref="HealingEffectClass"/>).</param>
    /// <param name="heal">The heal over time.</param>
    /// <param name="startedAt">World time the heal started at, in seconds.</param>
    /// <param name="keys">The client's active effect keys before the change.</param>
    /// <returns>The content and the keys after it; the effect's replication id is <see cref="ActiveEffectKeys.LastId"/>.</returns>
    public (StableSubobjectContent Content, ActiveEffectKeys Keys) HealOverTimeAdded(WorldPlayer player, ulong effect, HealOverTime heal, double startedAt,
        ActiveEffectKeys keys)
    {
        ArgumentNullException.ThrowIfNull(player);
        ActiveEffectKeys after = keys.Next with { LastId = keys.LastId + 1 };
        ActiveEffect added = new(after.LastId, effect, (float)heal.Duration, (float)startedAt)
        {
            Period = (float)HealingRules.HealOverTimePeriod,
            Instigator = player.Pawn,
            EffectCauser = player.Pawn,
            Level = ActiveGameplayEffects.DefaultLevel,
            SendsEmptyArrays = false,
        };
        return (new StableSubobjectContent(player.AbilitySystem, Field(CharacterDefaults.AbilitySystem.Class, PropertyNames.ActiveGameplayEffects,
            writer => ActiveGameplayEffects.WriteAdded(writer, after.Key, keys.BaseKey, [added]))), after);
    }

    /// <summary>Removes an effect from the character's active effects.</summary>
    /// <param name="player">The player.</param>
    /// <param name="replicationId">The effect's replication id.</param>
    /// <param name="keys">The client's active effect keys before the change.</param>
    /// <returns>The content and the keys after it.</returns>
    public (StableSubobjectContent Content, ActiveEffectKeys Keys) EffectRemoved(WorldPlayer player, int replicationId, ActiveEffectKeys keys)
    {
        ArgumentNullException.ThrowIfNull(player);
        ActiveEffectKeys after = keys.Next;
        return (new StableSubobjectContent(player.AbilitySystem, Field(CharacterDefaults.AbilitySystem.Class, PropertyNames.ActiveGameplayEffects,
            writer => ActiveGameplayEffects.WriteRemoved(writer, after.Key, keys.BaseKey, [replicationId]))), after);
    }

    /// <summary>
    /// The health component's healing fields: the health a running heal over time heads for
    /// (<c>OngoingHealOverTimeTargetValue</c>) and the shield repair over time (<c>RepairOverTimeState</c>), each only
    /// when given. A started repair sends that it runs and the members that differ from the repair the client had before
    /// (or from their defaults before any); an ended one sends only that it no longer runs. The repair's owner is the
    /// character, which the client sets itself.
    /// </summary>
    /// <param name="healOverTimeTarget">The heal over time's target health, 0 once none runs; null leaves it unsent.</param>
    /// <param name="repair">The started repair; null leaves it unsent.</param>
    /// <param name="before">The repair the client had before, whose members it keeps; null before any.</param>
    /// <param name="repairEnded">Whether the repair ended.</param>
    /// <returns>The values by member path.</returns>
    public static Dictionary<string, object?> HealingHealthValues(double? healOverTimeTarget, ShieldRepairShown? repair, ShieldRepairShown? before,
        bool repairEnded)
    {
        Dictionary<string, object?> values = [];
        if (healOverTimeTarget is { } target)
        {
            values[PropertyNames.OngoingHealOverTimeTargetValue] = target;
        }

        const string RepairState = PropertyNames.RepairOverTimeState;
        if (repair is not null)
        {
            values[$"{RepairState}.{PropertyNames.IsActive}"] = true;
            Changed(PropertyNames.ArmorHealTargetValue, repair.TargetValue, before?.TargetValue ?? 0);
            Changed(PropertyNames.UsedItemAssetId, repair.UsedItemAssetId, before?.UsedItemAssetId ?? 0);
            Changed(PropertyNames.StartingArmorHealth, repair.StartingArmorHealth, before?.StartingArmorHealth ?? 0);
            Changed(PropertyNames.MaxArmorHealth, repair.MaxArmorHealth, before?.MaxArmorHealth ?? 0);
            Changed(PropertyNames.StartDateTime, repair.StartedAt, before?.StartedAt ?? default);
        }
        else if (repairEnded)
        {
            values[$"{RepairState}.{PropertyNames.IsActive}"] = false;
        }

        return values;

        void Changed<T>(string member, T value, T previous)
            where T : IEquatable<T>
        {
            if (!value.Equals(previous))
            {
                values[$"{RepairState}.{member}"] = value;
            }
        }
    }

    /// <summary>The health component content of <see cref="HealingHealthValues"/> alone.</summary>
    /// <param name="player">The player.</param>
    /// <param name="healOverTimeTarget">The heal over time's target health, 0 once none runs; null leaves it unsent.</param>
    /// <param name="repair">The started repair; null leaves it unsent.</param>
    /// <param name="before">The repair the client had before; null before any.</param>
    /// <param name="repairEnded">Whether the repair ended.</param>
    /// <returns>The health component's content.</returns>
    public StableSubobjectContent HealingHealthContent(WorldPlayer player, double? healOverTimeTarget, ShieldRepairShown? repair, ShieldRepairShown? before,
        bool repairEnded)
    {
        ArgumentNullException.ThrowIfNull(player);
        return new StableSubobjectContent(player.Health, Replication.Encode(ClassPaths.HealthComponent,
            HealingHealthValues(healOverTimeTarget, repair, before, repairEnded), Objects([])));
    }

    /// <summary>
    /// The character's inventory playing an item's effect on its own (<c>MulticastPlaySeperateItemEffect</c>), as a
    /// completed healing item use does with its completion effect.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="effect">Export of the effect data asset (<see cref="WorldImports.ItemEffects"/>).</param>
    /// <param name="source">Where the effect plays.</param>
    /// <returns>The inventory component's content.</returns>
    public StableSubobjectContent ItemEffectCall(WorldPlayer player, ulong effect, ItemUseEffectPositionSource source)
    {
        ArgumentNullException.ThrowIfNull(player);
        string effectType = Replication.Catalog.Property(ItemUseProtocol.ItemEffectParameter).TypePath
            ?? throw new InvalidOperationException("The item effect parameter names no class");
        ActorContentBlock call = Replication.Calls(new Dictionary<ulong, string> { [effect] = effectType }).Call(ClassPaths.InventoryComponent,
            FunctionNames.MulticastPlaySeperateItemEffect, new Dictionary<string, object?>
            {
                [PropertyNames.Effect] = effect,
                [PropertyNames.PositionSource] = (ulong)source,
            }, RpcDirection.Multicast);
        return new StableSubobjectContent(player.Inventory, call);
    }
}
