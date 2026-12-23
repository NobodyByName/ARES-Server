namespace Ares.Raid.World.Players;

/// <summary>What happens to a character that ends what it is using.</summary>
internal enum Interruption
{
    /// <summary>A shock stuns it.</summary>
    Stunned,

    /// <summary>A push knocks it back.</summary>
    Pushed,

    /// <summary>It goes down.</summary>
    Downed,

    /// <summary>It dies.</summary>
    Died,
}

/// <summary>What became of the interaction an <see cref="Interruption"/> found.</summary>
internal enum InterruptionOutcome
{
    /// <summary>None was under way, or its end is not shown as a failure in the character's frames.</summary>
    Nothing,

    /// <summary>It ended unsuccessfully, which the character's frames show.</summary>
    Failed,

    /// <summary>The character keeps it: the game lets it use that in its new state.</summary>
    GoesOn,
}
