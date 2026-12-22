using Ares.Common.Game;
using Ares.Common.Game.Skills;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.Skills;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>A raider's skills in a raid with the game's skills: what the server does with them, and what the clients are shown.</summary>
public sealed class PlayerSkillTests
{
    // The skill that raises the carrying limit.
    internal static CharacterSkillDefinition CarryWeight =>
        TestGameData.Data.Skills.Registry.Levelable.Single(skill => skill.Effect.Modifiers.Any(modifier => modifier.Attribute == PropertyNames.MaxWeight));

    // A skill that is on or off, with a tag the character graph tracks.
    private static CharacterSkillDefinition Switched =>
        TestGameData.Data.Skills.Registry.Switched.First(skill => skill.Effect.GrantedTags.Any(tag => TestGameData.Data.Movement.FindGraphTag(tag) is not null));

    private static SkillRank[] EverySkill => [.. TestGameData.Data.Skills.All.Select(Highest)];

    [Fact]
    public void The_carry_weight_skill_raises_the_limit_the_client_is_shown()
    {
        ScriptedPlayer session = Ready(out _, out _, Highest(CarryWeight));
        float limit = (float)session.Member.Inventory.MaxWeight;
        float extra = (float)CarryWeight.LevelValues[^1];
        Dictionary<string, object?> attributes = InventoryTests.CharacterAttributes(session);
        Assert.Equal(limit, attributes[$"{PropertyNames.MaxWeight}.{PropertyNames.BaseValue}"]);
        Assert.Equal(limit + extra, attributes[$"{PropertyNames.MaxWeight}.{PropertyNames.CurrentValue}"]);
        Assert.Equal(1, EffectsShown(session, CarryWeight, extra));
    }

