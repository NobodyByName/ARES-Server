using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// The parts of one ARC that came off it (<see cref="ArcClass.Pieces"/>): a part broken off while the ARC lives falls from
/// where it sat, and when the ARC dies the others come off its wreck and fall apart from it. Each falls by itself until it
/// lies still, and the ARC's debris list says where it is.
/// </summary>
internal sealed class ArcPieces
{
    // How fast (cm/s) the parts of a wreck are thrown off it, out from its middle and up, and how fast they turn (radians per second).
    private const double ThrownOut = 250;
    private const double ThrownUp = 100;
    private const double ThrownSpin = 2;

    private readonly IReadOnlyList<ArcPiece> _pieces;
    private readonly CollisionWorld? _collision;
    private readonly List<(ArcPiece Piece, ArcFallingPiece? Body)> _brokenOff = [];
    private readonly List<(ArcPiece Piece, ArcFallingPiece? Body)> _fromWreck = [];

    /// <summary>The pieces of an ARC still whole.</summary>
    /// <param name="pieces">The parts that can come off it.</param>
    /// <param name="collision">The map's collision, or null to fall through everything.</param>
    public ArcPieces(IReadOnlyList<ArcPiece> pieces, CollisionWorld? collision) => (_pieces, _collision) = (pieces, collision);

    /// <summary>The debris entries of the parts broken off before the ARC died, in the order they broke.</summary>
    public IReadOnlyList<ArcDebrisEntry> BrokenOff => Entries(_brokenOff);

    /// <summary>The debris entries of the parts that came off its wreck.</summary>
    public IReadOnlyList<ArcDebrisEntry> FromWreck => Entries(_fromWreck);

    /// <summary>Whether any of the parts that came off is still falling.</summary>
    public bool Moving => _brokenOff.Exists(static piece => piece.Body is { AtRest: false }) || _fromWreck.Exists(static piece => piece.Body is { AtRest: false });

    /// <summary>Breaks a part off a living ARC: it drops from where it sits.</summary>
    /// <param name="partId">The part.</param>
    /// <param name="pose">Where the ARC is and how it moves.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public void Break(int partId, ArcPose pose, double now)
    {
        if (_pieces.FirstOrDefault(part => part.PartId == partId) is { } piece && !Off(partId))
        {
            _brokenOff.Add((piece, piece.Body is { } body ? new ArcFallingPiece(body, pose, default, default, _collision, now) : null));
        }
    }

    /// <summary>Takes a dead ARC apart: every part still on it that goes with the wreck comes off.</summary>
    /// <param name="pose">Where the ARC is and how it moves.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public void FallApart(ArcPose pose, double now)
    {
        Quaternion frame = ArcFallingPiece.Orientation(pose);
        foreach (ArcPiece piece in _pieces.Where(piece => piece.WithWreck && !Off(piece.PartId) && !(piece.Carries is { } carried && Off(carried))))
        {
            if (piece.Body is not { } body)
            {
                _fromWreck.Add((piece, null));
                continue;
            }

            Double3 outward = ArcHoverMath.SafeNormal2D(ArcHoverMath.Rotate(frame, Double3.From(body.Offset)));
            Double3 thrown = (outward * ThrownOut) + new Double3(0, 0, ThrownUp);
            Double3 spin = Double3.Cross(ArcHoverMath.Up, outward) * ThrownSpin;
            _fromWreck.Add((piece, new ArcFallingPiece(body, pose, thrown, spin, _collision, now)));
        }
    }

    /// <summary>Moves the pieces on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>Whether any of them was still falling.</returns>
    public bool Advance(double now)
    {
        bool moved = false;
        foreach ((_, ArcFallingPiece? body) in _brokenOff.Concat(_fromWreck))
        {
            moved |= body?.Advance(now) == true;
        }

        return moved;
    }

    /// <summary>Lets the pieces fall again that lay on placed bodies that are gone.</summary>
    /// <param name="gone">The bodies, by index in the map's placements.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>Whether any of them falls.</returns>
    public bool DropFrom(IReadOnlyList<int> gone, double now)
    {
        bool falls = false;
        foreach ((_, ArcFallingPiece? body) in _brokenOff.Concat(_fromWreck))
        {
            falls |= body?.DropFrom(gone, now) == true;
        }

        return falls;
    }

    private bool Off(int partId) => _brokenOff.Concat(_fromWreck).Any(piece => piece.Piece.PartId == partId);

    // A part without a body is named with no place, no turn and no state.
    private static ArcDebrisEntry[] Entries(List<(ArcPiece Piece, ArcFallingPiece? Body)> pieces) =>
        [.. pieces.Select(piece => piece.Body?.Entry(piece.Piece.PartId)
            ?? new ArcDebrisEntry(ArcDebrisEntry.RotationField.Default, default, ArcDebrisEntry.OfPart(piece.Piece.PartId), 0))];
}

/// <summary>
/// One part falling by itself: a ball around the part's middle under gravity that slides and rubs along what it hits, its
/// turning dying down on the ground, until it lies still.
/// </summary>
internal sealed class ArcFallingPiece
{
    private const double StepSeconds = 1.0 / 60;
    private const int MaxStepsPerAdvance = 30;
    private const double ToDegrees = 180 / Math.PI;

