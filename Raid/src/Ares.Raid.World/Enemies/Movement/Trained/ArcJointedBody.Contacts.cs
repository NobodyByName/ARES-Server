using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>What a part of an ARC touched during a tick.</summary>
/// <param name="Touching">Whether it touched anything.</param>
/// <param name="Push">How hard it was pushed out of it (kg·cm/s).</param>
/// <param name="Place">Where, in the world.</param>
internal record struct ArcTouch(bool Touching, Double3 Push, Double3 Place);

/// <summary>What the parts of the ARC touch, and how it holds them.</summary>
internal sealed partial class ArcJointedBody
{
    private const int MostContacts = 128;

    // The friction of its feet, and by a guess of every other part, on any ground.
    private const double Friction = 0.8;

    // Surfaces this much farther away than a part gets in a tick are found too, in centimetres.
    private const double Reach = 8;
    private const double MostReach = 200;

    // A corner this far over a surface can touch it during the step.
    private const double Near = 10;

    // Corners this little higher than the lowest one carry the part too, when they are this far from it.
    private const double Level = 4;
    private const double Apart = 3;

    // The share of how deep a part is in a surface that it is pushed out in a step, and the fastest it is pushed out.
    private const double Lift = 0.2;
    private const double MostLift = 150;

    private const int MostSweeps = 24;

    // Pushes that change no speed by more than this, in cm/s, are done.
    private const double Settled = 0.05;

    private readonly (ArcFeeler Feeler, Double3 Point, Double3 Normal)[] _planes;
    private readonly Contact[] _contacts = new Contact[MostContacts];
    private readonly ArcTouch[] _touches;
    private int _planeCount;
    private int _contactCount;

    /// <summary>What each body touched during the last tick.</summary>
    public ReadOnlySpan<ArcTouch> Touches => _touches;

    /// <summary>Finds the surfaces around every part that it can reach during a tick.</summary>
    private void FindSurfaces(double seconds)
    {
        _planeCount = 0;
        foreach (ArcFeeler feeler in _frame.Feelers)
        {
            if (!Has(feeler.Body))
            {
                continue;
            }

            Double3 from = _places[feeler.Body] + ArcHoverMath.Rotate(_turns[feeler.Body], feeler.From);
            Double3 to = _places[feeler.Body] + ArcHoverMath.Rotate(_turns[feeler.Body], feeler.To);
            double reach = Math.Min(Reach + (SpeedAt(feeler.Body, (from + to) * 0.5).Length() * seconds * 1.5), MostReach);
            foreach (SurfacePlane surface in _surroundings.Near(from, to, feeler.Radius, reach))
            {
                _planes[_planeCount++] = (feeler, Double3.From(surface.Point), Double3.From(surface.Normal));
            }
        }
    }

    /// <summary>Whether a body has not broken off.</summary>
    /// <param name="body">The body.</param>
    /// <returns>Whether it is there.</returns>
    public bool Has(int body) => body == 0 || (ArcWalkerFrame.IsLower(body) ? Limbs[ArcWalkerFrame.LimbOf(body)].HasLower : Limbs[ArcWalkerFrame.LimbOf(body)].HasUpper);

    /// <summary>How fast a place on a body moves.</summary>
    /// <param name="body">The body.</param>
    /// <param name="place">The place, in the world.</param>
    /// <returns>The speed, in cm/s.</returns>
    public Double3 SpeedAt(int body, Double3 place)
    {
        Double3 speed = Velocity + Double3.Cross(Spin, place - Place);
        if (body == 0)
        {
            return speed;
        }

        int limb = ArcWalkerFrame.LimbOf(body);
        speed += Double3.Cross(Limbs[limb].HipRate, place - _places[ArcWalkerFrame.UpperOf(limb)]);
        return ArcWalkerFrame.IsLower(body) ? speed + Double3.Cross(Limbs[limb].KneeAxis * Limbs[limb].KneeRate, place - _places[body]) : speed;
    }

