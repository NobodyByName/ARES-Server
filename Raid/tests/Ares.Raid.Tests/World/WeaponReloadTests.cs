using Ares.Raid.World.Inventory;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The Ferro I's reload as the client's weapon update runs it: 1725 time units (2.875 s), started by a press before the
/// tick's countdown, interrupted by a reload block or a put-away (keeping the last partial step passed), and resumed from
/// that step.
/// </summary>
public sealed class WeaponReloadTests
{
    private const ulong Fire = (1UL << WeaponProtocol.FireDownBit) | (1UL << WeaponProtocol.AllowPrimaryBit);
    private const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;

    [Fact]
    public void Ferro_partial_reload_steps_follow_the_client_timeline()
    {
        FirearmDefinition ferro = TestGameData.Items.FerroIFirearm;
        double full = TestGameData.Items.FerroReloadSeconds;
        Assert.Equal(2.875, full, precision: 9);
        Assert.Equal(1.35, PartialReloads.ResumeSeconds(ferro, full, 0), precision: 9);
        Assert.Equal(0.55, PartialReloads.ResumeSeconds(ferro, full, 1), precision: 9);
        Assert.Equal(0.2, PartialReloads.ResumeSeconds(ferro, full, 2), precision: 9);
        Assert.Equal(full, PartialReloads.ResumeSeconds(ferro, full, -1));

        // The steps' points sit 1.525 s, 2.125 s and 2.775 s into the reload.
        Assert.Equal(-1, PartialReloads.Step(ferro, full, 1.4));
        Assert.Equal(0, PartialReloads.Step(ferro, full, 1.0));
        Assert.Equal(1, PartialReloads.Step(ferro, full, 0.5));
        Assert.Equal(2, PartialReloads.Step(ferro, full, 0.05));
    }

