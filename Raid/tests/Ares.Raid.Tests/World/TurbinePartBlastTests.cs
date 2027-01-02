using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Enemies.Movement.Floating;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Which parts of a Turbine an explosion hurts, and how its moving parts follow its legs and spinner.</summary>
public sealed class TurbinePartBlastTests
{
    private const int FramePart = TurbineArc.FramePartId;
    private const int SpinnerPart = TurbineArc.SpinnerPartId;
    private const int CorePart = 2;
    private const int Side0UpperPlate = 18;
    private const int Side0UpperLeg = 22;
    private const int Side0LegPlate = 23;
    private const int Side0LowerLeg = 26;
    private const int Side2UpperLeg = 48;
    private const int Side2LowerLeg = 52;
    private const int PartCount = 70;

    private static readonly Vector3D s_origin = new(0, 0, 2000);

    [Fact]
    public void Leg_swings_out_when_landed_and_stays_folded_in_air()
    {
        (ArcFloating floating, ArcHull hull) = Create(withSurfacePoints: true);
        Double3 inAirUpper = hull.Middle(Side0UpperLeg)!.Value;
        Double3 inAirLower = hull.Middle(Side0LowerLeg)!.Value;
        double inAirUpperRadial = double.Hypot(inAirUpper.X - s_origin.X, inAirUpper.Y - s_origin.Y);
        double inAirLowerRadial = double.Hypot(inAirLower.X - s_origin.X, inAirLower.Y - s_origin.Y);

        floating.Floater.Sink();
        Double3 landedUpper = hull.Middle(Side0UpperLeg)!.Value;
        Double3 landedLower = hull.Middle(Side0LowerLeg)!.Value;
        double landedUpperRadial = double.Hypot(landedUpper.X - s_origin.X, landedUpper.Y - s_origin.Y);
        double landedLowerRadial = double.Hypot(landedLower.X - s_origin.X, landedLower.Y - s_origin.Y);

        Assert.True(landedUpperRadial > inAirUpperRadial + 50);
        Assert.True(landedLowerRadial > inAirLowerRadial + 200);
        Assert.True(landedLower.Z > inAirLower.Z || landedLowerRadial > landedUpperRadial);
    }

    [Fact]
    public void Spinner_turns_attached_core_surface_points_over_time()
    {
        (ArcFloating floating, ArcHull hull) = Create(withSurfacePoints: true);
        floating.Spin(0, static _ => 1);
        Double3 atZero = hull.Surface(CorePart)[0];

        // Turbine spinner runs at 0.5 cycles/second: 0.5 s is a quarter turn (90 degrees).
        floating.Spin(0.5, static _ => 1);
        Double3 atQuarter = hull.Surface(CorePart)[0];

        double offsetZeroX = atZero.X - s_origin.X;
        double offsetZeroY = atZero.Y - s_origin.Y;
        double offsetQuarterX = atQuarter.X - s_origin.X;
        double offsetQuarterY = atQuarter.Y - s_origin.Y;
        Assert.InRange(offsetQuarterX, -offsetZeroY - 1, -offsetZeroY + 1);
        Assert.InRange(offsetQuarterY, offsetZeroX - 1, offsetZeroX + 1);
        Assert.InRange(atQuarter.Z, atZero.Z - 0.1, atZero.Z + 0.1);
    }

    [Fact]
    public void Heavy_fuze_at_one_leg_hurts_that_leg_and_nearby_plate_not_opposite_leg()
    {
        (ArcFloating floating, ArcHull hull) = Create(withSurfacePoints: true);
        floating.Floater.Sink();
        Vector3D blastOrigin = hull.Middle(Side0LegPlate)!.Value.ToVector3D();
        ArcExplosion grenade = HeavyFuze();
        ArcBlast blast = new(null, PlayerStartCapsule.Group);

        IReadOnlyList<double> shares = blast.PartShares(grenade, blastOrigin, hull, PartCount, arcs: 1);

        Assert.True(shares[Side0LegPlate] > 0);
        Assert.True(shares[Side0UpperLeg] > 0);
        Assert.Equal(0, shares[Side2UpperLeg]);
        Assert.Equal(0, shares[Side2LowerLeg]);
        Assert.InRange(shares.Sum(), 0.5, 2.3);
    }

    [Fact]
    public void Repeated_heavy_fuze_grenades_at_one_leg_bring_turbine_down()
    {
        ArcDamageModel model = TurbineModel();
        double[] health = [.. model.Parts.Select(static part => part.MaxHealth)];
        (ArcFloating floating, ArcHull hull) = Create(withSurfacePoints: true, attached: part => health[part] > 0);
        floating.Floater.Sink();
        Vector3D blastOrigin = hull.Middle(Side0LegPlate)!.Value.ToVector3D();
        ArcExplosion grenade = HeavyFuze();
        ArcBlast blast = new(null, PlayerStartCapsule.Group);
        ArcDamageRules damageRules = ShippedContent.Value.ArcDamage;

        int grenades = 0;
        while (health[FramePart] > 0 && grenades < 50)
        {
            grenades++;
            IReadOnlyList<double> shares = blast.PartShares(grenade, blastOrigin, hull, PartCount, arcs: 1);
            ArcDamageOutcome outcome = ArcExplosionRules.Damage(damageRules, model, health, grenade.Damage, shares);
            outcome.ApplyTo(health);
        }

        Assert.True(health[FramePart] <= 0);
        Assert.InRange(grenades, 2, 49);
    }

