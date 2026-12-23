using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>The Raider Tool's attack: its rules, and what a raider's weapons do with it.</summary>
public sealed class MeleeSwingTests
{
    private static readonly MeleeAttackDefinition[] s_attacks =
    [
        Attack(GameNames.MeleeAttackTags.Forward, 0.5, 0.9),
        Attack(GameNames.MeleeAttackTags.ForwardChained, 0.28, 0.7),
        Attack(GameNames.MeleeAttackTags.Vertical, 0.5, 0.9),
        Attack(GameNames.MeleeAttackTags.VerticalChained, 0.4, 0.7),
        Attack(GameNames.MeleeAttackTags.ExhaustedForward, 0.5, 1.4) with { SpeedScale = 0.85 },
    ];

    private static readonly int[] s_attackFields =
    [
        HandItemFields.RaiderToolAttackTimeField, HandItemFields.RaiderToolAttackOffsetField, HandItemFields.RaiderToolFlagsField,
        HandItemFields.RaiderToolAttackPhaseField, HandItemFields.RaiderToolAttackField,
    ];

    [Fact]
    public void An_attack_winds_up_hits_and_is_brought_back()
    {
        MeleeSwing[] swings = Run(60, tick => new MeleeInput(Time(tick), tick == 0, false));

        Assert.Equal((GameNames.MeleeAttackTags.Forward, 30.0), (swings[0].Attack, swings[0].StaminaCost));
        Assert.All(swings[1..], swing => Assert.Equal(0, swing.StaminaCost));
        Assert.All(swings[..15], swing => Assert.Equal((MeleeAttackPhase.WindUp, true, false), (swing.Phase, swing.BlocksActions, swing.BlocksSprint)));
        Assert.All(swings[15..18], swing => Assert.Equal((MeleeAttackPhase.Damage, true, true), (swing.Phase, swing.BlocksActions, swing.BlocksSprint)));
        Assert.All(swings[18..48], swing => Assert.Equal((MeleeAttackPhase.Recovery, false, true), (swing.Phase, swing.BlocksActions, swing.BlocksSprint)));
        Assert.All(swings[48..], swing => Assert.Equal((MeleeAttackPhase.Idle, false, false), (swing.Phase, swing.BlocksActions, swing.BlocksSprint)));
    }

    [Fact]
    public void A_press_during_an_attack_chains_the_next_one_once_it_may_start()
    {
        // The second press waits for 0.9 s to have passed, the third for 0.7 s of the chained attack.
        MeleeSwing[] swings = Run(70, tick => new MeleeInput(Time(tick), tick is 0 or 20, tick == 40));

        Assert.All(swings[20..28], swing => Assert.True(swing.PrimaryBuffered));
        Assert.Equal((GameNames.MeleeAttackTags.ForwardChained, 20.0, 0, false), (swings[28].Attack, swings[28].StaminaCost, swings[28].Offset, swings[28].PrimaryBuffered));
        Assert.Equal(MeleeAttackPhase.WindUp, swings[28].Phase);
        Assert.Equal(GameNames.MeleeAttackTags.ForwardChained, swings[49].Attack);
        // The one after a chained attack is a first one again, and starts a little into its animation.
        Assert.Equal((GameNames.MeleeAttackTags.Vertical, 20.0, 120), (swings[50].Attack, swings[50].StaminaCost, swings[50].Offset));
    }

    [Fact]
    public void A_press_while_an_attack_winds_up_or_something_blocks_it_is_lost()
    {
        MeleeSwing[] early = Run(60, tick => new MeleeInput(Time(tick), tick is 0 or 5, false));
        Assert.DoesNotContain(early, swing => swing.PrimaryBuffered);
        Assert.Equal(MeleeAttackPhase.Idle, early[59].Phase);
        Assert.All(Run(10, tick => new MeleeInput(Time(tick), true, true, Blocked: true)), swing => Assert.Equal(MeleeSwing.Resting, swing));
    }

    [Fact]
    public void An_exhausted_character_attacks_slower_and_primary_goes_before_secondary()
    {
        MeleeSwing[] swings = Run(60, tick => new MeleeInput(Time(tick), tick == 0, tick == 0, Exhausted: true));

        Assert.Equal(GameNames.MeleeAttackTags.ExhaustedForward, swings[0].Attack);
        // 0.5 s at 0.85 of the speed.
        Assert.Equal((MeleeAttackPhase.WindUp, MeleeAttackPhase.Damage), (swings[17].Phase, swings[18].Phase));
    }

    [Fact]
    public void Putting_the_tool_away_ends_its_attack()
    {
        MeleeSwing swing = Run(10, tick => new MeleeInput(Time(tick), tick == 0, false))[^1].PutAway();
        Assert.Equal((MeleeAttackPhase.Idle, 0L, GameNames.MeleeAttackTags.Forward), (swing.Phase, swing.StartedAt, swing.Attack));
    }

    [Fact]
    public void An_interrupted_attack_ends_and_takes_the_waiting_one_with_it()
    {
        MeleeSwing hitting = Run(21, tick => new MeleeInput(Time(tick), tick is 0 or 20, false))[^1];
        Assert.True(hitting.PrimaryBuffered);
        MeleeSwing swing = hitting.Interrupt();
        Assert.Equal((MeleeAttackPhase.Idle, false, false), (swing.Phase, swing.PrimaryBuffered, swing.SecondaryBuffered));
        Assert.Equal(MeleeAttackPhase.Idle, swing.Step(new MeleeInput(Time(21), false, false), s_attacks).Phase);
        Assert.Equal(swing, swing.Interrupt());
    }

