using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

public sealed class PlayerElectrificationTests
{
    private const ulong Allowed = 1UL << WeaponProtocol.AllowPrimaryBit;
    private const ulong Hold = Allowed | (1UL << WeaponProtocol.FireDownBit);
    private const ulong Press = Hold | (1UL << WeaponProtocol.FirePressedBit);
    private const ulong Reload = 1UL << WeaponProtocol.ReloadDownBit;

    [Fact]
    public void A_shock_stuns_and_slows_for_a_second_then_leaves_three_seconds_of_immunity()
    {
        (PlayerElectrification shock, _) = Shock();
        Assert.Equal(ElectrifiedPhase.None, shock.PhaseAt(0));

        Assert.True(shock.Electrify(10));

        Assert.Equal((true, true, false), At(shock, 10));
        Assert.Equal((true, true, false), At(shock, 10.99));
        Assert.Equal((false, false, true), At(shock, 11));
        Assert.Equal((false, false, true), At(shock, 13.99));
        Assert.Equal((false, false, false), At(shock, 14));
    }

    [Fact]
    public void The_stun_of_a_jolt_mine_goes_on_for_a_second_without_its_slow()
    {
        (PlayerElectrification shock, _) = Shock();
        Assert.True(shock.Electrify(10, ElectrifiedEffects.JoltMineStun));

        Assert.Equal((true, true, false), At(shock, 12.99));
        Assert.Equal((true, false, false), At(shock, 13));
        Assert.Equal((true, false, false), At(shock, 13.99));
        Assert.Equal((false, false, true), At(shock, 14));
        Assert.Equal((false, false, false), At(shock, 17));
        Assert.Equal(14, shock.ImmuneAt);
    }

    [Fact]
    public void The_stun_of_a_giant_ends_with_its_slow_and_the_next_shock_lasts_as_long_as_its_own()
    {
        (PlayerElectrification shock, _) = Shock();
        Assert.True(shock.Electrify(10, ElectrifiedEffects.GiantStun));

        Assert.Equal((true, true, false), At(shock, 12.99));
        Assert.Equal((false, false, true), At(shock, 13));
        Assert.Equal((false, false, true), At(shock, 15.99));
        Assert.Equal((false, false, false), At(shock, 16));
        Assert.True(shock.Electrify(16));
        Assert.Equal((false, false, true), At(shock, 17));
    }

    [Fact]
    public void The_owner_is_shown_the_end_of_the_slow_before_that_of_a_jolt_mines_stun()
    {
        (ScriptedPlayer session, double at, _) = Ready();
        WorldState state = session.Raid.State;
        ulong stunDefault = EffectDefault(session, ElectrifiedEffects.JoltMineStun);
        ulong slowDefault = EffectDefault(session, ElectrifiedEffects.Slow);
        double struck = session.Raid.WorldSeconds(at);
        Assert.True(session.Member.Electrification.Electrify(struck, ElectrifiedEffects.JoltMineStun));
        session.Sent.Clear();
        session.Service(at += 0.05);

        // The spawn-in effect was added and removed before.
        ActiveEffectKeys keys = (ActiveEffectKeys.Initial.Next with { LastId = 1 }).Next;
        (StableSubobjectContent stun, keys, int[] ids) = state.SelfEffectsAdded(session.Player,
        [
            new SelfEffect(stunDefault, 4, 0.1f),
            new SelfEffect(slowDefault, 3, 0) { ModifierMagnitudes = [0.2f] },
        ], struck, keys);
        Assert.Equal(1, Count(session, stun));

        session.Sent.Clear();
        session.Service(at += 3);
        (StableSubobjectContent slow, keys) = state.EffectsRemoved(session.Player, ids[1..], keys);
        Assert.Equal(1, Count(session, slow));
        Assert.Equal([1f], Speeds(session));

        session.Sent.Clear();
        session.Service(at + 1);
        Assert.Equal(1, Count(session, state.EffectsRemoved(session.Player, ids[..1], keys).Content));
        Assert.Empty(Speeds(session));
    }

    [Fact]
    public void Another_shock_is_refused_during_the_stun_and_the_immunity_and_does_not_prolong_them()
    {
        (PlayerElectrification shock, _) = Shock();
        Assert.True(shock.Electrify(10));

        Assert.False(shock.Electrify(10.5));
        Assert.False(shock.Electrify(12));
        Assert.Equal(10, shock.StunnedAt);
        Assert.Equal((false, false, true), At(shock, 11.2));

        Assert.True(shock.Electrify(14));
        Assert.Equal((true, true, false), At(shock, 14.5));
    }