    [Fact]
    public void ArcWalkers_accepts_landing_arc_without_feet()
    {
        ArcWalker walker = TurbineWalker(withSurfacePoints: true);
        ArcDamageModel model = TurbineModel();
        Dictionary<string, ArcDamageModel> models = new(StringComparer.Ordinal) { [model.ArcClass] = model };

        ArcWalkers walkers = new([walker], models);

        Assert.Same(walker, walkers.ByClass[model.ArcClass]);
    }

    [Fact]
    public void Without_surface_points_turbine_hull_falls_back_to_part_middle()
    {
        (ArcFloating _, ArcHull hull) = Create(withSurfacePoints: false);

        IReadOnlyList<Double3> points = hull.Surface(Side0LegPlate);

        Double3 point = Assert.Single(points);
        Assert.Equal(hull.Middle(Side0LegPlate)!.Value, point);
    }

    private static (ArcFloating Floating, ArcHull Hull) Create(bool withSurfacePoints, Func<int, bool>? attached = null)
    {
        ArcFloatingProfile profile = new(
            BodyRadius: 220,
            Mass: 5000,
            StandHeight: 650,
            StartHeight: 2000,
            Drift: new ArcDrift(300, 350, 5, 200, 400, 1.5, 400),
            Turn: new ArcSlowTurn(10, 15, 25, 2),
            Lean: new ArcFloatLean(0.85, 8, 4, 0.5, 2, 4),
            Roam: new ArcFloatRoam(2000, 500, 1500, 2500, 1000, 400, 5, 1500, 45),
            Landing: new ArcLandingProfile(1, 1000, 500, 200, 6, 300, 800, 200, 1.5, 0.5, 25, 15, 2, []),
            Takeoff: new ArcTakeoffProfile(20, 400, 5, 3, 2000, 300, []));
        ArcFloating floating = new(profile, Arcs.Turbine.Landing!, Arcs.Turbine.WreckBody, s_origin, 0, null, 42);
        ArcHull hull = new(TurbineWalker(withSurfacePoints), floating, attached ?? (static _ => true), static () => default);
        return (floating, hull);
    }

    private static ArcExplosion HeavyFuze()
    {
        ArcAttackDamage damage = new(ArcDamageType.Explosive, 80);
        FloatCurveKey[] falloff =
        [
            new(0, 1f, CurveInterpolation.Linear, 0, 0),
            new(750, 0.1f, CurveInterpolation.Linear, 0, 0),
        ];
        BlastArea area = new(string.Empty, 750, falloff, Occluded: false);
        return new ArcExplosion(0, "Heavy Fuze Grenade", [], 0, false, "", 0, 0, "", 0, "", [damage], area, []);
    }

