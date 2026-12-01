using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

/// <summary>The character's mood against the official server's frames of the same actions.</summary>
public sealed class WeaponMoodTests
{
    private const ulong Fire = (1UL << WeaponProtocol.FireDownBit) | (1UL << WeaponProtocol.AllowPrimaryBit);
    private const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;
    private const ulong CooldownRange = 1024;

    [Fact]
    public void Aiming_a_shot_a_reload_in_its_cooldown_and_a_switch_match_the_official_cooldown_and_flags()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Dictionary<Guid, ulong> objects = new()
        {
            [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30,
            [slots[InventoryBlackboard.MeleeSlot]!.Id] = 32,
            [slots[InventoryBlackboard.UnarmedSlot]!.Id] = 34,
        };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        Dictionary<uint, PawnMood> moods = [];

        // Aiming until the shot's fourth tick, reload pressed 22 ticks after the shot, the Raider Tool asked for 72 ticks later.
        const uint Shot = 100;
        for (uint frame = 30; frame <= Shot + 130; frame++)
        {
            ulong flags = frame switch
            {
                Shot => Fire,
                Shot + 22 => Reload,
                _ => 0,
            };
            (ulong target, byte change) = frame < Shot + 94 ? (0UL, (byte)0) : (32UL, (byte)1);
            weapons.Apply(new WeaponInput(frame, flags, target, change), objects, mood: new MoodInput(frame <= Shot + 4, false, false));
            moods[frame] = weapons.Mood(frame);
        }

        Assert.Equal((572UL, false, false), Wire(Shot));
        Assert.Equal((572UL, true, false), Wire(Shot + 1));
        Assert.Equal((572UL, true, false), Wire(Shot + 4));
        Assert.Equal((563UL, true, false), Wire(Shot + 5));
        Assert.Equal((555UL, true, false), Wire(Shot + 6));
        Assert.Equal((418UL, true, false), Wire(Shot + 22));
        Assert.Equal((879UL, false, true), Wire(Shot + 23));
        Assert.Equal((879UL, false, true), Wire(Shot + 95));
        Assert.True(moods[Shot + 95].LastEquipped);
        Assert.Equal((870UL, false, false), Wire(Shot + 116));
        Assert.Equal((861UL, false, false), Wire(Shot + 117));
        Assert.True(moods[Shot + 117].Combat);
        return;

        (ulong Cooldown, bool Fired, bool Reloaded) Wire(uint frame)
        {
            PawnMood mood = moods[frame];
            return (mood.CooldownValue(CooldownRange), mood.LastFired, mood.LastReloaded);
        }
    }

    [Fact]
    public void Empty_hands_end_the_combat_mood_at_once()
    {
        RaidInventory inventory = new(TestGameData.Items, WeaponTests.WithWeapons());
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Dictionary<Guid, ulong> objects = new() { [slots[InventoryBlackboard.Firearm1Slot]!.Id] = 30, [slots[InventoryBlackboard.UnarmedSlot]!.Id] = 34 };
        RaidWeapons weapons = new(inventory, TestGameData.Data);
        bool combatBeforeSwitch = false;
        for (uint frame = 30; frame <= 160; frame++)
        {
            (ulong target, byte change) = frame < 60 ? (0UL, (byte)0) : (34UL, (byte)1);
            weapons.Apply(new WeaponInput(frame, frame == 40 ? Fire : 0, target, change), objects);
            combatBeforeSwitch |= frame == 59 && weapons.Mood(frame).Combat;
        }

        Assert.True(combatBeforeSwitch);
        Assert.Equal(PawnMood.Initial, weapons.Mood(160));
    }
}
