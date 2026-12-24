using Ares.Raid.World.Collision;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <content>The stomp of a giant: one foot goes high up and down onto a place, while the others carry it where it stands.</content>
internal sealed partial class ArcStride
{
    // Ground for the foot is looked for from this far above where the place is, in centimetres, so a low roof over it is not that ground.
    private const double StompLook = 80;

    // How far above the place the foot comes down from, in centimetres: the highest of its path.
    private const double StompHeight = 650;

    // How the foot goes there: at which share of its time it did which share of the way over the ground, and how high it then is, in centimetres.
    private static readonly (double Time, double Way, double Height)[] s_stompPath =
    [
        (0, 0, 0), (0.18, 0.08, 73), (0.28, 0.21, 275), (0.37, 0.35, 476), (0.46, 0.53, 593), (0.55, 0.71, 646), (0.64, 0.83, 650), (0.73, 0.93, 585),
        (0.83, 0.99, 242), (0.92, 1, 0), (1, 1, 0),
    ];

    // How long the foot takes for that, in seconds. It takes as long for the way back.
    private double _stompSeconds;

    /// <summary>Whether a foot stomps, or still stands where it did.</summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    /// <returns>True until <see cref="EndStomp"/>.</returns>
    public bool Stomps(int leg) => _feet[leg].Stomps;

    /// <summary>Whether a foot goes back to where the ARC needs it after a stomp.</summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    /// <returns>True from <see cref="EndStomp"/> until it stands there.</returns>
    public bool Returns(int leg) => _feet[leg].Takes > 0;

    /// <summary>
    /// The ground a foot can stomp at a place: its leg reaches there from where the ARC comes to rest, and nothing is above
    /// the place, where the foot comes down, or between the foot and its knee.
    /// </summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    /// <param name="place">The place, on the ground, in world centimetres.</param>
    /// <returns>The ground there; null when it cannot, such as without the leg.</returns>
    public ArcFooting? StompAt(int leg, Double3 place)
    {
        if (Airborne || _feet[leg].Lost || StompGround(place) is not { } ground)
        {
            return null;
        }

        Double3 rest = Location + (_level * (_level.Length() / (2 * _profile.Acceleration)));
        Double3 ankle = ground.Place + _ankle;
        if (_legs[leg].Miss(rest, Turn, ankle) > 0)
        {
            return null;
        }

        Double3 knee = _legs[leg].Reach(rest, Turn, ankle).Knee;
        Double3 shin = ankle - knee;
        return InTheWay(ankle, ArcHoverMath.Up, StompHeight) || InTheWay(knee, shin.Normalized(), shin.Length()) ? null : ground;
    }

    /// <summary>Starts a stomp: the ARC stops where it is and does not turn until <see cref="EndStomp"/>.</summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    /// <param name="ground">Where the foot comes down (<see cref="StompAt"/>).</param>
    /// <param name="seconds">How long it takes to get there.</param>
    public void Stomp(int leg, ArcFooting ground, double seconds)
    {
        ref Foot foot = ref _feet[leg];
        foot = foot with { Stomps = true, Bore = foot.To, Swings = true, From = foot.At, To = ground.Place, Footing = ground, Through = 0, Kept = false };
        (_stompSeconds, Still) = (seconds, false);
    }

    /// <summary>Has a foot on its way in a stomp come down somewhere else.</summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    /// <param name="ground">Where (<see cref="StompAt"/>).</param>
    public void Redirect(int leg, ArcFooting ground)
    {
        if (_feet[leg] is { Stomps: true, Swings: true })
        {
            _feet[leg] = _feet[leg] with { To = ground.Place, Footing = ground };
        }
    }

    /// <summary>Ends a stomp, wherever the foot is: it goes back to where the ARC needs it.</summary>
    /// <param name="leg">Index in <see cref="Legs"/>.</param>
    public void EndStomp(int leg)
    {
        Foot foot = _feet[leg];
        if (foot.Stomps)
        {
            _feet[leg] = foot with { Stomps = false, Swings = true, From = foot.At, To = foot.Bore, Through = 0, Lift = 0, Takes = _stompSeconds };
        }
    }

    private void MoveStomp(double seconds, ref Foot foot)
    {
        if (!foot.Swings)
        {
            return;
        }

        double through = foot.Through + (seconds / _stompSeconds);
        if (through >= 1 - 1e-9)
        {
            foot = foot with { At = foot.To, Swings = false, Through = 1, Stood = 0 };
            return;
        }

        int next = 1;
        while (s_stompPath[next].Time < through)
        {
            next++;
        }

        ((double Time, double Way, double Height) from, (double Time, double Way, double Height) to) = (s_stompPath[next - 1], s_stompPath[next]);
        double share = (through - from.Time) / (to.Time - from.Time);
        Double3 at = foot.From + ((foot.To - foot.From) * ArcHoverMath.Lerp(from.Way, to.Way, share));
        foot = foot with { Through = through, At = at + (ArcHoverMath.Up * ArcHoverMath.Lerp(from.Height, to.Height, share)) };
    }

    private bool InTheWay(Double3 from, Double3 way, double length) =>
        _collision?.Raycast(from.ToVector3D(), way.ToVector3(), length, GameCollisionChannels.Minion, CollisionComplexity.Simple) is not null;

    private ArcFooting? StompGround(Double3 place) => _collision is null ? new ArcFooting(place with { Z = _bottom })
        : Below(place, place.Z, StompLook) is { } hit && hit.Normal.Z >= s_leastUp ? new ArcFooting(Double3.From(hit.Point)) { Normal = Double3.From(hit.Normal), Surface = hit.Surface }
        : null;
}
