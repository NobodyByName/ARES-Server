using Ares.Common.Game.Skills;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The mines raiders put down as clients get them: what they are shown, who may disarm one and whom a burst hurts.</summary>
public sealed class PlayerMinesTests
{
    private const long Self = 42;
    private const long Other = 43;

    // Steps of 50 ms after which a hold has disarmed a mine, and one before that.
    private const int Disarmed = 50;
    private const int Holding = 20;

    [Fact]
    public void A_client_gets_a_mine_near_it_with_the_interaction_that_disarms_it()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        RaidMine far = Place(session, at, Other, session.Raid.GameData.Mines.CullDistance + 1000);
        RaidMine near = Place(session, at, Other);
        Run(session, ref frame, ref at, 8);

        ChannelBunch opened = Assert.Single(session.Sent, bunch => bunch.Opened && session.Raid.Channels.Mines.Contains(bunch.Channel));
        MineBunches bunches = session.Raid.MineBunches;
        Assert.Equal((0, 1), (Count(session, bunches.InteractionBunch(far, 0)), Count(session, bunches.InteractionBunch(near, 0))));
        Assert.Equal(opened.Channel, session.Sent.Last(bunch => Alike(bunch, bunches.InteractionBunch(near, 0))).Channel);
        Assert.Equal(1, Count(session, MineBunches.ComponentExportBunch(near.Index)));
    }

    [Theory]
    [InlineData(Self, false, false, true)]
    [InlineData(Self, false, true, true)]
    [InlineData(Other, false, false, false)]
    [InlineData(Other, false, true, true)]
    [InlineData(Other, true, false, false)]
    [InlineData(Other, true, true, false)]
    public void The_owner_and_foes_with_the_skill_disarm_a_mine_but_the_squad_does_not(long owner, bool squad, bool skilled, bool disarms)
    {
        ScriptedPlayer session = Ready(out uint frame, out double at, squad, skilled);
        RaidMine mine = Place(session, at, owner);
        Run(session, ref frame, ref at, 8);
        session.Sent.Clear();
        Press(session, ref frame, MineBunches.DisarmInteraction(mine.Index));
        Run(session, ref frame, ref at, Holding);
        Assert.Equal(MinePhase.Standing, session.Raid.Mines.All[mine.Index].Phase);
        Run(session, ref frame, ref at, Disarmed - Holding);

        RaidMine after = session.Raid.Mines.All[mine.Index];
        Assert.Equal(disarms ? MinePhase.Disarmed : MinePhase.Standing, after.Phase);
        Assert.Equal(disarms ? 1 : 0, Count(session, session.Raid.MineBunches.InteractionBunch(after with { Phase = MinePhase.Disarmed }, 0)));
        if (disarms)
        {
            Assert.Equal(LastInteractionEvent.Succeeded, session.Member.Motion!.Interaction?.Event);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Who_moves_or_goes_down_disarms_nothing(bool moves)
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        RaidMine mine = Place(session, at, Self);
        Run(session, ref frame, ref at, 8);
        Press(session, ref frame, MineBunches.DisarmInteraction(mine.Index));
        Run(session, ref frame, ref at, Holding);
        if (moves)
        {
            session.Input(frame, ++frame, position: session.Member.Spawn.Location, forward: PendulumInput.MovementAxisMaximum);
        }
        else
        {
            Assert.True(session.Member.Vitals.Down());
        }

        Run(session, ref frame, ref at, Disarmed);
        Assert.Equal(MinePhase.Standing, session.Raid.Mines.All[mine.Index].Phase);
        Assert.Equal(LastInteractionEvent.Failed, session.Member.Motion!.Interaction?.Event);
    }

    [Fact]
    public void A_mine_somebody_disarmed_before_shows_that_from_the_start()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        RaidMine mine = Place(session, at, Self);
        Assert.True(session.Raid.Mines.Disarm(mine.Index, Self, session.Raid.WorldSeconds(at)));
        Run(session, ref frame, ref at, 8);

        MineBunches bunches = session.Raid.MineBunches;
        Assert.Equal((0, 1), (Count(session, bunches.InteractionBunch(mine, 0)), Count(session, bunches.InteractionBunch(session.Raid.Mines.All[mine.Index], 0))));
    }

    [Fact]
    public void A_client_sees_a_mine_go_off_jump_and_burst_and_its_owner_is_hurt_too()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at);
        // Beside them: one below their feet would burst at once, on them.
        RaidMine mine = Place(session, at, Self, 300);
        Run(session, ref frame, ref at, 8);
        session.Sent.Clear();
        Assert.True(session.Raid.Mines.Hit(mine.Index, 1000, Self, session.Raid.WorldSeconds(at)));
        Run(session, ref frame, ref at, 1);
        MineBunches bunches = session.Raid.MineBunches;
        Assert.Equal((1, 0), (Count(session, bunches.TargetFoundBunch(0)), Moves(session)));

        Run(session, ref frame, ref at, 10);
        Assert.Equal(MinePhase.Flying, session.Raid.Mines.All[mine.Index].Phase);
        // It has flown for 0.4 s, and its movements are at least 0.1 s apart.
        Assert.InRange(Moves(session), 2, 4);
        Assert.True(session.Member.Vitals.IsFullHealth);

        Run(session, ref frame, ref at, 14);
        RaidMine burst = session.Raid.Mines.All[mine.Index];
        Assert.Equal(MinePhase.Burst, burst.Phase);
        Assert.Equal((1, 1), (Count(session, bunches.TargetFoundBunch(0)), Count(session, bunches.EndBunch(burst, 0))));
        Assert.Single(session.Sent, bunch => bunch.CloseReason == Bunches.Destroyed && session.Raid.Channels.Mines.Contains(bunch.Channel));
        Assert.False(session.Member.Vitals.IsFullHealth);
    }

    [Fact]
    public void A_bullet_that_hits_a_mine_sets_it_off()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at, armed: true);
        RaidMine mine = Place(session, at, Other);
        Run(session, ref frame, ref at, 8);
        Vector3D there = mine.Location;
        HitResult result = new()
        {
            BlockingHit = true,
            Location = there,
            ImpactPoint = there,
            TraceStart = there with { X = there.X - 500 },
            TraceEnd = there with { X = there.X + 500 },
        };
        BulletHit hit = new BulletHit(Self, FunctionNames.ServerHandleClientHitOnPawn, 1, BulletHitTarget.World, MineBunches.Guid(mine.Index), null, result, 19000, there, at)
            .FromHand(session.Raid);
        IBulletHitSink sink = session.Raid.BulletHits.Sink!;

        sink.Hit(hit with { Actor = MineBunches.Guid(mine.Index + 1) });
        sink.Hit(hit with { Shot = null });
        Assert.Equal(MinePhase.Standing, session.Raid.Mines.All[mine.Index].Phase);
        sink.Hit(hit);
        Assert.Equal(MinePhase.Triggered, session.Raid.Mines.All[mine.Index].Phase);
    }

    // A mine with a burst that hurts, beside the raider or this far from them, put down by one of the raiders.
    private static RaidMine Place(ScriptedPlayer session, double at, long owner, double ahead = 0)
    {
        JumpMineDefinition definition = TestGameData.Data.Items.JumpMines.First(mine => mine.Burst.Blast?.Damage is not null);
        Vector3D spawn = session.Member.Spawn.Location;
        Vector3D place = spawn with { X = spawn.X + ahead };
        uint pawn = checked((uint)(session.Raid.State.FindPlayer(owner)?.Pawn ?? 0));
        return session.Raid.Mines.Place(new RoundShooter(owner, pawn, 0, place, false), new PlacedMine(definition, new DeployPlacement(place, default), 0), session.Raid.WorldSeconds(at));
    }

    // A possessed player past the spawn-in effect, who may be in one squad with the other raider.
    private static ScriptedPlayer Ready(out uint frame, out double at, bool squad = false, bool skilled = false, bool armed = false)
    {
        Assert.SkipWhen(TestGameData.Data.Items.JumpMines.IsEmpty, "The game data has no mines.");
        SkillRank[] skills = skilled ? [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.MineDisarm))] : [];
        ScriptedPlayer session = new(loadout: (armed ? WeaponTests.WithWeapons() : InventoryTests.StandardLoadout()) with { Skills = skills }, party: squad ? [Self, Other] : null);
        session.Possess();
        if (squad)
        {
            new ScriptedPlayer(session, Other, reserved: true).Possess();
        }

        (frame, at) = session.Settle(30, 100);
        at += SpawnInEffect.Seconds;
        Run(session, ref frame, ref at, 8);
        return session;
    }

    private static void Run(ScriptedPlayer session, ref uint frame, ref double at, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(at += 0.05);
            frame += 3;
        }
    }

    private static void Press(ScriptedPlayer session, ref uint frame, ulong target)
    {
        session.Input(frame, frame + 3, target, target, session.Member.Spawn.Location);
        session.Input(frame + 3, frame + 4, position: session.Member.Spawn.Location);
        frame += 4;
    }

    // The places of a flying mine the client got.
    private static int Moves(ScriptedPlayer session) =>
        session.Sent.Count(bunch => bunch is { Sequence: null, CloseReason: null } && session.Raid.Channels.Mines.Contains(bunch.Channel));

    // Bunches the client got with this content, on whatever channel.
    private static int Count(ScriptedPlayer session, ChannelBunch expected) => session.Sent.Count(bunch => Alike(bunch, expected));

    private static bool Alike(ChannelBunch bunch, ChannelBunch expected) => bunch.PayloadBits == expected.PayloadBits
        && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);
}
