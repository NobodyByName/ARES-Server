namespace Ares.Structs.Game;

/// <summary>The game names of an over-encumbered raider.</summary>
public static partial class GameNames
{
    /// <summary>Gameplay effect classes of a raider who carries too much, by class path.</summary>
    public static class CarriedLoadEffects
    {
        /// <summary>The effect of a load at or above the carrying limit.</summary>
        public const string Heavy = "/Script/Angelscript.HeavyMovementGameplayEffect";

        /// <summary>The effect of a load far above the carrying limit.</summary>
        public const string SuperHeavy = "/Script/Angelscript.SuperHeavyMovementGameplayEffect";

        /// <summary>Tag of a raider who cannot jump.</summary>
        public const string JumpBlock = "Ability.Block.Jump";
    }
}
