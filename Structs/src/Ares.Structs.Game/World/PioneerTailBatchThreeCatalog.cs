namespace Ares.Structs.Game.World;

public sealed record PioneerTailBatchThreeAssetEntry(
    string FolderKey,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int ExportCount,
    int SerialSize,
    string SchemaStatus,
    string? IdentifierTag,
    int? AssetId);

public sealed record DodgeRollMetricEntry(
    string Variant,
    float Distance,
    float? Speed,
    float? StaminaCost,
    float ContactAnimationTime,
    string? SequencePath);

public static class PioneerTailBatchThreeCatalog
{
    public static IReadOnlyList<PioneerTailBatchThreeAssetEntry> Assets { get; } = new PioneerTailBatchThreeAssetEntry[]
    {
        new("Audio", "DA_AudioOptions", "/Game/Pioneer/Audio/DA_AudioOptions", "/Game/Pioneer/Audio/DA_AudioOptions.DA_AudioOptions", "ScriptImport:3281a090f5afe82a", 1, 334, "error", null, null),
        new("Audio/Dialogue", "DA_PersistentDialogueRegistry", "/Game/Pioneer/Audio/Dialogue/DA_PersistentDialogueRegistry", "/Game/Pioneer/Audio/Dialogue/DA_PersistentDialogueRegistry.DA_PersistentDialogueRegistry", "ScriptImport:2adad103247eb204", 1, 9969, "error", null, null),
        new("Audio/Music", "DA_OptionalMusic_RoundCondition_FTUE", "/Game/Pioneer/Audio/Music/RoundConditions/DA_OptionalMusic_RoundCondition_FTUE", "/Game/Pioneer/Audio/Music/RoundConditions/DA_OptionalMusic_RoundCondition_FTUE.DA_OptionalMusic_RoundCondition_FTUE", "ScriptImport:2875661061134eee", 1, 29, "complete", "MusicEvents.RoundCondition.FTUE", null),
        new("Characters/BalancingData", "DA_Balancing_BP_PioneerCharacter", "/Game/Pioneer/Characters/BalancingData/DA_Balancing_BP_PioneerCharacter", "/Game/Pioneer/Characters/BalancingData/DA_Balancing_BP_PioneerCharacter.DA_Balancing_BP_PioneerCharacter", "ScriptImport:2ed5b59b0ce956a8", 1, 238, "complete", null, null),
        new("Core/Abilities", "DA_DodgeRollMetrics", "/Game/Pioneer/Core/Abilities/HumanAbilities/DodgeRoll/DA_DodgeRollMetrics", "/Game/Pioneer/Core/Abilities/HumanAbilities/DodgeRoll/DA_DodgeRollMetrics.DA_DodgeRollMetrics", "ScriptImport:36f83c458491c068", 1, 124, "complete", null, null),
        new("Effects/Breakables", "DA_BreakablesSettings", "/Game/Pioneer/Effects/Breakables/Blueprints/Base/DA_BreakablesSettings", "/Game/Pioneer/Effects/Breakables/Blueprints/Base/DA_BreakablesSettings.DA_BreakablesSettings", "ScriptImport:2a1a06546867ba21", 1, 682, "complete", null, null),
        new("Effects/Prototype", "DA_TreeSnow", "/Game/Pioneer/Effects/Prototype/TreeSnowEffects/DA_TreeSnow", "/Game/Pioneer/Effects/Prototype/TreeSnowEffects/DA_TreeSnow.DA_TreeSnow", "ScriptImport:8161d736ce20790", 1, 56, "complete", null, null),
        new("Effects/SurfaceTracks", "DA_SurfaceTrackStyles", "/Game/Pioneer/Effects/SurfaceTracks/DA_SurfaceTrackStyles", "/Game/Pioneer/Effects/SurfaceTracks/DA_SurfaceTrackStyles.DA_SurfaceTrackStyles", "ScriptImport:18de4ee2021295c6", 1, 3272, "complete", null, null),
        new("Items/KnockoutAnimations", "DA_UIMetaData_KnockoutAnimationCategory", "/Game/Pioneer/Items/KnockoutAnimations/DA_UIMetaData_KnockoutAnimationCategory", "/Game/Pioneer/Items/KnockoutAnimations/DA_UIMetaData_KnockoutAnimationCategory.DA_UIMetaData_KnockoutAnimationCategory", "ScriptImport:3743a1687774d00d", 2, 82, "complete", null, null),
        new("Items/LootSpawners", "DA_TransmitterDrop_SpawnOrchestrator", "/Game/Pioneer/Items/LootSpawners/Transmitter/DA_TransmitterDrop_SpawnOrchestrator", "/Game/Pioneer/Items/LootSpawners/Transmitter/DA_TransmitterDrop_SpawnOrchestrator.DA_TransmitterDrop_SpawnOrchestrator", "ScriptImport:4dd65c68254b31f", 1, 46, "complete", null, null),
        new("Items/PLR", "DA_UIMetaData_PLR_Albums", "/Game/Pioneer/Items/PLR/Tracks/DA_UIMetaData_PLR_Albums", "/Game/Pioneer/Items/PLR/Tracks/DA_UIMetaData_PLR_Albums.DA_UIMetaData_PLR_Albums", "ScriptImport:2b79c39079edd6b7", 4, 22, "error", null, null),
        new("Items/Unlocks", "DA_Persistence_Unlock_EqualizerTradeAccess", "/Game/Pioneer/Items/Unlocks/EqualizerTradeAccess/DA_Persistence_Unlock_EqualizerTradeAccess", "/Game/Pioneer/Items/Unlocks/EqualizerTradeAccess/DA_Persistence_Unlock_EqualizerTradeAccess.DA_Persistence_Unlock_EqualizerTradeAccess", "ScriptImport:3a2e3362c240f94b", 1, 24, "complete", "Online.Item.Unlock.EqualizerTradeAccess", 842082737),
        new("Online/Activities", "DA_Activity_AirPurifier", "/Game/Pioneer/Online/Activities/DA_Activity_AirPurifier", "/Game/Pioneer/Online/Activities/DA_Activity_AirPurifier.DA_Activity_AirPurifier", "ScriptImport:37af47ae4a76fc95", 1, 40, "complete", "Online.Activity.AirPurifier", 515086123),
        new("UI/Editor", "DA_BinkImporterPathes", "/Game/Pioneer/UI/Editor/DA_BinkImporterPathes", "/Game/Pioneer/UI/Editor/DA_BinkImporterPathes.DA_BinkImporterPathes", "ScriptImport:11ebbf8aa45af7f2", 5, 102, "error", null, null),
        new("UI/LoadingScreens", "DA_LoadingScreenTips", "/Game/Pioneer/UI/LoadingScreens/DA_LoadingScreenTips", "/Game/Pioneer/UI/LoadingScreens/DA_LoadingScreenTips.DA_LoadingScreenTips", "ScriptImport:39cb98892fc5998d", 1, 3496, "complete", null, null),
        new("Vehicles/JetbikePrototype_01", "DA_InteractionAnimation_JetbikePrototype_01", "/Game/Pioneer/Vehicles/JetbikePrototype_01/DA_InteractionAnimation_JetbikePrototype_01", "/Game/Pioneer/Vehicles/JetbikePrototype_01/DA_InteractionAnimation_JetbikePrototype_01.DA_InteractionAnimation_JetbikePrototype_01", "ScriptImport:fbd98dff24f5eb", 1, 17, "complete", null, null),
    };

    public static IReadOnlyList<DodgeRollMetricEntry> DodgeRollMetrics { get; } = new DodgeRollMetricEntry[]
    {
        new("StandardDodgeRoll", 400f, null, null, 0.4f, null),
        new("SprintDodgeRoll", 545f, null, 40f, 0.57f, null),
        new("ExhaustedDodgeRoll", 350f, null, null, 0.58f, null),
        new("NinjaDodgeRoll", 300f, 1.25f, 10f, 0.38f, null),
    };

    public static string TransmitterDropOrchestratorPath { get; } = "/Game/Pioneer/Items/LootSpawners/Transmitter/BP_TransmitterDrop_SpawnOrchestrator.BP_TransmitterDrop_SpawnOrchestrator_C";

    public static string TransmitterDropActorClassPath { get; } = "/Game/Pioneer/Items/LootSpawners/Transmitter/BP_TransmitterDrop.BP_TransmitterDrop_C";

    public static int OptionalMusicFtueMaxUseCount { get; } = 1;

    public static int OptionalMusicFtueDevelopmentAvailability { get; } = 2;
}
