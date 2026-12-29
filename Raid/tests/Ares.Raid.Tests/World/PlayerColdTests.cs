using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The cold of a map condition: a raider cools outdoors, freezes, and warms up indoors.</summary>
public sealed class PlayerColdTests
{
    private const string ColdSnap = "Frostbite";
    private const double Precision = 1e-6;

    // Cools in 100 s after 10 s of grace, freezes below 0.2, warms up in 20 s.
    private static readonly ColdExposure s_exposure = new(CoolSeconds: 100, WarmSeconds: 20, SnowSeconds: 50, SnowMeltSeconds: 10, SnowWetnessPoint: 0.5, GraceSeconds: 10,
        FreezingTemperature: 0.2);

    [Fact]
    public void A_raider_outdoors_cools_after_the_grace_period_and_gets_covered_in_snow()
    {
        PlayerCold cold = Cold(out _);
        Assert.Equal(0, Outdoors(cold, 0, 10));
        Assert.Equal(ColdLevels.Warm, cold.Levels);

        Assert.Equal(0, Outdoors(cold, 10, 35));
        Assert.Equal(0.75, cold.Levels.Temperature, Precision);
        Assert.Equal(0.5, cold.Levels.Snow, Precision);
        Assert.False(cold.Levels.Indoors);
    }

    [Fact]
    public void Below_the_freezing_temperature_the_cold_hurts_each_second_until_the_raider_finds_shelter()
    {
        PlayerCold cold = Cold(out _);
        Assert.Equal(0, Outdoors(cold, 0, 90));
        Assert.Null(cold.FreezingSince);

        // It freezes from a little after 90 s: five seconds have passed at 95.5 s.
        Assert.Equal(5, Outdoors(cold, 90, 95.5));
        Assert.NotNull(cold.FreezingSince);

        Assert.Equal(0, cold.Advance(true, 0, 95.6));
        Assert.Null(cold.FreezingSince);
        Assert.True(cold.Levels.Indoors);

        // Warmed by a tenth of a second only, the raider freezes at once outdoors, and is hurt a second later.
        Assert.Equal(0, cold.Advance(false, 0, 95.7));
        Assert.Equal(95.7, cold.FreezingSince);
        Assert.Equal(0, cold.Advance(false, 0, 96.6));
        Assert.Equal(1, cold.Advance(false, 0, 96.7 + Precision));
    }

    [Fact]
    public void Indoors_a_raider_warms_up_and_the_snow_melts_and_wets_them()
    {
        PlayerCold cold = Cold(out _);
        _ = Outdoors(cold, 0, 60);
        Assert.Equal((0.5, 1), (Math.Round(cold.Levels.Temperature, 6), Math.Round(cold.Levels.Snow, 6)));

        for (int step = 0; step <= 50; step++)
        {
            Assert.Equal(0, cold.Advance(true, 0, 60 + (step * 0.1)));
        }

        Assert.Equal(0.75, cold.Levels.Temperature, Precision);
        Assert.Equal(0.5, cold.Levels.Snow, Precision);
        Assert.InRange(cold.Levels.Wetness, 0.48, 0.52);

        for (int step = 51; step <= 200; step++)
        {
            Assert.Equal(0, cold.Advance(true, 0, 60 + (step * 0.1)));
        }

        Assert.Equal(new ColdLevels(1, 0, 0, true), cold.Levels);
    }

    [Fact]
    public void A_downed_raider_still_freezes_and_a_dead_one_does_not()
    {
        PlayerCold cold = Cold(out PlayerVitals vitals);
        Assert.Equal(5, Outdoors(cold, 0, 95.5));
        Assert.True(vitals.Down());
        Assert.Equal(1, cold.Advance(false, 0, 96.5));
        Assert.True(vitals.Kill());
        Assert.Null(cold.FreezingSince);
        Assert.Equal(0, cold.Advance(false, 0, 120));
    }

