using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>What the body and the legs of a walking ARC do to players they run into.</summary>
public sealed class ArcBodyHitsTests
{
    private const ulong Bystander = 0x6161;

    public static TheoryData<string> Walkers => [.. new[] { Arcs.Leaper, Arcs.Bastion, Arcs.Bombardier, Arcs.Bully }.Select(arc => arc.Name)];

    [Theory]
    [MemberData(nameof(Walkers))]
    public void They_hurt_and_push_whom_they_run_into_and_leave_everyone_else_alone(string name)
    {
        ArcClass type = Arcs.Find(name)!;
        ArcBodyHit hits = HitsOf(type);
        WalkerYard yard = new(type, shutIn: false, WalkerYard.NeverCharges);
        yard.Run(1);

        // Far enough for it to walk past the others: a row of them right in its way, and one well beside it.
        yard.Player(15000);
        const int InItsWay = 7;
        for (int index = 0; index < InItsWay; index++)
        {
            Add(yard, Bystander + (ulong)index, 1200, (index * 100) - 300);
        }

        const ulong Beside = Bystander + InItsWay;
        Add(yard, Beside, 1200, 2500);
        yard.Fight();
        yard.Run(12);

        Assert.NotEmpty(yard.Bumps);
        Assert.DoesNotContain(yard.Bumps, bump => bump.Target is Beside or WalkerYard.Target);
        Assert.All(yard.Bumps, bump =>
        {
            Assert.Equal(hits.ImmuneSeconds, bump.ImmuneSeconds);
            Assert.InRange(Assert.Single(bump.Hit.Damage).Amount, 0, hits.Damage.Amount);
            Assert.InRange(bump.Impact.Z, WalkerYard.FloorHeight - 20, WalkerYard.FloorHeight + 220);
        });

        // Its feet swing faster than it walks, so some of it is fast enough to push, and to hurt where the game gives it any damage.
        Assert.Contains(yard.Bumps, bump => bump.Push.Strength != ForceMagnitude.None && bump.Push.Direction != default);
        Assert.Equal(hits.Damage.Amount > 0, yard.Bumps.Any(bump => bump.Hit.Damage[0].Amount > 0));
    }

    [Fact]
    public void One_that_stands_touches_players_without_hurting_them()
    {
        WalkerYard yard = new(Arcs.Bully, shutIn: false);
        _ = HitsOf(Arcs.Bully);

        // It notices none of them: it would turn to them.
        Assert.True(yard.Arcs.ForceAlertness(yard.Arc, new ArcForcedAlertness(ArcAiState.Idle, 0)));
        yard.Run(3);
        for (int ahead = -500; ahead <= 500; ahead += 50)
        {
            for (int aside = -400; aside <= 400; aside += 50)
            {
                Add(yard, Bystander, ahead, aside);
            }
        }

        yard.Run(2);
        Assert.NotEmpty(yard.Bumps);
        Assert.All(yard.Bumps, bump => Assert.Equal((true, ForceMagnitude.None), (bump.Hit.Damage[0].Amount < 0.5, bump.Push.Strength)));
    }

    [Theory]
    [MemberData(nameof(Walkers))]
    public void They_leave_a_player_who_stands_on_the_body_alone(string name)
    {
        ArcClass type = Arcs.Find(name)!;
        ArcBodyHit hits = HitsOf(type);
        int body = TestGameData.Raid.ArcBuilds[type].Walker!.Bodies[0].PartId;
        Double3 top = hits.Shapes.Where(shape => shape.BodyPartId == body).SelectMany(shape => shape.Points).Select(Double3.From).MaxBy(corner => corner.Z);
        WalkerYard yard = new(type, shutIn: false, WalkerYard.NeverCharges);
        yard.Run(1);
        yard.Player(15000);
        Add(yard, Bystander, 0, 0);
        yard.Fight();
        Vector3D from = yard.Pose.Location;
        for (int step = 0; step < 150; step++)
        {
            // Right on its highest corner, wherever that is now.
            ArcPose pose = yard.Pose;
            (double sine, double cosine) = Math.SinCos(pose.Yaw);
            yard.Players[1] = yard.Players[1] with
            {
                Location = new Vector3D(pose.Location.X + (top.X * cosine) - (top.Y * sine), pose.Location.Y + (top.X * sine) + (top.Y * cosine), pose.Location.Z + top.Z),
            };
            yard.Run(1.0 / 30);
        }

        Assert.True(ArcRoutes.Distance(from, yard.Pose.Location) > 300, "it walked");
        Assert.Empty(yard.Bumps);
    }

