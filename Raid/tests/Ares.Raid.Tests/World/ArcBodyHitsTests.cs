using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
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

        // One too slow to hurt still counts.
        session.Service(at + 2);
        Assert.Null(session.Raid.ApplyArcBump(hit with { Hit = new PlayerHit([new PlayerDamagePart(ArcDamageType.Blunt, 0)], Zone: null) }));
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
