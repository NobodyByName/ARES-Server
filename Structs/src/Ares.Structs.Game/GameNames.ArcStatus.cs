namespace Ares.Structs.Game;

/// <summary>The game names of what an ARC is doing.</summary>
public static partial class GameNames
{
    /// <summary>Gameplay tags of an ARC's ability system that say what its body does, by tag name; clients choose its poses by them.</summary>
    public static class ArcStatusTags
    {
        /// <summary>It is about to jump or to let itself drop, or does.</summary>
        public const string JumpBehavior = "AI.Behavior.Jump";

        /// <summary>It is in the air of a jump or a drop.</summary>
        public const string Jumping = "Status.Jumping";

        /// <summary>It climbs, or hangs on a wall or a ceiling.</summary>
        public const string WallGrabbing = "Status.WallGrabbing";

        /// <summary>It holds on to a player.</summary>
        public const string Grabbing = "Status.Grabbing";
    }
}
