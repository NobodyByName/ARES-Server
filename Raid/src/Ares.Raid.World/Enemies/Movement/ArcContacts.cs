using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>A movement whose ARC other ARCs can push (<see cref="ArcFlight"/>, <see cref="ArcHitFlight"/>).</summary>
internal interface IArcPushable
{
    /// <summary>The centre of its body now, in world centimetres.</summary>
    Double3 Center { get; }

    /// <summary>How it moves now, in cm/s.</summary>
    Double3 Motion { get; }

    /// <summary>Whether it lies still until something hits it hard enough.</summary>
    bool Asleep { get; }

    /// <summary>Moves it aside, as far as the map lets it.</summary>
    /// <param name="by">Which way and how far, in centimetres.</param>
    /// <returns>How far it moved.</returns>
    Double3 Shift(Double3 by);

    /// <summary>Changes its velocity at once.</summary>
    /// <param name="change">The change, in cm/s.</param>
    /// <param name="knocked">Whether the push counts as a hit, after which it needs time to calm down.</param>
    void Push(Double3 change, bool knocked);

    /// <summary>How well its surface grips another ARC's, as a share of what presses them together; 0 when it does not spin.</summary>
    double Friction => 0;

    /// <summary>How its surface moves on one side because it spins, in cm/s.</summary>
    /// <param name="side">The side, seen from its centre (unit length).</param>
    /// <returns>The speed.</returns>
    Double3 Surface(Double3 side) => default;

    /// <summary>A push on its surface, square to that side: it changes its velocity and its spin at once.</summary>
    /// <param name="side">The side, seen from its centre (unit length).</param>
    /// <param name="change">The change of its velocity, in cm/s.</param>
    void Rub(Double3 side, Double3 change) => Push(change, false);
}

/// <summary>An ARC's body among the other ARCs (<see cref="ArcContacts"/>), kept from tick to tick.</summary>
/// <param name="index">The ARC's index.</param>
/// <param name="profile">How it moves.</param>
internal sealed class ArcContactBody(int index, IArcMovement profile)
{
    private bool _placed;

    /// <summary>The ARC's index.</summary>
    public int Index { get; } = index;

    /// <summary>How it meets other ARCs.</summary>
    public ArcContactProfile Profile { get; } = profile.Contact;

    /// <summary>How it gives way to other ARCs while it steers.</summary>
    public ArcAvoidance Avoidance { get; } = new(profile.Contact, profile.BodyRadius);

    /// <summary>One over its mass, in kilograms.</summary>
    public double InverseMass { get; } = 1 / profile.Mass;

    /// <summary>Its idle speed, in cm/s.</summary>
    public double Cruise { get; } = profile.IdleSpeed;

    /// <summary>Its movement now, or null while it hangs still where it was placed.</summary>
    public IArcPushable? Mover { get; private set; }

    /// <summary>Whether it steers itself, so that it can give way.</summary>
    public bool Steers { get; private set; }

    /// <summary>Whether a push can knock it off its idle movement.</summary>
    public bool Idle { get; private set; }

    /// <summary>Where it was when its contacts were last resolved.</summary>
    public Double3 From { get; private set; }

    /// <summary>Where it is now.</summary>
    public Double3 At { get; private set; }

    /// <summary>How it moves now, in cm/s.</summary>
    public Double3 Velocity { get; private set; }

    /// <summary>Whether it lies still until something hits it hard enough.</summary>
    public bool Asleep { get; private set; }

    /// <summary>Whether it touched another ARC this tick.</summary>
    public bool Touched { get; private set; }

    /// <summary>The largest change of its velocity by a contact this tick, in cm/s.</summary>
    public double Bump { get; private set; }

    /// <summary>The way that contact pushed it (unit length).</summary>
    public Double3 BumpNormal { get; private set; }

    /// <summary>The ARC that contact was with.</summary>
    public int BumpedBy { get; private set; }

