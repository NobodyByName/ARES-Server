namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchFifteenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchFifteenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchFifteenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchFifteenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchFifteenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchFifteenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchFifteenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool? SetInGameMaterial,
    string? MaterialPath,
    bool? SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public sealed record CharactersAssetsBatchFifteenSetVisibilityModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? PartPath);

public static class CharactersAssetsBatchFifteenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 35;

    public static IReadOnlyList<CharactersAssetsBatchFifteenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchFifteenVisualPartEntry[]
    {
        new(
            "DA_VP_Hazard_Armor",
            "/Game/Pioneer/Characters/Assets/Hazard/Armor/DA_VP_Hazard_Armor",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Armor, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Hazard_Arms",
            "/Game/Pioneer/Characters/Assets/Hazard/Arms/DA_VP_Hazard_Arms",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Arms, ObjectReference { Value = -4, IsNull = False }]" },
            new[] { "Character.MorphTarget.ArmorOff" },
            null,
            new CharactersAssetsBatchFifteenMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_Hazard_ArmsOff",
            "/Game/Pioneer/Characters/Assets/Hazard/Arms/DA_VP_Hazard_ArmsOff",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            null,
            null,
            null,
            null,
            null,
            new CharactersAssetsBatchFifteenMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_Hazard_Balaclava",
            "/Game/Pioneer/Characters/Assets/Hazard/Balaclava/DA_VP_Hazard_Balaclava",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Balaclava, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.Headgear.CoversBeard", "Character.MorphTarget.default_ears", "DialogueParameter.Helmet.4" },
            null,
            null),
        new(
            "DA_VP_Hazard_Belt",
            "/Game/Pioneer/Characters/Assets/Hazard/Belt/DA_VP_Hazard_Belt",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Belt, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Boots",
            "/Game/Pioneer/Characters/Assets/Hazard/Boots/DA_VP_Hazard_Boots",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Canister",
            "/Game/Pioneer/Characters/Assets/Hazard/Canister/DA_VP_Hazard_Canister",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Canister, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Chigurh",
            "/Game/Pioneer/Characters/Assets/Hazard/Chigurh/DA_VP_Hazard_Chigurh",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Chigurh, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Gloves",
            "/Game/Pioneer/Characters/Assets/Hazard/Gloves/DA_VP_Hazard_Gloves",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Harness",
            "/Game/Pioneer/Characters/Assets/Hazard/Harness/DA_VP_Hazard_Harness",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Harness, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Headgear",
            "/Game/Pioneer/Characters/Assets/Hazard/Headgear/DA_VP_Hazard_Headgear",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Headgear, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet" },
            null,
            null),
        new(
            "DA_VP_Hazard_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Hazard/Lowerbody/DA_VP_Hazard_Lowerbody",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Mantle",
            "/Game/Pioneer/Characters/Assets/Hazard/Mantle/DA_VP_Hazard_Mantle",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Mantle, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Hazard_Mask",
            "/Game/Pioneer/Characters/Assets/Hazard/Mask/DA_VP_Hazard_Mask",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversBeard", "DialogueParameter.Helmet.1" },
            null,
            null),
        new(
            "DA_VP_Hazard_Upperbody",
            "/Game/Pioneer/Characters/Assets/Hazard/UpperBody/DA_VP_Hazard_Upperbody",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Hazard_Visor",
            "/Game/Pioneer/Characters/Assets/Hazard/Visor/DA_VP_Hazard_Visor",
            "Hazard",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Visor, ObjectReference { Value = -6, IsNull = False }]", "[Visor_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Helix_Bag",
            "/Game/Pioneer/Characters/Assets/Helix/Bag/DA_VP_Helix_Bag",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Helix_ClothMaskDown",
            "/Game/Pioneer/Characters/Assets/Helix/ClothMaskDown/DA_VP_Helix_ClothMaskDown",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ClothMaskDown, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Helix_ClothMaskOff",
            "/Game/Pioneer/Characters/Assets/Helix/ClothMaskUp/DA_VP_Helix_ClothMaskOff",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[MaskOff, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.FullCover", "Character.MorphTarget.default_chin" },
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.Headgear.Mask" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Headgear.Mask )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Helix_ClothMaskUp",
            "/Game/Pioneer/Characters/Assets/Helix/ClothMaskUp/DA_VP_Helix_ClothMaskUp",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[ClothMaskUp, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.Headgear.Mask" }, new[] { 0, 1, 3, 1, 0 }, null, " NONE( Character.Headgear.Mask )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Helix_Facemask",
            "/Game/Pioneer/Characters/Assets/Helix/Facemask/DA_VP_Helix_Facemask",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Facemask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.CollarFront", "Character.Hair.MorphTarget.Helmet", "Character.Headgear.Mask", "Character.Headgear.CoversHead" },
            null,
            null),
        new(
            "DA_VP_Helix_Helmet",
            "/Game/Pioneer/Characters/Assets/Helix/Helmet/DA_VP_Helix_Helmet",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_ears", "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet" },
            null,
            null),
        new(
            "DA_VP_Helix_HelmetEars",
            "/Game/Pioneer/Characters/Assets/Helix/HelmetEars/DA_VP_Helix_HelmetEars",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[HelmetEars, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.Headgear.Helmet" }, new[] { 0, 1, 3, 1, 0 }, null, " NONE( Character.Headgear.Helmet )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Helix_HelmetfaceToggle",
            "/Game/Pioneer/Characters/Assets/Helix/HelmetfaceToggle/DA_VP_Helix_HelmetfaceToggle",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HelmetfaceToggle, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.CollarFront", "Character.Hair.MorphTarget.Helmet", "Character.Headgear.Mask", "Character.Headgear.CoversHead" },
            null,
            null),
        new(
            "DA_VP_Helix_Jacket",
            "/Game/Pioneer/Characters/Assets/Helix/Jacket/DA_VP_Helix_Jacket",
            "Helix",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Jacket, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchFifteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchFifteenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            })
    };

    public static IReadOnlyList<CharactersAssetsBatchFifteenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchFifteenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Hazard_Armor",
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
            "DA_VP_Hazard_Armor",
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
            "DA_VP_Hazard_Upperbody",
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
            "DA_VP_Hazard_Upperbody",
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
            "DA_VP_Helix_Jacket",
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
            "DA_VP_Helix_Jacket",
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
            })
    };

    public static IReadOnlyList<CharactersAssetsBatchFifteenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchFifteenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Hazard_Visor",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/AgileAstronaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Hazard/Visor/MI_Hazard_Visor_Glass_FrontEnd.MI_Hazard_Visor_Glass_FrontEnd",
            1)
    };

    public static IReadOnlyList<CharactersAssetsBatchFifteenSetVisibilityModifierEntry> SetVisibilityModifierEntries { get; } = new CharactersAssetsBatchFifteenSetVisibilityModifierEntry[]
    {
        new(
            "DA_VP_Helix_ClothMaskOff",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            "/Game/Pioneer/Characters/Assets/Helix/ClothMaskUp/DA_VP_Helix_ClothMaskOff.DA_VP_Helix_ClothMaskOff"),
        new(
            "DA_VP_Helix_ClothMaskUp",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            "/Game/Pioneer/Characters/Assets/Helix/ClothMaskUp/DA_VP_Helix_ClothMaskUp.DA_VP_Helix_ClothMaskUp"),
        new(
            "DA_VP_Helix_HelmetEars",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            "/Game/Pioneer/Characters/Assets/Abyss/Airtube/DA_VP_Abyss_Airtube.DA_VP_Abyss_Airtube")
    };
}
