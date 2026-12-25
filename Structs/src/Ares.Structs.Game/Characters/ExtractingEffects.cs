namespace Ares.Structs.Game.Characters;

/// <summary>The effect of the seat of an extraction capsule on the raider in it, as its class defines it.</summary>
public static class ExtractingEffects
{
    /// <summary>What keeps the raider in the seat: it lasts until they are out of it.</summary>
    public static GameplayEffectDefinition Immobilized { get; } = new(GameNames.ExtractingEffects.Immobilized, GameplayEffectDurationPolicy.Infinite, null, 0, false,
        GameplayPeriodInhibitionPolicy.NeverReset, [], [], GameNames.ExtractingTags.ImmobilizedGranted, [], [], []);
}
