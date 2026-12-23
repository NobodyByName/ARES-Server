namespace Ares.Structs.Game;

/// <summary>The game names of a freezing raider.</summary>
public static partial class GameNames
{
    /// <summary>The effects of a map condition's cold, by class path.</summary>
    public static class FreezingEffects
    {
        /// <summary>The gameplay effect of a raider the cold hurts.</summary>
        public const string Freezing = "/Game/Pioneer/Core/Gameplay/StatusEffects/GE_Freezing.GE_Freezing_C";
    }

    /// <summary>Gameplay tags of a raider the cold hurts, by tag name.</summary>
    public static class FreezingTags
    {
        /// <summary>A raider the cold hurts has it: the client shows it on the HUD.</summary>
        public const string Freezing = "Status.Freezing";

        /// <summary>The cue of the cold's damage.</summary>
        public const string Damage = "GameplayCue.StatusEffect.Freezing";
    }
}