    /// <summary>Finds the corners of the parts that touch the surfaces: up to three that carry a part on each.</summary>
    private void FindContacts(double seconds)
    {
        _contactCount = 0;
        for (int index = 0; index < _planeCount; index++)
        {
            ((int body, _, _, _, Double3[] corners), Double3 point, Double3 normal) = _planes[index];
            Double3 down = ArcHoverMath.RotateInverse(_turns[body], normal);
            double height = Double3.Dot(_places[body] - point, normal);
            (int first, double low) = (0, double.MaxValue);
            for (int corner = 0; corner < corners.Length; corner++)
            {
                double at = Double3.Dot(corners[corner], down);
                if (at < low)
                {
                    (first, low) = (corner, at);
                }
            }

            if (low + height > Near)
            {
                continue;
            }

            AddContact(body, corners[first], point, normal, seconds);
            int second = Farthest(corners, down, low + Level, corners[first], default);
            if (second < 0)
            {
                continue;
            }

            AddContact(body, corners[second], point, normal, seconds);
            int third = Farthest(corners, down, low + Level, corners[first], (corners[second] - corners[first]).Normalized());
            if (third >= 0)
            {
                AddContact(body, corners[third], point, normal, seconds);
            }
        }
    }

    // The low corner farthest from another one, or from a line through it; -1 when none is far enough.
    private static int Farthest(Double3[] corners, Double3 down, double most, Double3 from, Double3 along)
    {
        (int farthest, double far) = (-1, Apart * Apart);
        for (int corner = 0; corner < corners.Length; corner++)
        {
            if (Double3.Dot(corners[corner], down) >= most)
            {
                continue;
            }

            Double3 away = corners[corner] - from;
            away -= along * Double3.Dot(away, along);
            if (away.LengthSquared() > far)
            {
                (farthest, far) = (corner, away.LengthSquared());
            }
        }

        return farthest;
    }

    private void AddContact(int body, Double3 corner, Double3 point, Double3 normal, double seconds)
    {
        if (_contactCount == MostContacts)
        {
            return;
        }

        Double3 place = _places[body] + ArcHoverMath.Rotate(_turns[body], corner);
        double gap = Double3.Dot(place - point, normal);
        Double3 side = Double3.Cross(Math.Abs(normal.X) < 0.7 ? new Double3(1, 0, 0) : new Double3(0, 1, 0), normal).Normalized();
        ref Contact contact = ref _contacts[_contactCount++];
        contact = new Contact
        {
            Body = body,
            Limb = ArcWalkerFrame.LimbOf(body),
            Place = place,
            Away = gap > 0 ? gap / seconds : Math.Max(gap * Lift / seconds, -MostLift),
        };
        contact.Out.Way = normal;
        contact.Side.Way = side;
        contact.Front.Way = Double3.Cross(normal, side);
    }

    /// <summary>
    /// Pushes the parts that touch something until none goes into it and none slides that is held. Each push changes the speeds
    /// of the body and of the part's own leg; the other legs follow the body.
    /// </summary>
    /// <param name="along">How fast the body moves without any push.</param>
    /// <param name="around">How fast it turns.</param>
    /// <returns>The body's speeds with the pushes.</returns>
    private (Double3 Along, Double3 Around) Push(Double3 along, Double3 around)
    {
        Span<Contact> contacts = _contacts.AsSpan(0, _contactCount);
        foreach (ref Contact contact in contacts)
        {
            Prepare(ref contact, ref contact.Out, ref along, ref around);
            Prepare(ref contact, ref contact.Side, ref along, ref around);
            Prepare(ref contact, ref contact.Front, ref along, ref around);
        }

        return Sweep(along, around);
    }

    /// <summary>
    /// Lets go of the speed at which parts are pushed out of what they are in. That moves them once but is no speed they keep:
    /// a foot would jump off the ground again and again.
    /// </summary>
    /// <returns>Whether any part was pushed out.</returns>
    private bool Loosen()
    {
        bool loosened = false;
        foreach (ref Contact contact in _contacts.AsSpan(0, _contactCount))
        {
            if (contact.Away >= 0)
            {
                continue;
            }

            loosened |= contact.Out.Strength > 0;
            contact.Away = 0;
        }

        return loosened;
    }

