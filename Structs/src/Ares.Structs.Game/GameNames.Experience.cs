namespace Ares.Structs.Game;

/// <summary>The game names of experience.</summary>
public static partial class GameNames
{
    /// <summary>Asset names of the experience item and of the categories experience is earned in.</summary>
    public static class Experience
    {
        /// <summary>The item whose owned amount is a player's total experience.</summary>
        public const string Item = "DA_Persistence_XP_Points";

        /// <summary>Damage to ARCs.</summary>
        public const string DamageArc = "DA_XPEventCategory_DamageARC";

        /// <summary>Damage to raiders.</summary>
        public const string DamageRaider = "DA_XPEventCategory_DamageRaider";

        /// <summary>Exploring.</summary>
        public const string Explore = "DA_XPEventCategory_Explore";

        /// <summary>Extracting.</summary>
        public const string Extract = "DA_XPEventCategory_Extract";

        /// <summary>Destroying ARCs.</summary>
        public const string KillArc = "DA_XPEventCategory_KillARC";

        /// <summary>Helping destroy an ARC.</summary>
        public const string KillAssistArc = "DA_XPEventCategory_KillAssistARC";

        /// <summary>Helping down a raider.</summary>
        public const string KillAssistRaider = "DA_XPEventCategory_KillAssistRaider";

        /// <summary>Downing raiders.</summary>
        public const string KillRaider = "DA_XPEventCategory_KillRaider";

        /// <summary>Quest objectives.</summary>
        public const string QuestObjective = "DA_XPEventCategory_QuestObjective";

        /// <summary>Searching.</summary>
        public const string Scavenge = "DA_XPEventCategory_Scavenge";

        /// <summary>Time on the surface.</summary>
        public const string TimeOnSurface = "DA_XPEventCategory_TimeOnSurface";
    }

    /// <summary>Asset names of the interactions quests and experience count (<c>UInteractQuestDataAsset</c>).</summary>
    public static class Interactions
    {
        /// <summary>Breaching a door.</summary>
        public const string BreachDoor = "DA_InteractQuest_BreachDoor";

        /// <summary>Retrieving data at a console of the Hidden Bunker.</summary>
        public const string RetrieveBunkerData = "DA_InteractQuest_HiddenBunker_DownloadInformation";

        /// <summary>Powering the core of a Harvester.</summary>
        public const string PowerHarvesterCore = "DA_InteractQuest_Harvester_Core";

        /// <summary>Searching a dead raider.</summary>
        public const string LootRaider = "DA_InteractQuest_LootRaider";
    }
}
