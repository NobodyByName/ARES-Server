namespace Ares.Structs.Game;

/// <summary>The game names of a target marked by Tracker Rounds.</summary>
public static partial class GameNames
{
    /// <summary>Gameplay tags of a marked target, by tag name.</summary>
    public static class TaggedTags
    {
        /// <summary>A target marked by Tracker Rounds has it (<c>TaggingTime</c>).</summary>
        public const string Tagged = "Status.Tagged";

        /// <summary>The gameplay cue of a marked target.</summary>
        public const string Cue = "GameplayCue.StatusEffect.Tagged";
    }
}
