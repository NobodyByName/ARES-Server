namespace Ares.Structs.Game;

/// <summary>The game names of a raider who carries an object in their hands.</summary>
public static partial class GameNames
{
    /// <summary>
    /// Gameplay tags of a raider who carries an object, by tag name. The raider's own client gives itself the effects that
    /// grant them; other clients get the tags.
    /// </summary>
    public static class CarryingTags
    {
        /// <summary>A raider with an object in their hands has it.</summary>
        public const string Carry = "Ability.Carry";

        /// <summary>A raider who is putting the object down has it instead.</summary>
        public const string Drop = "Ability.Carry.Drop";

        /// <summary>
        /// What a raider can neither do while carrying nor while putting the object down, and how they walk: the tags both
        /// script effects grant (<c>UDefaultCarryGameplayEffect</c>, <c>UDefaultDroppingGameplayEffect</c>), in the order
        /// they add them.
        /// </summary>
        public static IReadOnlyList<string> Granted { get; } =
        [
            "Ability.Block.ContextualJump",
            "Ability.Block.Boost",
            "Ability.Block.FirePrimary",
            "Ability.Block.FireSecondary",
            "Ability.Block.Vault",
            "Ability.Block.DodgeRoll",
            "Ability.Block.Jump",
            "Ability.Block.Reload",
            "Ability.Block.Melee",
            "Ability.Block.UseMobilityGadget",
            "Ability.Block.EquipItem",
            "Ability.Walk",
            "GameplayEffect.CarryableSlowedMovement",
        ];

        /// <summary>
        /// Those a raider with the skill <see cref="SkillTags.CarryableVaulting"/> does not get
        /// (<c>UVaultingCarryGameplayEffect</c>).
        /// </summary>
        public static IReadOnlyList<string> NotWithVaulting { get; } = ["Ability.Block.ContextualJump", "Ability.Block.Vault", "Ability.Block.Jump"];
    }
}
