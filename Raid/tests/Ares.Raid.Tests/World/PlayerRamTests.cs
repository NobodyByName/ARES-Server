using System.Numerics;
using Ares.Raid.Tests.World.Movement;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>What a raider with the Bull Rush skill runs into, and what that does to it.</summary>
public sealed class PlayerRamTests
{
    private static readonly Vector3D s_ahead = new(1, 0, 0);

    /// <summary>Without the ram's data no raider has the skill, so that no client rams where the raid does not.</summary>
    [Fact]
    public void A_raid_applies_the_skill_when_its_data_holds_the_ram()
    {
        Assert.Contains(GameNames.SkillTags.BullRush, AppliedSkills.Tags);
        bool holds = TestGameData.Data.Movement.Ram is not null;
        Assert.Equal(holds, TestGameData.Raid.Skills.Contains(PlayerSkillTests.Skill(GameNames.SkillTags.BullRush)));
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.BullRush))] });
        Assert.Equal(holds, SkilledCharacter.Movement(session.Member.Skills).BullRush);
    }

    [Theory]
    [InlineData(40, true)]
    [InlineData(60, true)]
    [InlineData(300, false)]
    public void A_ram_hits_the_raider_in_front_of_it_once_it_is_close(double beyond, bool hits)
    {
        ScriptedPlayer session = Session(out Vector3D spawn);
        ScriptedPlayer other = Joined(session, spawn with { X = spawn.X + 60 + beyond });

        RamImpact? impact = session.Raid.MeleeHits.Rammed(session.Member, new RamSweep(spawn, s_ahead, 800, PawnBlackboard.TickSeconds));
        Assert.Equal(hits ? other.Player.AiTarget : null, impact?.Player);
        // Not one behind, and never the raider who rams.
        Assert.Null(session.Raid.MeleeHits.Rammed(session.Member, new RamSweep(spawn, new Vector3D(-1, 0, 0), 800, PawnBlackboard.TickSeconds)));
        if (impact is not { } hit)
        {
            return;
        }

        Assert.Null(hit.Arc);
        Assert.Equal(1, hit.Direction.X, 1e-3);
    }

    [Fact]
    public void Of_a_raider_and_an_arc_the_nearer_one_is_hit()
    {
        ScriptedPlayer session = Session(out Vector3D spawn);
        Joined(session, spawn with { X = spawn.X + 130 });
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Wasp, spawn with { X = spawn.X + 70, Z = spawn.Z + 90 }, default)!;
        RamImpact impact = Assert.NotNull(session.Raid.MeleeHits.Rammed(session.Member, new RamSweep(spawn, s_ahead, 800, PawnBlackboard.TickSeconds)));
        Assert.Equal((arc.Index, 0UL), (impact.Arc, impact.Player));
    }

    [Fact]
    public void A_ram_pushes_a_squadmate_once_without_hurting_them()
    {
        ScriptedPlayer session = Rushing(out Vector3D spawn, out uint frame, out double at);
        // Past what a sprint needs to get out of its burst.
        ScriptedPlayer other = Joined(session, spawn with { X = spawn.X + 3000 });
        List<Push> pushes = [];
        CharacterState? hit = Rush(session, ref frame, ref at, () => session.Channels.SimulatedCharacter!.Value.Position.X > spawn.X + 2700,
            () => pushes.Add(other.Member.TakePush()));

        RamState ram = Assert.NotNull(Assert.NotNull(hit).Ram);
        Assert.Equal((RamReaction.Success, other.Player.AiTarget), (ram.Reaction, ram.Impact!.Value.Player));
        Push push = Assert.Single(pushes, taken => taken.HasLevel);
        Assert.Equal(ram.Weak ? ForceMagnitude.Small : ForceMagnitude.Medium, push.Strength);
        Assert.True(push.Direction.X > 0.9);
        Assert.Equal(0, other.Member.Hits.End);
        Assert.Null(session.Channels.SimulatedCharacter!.Value.Ram);
    }

    [Fact]
    public void An_arc_that_is_rammed_turns_on_the_raider_and_takes_no_damage()
    {
        ScriptedPlayer session = Rushing(out Vector3D spawn, out uint frame, out double at);
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Turret, spawn with { X = spawn.X + 3000 }, default)!;
        ArcHealth health = session.Raid.Arcs.Health(arc)!;
        double full = health.Health.Sum();
        CharacterState? hit = Rush(session, ref frame, ref at, () => session.Channels.SimulatedCharacter!.Value.Position.X > spawn.X + 2700, static () => { });
        Assert.Equal(arc.Index, Assert.NotNull(hit).Ram!.Value.Impact!.Value.Arc);
        Assert.Equal((full, session.Player.AiTarget), (health.Health.Sum(), session.Raid.Arcs.Target(arc)));
    }

    // Sprints on, presses for the ram on the first tick the condition holds, and returns the first state that hit something.
    private static CharacterState? Rush(ScriptedPlayer session, ref uint frame, ref double at, Func<bool> press, Action served)
    {
        CharacterState? hit = null;
        uint? pressed = null;
        for (int tick = 0; tick < 300 && (pressed is null || frame < pressed + 90); tick++)
        {
            CharacterState state = session.Channels.SimulatedCharacter!.Value;
            hit ??= state.Ram?.Impact is null ? null : state;
            bool now = pressed is null && press();
            pressed ??= now ? frame : null;
            session.Input(frame, frame + 1, position: session.NextPosition, weaponFlags: now ? 1UL << WeaponBashProtocol.SkillDownBit : 0, forward: 126, buttons: MovementButtons.Sprint);
            session.Service(at);
            served();
            (frame, at) = (frame + 1, at + PawnBlackboard.TickSeconds);
        }

        Assert.True(pressed is not null, $"stopped at {session.Channels.SimulatedCharacter!.Value.Position.X}");
        return hit;
    }

    // A raider with the skill and empty hands on a wide floor, ready to run.
    private static ScriptedPlayer Rushing(out Vector3D spawn, out uint frame, out double at)
    {
        Assert.SkipWhen(TestGameData.Data.Movement.Ram is null, "This game data holds no ram.");
        ScriptedPlayer session = Session(out spawn);
        (frame, at) = session.Settle(30, 100, spawn);
        RaidInventory inventory = session.Member.Inventory;
        session.Equip(frame + 1, session.Player.HeldItems[inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.UnarmedSlot]!.Id], 1);
        return session;
    }

    private static ScriptedPlayer Session(out Vector3D spawn)
    {
        spawn = new ScriptedPlayer().Member.Spawn.Location;
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.BullRush))] },
            collision: ScriptedClient.Map((spawn with { Z = spawn.Z - 11 }, new Vector3(9000, 9000, 10))));
        session.Possess();
        return session;
    }

    private static ScriptedPlayer Joined(ScriptedPlayer host, Vector3D feet)
    {
        ScriptedPlayer other = new(host, 43);
        other.Possess();
        other.Settle(30, 100, feet);
        return other;
    }
}
