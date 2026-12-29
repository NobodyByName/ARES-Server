namespace Ares.Structs.Game;

/// <summary>The game names of a raider in the seat of an extraction capsule.</summary>
public static partial class GameNames
{
    /// <summary>What a raider in the seat of an extraction capsule has, by class path.</summary>
    public static class ExtractingEffects
    {
        /// <summary>The gameplay effect that keeps the raider in the seat (<c>UCharacterExtractingImmobilizedEffect</c>).</summary>
        public const string Immobilized = "/Script/Angelscript.CharacterExtractingImmobilizedEffect";
    }

    /// <summary>Gameplay tags of a raider in the seat of an extraction capsule, by tag name.</summary>
    public static class ExtractingTags
    {
        /// <summary>
        /// The tags the effect grants, in the order its class adds them: the raider neither moves, jumps, fires, changes the
        /// item in their hands nor gets pushed, stops bleeding while downed, and ARCs do not perceive them.
        /// </summary>
        public static IReadOnlyList<string> ImmobilizedGranted { get; } =
        [
            "Status.Immobilized", "Ability.Block.Knockback", "Ability.Block.Jump", "Ability.Block.FirePrimary", "Ability.Block.FireSecondary",
            "Ability.Block.EquipItem", "Player.DisableMovementInput", DownedTags.DbnoBleedBlock, "GameplayEffect.ARCPerceptionCover_Active",
        ];
    }
}
