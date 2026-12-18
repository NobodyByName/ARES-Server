namespace Ares.Structs.Game.Characters;

/// <summary>
/// The fastest locomotion an emote allows before it is cancelled (<c>EEmoteHighestAllowedLocoMode</c>): a character
/// moving faster cancels it.
/// </summary>
public enum EmoteLocoMode
{
    /// <summary>Standing still: any movement input cancels the emote.</summary>
    Still,

    /// <summary>Walking.</summary>
    Walking,

    /// <summary>Running.</summary>
    Running,

    /// <summary>Sprinting: no locomotion cancels the emote.</summary>
    Sprinting,
}

/// <summary>
/// The class defaults of the emote data asset script (<c>UEmoteDataAsset</c>) and of its animation struct
/// (<c>FEmoteAnimationData</c>) that an emote takes where its data asset stores none of them.
/// </summary>
public static class EmoteDefaults
{
    /// <summary><c>UEmoteDataAsset.HighestAllowedLocoMode</c>.</summary>
    public const EmoteLocoMode HighestAllowedLocoMode = EmoteLocoMode.Still;

    /// <summary><c>UEmoteDataAsset.bAllowInCrouch</c>.</summary>
    public const bool AllowInCrouch = true;

    /// <summary><c>UEmoteDataAsset.bSyncedEmote</c>.</summary>
    public const bool Synced = false;

    /// <summary><c>UEmoteDataAsset.bBlockShooting</c>.</summary>
    public const bool BlockShooting = true;

    /// <summary><c>UEmoteDataAsset.bHasDuration</c>.</summary>
    public const bool HasDuration = true;

    /// <summary><c>UEmoteDataAsset.Duration</c>, in seconds.</summary>
    public const double Duration = 2;

    /// <summary><c>UEmoteDataAsset.bCanBeCanceled</c>.</summary>
    public const bool CanBeCanceled = true;

    /// <summary><c>UEmoteDataAsset.DialogueDelay</c>, in seconds.</summary>
    public const double DialogueDelay = 0;

    /// <summary><c>UEmoteDataAsset.bAlwaysLoud</c>.</summary>
    public const bool AlwaysLoud = false;

    /// <summary><c>UEmoteDataAsset.bAlwaysSubtle</c>.</summary>
    public const bool AlwaysSubtle = false;

    /// <summary><c>FEmoteAnimationData.bLooping</c>.</summary>
    public const bool Looping = false;

    /// <summary><c>FEmoteAnimationData.bIsFullbody</c>.</summary>
    public const bool Fullbody = false;
}
