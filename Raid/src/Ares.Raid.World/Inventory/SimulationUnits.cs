using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// Conversions between seconds, input frames and the time units the client's timers count
/// (<see cref="PawnBlackboard.TimePerTick"/> per frame).
/// </summary>
internal static class SimulationUnits
{
    /// <summary>Seconds as time units, rounded to the nearest one.</summary>
    internal static ulong Units(double seconds) => checked((ulong)Math.Round(seconds * PawnBlackboard.TimePerTick / PawnBlackboard.TickSeconds));

    /// <summary>Seconds as whole input frames, rounded up.</summary>
    internal static uint Frames(double seconds) => checked((uint)((Units(seconds) + PawnBlackboard.TimePerTick - 1) / PawnBlackboard.TimePerTick));

    /// <summary>Time units as whole input frames, rounded up; at least one.</summary>
    internal static uint Ticks(ulong units) => Math.Max(1, checked((uint)((units + PawnBlackboard.TimePerTick - 1) / PawnBlackboard.TimePerTick)));

    /// <summary>A signed value as a full-range integer field stores it.</summary>
    internal static ulong Signed(int value) => (uint)value ^ 0x80000000U;

    /// <summary>Time units as the client reads them back in seconds (a single-precision value).</summary>
    internal static double ClientSeconds(ulong units) => (float)(units * PawnBlackboard.TickSeconds / PawnBlackboard.TimePerTick);
}