    [Fact]
    public void One_that_an_operator_carries_runs_into_nobody()
    {
        _ = HitsOf(Arcs.Bastion);
        WalkerYard yard = new(Arcs.Bastion, shutIn: false);
        yard.Run(1);
        yard.Player(15000);
        yard.Fight();
        yard.Run(5);
        double ahead = yard.Pose.Location.X - WalkerYard.Place.X;
        ArcLiftFlight flight = yard.Arcs.Lift(yard.Arc, new ArcLiftOrder(1000, 500, 0), yard.Now)!.Value;
        for (int along = -300; along <= 300; along += 100)
        {
            for (int aside = -300; aside <= 300; aside += 100)
            {
                Add(yard, Bystander, ahead + along, aside);
            }
        }

        yard.Run(flight.Seconds - 0.5);
        Assert.Empty(yard.Bumps);

        // Back on its legs it does again.
        yard.Run(5);
        Assert.NotEmpty(yard.Bumps);
    }

    [Fact]
    public void A_player_is_hit_once_however_many_touch_them_until_a_moment_passed()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        Vector3D place = new(0, 0, 300);
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Comet, place, default)!;
        ArcBumpLanding hit = new(arc, session.Player.AiTarget, place, place, new PlayerHit([new PlayerDamagePart(ArcDamageType.Blunt, 10)], Zone: null), Push.None, 0.7);

        Assert.Null(session.Raid.ApplyArcBump(hit with { Target = 0xdead }));
        Assert.NotNull(session.Raid.ApplyArcBump(hit));
        Assert.Null(session.Raid.ApplyArcBump(hit));
        session.Service(at + 0.4);
        Assert.Null(session.Raid.ApplyArcBump(hit));
        session.Service(at + 1);
        Assert.NotNull(session.Raid.ApplyArcBump(hit));

        // One too slow to hurt or push does not count, one that only pushes does.
        session.Service(at + 2);
        ArcBumpLanding slow = hit with { Hit = new PlayerHit([new PlayerDamagePart(ArcDamageType.Blunt, 0)], Zone: null) };
        Assert.Null(session.Raid.ApplyArcBump(slow));
        Assert.NotNull(session.Raid.ApplyArcBump(hit));
        session.Service(at + 3);
        Assert.Null(session.Raid.ApplyArcBump(slow with { Push = new Push(ForceMagnitude.Small, new Vector3D(1, 0, 0)) }));
        Assert.Null(session.Raid.ApplyArcBump(hit));
    }

    private static ArcBodyHit HitsOf(ArcClass type)
    {
        ArcBodyHit? hits = TestGameData.Raid.ArcBuilds[type].Walker?.BodyHit;
        Assert.SkipWhen(hits is null, "The game data was extracted before it had what the bodies of walking ARCs do");
        return hits;
    }

    private static void Add(WalkerYard yard, ulong target, double ahead, double aside) =>
        yard.Players.Add(new ArcSensedPlayer(target, new Vector3D(WalkerYard.Place.X + ahead, WalkerYard.Place.Y + aside, WalkerYard.FloorHeight), default, CharacterStance.Stand, false,
            LocoMode.Still, null)
        {
            Status = PlayerStateStatus.Alive,
        });
}
