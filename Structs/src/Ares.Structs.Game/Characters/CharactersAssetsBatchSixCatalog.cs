namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchSixTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchSixMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchSixWrapDeformation(
    bool? IsWrapDeformed,
    bool? IsWrapDeformedByHeadComponent);

public sealed record CharactersAssetsBatchSixVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchSixTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchSixMaterialParameterOverride>? MaterialParameterOverrides,
    CharactersAssetsBatchSixWrapDeformation? WrapDeformation);

public sealed record CharactersAssetsBatchSixOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchSixSetVisibilityModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? PartPath);

public static class CharactersAssetsBatchSixCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 37;

    public static IReadOnlyList<CharactersAssetsBatchSixVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchSixVisualPartEntry[]
    {
        new(
            "DA_VP_Banshee_Boots",
            "/Game/Pioneer/Characters/Assets/Banshee/Boots/DA_VP_Banshee_Boots",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Banshee_ChestTubes",
            "/Game/Pioneer/Characters/Assets/Banshee/ChestTubes/DA_VP_Banshee_ChestTubes",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[ChestTubes, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.ChestPieceOn" },
            null,
            null,
            null),
        new(
            "DA_VP_Banshee_Jacket",
            "/Game/Pioneer/Characters/Assets/Banshee/Jacket/DA_VP_Banshee_Jacket",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Jacket, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Collar" },
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null,
            null),
        new(
            "DA_VP_Banshee_LegArmor",
            "/Game/Pioneer/Characters/Assets/Banshee/LegArmor/DA_VP_Banshee_LegArmor",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LegArmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Banshee_LegHolster",
            "/Game/Pioneer/Characters/Assets/Banshee/LegHolster/DA_VP_Banshee_LegHolster",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LegHolster, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Banshee_LowerBody",
            "/Game/Pioneer/Characters/Assets/Banshee/LowerBody/DA_VP_Banshee_LowerBody",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LowerBody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Banshee_UpperBodyF",
            "/Game/Pioneer/Characters/Assets/Banshee/UpperBodyF/DA_VP_Banshee_UpperBodyF",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -15,
            null,
            new[] { "[UpperBodyF, ObjectReference { Value = -8, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.Body.Male" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Body.Male )", new[] { 3 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 2 })
            },
            new CharactersAssetsBatchSixMaterialParameterOverride[]
            {
                new(-7, null, "Body", null)
            },
            null),
        new(
            "DA_VP_Banshee_UpperBodyM",
            "/Game/Pioneer/Characters/Assets/Banshee/UpperBodyM/DA_VP_Banshee_UpperBodyM",
            "Banshee",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            null,
            null,
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.Body.Female" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Body.Female )", new[] { 3 }),
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 })
            },
            new CharactersAssetsBatchSixMaterialParameterOverride[]
            {
                new(-7, null, "Body", null)
            },
            null),
        new(
            "DA_VP_Batter_Bodyarmor",
            "/Game/Pioneer/Characters/Assets/Batter/Bodyarmor/DA_VP_Batter_Bodyarmor",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Bodycam",
            "/Game/Pioneer/Characters/Assets/Batter/Bodycam/DA_VP_Batter_Bodycam",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodycam, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Cablebox",
            "/Game/Pioneer/Characters/Assets/Batter/Cablebox/DA_VP_Batter_Cablebox",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Cablebox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Gloves",
            "/Game/Pioneer/Characters/Assets/Batter/Gloves/DA_VP_Batter_Gloves",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Grenades",
            "/Game/Pioneer/Characters/Assets/Batter/Grenades/DA_VP_Batter_Grenades",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Grenades, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Helmet",
            "/Game/Pioneer/Characters/Assets/Batter/Helmet/DA_VP_Batter_Helmet",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Helmet", "Character.Headgear.Helmet" },
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Kneeguard",
            "/Game/Pioneer/Characters/Assets/Batter/Kneeguard/DA_VP_Batter_Kneeguard",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Kneeguard, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Batter/LowerBody/DA_VP_Batter_Lowerbody",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Batter_Upperbody",
            "/Game/Pioneer/Characters/Assets/Batter/Upperbody/DA_VP_Batter_Upperbody",
            "Batter",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchSixMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            },
            null),
        new(
            "DA_VP_Beekeeper_BoonieHat",
            "/Game/Pioneer/Characters/Assets/Beekeeper/BoonieHat/DA_VP_Beekeeper_BoonieHat",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[BoonieHat, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Hat", "Character.Hair.MorphTarget.Hat" },
            null,
            null,
            null),
        new(
            "DA_VP_Beekeeper_Cape",
            "/Game/Pioneer/Characters/Assets/Beekeeper/Cape/DA_VP_Beekeeper_Cape",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Cape, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null,
            null),
        new(
            "DA_VP_Beekeeper_LowerBody",
            "/Game/Pioneer/Characters/Assets/Beekeeper/LowerBody/DA_VP_Beekeeper_LowerBody",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LowerBody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Beekeeper_Mask",
            "/Game/Pioneer/Characters/Assets/Beekeeper/Mask/DA_VP_Beekeeper_Mask",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "DialogueParameter.Helmet.4", "Character.Headgear.CoversBeard", "Character.MorphTarget.default_brows", "Character.MorphTarget.default_chin", "Character.MorphTarget.default_ears" },
            null,
            null,
            new(true, true)),
        new(
            "DA_VP_Beekeeper_UpperBody",
            "/Game/Pioneer/Characters/Assets/Beekeeper/UpperBody/DA_VP_Beekeeper_UpperBody",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[UpperBody, ObjectReference { Value = -6, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            new CharactersAssetsBatchSixTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchSixMaterialParameterOverride[]
            {
                new(-5, null, "shader_head_shader", null)
            },
            null),
        new(
            "DA_VP_Beekeeper_WaterTube",
            "/Game/Pioneer/Characters/Assets/Beekeeper/WaterTube/DA_VP_Beekeeper_WaterTube",
            "Beekeeper",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[WaterTube, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Antenna",
            "/Game/Pioneer/Characters/Assets/Bells/Antenna/DA_VP_Bells_Antenna",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Bells",
            "/Game/Pioneer/Characters/Assets/Bells/Bells/DA_VP_Bells_Bells",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchSixOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchSixOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Banshee_Jacket",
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
            "DA_VP_Banshee_Jacket",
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
            "DA_VP_Banshee_UpperBodyF",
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
            "DA_VP_Banshee_UpperBodyM",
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
            "DA_VP_Batter_Upperbody",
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
            "DA_VP_Batter_Upperbody",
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
            "DA_VP_Beekeeper_Cape",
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
            "DA_VP_Beekeeper_Cape",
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
            "DA_VP_Beekeeper_UpperBody",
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
            "DA_VP_Beekeeper_UpperBody",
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

    public static IReadOnlyList<CharactersAssetsBatchSixSetVisibilityModifierEntry> SetVisibilityModifierEntries { get; } = new CharactersAssetsBatchSixSetVisibilityModifierEntry[]
    {
        new(
            "DA_VP_Banshee_UpperBodyF",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            null),
        new(
            "DA_VP_Banshee_UpperBodyM",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            null)
    };
}
