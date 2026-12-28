using System.Collections.Immutable;

namespace Ares.Structs.Game.Ui;

/// <summary>
/// Package-level metadata for an extracted asset under <c>/Game/Pioneer/UI/Configuration/</c> (batch 1).
/// Undecoded payloads remain explicitly <c>null</c> with their exact extractor error message.
/// </summary>
public sealed record UiConfigurationBatch1PackageEntry(
    string Name,
    string DataAssetPackage,
    int ExportCount,
    int CompleteExportCount,
    int ErrorExportCount,
    int PrimarySerialSize,
    string? SchemaError);

/// <summary>
/// Decoded string table reference for UI configuration metadata. Empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record UiConfigurationBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// RGBA color swatch from <c>DA_UIColorConfiguration</c>.
/// </summary>
public sealed record UiConfigurationBatch1Rgba(float R, float G, float B, float A);

/// <summary>
/// Color entry from <c>DA_UIColorConfiguration.ColorList</c>.
/// </summary>
public sealed record UiConfigurationBatch1ColorEntry(
    int UiColorState,
    UiConfigurationBatch1Rgba Default,
    UiConfigurationBatch1Rgba Deutranopia,
    UiConfigurationBatch1Rgba Tritanopia,
    UiConfigurationBatch1Rgba Protanopia,
    bool Deprecated);

/// <summary>
/// Opacity entry from <c>DA_UIColorConfiguration.OpacityList</c>.
/// </summary>
public sealed record UiConfigurationBatch1OpacityEntry(
    int UiOpacityState,
    float Alpha,
    bool Deprecated);

/// <summary>
/// Action navigation label entry from <c>DA_UIActionNavigation.InputActions</c>.
/// </summary>
public sealed record UiConfigurationBatch1ActionNavigationEntry(
    string ActionName,
    UiConfigurationBatch1StringRef DisplayText);

/// <summary>
/// Float range mapping from <c>DA_UIIngameHUDSettings</c>.
/// </summary>
public sealed record UiConfigurationBatch1HudRange(
    float InMin,
    float InMax,
    float? OutMin,
    float? OutMax);

/// <summary>
/// Sound tag entry from <c>DA_UISoundConfiguration.SoundList</c>.
/// Unresolved <c>Sound</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiConfigurationBatch1SoundEntry(
    string TagName,
    string? SoundAssetRef);

/// <summary>
/// Onboarding item pickup trigger from <c>DA_OnboardingItemPickupNPXTriggers</c>.
/// Unresolved <c>ItemDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record UiConfigurationBatch1OnboardingTriggerEntry(
    string TriggerTagName,
    bool AllowResendingHint,
    string? ItemDataAssetRef,
    bool QualityLevelMatters,
    int Quantity);

/// <summary>
/// Complete export record from <c>/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_*</c>.
/// </summary>
public sealed record UiConfigurationBatch1NpxHintConditionSet(
    string Name,
    string DataAssetPackage,
    int ExportCount,
    ImmutableArray<string> ConditionSlotNames,
    ImmutableArray<string> TagNames,
    ImmutableArray<int> Durations,
    ImmutableArray<int> RoundCounts,
    ImmutableArray<int> TimesSeenCounts);

/// <summary>
/// Verified catalog of all 21 <c>DA_*</c> packages extracted from <c>/Game/Pioneer/UI/Configuration/</c> (batch 1).
/// Covers all 87 <c>complete</c> exports and preserves all 11 undecoded export errors and unresolved import refs as <c>null</c>.
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/UI/Configuration/</c>: <c>0</c>.
/// </summary>
public static class UiConfigurationBatch1Catalog
{
    public const int PackageCount = 21;
    public const int ExportCount = 98;
    public const int CompleteExportCount = 87;
    public const int ErrorExportCount = 11;
    public const int RemainingUnextractedCount = 0;

