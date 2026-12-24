using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What a ram of the character (<see cref="RamMovement"/>) reads: the client's press, and what stands in its way.</summary>
public sealed partial class PlayerMovement
{
    // A client whose character covers less than this share of a ram's step stands in a reaction.
    private const double StandingShare = 0.25;

    // What the latest ram ran into. A tick that is simulated again meets the same: whatever it was may have moved on since.
    private (uint Start, uint Frame, RamImpact Impact)? _ramHit;

    /// <summary>Finds what a tick of a ram runs into, or null to find nothing.</summary>
    public Func<RamSweep, RamImpact?>? RamTargets { get; init; }

    private RamInput RamOn(InputHistory input, uint frame, bool armed) =>
        new(!armed && input.Weapon(frame) is { SkillPressed: true }, RamTargets is null ? null : sweep => RamHit(frame, sweep));

    // Whether the client's character hardly moves on a tick that moves the simulated one.
    private static bool Stands(Vector3D? before, Vector3D reported, Vector3D velocity) => before is { } from
        && Square(reported.X - from.X) + Square(reported.Y - from.Y)
            < Square(StandingShare * PawnBlackboard.TickSeconds) * (Square(velocity.X) + Square(velocity.Y));

    private RamImpact? RamHit(uint frame, RamSweep sweep)
    {
        uint start = _simulation.State.Ram?.StartFrame ?? 0;
        if (_ramHit is { } known && known.Start == start)
        {
            return frame == known.Frame ? known.Impact : null;
        }

        RamImpact? impact = RamTargets?.Invoke(sweep);
        _ramHit = impact is { } found ? (start, frame, found) : _ramHit;
        return impact;
    }
}
