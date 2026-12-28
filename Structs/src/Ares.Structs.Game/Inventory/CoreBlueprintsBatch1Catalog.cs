using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_PingAction_*</c> entry from <c>next-batch-core-blueprints-1.json</c>.</summary>
public sealed record CoreBlueprintsBatch1PingActionDefinition(
    string Name,
    string DataAssetPath,
    int PingIntent,
    string IconAssetName,
    string IconPath,
    string TextNamespace,
    string TextKey,
    string? TextSource);

/// <summary>Cooked core/player/autobot/input DataAsset entry from <c>next-batch-core-blueprints-1.json</c>.</summary>
public sealed record CoreBlueprintsBatch1AssetDefinition(
    string Name,
    string DataAssetPath,
    int SerialSize,
    ImmutableArray<string> PropertyKeys,
    string? UnresolvedImportSummary);

/// <summary>
/// Verified catalog of all 25 cooked assets (25 <c>complete</c> exports) in <c>next-batch-core-blueprints-1.json</c>
/// from <c>/Game/Pioneer/Core/Blueprints/</c> (12 <c>DA_PingAction_*</c> and 13 core/player/autobot/input assets).
/// All unresolved object import references, empty <c>Text.Source</c> strings, and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class CoreBlueprintsBatch1Catalog
{
    private const string PingNs = "/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping";

    /// <summary>All 12 ping action definitions in batch 1.</summary>
    public static ImmutableArray<CoreBlueprintsBatch1PingActionDefinition> PingActions { get; } =
    [
        new("DA_PingAction_AcceptOtherPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_AcceptOtherPing", 1, "T_UI_Ping_Player_Interaction_Yes", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Player_Interaction_Yes.T_UI_Ping_Player_Interaction_Yes", PingNs, "ID_PING_ACCEPT", null),
        new("DA_PingAction_Attack", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_Attack", 4, "T_UI_Ping_Attack", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Attack.T_UI_Ping_Attack", PingNs, "ID_PING_ATTACK", null),
        new("DA_PingAction_Avoid", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_Avoid", 15, "T_UI_Ping_Avoid", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Avoid.T_UI_Ping_Avoid", PingNs, "ID_PING_AVOID", null),
        new("DA_PingAction_DeclineOtherPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_DeclineOtherPing", 24, "T_UI_Ping_Player_Interaction_No", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Player_Interaction_No.T_UI_Ping_Player_Interaction_No", PingNs, "ID_PING_DECLINE", null),
        new("DA_PingAction_DibsOtherPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_DibsOtherPing", 23, "T_UI_Ping_Player_Interaction_Yes", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Player_Interaction_Yes.T_UI_Ping_Player_Interaction_Yes", PingNs, "ID_PING_DIBS", null),
        new("DA_PingAction_DirectionPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_DirectionPing", 8, "T_UI_Ping_Location", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Location.T_UI_Ping_Location", PingNs, "ID_PING_DIRECTION", null),
        new("DA_PingAction_Heal", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_Heal", 16, "T_UI_Ping_Healing", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Healing.T_UI_Ping_Healing", PingNs, "ID_PING_NEED_HEALING", null),
        new("DA_PingAction_HeardSomethingPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_HeardSomethingPing", 10, "T_UI_Ping_HeardAudio", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_HeardAudio.T_UI_Ping_HeardAudio", PingNs, "ID_PING_AUDIO_HEARD", null),
        new("DA_PingAction_LocationPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_LocationPing", 7, "T_UI_Ping_Location", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Location.T_UI_Ping_Location", PingNs, "ID_PING_LOCATION", null),
        new("DA_PingAction_LootingPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_LootingPing", 14, "T_UI_Ping_LootingHere", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_LootingHere.T_UI_Ping_LootingHere", PingNs, "ID_PING_LOOTING", null),
        new("DA_PingAction_RegroupPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_RegroupPing", 12, "T_UI_Ping_ReGroup", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_ReGroup.T_UI_Ping_ReGroup", PingNs, "ID_PING_REGROUP", null),
        new("DA_PingAction_RejectOtherPing", "/Game/Pioneer/Core/Blueprints/Player/Ping/DA_PingAction_RejectOtherPing", 2, "T_UI_Ping_Player_Interaction_No", "/Game/Pioneer/Core/UI/UI_Elements/Icons/Ping/T_UI_Ping_Player_Interaction_No.T_UI_Ping_Player_Interaction_No", PingNs, "ID_PING_REJECT", null),
    ];

    /// <summary>All 13 core/player/autobot/input DataAsset definitions in batch 1.</summary>
    public static ImmutableArray<CoreBlueprintsBatch1AssetDefinition> CoreAssets { get; } =
    [
        new("DA_AutobotAbilities", "/Game/Pioneer/Core/Blueprints/Autobots/DA_AutobotAbilities", 34, ["StartingAbilities"], null),
        new("DA_AimAssistManagerConfig", "/Game/Pioneer/Core/Blueprints/Player/DA_AimAssistManagerConfig", 28, ["CameraMagnetismConfig"], null),
        new("DA_CameraGadgetJointBlendSettings", "/Game/Pioneer/Core/Blueprints/Player/DA_CameraGadgetJointBlendSettings", 6, [], null),
        new("DA_CharacterAASetup", "/Game/Pioneer/Core/Blueprints/Player/DA_CharacterAASetup", 6, [], null),
        new("DA_CharacterSkillTickZap", "/Game/Pioneer/Core/Blueprints/Player/DA_CharacterSkillTickZap", 63, ["NiagaraSettings", "AudioSettings"], null),
        new("DA_DispersionBlendCurves_Default", "/Game/Pioneer/Core/Blueprints/Player/DA_DispersionBlendCurves_Default", 573, ["CrouchingBlendCurve", "StandingBlendCurve", "MovingBlendCurve", "SprintingBlendCurve", "FallingBlendCurve", "UncontrollableBlendCurve", "ZoomDispersionBlendCurve"], null),
        new("DA_DispersionState_Default", "/Game/Pioneer/Core/Blueprints/Player/DA_DispersionState_Default", 168, ["Settings"], null),
        new("DA_GamepadInputResponseCurveMappings", "/Game/Pioneer/Core/Blueprints/Player/DA_GamepadInputResponseCurveMappings", 92, ["GamepadInputResponseCurves"], null),
        new("DA_PioneerCharacterDefaultStartingAbilitiesAndEffects", "/Game/Pioneer/Core/Blueprints/Player/DA_PioneerCharacterDefaultStartingAbilitiesAndEffects", 74, ["StartingAbilities", "StartingEffects", "OverrideAbilitiesByFeatureFlag"], null),
        new("DA_PioneerCharacter_FlashReceiverProperties", "/Game/Pioneer/Core/Blueprints/Player/DA_PioneerCharacter_FlashReceiverProperties", 18, ["NormalizedFlashCurve", "FlashedEffectDataAsset"], null),
        new("DA_PlayerCharacterEffects", "/Game/Pioneer/Core/Blueprints/Player/DA_PlayerCharacterEffects", 14, ["HealingCloudDataAsset", "TickZapDataAsset"], null),
        new("DA_PlayerDeathItemtransmutationTable", "/Game/Pioneer/Core/Blueprints/Player/DA_PlayerDeathItemtransmutationTable", 32, ["BrokenItemTransforms"], null),
        new("DA_PostSessionItemTransformTable", "/Game/Pioneer/Core/Blueprints/Player/DA_PostSessionItemTransformTable", 76, ["DirectItemTransforms"], null),
    ];
}