    public static ImmutableArray<UiConfigurationBatch1PackageEntry> Packages { get; } =
        ImmutableArray.Create<UiConfigurationBatch1PackageEntry>(
            new("DA_FirstPartyGameStoreSetup", "/Game/Pioneer/UI/Configuration/DA_FirstPartyGameStoreSetup", 1, 1, 0, 766, null),
            new("DA_OnboardingItemPickupNPXTriggers", "/Game/Pioneer/UI/Configuration/DA_OnboardingItemPickupNPXTriggers", 1, 1, 0, 94, null),
            new("DA_UIActionNavigation", "/Game/Pioneer/UI/Configuration/DA_UIActionNavigation", 1, 1, 0, 645, null),
            new("DA_UICodexMarkdownSettings", "/Game/Pioneer/UI/Configuration/DA_UICodexMarkdownSettings", 1, 0, 1, 63, "error: /Game/Pioneer/UI/Configuration/DA_UICodexMarkdownSettings: CodexMarkdownStyleSettings.Fonts at offset 755: Struct TObjectPtr has no known layout"),
            new("DA_UIColorConfiguration", "/Game/Pioneer/UI/Configuration/DA_UIColorConfiguration", 1, 1, 0, 2288, null),
            new("DA_UIDefaultMarkdownSettings", "/Game/Pioneer/UI/Configuration/DA_UIDefaultMarkdownSettings", 1, 0, 1, 72, "error: /Game/Pioneer/UI/Configuration/DA_UIDefaultMarkdownSettings: PioneerMarkdownStyleSettings.Fonts at offset 771: Struct TObjectPtr has no known layout"),
            new("DA_UIDefaultNewInventoryConfiguration", "/Game/Pioneer/UI/Configuration/DA_UIDefaultNewInventoryConfiguration", 1, 0, 1, 992, "error: /Game/Pioneer/UI/Configuration/DA_UIDefaultNewInventoryConfiguration: UINewInventoryConfiguration.ContextMenuActionHandle at offset 2850: Struct DataTableRowHandle has no known layout"),
            new("DA_UIIgnoreMarkdownSettings", "/Game/Pioneer/UI/Configuration/DA_UIIgnoreMarkdownSettings", 1, 0, 1, 72, "error: /Game/Pioneer/UI/Configuration/DA_UIIgnoreMarkdownSettings: PioneerMarkdownStyleSettings.Fonts at offset 763: Struct TObjectPtr has no known layout"),
            new("DA_UIIngameHUDSettings", "/Game/Pioneer/UI/Configuration/DA_UIIngameHUDSettings", 1, 1, 0, 92, null),
            new("DA_UIInputActionMapping", "/Game/Pioneer/UI/Configuration/DA_UIInputActionMapping", 1, 1, 0, 4625, null),
            new("DA_UIKeyTextureMapping", "/Game/Pioneer/UI/Configuration/DA_UIKeyTextureMapping", 1, 0, 1, 1138, "error: /Game/Pioneer/UI/Configuration/DA_UIKeyTextureMapping: UIKeyTextureMapping.MouseTextures at offset 6139: Struct Key has no known layout"),
            new("DA_UILoadingScreenConfiguration", "/Game/Pioneer/UI/Configuration/DA_UILoadingScreenConfiguration", 5, 0, 5, 12990, "error: No property chain is known for /Script/EmbarkUI.UIConceptArtLoadingScreen"),
            new("DA_UINPXRepository", "/Game/Pioneer/UI/Configuration/DA_UINPXRepository", 1, 1, 0, 6586, null),
            new("DA_UIPlatformIcons", "/Game/Pioneer/UI/Configuration/DA_UIPlatformIcons", 1, 1, 0, 54, null),
            new("DA_UISoundConfiguration", "/Game/Pioneer/UI/Configuration/DA_UISoundConfiguration", 1, 1, 0, 2084, null),
            new("DA_UIStyles", "/Game/Pioneer/UI/Configuration/DA_UIStyles", 1, 0, 1, 2385, "error: /Game/Pioneer/UI/Configuration/DA_UIStyles: EmbarkUIStyleConfiguration.TextStyles at offset 788: Struct SlateFontInfo has no known layout"),
            new("DA_NPX_Hint_Conditions_Emote", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Emote", 21, 21, 0, 18, null),
            new("DA_NPX_Hint_Conditions_Map", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Map", 9, 9, 0, 14, null),
            new("DA_NPX_Hint_Conditions_PingInWorld", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_PingInWorld", 11, 11, 0, 18, null),
            new("DA_NPX_Hint_Conditions_QuickUse", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_QuickUse", 19, 19, 0, 22, null),
            new("DA_NPX_Hint_Conditions_Unarmed", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Unarmed", 18, 18, 0, 18, null));

    public static ImmutableArray<UiConfigurationBatch1ColorEntry> Colors { get; } =
        ImmutableArray.Create<UiConfigurationBatch1ColorEntry>(
            new(23, new(0.947307f, 0.854993f, 0.737911f, 1f), new(0.947307f, 0.854993f, 0.737911f, 1f), new(0.947307f, 0.854993f, 0.737911f, 1f), new(0.947307f, 0.854993f, 0.737911f, 1f), false),
            new(24, new(0.002732f, 0.003677f, 0.009721f, 1f), new(0.002732f, 0.003677f, 0.009721f, 1f), new(0.002732f, 0.003677f, 0.009721f, 1f), new(0.002732f, 0.003677f, 0.009721f, 1f), false),
            new(34, new(0.027127f, 0.032372f, 0.052083f, 1f), new(0.032089f, 0.036291f, 0.052083f, 1f), new(0.032089f, 0.036291f, 0.052083f, 1f), new(0.032089f, 0.036291f, 0.052083f, 1f), false),
            new(17, new(0.117f, 0.1317f, 0.18f, 1f), new(0.14996f, 0.162029f, 0.174647f, 1f), new(0.14996f, 0.162029f, 0.174647f, 1f), new(0.14996f, 0.162029f, 0.174647f, 1f), false),
            new(16, new(0.371238f, 0.376262f, 0.401978f, 1f), new(0.371238f, 0.376262f, 0.401978f, 1f), new(0.371238f, 0.376262f, 0.401978f, 1f), new(0.371238f, 0.376262f, 0.401978f, 1f), false),
            new(15, new(0.617207f, 0.533276f, 0.434154f, 1f), new(0.617207f, 0.533276f, 0.434154f, 1f), new(0.617207f, 0.533276f, 0.434154f, 1f), new(0.617207f, 0.533276f, 0.434154f, 1f), false),
            new(18, new(0.83077f, 0.730461f, 0.597202f, 1f), new(0.83077f, 0.730461f, 0.597202f, 1f), new(0.83077f, 0.730461f, 0.597202f, 1f), new(0.83077f, 0.730461f, 0.597202f, 1f), false),
            new(26, new(1f, 0.502887f, 0.006512f, 1f), new(1f, 0.502887f, 0.006512f, 1f), new(1f, 0.502887f, 0.006512f, 1f), new(1f, 0.502887f, 0.006512f, 1f), false),
            new(0, new(1f, 1f, 1f, 1f), new(1f, 1f, 1f, 1f), new(1f, 1f, 1f, 1f), new(1f, 1f, 1f, 1f), false),
            new(1, new(0.049707f, 0.287441f, 0.412543f, 1f), new(0.049707f, 0.287441f, 0.412543f, 1f), new(0.049707f, 0.287441f, 0.412543f, 1f), new(0.049707f, 0.287441f, 0.412543f, 1f), false),
            new(2, new(1f, 0.029557f, 0.019382f, 1f), new(1f, 0.029557f, 0.019382f, 1f), new(1f, 0.029557f, 0.019382f, 1f), new(1f, 0.029557f, 0.019382f, 1f), false),
            new(37, new(0.491021f, 0.01033f, 0.01033f, 1f), new(0.491021f, 0.01033f, 0.01033f, 1f), new(0.491021f, 0.01033f, 0.01033f, 1f), new(0.491021f, 0.01033f, 0.01033f, 1f), false),
            new(3, new(0.982251f, 0.07036f, 0.005182f, 1f), new(0.982251f, 0.07036f, 0.005182f, 1f), new(0.982251f, 0.07036f, 0.005182f, 1f), new(0.982251f, 0.07036f, 0.005182f, 1f), false),
            new(7, new(0.15f, 0.15f, 0.15f, 1f), new(0.15f, 0.15f, 0.15f, 1f), new(0.15f, 0.15f, 0.15f, 1f), new(0.15f, 0.15f, 0.15f, 1f), false),
            new(8, new(0.019792f, 0.520833f, 0.094928f, 1f), new(0.03434f, 0.327778f, 0.806952f, 1f), new(0.262251f, 0.603828f, 0f, 1f), new(0.03434f, 0.327778f, 0.806952f, 1f), false),
            new(9, new(0f, 0.394561f, 0.885417f, 1f), new(0.088656f, 0.035601f, 0.863157f, 1f), new(0.090842f, 0.445201f, 0.783538f, 1f), new(0.088656f, 0.035601f, 0.863157f, 1f), false),
            new(10, new(0.603827f, 0.029588f, 0.319631f, 1f), new(1f, 0.590619f, 0.14996f, 1f), new(0.863157f, 0.165132f, 0.024158f, 1f), new(1f, 0.590619f, 0.14996f, 1f), false),
            new(11, new(1f, 0.564712f, 0f, 1f), new(1f, 0.672443f, 0.003347f, 1f), new(0.887923f, 0.008023f, 0.008023f, 1f), new(1f, 0.672443f, 0.003347f, 1f), false),
            new(35, new(0.806952f, 0.238398f, 0.022174f, 1f), new(0.806952f, 0.238398f, 0.022174f, 1f), new(0.806952f, 0.238398f, 0.022174f, 1f), new(0.806952f, 0.238398f, 0.022174f, 1f), false),
            new(20, new(0.022174f, 0.467784f, 0.921582f, 1f), new(0.022174f, 0.467784f, 0.921582f, 1f), new(0.022174f, 0.467784f, 0.921582f, 1f), new(0.022174f, 0.467784f, 0.921582f, 1f), false),
            new(21, new(0.027321f, 0.83077f, 0.450786f, 1f), new(0.027321f, 0.83077f, 0.450786f, 1f), new(0.027321f, 0.83077f, 0.450786f, 1f), new(0.027321f, 0.83077f, 0.450786f, 1f), false),
            new(14, new(0.756863f, 0.921569f, 0.905882f, 1f), new(0.756863f, 0.921569f, 0.905882f, 1f), new(0.756863f, 0.921569f, 0.905882f, 1f), new(0.756863f, 0.921569f, 0.905882f, 1f), false),
            new(22, new(1f, 0.835294f, 0.184314f, 1f), new(1f, 0.835294f, 0.184314f, 1f), new(1f, 0.835294f, 0.184314f, 1f), new(1f, 0.835294f, 0.184314f, 1f), false),
            new(4, new(0.088656f, 0.577581f, 0.806952f, 1f), new(0.088656f, 0.035601f, 0.863157f, 1f), new(0.090842f, 0.445201f, 0.783538f, 1f), new(0.088656f, 0.035601f, 0.863157f, 1f), false),
            new(5, new(0.913099f, 0.391573f, 0f, 1f), new(1f, 0.672443f, 0.003347f, 1f), new(0.887923f, 0.008023f, 0.008023f, 1f), new(1f, 0.672443f, 0.003347f, 1f), false),
            new(6, new(0f, 0.617207f, 0.201556f, 1f), new(0.03434f, 0.327778f, 0.806952f, 1f), new(0.262251f, 0.603828f, 0f, 1f), new(0.03434f, 0.327778f, 0.806952f, 1f), false),
            new(19, new(0.92f, 0.33f, 0.47f, 1f), new(0.92f, 0.33f, 0.47f, 1f), new(0.92f, 0.33f, 0.47f, 1f), new(0.92f, 0.33f, 0.47f, 1f), false),
            new(30, new(0.921582f, 0f, 0.005182f, 1f), new(0.921582f, 0f, 0.005182f, 1f), new(0.921582f, 0f, 0.005182f, 1f), new(0.921582f, 0f, 0.005182f, 1f), false),
            new(31, new(1f, 0.64448f, 0.001518f, 1f), new(1f, 0.64448f, 0.001518f, 1f), new(1f, 0.64448f, 0.001518f, 1f), new(1f, 0.64448f, 0.001518f, 1f), false),
            new(32, new(0.013702f, 1f, 0.181164f, 1f), new(0.013702f, 1f, 0.181164f, 1f), new(0.013702f, 1f, 0.181164f, 1f), new(0.013702f, 1f, 0.181164f, 1f), false),
            new(33, new(0.132868f, 1f, 1f, 1f), new(0.132868f, 1f, 1f, 1f), new(0.132868f, 1f, 1f, 1f), new(0.114435f, 1f, 1f, 1f), false),
            new(38, new(0.428691f, 0.730461f, 1f, 1f), new(0.428691f, 0.730461f, 1f, 1f), new(0.428691f, 0.730461f, 1f, 1f), new(0.428691f, 0.730461f, 1f, 1f), false));

    public static ImmutableArray<UiConfigurationBatch1OpacityEntry> Opacities { get; } =
        ImmutableArray.Create<UiConfigurationBatch1OpacityEntry>(
            new(0, 1f, false),
            new(1, 0.40000000596046448f, false),
            new(2, 0.60000002384185791f, false),
            new(3, 0.800000011920929f, false),
            new(4, 1f, false),
            new(5, 0.60000002384185791f, false),
            new(6, 0.40000000596046448f, false),
            new(7, 0.20000000298023224f, false),
            new(8, 0f, false));

    public static ImmutableArray<UiConfigurationBatch1ActionNavigationEntry> ActionNavigation { get; } =
        ImmutableArray.Create<UiConfigurationBatch1ActionNavigationEntry>(
            new("UIBack", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_BACK", null)),
            new("UIEdit", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_EDIT", null)),
            new("UILeft", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_LEFT", null)),
            new("UIRight", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_RIGHT", null)),
            new("UISelect", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_SELECT", null)),
            new("UITabLeft", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_TAB_LEFT", null)),
            new("UITabRight", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_TAB_RIGHT", null)),
            new("UIView", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_VIEW", null)),
            new("UIDetails", new("/Game/Pioneer/UI/Localization/ST_WorkbenchScreen.ST_WorkbenchScreen", "ID_WORKBENCHSCREEN_DETAILS", null)),
            new("UIOpen", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_OPEN", null)),
            new("UISpecialLeft", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_SPECIAL_LEFT", null)),
            new("UISpecialRight", new("/Game/Pioneer/UI/Localization/ST_ActionNavigation.ST_ActionNavigation", "ID_ACTIONNAVIGATION_SPECIAL_RIGHT", null)));

    public static UiConfigurationBatch1HudRange DistanceScaling { get; } = new(30f, 200f, 1f, 0.6f);
    public static UiConfigurationBatch1HudRange ParallaxTransparency { get; } = new(5f, 25f, 1f, 0f);
    public static UiConfigurationBatch1HudRange DistanceTextTransparency { get; } = new(30f, 35f, null, null);

    public static ImmutableArray<UiConfigurationBatch1OnboardingTriggerEntry> OnboardingTriggers { get; } =
        ImmutableArray.Create(
            new UiConfigurationBatch1OnboardingTriggerEntry("UI.NPX.Onboarding.Healing", false, null, false, -1),
            new UiConfigurationBatch1OnboardingTriggerEntry("UI.NPX.Onboarding.Healing", false, null, false, -1),
            new UiConfigurationBatch1OnboardingTriggerEntry("UI.NPX.Onboarding.Healing.Backup", false, null, false, -1));

    public static ImmutableArray<UiConfigurationBatch1SoundEntry> Sounds { get; } =
        ImmutableArray.Create<UiConfigurationBatch1SoundEntry>(
            new("UI.Sound.Button.Big", null),
            new("UI.Sound.Button.Small", null),
            new("UI.Sound.Button.Highlight", null),
            new("UI.Sound.Button.Expand", null),
            new("UI.Sound.Button.Negative", null),
            new("UI.Sound.Button.Tab", null),
            new("UI.Sound.Store.Purchase.Success", null),
            new("UI.Sound.Store.Purchase.Fail", null),
            new("UI.Sound.Store.Purchase.Pending", null),
            new("UI.Sound.Store.Transaction.Canceled", null),
            new("UI.Sound.Store.Transaction.Started", null),
            new("UI.Sound.Workshop.Chamber.Purchase.Success", null),
            new("UI.Sound.Workshop.Crafting.Canceled", null),
            new("UI.Sound.Workshop.Crafting.InProgress", null),
            new("UI.Sound.Workshop.Crafting.Started", null),
            new("UI.Sound.Workshop.Crafting.Success", null),
            new("UI.Sound.Workshop.Dismantle.Fail", null),
            new("UI.Sound.Workshop.Dismantle.Success", null),
            new("UI.Sound.Workshop.Equip", null),
            new("UI.Sound.Workshop.Generator.Install.Success", null),
            new("UI.Sound.Workshop.Generator.Uninstall.Success", null),
            new("UI.Sound.Workshop.Generator.Purchase.Success", null),
            new("UI.Sound.Workshop.Upgrade.Fail", null),
            new("UI.Sound.Workshop.Upgrade.Success", null),
            new("UI.Sound.Message.Critical", null),
            new("UI.Sound.Message.NonCritical", null),
            new("UI.Sound.Social.Notification.Temporary.Success", null),
            new("UI.Sound.EOR.Rewards.RankUpCareer", null),
            new("UI.Sound.EOR.Rewards.RankUpCharacter", null),
            new("UI.Sound.EOR.Rewards.NewReward", null),
            new("UI.Sound.EOR.Rewards.FadeInXPWidget", null),
            new("UI.Sound.EOR.Rewards.XPScoreCounter", null),
            new("UI.Sound.EOR.Loadout.LevelUpGear", null),
            new("UI.Sound.EOR.Loadout.XPScoreCounter", null),
            new("UI.Sound.Character.Skins.Equip", null),
            new("UI.Sound.Inventory.Sell.Success", null),
            new("UI.Sound.Inventory.Backpack.AddItem", null),
            new("UI.Sound.Inventory.Belt.AddItem", null),
            new("UI.Sound.Inventory.SafePouch.AddItem", null),
            new("UI.Sound.Inventory.Weapon.Primary.Equip", null),
            new("UI.Sound.Inventory.Weapon.Secondary.Equip", null),
            new("UI.Sound.Inventory.Armor.Equip", null),
            new("UI.Sound.Inventory.Gadget.Equip", null),
            new("UI.Sound.Stash.Item.Add", null),
            new("UI.Sound.Quests.Accepted", null),
            new("UI.Sound.Quests.Completed", null),
            new("UI.Sound.Matchmaking.PressCancel", null),
            new("UI.Sound.Preround.Tunnel", null),
            new("UI.Sound.Quests.Reveal", null),
            new("UI.Sound.Social.Notification.Invite", null),
            new("UI.Sound.Social.Party.MemberLeft", null),
            new("UI.Sound.Social.Party.MemberJoined", null),
            new("UI.Sound.TrackingPanel.In", null),
            new("UI.Sound.TrackingPanel.Out", null),
            new("UI.Sound.TrackingStart", null),
            new("UI.Sound.TrackingStop", null),
            new("ui.sound.QuestObjectiveAnnounceIn", null),
            new("UI.Sound.Inventory.UnloadBackPack", null),
            new("UI.Sound.Store.Transaction.Claimed", null),
            new("UI.Sound.Message.EnterArea", null),
            new("UI.Sound.Message.TimeLeft", null),
            new("UI.Sound.Message.OutOfBounds", null),
            new("UI.Sound.Workshop.Crafting.RepairSuccess", null),
            new("UI.Sound.Workshop.Chamber.CargoBoxOpen", null),
            new("UI.Sound.Workshop.Chamber.CargoBoxClaim", null),
            new("UI.Sound.Preround.Podroom", null),
            new("UI.Sound.Workshop.Crafting.FreeAmmoClaimed", null),
            new("UI.Sound.Quests.InGameComplete", null),
            new("UI.Sound.Quests.InGameUpdate", null),
            new("UI.Sound.HUD.MapOpen", null),
            new("UI.Sound.HUD.MapClose", null),
            new("UI.Sound.ContextualMenu.Open", null),
            new("UI.Sound.Button.AmountSelector", null),
            new("UI.Sound.Character.SkillUnlocked", null),
            new("UI.Sound.ScoringEvent.PersonalProgress.Small", null),
            new("UI.Sound.ScoringEvent.PersonalProgress.Big", null),
            new("UI.Sound.ScoringEvent.CommunityProgress", null),
            new("UI.Sound.ScoringEvent.Completed", null),
            new("UI.Sound.Workshop.Crafting.UpgradeSuccess", null),
            new("UI.Sound.Workshop.Chamber.ScrappyBoxOpen", null),
            new("UI.Sound.Workshop.Chamber.ScrappyBoxClaim", null),
            new("UI.Sound.Celebration.LevelUp", null),
            new("UI.Sound.Inventory.Recycle", null),
            new("UI.Sound.Button.Small.Click", null),
            new("UI.Sound.Button.BackExit", null),
            new("UI.Sound.Item.Epic", null),
            new("UI.Sound.Item.Legendary", null),
            new("UI.Sound.Inventory.UnloadAmmo", null),
            new("UI.Sound.Button.Small.Dark", null),
            new("UI.Sound.Button.PageShift", null),
            new("UI.Sound.Inventory.FieldSalvage", null),
            new("UI.Sound.EOR.Character.RewardReveal", null),
            new("UI.Sound.Button.Small.DarkDouble", null),
            new("UI.Sound.EOR.Character.XPCategoryReveal", null),
            new("UI.Sound.Celebration.UnlockFeature", null),
            new("UI.Sound.Workshop.Crafting.RepairSuccess.Shield", null),
            new("UI.Sound.LiveEvents.RewardReveal", null),
            new("UI.Sound.HUD.SwitchLayer", null),
            new("UI.Sound.Character.SkillTree.Reset.Success", null),
            new("UI.Sound.Social.Notification.TextSend", null),
            new("UI.Sound.Social.Notification.TextRecieve", null),
            new("UI.Sound.Projects.StepComplete", null),
            new("UI.Sound.Projects.Expedition.StepComplete", null),
            new("UI.Sound.Projects.TrophyDisplay.StepComplete", null),
            new("UI.Sound.Projects.CommitResources", null),
            new("UI.Sound.ResourceGenerator.ClaimScrappyRewards", null),
            new("UI.Sound.ResourceGenerator.FeedScrappy", null),
            new("UI.Sound.ResourceGenerator.CommitQueueButton", null),
            new("UI.Sound.Button.TopSideStart", null),
            new("UI.Sound.Workshop.Crafting.SingelRequirement", null),
            new("UI.Sound.Workshop.Crafting.AllRequirements", null),
            new("UI.Sound.Projects.StepComplete.AvianAlarm", null),
            new("UI.Sound.Celebration.ItemSkin.Apply", null),
            new("UI.Sound.Celebration.RecipeLearned", null),
            new("UI.Sound.Outpost.Item.Place.Success", null),
            new("UI.Sound.Outpost.Item.Place.Pending", null),
            new("UI.Sound.Outpost.Item.Remove", null),
            new("UI.Sound.Outpost.Item.Drop", null),
            new("UI.Sound.Outpost.ModuleExpand", null),
            new("UI.Sound.Outpost.Item.Salvage", null),
            new("UI.Sound.Projects.CommitResources.Progress", null),
            new("UI.Sound.Workshop.Crafting.ResearchComplete", null),
            new("UI.Sound.Workshop.Crafting.ResearchProgress", null),
            new("UI.Sound.Button.GenericHoldInteraction", null),
            new("UI.Sound.PCCafe.ClaimPending", null),
            new("UI.Sound.PCCafe.ClaimSuccess", null),
            new("UI.Sound.Outpost.NextCamera", null),
            new("UI.Sound.Projects.StepComplete.PlaceObject", null),
            new("UI.Sound.Button.PLR.Select", null),
            new("UI.Sound.Button.PLR.Nav", null));

    public const int PlatformIconSlotCount = 12;
    public static ImmutableArray<string> FirstPartyStoreProductKeys { get; } =
        ImmutableArray.Create("EFirstPartyGameStoreProduct::TheFinals", "EFirstPartyGameStoreProduct::ARCRaiders");
    public const int GenericPioneerHintCount = 23;
    public const int NpxGenericHintCount = 1;

    public static ImmutableArray<string> AlwaysGameplayActions { get; } = ImmutableArray.Create("PushToTalk");
    public static ImmutableArray<string> PermanentActions { get; } = ImmutableArray.Create("ToggleHUD", "ToggleDebugCamera", "CycleDebugCameraView", "ToggleDebugInterface", "ToggleDebugHUD", "ToggleInGameMenu", "UIPing", "UIZoomIn", "UIZoomOut", "DebugPause", "TimeDilationUp", "TimeDilationDown", "ToggleSpot");
    public static ImmutableArray<string> InputAxisNames { get; } = ImmutableArray.Create("MoveForward", "MoveForward", "MoveRight", "MoveRight", "Fire_Gamepad");
    public static ImmutableArray<string> InputActionNames { get; } = ImmutableArray.Create("Fire", "FireSecondary", "FireSecondaryToggle", "Jump", "Sprint - Hold", "Sprint - Toggle", "GamepadCrouchOrDodgeRoll", "Crouch - Hold", "Crouch - Toggle", "DodgeRoll", "Walk - Hold", "Walk - Toggle", "ReloadInteract_Gamepad", "Interact", "Reload", "GamepadShoulderSwapOrRaiderTool", "SwapShoulder", "QuickSlotWeaponSwap", "QuickSlotFirearm", "QuickSlotPayload", "QuickSlotMelee", "QuickSlotUnarmed", "CycleActiveSlotContentUp", "CycleActiveSlotContentDown", "QuickSlotItems", "QuickSlotCycle", "QuickSlotItems_FirstItem", "QuickSlotItems_SecondItem", "QuickSlotItems_ThirdItem", "QuickSlotItems_FourthItem", "Flashlight", "ToggleInventoryOrMap", "ToggleInventoryScreen", "ToggleMap", "ToggleInGameMenu", "SetPing", "Emote", "PushToTalk", "ProximityVoipPushToTalk", "ToggleGlobalPingVoiceover", "ActivateSkill");

    public static ImmutableArray<UiConfigurationBatch1NpxHintConditionSet> NpxHintConditions { get; } =
        ImmutableArray.Create<UiConfigurationBatch1NpxHintConditionSet>(
            new("DA_NPX_Hint_Conditions_Emote", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Emote", 21, ImmutableArray.Create("bCanTriggerMultipleTimesInARound", "CompleteDismissalCondition", "CooldownCondition", "DismissDescriptiveHintCondition", "DismissImmediateHintCondition", "PlaySessionRelevancyCondition", "TriggerCondition"), ImmutableArray.Create("GameMode.OnboardingArray", "UI.NPX.Emote"), ImmutableArray.Create(3, 8, 8, 30), ImmutableArray<int>.Empty, ImmutableArray.Create(3)),
            new("DA_NPX_Hint_Conditions_Map", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Map", 9, ImmutableArray.Create("CompleteDismissalCondition", "DismissDescriptiveHintCondition", "DismissImmediateHintCondition", "PlaySessionRelevancyCondition", "TriggerCondition"), ImmutableArray.Create("GameMode.OnboardingArray", "UI.Nav.InGame.Map", "UI.NPX.OpenMap"), ImmutableArray.Create(8), ImmutableArray.Create(1), ImmutableArray.Create(3)),
            new("DA_NPX_Hint_Conditions_PingInWorld", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_PingInWorld", 11, ImmutableArray.Create("CompleteDismissalCondition", "DismissDescriptiveHintCondition", "DismissImmediateHintCondition", "PlaySessionRelevancyCondition", "TriggerCondition"), ImmutableArray.Create("GameMode.OnboardingArray", "UI.NPX.PingInWorld"), ImmutableArray.Create(3, 8), ImmutableArray.Create(3), ImmutableArray.Create(3)),
            new("DA_NPX_Hint_Conditions_QuickUse", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_QuickUse", 19, ImmutableArray.Create("bCanTriggerMultipleTimesInARound", "CompleteDismissalCondition", "CooldownCondition", "DismissDescriptiveHintCondition", "DismissImmediateHintCondition", "PlaySessionRelevancyCondition", "TriggerCondition"), ImmutableArray.Create("GameMode.OnboardingArray", "UI.NPX.QuickUse"), ImmutableArray.Create(3, 3, 5, 8, 30), ImmutableArray<int>.Empty, ImmutableArray.Create(3)),
            new("DA_NPX_Hint_Conditions_Unarmed", "/Game/Pioneer/UI/Configuration/NPXHintConditions/DA_NPX_Hint_Conditions_Unarmed", 18, ImmutableArray.Create("bCanTriggerMultipleTimesInARound", "CompleteDismissalCondition", "CooldownCondition", "DismissDescriptiveHintCondition", "DismissImmediateHintCondition", "PlaySessionRelevancyCondition", "TriggerCondition"), ImmutableArray.Create("GameMode.OnboardingArray", "UI.NPX.UnarmToSprint"), ImmutableArray.Create(3, 3, 6, 8, 180), ImmutableArray<int>.Empty, ImmutableArray.Create(3)));
}
