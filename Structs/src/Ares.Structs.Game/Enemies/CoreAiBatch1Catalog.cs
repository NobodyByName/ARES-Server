using System.Collections.Immutable;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// Decoded keyframe from a cooked Unreal <c>FRichCurve</c> inside a <c>/Game/Pioneer/Core/AI/</c> utility asset.
/// </summary>
public sealed record CoreAiBatch1CurveKey(
    float Time,
    float Value,
    string Interpolation,
    float ArriveTangent,
    float LeaveTangent);

/// <summary>
/// Decoded curve property extracted from a behavior tree utility export.
/// Unresolved <c>ExternalCurve</c> import references remain explicitly <c>null</c>.
/// </summary>
public sealed record CoreAiBatch1Curve(
    string PropertyName,
    ImmutableArray<CoreAiBatch1CurveKey> Keys,
    bool HasExternalCurve,
    string? ExternalCurveRef);

/// <summary>
/// Decoded child export belonging to a <c>BTUtilityCalculationData</c> package under <c>/Game/Pioneer/Core/AI/</c>.
/// </summary>
public sealed record CoreAiBatch1UtilityExport(
    string ExportName,
    string ClassId,
    int SerialSize,
    ImmutableArray<CoreAiBatch1Curve> Curves,
    float? ConstantValue,
    string? CapabilityGroupTag,
    bool? Use2D);

/// <summary>
/// Decoded <c>DA_*_Utility</c> package extracted from <c>/Game/Pioneer/Core/AI/</c>.
/// Outer <c>/Script/EmbarkAI.BTUtilityCalculationData</c> payloads remain explicitly <c>null</c>.
/// </summary>
public sealed record CoreAiBatch1UtilityAsset(
    string Name,
    string DataAssetPackage,
    int OuterSerialSize,
    string? OuterProperties,
    ImmutableArray<CoreAiBatch1UtilityExport> Exports);

/// <summary>
/// Decoded <c>DA_Common_Disabled_MonitoringRules</c> package extracted from <c>/Game/Pioneer/Core/AI/</c>.
/// Unresolved export <c>Rules</c> references remain explicitly <c>null</c>.
/// </summary>
public sealed record CoreAiBatch1MonitoringRulesAsset(
    string Name,
    string DataAssetPackage,
    int Operator,
    int SerialSize,
    float GroundDetectionMinimumDuration,
    int GroundDetectionSerialSize,
    float UpsideDownDuration,
    int UpsideDownSerialSize,
    string? RulesRefs);

/// <summary>
/// Decoded <c>DA_Extractor_SpawnableOrchestrator</c> package extracted from <c>/Game/Pioneer/Core/AI/</c>.
/// </summary>
public sealed record CoreAiBatch1SpawnableOrchestratorAsset(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string OrchestratorPath,
    string ActorClassPath);

/// <summary>
/// Decoded <c>DA_AutobotTemplate</c> package stub extracted from <c>/Game/Pioneer/Core/AI/</c>.
/// Outer <c>/Script/EmbarkAI.AITemplateDataAsset</c> payload remains explicitly <c>null</c>.
/// </summary>
public sealed record CoreAiBatch1TemplateAsset(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string? Properties);

/// <summary>
/// Verified catalog of all 9 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Core/AI/</c> (batch 1).
/// Covers all 48 exports (41 <c>complete</c>, 7 undecoded errors left <c>null</c>:
/// 6 <c>/Script/EmbarkAI.BTUtilityCalculationData</c> and 1 <c>/Script/EmbarkAI.AITemplateDataAsset</c>).
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/Core/AI/</c>: <c>0</c>.
/// </summary>
public static class CoreAiBatch1Catalog
{
    public const int PackageCount = 9;
    public const int ExportCount = 48;
    public const int CompleteExportCount = 41;
    public const int ErrorExportCount = 7;
    public const int RemainingUnextractedCount = 0;

    private static ImmutableArray<CoreAiBatch1Curve> Curves(CoreAiBatch1Curve first) =>
        ImmutableArray.Create(first);

    private static ImmutableArray<CoreAiBatch1Curve> Curves(CoreAiBatch1Curve first, CoreAiBatch1Curve second) =>
        ImmutableArray.Create(first, second);