    // How fast (per second) its turning dies down while it touches something.
    private const double SpinLoss = 5;

    // It lies still once it touched something slower than this (cm/s) for this long (seconds), or fell for the last time.
    private const double RestSpeed = 10;
    private const double RestSeconds = 0.5;
    private const double MostSeconds = 20;

    private readonly CollisionWorld? _collision;
    private readonly ArcRigidBody _body;
    private readonly Double3 _center;
    private readonly double _radius;
    private double _clock;
    private double _fallen;
    private double _resting;

    /// <summary>Lets a part go from where it sits on an ARC.</summary>
    /// <param name="part">The part's body.</param>
    /// <param name="pose">Where the ARC is and how it moves; the part keeps that movement.</param>
    /// <param name="thrown">The velocity it is thrown off with, in cm/s.</param>
    /// <param name="spin">How it is set turning, in radians per second.</param>
    /// <param name="collision">The map's collision, or null to fall through everything.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    public ArcFallingPiece(ArcPieceBody part, ArcPose pose, Double3 thrown, Double3 spin, CollisionWorld? collision, double now)
    {
        Quaternion frame = Orientation(pose);
        Quaternion orientation = ArcHoverMath.Normalize(ArcHoverMath.Multiply(frame, part.Rotation));
        (_center, _radius, _collision, _clock) = (Double3.From(part.Center), part.Radius, collision, now);
        Double3 at = Double3.From(pose.Location) + ArcHoverMath.Rotate(frame, Double3.From(part.Offset)) + ArcHoverMath.Rotate(orientation, _center);
        double inertia = 0.4 * _radius * _radius;
        _body = new ArcRigidBody(1, new Vector3D(inertia, inertia, inertia), 0, 0, ArcHoverTuning.GravityZ, at.ToVector3D(), orientation)
        {
            Velocity = (Double3.From(pose.Velocity) + thrown).ToVector3D(),
            AngularVelocity = (Double3.From(pose.AngularVelocity) + spin).ToVector3D(),
        };
    }

    /// <summary>Whether it lies still.</summary>
    public bool AtRest => _resting >= RestSeconds || _fallen >= MostSeconds;

    /// <summary>Where the part is, by its own origin, in world centimetres.</summary>
    public Vector3D Location => (Double3.From(_body.Position) - ArcHoverMath.Rotate(_body.Orientation, _center)).ToVector3D();

    /// <summary>How the part is turned.</summary>
    public Quaternion Turned => _body.Orientation;

    /// <summary>An ARC's orientation in a pose.</summary>
    /// <param name="pose">The pose.</param>
    public static Quaternion Orientation(ArcPose pose) =>
        ArcHoverMath.FromRotator(new Rotator(pose.Pitch * ToDegrees, pose.Yaw * ToDegrees, pose.Roll * ToDegrees));

    /// <summary>Its debris entry now.</summary>
    /// <param name="partId">The part.</param>
    public ArcDebrisEntry Entry(int partId)
    {
        Quaternion turn = Turned;
        return new ArcDebrisEntry(PendulumRotations.FromComponents(turn.X, turn.Y, turn.Z, turn.W, ArcDebrisEntry.RotationField), Location,
            ArcDebrisEntry.OfPart(partId), ArcDebrisEntry.WreckState);
    }

    /// <summary>Lets it fall again, when it lies still and lay on placed bodies that are gone.</summary>
    /// <param name="gone">The bodies, by index in the map's placements.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>Whether it falls.</returns>
    public bool DropFrom(IReadOnlyList<int> gone, double now)
    {
        if (!AtRest || !ArcSliding.LayOn(_collision, gone, _body.PositionVector, _body.PositionVector, _radius))
        {
            return false;
        }

        (_fallen, _resting, _clock) = (0, 0, now);
        return true;
    }

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>Whether it was still falling.</returns>
    public bool Advance(double now)
    {
        if (AtRest)
        {
            return false;
        }

        for (int step = 0; step < MaxStepsPerAdvance && !AtRest && _clock + StepSeconds <= now; step++)
        {
            _clock += StepSeconds;
            Step();
        }

        return true;
    }

    private void Step()
    {
        Double3 before = Double3.From(_body.Position);
        _body.Step(StepSeconds);
        _fallen += StepSeconds;
        bool touching = Collide(before);
        if (touching)
        {
            _body.AngularVelocity = (Double3.From(_body.AngularVelocity) * (1 - (SpinLoss * StepSeconds))).ToVector3D();
        }

        _resting = touching && Double3.From(_body.Velocity).Length() < RestSpeed ? _resting + StepSeconds : 0;
    }

    // Takes back what of the step's move went into the world, and the velocity into what it touched, with friction.
    private bool Collide(Double3 before)
    {
        Double3 at = before;
        Double3 velocity = Double3.From(_body.Velocity);
        if (_collision is null || !ArcSliding.Move(_collision, _radius, ref at, Double3.From(_body.Position) - before, ref velocity))
        {
            return false;
        }

        _body.Position = at.ToVector3D();
        _body.Velocity = velocity.ToVector3D();
        return true;
    }
}
