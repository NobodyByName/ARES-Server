using Ares.Common.Game.Skills;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Skills;

namespace Ares.Raid.Tests.World;

/// <summary>What the skills a player brings into a raid do to the character, with made-up skills of each kind.</summary>
public sealed class CharacterSkillsTests
{
    private const string MaxWeight = "MaxWeight";

    private static readonly GameDataSet s_data = SyntheticGameData.Create();

    // The tag of the skill that is on or off.
    private static readonly string s_whistle = SyntheticSkills.Whistle.Effect.GrantedTags[0];

    private static readonly string[] s_allTags = [SyntheticSkills.Strength.LevelTag!, SyntheticSkills.Landing.LevelTag!, s_whistle];

    [Fact]
    public void A_skill_changes_its_attribute_by_the_value_of_its_rank()
    {
        CharacterSkills skills = Skills(new SkillRank(SyntheticSkills.Strength.AssetId, 2));
        Assert.Equal(55, skills.Attribute(MaxWeight, 50));
        Assert.Equal(60, skills.Attribute(MaxWeight, 55));
        Assert.Equal(100, skills.Attribute("Health", 100));
        SkillEffect effect = Assert.Single(skills.Effects);
        Assert.Same(SyntheticSkills.Strength.Effect, effect.Definition);
        Assert.Equal([5.0], effect.Magnitudes);
    }

    [Fact]
    public void Game_code_reads_a_skills_value_or_whether_it_is_on()
    {
        CharacterSkills skills = Skills(new SkillRank(SyntheticSkills.Landing.AssetId, 1), new SkillRank(SyntheticSkills.Whistle.AssetId, 1));
        Assert.Equal(0.9, skills.Value(SyntheticSkills.Landing.LevelTag!));
        Assert.Equal(1, skills.Value(s_whistle));
        Assert.True(skills.Has(s_whistle));
        Assert.Null(skills.Value(SyntheticSkills.Strength.LevelTag!));
        Assert.False(skills.Has(SyntheticSkills.Strength.LevelTag!));
        Assert.Empty(skills.Effects);
    }

    [Fact]
    public void A_skill_of_the_first_tree_does_nothing()
    {
        CharacterSkills skills = Skills(new SkillRank(SyntheticSkills.Retired.AssetId, 1));
        Assert.False(skills.Has(Assert.Single(SyntheticSkills.Retired.Effect.GrantedTags)));
        Assert.Null(skills.InFrames);
    }

    [Fact]
    public void A_skill_raid_does_not_act_on_is_as_if_the_player_did_not_have_it()
    {
        CharacterSkills skills = new(s_data, new AppliedSkills(s_data.Skills, [SyntheticSkills.Landing.LevelTag!]),
            [new SkillRank(SyntheticSkills.Strength.AssetId, 3), new SkillRank(SyntheticSkills.Landing.AssetId, 2), new SkillRank(SyntheticSkills.Whistle.AssetId, 1)]);
        Assert.Equal(0.7, skills.Value(SyntheticSkills.Landing.LevelTag!));
        Assert.False(skills.Has(SyntheticSkills.Strength.LevelTag!));
        Assert.False(skills.Has(s_whistle));
        Assert.Equal(50, skills.Attribute(MaxWeight, 50));
        Assert.Empty(skills.Effects);
        Assert.Empty(skills.InFrames!.GraphTags);
        PendulumSlot node = Node(Frame(skills));
        Assert.Equal((2, 0, 0UL), (Level(node, SyntheticSkills.Landing), Level(node, SyntheticSkills.Strength), Switched(node)));
    }

    [Fact]
    public void A_tag_no_skill_of_the_game_has_stops_raid_at_startup()
    {
        Assert.Contains("Synthetic.Skill.Renamed", Assert.Throws<GameDataException>(() => new AppliedSkills(s_data.Skills, [s_whistle, "Synthetic.Skill.Renamed"])).Message, StringComparison.Ordinal);
        // One of the first skill tree is no skill the client knows.
        Assert.Throws<GameDataException>(() => new AppliedSkills(s_data.Skills, SyntheticSkills.Retired.Effect.GrantedTags));
    }

