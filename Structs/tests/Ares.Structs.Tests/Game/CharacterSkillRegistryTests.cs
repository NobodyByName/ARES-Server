using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Skills;

namespace Ares.Structs.Tests.Game;

/// <summary>How character skills are numbered in a raider's skill state.</summary>
public sealed class CharacterSkillRegistryTests
{
    [Fact]
    public void SkillsAreNumberedByNameApartByKind()
    {
        CharacterSkillDefinition walk = Switched("DA_Walk", 1);
        CharacterSkillDefinition climb = Levelable("DA_Climb", 2);
        CharacterSkillDefinition bash = Switched("DA_Bash", 3);
        CharacterSkillDefinition roll = Levelable("DA_Roll", 4);

        CharacterSkillRegistry registry = new([walk, roll, climb, bash]);

        Assert.Equal([climb, roll], registry.Levelable);
        Assert.Equal([bash, walk], registry.Switched);
        Assert.Equal((0, 1, 0, 1), (registry.IndexOf(climb), registry.IndexOf(roll), registry.IndexOf(bash), registry.IndexOf(walk)));
    }

    [Fact]
    public void NamesCompareInLowerCaseSoAnUnderscoreSortsBeforeLetters()
    {
        CharacterSkillDefinition plain = Levelable("DA_Climb", 1);
        CharacterSkillDefinition suffixed = Levelable("DA_Climb_New", 2);
        CharacterSkillDefinition longer = Levelable("DA_ClimbSpeed", 3);
        CharacterSkillDefinition upper = Levelable("DA_CLIMBa", 4);

        Assert.Equal([plain, suffixed, upper, longer], new CharacterSkillRegistry([longer, upper, suffixed, plain]).Levelable);
    }

    [Fact]
    public void SkillsOfTheFirstTreeHaveNoNumber()
    {
        CharacterSkillDefinition retired = Levelable("DA_A", 1) with { TreeVersion = CharacterSkillAssets.FirstTreeVersion };
        CharacterSkillDefinition augment = Levelable("DA_B", 2) with { TreeVersion = 0 };

        CharacterSkillRegistry registry = new([retired, augment]);

        Assert.Null(registry.IndexOf(retired));
        Assert.Equal(0, registry.IndexOf(augment));
    }

    [Fact]
    public void MoreSkillsThanTheStateHoldsOrTwoOfOneNameAreRefused()
    {
        CharacterSkillDefinition[] full = [.. Enumerable.Range(0, CharacterSkillRegistry.Capacity).Select(index => Levelable($"DA_{index:D3}", index + 1))];

        Assert.Equal(CharacterSkillRegistry.Capacity, new CharacterSkillRegistry(full).Levelable.Length);
        Assert.Throws<ArgumentException>(() => new CharacterSkillRegistry([.. full, Levelable("DA_One_More", 1000)]));
        Assert.Throws<ArgumentException>(() => new CharacterSkillRegistry([Levelable("DA_Same", 1), Switched("DA_SAME", 2)]));
    }

    // The skill node: one 64-bit set of the skills that are on or off, then a level of up to 8 for each skill with values;
    // the owner and the other clients get every one of them.
    [Fact]
    public void TheSkillNodeHasRoomForEverySkillTheRegistryNumbers()
    {
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[CharacterSkillState.DescriptorId].Fields;

        Assert.Equal(CharacterSkillState.FirstLevelField + CharacterSkillRegistry.Capacity, fields.Count);
        Assert.Equal(CharacterSkillRegistry.Capacity, Assert.IsType<PendulumBitSetField>(fields[CharacterSkillState.SwitchedField]).BitCount);
        Assert.All(fields.Skip(CharacterSkillState.FirstLevelField), field => Assert.True(Assert.IsType<PendulumScalarField>(field).Maximum >= 5));
        Assert.All(fields, field => Assert.Equal(PendulumFieldFlags.Owner | PendulumFieldFlags.Others, field.Flags & (PendulumFieldFlags.Owner | PendulumFieldFlags.Others)));
        Assert.Single(PawnBlackboard.InitialState, variable => variable.DescriptorId == CharacterSkillState.DescriptorId);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(1, 2.0)]
    [InlineData(3, 6.0)]
    [InlineData(4, null)]
    public void ALevelHasItsValueOrNone(int level, double? value) => Assert.Equal(value, Levelable("DA_Climb", 1).ValueAt(level));

    private static CharacterSkillDefinition Levelable(string name, long assetId) =>
        new(name, assetId, null, CharacterSkillCategory.Mobility, 3, 2, Effect(name), $"SkillData.{name}", [2, 4, 6]);

    private static CharacterSkillDefinition Switched(string name, long assetId) => new(name, assetId, null, CharacterSkillCategory.Mobility, 1, 2, Effect(name), null, []);

    private static GameplayEffectDefinition Effect(string name) =>
        new($"/Game/Skills/GE_{name}.GE_{name}_C", GameplayEffectDurationPolicy.Infinite, null, 0, false, GameplayPeriodInhibitionPolicy.NeverReset, [], [], [], [], [], []);
}
