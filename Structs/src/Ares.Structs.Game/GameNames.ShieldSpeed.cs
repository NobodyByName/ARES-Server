namespace Ares.Structs.Game;

/// <summary>The game names of a raider slowed by a shield.</summary>
public static partial class GameNames
{
    /// <summary>Gameplay effect classes a shield slows its wearer with, by class path.</summary>
    public static class ShieldSpeedEffects
    {
        /// <summary>The effect that scales the run speed.</summary>
        public const string Run = "/Script/Angelscript.RunSpeedMultiplierByCallerEffect";

        /// <summary>The effect that scales the sprint speed.</summary>
        public const string Sprint = "/Script/Angelscript.SprintSpeedMultiplierByCallerEffect";
    }
}
