using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Movement;

/// <summary>
/// A zipline ride the client is on, from its attach press, while its reported hands stay on the line. The simulation does
/// not run the ride: the body follows the reports. The game measures landings during a ride only while the ride is
/// catching the rider; riding down onto the ground is not a fall.
/// </summary>
/// <param name="Line">The line ridden.</param>
/// <param name="Ticks">Ride ticks already taken.</param>
public readonly record struct ZiplineRide(ZiplineLine Line, int Ticks = 0)
{
    /// <summary>Whether the ride's next tick is still catching the rider onto the line, when a landing counts.</summary>
    public bool Catching => Ticks + 1 < ZiplineMovement.EntryTicks;

    /// <summary>
    /// The ride after a tick whose reported position is known: one tick on while the line still catches the rider or the
    /// hands are within the line's prompt distance of it, else over.
    /// </summary>
    /// <param name="data">The game data: the character's capsule and the hang offset.</param>
    /// <param name="feet">The reported position of the feet after the tick.</param>
    /// <returns>The ride, or null when the rider has left the line.</returns>
    public ZiplineRide? After(GameDataSet data, Vector3D feet)
    {
        ArgumentNullException.ThrowIfNull(data);
        Vector3D hang = ZiplineMovement.HangOffset(data);
        Vector3D hands = new(feet.X - hang.X, feet.Y - hang.Y, feet.Z + PlayerStartCapsule.Group.HalfHeight - hang.Z);
        Vector3D local = Line.Local(hands);
        double along = local.X - Math.Clamp(local.X, 0, Line.Length);
        double off = (along * along) + (local.Y * local.Y) + (local.Z * local.Z);
        return Catching || off <= ZiplineParameters.PromptDistanceMargin * ZiplineParameters.PromptDistanceMargin ? this with { Ticks = Ticks + 1 } : null;
    }
}