    private static ImmutableArray<CoreAiBatch1CurveKey> Keys(CoreAiBatch1CurveKey first, CoreAiBatch1CurveKey second) =>
        ImmutableArray.Create(first, second);

    private static ImmutableArray<CoreAiBatch1CurveKey> Keys(CoreAiBatch1CurveKey first, CoreAiBatch1CurveKey second, CoreAiBatch1CurveKey third) =>
        ImmutableArray.Create(first, second, third);

    private static ImmutableArray<CoreAiBatch1CurveKey> Keys(CoreAiBatch1CurveKey first, CoreAiBatch1CurveKey second, CoreAiBatch1CurveKey third, CoreAiBatch1CurveKey fourth) =>
        ImmutableArray.Create(first, second, third, fourth);

    public static CoreAiBatch1MonitoringRulesAsset DisabledMonitoringRules { get; } =
        new(
            "DA_Common_Disabled_MonitoringRules",
            "/Game/Pioneer/Core/AI/Archetypes/Base/Common/DA_Common_Disabled_MonitoringRules",
            1,
            19,
            60f,
            14,
            5f,
            14,
            null);

    public static CoreAiBatch1SpawnableOrchestratorAsset ExtractorSpawnableOrchestrator { get; } =
        new(
            "DA_Extractor_SpawnableOrchestrator",
            "/Game/Pioneer/Core/AI/Shared/SmartObjects/Extractor/DA_Extractor_SpawnableOrchestrator",
            46,
            "/Game/Pioneer/Environment/Props/Interactables/Probe_02/BP_Probe_02_A_SpawnOrchestrator.BP_Probe_02_A_SpawnOrchestrator_C",
            "/Game/Pioneer/Environment/Props/Interactables/Extractor/BP_Extractor.BP_Extractor_C");

    public static CoreAiBatch1TemplateAsset AutobotTemplate { get; } =
        new(
            "DA_AutobotTemplate",
            "/Game/Pioneer/Core/AI/TemplateData/Autobots/DA_AutobotTemplate",
            16,
            null);

