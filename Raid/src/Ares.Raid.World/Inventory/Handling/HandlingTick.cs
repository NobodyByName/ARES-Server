using Ares.Common.Game.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory.Handling;

/// <summary>What the spread and the recoil of the item in hand read on a tick.</summary>
/// <param name="Time">Simulation time the tick starts at, in time units.</param>
/// <param name="Gun">The values of the gun in hand; null for any other item.</param>
/// <param name="Weapon">Identity of that gun.</param>
/// <param name="ModVersion">How often its mods changed (<see cref="FirearmProtocol.ModStatesVersionField"/>).</param>
/// <param name="Fired">Whether it fired on this tick.</param>
/// <param name="Firing">Whether it goes on firing: it is in its firing state and fires more than one shot a press.</param>
/// <param name="ZoomedShot">Whether a shot on this tick kicks as an aimed one: the client ends the aim only after the shot, so the tick that ends it still counts.</param>
/// <param name="Zoomed">Whether the character aims after this tick.</param>
/// <param name="Carriage">What the character did on the tick before.</param>
/// <param name="Speed">How fast it moved after the tick before, in cm/s.</param>
/// <param name="AimPitch">How much the player turned its aim upward on this tick, in degrees.</param>
/// <param name="AimYaw">How much the player turned its aim to the right, in degrees.</param>
public readonly record struct HandlingTick(
    int Time,
    FirearmStats? Gun,
    Guid? Weapon,
    int ModVersion,
    bool Fired,
    bool Firing,
    bool ZoomedShot,
    bool Zoomed,
    SpreadState Carriage,
    double Speed,
    double AimPitch,
    double AimYaw)
{
    /// <summary>The spread timestamp of what happens on the tick: its end.</summary>
    public long Timestamp => (Time + PawnBlackboard.TimePerTick) >> SpreadParameters.TimestampShift;

    /// <summary>A stat of the gun with its modifiers; the authored value without a gun.</summary>
    /// <param name="stat">The stat.</param>
    /// <param name="authored">Its value without them.</param>
    /// <returns>Its value with them.</returns>
    public double Apply(WeaponStat stat, double authored) => Gun?.Apply(stat, authored) ?? authored;

    /// <summary>Seconds from a spread timestamp to the end of this tick (<c>TimestampToTime</c>).</summary>
    /// <param name="timestamp">The timestamp.</param>
    /// <returns>The seconds, at least 0.</returns>
    public double Since(long timestamp) => Math.Max(0,
        ((((Time >> SpreadParameters.TimestampShift) - timestamp) << SpreadParameters.TimestampShift) * PawnBlackboard.TickSeconds / PawnBlackboard.TimePerTick)
        + PawnBlackboard.TickSeconds);
}
