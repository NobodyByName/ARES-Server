namespace Ares.Structs.Net.GameplayTags;

/// <summary>
/// The gameplay tags the game declares only in native code: engine plugins and the game register them at startup and no
/// config file (<see cref="GameplayTagConfig"/>) lists them. They are part of the network tag list
/// (<see cref="GameplayTagNetwork"/>), so without them every tag sorted after one of them has the wrong index. Native tags
/// that the config files declare as well are not repeated here.
/// </summary>
public static class NativeGameplayTags
{
    /// <summary>The declared tags; their parents are tags too.</summary>
    public static IReadOnlyList<string> Declared { get; } =
    [
        "EnhancedInput.Modes.Default",
        "GameplayCue.Test",
        "GameplayOption.Gameplay.InstantReplay.Enabled",
        "GameplayOption.Online.CrossPlay",
        "GameplayOption.Online.HidePlayerNames",
        "GameplayOption.Online.Region",
        "Input.Gamepad",
        "Input.MouseAndKeyboard",
        "Input.Touch",
        "InputMode.Game",
        "InputMode.Menu",
        "InputUserSettings.FailureReasons.InvalidMappingName",
        "InputUserSettings.FailureReasons.NoKeyProfile",
        "InputUserSettings.FailureReasons.NoMappingRowFound",
        "InputUserSettings.FailureReasons.NoMatchingMappings",
        "InputUserSettings.Profiles.Default",
        "Online.Region.Auto",
        "Online.Region.Brazil",
        "Online.Region.EastAsia",
        "Online.Region.Europe",
        "Online.Region.Japan",
        "Online.Region.Mars",
        "Online.Region.NorthAmerica",
        "Online.Region.Oceania",
        "Platform.Trait.PlayInEditor",
        "Tests.GenericTag.One",
        "Tests.GenericTag.Two",
        "UI.Action.Cancel",
        "UI.Action.Confirm",
        "UI.Action.NextTab",
        "UI.Action.PreviousTab",
        "UI.Nav.Test.ScreenA",
        "UI.Nav.Test.ScreenB",
        "UI.Nav.Test.ScreenC",
        "UI.Persistence.Matchmaking.LatencyInfo",
    ];
}
