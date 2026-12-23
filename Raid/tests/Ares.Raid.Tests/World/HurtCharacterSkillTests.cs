using Ares.Common.Game.Players;
using Ares.Common.Game.Skills;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Skills;

namespace Ares.Raid.Tests.World;

/// <summary>The skills that act once a character was hurt, or was left alone for a while after it.</summary>
public sealed class HurtCharacterSkillTests
{
    private const double Start = 10;
    private const double Quiet = CriticalHealthRegeneration.CooldownAfterDamageSeconds;
    private const double BoostQuiet = StaminaParameters.DamageBoostCooldownSeconds;

    private readonly double[] _clock = [Start];
    private readonly PlayerVitals _vitals;

    public HurtCharacterSkillTests() =>
        _vitals = new PlayerVitals(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage with { Lethal = true },
            new RaidInventory(TestGameData.Items, InventoryTests.StandardLoadout()), TestGameData.Data.PlayerDowned, PlayerDownedSettings.Default, () => _clock[0]);

    [Fact]
    public void A_hit_gives_stamina_and_the_next_one_only_after_a_while_without_damage()
    {
        DamageStaminaBoost boost = new(_vitals, 25);
        Assert.Equal(0, boost.Take());
        Hurt(Start, 5);
        Assert.Equal(25, boost.Take());
        Assert.Equal(0, boost.Take());

        // Every hit starts the wait again, also one that gives nothing.
        Hurt(Start + BoostQuiet - 1, 5);
        Hurt(Start + BoostQuiet + 1, 5);
        Assert.Equal(0, boost.Take());
        Hurt(Start + (2 * BoostQuiet) + 1, 5);
        Assert.Equal(25, boost.Take());
    }

    [Fact]
    public void Low_health_comes_back_after_a_while_without_damage_up_to_the_ceiling()
    {
        HealthRegeneration regeneration = new(_vitals);
        Hurt(Start, _vitals.MaxHealth - 37.5);
        regeneration.Advance(Start + Quiet - 0.01);
        Assert.Equal((37.5, false), (_vitals.Health, regeneration.IsRunning));

        // The first health comes at once, the next a second later each.
        regeneration.Advance(Start + Quiet);
        Assert.Equal((38.5, true), (_vitals.Health, regeneration.IsRunning));
        regeneration.Advance(Start + Quiet + 0.9);
        Assert.Equal(38.5, _vitals.Health);
        regeneration.Advance(Start + Quiet + 1);
        Assert.Equal(39.5, _vitals.Health);
        regeneration.Advance(Start + Quiet + 60);
        Assert.Equal((40.5, false), (_vitals.Health, regeneration.IsRunning));
    }

    [Fact]
    public void Health_at_the_ceiling_does_not_come_back()
    {
        HealthRegeneration regeneration = new(_vitals);
        Hurt(Start, _vitals.MaxHealth - CriticalHealthRegeneration.Ceiling);
        regeneration.Advance(Start + Quiet + 10);
        Assert.Equal((CriticalHealthRegeneration.Ceiling, false), (_vitals.Health, regeneration.IsRunning));
    }

    [Fact]
    public void Damage_ends_the_regeneration_and_starts_the_wait_again()
    {
        HealthRegeneration regeneration = new(_vitals);
        Hurt(Start, _vitals.MaxHealth - 20);
        regeneration.Advance(Start + Quiet);
        const double Again = Start + Quiet + 0.5;
        Hurt(Again, 1);
        double left = _vitals.Health;
        Assert.False(regeneration.IsRunning);
        regeneration.Advance(Again + Quiet - 0.01);
        Assert.Equal(left, _vitals.Health);
        regeneration.Advance(Again + Quiet);
        Assert.Equal(left + 1, _vitals.Health);
    }

    [Fact]
    public void A_downed_character_regenerates_nothing_and_a_revived_one_after_a_shorter_wait()
    {
        HealthRegeneration regeneration = new(_vitals);
        Hurt(Start, _vitals.MaxHealth);
        Assert.Equal(PlayerStateStatus.Dbno, _vitals.Status);
        regeneration.Advance(Start + Quiet + 5);
        Assert.Equal((0, false), (_vitals.Health, regeneration.IsRunning));

        const double Revived = Start + 8;
        _clock[0] = Revived;
        Assert.True(_vitals.Revive());
        double health = _vitals.Health;
        regeneration.Advance(Revived + CriticalHealthRegeneration.CooldownAfterReviveSeconds - 0.01);
        Assert.Equal(health, _vitals.Health);
        regeneration.Advance(Revived + CriticalHealthRegeneration.CooldownAfterReviveSeconds);
        Assert.Equal(health + 1, _vitals.Health);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void In_a_raid_only_a_raider_with_the_skills_gets_stamina_from_a_hit_and_health_back(bool skilled)
    {
        CharacterSkillDefinition boost = PlayerSkillTests.Skill(GameNames.SkillTags.DamageStaminaBoost);
        SkillRank[] skills = skilled ? [PlayerSkillTests.Highest(boost), PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.HealthRegeneration))] : [];
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 240 && Stamina() > 70; step++)
        {
            Move(MovementButtons.Sprint);
        }

        float before = Stamina();
        Assert.InRange(before, 50, 70);
        double full = session.Member.Vitals.Health;
        session.Member.Vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, full - 20, ArmorZone.Body));
        Assert.Equal(20, session.Member.Vitals.Health, 6);
        Move(MovementButtons.None);
        Move(MovementButtons.None);
        // At most one step of the drain or the recharge falls on these ticks.
        Assert.Equal(before + (skilled ? boost.LevelValues[^1] : 0), Stamina(), 2.5);

        session.Raid.Tick(at + Quiet - 1);
        Assert.Equal(20, session.Member.Vitals.Health, 6);
        session.Raid.Tick(at + Quiet + 1);
        Assert.Equal(skilled, session.Member.Vitals.Health > 20);
        return;

        float Stamina() => session.Channels.SimulatedCharacter!.Value.Stamina.Stamina;

        void Move(MovementButtons buttons)
        {
            session.Input(frame, frame + 1, position: session.Member.Spawn.Location, forward: 126, buttons: buttons);
            frame++;
            session.Service(at += PawnBlackboard.TickSeconds);
        }
    }

    private void Hurt(double at, double damage)
    {
        _clock[0] = at;
        _vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, damage, ArmorZone.Body));
    }
}