    [Fact]
    public void Going_down_and_dying_end_the_shock_and_only_a_raider_who_is_up_is_shocked()
    {
        (PlayerElectrification shock, PlayerVitals vitals) = Shock();
        Assert.True(shock.Electrify(10));
        Assert.True(vitals.Down());
        Assert.Equal(ElectrifiedPhase.None, shock.PhaseAt(10.1));
        Assert.False(shock.Electrify(10.2));

        Assert.True(vitals.Revive());
        Assert.True(shock.Electrify(10.3));
        Assert.True(vitals.Kill());
        Assert.Equal(ElectrifiedPhase.None, shock.PhaseAt(10.4));
        Assert.False(shock.Electrify(20));
    }

    [Fact]
    public void The_owner_is_shown_the_stun_with_its_slow_then_the_immunity_then_nothing()
    {
        (ScriptedPlayer session, double at, _) = Ready();
        WorldState state = session.Raid.State;
        ulong stunDefault = EffectDefault(session, ElectrifiedEffects.Stun);
        ulong slowDefault = EffectDefault(session, ElectrifiedEffects.Slow);
        ulong immunityDefault = EffectDefault(session, ElectrifiedEffects.Immunity);
        double struck = session.Raid.WorldSeconds(at);
        Assert.True(session.Member.Electrification.Electrify(struck));
        session.Sent.Clear();
        session.Service(at += 0.05);
        session.Service(at += 0.05);

        // The spawn-in effect was added and removed before.
        ActiveEffectKeys keys = (ActiveEffectKeys.Initial.Next with { LastId = 1 }).Next;
        (StableSubobjectContent stun, keys, int[] stunIds) = state.SelfEffectsAdded(session.Player,
        [
            new SelfEffect(stunDefault, 1, 0.1f),
            new SelfEffect(slowDefault, 3, 0) { ModifierMagnitudes = [0.2f] },
        ], struck, keys);
        Assert.Equal(1, Count(session, stun));
        Assert.Equal([0.2f], Speeds(session));
        Assert.Equal(1, Count(session, state.MaxSpeedContent(session.Player, ElectrifiedEffects.SlowMaxSpeedModifier)));

        // The stun ends: the slow goes with it, the speed comes back and the immunity starts where the stun ended.
        session.Sent.Clear();
        session.Service(at = 1.01 + at);
        (StableSubobjectContent removed, keys) = state.EffectsRemoved(session.Player, stunIds, keys);
        (StableSubobjectContent immunity, keys, int[] immunityIds) = state.SelfEffectsAdded(session.Player,
            [new SelfEffect(immunityDefault, 3, 0)], struck + 1, keys);
        Assert.Equal((1, 1), (Count(session, removed), Count(session, immunity)));
        Assert.Equal([1f], Speeds(session));

        session.Sent.Clear();
        session.Service(at + 3);
        Assert.Equal(1, Count(session, state.EffectsRemoved(session.Player, immunityIds, keys).Content));
        Assert.Empty(Speeds(session));
    }

    [Fact]
    public void Going_down_takes_the_shock_off_the_owner_without_an_immunity()
    {
        (ScriptedPlayer session, double at, _) = Ready();
        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        session.Service(at += 0.05);
        session.Sent.Clear();

        Assert.True(session.Member.Vitals.Down());
        session.Service(at + 0.05);

        ActiveEffectKeys keys = (ActiveEffectKeys.Initial.Next with { LastId = 1 }).Next.Next with { LastId = 3 };
        Assert.Equal(1, Count(session, session.Raid.State.EffectsRemoved(session.Player, [2, 3], keys).Content));
        Assert.Equal([1f], Speeds(session));
    }