    private (Double3 Along, Double3 Around) Sweep(Double3 along, Double3 around)
    {
        Span<Contact> contacts = _contacts.AsSpan(0, _contactCount);
        for (int sweep = 0; sweep < MostSweeps; sweep++)
        {
            double most = 0;
            foreach (ref Contact contact in contacts)
            {
                ArcLimb? limb = contact.Limb < 0 ? null : Limbs[contact.Limb];
                ref Row normal = ref contact.Out;
                double before = normal.Strength;
                normal.Strength = Math.Max(0, before - ((normal.Speed(along, around, limb) + contact.Away) * normal.Ease));
                double change = normal.Strength - before;
                if (change != 0)
                {
                    normal.Push(change, ref along, ref around, limb);
                    most = Math.Max(most, Math.Abs(change) / normal.Ease);
                }

                ref Row side = ref contact.Side;
                ref Row front = ref contact.Front;
                if (normal.Strength == 0 && side.Strength == 0 && front.Strength == 0)
                {
                    continue;
                }

                double sideways = side.Strength - (side.Speed(along, around, limb) * side.Ease);
                double forward = front.Strength - (front.Speed(along, around, limb) * front.Ease);
                double pull = Math.Sqrt((sideways * sideways) + (forward * forward));
                if (pull > Friction * normal.Strength)
                {
                    double held = Friction * normal.Strength / pull;
                    (sideways, forward) = (sideways * held, forward * held);
                }

                (double sideChange, double frontChange) = (sideways - side.Strength, forward - front.Strength);
                (side.Strength, front.Strength) = (sideways, forward);
                side.Push(sideChange, ref along, ref around, limb);
                front.Push(frontChange, ref along, ref around, limb);
                most = Math.Max(most, Math.Max(Math.Abs(sideChange) / side.Ease, Math.Abs(frontChange) / front.Ease));
            }

            if (most < Settled)
            {
                break;
            }
        }

        return (along, around);
    }

    // Works out what a push along a row does. It starts with what the last pass over the same step ended with.
    private void Prepare(ref Contact contact, ref Row row, ref Double3 along, ref Double3 around)
    {
        (row.Along, row.Around) = (row.Way, Double3.Cross(contact.Place - Place, row.Way));
        ArcLimb? limb = contact.Limb < 0 ? null : Limbs[contact.Limb];
        double ease = 0;
        if (limb is not null)
        {
            row.Hip = Double3.Cross(contact.Place - _places[ArcWalkerFrame.UpperOf(contact.Limb)], row.Way);
            row.Knee = ArcWalkerFrame.IsLower(contact.Body) ? Double3.Dot(limb.KneeAxis, Double3.Cross(contact.Place - _places[contact.Body], row.Way)) : 0;
            (row.HipGain, row.KneeGain) = limb.Gained(row.Hip, row.Knee);
            (Double3 carriedAlong, Double3 carriedAround) = limb.Carried(row.Hip, row.Knee);
            row.Along -= carriedAlong;
            row.Around -= carriedAround;
            ease = Double3.Dot(row.Hip, row.HipGain) + (row.Knee * row.KneeGain);
        }

        (row.AlongGain, row.AroundGain) = Divide(row.Along, row.Around);
        row.Ease = 1 / (ease + Double3.Dot(row.Along, row.AlongGain) + Double3.Dot(row.Around, row.AroundGain));
        if (row.Strength != 0)
        {
            row.Push(row.Strength, ref along, ref around, limb);
        }
    }

    // Adds what the step pushed to what the tick pushed. Places are summed by strength, from the body's place at that moment.
    private void KeepTouches()
    {
        foreach (ref Contact contact in _contacts.AsSpan(0, _contactCount))
        {
            double strength = contact.Out.Strength;
            if (strength <= 0)
            {
                continue;
            }

            ref ArcTouch touch = ref _touches[contact.Body];
            double before = touch.Push.Length();
            touch.Push += contact.Out.Way * strength;
            touch.Place = touch.Touching ? touch.Place + ((contact.Place - touch.Place) * (strength / (before + strength))) : contact.Place;
            touch.Touching = true;
        }
    }

    /// <summary>A corner of a part that touches a surface.</summary>
    private struct Contact
    {
        public int Body;
        public int Limb;
        public Double3 Place;
        public double Away;
        public Row Out;
        public Row Side;
        public Row Front;
    }

    /// <summary>One way a corner is pushed: how fast it goes that way for each speed of the body and its leg, and what a push does to them.</summary>
    private struct Row
    {
        public Double3 Way;
        public Double3 Along;
        public Double3 Around;
        public Double3 Hip;
        public double Knee;
        public Double3 AlongGain;
        public Double3 AroundGain;
        public Double3 HipGain;
        public double KneeGain;
        public double Ease;
        public double Strength;

        public readonly double Speed(Double3 along, Double3 around, ArcLimb? limb)
        {
            double speed = Double3.Dot(Along, along) + Double3.Dot(Around, around);
            return limb is null ? speed : speed + Double3.Dot(Hip, limb.FreeHip) + (Knee * limb.FreeKnee);
        }

        public readonly void Push(double strength, ref Double3 along, ref Double3 around, ArcLimb? limb)
        {
            along += AlongGain * strength;
            around += AroundGain * strength;
            if (limb is null)
            {
                return;
            }

            limb.FreeHip += HipGain * strength;
            limb.FreeKnee += KneeGain * strength;
        }
    }
}
