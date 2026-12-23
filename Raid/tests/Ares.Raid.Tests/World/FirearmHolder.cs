using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>The gun and the movement of the one who holds it, stepped together as a player's frames are.</summary>
internal sealed class FirearmHolder(RaidWeapons weapons)
{
    private ulong _before;

    internal HeldItemState State { get; private set; }

    /// <summary>What the holder does, as the spread sees it.</summary>
    internal SpreadState Carriage { get; init; } = SpreadState.Standing;

    /// <summary>How fast the holder moves, in cm/s.</summary>
    internal double Speed { get; init; }

    internal HeldItemState Step(uint frame, ulong flags)
    {
        const ulong Down = FirearmRig.Aim | (1UL << FirearmProtocol.ToggleAimDownBit);
        double time = frame * PawnBlackboard.TickSeconds;
        // Each control's previous state sits in the bit above it.
        WeaponInput input = new(frame, flags | ((_before & Down) << 1), 0, 0);
        _before = flags;
        weapons.Apply(input, mood: new MoodInput(State.Zoom, false, false)
        {
            SecondsSinceAim = time - State.ZoomEndedAt,
            Carriage = Carriage,
            Speed = Speed,
        });
        State = HeldItemMovement.Step(State, weapons.HeldItem.With(input), time, PawnBlackboard.TickSeconds);
        return State;
    }

    internal void Run(uint from, uint to, ulong flags)
    {
        for (uint frame = from; frame <= to; frame++)
        {
            Step(frame, flags);
        }
    }
}