    /// <summary>Takes its state from its movement.</summary>
    /// <param name="mover">Its movement, or null while it hangs still.</param>
    /// <param name="still">Where it hangs while it has no movement.</param>
    /// <param name="steers">Whether it steers itself.</param>
    /// <param name="idle">Whether a push can knock it off its movement.</param>
    public void Read(IArcPushable? mover, Double3 still, bool steers, bool idle)
    {
        (Mover, Steers, Idle) = (mover, steers, idle);
        (At, Velocity, Asleep) = mover is null ? (still, default, false) : (mover.Center, mover.Motion, mover.Asleep);
        if (!_placed)
        {
            (From, _placed) = (At, true);
        }

        (Touched, Bump) = (false, 0);
    }

    /// <summary>Goes on with another movement, one that a contact started.</summary>
    /// <param name="mover">The movement.</param>
    public void Become(IArcPushable mover)
    {
        (Mover, Idle, Steers) = (mover, false, false);
        (At, Velocity, Asleep) = (mover.Center, mover.Motion, mover.Asleep);
    }

    /// <summary>Ends a tick: its next contacts are looked for from where it is now.</summary>
    public void Settle() => From = At;

    /// <summary>Notes a contact.</summary>
    /// <param name="other">The other ARC's index.</param>
    /// <param name="normal">The way the contact pushes it (unit length).</param>
    /// <param name="change">The change of its velocity, in cm/s.</param>
    public void Touch(int other, Double3 normal, double change)
    {
        Touched = true;
        if (change > Bump)
        {
            (Bump, BumpNormal, BumpedBy) = (change, normal, other);
        }
    }

    /// <summary>Moves it aside, as far as the map lets it.</summary>
    /// <param name="by">Which way and how far, in centimetres.</param>
    /// <returns>How far it moved.</returns>
    public Double3 Shift(Double3 by)
    {
        Double3 moved = Mover?.Shift(by) ?? default;
        (At, Asleep) = (At + moved, Mover is { Asleep: true });
        return moved;
    }

    /// <summary>Changes its velocity at once.</summary>
    /// <param name="change">The change, in cm/s.</param>
    /// <param name="knocked">Whether the push counts as a hit.</param>
    public void Push(Double3 change, bool knocked)
    {
        Mover?.Push(change, knocked);
        (Velocity, Asleep) = (Velocity + change, Mover is { Asleep: true });
    }

    /// <summary>Pushes its surface on one side, which also spins it if it can.</summary>
    /// <param name="side">The side, seen from its centre (unit length).</param>
    /// <param name="change">The change of its velocity, in cm/s.</param>
    public void Rub(Double3 side, Double3 change)
    {
        Mover?.Rub(side, change);
        (Velocity, Asleep) = (Velocity + change, Mover is { Asleep: true });
    }
}

/// <summary>
/// The contacts between ARCs. Each ARC's body is a sphere (<see cref="ArcContactProfile.Radius"/>). Once all have moved,
/// each two whose ways since the last time crossed, however fast, are put their radii apart on the side they came from,
/// the lighter one moving more and neither into the map, and part with an impulse along the line between them; those whose
/// surface grips also drag and spin each other where they touch. The pairs
/// are resolved in the order of their ARCs, a few times over, so the outcome depends on nothing but where they are. It
/// finds the pairs by sorting the bodies along one axis, so ARCs far apart cost next to nothing.
/// </summary>
internal sealed class ArcContacts
{
    // Times it goes over the pairs, so that ARCs in a cluster make room for each other.
    private const int Passes = 8;

    // Overlap it leaves (centimetres).
    private const double Slack = 0.01;

    // Room around each body for the shifts of one tick (centimetres).
    private const double ShiftRoom = 100;

    // Two that meet slower than this (cm/s) do not bounce, and it takes this much to move one asleep.
    private const double RestingSpeed = 50;

    private readonly List<Box> _boxes = [];
    private readonly List<(int First, int Second)> _pairs = [];

