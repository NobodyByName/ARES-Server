using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// The native gameplay effect chains (<see cref="GameplayEffectSchemas"/>) index the members the readers use where cooked
/// blocks store them, and a modifier's magnitude follows the attribute-based formula.
/// </summary>
public sealed class GameplayEffectSchemaTests
{
    [Theory]
    [InlineData(0, "DurationPolicy")]
    [InlineData(1, "DurationMagnitude")]
    [InlineData(3, "Period")]
    [InlineData(4, "bExecutePeriodicEffectOnApplication")]
    [InlineData(5, "PeriodicInhibitionPolicy")]
    [InlineData(6, "Modifiers")]
    public void GameplayEffectMembersSitAtTheirChainIndices(int index, string name)
    {
        Assert.Equal(name, GameplayEffectSchemas.GameplayEffect.At(index).Field?.Name);
    }

    [Fact]
    public void UnknownMembersStayUnknown()
    {
        Assert.Null(GameplayEffectSchemas.GameplayEffect.At(2).Field);
        Assert.Null(GameplayEffectSchemas.TagRequirements.At(2).Field);
        Assert.Equal("TagQuery", GameplayEffectSchemas.TagRequirements.At(3).Field?.Name);
    }

    [Fact]
    public void StructChainsHaveTheirStoredMemberCounts()
    {
        Assert.Equal((3, 9, 5, 5, 6, 8), (GameplayEffectSchemas.ScalableFloat.ChainLength, GameplayEffectSchemas.AttributeBasedFloat.ChainLength,
            GameplayEffectSchemas.CustomCalculationBasedFloat.ChainLength, GameplayEffectSchemas.ModifierMagnitude.ChainLength,
            GameplayEffectSchemas.ModifierInfo.ChainLength, GameplayEffectSchemas.EffectQuery.ChainLength));
        Assert.Same(GameplayEffectSchemas.GameplayEffect, GameplayEffectSchemas.ByPath[GameplayEffectSchemas.GameplayEffectClass]);
    }

    [Fact]
    public void AnAttributeBasedMagnitudeScalesTheAttribute()
    {
        GameplayEffectModifier bleed = new("DBNOHealth", GameplayModifierOperation.AddBase, GameplayMagnitudeKind.AttributeBased, -1.75, 0, 0,
            "DBNOBleedRateHealthPerSecond", GameplayAttributeSource.Source, false);
        GameplayEffectModifier offset = bleed with { PreMultiplyAdditive = 1, PostMultiplyAdditive = 0.5 };
        GameplayEffectModifier fixedValue = bleed with { MagnitudeKind = GameplayMagnitudeKind.ScalableFloat, BackingAttribute = null };

        Assert.Equal(-1.75, bleed.Magnitude(1));
        Assert.Equal(-1.3125, bleed.Magnitude(0.75));
        Assert.Equal(-3, offset.Magnitude(1));
        Assert.Equal(-1.75, fixedValue.Magnitude(0.5));
    }
}