    private static ArcWalker TurbineWalker(bool withSurfacePoints)
    {
        ArcJointFrame frame = new(default, new Vector3D(1, 0, 0), new Vector3D(0, 1, 0));
        ArcLandingLegShape shape = Arcs.Turbine.Landing!.LegShape;
        ArcWalkerBody[] bodies =
        [
            new(FramePart, "Root", null, Quaternion.Identity, null),
            new(SpinnerPart, "Spinner", new ArcWalkerJoint(FramePart, frame, frame with { Location = new Vector3D(0, 0, 90) }, 0, 0, 0), Quaternion.Identity, null),
            LegBody(Side0UpperLeg, "Leg0_Upper", FramePart, shape.HipRadius, shape.HipHeight, 0),
            LegBody(Side0LowerLeg, "Leg0_Lower", Side0UpperLeg, 0, -400, 0),
            LegBody(Side2UpperLeg, "Leg2_Upper", FramePart, shape.HipRadius, shape.HipHeight, 180),
            LegBody(Side2LowerLeg, "Leg2_Lower", Side2UpperLeg, 0, -400, 180),
        ];

        ArcBodyShape[] shapes =
        [
            new(FramePart, FramePart, Box(220, 220, 200, new Vector3D(0, 0, 0))),
            new(SpinnerPart, SpinnerPart, Box(160, 160, 60, new Vector3D(0, 0, 0))),
            new(CorePart, SpinnerPart, Box(35, 35, 35, new Vector3D(150, 0, 0))),
            new(Side0UpperPlate, FramePart, Box(60, 90, 90, new Vector3D(340, 0, 150))),
            new(Side0UpperLeg, Side0UpperLeg, Box(45, 45, 200, new Vector3D(0, 0, -200))),
            new(Side0LegPlate, Side0UpperLeg, Box(30, 80, 110, new Vector3D(55, 0, -180))),
            new(Side0LowerLeg, Side0LowerLeg, Box(35, 35, 200, new Vector3D(0, 0, -200))),
            new(Side2UpperLeg, Side2UpperLeg, Box(45, 45, 200, new Vector3D(0, 0, -200))),
            new(Side2LowerLeg, Side2LowerLeg, Box(35, 35, 200, new Vector3D(0, 0, -200))),
        ];

        ArcSurfacePoints[] surfaces = withSurfacePoints
            ?
            [
                new ArcSurfacePoints(FramePart, FramePart, [new Vector3D(220, 0, 0), new Vector3D(-220, 0, 0), new Vector3D(0, 220, 0), new Vector3D(0, -220, 0)]),
                new ArcSurfacePoints(CorePart, SpinnerPart, [new Vector3D(150, 0, 0), new Vector3D(185, 0, 0)]),
                new ArcSurfacePoints(Side0UpperPlate, FramePart, [new Vector3D(400, 0, 150), new Vector3D(340, 60, 150)]),
                new ArcSurfacePoints(Side0UpperLeg, Side0UpperLeg, [new Vector3D(45, 0, -200), new Vector3D(0, 0, -350)]),
                new ArcSurfacePoints(Side0LegPlate, Side0UpperLeg, [new Vector3D(85, 0, -180), new Vector3D(85, 40, -180), new Vector3D(85, -40, -180)]),
                new ArcSurfacePoints(Side0LowerLeg, Side0LowerLeg, [new Vector3D(35, 0, -200), new Vector3D(0, 0, -350)]),
                new ArcSurfacePoints(Side2UpperLeg, Side2UpperLeg, [new Vector3D(-45, 0, -200)]),
                new ArcSurfacePoints(Side2LowerLeg, Side2LowerLeg, [new Vector3D(-35, 0, -200)]),
            ]
            : [];

        return new ArcWalker(TurbineArc.Class.Class.Class, bodies)
        {
            Shapes = shapes,
            SurfacePoints = surfaces,
        };
    }

    private static ArcWalkerBody LegBody(int partId, string bone, int parentId, double radius, double height, double yawDegrees)
    {
        double yaw = yawDegrees * Math.PI / 180;
        Vector3D offset = new(Math.Cos(yaw) * radius, Math.Sin(yaw) * radius, height);
        ArcJointFrame child = new(default, new Vector3D(1, 0, 0), new Vector3D(0, 1, 0));
        ArcJointFrame parent = new(offset, new Vector3D(1, 0, 0), new Vector3D(0, 1, 0));
        return new ArcWalkerBody(partId, bone, new ArcWalkerJoint(parentId, child, parent, 0, 0, 0), Quaternion.Identity, null);
    }

    private static Vector3D[] Box(double halfX, double halfY, double halfZ, Vector3D center) =>
    [
        new(center.X - halfX, center.Y - halfY, center.Z - halfZ),
        new(center.X + halfX, center.Y - halfY, center.Z - halfZ),
        new(center.X - halfX, center.Y + halfY, center.Z - halfZ),
        new(center.X + halfX, center.Y + halfY, center.Z - halfZ),
        new(center.X - halfX, center.Y - halfY, center.Z + halfZ),
        new(center.X + halfX, center.Y - halfY, center.Z + halfZ),
        new(center.X - halfX, center.Y + halfY, center.Z + halfZ),
        new(center.X + halfX, center.Y + halfY, center.Z + halfZ),
    ];

    private static ArcDamageModel TurbineModel()
    {
        List<ArcDamagePart> parts = [];
        for (int part = 0; part < PartCount; part++)
        {
            string bone = part switch
            {
                FramePart => "Root",
                SpinnerPart => "Spinner",
                Side0UpperLeg => "Leg0_Upper",
                Side0LowerLeg => "Leg0_Lower",
                Side2UpperLeg => "Leg2_Upper",
                Side2LowerLeg => "Leg2_Lower",
                _ => $"Part_{part}",
            };
            int parent = part switch
            {
                FramePart => -1,
                CorePart => SpinnerPart,
                Side0LegPlate or Side0LowerLeg => Side0UpperLeg,
                Side2LowerLeg => Side2UpperLeg,
                _ => FramePart,
            };
            double maxHealth = part switch
            {
                FramePart => 400,
                Side0UpperLeg or Side0LowerLeg or Side2UpperLeg or Side2LowerLeg => 500,
                Side0LegPlate or Side0UpperPlate => 300,
                _ => 200,
            };
            ArcResistanceGroup group = part switch
            {
                CorePart => ArcResistanceGroup.Critical,
                Side0LegPlate or Side0UpperPlate => ArcResistanceGroup.Armor,
                _ => ArcResistanceGroup.Normal,
            };
            parts.Add(new ArcDamagePart(part, bone, [], group, parent, maxHealth, false, false, part == CorePart, false));
        }

        return new ArcDamageModel(TurbineArc.Class.Class.Class, FramePart, parts, [new ArcHealthGroup([FramePart], -1, 1)], [], CanFly: false);
    }
}