    /// <summary>Tells each ARC that gives way of the ARCs it could meet soon.</summary>
    /// <param name="bodies">The ARCs' bodies, by index.</param>
    public void LookOut(List<ArcContactBody> bodies)
    {
        _boxes.Clear();
        bool any = false;
        for (int i = 0; i < bodies.Count; i++)
        {
            ArcContactBody body = bodies[i];
            body.Avoidance.Clear();
            any |= Avoids(body);
            double reach = body.Profile.Clearance + body.Avoidance.LookAhead(Math.Max(body.Velocity.Length(), body.Steers ? body.Cruise : 0));
            Double3 room = new(reach, reach, reach);
            _boxes.Add(new Box(i, body.At - room, body.At + room));
        }

        if (!any)
        {
            return;
        }

        foreach ((int first, int second) in Pairs())
        {
            (ArcContactBody a, ArcContactBody b) = (bodies[first], bodies[second]);
            double reach = a.Profile.Clearance + b.Profile.Clearance;
            if (Avoids(a))
            {
                a.Avoidance.Add(new ArcNeighbour(b.At, b.Velocity, reach));
            }

            if (Avoids(b))
            {
                b.Avoidance.Add(new ArcNeighbour(a.At, a.Velocity, reach));
            }
        }
    }

    /// <summary>Resolves the contacts between ARCs that have moved.</summary>
    /// <param name="bodies">The ARCs' bodies, by index.</param>
    /// <param name="knock">Starts the physical movement of an ARC that hangs still or is knocked off its idle movement.</param>
    public void Resolve(List<ArcContactBody> bodies, Action<ArcContactBody> knock)
    {
        _boxes.Clear();
        for (int i = 0; i < bodies.Count; i++)
        {
            ArcContactBody body = bodies[i];
            double reach = body.Profile.Radius + ShiftRoom;
            Double3 room = new(reach, reach, reach);
            _boxes.Add(new Box(i, Double3.Min(body.From, body.At) - room, Double3.Max(body.From, body.At) + room));
        }

        List<(int First, int Second)> pairs = Pairs();
        bool touching = pairs.Count > 0;
        for (int pass = 0; pass < Passes && touching; pass++)
        {
            touching = false;
            foreach ((int first, int second) in pairs)
            {
                touching |= Separate(bodies[first], bodies[second], knock);
            }
        }

        foreach (ArcContactBody body in bodies)
        {
            body.Settle();
        }
    }

    private static bool Avoids(ArcContactBody body) => body is { Steers: true, Avoidance.Enabled: true };

    // The pairs of bodies whose boxes overlap, in the order of their indices.
    private List<(int First, int Second)> Pairs()
    {
        _pairs.Clear();
        _boxes.Sort(static (left, right) => left.Min.X.CompareTo(right.Min.X) is var order and not 0 ? order : left.Body.CompareTo(right.Body));
        for (int i = 0; i < _boxes.Count; i++)
        {
            Box box = _boxes[i];
            for (int j = i + 1; j < _boxes.Count && _boxes[j].Min.X <= box.Max.X; j++)
            {
                Box other = _boxes[j];
                if (box.Min.Y <= other.Max.Y && other.Min.Y <= box.Max.Y && box.Min.Z <= other.Max.Z && other.Min.Z <= box.Max.Z)
                {
                    _pairs.Add((Math.Min(box.Body, other.Body), Math.Max(box.Body, other.Body)));
                }
            }
        }

        _pairs.Sort();
        return _pairs;
    }

    // Puts two bodies their radii apart when they touch, and lets them part; false when they do not touch.
    private static bool Separate(ArcContactBody a, ArcContactBody b, Action<ArcContactBody> knock)
    {
        if ((a.Asleep && b.Asleep) || Contact(a, b) is not { } contact)
        {
            return false;
        }

        (Double3 normal, double overlap) = contact;
        double approach = -Double3.Dot(a.Velocity - b.Velocity, normal);
        // One asleep holds still against anything gentle, such as what rests on it.
        double massA = a.Asleep && approach < RestingSpeed ? 0 : a.InverseMass;
        double massB = b.Asleep && approach < RestingSpeed ? 0 : b.InverseMass;
        double bounce = approach > RestingSpeed ? (a.Profile.Bounciness + b.Profile.Bounciness) / 2 : 0;
        double impulse = Math.Max(0, approach) * (1 + bounce) / (massA + massB);
        Bump(a, b, normal, impulse * massA, knock);
        Bump(b, a, -normal, impulse * massB, knock);
        if (approach > RestingSpeed)
        {
            Rub(a, b, normal, impulse);
        }

        // What one cannot give because of the map, the other makes up for.
        double shareA = massA / (massA + massB);
        double left = overlap - Moved(a, normal, overlap * shareA);
        left -= Moved(b, -normal, left);
        _ = Moved(a, normal, left);
        return true;
    }

