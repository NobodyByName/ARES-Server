using System.Collections.Immutable;

namespace Ares.Structs.Game.Characters;

/// <summary>Decoded <c>MaterialParameterOverrides</c> entry inside a <c>DA_VP_FaceStyle_*</c> export; unresolved refs remain explicitly <c>null</c>.</summary>
public sealed record CharacterHeadMaterialOverrideRecord(
    int MaterialTemplateImportIndex,
    string? ResolvedMaterialTemplatePath,
    string FilterOnMaterialSlotName,
    string? FilterOnParentMaterial);

/// <summary>
/// Verified cooked metadata for a <c>DA_VP_FaceStyle_*</c> export from
/// <c>/Game/Pioneer/Characters/Heads/</c> in <c>next-batch-characters-heads-2.json</c>.
/// </summary>
public sealed record CharacterHeadBatchTwoDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassImport,
    long SerialSize,
    bool DataAssetReadComplete,
    ImmutableArray<CharacterHeadMaterialOverrideRecord> MaterialParameterOverrides,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified final batch 2 character head face-style catalog extracted from cooked
/// <c>next-batch-characters-heads-2.json</c> (23 packages, 23 <c>complete</c> exports).
/// </summary>
public static class CharactersHeadsBatchTwoCatalog
{
    /// <summary>All 23 final <c>DA_VP_FaceStyle_*</c> exports in batch 2.</summary>
    public static ImmutableArray<CharacterHeadBatchTwoDefinition> FaceStyles { get; } =
    [
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/NoseStripe/DA_VP_FaceStyle_NoseStripe",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_NoseStripe",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/OilSplatter/DA_VP_FaceStyle_OilSplatter",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_OilSplatter",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/PaintedMask/DA_VP_FaceStyle_PaintedMask",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_PaintedMask",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/PaintedMaskBlack/DA_VP_FaceStyle_PaintedMaskBlack",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_PaintedMaskBlack",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SharkBite/DA_VP_FaceStyle_SharkBite",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SharkBite",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SkullPaint/DA_VP_FaceStyle_SkullPaint",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SkullPaint",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SmokeyEye/DA_VP_FaceStyle_SmokeyEye",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SmokeyEye",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SmokeyEyeRed/DA_VP_FaceStyle_SmokeyEye_Red",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SmokeyEye_Red",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/Sot/DA_VP_FaceStyle_Sot",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_Sot",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SotBlue/DA_VP_FaceStyle_Sot_Blue",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_Sot_Blue",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SpeckledFaceArt/DA_VP_FaceStyle_SpeckledFaceArt",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SpeckledFaceArt",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SportFacePaint/DA_VP_FaceStyle_SportFacePaint",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SportFacePaint",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SportFacePaintBlue/DA_VP_FaceStyle_SportFacePaint_Blue",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SportFacePaint_Blue",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SprayedEyes/DA_VP_FaceStyle_SprayedEyes",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SprayedEyes",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/SprayedEyesRed/DA_VP_FaceStyle_SprayedEyesRed",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_SprayedEyesRed",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TattooGlitch/DA_VP_FaceStyle_TattooGlitch",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TattooGlitch",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TattooKraken/DA_VP_FaceStyle_TattooKraken",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TattooKraken",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TattooSnake/DA_VP_FaceStyle_TattooSnake",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TattooSnake",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TattooSpider/DA_VP_FaceStyle_TattooSpider",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TattooSpider",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TribalEye/DA_VP_FaceStyle_TribalEye",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TribalEye",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TribalEyeRed/DA_VP_FaceStyle_TribalEyeRed",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TribalEyeRed",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TribalFace/DA_VP_FaceStyle_TribalFace",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TribalFace",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
        new CharacterHeadBatchTwoDefinition(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/TribalSheepFace/DA_VP_FaceStyle_TribalSheepFace",
            ExportIndex: 0,
            ExportName: "DA_VP_FaceStyle_TribalSheepFace",
            ClassImport: "ScriptImport:2640106fd9d5ddad",
            SerialSize: 25,
            DataAssetReadComplete: true,
            MaterialParameterOverrides:
            [
                new CharacterHeadMaterialOverrideRecord(
                    MaterialTemplateImportIndex: -3,
                    ResolvedMaterialTemplatePath: null,
                    FilterOnMaterialSlotName: "shader_head_shader",
                    FilterOnParentMaterial: null),
            ],
            TrailingUnverifiedPayload: null),
    ];
}
