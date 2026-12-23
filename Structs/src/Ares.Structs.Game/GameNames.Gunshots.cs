namespace Ares.Structs.Game;

public static partial class GameNames
{
    /// <summary>Gameplay tags of how loud a firearm is to ARCs, by tag name, quietest first.</summary>
    public static class GunshotTags
    {
        /// <summary>A silenced gun.</summary>
        public const string Muffled = "AI.Audio.Gunshot.Muffled";

        /// <summary>A light gun.</summary>
        public const string Light = "AI.Audio.Gunshot.Light";

        /// <summary>An ordinary gun.</summary>
        public const string Medium = "AI.Audio.Gunshot.Medium";

        /// <summary>A heavy gun.</summary>
        public const string Heavy = "AI.Audio.Gunshot.Heavy";
    }
}
