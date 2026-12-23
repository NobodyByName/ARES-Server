using Ares.Common.Game;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Skills;
using Ares.Raid.Tests.World.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>A raider slowed by the shield they wear, as their own client is shown it and as the server moves them.</summary>
public sealed class ShieldSlowdownTests
{
    private const uint Start = 100;

    [Fact]
    public void A_shield_slows_by_its_own_factors_or_a_share_of_them()
    {
        Assert.Equal(ShieldSlowdown.None, ShieldSlowdown.Of(null));
        Assert.Equal(ShieldSlowdown.None, ShieldSlowdown.Of(Shield(40)));
        Assert.Equal(new ShieldSlowdown(0.95f, 0.95f), ShieldSlowdown.Of(Shield(70)));
        Assert.Equal(new ShieldSlowdown(0.9f, 0.9f), ShieldSlowdown.Of(Shield(90)));
        Assert.Equal(new ShieldSlowdown(0.95f, 0.95f), ShieldSlowdown.Of(Shield(90), 0.5));
        Assert.Equal(ShieldSlowdown.None, ShieldSlowdown.Of(Shield(90), 0));
    }

    [Fact]
    public void A_heavy_shield_slows_running_and_sprinting_but_not_walking_or_crouching()
    {
        ShieldSlowdown shield = ShieldSlowdown.Of(Shield(90));
        MovementModifiers slowed = MovementModifiers.From(MovementModifierInput.Default with { Attributes = shield.Slow(SpeedAttributes.Default) });
        MovementModifiers free = MovementModifiers.Default;
        Assert.Equal(free.ArmedRunSpeed * 0.9f, slowed.ArmedRunSpeed, 3);
        Assert.Equal(free.ArmedSprintSpeed * 0.9f, slowed.ArmedSprintSpeed, 3);
        Assert.Equal((free.WalkingSpeed, free.CrouchSpeed, free.AimingSpeed), (slowed.WalkingSpeed, slowed.CrouchSpeed, slowed.AimingSpeed));

        PlayerMovement movement = new(TestGameData.Data, TestGameData.Dam, Start, default, 0);
        movement.SetShield(Start + 1, shield);
        InputHistory history = new();
        for (uint frame = Start; frame < Start + 60; frame++)
        {
            PlayerMovementTests.Send(history, 0, frame + 2, _ => (PendulumInput.MovementAxisMaximum, MovementButtons.None, 0));
            movement.Advance(history, armed: false);
        }

        // The state holds whole velocities.
        Assert.Equal(GroundMovementParameters.Unarmed.MaximumSpeed * 0.9f, movement.Latest.Velocity.X, 0.51);
        PlayerMovement copy = movement.Copy();
        movement.SetShield(movement.Frame + 1, ShieldSlowdown.None);
        Assert.Equal(ShieldSlowdown.None, movement.ShieldAt(movement.Frame + 1));
        Assert.Equal(shield, copy.ShieldAt(movement.Frame + 1));
    }

    [Fact]
    public void The_client_is_shown_the_slowdown_while_the_shield_is_worn()
    {
        ScriptedPlayer session = Wearing(70, out uint frame, out double at);
        ShieldSlowdown medium = ShieldSlowdown.Of(Shield(70));
        Assert.Equal([(medium.Run, medium.Sprint)], Speeds(session));
        Assert.Equal(medium, session.Channels.MovementShield);

        // Nothing is sent again while it stays on.
        session.Sent.Clear();
        Run(session, ref frame, ref at);
        Assert.Empty(Speeds(session));

        Assert.True(session.Member.Vitals.Kill());
        Run(session, ref frame, ref at);
        Assert.Equal([(1f, 1f)], Speeds(session));
        Assert.Equal(ShieldSlowdown.None, session.Channels.MovementShield);
    }

    [Fact]
    public void The_skill_leaves_a_share_of_the_slowdown()
    {
        ScriptedPlayer session = Wearing(70, out _, out _, PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.ArmorSpeedCompensation)));
        ShieldSlowdown half = ShieldSlowdown.Of(Shield(70), RaidSettings.DefaultShieldSkillSlowdownPercent / 100.0);
        Assert.InRange(half.Run, 0.96f, 0.99f);
        Assert.Equal([(half.Run, half.Sprint)], Speeds(session));
        Assert.Equal(half, session.Channels.MovementShield);
    }

    [Fact]
    public void A_light_shield_changes_nothing()
    {
        ScriptedPlayer session = Wearing(40, out _, out _);
        Assert.NotNull(session.Member.Inventory.Shield);
        Assert.Empty(Speeds(session));
        Assert.Equal(ShieldSlowdown.None, session.Channels.MovementShield);
    }

    private static ShieldDefinition Shield(double health) => TestGameData.Items.Shields.Values.First(shield => shield.MaxArmorHealth.Equals(health));

    // A possessed player who wears the shield with this health, past the spawn-in effect, with its abilities granted.
    private static ScriptedPlayer Wearing(double health, out uint frame, out double at, params SkillRank[] skills)
    {
        ushort index = TestGameData.Items.Shields.First(shield => shield.Value.MaxArmorHealth.Equals(health)).Key;
        long worn = TestGameData.Data.Items.ByAssetId.Values.Single(item => item.UsableIndex == index).AssetId;
        PlayerLoadout loadout = TestGameData.Data.Items.Augments.Where(augment => TestGameData.Items.Definitions.SupportsAugment(augment.AssetId))
            .Select(augment => Loadout(augment.AssetId, worn)).First(candidate => candidate is not null)!;
        ScriptedPlayer session = new(loadout: loadout with { Skills = skills });
        session.Possess();
        (frame, at) = session.Settle(30, 100);
        at += SpawnInEffect.Seconds;
        Run(session, ref frame, ref at);
        return session;
    }

    // A loadout with this augment and shield; null when the augment does not take the shield.
    private static PlayerLoadout? Loadout(long augment, long shield)
    {
        long light = TestGameData.Data.Names.LightShield.AssetId;
        PlayerLoadout loadout = ShieldTests.WithShield(augment);
        string id = loadout.Items.Single(item => item.GameAssetId == light).InstanceId;
        InventoryItem slot = loadout.Items.Single(item => item.Slots.Contains(id));
        return TestGameData.Items.Definitions.ByAsset[slot.GameAssetId].SlotConfig is SingleItemSlot allowed && allowed.AllowedSlotAssetIds.Contains(shield)
            ? loadout with { Items = [.. loadout.Items.Select(item => item.InstanceId == id ? item with { GameAssetId = shield } : item)] }
            : null;
    }

    private static void Run(ScriptedPlayer session, ref uint frame, ref double at)
    {
        for (int step = 0; step < 8; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Input(frame + 3, frame + 4, position: session.Member.Spawn.Location);
            frame += 4;
            session.Service(at += 0.05);
        }
    }

    // The current values of the run and sprint attributes the client was sent.
    private static List<(float Run, float Sprint)> Speeds(ScriptedPlayer session) =>
    [
        .. InventoryTests.AttributeDeliveries(session).Where(values => values.ContainsKey($"{PropertyNames.RunSpeedModifier}.{PropertyNames.CurrentValue}"))
            .Select(values => ((float)values[$"{PropertyNames.RunSpeedModifier}.{PropertyNames.CurrentValue}"]!,
                (float)values[$"{PropertyNames.SprintSpeedModifier}.{PropertyNames.CurrentValue}"]!)),
    ];
}
