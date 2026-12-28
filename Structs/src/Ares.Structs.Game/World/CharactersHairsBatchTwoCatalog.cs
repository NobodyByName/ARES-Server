using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked material parameter override entry extracted from a hair visual part asset.
/// Unresolved <c>ObjectReference</c> indices remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterHairBatchTwoMaterialParameterOverrideDefinition(
    string? MaterialTemplate,
    string FilterOnMaterialSlotName,
    string? FilterOnParentMaterial);

/// <summary>
/// Verified cooked tag override query extracted from a hair visual part asset.
/// </summary>
public sealed record CharacterHairBatchTwoTagOverrideDefinition(
    int TokenStreamVersion,
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string AutoDescription,
    string ModifierExportName);

/// <summary>
/// Verified cooked hair color visual part definition extracted from
/// <c>/Game/Pioneer/Characters/Hairs/Materials/HairColors/</c> in final batch 2.
/// </summary>
public sealed record CharacterHairBatchTwoColorDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<CharacterHairBatchTwoMaterialParameterOverrideDefinition> MaterialParameterOverrides);

/// <summary>
/// Verified cooked skeletal-mesh hair visual part definition extracted from
/// <c>/Game/Pioneer/Characters/Hairs/</c> in final batch 2.
/// Unresolved import <c>ObjectReference</c> indices and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record CharacterHairBatchTwoVisualPartDefinition(
    string PackagePath,
    string AssetName,
    string? Mesh,
    ImmutableArray<string> MaterialOverrideSlots,
    ImmutableArray<CharacterHairBatchTwoTagOverrideDefinition> TagOverrides,
    bool OverrideAttachment,
    ImmutableArray<string>? BroadcastTags,
    ImmutableArray<CharacterHairBatchTwoMaterialParameterOverrideDefinition> MaterialParameterOverrides,
    string VisibilityModifierExportName);

