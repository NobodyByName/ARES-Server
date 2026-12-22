using Ares.Common.Game.Content;
using Ares.Structs.Backend.Accounts;
using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Backend.Platform;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Services.Content;

/// <summary>
/// Backend content Host serves besides its item content (<see cref="AresContent"/>): the synthetic minimum the client
/// needs to reach the main menu and matchmaking.
/// </summary>
public static class BackendContent
{
    /// <summary>Selectable scenarios: Dam Battlegrounds only.</summary>
    public static ScenariosResponse Scenarios { get; } = new(
    [
        new MatchmakingScenario(
            ScenarioNames.TheDam,
            new ScenarioParameters(ScenarioNames.RaidGameMode, ScenarioNames.TheDam, 0, 0, 3, new UnknownFeatureFlags()),
            new ScenarioUiSettings(Visible: true, Disabled: false, Active: true, [], []),
            new ScenarioGameSettings(DamMapAssetId, new MapConditions(IsOptIn: false, []))),
    ]);

    /// <summary>
    /// Asset id of the Dam's location (<c>DA_Persistence_Level_TheDam_02</c>, <c>Online.Location.TheDam.02</c>): the map
    /// selection places a scenario on the map by it (0 leaves it without a location and the screen shows none).
    /// </summary>
    private const int DamMapAssetId = -636184135;

    /// <summary>
    /// The definition tables: a minimal quest table, the trader offers, the synthetic items and the tracking item of each
    /// level group followed by the served item definitions, the level groups, and the skill tree. Startup needs at least one
    /// quest definition (else ARSQ0003) and one offer definition (else ARSO0003).
    /// </summary>
    /// <param name="offers">The trader offers.</param>
    /// <param name="items">The served item definitions, without the tracking items.</param>
    /// <param name="levels">The level groups.</param>
    /// <param name="skillTree">The skill tree.</param>
    public static GameDataResponse GameData(IReadOnlyList<OfferDescription> offers, IEnumerable<ItemDescription> items, LevelTracks levels, SkillTreeTable skillTree) => new(
        new QuestDescriptionTable(
        [
            new QuestDescription(1000001, "Local bootstrap", "Synthetic local quest definition", [], [], [], []),
        ]),
        new OfferDescriptionTable(offers),
        new ItemDescriptionTable(
        [
            new ItemDescription(1000003, "local", 1, Stackable: false, Unique: false, [], []),
            .. levels.Groups.Select(group => new ItemDescription(group.TrackingItemId, "local_xp", LevelTracks.MaximumAmount, Stackable: true, Unique: false, [], [group.GroupId])),
            .. items,
        ]),
        new LevelGroupTable(levels.Groups),
        skillTree);

    /// <summary>Empty anti-cheat configuration: no data and no signature.</summary>
    public static AnticheatConfigResponse AnticheatConfig { get; } = new("", "");

    /// <summary>Persistent player keys preset to "true" so the client skips first-start flows.</summary>
    public static IReadOnlyList<string> CompletedFirstStartKeys { get; } =
    [
        PersistentPlayerKeyNames.AccountCreatedSeen,
        PersistentPlayerKeyNames.FirstStartupDone,
        PersistentPlayerKeyNames.CharacterCreatorSeen,
        PersistentPlayerKeyNames.SettingsSeen,
        PersistentPlayerKeyNames.Video1ASeen,
        PersistentPlayerKeyNames.Video1BSeen,
        PersistentPlayerKeyNames.OnboardingLevelFinished,
        PersistentPlayerKeyNames.FirstStartupExtracted,
        PersistentPlayerKeyNames.HasSeenUpdateEmailModal,
        PersistentPlayerKeyNames.Graduated,
    ];

    /// <summary>Synthetic fallback manifest id.</summary>
    public static class Manifest
    {
        public const long DefaultId = 1;
    }

    /// <summary>Synthetic EOS organisation and product identifiers.</summary>
    public static class Eos
    {
        public const string ProductUserId = "00000000000040008000000000000001";
        public const string OrganizationId = "o-00000000000040008000000000000001";
        public const string ProductId = "00000000000040008000000000000003";
        public const string SandboxId = "00000000000040008000000000000004";
        public const string DefaultClientId = "ares-host-client";
        public const string DefaultDeploymentId = "ares-host";
        public const string TokenKeyId = "ares-host-eos";
        public static IReadOnlyList<string> Features { get; } = ["Connect", "EpicConnect", "RTC", "Lobby", "Sessions", "Presence"];
    }
}
