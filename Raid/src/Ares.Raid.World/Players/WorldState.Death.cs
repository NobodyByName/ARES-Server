using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// A dead raider as the game shows them: the defeat on their own character at the end of their round, and their body's
/// item container, which other players loot.
/// </summary>
public sealed partial class WorldState
{
    // An inventory component's container handle once its containers are gone (FItemContainerHandle's invalid id and revision).
    private const int NoContainer = -1;
    private const ushort NoRevision = ushort.MaxValue;

    private readonly Dictionary<ulong, ulong> _bodyContainers = [];

    /// <summary>
    /// The dead character's defeat on its own client, in one bunch of its channel: its inventory component without
    /// containers or equipped armor, its life state defeated, no carried weight and no shield capacity.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The content of the character's channel.</returns>
    public Action<BitWriter> DefeatContent(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> inventory = new() { [PropertyNames.EquippedArmor] = 0UL };
        foreach (string name in (string[])[PropertyNames.Loadout, PropertyNames.Backpack, PropertyNames.Belt, PropertyNames.SafePouch, PropertyNames.Auxiliary])
        {
            inventory[$"{name}.{PropertyNames.Id}"] = NoContainer;
            inventory[$"{name}.{PropertyNames.Revision}"] = NoRevision;
        }

        StableSubobjectContent[] components =
        [
            new(player.Inventory, Replication.Encode(ClassPaths.InventoryComponent, inventory, Objects([]))),
            NoWeightContent(player),
            new(player.Health, Replication.Encode(ClassPaths.HealthComponent,
                new Dictionary<string, object?> { [$"{PropertyNames.Armor}.{PropertyNames.CurrentMaxArmor}"] = 0.0 }, Objects([]))),
        ];
        ActorContentBlock status = PawnStatusContent(PlayerStateStatus.Defeated);
        return writer =>
        {
            status.Write(writer);
            foreach (StableSubobjectContent component in components)
            {
                component.Write(writer);
            }
        };
    }

    /// <summary>No carried weight on a dead character's attribute set (on its own client or another one that has the set).</summary>
    /// <param name="player">The dead player.</param>
    /// <returns>The attribute set's content.</returns>
    private StableSubobjectContent NoWeightContent(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        Dictionary<string, object?> attributes = [];
        SetAttribute(attributes, PropertyNames.Weight, 0);
        int attributeSet = CharacterDefaults.AttributeSets.Select(set => set.Class).ToList().IndexOf(ClassPaths.PioneerCharacterAttributeSet);
        return new StableSubobjectContent(player.AttributeSets[attributeSet], Replication.Encode(ClassPaths.PioneerCharacterAttributeSet, attributes, Objects([])));
    }

    /// <summary>The network id of the character's item container (its body's loot), given on first use.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The id.</returns>
    private ulong BodyContainerOf(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock (_lock)
        {
            if (_bodyContainers.TryGetValue(player.Pawn, out ulong container))
            {
                return container;
            }

            container = Next();
            _bodyContainers[player.Pawn] = container;
            return container;
        }
    }

    /// <summary>
    /// Names the character's item container, which its loot interaction opens. Like a loot container's components it goes
    /// without a checksum.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <returns>The exports and the container's id.</returns>
    public (ObjectExports Exports, ulong Root) BodyContainerExports(WorldPlayer player)
    {
        ulong container = BodyContainerOf(player);
        return (new ObjectExports([
            new DynamicActorExport(player.Pawn),
            new StableSubobjectExport(container, player.Pawn, LootContainerBlueprintMembers.ItemContainerComponent, 0),
        ]), container);
    }

    /// <summary>
    /// The body's item container as one looting client sees it: the container it has open among its own, and the sound of
    /// its search.
    /// </summary>
    /// <param name="player">The dead player.</param>
    /// <param name="containerId">Id of the open container among the looting player's containers; null leaves it as it was.</param>
    /// <param name="sound">The container's sound.</param>
    /// <param name="volume">How loud the looting player searches (<see cref="LootRevealModifiers.Volume"/>).</param>
    /// <returns>The item container's content.</returns>
    public StableSubobjectContent BodyContainerContent(WorldPlayer player, int? containerId, ItemContainerSoundState sound, double volume = 1)
    {
        const string SoundState = $"{PropertyNames.SoundData}.{PropertyNames.SoundState}";
        Dictionary<string, object?> values = containerId is { } id
            ? new Dictionary<string, object?>
            {
                [SoundState] = (ulong)sound,
                [$"{PropertyNames.Content}.{PropertyNames.Id}"] = id,
                [$"{PropertyNames.Content}.{PropertyNames.Revision}"] = (ushort)0,
            }
            : new Dictionary<string, object?> { [SoundState] = (ulong)sound };
        if (!volume.Equals(1))
        {
            values[$"{PropertyNames.SoundData}.{PropertyNames.VolumeMultiplier}"] = volume;
        }

        return new StableSubobjectContent(BodyContainerOf(player), Replication.Encode(ClassPaths.ItemContainerComponent, values, Objects([])));
    }
}