    private static double Moved(ArcContactBody body, Double3 normal, double distance) => distance > Slack ? Double3.Dot(body.Shift(normal * distance), normal) : 0;

    private static void Bump(ArcContactBody body, ArcContactBody other, Double3 normal, double change, Action<ArcContactBody> knock)
    {
        bool knocked = change >= body.Profile.KnockSpeed;
        if (body.Mover is null || (knocked && body.Idle))
        {
            knock(body);
        }

        body.Touch(other.Index, normal, change);
        if (change > 0)
        {
            body.Push(normal * change, knocked);
        }
    }

    // Two that bump into each other rub where they touch: each drags the other's surface along, as far as they grip.
    private static void Rub(ArcContactBody a, ArcContactBody b, Double3 normal, double impulse)
    {
        (double gripA, double gripB) = (a.Mover?.Friction ?? 0, b.Mover?.Friction ?? 0);
        if (gripA + gripB <= 0)
        {
            return;
        }

        Double3 slip = a.Velocity + (a.Mover?.Surface(-normal) ?? default) - b.Velocity - (b.Mover?.Surface(normal) ?? default);
        slip -= normal * Double3.Dot(slip, normal);
        double speed = slip.Length();
        if (speed < 1)
        {
            return;
        }

        // A solid ball's surface gives way more easily than its centre: by one and five halves of what the push does.
        double give = (a.InverseMass * (gripA > 0 ? 3.5 : 1)) + (b.InverseMass * (gripB > 0 ? 3.5 : 1));
        Double3 push = slip * (Math.Min(impulse * (gripA + gripB) / 2, speed / give) / speed);
        a.Rub(-normal, -push * a.InverseMass);
        b.Rub(normal, push * b.InverseMass);
    }

    // Where two bodies touch: the direction from the second to the first and how far they still have to part along it, or
    // null when they do not touch. Of two that were apart it is where their ways first bring them together.
    private static (Double3 Normal, double Overlap)? Contact(ArcContactBody a, ArcContactBody b)
    {
        double reach = a.Profile.Radius + b.Profile.Radius;
        Double3 before = a.From - b.From;
        Double3 now = a.At - b.At;
        Double3 normal;
        if (before.Length() >= reach - Slack)
        {
            Double3 travel = now - before;
            double squared = travel.LengthSquared();
            double toward = Double3.Dot(before, travel);
            double root = (toward * toward) - (squared * (before.LengthSquared() - (reach * reach)));
            if (squared < 1e-12 || toward >= 0 || root <= 0)
            {
                return null;
            }

            double share = Math.Max(0, (-toward - Math.Sqrt(root)) / squared);
            if (share > 1)
            {
                return null;
            }

            normal = ArcHoverMath.SafeNormal(before + (travel * share));
        }
        else
        {
            // They overlap already: they part the way they lie, or the way they came from when they moved through each other.
            normal = ArcHoverMath.SafeNormal(Double3.Dot(now, before) < 0 ? before : now);
            normal = normal == default ? Apart(a.Index, b.Index) : normal;
        }

        // One balanced on top of another slides off to a side.
        if (Math.Abs(normal.Z) > 0.9999)
        {
            normal = ArcHoverMath.SafeNormal(normal + (Apart(a.Index, b.Index) * 0.02));
        }

        double overlap = reach - Double3.Dot(now, normal);
        return overlap > Slack ? (normal, overlap) : null;
    }

    // A level direction for two bodies on the same spot, by their indices.
    private static Double3 Apart(int first, int second)
    {
        double angle = ((first * 31) + second) * 2.399963;
        return new Double3(Math.Cos(angle), Math.Sin(angle), 0);
    }

    private readonly record struct Box(int Body, Double3 Min, Double3 Max);
}
