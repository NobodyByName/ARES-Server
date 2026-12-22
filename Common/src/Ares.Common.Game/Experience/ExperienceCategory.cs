namespace Ares.Common.Game.Experience;

/// <summary>What experience is earned for: the lines of the end-of-round experience screen.</summary>
public enum ExperienceCategory
{
    /// <summary>Damage to ARCs.</summary>
    DamageArc,

    /// <summary>Damage to raiders outside the squad.</summary>
    DamageRaider,

    /// <summary>Exploring, such as breaching doors.</summary>
    Explore,

    /// <summary>Extracting.</summary>
    Extract,

    /// <summary>Destroying ARCs.</summary>
    KillArc,

    /// <summary>Helping a squadmate destroy an ARC.</summary>
    KillAssistArc,

    /// <summary>Helping a squadmate down a raider.</summary>
    KillAssistRaider,

    /// <summary>Downing raiders.</summary>
    KillRaider,

    /// <summary>Quest objectives.</summary>
    QuestObjective,

    /// <summary>Searching containers, wrecks and bodies.</summary>
    Scavenge,

    /// <summary>Time spent on the surface.</summary>
    TimeOnSurface,
}