    [Fact]
    public void A_raid_without_the_condition_has_no_cold()
    {
        ScriptedPlayer session = new();
        Assert.Null(session.Member.Cold);
        Assert.Single(session.Raid.SpawnedActors);
        Assert.Empty(session.Player.RoundComponents);
    }

    [Fact]
    public void Every_client_gets_the_actor_that_brings_the_cold_and_the_component_that_shows_it()
    {
        ScriptedPlayer session = new(condition: Condition());
        session.Possess();

        SpawnedWorldActor actor = Assert.Single(session.Raid.SpawnedActors, spawned => spawned.Channel != ChannelLayout.GameState);
        Assert.Contains(session.Raid.Imports.Exports.Records.Values.OfType<StaticObjectExport>(),
            record => record.Guid == actor.Archetype && record.Path == "Default__BP_ColdSnap_C");
        Assert.Single(session.Sent, bunch => bunch.Channel == actor.Channel && bunch.Opened);

        ulong component = Assert.Single(session.Player.RoundComponents);
        DynamicSubobjectContent creation = Assert.Single(session.Raid.State.RoundComponentCreation(session.Player));
        Assert.Equal((component, session.Raid.Imports.Classes["/Script/Angelscript.ColdSnapCharacterComponent"]), (creation.Guid, creation.ClassGuid));
        Assert.Contains(session.Sent, bunch => bunch.Channel == ChannelLayout.Pawn && Holds(bunch, creation));
    }

    [Fact]
    public void Snowblind_brings_its_cold_and_shows_its_wind_without_being_pushed_by_it()
    {
        RoundConfiguration snowblind = TestGameData.Data.MapConditions["Blizzard"];
        Assert.Equal(["/Script/Angelscript.BlizzardWind", "/Script/Angelscript.ColdSnapActor"],
            WorldState.KnownActors(snowblind).Select(actor => actor.ScriptClass).Order(StringComparer.Ordinal));
        Assert.Equal(["/Script/Angelscript.BlizzardWindCharacterComponent", "/Script/Angelscript.ColdSnapCharacterComponent"],
            WorldState.KnownComponents(snowblind).Order(StringComparer.Ordinal));
        Assert.Null(snowblind.Wind);
    }

    [Fact]
    public void A_freezing_raider_loses_health_under_the_shield_and_is_shown_why()
    {
        // Freezes at once: no grace, and cold within a second.
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout(), condition: Condition(new ColdExposure(CoolSeconds: 1, GraceSeconds: 0)));
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        double health = session.Member.Vitals.Health;
        double shield = session.Member.Vitals.Shield.Health;
        for (int step = 0; step < 60; step++)
        {
            session.Service(at += 0.05);
        }