    [Fact]
    public void A_reload_pressed_during_the_shot_cooldown_starts_at_once_and_an_emptied_gun_never_reloads_by_itself()
    {
        (_, RaidWeapons weapons) = Loaded();
        weapons.Apply(new WeaponInput(31, Fire, 0, 0));
        Assert.Equal(1, weapons.ShotsFired);
        for (uint frame = 32; frame <= 200; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 0, 0));
        }

        Assert.False(weapons.HeldItem.Reloading);
        Assert.Equal(0, weapons.ReloadsCompleted);

        (RaidInventory inventory, weapons) = Loaded();
        weapons.Apply(new WeaponInput(31, Fire, 0, 0));
        weapons.Apply(new WeaponInput(40, Reload, 0, 0));
        Assert.True(weapons.HeldItem.Reloading);
        weapons.Apply(new WeaponInput(125, 0, 0, 0));
        Assert.Equal(0, weapons.ReloadsCompleted);
        weapons.Apply(new WeaponInput(126, 0, 0, 0));
        Assert.Equal(1, weapons.ReloadsCompleted);
        Assert.Equal(58, inventory.HeavyAmmo);
    }

    [Fact]
    public void A_blocked_reload_keeps_its_partial_step_and_the_next_reload_resumes_from_it()
    {
        (RaidInventory inventory, RaidWeapons weapons) = Empty();
        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        weapons.Apply(new WeaponInput(149, 0, 0, 0));
        weapons.Apply(new WeaponInput(150, 0, 0, 0), reloadBlocked: true);
        Assert.False(weapons.HeldItem.Reloading);
        Assert.Equal(Step(0), Read(weapons, WeaponProtocol.WeaponReloadStepField, 150));
        Assert.Equal(59, inventory.HeavyAmmo);

        // A press while the block holds does nothing.
        weapons.Apply(new WeaponInput(151, Reload, 0, 0), reloadBlocked: true);
        Assert.False(weapons.HeldItem.Reloading);

        // Step 0 resumes with 810 units left, counted down from the press tick.
        weapons.Apply(new WeaponInput(152, 0, 0, 0));
        weapons.Apply(new WeaponInput(160, Reload, 0, 0));
        Assert.Equal(0x80000000UL + 790, Read(weapons, WeaponProtocol.WeaponReadyTimeField, 160));
        weapons.Apply(new WeaponInput(199, 0, 0, 0));
        Assert.Equal(0, weapons.ReloadsCompleted);
        weapons.Apply(new WeaponInput(200, 0, 0, 0));
        Assert.Equal(1, weapons.ReloadsCompleted);
        Assert.Equal(58, inventory.HeavyAmmo);
        Assert.Equal((ulong)WeaponProtocol.NoReloadStep, Read(weapons, WeaponProtocol.WeaponReloadStepField, 200));
    }

    [Fact]
    public void A_reload_interrupted_within_its_grace_time_completes()
    {
        (RaidInventory inventory, RaidWeapons weapons) = Empty();
        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        weapons.Apply(new WeaponInput(180, 0, 0, 0));
        weapons.Apply(new WeaponInput(181, 0, 0, 0), reloadBlocked: true);
        Assert.Equal(1, weapons.ReloadsCompleted);
        Assert.Equal(58, inventory.HeavyAmmo);

        // With 125 units (just over 0.2 s) left, step 1 is kept instead.
        (inventory, weapons) = Empty();
        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        weapons.Apply(new WeaponInput(179, 0, 0, 0));
        weapons.Apply(new WeaponInput(180, 0, 0, 0), reloadBlocked: true);
        Assert.Equal(0, weapons.ReloadsCompleted);
        Assert.Equal(Step(1), Read(weapons, WeaponProtocol.WeaponReloadStepField, 180));
        Assert.Equal(59, inventory.HeavyAmmo);
    }

    [Fact]
    public void An_immobilizing_interaction_interrupts_the_reload_running_at_its_press_only()
    {
        (_, RaidWeapons weapons) = Empty();
        weapons.Apply(new WeaponInput(100, Reload, 0, 0));
        weapons.InteractionBlocksReload(150);
        weapons.Apply(new WeaponInput(149, 0, 0, 0));
        Assert.True(weapons.HeldItem.Reloading);
        weapons.Apply(new WeaponInput(150, 0, 0, 0));
        Assert.False(weapons.HeldItem.Reloading);
        Assert.Equal(Step(0), Read(weapons, WeaponProtocol.WeaponReloadStepField, 150));
        weapons.Apply(new WeaponInput(151, Reload, 0, 0));
        Assert.True(weapons.HeldItem.Reloading);
    }

    [Fact]
    public void Putting_the_gun_away_mid_reload_keeps_its_step_and_drawing_it_back_resumes_the_reload()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Assert.True(inventory.SetChamber(slots[0]!.Id, 0));
        Dictionary<Guid, ulong> objects = new() { [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30, [slots[InventoryBlackboard.UnarmedSlot]!.Id] = 34 };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        weapons.Apply(new WeaponInput(30, 0, 0, 0), objects);
        weapons.Apply(new WeaponInput(100, Reload, 0, 0), objects);

        // Put away at 160 with 525 units left: 2.0 s in, past step 0's point.
        uint frame = 101;
        for (; frame < 160; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 0, 0), objects);
        }

        for (; frame <= 260; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 34, 1), objects);
        }

        Assert.False(weapons.Armed);
        Assert.Equal(0, weapons.ReloadsCompleted);
        Assert.Equal(59, inventory.HeavyAmmo);
        Assert.Equal(Step(0), Read(weapons, WeaponProtocol.WeaponReloadStepField, 260));

        uint? drawn = null;
        for (; frame <= 500 && weapons.ReloadsCompleted == 0; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 30, 2), objects);
            drawn ??= weapons.HeldItem.Changing ? null : frame;
        }

        // The draw resumes the reload from step 0: 810 units, counted from the tick after the draw.
        Assert.NotNull(drawn);
        Assert.Equal(drawn + 41, frame - 1);
        Assert.Equal(58, inventory.HeavyAmmo);
    }

    [Fact]
    public void Turning_back_to_the_gun_during_its_put_away_still_interrupts_and_resumes_its_reload()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Assert.True(inventory.SetChamber(slots[0]!.Id, 0));
        Dictionary<Guid, ulong> objects = new() { [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30, [slots[InventoryBlackboard.UnarmedSlot]!.Id] = 34 };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        weapons.Apply(new WeaponInput(30, 0, 0, 0), objects);
        weapons.Apply(new WeaponInput(100, Reload, 0, 0), objects);

        // Empty hands asked for at 160 (525 units left), the Ferro again at 170 while it is still being put away: the
        // put-away still ends at 181 and keeps step 0, and the draw of the same gun resumes it.
        uint frame = 101;
        for (; frame <= 181; frame++)
        {
            weapons.Apply(frame < 160 ? new WeaponInput(frame, 0, 0, 0) : frame < 170 ? new WeaponInput(frame, 0, 34, 1) : new WeaponInput(frame, 0, 30, 2), objects);
        }

        Assert.False(weapons.HeldItem.Reloading);
        Assert.Equal(Step(0), Read(weapons, WeaponProtocol.WeaponReloadStepField, 181));
        Assert.Equal(0x80000000UL, Read(weapons, WeaponProtocol.WeaponReadyTimeField, 181));

        uint? drawn = null;
        for (; frame <= 400 && weapons.ReloadsCompleted == 0; frame++)
        {
            weapons.Apply(new WeaponInput(frame, 0, 30, 2), objects);
            drawn ??= weapons.HeldItem.Changing ? null : frame;

            // Like the official server's frames, the gun has no time until ready while it is drawn.
            if (drawn is null)
            {
                Assert.Equal(0x80000000UL, Read(weapons, WeaponProtocol.WeaponReadyTimeField, frame));
            }
        }

        Assert.Equal(drawn + 41, frame - 1);

        // The shot after it counts its own cooldown, not the time the put-away had frozen.
        weapons.Apply(new WeaponInput(frame, Fire, 30, 2), objects);
        Assert.Equal(1, weapons.ShotsFired);
        Assert.Equal(0x80000000UL + 700, Read(weapons, WeaponProtocol.WeaponReadyTimeField, frame));
        Assert.Equal(700UL, Read(weapons, WeaponProtocol.WeaponFireCooldownField, frame));
    }

    /// <summary>A gun with its round chambered, after the first input.</summary>
    private static (RaidInventory Inventory, RaidWeapons Weapons) Loaded()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        weapons.Apply(new WeaponInput(30, 0, 0, 0));
        return (inventory, weapons);
    }

    /// <summary>An empty gun (59 rounds in reserve), after the first input.</summary>
    private static (RaidInventory Inventory, RaidWeapons Weapons) Empty()
    {
        (RaidInventory inventory, RaidWeapons weapons) = Loaded();
        Assert.True(inventory.SetChamber(inventory.Containers[inventory.Loadout].Items[0]!.Id, 0));
        return (inventory, weapons);
    }

    /// <summary>A kept reload step as the weapon node carries it: a signed byte biased by 128 (none, -1, is 127).</summary>
    private static ulong Step(int step) => (ulong)(step + WeaponProtocol.ReloadStepBias);

    private static ulong Read(RaidWeapons weapons, int field, uint frame)
    {
        PendulumVariable node = weapons.Variables(frame).Single(item => item.Slot == WeaponProtocol.FirstWeaponSlot);
        byte[] bytes = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
        return PendulumCodec.Integer(PendulumRegistry.Descriptors[node.DescriptorId].Fields[field], bytes);
    }
}
