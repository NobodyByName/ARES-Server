namespace Ares.Structs.Game;

public static partial class GameNames
{
    /// <summary>Gameplay tags that name the attacks of a melee item (the tags of its <c>FMeleeAttackMetrics</c>).</summary>
    public static class MeleeAttackTags
    {
        /// <summary>The primary attack from rest.</summary>
        public const string Forward = "Ability.MeleeWeapon.LightAttackFwd.1";

        /// <summary>The primary attack chained to a first one.</summary>
        public const string ForwardChained = "Ability.MeleeWeapon.LightAttackFwd.2";

        /// <summary>The secondary attack from rest.</summary>
        public const string Vertical = "Ability.MeleeWeapon.LightAttackVertical.1";

        /// <summary>The secondary attack chained to a first one.</summary>
        public const string VerticalChained = "Ability.MeleeWeapon.LightAttackVertical.2";

        /// <summary>The primary attack of an exhausted character from rest.</summary>
        public const string ExhaustedForward = "Ability.MeleeWeapon.ExhaustedLightAttackFwd.1";

        /// <summary>The primary attack of an exhausted character chained to a first one.</summary>
        public const string ExhaustedForwardChained = "Ability.MeleeWeapon.ExhaustedLightAttackFwd.2";

        /// <summary>The secondary attack of an exhausted character from rest.</summary>
        public const string ExhaustedVertical = "Ability.MeleeWeapon.ExhaustedVerticalAttack.1";

        /// <summary>The secondary attack of an exhausted character chained to a first one.</summary>
        public const string ExhaustedVerticalChained = "Ability.MeleeWeapon.ExhaustedVerticalAttack.2";

        /// <summary>Every attack.</summary>
        public static IReadOnlyList<string> All { get; } =
        [
            Forward, ForwardChained, Vertical, VerticalChained, ExhaustedForward, ExhaustedForwardChained, ExhaustedVertical, ExhaustedVerticalChained,
        ];

        /// <summary>The attack a press starts.</summary>
        /// <param name="secondary">Whether the secondary control was pressed.</param>
        /// <param name="exhausted">Whether the character is exhausted.</param>
        /// <param name="chained">Whether the attack is chained to a first one.</param>
        /// <returns>Its tag.</returns>
        public static string Select(bool secondary, bool exhausted, bool chained) => (secondary, exhausted, chained) switch
        {
            (false, false, false) => Forward,
            (false, false, true) => ForwardChained,
            (true, false, false) => Vertical,
            (true, false, true) => VerticalChained,
            (false, true, false) => ExhaustedForward,
            (false, true, true) => ExhaustedForwardChained,
            (true, true, false) => ExhaustedVertical,
            (true, true, true) => ExhaustedVerticalChained,
        };

        /// <summary>Whether an attack is the first of a chain (its tag ends in <c>1</c>).</summary>
        /// <param name="tag">The attack's tag, or null for none.</param>
        /// <returns>Whether another attack can be chained to it.</returns>
        public static bool IsFirst(string? tag) => tag is Forward or Vertical or ExhaustedForward or ExhaustedVertical;
    }
}