    [Fact]
    public void A_raider_slows_down_only_above_the_raised_limit()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at, Highest(CarryWeight));
        ScriptedPlayer unskilled = Ready(out uint otherFrame, out double otherAt);
        double limit = session.Member.Inventory.MaxWeight;
        double extra = CarryWeight.LevelValues[^1];
        Load(session, limit + (extra / 2));
        Load(unskilled, limit + (extra / 2));
        Run(session, ref frame, ref at);
        Run(unskilled, ref otherFrame, ref otherAt);
        Assert.InRange(session.Member.Inventory.Weight, limit + 0.01, limit + extra);
        Assert.Equal(CarriedMovement.None, session.Channels.MovementLoad);
        Assert.Equal(CarriedLoad.OverEncumbered, unskilled.Channels.MovementLoad.Load);

        Load(session, limit + extra + 0.01);
        session.Sent.Clear();
        Run(session, ref frame, ref at);
        Assert.Equal(CarriedMovement.Of((float)session.Member.Inventory.Weight, (float)(limit + extra), RaidSettings.DefaultOverweightSlowdownPercent), session.Channels.MovementLoad);
        Assert.Equal(CarriedLoad.OverEncumbered, session.Channels.MovementLoad.Load);
    }

    [Fact]
    public void A_weight_change_keeps_the_limits_base_and_current_values()
    {
        ScriptedPlayer session = Ready(out uint frame, out double at, new SkillRank(CarryWeight.AssetId, 1));
        Assert.Contains(session.Sent, bunch => ChangesAbilities(session, bunch));
        session.Sent.Clear();
        Load(session, session.Member.Inventory.Weight + 1);
        Run(session, ref frame, ref at);
        float limit = (float)session.Member.Inventory.MaxWeight;
        Dictionary<string, object?> attributes = Assert.Single(InventoryTests.AttributeDeliveries(session),
            values => values.ContainsKey($"{PropertyNames.MaxWeight}.{PropertyNames.CurrentValue}"));
        Assert.Equal(limit, attributes[$"{PropertyNames.MaxWeight}.{PropertyNames.BaseValue}"]);
        Assert.Equal(limit + (float)CarryWeight.LevelValues[0], attributes[$"{PropertyNames.MaxWeight}.{PropertyNames.CurrentValue}"]);
        // The client has the skill's effect already: nothing about effects follows.
        Assert.DoesNotContain(session.Sent, bunch => ChangesAbilities(session, bunch));
    }

    [Fact]
    public void Every_client_reads_the_skills_from_the_characters_frames()
    {
        // The raid acts on a skill that is on or off too, which no shipped one is yet.
        RaidGameData raid = new(TestGameData.Data, ShippedContent.Value, appliedSkills: [CarryWeight.LevelTag!, Switched.Effect.GrantedTags[0]]);
        (Dictionary<int, PendulumSlot> own, Dictionary<int, PendulumSlot> observed) = FramesOf(raid, EverySkill);
        AssertSkills(own, Switched);
        AssertSkills(observed, Switched);
    }

    [Fact]
    public void No_client_is_shown_a_skill_raid_does_not_act_on()
    {
        (Dictionary<int, PendulumSlot> own, Dictionary<int, PendulumSlot> observed) = FramesOf(TestGameData.Raid, EverySkill);
        AssertSkills(own, null);
        AssertSkills(observed, null);

        // Nor its effect, and the server's rules do not see it either.
        ScriptedPlayer session = Ready(out _, out _, EverySkill);
        Assert.Equal(1, EffectsShown(session, CarryWeight, (float)CarryWeight.LevelValues[^1]));
        CharacterSkillRegistry registry = TestGameData.Data.Skills.Registry;
        CharacterSkillDefinition[] others = [.. registry.Levelable.Concat(registry.Switched).Where(skill => skill != CarryWeight)];
        Assert.All(others.Where(skill => skill.IsLevelable), skill => Assert.Equal(0, EffectsShown(session, skill, (float)skill.LevelValues[^1])));
        Assert.All(others.SelectMany(skill => skill.LevelTag is { } tag ? [tag] : skill.Effect.GrantedTags), tag => Assert.False(session.Member.Skills.Has(tag)));
    }

    // The frames of a raider with these skills: what their own client and another player's know.
    private static (Dictionary<int, PendulumSlot> Own, Dictionary<int, PendulumSlot> Observed) FramesOf(RaidGameData raid, SkillRank[] skills)
    {
        ScriptedPlayer watcher = new(loadout: InventoryTests.StandardLoadout(), gameData: raid);
        ScriptedPlayer raider = new(watcher, 43, InventoryTests.StandardLoadout() with { UserId = 43, Skills = skills });
        watcher.Possess();
        raider.Possess();
        watcher.Settle(30, 100);
        (uint frame, double at) = OwnFrames(raider, out Dictionary<int, PendulumSlot> own);

        Vector3D position = raider.Member.Spawn.Location;
        (int channel, _) = MultiplayerTests.Watch(watcher, raider, ref frame, ref at, position);

        // Once the client confirmed no frame for its whole history, a full frame follows, which holds everything it knows.
        uint confirmed = raider.Member.Motion!.Tick;
        while (raider.Member.Motion!.Tick - confirmed < PendulumFrames.History)
        {
            raider.Input(frame, frame + 3, position: position);
            frame += 3;
            watcher.LoseNextPacket = true;
            watcher.Service(at += 0.1);
        }

        raider.Input(frame, frame + 3, position: position);
        watcher.Sent.Clear();
        watcher.HoldAcknowledgements = true;
        watcher.Service(at + 0.1);
        return (own, watcher.PawnFrame([], channel, PendulumCodec.Others));
    }

    [Fact]
    public void A_raider_without_skills_has_none_in_their_frames()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        OwnFrames(session, out Dictionary<int, PendulumSlot> own);
        PendulumSlot node = CharacterSkillsTests.Node(own);
        Assert.Equal(0UL, CharacterSkillsTests.Switched(node));
        Assert.All(Enumerable.Range(0, CharacterSkillRegistry.Capacity), index => Assert.Equal(0, CharacterSkillsTests.LevelAt(node, index)));
    }

    [Fact]
    public void A_reconnected_client_is_shown_the_skills_again()
    {
        ScriptedPlayer session = Ready(out _, out _, Highest(CarryWeight));
        ScriptedPlayer again = new(session, session.Principal.UserId, reserved: true);
        again.Possess();
        (uint frame, double at) = again.Settle(30, 200);
        Run(again, ref frame, ref at);
        Assert.Same(session.Member, again.Member);
        Assert.Equal(1, EffectsShown(again, CarryWeight, (float)CarryWeight.LevelValues[^1]));
    }

    [Fact]
    public void The_model_can_carry_every_skill_of_the_game()
    {
        CharacterSkillRegistry registry = TestGameData.Data.Skills.Registry;
        string[] switches = [.. registry.Switched.SelectMany(skill => skill.Effect.GrantedTags)];
        AppliedSkills all = new(TestGameData.Data.Skills, [.. registry.Levelable.Select(skill => skill.LevelTag!), .. switches]);
        CharacterSkills skills = new(TestGameData.Data, all, EverySkill);
        Assert.All(registry.Levelable, skill => Assert.Equal(skill.LevelValues[skill.MaxLevel - 1], skills.Value(skill.LevelTag!)));
        Assert.All(switches, tag => Assert.True(skills.Has(tag)));
    }

    // The carry weight skill's level is in the skill node, and with it at most this skill that is on or off: its bit there,
    // and its tag in the graph's tags and their mask. No other skill is in either.
    private static void AssertSkills(IReadOnlyDictionary<int, PendulumSlot> state, CharacterSkillDefinition? switched)
    {
        CharacterSkillRegistry registry = TestGameData.Data.Skills.Registry;
        PendulumSlot node = CharacterSkillsTests.Node(state);
        Assert.Equal(switched is null ? 0UL : 1UL << registry.IndexOf(switched)!.Value, CharacterSkillsTests.Switched(node));
        int carryWeight = registry.IndexOf(CarryWeight)!.Value;
        Assert.All(Enumerable.Range(0, CharacterSkillRegistry.Capacity),
            index => Assert.Equal(index == carryWeight ? CarryWeight.MaxLevel : 0, CharacterSkillsTests.LevelAt(node, index)));
        ulong every = Bits(registry.Switched.SelectMany(skill => skill.Effect.GrantedTags));
        ulong shown = Bits(switched?.Effect.GrantedTags ?? []);
        Assert.Equal((shown, shown), (CharacterSkillsTests.GraphTags(state) & every, CharacterSkillsTests.GraphTagMask(state) & every));
        return;

        static ulong Bits(IEnumerable<string> tags) => tags.Aggregate(0UL, (bits, tag) => bits | (TestGameData.Data.Movement.FindGraphTag(tag)?.Mask ?? 0));
    }

    // Decodes the character's frames for its own client from the one it opens with to the last while its items are set up.
    private static (uint Frame, double At) OwnFrames(ScriptedPlayer session, out Dictionary<int, PendulumSlot> state)
    {
        state = session.SpawnState;
        (uint frame, double at) = (30, 100);
        for (int step = 0; step < 10 && session.Channels.BlackboardFrames < ScriptedPlayer.SettledFrames; step++)
        {
            int frames = session.Channels.BlackboardFrames;
            session.Sent.Clear();
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(at += 0.1);
            frame += 3;
            if (session.Channels.BlackboardFrames > frames)
            {
                state = session.PawnFrame(state);
            }
        }

        return (frame, at);
    }

    internal static SkillRank Highest(CharacterSkillDefinition skill) => new(skill.AssetId, skill.MaxLevel);

    // Whether a bunch updates the character's ability system, which holds its active effects.
    private static bool ChangesAbilities(ScriptedPlayer session, ChannelBunch bunch)
    {
        if (bunch is not { Channel: ChannelLayout.Pawn, PackageExports: false, Opened: false })
        {
            return false;
        }

        try
        {
            return StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Guid == session.Player.AbilitySystem;
        }
        catch (InvalidPacketException)
        {
            return false;
        }
    }

    // How many times the client was sent this skill's effect among its character's active effects: at any service, as the
    // effect after the spawn-in one, which is still there or already removed.
    private static int EffectsShown(ScriptedPlayer session, CharacterSkillDefinition skill, float magnitude)
    {
        string name = $"Default__{WorldState.EffectClass(skill.Effect.EffectClass).ClassName}";
        if (session.Sent.Where(bunch => bunch.PackageExports)
            .SelectMany(bunch => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Values.OfType<StaticObjectExport>())
            .FirstOrDefault(record => record.Path == name) is not { Guid: var definition })
        {
            return 0;
        }

        SelfEffect effect = new(definition, ActiveGameplayEffects.InfiniteDuration, 0) { ModifierMagnitudes = [magnitude] };
        ActiveEffectKeys spawning = ActiveEffectKeys.Initial.Next with { LastId = 1 };
        ChannelBunch[] expected =
        [
            .. session.ServiceTimes.SelectMany(at => new[] { spawning, spawning.Next }.Select(keys =>
                Bunches.Actor(ChannelLayout.Pawn, session.Raid.State.SelfEffectsAdded(session.Player, [effect], session.Raid.WorldSeconds(at), keys).Content.Write))),
        ];
        return session.Sent.Count(bunch => expected.Any(shown => bunch.Channel == shown.Channel && !bunch.PackageExports && bunch.PayloadBits == shown.PayloadBits
            && bunch.Payload.AsSpan(0, shown.Payload.Length).SequenceEqual(shown.Payload)));
    }

    private static void Load(ScriptedPlayer session, double weight)
    {
        ushort item = session.Member.Inventory.Items.UnitWeights.Where(entry => entry.Value <= CarryWeight.LevelValues[^1] / 2).MaxBy(entry => entry.Value).Key;
        while (session.Member.Inventory.Weight < weight)
        {
            Assert.Equal(1, session.Member.Inventory.PickUp(new ContainerItem(item, Guid.NewGuid(), 1, 1)));
        }
    }

    // A possessed raider with these skills, past the spawn-in effect, with its abilities granted.
    private static ScriptedPlayer Ready(out uint frame, out double at, params SkillRank[] skills)
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });
        session.Possess();
        (frame, at) = session.Settle(30, 100);
        at += SpawnInEffect.Seconds;
        Run(session, ref frame, ref at);
        return session;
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
}