    [Fact]
    public void A_skill_the_game_does_not_have_or_not_at_that_rank_keeps_the_player_out()
    {
        Assert.Throws<WorldPreparationException>(() => Skills(new SkillRank(1, 1)));
        Assert.Throws<WorldPreparationException>(() => Skills(new SkillRank(SyntheticSkills.Strength.AssetId, SyntheticSkills.Strength.MaxLevel + 1)));
    }

    [Fact]
    public void A_frame_holds_the_level_or_the_bit_and_the_tag_of_each_skill()
    {
        IReadOnlyDictionary<int, PendulumSlot> before = Frame(Skills());
        IReadOnlyDictionary<int, PendulumSlot> after = Frame(Skills(new SkillRank(SyntheticSkills.Strength.AssetId, 3), new SkillRank(SyntheticSkills.Whistle.AssetId, 1)));

        PendulumSlot node = Node(after);
        Assert.Equal(3, Level(node, SyntheticSkills.Strength));
        Assert.Equal(0, Level(node, SyntheticSkills.Landing));
        Assert.Equal(1UL << s_data.Skills.Registry.IndexOf(SyntheticSkills.Whistle)!.Value, Switched(node));
        Assert.Equal(PendulumCodec.Integer(Fields[0], Node(before).Value), PendulumCodec.Integer(Fields[0], node.Value));

        // The tag of the skill that is on joins the graph's tags and their mask, beside the ones that are there.
        GraphTagBit whistle = s_data.Movement.FindGraphTag(s_whistle)!.Value;
        Assert.Equal((GraphTags(before) | whistle.Mask, GraphTagMask(before) | whistle.Mask), (GraphTags(after), GraphTagMask(after)));
        Assert.Equal(0UL, (GraphTags(before) | GraphTagMask(before)) & whistle.Mask);

        // Nothing else of the frame changes.
        int[] changed = [PawnBlackboard.GraphStateSlot, PawnBlackboard.SkillNodeSlot];
        Assert.All(before.Where(slot => !changed.Contains(slot.Key)), slot => Assert.Equal(slot.Value.Value, after[slot.Key].Value));
    }

    [Fact]
    public void A_skill_the_character_graph_has_no_tag_for_is_in_the_skill_node_alone()
    {
        GameDataSet data = new SyntheticGameData().With(content => content with { GraphStateTags = [.. content.GraphStateTags.Where(tag => tag != s_whistle)] }).Build();
        PawnSkills? shown = new CharacterSkills(data, new AppliedSkills(data.Skills, s_allTags), [new SkillRank(SyntheticSkills.Whistle.AssetId, 1)]).InFrames;
        Assert.Single(shown!.Node);
        Assert.Empty(shown.GraphTags);
    }

    [Fact]
    public void A_player_without_skills_changes_nothing()
    {
        CharacterSkills skills = Skills();
        Assert.Null(skills.InFrames);
        Assert.Equal(50, skills.Attribute(MaxWeight, 50));
        Assert.Empty(skills.Effects);
    }

    // The game's order: added, multiplied, divided, multiplied one by one, added last; a replacement wins over all of them.
    [Theory]
    [InlineData(GameplayModifierOperation.AddBase, 2, 3, 15)]
    [InlineData(GameplayModifierOperation.MultiplyAdditive, 1.5, 1.25, 17.5)]
    [InlineData(GameplayModifierOperation.DivideAdditive, 1.5, 1.5, 5)]
    [InlineData(GameplayModifierOperation.DivideAdditive, 0.5, 0.5, 10)]
    [InlineData(GameplayModifierOperation.MultiplyCompound, 1.5, 2, 30)]
    [InlineData(GameplayModifierOperation.AddFinal, 2, 3, 15)]
    [InlineData(GameplayModifierOperation.Override, 4, 7, 4)]
    public void Modifiers_of_the_same_operation_combine_as_in_the_game(GameplayModifierOperation operation, double first, double second, double expected)
    {
        AttributeModifiers modifiers = new([(Modifier(operation), first), (Modifier(operation), second)]);
        Assert.Equal(expected, modifiers.Current(MaxWeight, 10), 9);
    }