        Assert.NotNull(session.Member.Cold!.FreezingSince);
        Assert.Equal(shield, session.Member.Vitals.Shield.Health);
        Assert.NotEmpty(session.Raid.PlayerDamage.Events);
        Assert.Equal(health - (FreezingEffect.MapCondition.Damage * session.Raid.PlayerDamage.Events.Count), session.Member.Vitals.Health, Precision);
        AbilityGrant grant = WorldState.EffectClass(FreezingEffect.MapCondition.Definition.EffectClass);
        Assert.Contains(session.Sent.Where(bunch => bunch.PackageExports)
            .SelectMany(bunch => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Values.OfType<StaticObjectExport>()),
            record => record.Path == $"Default__{grant.ClassName}");
    }

    [Fact]
    public void Other_players_see_the_freezing_tag_come_and_go()
    {
        ScriptedPlayer first = new(condition: Condition(new ColdExposure(CoolSeconds: 1, WarmSeconds: 0.001, GraceSeconds: 0)));
        ScriptedPlayer second = new(first, 43);
        first.Possess();
        second.Possess();
        (_, double at) = first.Settle(30, 101);
        (_, at) = second.Settle(30, at);
        for (int step = 0; step < 40; step++)
        {
            second.Service(at += 0.05);
        }

        Assert.NotNull(first.Member.Cold!.FreezingSince);
        NetGameplayTag tag = TestGameData.Data.GameplayTags.Find(GameNames.FreezingTags.Freezing)!.Value;
        ChannelBunch freezes = Bunches.Actor(0, first.Raid.State.TagCountChange(first.Player, [], [tag]).Write);
        ChannelBunch thawed = Bunches.Actor(0, first.Raid.State.TagCountChange(first.Player, [tag], []).Write);
        Assert.Single(second.Sent, bunch => Same(bunch, freezes));
        Assert.DoesNotContain(second.Sent, bunch => Same(bunch, thawed));

        // A moment of shelter warms the raider up: it takes most of a second outdoors to freeze again.
        Assert.Equal(0, first.Member.Cold.Advance(true, 0, first.Raid.WorldSeconds(at += 0.01)));
        Assert.Null(first.Member.Cold.FreezingSince);
        second.Service(at += 0.01);
        second.Service(at + 0.01);
        Assert.Single(second.Sent, bunch => Same(bunch, thawed));
        return;

        static bool Same(ChannelBunch bunch, ChannelBunch expected) => !bunch.PackageExports && bunch.PayloadBits == expected.PayloadBits
            && bunch.Payload.AsSpan(0, expected.Payload.Length).SequenceEqual(expected.Payload);
    }

    [Fact]
    public void The_cold_waits_to_be_shown_until_the_character_is_off_a_ladder()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout(), condition: Condition(new ColdExposure(CoolSeconds: 60, GraceSeconds: 0)));
        session.Possess();
        (uint input, double at) = session.Settle(30, 100);
        Ladder ladder = session.Raid.Ladders.Ladders.Where(candidate => candidate.Cell == session.Door.Cell).MaxBy(candidate => candidate.Height)!;
        Vector3D position = LadderLine.From(TestGameData.Dam.Ladders[ladder.Index]).Origin;
        Move(5, 0);
        int entry = LadderLogic.InteractionComponents.ToList().FindIndex(component => component != LadderParameters.TopEntryInteraction);
        session.Input(input, input + 1, press: ladder.Interactions[entry], position: position);
        input++;
        session.Service(at += PawnBlackboard.TickSeconds);
        Move(2, 0);
        Assert.True(Character().OnLadder);

        int frames = session.Channels.BlackboardFrames;
        ColdLevels before = session.Member.Cold!.Levels;
        Move(150, 0);
        Assert.True(Character().OnLadder);
        Assert.True(session.Member.Cold.Levels.Moved(before));
        Assert.Equal(frames, session.Channels.BlackboardFrames);

        while (Character().OnLadder)
        {
            position = Character().Position;
            Move(1, -126);
            Assert.True(at < 160);
        }

        Move(10, 0);
        Assert.True(session.Channels.BlackboardFrames > frames);
        return;

        CharacterState Character() => session.Channels.SimulatedCharacter!.Value;

        void Move(int ticks, sbyte forward)
        {
            for (int tick = 0; tick < ticks; tick++)
            {
                session.Input(input, input + 1, position: position, forward: forward, buttons: forward == 0 ? MovementButtons.None : MovementButtons.Sprint);
                input++;
                session.Service(at += PawnBlackboard.TickSeconds);
            }
        }
    }

    [Fact]
    public void A_frame_shows_how_cold_the_character_is()
    {
        PawnMotion motion = new(default, Yaw: 0) { Cold = new ColdLevels(0.5, 0.25, 1, true) };
        PendulumSlot shown = Action(motion);

        Assert.Equal(2048UL, Value(shown, PawnBlackboard.ActionTemperatureField));
        Assert.Equal(1024UL, Value(shown, PawnBlackboard.ActionWetnessField));
        Assert.Equal(4095UL, Value(shown, PawnBlackboard.ActionSnowField));
        Assert.Equal(PawnBlackboard.IndoorsActionFlag, Value(shown, PawnBlackboard.ActionFlagsField) & PawnBlackboard.IndoorsActionFlag);

        // Without a cold the character is warm and dry.
        PendulumSlot warm = Action(motion with { Cold = null });
        Assert.Equal((4095UL, 0UL, 0UL),
            (Value(warm, PawnBlackboard.ActionTemperatureField), Value(warm, PawnBlackboard.ActionWetnessField), Value(warm, PawnBlackboard.ActionSnowField)));
        return;

        static PendulumSlot Action(PawnMotion motion) =>
            PawnBlackboardFrames.State(TestGameData.Data, PawnBlackboardFrames.FirstTick, motion, 0)[PawnBlackboard.ActionStateSlot];

        static ulong Value(PendulumSlot slot, int field) => PendulumCodec.Integer(PendulumRegistry.Descriptors[slot.DescriptorId!.Value].Fields[field], slot.Value);
    }

    [Theory]
    [InlineData(1, 0.99, false)]
    [InlineData(1, 0.98, true)]
    [InlineData(0.005, 0, true)]
    [InlineData(0.995, 1, true)]
    [InlineData(1, 1, false)]
    public void A_small_step_of_a_level_is_not_worth_a_frame(double shown, double now, bool moved)
    {
        ColdLevels others = new(0.5, 0.4, 0.3, true);
        Assert.Equal(moved, (others with { Temperature = now }).Moved(others with { Temperature = shown }));
        Assert.Equal(moved, (others with { Wetness = now }).Moved(others with { Wetness = shown }));
        Assert.Equal(moved, (others with { Snow = now }).Moved(others with { Snow = shown }));
    }

    [Fact]
    public void Snow_and_wetness_are_shown_until_they_are_gone_though_the_raider_is_warm_before()
    {
        // Warm again in 2 s, while most of the snow takes 8 s to melt.
        PlayerCold cold = new(s_exposure with { WarmSeconds = 5 }, new ScriptedPlayer().Member.Vitals, FreezingEffect.MapCondition, false);
        _ = Outdoors(cold, 0, 50);
        ColdLevels shown = cold.Levels;
        ColdLevels warm = default;
        for (int step = 1; step <= 300; step++)
        {
            _ = cold.Advance(true, 0, 50 + (step * 0.1));
            if (cold.Levels.Crossed(shown) || (step % 20 == 0 && cold.Levels.Moved(shown)))
            {
                shown = cold.Levels;
            }

            if (warm == default && cold.Levels.Temperature.Equals(1))
            {
                warm = cold.Levels;
            }
        }

        Assert.True(warm is { Snow: > 0, Wetness: > 0 }, warm.ToString());
        Assert.Equal(new ColdLevels(1, 0, 0, true), shown);
    }

    private static RoundConfiguration Condition(ColdExposure? exposure = null)
    {
        RoundConfiguration condition = TestGameData.Data.MapConditions[ColdSnap];
        return exposure is null ? condition : condition with { Cold = exposure };
    }

    private static PlayerCold Cold(out PlayerVitals vitals)
    {
        vitals = new ScriptedPlayer().Member.Vitals;
        return new PlayerCold(s_exposure, vitals, FreezingEffect.MapCondition, false);
    }

    // Stands outdoors, advanced ten times a second; returns how many times the cold hurt.
    private static int Outdoors(PlayerCold cold, double from, double until)
    {
        int hurt = 0;
        for (int step = 0; from + (step * 0.1) <= until + Precision; step++)
        {
            hurt += cold.Advance(false, 0, from + (step * 0.1));
        }

        return hurt;
    }

    // Whether a bunch holds a block, at whatever bit it starts.
    private static bool Holds(ChannelBunch bunch, DynamicSubobjectContent block)
    {
        BitWriter writer = new();
        block.Write(writer);
        string content = Bits(writer.ToArray(), writer.Length);
        return Bits(bunch.Payload, bunch.PayloadBits).Contains(content, StringComparison.Ordinal);
    }

    private static string Bits(byte[] bytes, long count) => string.Concat(Enumerable.Range(0, (int)count).Select(bit => (bytes[bit / 8] >> (bit % 8)) & 1));
}