    [Fact]
    public void An_extraction_takes_the_shock_off_the_owner_and_no_other_one_starts()
    {
        (ScriptedPlayer session, double at, _) = Ready();
        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        session.Service(at += 0.05);
        Assert.Equal(AdminRefusal.None, session.Channels.Extract());
        session.Sent.Clear();
        session.Service(at += 0.05);
        session.Service(at += 0.05);

        Assert.True(session.Member.Departed);
        Assert.Equal([1f], Speeds(session));
        Assert.False(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at) + 10));
    }

    [Fact]
    public void An_owner_whose_client_gets_its_effects_late_is_shown_the_phase_that_runs_then()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(100) - 2));
        (_, double at) = session.Settle(30, 100);
        session.Service(at);

        Assert.True(session.Member.Electrification.IsImmune(session.Raid.WorldSeconds(at)));
        (StableSubobjectContent immunity, _, _) = session.Raid.State.SelfEffectsAdded(session.Player,
            [new SelfEffect(EffectDefault(session, ElectrifiedEffects.Immunity), 3, 0)], session.Raid.WorldSeconds(100) - 1, ActiveEffectKeys.Initial.Next with { LastId = 1 });
        Assert.Equal(1, Count(session, immunity));
        Assert.Empty(Speeds(session));
    }

    [Fact]
    public void Other_players_see_the_tags_and_the_slow_also_when_the_character_shows_up_late()
    {
        ScriptedPlayer first = new();
        ScriptedPlayer second = new(first, 43);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        double struck = first.Raid.WorldSeconds(at);

        // The character shows up on the other client while it is stunned.
        Assert.True(first.Member.Electrification.Electrify(struck + 0.4));
        (_, at) = second.Settle(30, at);
        for (int step = 0; step < 8; step++)
        {
            first.Service(at += 0.01);
            second.Service(at += 0.01);
        }

        Assert.True(first.Member.Electrification.IsStunned(first.Raid.WorldSeconds(at)));
        WorldState state = first.Raid.State;
        WorldPlayer shocked = first.Player;
        HealthAttributes health = HealthAttributes.Of(first.Member.Vitals);
        NetGameplayTag[] stun = Tags(ElectrifiedEffects.Stun);
        NetGameplayTag[] immunity = Tags(ElectrifiedEffects.Immunity);
        Assert.Equal((GameNames.ElectrifiedTags.StunGrantedTags.Count, 1), (stun.Length, immunity.Length));
        ChannelBunch start = Bunches.Actor(0, writer =>
        {
            state.ObservedAttributesContent(shocked, health, health, maxSpeed: ElectrifiedEffects.SlowMaxSpeedModifier).Write(writer);
            state.TagCountChange(shocked, [], stun).Write(writer);
        });
        Assert.Equal((1, 0), (Count(second, start), Count(first, start)));

        second.Service(at = 100 + struck + 1.5);
        second.Service(at + 0.05);
        Assert.True(first.Member.Electrification.IsImmune(first.Raid.WorldSeconds(at)));
        Assert.Equal(1, Count(second, Bunches.Actor(0, writer =>
        {
            state.ObservedAttributesContent(shocked, health, health, maxSpeed: 1).Write(writer);
            state.TagCountChange(shocked, stun, immunity).Write(writer);
        })));

        second.Service(at += 3);
        second.Service(at + 0.05);
        Assert.Equal(1, Count(second, Bunches.Actor(0, state.TagCountChange(shocked, immunity, []).Write)));
    }

    [Fact]
    public void A_stunned_raider_neither_fires_nor_reloads_and_a_running_reload_stops()
    {
        (ScriptedPlayer session, double at, uint frame) = Ready(WeaponTests.WithWeapons());
        RaidWeapons weapons = session.Member.Weapons;
        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        Frames(session, ref frame, Press);
        Frames(session, ref frame, 0);
        Assert.Equal(0, weapons.ShotsFired);

        session.Service(at += 4.1);
        Frames(session, ref frame, Press);
        Frames(session, ref frame, 0);
        Assert.Equal(1, weapons.ShotsFired);
        Frames(session, ref frame, Reload);
        Assert.True(weapons.HeldItem.Reloading);

        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        Frames(session, ref frame, 0);
        Assert.False(weapons.HeldItem.Reloading);
        Frames(session, ref frame, Reload);
        Assert.False(weapons.HeldItem.Reloading);

        session.Service(at + 1.1);
        Frames(session, ref frame, 0);
        Frames(session, ref frame, Reload);
        Assert.True(weapons.HeldItem.Reloading);
    }

    [Fact]
    public void A_stunned_raider_neither_equips_nor_uses_an_item_and_the_equip_goes_through_after()
    {
        HealingItemDefinition bandage = HealingItemUseTests.Bandage();
        (ScriptedPlayer session, double at, uint frame) = Ready(HealingItemUseTests.AddBeltItem(WeaponTests.WithWeapons(), 0,
            TestGameData.Data.Items.ByTechnicalName[bandage.TechnicalName].AssetId, 3));
        RaidInventory inventory = session.Member.Inventory;
        RaidWeapons weapons = session.Member.Weapons;
        Guid id = inventory.Containers[inventory.Belt].Items[0]!.Id;
        session.Member.Vitals.SetHealth(session.Member.Vitals.MaxHealth - 50);

        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        session.Equip(frame + 1, session.Player.HeldItems[id], 1);
        Frames(session, ref frame, Allowed);
        Assert.Equal(0, weapons.QuickItemRequests);

        session.Service(at += 1.1);
        for (int packet = 0; packet < 12; packet++)
        {
            Frames(session, ref frame, Allowed);
            session.Service(at += 0.1);
        }

        Assert.Equal(1, weapons.QuickItemRequests);
        session.Service(at += 3);
        Frame(Press);
        Frame(Hold);
        Frame(Hold);
        Assert.Equal(new ItemUseState(id, true, null), weapons.UseState);

        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        Frame(Hold);
        Assert.Equal(new ItemUseState(id, false, ItemEndUseReason.Cancelled), weapons.UseState);
        Frame(Allowed);
        Frame(Press);
        Frame(Hold);
        Frame(Hold);
        Assert.False(weapons.UseState!.Value.BeingUsed);
        Assert.Equal(3, inventory.Containers[inventory.Belt].Items[0]!.Amount);
        return;

        // One input frame, so that a held button stays down from frame to frame; it is simulated with the next one.
        void Frame(ulong weaponFlags)
        {
            session.Input(frame, frame + 1, position: session.Member.Spawn.Location, weaponFlags: weaponFlags);
            frame++;
        }
    }

    [Fact]
    public void A_stun_ends_a_search_and_refuses_another_until_it_is_over()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        LootContainer container = LootTests.Cabinet(session);
        (uint frame, double at) = LootTests.Reach(session, container);
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
        Assert.Equal(session.Member.Id, session.Raid.LootStates.HoldOf(container.Index)?.Player);

        Assert.True(session.Member.Electrification.Electrify(session.Raid.WorldSeconds(at)));
        session.Service(at += 0.1);
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));

        // Another kind of press than the first one, which the scripted input repeats as held.
        session.Input(frame + 3, frame + 6, container.Interaction, container.Interaction, container.Prompt,
            request: PendulumInput.PressRequest | PendulumInput.EquipToolRequestFlag);
        session.Service(at += 0.1);
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));
        string refused = session.Channels.RefusedInteractionRequests[^1];
        Assert.StartsWith($"{ElectrifiedPhase.Stunned} 0x{container.Interaction:x} ", refused, StringComparison.Ordinal);
        Assert.EndsWith($"@{frame + 6}", refused, StringComparison.Ordinal);

        session.Service(at + 1);
        session.Input(frame + 6, frame + 9, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at + 1.1);
        Assert.Equal(session.Member.Id, session.Raid.LootStates.HoldOf(container.Index)?.Player);
        Assert.Equal(refused, session.Channels.RefusedInteractionRequests[^1]);
    }

    private static (PlayerElectrification Shock, PlayerVitals Vitals) Shock()
    {
        RaidInventory inventory = new(TestGameData.Items, InventoryTests.StandardLoadout());
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage, inventory, TestGameData.Data.PlayerDowned);
        return (new PlayerElectrification(vitals), vitals);
    }

    private static (bool Stunned, bool Slowed, bool Immune) At(PlayerElectrification shock, double now) =>
        (shock.IsStunned(now), shock.IsSlowed(now), shock.IsImmune(now));

    // A possessed player past the spawn-in effect, with its abilities granted.
    private static (ScriptedPlayer Session, double At, uint Frame) Ready(PlayerLoadout? loadout = null)
    {
        ScriptedPlayer session = new(loadout: loadout ?? InventoryTests.StandardLoadout());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 10; step++)
        {
            Frames(session, ref frame, 0);
            session.Service(at = Math.Max(at + 0.1, 100 + SpawnInEffect.Seconds + (0.1 * step)));
        }

        return (session, at, frame);
    }

    // Three standing input frames, with these weapon controls on the last one, and one more so that it is simulated.
    private static void Frames(ScriptedPlayer session, ref uint frame, ulong weaponFlags)
    {
        session.Input(frame, frame + 3, position: session.Member.Spawn.Location, weaponFlags: weaponFlags);
        session.Input(frame + 3, frame + 4, position: session.Member.Spawn.Location, weaponFlags: weaponFlags & ~(1UL << WeaponProtocol.FirePressedBit));
        frame += 4;
    }

    private static NetGameplayTag[] Tags(GameplayEffectDefinition effect) =>
        [.. effect.GrantedTags.Select(TestGameData.Data.GameplayTags.Find).OfType<NetGameplayTag>()];

    // The class default the client was given for an effect.
    private static ulong EffectDefault(ScriptedPlayer session, GameplayEffectDefinition effect)
    {
        AbilityGrant grant = WorldState.EffectClass(effect.EffectClass);
        return session.Sent.Where(bunch => bunch.PackageExports)
            .SelectMany(bunch => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Values.OfType<StaticObjectExport>())
            .First(record => record.Path == $"Default__{grant.ClassName}").Guid;
    }

    // The current values of the speed attribute the client was sent.
    private static List<float> Speeds(ScriptedPlayer session) =>
        [.. InventoryTests.AttributeDeliveries(session).Select(values => values.GetValueOrDefault($"{PropertyNames.MaxSpeedModifier}.{PropertyNames.CurrentValue}")).OfType<float>()];

    private static int Count(ScriptedPlayer session, StableSubobjectContent content) => Count(session, Bunches.Actor(ChannelLayout.Pawn, content.Write));

    // Bunches the client got with this payload, on whatever channel.
    private static int Count(ScriptedPlayer session, ChannelBunch expected) => session.Sent.Count(bunch => !bunch.PackageExports
        && bunch.PayloadBits == expected.PayloadBits && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload));
}
