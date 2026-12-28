namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchFourteenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchFourteenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchFourteenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchFourteenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchFourteenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchFourteenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchFourteenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool? SetInGameMaterial,
    string? MaterialPath,
    bool? SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public static class CharactersAssetsBatchFourteenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 39;

    public static IReadOnlyList<CharactersAssetsBatchFourteenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchFourteenVisualPartEntry[]
    {
        new(
            "DA_VP_GrandRacer_Helmet",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Helmet/DA_VP_GrandRacer_Helmet",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Helmet", "Character.Headgear.Helmet" },
            null,
            null),
        new(
            "DA_VP_GrandRacer_Jacket",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Jacket/DA_VP_GrandRacer_Jacket",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Jacket, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_GrandRacer_Kneepads",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Kneepads/DA_VP_GrandRacer_Kneepads",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Kneepads, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GrandRacer_Legpouch",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Legpouch/DA_VP_GrandRacer_Legpouch",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Legpouch, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GrandRacer_LowerBody",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Lowerbody/DA_VP_GrandRacer_LowerBody",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LowerBody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GrandRacer_ShoulderPad",
            "/Game/Pioneer/Characters/Assets/GrandRacer/ShoulderPad/DA_VP_GrandRacer_ShoulderPad",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[ShoulderPad, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.Setting.Jacket" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Setting.Jacket )", Array.Empty<int>())
            },
            null),
        new(
            "DA_VP_GrandRacer_StrapsTop",
            "/Game/Pioneer/Characters/Assets/GrandRacer/StrapsTop/DA_VP_GrandRacer_StrapsTop",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[StrapsTop, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_GrandRacer_UpperBody",
            "/Game/Pioneer/Characters/Assets/GrandRacer/UpperBody/DA_VP_GrandRacer_UpperBody",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[UpperBody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchFourteenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_GrandRacer_Visor",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Visor/DA_VP_GrandRacer_Visor",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Visor, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "DialogueParameter.Helmet.0" },
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_GrandRacer_Visor_Up",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Visor/DA_VP_GrandRacer_Visor_Up",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[VisorUp, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Greenhorn_Beanie",
            "/Game/Pioneer/Characters/Assets/Greenhorn/Beanie/DA_VP_Greenhorn_Beanie",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Beanie, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_ears", "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet" },
            null,
            null),
        new(
            "DA_VP_Greenhorn_Helmet",
            "/Game/Pioneer/Characters/Assets/Greenhorn/Helmet/DA_VP_Greenhorn_Helmet",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Helmet" },
            null,
            null),
        new(
            "DA_VP_Greenhorn_Jacket",
            "/Game/Pioneer/Characters/Assets/Greenhorn/Jacket/DA_VP_Greenhorn_Jacket",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Jacket, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Greenhorn_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Greenhorn/Lowerbody/DA_VP_Greenhorn_Lowerbody",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Greenhorn_Tech",
            "/Game/Pioneer/Characters/Assets/Greenhorn/Tech/DA_VP_Greenhorn_Tech",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Tech, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Greenhorn_Upperbody",
            "/Game/Pioneer/Characters/Assets/Greenhorn/UpperBody/DA_VP_Greenhorn_Upperbody",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchFourteenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Greenhorn_WaistBelts",
            "/Game/Pioneer/Characters/Assets/Greenhorn/WaistBelts/DA_VP_Greenhorn_WaistBelts",
            "Greenhorn",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[WaistBelts, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Gsuit_Accessories",
            "/Game/Pioneer/Characters/Assets/Gsuit/Accessories/DA_VP_Gsuit_Accessories",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Accessories, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Gsuit_Boots",
            "/Game/Pioneer/Characters/Assets/Gsuit/Boots/DA_VP_Gsuit_Boots",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Gsuit_Headgear",
            "/Game/Pioneer/Characters/Assets/Gsuit/Headgear/DA_VP_Gsuit_Headgear",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Headgear, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.MorphTarget.default_ears", "Character.FacialHair.MorphTarget.ChinCover" },
            null,
            null),
        new(
            "DA_VP_Gsuit_Helmet",
            "/Game/Pioneer/Characters/Assets/Gsuit/Helmet/DA_VP_Gsuit_Helmet",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.MorphTarget.default_ears", "Character.FacialHair.MorphTarget.ChinCover" },
            null,
            null),
        new(
            "DA_VP_Gsuit_Suit",
            "/Game/Pioneer/Characters/Assets/Gsuit/Suit/DA_VP_Gsuit_Suit",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Suit, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Gsuit_Tubes",
            "/Game/Pioneer/Characters/Assets/Gsuit/Tubes/DA_VP_Gsuit_Tubes",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Tubes, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Gsuit_Vest",
            "/Game/Pioneer/Characters/Assets/Gsuit/Vest/DA_VP_Gsuit_Vest",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Vest, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Gsuit_Visor",
            "/Game/Pioneer/Characters/Assets/Gsuit/Visor/DA_VP_Gsuit_Visor",
            "Gsuit",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Visor, ObjectReference { Value = -6, IsNull = False }]", "[Visor_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "DialogueParameter.Helmet.1" },
            new CharactersAssetsBatchFourteenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchFourteenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchFourteenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_GrandRacer_Jacket",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_GrandRacer_Jacket",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_GrandRacer_StrapsTop",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            15,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_GrandRacer_UpperBody",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_GrandRacer_UpperBody",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Greenhorn_Upperbody",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Greenhorn_Upperbody",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Gsuit_Suit",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Gsuit_Suit",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            null,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Gsuit_Vest",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Gsuit_Vest",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_1_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_8_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_l, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_7_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_5_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_6_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_4_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_3_r, Ares.GameDataExtract.Properties.PropertyBag]",
                "[strap_2_r, Ares.GameDataExtract.Properties.PropertyBag]"
            })
    };

    public static IReadOnlyList<CharactersAssetsBatchFourteenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchFourteenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_GrandRacer_Visor",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            null,
            true,
            "/Game/Pioneer/Characters/Assets/GrandRacer/Visor/MI_GrandRacer_Visor_Glass_FrontEnd.MI_GrandRacer_Visor_Glass_FrontEnd",
            null),
        new(
            "DA_VP_GrandRacer_Visor_Up",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            null,
            true,
            "/Game/Pioneer/Characters/Assets/GrandRacer/Visor/MI_GrandRacer_Visor_Glass_FrontEnd.MI_GrandRacer_Visor_Glass_FrontEnd",
            null),
        new(
            "DA_VP_Gsuit_Visor",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            null,
            true,
            "/Game/Pioneer/Characters/Assets/Gsuit/Visor/MI_Visor_Visor_Glass_FrontEnd.MI_Visor_Visor_Glass_FrontEnd",
            1)
    };
}