    [Fact]
    public void Modifiers_of_different_operations_apply_in_the_games_order()
    {
        AttributeModifiers modifiers = new(
        [
            (Modifier(GameplayModifierOperation.AddFinal), 1), (Modifier(GameplayModifierOperation.MultiplyCompound), 3),
            (Modifier(GameplayModifierOperation.DivideAdditive), 2), (Modifier(GameplayModifierOperation.MultiplyAdditive), 4),
            (Modifier(GameplayModifierOperation.AddBase), 5), (Modifier(GameplayModifierOperation.AddBase, ""), 1000),
        ]);
        Assert.Equal(((10 + 5) * 4 / 2.0 * 3) + 1, modifiers.Current(MaxWeight, 10), 9);

        AttributeModifiers replaced = new([(Modifier(GameplayModifierOperation.AddFinal), 1), (Modifier(GameplayModifierOperation.Override), 7), (Modifier(GameplayModifierOperation.AddBase), 5)]);
        Assert.Equal(7, replaced.Current(MaxWeight, 10));
    }

    private static IReadOnlyList<PendulumField> Fields => PendulumRegistry.Descriptors[CharacterSkillState.DescriptorId].Fields;

    internal static PendulumSlot Node(IReadOnlyDictionary<int, PendulumSlot> state) => Assert.Single(state.Values, slot => slot.DescriptorId == CharacterSkillState.DescriptorId);

    internal static ulong Switched(PendulumSlot node) => PendulumCodec.Integer(Fields[CharacterSkillState.SwitchedField], node.Value);

    internal static int LevelAt(PendulumSlot node, int index) => (int)PendulumCodec.Integer(Fields[CharacterSkillState.FirstLevelField + index], node.Value);

    // The graph's upper tag word, which holds the tags of the skills, and its mask.
    internal static ulong GraphTags(IReadOnlyDictionary<int, PendulumSlot> state) => GraphState(state, PawnBlackboard.GraphUpperTagsField);

    internal static ulong GraphTagMask(IReadOnlyDictionary<int, PendulumSlot> state) => GraphState(state, PawnBlackboard.GraphTagMaskField + 1);

    private static ulong GraphState(IReadOnlyDictionary<int, PendulumSlot> state, int field)
    {
        PendulumSlot graph = state[PawnBlackboard.GraphStateSlot];
        return PendulumCodec.Integer(PendulumRegistry.Descriptors[graph.DescriptorId!.Value].Fields[field], graph.Value);
    }

    private static int Level(PendulumSlot node, CharacterSkillDefinition skill) => LevelAt(node, s_data.Skills.Registry.IndexOf(skill)!.Value);

    private static IReadOnlyDictionary<int, PendulumSlot> Frame(CharacterSkills skills) =>
        PawnBlackboardFrames.State(s_data, PawnBlackboardFrames.FirstTick, new PawnMotion(default), 0, skills: skills.InFrames);

    // The skills of a raid that acts on every one of them.
    private static CharacterSkills Skills(params SkillRank[] ranks) => new(s_data, new AppliedSkills(s_data.Skills, s_allTags), ranks);

    private static GameplayEffectModifier Modifier(GameplayModifierOperation operation, string attribute = MaxWeight) =>
        new(attribute, operation, GameplayMagnitudeKind.SetByCaller, 0, 0, 0, null, GameplayAttributeSource.Source, false);
}
