using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked face style visual patch definition extracted from
/// <c>/Game/Pioneer/Characters/Heads/FaceStyles/</c> in batch 1. Unresolved
/// <c>MaterialTemplate</c> and <c>FilterOnParentMaterial</c> references are preserved
/// explicitly as <see langword="null"/>.
/// </summary>
public sealed record CharacterFaceStyleBatchOneDefinition(
    string PackagePath,
    string AssetName,
    string FilterOnMaterialSlotName,
    string? MaterialTemplate,
    string? FilterOnParentMaterial);

/// <summary>
/// Verified character head face style definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 25 <c>complete</c> <c>DA_VP_FaceStyle_*</c> exports
/// under <c>/Game/Pioneer/Characters/Heads/FaceStyles/</c>.
/// </summary>
public static class CharactersHeadsBatchOneCatalog
{
    /// <summary>All 25 extracted <c>DA_VP_FaceStyle_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<CharacterFaceStyleBatchOneDefinition> All { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/AcneScar01/DA_VP_FaceStyle_AcneScar01",
            AssetName: "DA_VP_FaceStyle_AcneScar01",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/Bandaid01/DA_VP_FaceStyle_Bandaid01",
            AssetName: "DA_VP_FaceStyle_Bandaid01",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/BandaidNose/DA_VP_FaceStyle_BandaidNose",
            AssetName: "DA_VP_FaceStyle_BandaidNose",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/BlackEye/DA_VP_FaceStyle_BlackEye",
            AssetName: "DA_VP_FaceStyle_BlackEye",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/Bruised/DA_VP_FaceStyle_Bruised",
            AssetName: "DA_VP_FaceStyle_Bruised",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/BurnScar/DA_VP_FaceStyle_BurnScar",
            AssetName: "DA_VP_FaceStyle_BurnScar",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/DirtFull/DA_VP_FaceStyle_DirtFull",
            AssetName: "DA_VP_FaceStyle_DirtFull",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/DirtSpray01/DA_VP_FaceStyle_DirtSpray01",
            AssetName: "DA_VP_FaceStyle_DirtSpray01",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyeBand/DA_VP_FaceStyle_EyeBand",
            AssetName: "DA_VP_FaceStyle_EyeBand",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyeScar/DA_VP_FaceStyle_EyeScar",
            AssetName: "DA_VP_FaceStyle_EyeScar",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyeStripe/DA_VP_FaceStyle_EyeStripe",
            AssetName: "DA_VP_FaceStyle_EyeStripe",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyeStripeBlue/DA_VP_FaceStyle_EyeStripeBlue",
            AssetName: "DA_VP_FaceStyle_EyeStripeBlue",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyeStripeGreen/DA_VP_FaceStyle_EyeStripeGreen",
            AssetName: "DA_VP_FaceStyle_EyeStripeGreen",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/EyebrowBandaid/DA_VP_FaceStyle_EyebrowBandaid",
            AssetName: "DA_VP_FaceStyle_EyebrowBandaid",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/Eyeliner/DA_VP_FaceStyle_Eyeliner",
            AssetName: "DA_VP_FaceStyle_Eyeliner",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/Freckles/DA_VP_FaceStyle_Freckles",
            AssetName: "DA_VP_FaceStyle_Freckles",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/GelPatches/DA_VP_FaceStyle_GelPatches",
            AssetName: "DA_VP_FaceStyle_GelPatches",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/HennaTattoo/DA_VP_FaceStyle_HennaTattoo",
            AssetName: "DA_VP_FaceStyle_HennaTattoo",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/HennaTattooRed/DA_VP_FaceStyle_HennaTattooRed",
            AssetName: "DA_VP_FaceStyle_HennaTattooRed",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/KabukiFace/DA_VP_FaceStyle_KabukiFace",
            AssetName: "DA_VP_FaceStyle_KabukiFace",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/LipScar/DA_VP_FaceStyle_LipScar",
            AssetName: "DA_VP_FaceStyle_LipScar",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/MakeupGlamPurple/DA_VP_FaceStyle_MakeupGlamPurple",
            AssetName: "DA_VP_FaceStyle_MakeupGlamPurple",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/MilitaryPaint/DA_VP_FaceStyle_MilitaryPaint",
            AssetName: "DA_VP_FaceStyle_MilitaryPaint",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/MilitaryPaintWhite/DA_VP_FaceStyle_MilitaryPaint_White",
            AssetName: "DA_VP_FaceStyle_MilitaryPaint_White",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
        new(
            PackagePath: "/Game/Pioneer/Characters/Heads/FaceStyles/NeutralMakeup/DA_VP_FaceStyle_NeutralMakeup",
            AssetName: "DA_VP_FaceStyle_NeutralMakeup",
            FilterOnMaterialSlotName: "shader_head_shader",
            MaterialTemplate: null,
            FilterOnParentMaterial: null),
    ];
}