    [Fact]
    public void An_attack_with_the_raider_tool_matches_the_official_server_tick_by_tick()
    {
        const uint Press = 7743;
        const uint Held = Press + 2;
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Dictionary<Guid, ulong> objects = new() { [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30, [slots[InventoryBlackboard.MeleeSlot]!.Id] = 32 };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        Dictionary<uint, MeleeMovement?> movement = [];
        for (uint frame = Press - 120; frame <= Press + 60; frame++)
        {
            (ulong target, byte change) = frame < Press - 100 ? (0UL, (byte)0) : (32UL, (byte)1);
            ulong flags = (frame == Press ? 1UL << WeaponProtocol.FirePressedBit : 0) | (frame is >= Press and <= Held ? 1UL << WeaponProtocol.FireDownBit : 0);
            weapons.Apply(new WeaponInput(frame, flags, target, change), objects);
            movement[frame] = weapons.TakeHeldItem().Melee;
            if (frame == Press - 1)
            {
                Assert.DoesNotContain(weapons.ObservedVariables(frame, SnapHookUse.None), node => node.Slot == HandItemFields.RaiderToolHandle);
            }
        }

        Assert.Equal(new MeleeMovement(true, false, 30), movement[Press]);
        Assert.Equal(new MeleeMovement(true, false, 0), movement[Press + 14]);
        Assert.Equal(new MeleeMovement(true, true, 0), movement[Press + 15]);
        Assert.Equal(new MeleeMovement(true, true, 0), movement[Press + 17]);
        Assert.Equal(new MeleeMovement(false, true, 0), movement[Press + 18]);
        Assert.Equal(new MeleeMovement(false, true, 0), movement[Press + 47]);
        Assert.Equal(new MeleeMovement(false, false, 0), movement[Press + 48]);
        Assert.Equal((false, true, true, false),
            (weapons.Mood(Press).LastFired, weapons.Mood(Press + 1).LastFired, weapons.Mood(Press + 48).LastFired, weapons.Mood(Press + 49).LastFired));
        foreach ((uint after, MeleeAttackPhase phase) in ((uint, MeleeAttackPhase)[])[(0, MeleeAttackPhase.WindUp), (15, MeleeAttackPhase.Damage), (18, MeleeAttackPhase.Recovery), (48, MeleeAttackPhase.Idle)])
        {
            foreach (IReadOnlyList<PendulumVariable> frame in (IReadOnlyList<PendulumVariable>[])[weapons.Variables(Press + after, objects), weapons.ObservedVariables(Press + after, SnapHookUse.None)])
            {
                PendulumVariable tool = frame.Single(node => node.Slot == HandItemFields.RaiderToolHandle);
                byte[] value = PendulumCodec.Default.Value(tool.DescriptorId, tool.Values);
                Assert.Equal([2147638508UL, 2147483648UL, 0UL, (ulong)phase, PendulumNames.Value(GameNames.MeleeAttackTags.Forward)],
                    s_attackFields.Select(field => PendulumCodec.Integer(PendulumRegistry.Descriptors[tool.DescriptorId].Fields[field], value)));
                // The node can be sent as it is.
                PendulumCodec.Others.WriteValue(new BitWriter(), tool.DescriptorId, value, PendulumCodec.Others.DefaultValue(tool.DescriptorId));
            }
        }
    }

    [Fact]
    public void The_raider_tool_does_not_attack_while_it_is_drawn_or_the_character_cannot_use_it()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Dictionary<Guid, ulong> objects = new() { [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30, [slots[InventoryBlackboard.MeleeSlot]!.Id] = 32 };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        for (uint frame = 30; frame <= 200; frame++)
        {
            // Pressed right after the switch began, and much later during a roll.
            ulong flags = frame is 42 or 150 ? (1UL << WeaponProtocol.FirePressedBit) | (1UL << WeaponProtocol.FireDownBit) : 0;
            weapons.Apply(new WeaponInput(frame, flags, frame < 40 ? 0UL : 32UL, frame < 40 ? (byte)0 : (byte)1), objects, mood: new MoodInput { FireBlocked = frame >= 140 });
            Assert.Equal(MeleeSwing.Resting.Phase, weapons.Swing.Phase);
        }

        Assert.Null(weapons.Swing.Attack);
    }

    private static MeleeAttackDefinition Attack(string tag, double windUp, double minimumDelay) =>
        new("Tool", tag, 25, 75, 20, windUp, 0.1, 1, CanCombo: true, minimumDelay, 1.7, 1, -45, 45, []);

    private static long Time(int tick) => 1000 + (tick * (long)PawnBlackboard.TimePerTick);

    private static MeleeSwing[] Run(int ticks, Func<int, MeleeInput> input)
    {
        MeleeSwing swing = MeleeSwing.Resting;
        MeleeSwing[] swings = new MeleeSwing[ticks];
        for (int tick = 0; tick < ticks; tick++)
        {
            swings[tick] = swing = swing.Step(input(tick), s_attacks);
        }

        return swings;
    }
}
