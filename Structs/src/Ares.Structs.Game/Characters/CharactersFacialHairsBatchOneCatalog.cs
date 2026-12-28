namespace Ares.Structs.Game.Characters;

public sealed record CharactersFacialHairsBatchOneWrapDeformation(
    bool IsWrapDeformed,
    bool IsWrapDeformedByHeadComponent);

public sealed record CharactersFacialHairsBatchOneTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersFacialHairsBatchOneMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersFacialHairsBatchOneVisualPartEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string CategoryFolder,
    string ExportClass,
    int SerialSize,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    bool? OverrideAttachment,
    CharactersFacialHairsBatchOneWrapDeformation? WrapDeformation,
    IReadOnlyList<CharactersFacialHairsBatchOneTagOverride>? TagOverrides,
    IReadOnlyList<CharactersFacialHairsBatchOneMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersFacialHairsBatchOneSetMeshModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SkeletalMeshPackageName,
    string SkeletalMeshAssetName,
    string SkeletalMeshPath);

public sealed record CharactersFacialHairsBatchOneSetVisibilityModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string? PartPath);

public static class CharactersFacialHairsBatchOneCatalog
{
    public static IReadOnlyList<CharactersFacialHairsBatchOneVisualPartEntry> VisualPartEntries { get; } = new CharactersFacialHairsBatchOneVisualPartEntry[]
    {
        new("DA_VP_AnchorBeard", "/Game/Pioneer/Characters/FacialHairs/AnchorBeard/DA_VP_AnchorBeard", "/Game/Pioneer/Characters/FacialHairs/AnchorBeard/DA_VP_AnchorBeard.DA_VP_AnchorBeard", "AnchorBeard", "ScriptImport:2640106fd9d5ddad", 161, -13, null, new string[] { "[M_FacialHair, ObjectReference { Value = -5, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 2 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-6, null, "shader_head_shader", null) }),
        new("DA_VP_BeardFull", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull", "BeardFull", "ScriptImport:2640106fd9d5ddad", 2177, -15, null, new string[] { "[M_FacialHair, ObjectReference { Value = -8, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 8 }), new(0, new string[] { "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.FullCover", "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.CollarFront" }, new int[] { 0, 1, 5, 2, 2, 1, 0, 3, 4, 1, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.ChinCover ),\n  NONE( Character.FacialHair.MorphTarget.FullCover,\n Character.FacialHair.MorphTarget.HeadWrap,\n Character.FacialHair.MorphTarget.Mask,\n Character.FacialHair.MorphTarget.CollarFront ) )", new int[] { 2 }), new(0, new string[] { "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.FullCover", "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.CollarFront" }, new int[] { 0, 1, 5, 2, 2, 1, 0, 3, 4, 1, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.HeadWrap ),\n  NONE( Character.FacialHair.MorphTarget.ChinCover,\n Character.FacialHair.MorphTarget.FullCover,\n Character.FacialHair.MorphTarget.Mask,\n Character.FacialHair.MorphTarget.CollarFront ) )", new int[] { 3 }), new(0, new string[] { "Character.FacialHair.MorphTarget.CollarFront", "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.FullCover" }, new int[] { 0, 1, 5, 2, 2, 1, 0, 3, 4, 1, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.CollarFront ),\n  NONE( Character.FacialHair.MorphTarget.ChinCover,\n Character.FacialHair.MorphTarget.HeadWrap,\n Character.FacialHair.MorphTarget.Mask,\n Character.FacialHair.MorphTarget.FullCover ) )", new int[] { 4 }), new(0, new string[] { "Character.FacialHair.MorphTarget.FullCover", "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.CollarFront" }, new int[] { 0, 1, 5, 2, 2, 1, 0, 3, 4, 1, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.FullCover ),\n  NONE( Character.FacialHair.MorphTarget.ChinCover,\n Character.FacialHair.MorphTarget.HeadWrap,\n Character.FacialHair.MorphTarget.Mask,\n Character.FacialHair.MorphTarget.CollarFront ) )", new int[] { 5 }), new(0, new string[] { "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.FullCover", "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.CollarFront" }, new int[] { 0, 1, 5, 2, 2, 1, 0, 3, 4, 1, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.Mask ),\n  NONE( Character.FacialHair.MorphTarget.ChinCover,\n Character.FacialHair.MorphTarget.FullCover,\n Character.FacialHair.MorphTarget.HeadWrap,\n Character.FacialHair.MorphTarget.CollarFront ) )", new int[] { 6 }), new(0, new string[] { "Character.FacialHair.MorphTarget.HeadWrap", "Character.FacialHair.MorphTarget.Mask", "Character.FacialHair.MorphTarget.ChinCover", "Character.FacialHair.MorphTarget.FullCover", "Character.FacialHair.MorphTarget.CollarFront" }, new int[] { 0, 1, 5, 2, 2, 2, 0, 1, 3, 3, 2, 3, 4 }, null, " ALL(  ALL( Character.FacialHair.MorphTarget.HeadWrap,\n Character.FacialHair.MorphTarget.Mask ),\n  NONE( Character.FacialHair.MorphTarget.ChinCover,\n Character.FacialHair.MorphTarget.FullCover,\n Character.FacialHair.MorphTarget.CollarFront ) )", new int[] { 7 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-7, null, "shader_head_shader", null) }),
        new("DA_VP_FacialColorBlonde", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialColorBlonde", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialColorBlonde.DA_VP_FacialColorBlonde", "Materials", "ScriptImport:2640106fd9d5ddad", 40, null, null, null, null, null, null, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-4, null, "shader_head_shader", null), new(-3, null, "M_FacialHair", null) }),
        new("DA_VP_FacialHairColorBlack", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorBlack", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorBlack.DA_VP_FacialHairColorBlack", "Materials", "ScriptImport:2640106fd9d5ddad", 40, null, null, null, null, null, null, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-4, null, "shader_head_shader", null), new(-3, null, "M_FacialHair", null) }),
        new("DA_VP_FacialHairColorBrown", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorBrown", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorBrown.DA_VP_FacialHairColorBrown", "Materials", "ScriptImport:2640106fd9d5ddad", 40, null, null, null, null, null, null, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-4, null, "shader_head_shader", null), new(-3, null, "M_FacialHair", null) }),
        new("DA_VP_FacialHairColorGrey", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorGrey", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorGrey.DA_VP_FacialHairColorGrey", "Materials", "ScriptImport:2640106fd9d5ddad", 40, null, null, null, null, null, null, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-4, null, "shader_head_shader", null), new(-3, null, "M_FacialHair", null) }),
        new("DA_VP_FacialHairColorRed", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorRed", "/Game/Pioneer/Characters/FacialHairs/Materials/DA_VP_FacialHairColorRed.DA_VP_FacialHairColorRed", "Materials", "ScriptImport:2640106fd9d5ddad", 40, null, null, null, null, null, null, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-4, null, "shader_head_shader", null), new(-3, null, "M_FacialHair", null) }),
        new("DA_VP_MuttonChops", "/Game/Pioneer/Characters/FacialHairs/MuttonChops/DA_VP_MuttonChops", "/Game/Pioneer/Characters/FacialHairs/MuttonChops/DA_VP_MuttonChops.DA_VP_MuttonChops", "MuttonChops", "ScriptImport:2640106fd9d5ddad", 161, -13, null, new string[] { "[M_FacialHair, ObjectReference { Value = -6, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 2 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-5, null, "shader_head_shader", null) }),
        new("DA_VP_MoustacheRegular", "/Game/Pioneer/Characters/FacialHairs/ShortTidy/DA_VP_MoustacheRegular", "/Game/Pioneer/Characters/FacialHairs/ShortTidy/DA_VP_MoustacheRegular.DA_VP_MoustacheRegular", "ShortTidy", "ScriptImport:2640106fd9d5ddad", 161, -13, null, new string[] { "[M_FacialHair, ObjectReference { Value = -6, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 2 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-5, null, "shader_head_shader", null) }),
        new("DA_VP_SideBurns", "/Game/Pioneer/Characters/FacialHairs/SideBurns/DA_VP_SideBurns", "/Game/Pioneer/Characters/FacialHairs/SideBurns/DA_VP_SideBurns.DA_VP_SideBurns", "SideBurns", "ScriptImport:2640106fd9d5ddad", 140, -11, null, new string[] { "[M_FacialHair, ObjectReference { Value = -5, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 2 }) }, null),
        new("DA_VP_Stubble", "/Game/Pioneer/Characters/FacialHairs/Stubble/DA_VP_Stubble", "/Game/Pioneer/Characters/FacialHairs/Stubble/DA_VP_Stubble.DA_VP_Stubble", "Stubble", "ScriptImport:2640106fd9d5ddad", 161, -13, null, new string[] { "[M_FacialHair, ObjectReference { Value = -6, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversBeard" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversBeard ) )", new int[] { 2 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-5, null, "shader_head_shader", null) }),
        new("DA_VP_StubbleShort", "/Game/Pioneer/Characters/FacialHairs/StubbleShort/DA_VP_StubbleShort", "/Game/Pioneer/Characters/FacialHairs/StubbleShort/DA_VP_StubbleShort.DA_VP_StubbleShort", "StubbleShort", "ScriptImport:2640106fd9d5ddad", 154, null, null, new string[] { "[M_FacialHair, ObjectReference { Value = -6, IsNull = False }]" }, true, new(true, true), new CharactersFacialHairsBatchOneTagOverride[] { new(0, new string[] { "Character.Headgear.CoversHead" }, new int[] { 0, 1, 4, 1, 1, 1, 0 }, null, " ANY(  ANY( Character.Headgear.CoversHead ) )", new int[] { 2 }) }, new CharactersFacialHairsBatchOneMaterialParameterOverride[] { new(-5, null, "shader_head_shader", null) }),
    };

    public static IReadOnlyList<CharactersFacialHairsBatchOneSetMeshModifierEntry> SetMeshModifierEntries { get; } = new CharactersFacialHairsBatchOneSetMeshModifierEntry[]
    {
        new("DA_VP_BeardFull", "CustomizationVisualPartSetMeshModifier_0", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetMeshModifier_0", "ScriptImport:3ece484f0fa14ea7", 26, "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_ChinCover", "SK_BeardFull_ChinCover", "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_ChinCover.SK_BeardFull_ChinCover"),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetMeshModifier_1", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetMeshModifier_1", "ScriptImport:3ece484f0fa14ea7", 26, "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_HeadWrap", "SK_BeardFull_HeadWrap", "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_HeadWrap.SK_BeardFull_HeadWrap"),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetMeshModifier_2", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetMeshModifier_2", "ScriptImport:3ece484f0fa14ea7", 26, "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_CollarFront", "SK_BeardFull_CollarFront", "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_CollarFront.SK_BeardFull_CollarFront"),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetMeshModifier_3", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetMeshModifier_3", "ScriptImport:3ece484f0fa14ea7", 26, "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_FullCover", "SK_BeardFull_FullCover", "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_FullCover.SK_BeardFull_FullCover"),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetMeshModifier_4", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetMeshModifier_4", "ScriptImport:3ece484f0fa14ea7", 26, "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_Mask", "SK_BeardFull_Mask", "/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_Mask.SK_BeardFull_Mask"),
    };

    public static IReadOnlyList<CharactersFacialHairsBatchOneSetVisibilityModifierEntry> SetVisibilityModifierEntries { get; } = new CharactersFacialHairsBatchOneSetVisibilityModifierEntry[]
    {
        new("DA_VP_AnchorBeard", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/AnchorBeard/DA_VP_AnchorBeard.DA_VP_AnchorBeard:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetVisibilityModifier_0", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetVisibilityModifier_0", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_BeardFull", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/BeardFull/DA_VP_BeardFull.DA_VP_BeardFull:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_MuttonChops", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/MuttonChops/DA_VP_MuttonChops.DA_VP_MuttonChops:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_MoustacheRegular", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/ShortTidy/DA_VP_MoustacheRegular.DA_VP_MoustacheRegular:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_SideBurns", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/SideBurns/DA_VP_SideBurns.DA_VP_SideBurns:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_Stubble", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/Stubble/DA_VP_Stubble.DA_VP_Stubble:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
        new("DA_VP_StubbleShort", "CustomizationVisualPartSetVisibilityModifier_1", "/Game/Pioneer/Characters/FacialHairs/StubbleShort/DA_VP_StubbleShort.DA_VP_StubbleShort:CustomizationVisualPartSetVisibilityModifier_1", "ScriptImport:1ab80e36abe76901", 6, null),
    };
}
