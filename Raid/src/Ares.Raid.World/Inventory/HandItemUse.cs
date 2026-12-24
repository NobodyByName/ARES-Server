using Ares.Common.Game.Inventory;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Inventory;

/// <summary>How the use of an item in hand runs, whatever it does at its end: it heals, or puts down a mine.</summary>
/// <param name="HoldDuration">Seconds the control is held before the use completes.</param>
/// <param name="Consumes">Whether a completed use takes one from the stack.</param>
/// <param name="WalkOnPrimaryUse">Whether the raider can only walk meanwhile.</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether the raider cannot sprint meanwhile.</param>
internal sealed record HandItemUse(double HoldDuration, bool Consumes, bool WalkOnPrimaryUse, bool BlockSprintDuringPrimaryUse)
{
    /// <summary>What it restores; null for an item that does not heal.</summary>
    public HealingItemDefinition? Healing { get; private init; }

    /// <summary>The mine it puts down; null for an item that puts down none.</summary>
    public JumpMineDefinition? Mine { get; private init; }

    /// <summary>Why the use ends when the control is released too early: the data of every mine says it is cancelled then.</summary>
    public ItemEndUseReason ReleaseReason => Mine is null ? ItemUseProtocol.InputReleasedEndUseReason : ItemEndUseReason.Cancelled;

    /// <summary>The use of an item.</summary>
    /// <param name="traits">The item.</param>
    /// <returns>Its use, or null for an item whose use the server does not run this way.</returns>
    public static HandItemUse? Of(ItemTraits traits) => traits switch
    {
        { Healing: { } item } => new HandItemUse(item.HoldDuration, item is { ConsumedOnUse: true, InfiniteUses: false }, item.WalkOnPrimaryUse, item.BlockSprintDuringPrimaryUse)
        {
            Healing = item,
        },
        // A mine that only leaves something Raid does not know stays in the stack.
        { Mine: { Burst: var burst } mine } when burst is { Blast: not null } or { Push: not null } || GasClouds.Of(burst.Leaves) is not null => new HandItemUse(mine.HoldDuration, mine.ConsumedOnUse, mine.WalkOnPrimaryUse, mine.BlockSprintDuringPrimaryUse)
        {
            Mine = mine,
        },
        _ => null,
    };
}

/// <summary>Where a raider can put a mine down on one input frame.</summary>
/// <param name="collision">The raid's collision.</param>
/// <param name="view">Where the raider looks from and to.</param>
/// <param name="characters">Middles of the characters near them that stand up.</param>
/// <param name="world">The raid world's clock, in seconds.</param>
public sealed class MinePlacing(CollisionWorld collision, CameraView view, Func<IEnumerable<Vector3D>> characters, double world)
{
    /// <summary>Begins to put a mine down at the place the raider aims at.</summary>
    /// <param name="mine">The mine.</param>
    /// <param name="height">Its height, in centimetres.</param>
    /// <returns>The place and the time, or null when the mine cannot go there.</returns>
    public MineBeingPlaced? Begin(JumpMineDefinition mine, double height)
    {
        ArgumentNullException.ThrowIfNull(mine);
        return DeployPlacement.Find(collision, view.From, view.Aim, mine.Placement, height, characters()) is { } place ? new MineBeingPlaced(world, place) : null;
    }

    /// <summary>Whether the mine can still go where the raider began to put it down.</summary>
    /// <param name="mine">The mine.</param>
    /// <param name="height">Its height, in centimetres.</param>
    /// <param name="place">The place found when they began.</param>
    /// <returns>Whether it can.</returns>
    public bool StillAllowed(JumpMineDefinition mine, double height, DeployPlacement place)
    {
        ArgumentNullException.ThrowIfNull(mine);
        return place.StillAllowed(collision, view.From, mine.Placement, height, characters());
    }
}

/// <summary>A mine a raider put down, which the raid has yet to set up.</summary>
/// <param name="Mine">The mine.</param>
/// <param name="Place">Where it stands.</param>
/// <param name="Frame">Input frame the hold ended on.</param>
public sealed record PlacedMine(JumpMineDefinition Mine, DeployPlacement Place, uint Frame);

/// <summary>A mine being put down, as its item shares it: the client shows it there while the control is held.</summary>
/// <param name="StartedAt">When the hold began, on the raid world's clock in seconds.</param>
/// <param name="Place">Where the mine will stand.</param>
public readonly record struct MineBeingPlaced(double StartedAt, DeployPlacement Place);