    public static ImmutableArray<CoreAiBatch1UtilityAsset> UtilityAssets { get; } =
        ImmutableArray.Create<CoreAiBatch1UtilityAsset>(
            new(
                "DA_Common_Alert_Utility",
                "/Game/Pioneer/Core/AI/Archetypes/Base/Common/DA_Common_Alert_Utility",
                206,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_AlertnessUtility_0",
                        "ScriptImport:2bacd4296e0051a8",
                        72,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 1f, "Linear", 0f, 0f),
                                    new(0.3f, 0.1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_1",
                        "ScriptImport:2bacd4296e0051a8",
                        99,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0.2f, 0f, "Linear", 0f, 0f),
                                    new(0.3f, 1f, "Linear", 0f, 0f),
                                    new(0.6f, 0.12f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_3",
                        "ScriptImport:2bacd4296e0051a8",
                        72,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 1f, "Linear", 0f, 0f),
                                    new(0.3f, 0.1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_4",
                        "ScriptImport:2bacd4296e0051a8",
                        99,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(0.4f, 0f, "Linear", 0f, 0f),
                                    new(0.7f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_6",
                        "ScriptImport:2bacd4296e0051a8",
                        126,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0.2f, 0f, "Cubic", 0f, 0f),
                                    new(0.3f, 1f, "Linear", 4.75f, 4.75f),
                                    new(0.5f, 1f, "Cubic", -2.9333332f, -2.9333332f),
                                    new(0.6f, 0.12f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_7",
                        "ScriptImport:2bacd4296e0051a8",
                        99,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(0.4f, 0f, "Linear", 0f, 0f),
                                    new(0.7f, 0.3f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_0",
                        "ScriptImport:359aa64ea9976dbb",
                        12,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                ImmutableArray<CoreAiBatch1CurveKey>.Empty,
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_1",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(6.5f, 1f, "Linear", 0f, 0f),
                                    new(7.5f, 0f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_2",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(6.5f, 1f, "Linear", 0f, 0f),
                                    new(7.5f, 0f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_3",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(8f, 0f, "Linear", 0f, 0f),
                                    new(9f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_4",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(8f, 0f, "Linear", 0f, 0f),
                                    new(9f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_5",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(8f, 0f, "Linear", 0f, 0f),
                                    new(9f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null))),
            new(
                "DA_Hunt_Alert_Utility",
                "/Game/Pioneer/Core/AI/Archetypes/Flying/Hunt/DA_Hunt_Alert_Utility",
                175,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_AlertnessUtility_1",
                        "ScriptImport:2bacd4296e0051a8",
                        95,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0.3f, 1f, "Linear", 4.75f, 0f),
                                    new(0.5f, 1f, "Cubic", -2.9333332f, -2.9333332f),
                                    new(0.6f, 0.12f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_4",
                        "ScriptImport:2bacd4296e0051a8",
                        99,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(0.4f, 0f, "Linear", 0f, 0f),
                                    new(0.7f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_6",
                        "ScriptImport:2bacd4296e0051a8",
                        95,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0.3f, 1f, "Linear", 4.75f, 0f),
                                    new(0.5f, 1f, "Cubic", -2.9333332f, -2.9333332f),
                                    new(0.6f, 0.12f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_7",
                        "ScriptImport:2bacd4296e0051a8",
                        99,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(0.4f, 0f, "Linear", 0f, 0f),
                                    new(0.7f, 0.3f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_ConstantUtility_0",
                        "ScriptImport:380d728411cc18b6",
                        10,
                        ImmutableArray<CoreAiBatch1Curve>.Empty,
                        0.01f,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_0",
                        "ScriptImport:359aa64ea9976dbb",
                        12,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                ImmutableArray<CoreAiBatch1CurveKey>.Empty,
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_1",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(6.5f, 1f, "Linear", 0f, 0f),
                                    new(7.5f, 0f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_4",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(8f, 0f, "Linear", 0f, 0f),
                                    new(9f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetSenseUtility_5",
                        "ScriptImport:359aa64ea9976dbb",
                        72,
                        Curves(
                            new(
                                "TimeSinceSensed",
                                Keys(
                                    new(8f, 0f, "Linear", 0f, 0f),
                                    new(9f, 1f, "Linear", 0f, 0f)),
                                true,
                                null)),
                        null,
                        null,
                        null))),
            new(
                "DA_Hunt_Combat_Utility",
                "/Game/Pioneer/Core/AI/Archetypes/Flying/Hunt/DA_Hunt_Combat_Utility",
                114,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_AlertnessStateTimeUtility_0",
                        "ScriptImport:29c3e689bfdff1b8",
                        10,
                        Curves(
                            new("TimeSinceEntered", ImmutableArray<CoreAiBatch1CurveKey>.Empty, false, null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_CapabilityUtility_0",
                        "ScriptImport:a955a8b721a7bbb",
                        16,
                        ImmutableArray<CoreAiBatch1Curve>.Empty,
                        null,
                        "Part.Capability.Weapon.Primary",
                        null),
                    new(
                        "BT_ClearShotUtility_0",
                        "ScriptImport:3cfa7e1e96e6b17e",
                        10,
                        Curves(
                            new("ClearShotToUtilityCurve", ImmutableArray<CoreAiBatch1CurveKey>.Empty, false, null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_PlayerOnTopUtility_0",
                        "ScriptImport:1c7501a554cb3093",
                        130,
                        Curves(
                            new(
                                "TimeSpentOnTop",
                                Keys(
                                    new(0f, 0f, "Cubic", 0f, 0f),
                                    new(120f, 1f, "Cubic", 0f, 0f)),
                                false,
                                null),
                            new(
                                "AbsoluteDamageFromPlayerOnTop",
                                Keys(
                                    new(0f, 0f, "Cubic", 0f, 0f),
                                    new(20f, 1f, "Cubic", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetAngleUtility_0",
                        "ScriptImport:1fc8b1406f402af6",
                        95,
                        Curves(
                            new(
                                "AngleToRewardCurve",
                                Keys(
                                    new(0.75f, 0f, "Cubic", 0f, 0f),
                                    new(0.9300902f, 0.727944f, "Cubic", 12.705114f, 12.705218f),
                                    new(1f, 1f, "Cubic", 1.0965015f, 1.0965015f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_TargetDistanceUtility_0",
                        "ScriptImport:3044369fe34d04a",
                        123,
                        Curves(
                            new(
                                "DistanceToRewardCurve",
                                Keys(
                                    new(0f, 0.25f, "Cubic", 0f, 0f),
                                    new(250f, 1f, "Linear", 0f, 0f),
                                    new(1500f, 1f, "Cubic", -3.673565E-05f, -0.00028571428f),
                                    new(2500f, 0f, "Cubic", -0.0010574291f, -0.0010574254f)),
                                false,
                                null)),
                        null,
                        null,
                        true),
                    new(
                        "BT_TargetDistanceUtility_1",
                        "ScriptImport:3044369fe34d04a",
                        69,
                        Curves(
                            new(
                                "DistanceToRewardCurve",
                                Keys(
                                    new(0f, 1f, "Cubic", 0f, 0f),
                                    new(350f, 0.5f, "Cubic", -0.0047193184f, -0.0047183963f)),
                                false,
                                null)),
                        null,
                        null,
                        true))),
            new(
                "DA_Hunt_Idle_Utility",
                "/Game/Pioneer/Core/AI/Archetypes/Flying/Hunt/DA_Hunt_Idle_Utility",
                103,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_AlertnessStateTimeUtility_0",
                        "ScriptImport:29c3e689bfdff1b8",
                        68,
                        Curves(
                            new(
                                "TimeSinceEntered",
                                Keys(
                                    new(115f, 0.11f, "Linear", 0f, 0f),
                                    new(120f, 0f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessStateTimeUtility_1",
                        "ScriptImport:29c3e689bfdff1b8",
                        68,
                        Curves(
                            new(
                                "TimeSinceEntered",
                                Keys(
                                    new(45f, 0f, "Linear", 0f, 0f),
                                    new(60f, 1f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_CurrentHpaNavigationSpaceUtility_0",
                        "ScriptImport:1424be4c98560a8e",
                        6,
                        ImmutableArray<CoreAiBatch1Curve>.Empty,
                        null,
                        null,
                        null),
                    new(
                        "BT_UtilityOutdooriness_0",
                        "ScriptImport:3004ce37dc894ef",
                        68,
                        Curves(
                            new(
                                "OutdoorinessCurve",
                                Keys(
                                    new(0f, 1f, "Linear", 0f, 0f),
                                    new(0.6f, 0.1f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_UtilityOutdooriness_1",
                        "ScriptImport:3004ce37dc894ef",
                        68,
                        Curves(
                            new(
                                "OutdoorinessCurve",
                                Keys(
                                    new(0.6f, 0f, "Linear", 0f, 0f),
                                    new(0.7f, 1f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null))),
            new(
                "DA_InvestigateEventLocation_Utility",
                "/Game/Pioneer/Core/AI/Shared/BehaviorTree/Utilities/DA_InvestigateEventLocation_Utility",
                69,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_AlertnessUtility_0",
                        "ScriptImport:2bacd4296e0051a8",
                        68,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(0.2f, 1f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_AlertnessUtility_1",
                        "ScriptImport:2bacd4296e0051a8",
                        68,
                        Curves(
                            new(
                                "AlertnessCurve",
                                Keys(
                                    new(0f, 0.5f, "Linear", 0f, 0f),
                                    new(0.3f, 0f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null))),
            new(
                "DA_SmartObject_Guard_Monolith_Utility",
                "/Game/Pioneer/Core/AI/Shared/SmartObjects/DA_SmartObject_Guard_Monolith_Utility",
                66,
                null,
                ImmutableArray.Create<CoreAiBatch1UtilityExport>(
                    new(
                        "BT_HomeAreaDistanceUtility_0",
                        "ScriptImport:2984c560326ccae0",
                        95,
                        Curves(
                            new(
                                "DistanceToRewardCurve",
                                Keys(
                                    new(0f, 0f, "Linear", 0f, 0f),
                                    new(2000f, 0f, "Linear", 0f, 0f),
                                    new(4000f, 1f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null),
                    new(
                        "BT_HomeAreaDistanceUtility_1",
                        "ScriptImport:2984c560326ccae0",
                        95,
                        Curves(
                            new(
                                "DistanceToRewardCurve",
                                Keys(
                                    new(0f, 1f, "Linear", 0f, 0f),
                                    new(2000f, 1f, "Linear", 0f, 0f),
                                    new(4000f, 0f, "Linear", 0f, 0f)),
                                false,
                                null)),
                        null,
                        null,
                        null))));
}
