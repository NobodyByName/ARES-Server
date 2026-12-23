using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effects of a Tick that holds on to a raider, as their classes define them. The slow, the bites and the blocks last
/// for as long as it holds; the release, applied as it lets go, keeps every Tick from holding on for a while.
/// </summary>
public static class GrabbedEffects
{
    /// <summary>The value the slow gives the <c>MaxSpeedModifier</c> attribute.</summary>
    public const float SlowMaxSpeedModifier = 0.3f;

    /// <summary>Physical damage of one bite: the damage of the Tick's frame, which the effect takes as it is.</summary>
    public const double BiteDamage = 2;

    /// <summary>The slow.</summary>
    public static GameplayEffectDefinition Slow { get; } = Held(GameNames.GrabbedEffects.Slow, 0, true, GameplayPeriodInhibitionPolicy.NeverReset,
        [
            new GameplayEffectModifier(PropertyNames.MaxSpeedModifier, GameplayModifierOperation.Override, GameplayMagnitudeKind.ScalableFloat,
                SlowMaxSpeedModifier, 0, 0, null, GameplayAttributeSource.Source, false),
        ],
        [], []);

    /// <summary>The bites, the first as the Tick grabs.</summary>
    public static GameplayEffectDefinition Damage { get; } = Held(GameNames.GrabbedEffects.Damage, 0.3, true, GameplayPeriodInhibitionPolicy.NeverReset, [],
        [GameNames.GrabbedTags.Grabbed], [GameNames.GrabbedTags.Grabbed]);

    /// <summary>What the raider cannot do meanwhile. Its period executes nothing.</summary>
    public static GameplayEffectDefinition Block { get; } = Held(GameNames.GrabbedEffects.Block, 1, false, GameplayPeriodInhibitionPolicy.ResetPeriod, [], [],
        GameNames.GrabbedTags.BlockGrantedTags);

    /// <summary>The time after a hold in which no other one starts.</summary>
    public static GameplayEffectDefinition Release { get; } = new(GameNames.GrabbedEffects.Release, GameplayEffectDurationPolicy.HasDuration, 3, 0, true,
        GameplayPeriodInhibitionPolicy.NeverReset, [], [], [GameNames.GrabbedTags.Interrupt], [], [], []);

    private static GameplayEffectDefinition Held(string effectClass, double period, bool executeOnApplication, GameplayPeriodInhibitionPolicy inhibition,
        IReadOnlyList<GameplayEffectModifier> modifiers, IReadOnlyList<string> assetTags, IReadOnlyList<string> grantedTags) =>
        new(effectClass, GameplayEffectDurationPolicy.Infinite, null, period, executeOnApplication, inhibition, modifiers, assetTags, grantedTags, [], [], []);
}