/// <summary>
/// Verified character hair visual part definitions (final batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 10 packages / 18 <c>complete</c> exports under
/// <c>/Game/Pioneer/Characters/Hairs/</c> (8 skeletal-mesh <c>DA_VP_*</c> assets with their visibility
/// modifier sub-exports, and 2 <c>DA_VP_HairColor*</c> assets). All unresolved import
/// <c>ObjectReference</c> indices and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public static class CharactersHairsBatchTwoCatalog
{
    /// <summary>Both extracted <c>DA_VP_HairColor*</c> definitions in final batch 2.</summary>
    public static ImmutableArray<CharacterHairBatchTwoColorDefinition> HairColors { get; } = [
        new CharacterHairBatchTwoColorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/Materials/HairColors/DA_VP_HairColorPink",
            AssetName: "DA_VP_HairColorPink",
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "M_Hair", FilterOnParentMaterial: null),
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "M_Braids", FilterOnParentMaterial: null),
            ]),
        new CharacterHairBatchTwoColorDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/Materials/HairColors/DA_VP_HairColorRed",
            AssetName: "DA_VP_HairColorRed",
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "M_Hair", FilterOnParentMaterial: null),
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "M_Braids", FilterOnParentMaterial: null),
            ]),
    ];

    /// <summary>All eight extracted skeletal-mesh hair <c>DA_VP_*</c> definitions in final batch 2.</summary>
    public static ImmutableArray<CharacterHairBatchTwoVisualPartDefinition> VisualParts { get; } = [
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/MiddleFade/DA_VP_MiddleFade",
            AssetName: "DA_VP_MiddleFade",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: [
                        "Character.Headgear.CoversHead",
                        "Character.Headgear.CoversTopOfHead",
                        "Character.Headgear.Hat",
                        "Character.Headgear.Helmet",
                        "Character.Headgear.Headband",
                    ],
                    QueryTokenStream: [0, 1, 4, 2, 1, 4, 0, 1, 2, 3, 2, 2, 4, 3],
                    AutoDescription: " ANY(  ANY( Character.Headgear.CoversHead,\n Character.Headgear.CoversTopOfHead,\n Character.Headgear.Hat,\n Character.Headgear.Helmet ),\n  ALL( Character.Headgear.Headband,\n Character.Headgear.Helmet ) )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/MohawkMessy/DA_VP_MohawkMessy",
            AssetName: "DA_VP_MohawkMessy",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: [
                        "Character.Headgear.CoversHead",
                        "Character.Headgear.Hairband",
                        "Character.Headgear.Hood",
                    ],
                    QueryTokenStream: [0, 1, 4, 2, 1, 1, 0, 2, 2, 1, 2],
                    AutoDescription: " ANY(  ANY( Character.Headgear.CoversHead ),\n  ALL( Character.Headgear.Hairband,\n Character.Headgear.Hood ) )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/Mullet/DA_VP_Mullet",
            AssetName: "DA_VP_Mullet",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: ["Character.Headgear.CoversHead"],
                    QueryTokenStream: [0, 1, 1, 1, 0],
                    AutoDescription: " ANY( Character.Headgear.CoversHead )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/MulletCurly/DA_VP_MulletCurly",
            AssetName: "DA_VP_MulletCurly",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: [
                        "Character.Headgear.CoversHead",
                        "Character.Headgear.Hood",
                        "Character.Headgear.Hairband",
                    ],
                    QueryTokenStream: [0, 1, 4, 2, 1, 1, 0, 2, 2, 1, 2],
                    AutoDescription: " ANY(  ANY( Character.Headgear.CoversHead ),\n  ALL( Character.Headgear.Hood,\n Character.Headgear.Hairband ) )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: ["Character.MorphTarget.default_ears"],
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/PonytailBigCurly/DA_VP_PonytailBigCurly",
            AssetName: "DA_VP_PonytailBigCurly",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: ["Character.Headgear.CoversHead"],
                    QueryTokenStream: [0, 1, 1, 1, 0],
                    AutoDescription: " ANY( Character.Headgear.CoversHead )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/RecedeMessy/DA_VP_RecedeMessy",
            AssetName: "DA_VP_RecedeMessy",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: [
                        "Character.Headgear.CoversHead",
                        "Character.Headgear.Hood",
                        "Character.Headgear.Hairband",
                    ],
                    QueryTokenStream: [0, 1, 4, 2, 1, 1, 0, 2, 2, 1, 2],
                    AutoDescription: " ANY(  ANY( Character.Headgear.CoversHead ),\n  ALL( Character.Headgear.Hood,\n Character.Headgear.Hairband ) )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/ShortUpswept/DA_VP_ShortUpswept",
            AssetName: "DA_VP_ShortUpswept",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: ["Character.Headgear.CoversHead"],
                    QueryTokenStream: [0, 1, 1, 1, 0],
                    AutoDescription: " ANY( Character.Headgear.CoversHead )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_1"),
        new CharacterHairBatchTwoVisualPartDefinition(
            PackagePath: "/Game/Pioneer/Characters/Hairs/ShortWavy/DA_VP_ShortWavy_01",
            AssetName: "DA_VP_ShortWavy_01",
            Mesh: null,
            MaterialOverrideSlots: ["M_Hair"],
            TagOverrides: [
                new CharacterHairBatchTwoTagOverrideDefinition(
                    TokenStreamVersion: 0,
                    TagDictionary: [
                        "Character.Headgear.CoversHead",
                        "Character.Headgear.Hood",
                        "Character.Headgear.Hairband",
                    ],
                    QueryTokenStream: [0, 1, 4, 2, 1, 1, 0, 2, 2, 1, 2],
                    AutoDescription: " ANY(  ANY( Character.Headgear.CoversHead ),\n  ALL( Character.Headgear.Hood,\n Character.Headgear.Hairband ) )",
                    ModifierExportName: "CustomizationVisualPartSetVisibilityModifier_0"),
            ],
            OverrideAttachment: true,
            BroadcastTags: null,
            MaterialParameterOverrides: [
                new CharacterHairBatchTwoMaterialParameterOverrideDefinition(MaterialTemplate: null, FilterOnMaterialSlotName: "shader_head_shader", FilterOnParentMaterial: null),
            ],
            VisibilityModifierExportName: "CustomizationVisualPartSetVisibilityModifier_0"),
    ];
}
