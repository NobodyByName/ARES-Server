using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>The body of an ARC that walks on its legs, however it is moved: it goes where it is told and says where its parts are.</summary>
internal interface IArcRig
{
    /// <summary>Its middle, in world centimetres.</summary>
    Double3 Location { get; }

    /// <summary>How its body is turned.</summary>
    Quaternion Turn { get; }

    /// <summary>How fast its middle moves, in centimetres per second.</summary>
    Double3 Velocity { get; }

    /// <summary>How fast its body turns, in radians per second.</summary>
    Double3 Spin { get; }

    /// <summary>The ground below its middle.</summary>
    Double3 Ground { get; }

    /// <summary>Where its ways start: the place nearest its middle on the ground its size can walk on, or the ground below it elsewhere.</summary>
    Double3 Start { get; }

    /// <summary>Where it faces, level.</summary>
    Double3 Ahead { get; }

    /// <summary>Whether it is off the ground its size can walk on, such as after a jump, or on a piece of it too small to walk around on.</summary>
    bool Astray { get; }

    /// <summary>Its legs.</summary>
    IReadOnlyList<ArcLeg> Legs { get; }

    /// <summary>How its legs are, in the order of <see cref="Legs"/>.</summary>
    IReadOnlyList<ArcLegPose> Poses { get; }

    /// <summary>Whether it stands still with each foot where it belongs.</summary>
    bool Still { get; }

    /// <summary>How far it is in its stride, from 0 to 1, and how many seconds one takes it now.</summary>
    (double Phase, double Seconds) Cycle { get; }

    /// <summary>Whether something holds it up: it hardly gets on the way it is to go.</summary>
    bool Blocked { get; }

    /// <summary>Whether it is in the air on a jump.</summary>
    bool Airborne { get; }

    /// <summary>Whether it fell out of the map.</summary>
    bool Lost { get; }

    /// <summary>The share of its legs it still has.</summary>
    double LegsLeft { get; }

    /// <summary>The share of its speed it has left with the legs it lost.</summary>
    double SpeedLeft { get; }

    /// <summary>How far its body is tilted, in degrees.</summary>
    double Tilt { get; }

    /// <summary>Whether it lies still, once it falls (<see cref="Fall"/>).</summary>
    bool AtRest { get; }

    /// <summary>Whether a foot stands, not swings.</summary>
    /// <param name="leg">Index in <see cref="IArcRig.Legs"/>.</param>
    /// <returns>False while it swings.</returns>
    bool Stands(int leg);

    /// <summary>What a foot stands on, or lands on next.</summary>
    /// <param name="leg">Index in <see cref="IArcRig.Legs"/>.</param>
    /// <returns>The ground there.</returns>
    ArcFooting Footing(int leg);

    /// <summary>Where a part of a leg is and how it is turned.</summary>
    /// <param name="partId">The part.</param>
    /// <returns>Where it starts and its turn; null for a part that is no upper or lower part of a leg.</returns>
    (Double3 Place, Quaternion Turn)? LegPart(int partId);

    /// <summary>Where it can stand near a place: on the piece of ground it is on or another it can walk around on, or else on any.</summary>
    /// <param name="place">The place, in world centimetres.</param>
    /// <param name="reach">How far from it, seen from above, in centimetres.</param>
    /// <returns>The place itself when it is on that ground, the nearest on it, or null when there is none.</returns>
    Double3? Standable(Double3 place, double reach);

    /// <summary>Puts it somewhere, standing.</summary>
    /// <param name="ground">The ground below its middle, in world centimetres.</param>
    /// <param name="yaw">Where it faces, in degrees.</param>
    void Place(Double3 ground, double yaw);

    /// <summary>Moves it on.</summary>
    /// <param name="seconds">For how long.</param>
    /// <param name="order">Where it is to go.</param>
    void Step(double seconds, ArcStrideOrder order);

    /// <summary>Stands it on what is left of its legs.</summary>
    /// <param name="attached">Whether a part is still on it, by its number.</param>
    void Break(Func<int, bool> attached);

    /// <summary>Lets it fall, once it is dead: its body drops and slides until it lies on the ground.</summary>
    /// <param name="seconds">For how long.</param>
    void Fall(double seconds);

    /// <summary>Lets a wreck that lies still fall on, when it lay on placed bodies that are gone.</summary>
    /// <param name="gone">The bodies, by index in the map's placements.</param>
    /// <returns>Whether it falls.</returns>
    bool DropFrom(IReadOnlyList<int> gone);
}

/// <summary>The body of an ARC that jumps.</summary>
internal interface IArcJumper : IArcRig
{
    /// <summary>Whether a jump into the air comes down on ground with room for it to walk on, with nothing in the way.</summary>
    /// <param name="plan">The jump.</param>
    /// <returns>Whether it does; always true where it knows no ways.</returns>
    bool Frees(ArcJumpPlan plan);

    /// <summary>Throws it into the air (<see cref="Fly"/>).</summary>
    /// <param name="plan">The jump.</param>
    void Jump(ArcJumpPlan plan);

    /// <summary>Moves it on through the air, until it is on the ground again: up, then down hard.</summary>
    /// <param name="seconds">For how long.</param>
    void Fly(double seconds);
}
