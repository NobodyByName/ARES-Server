namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchTwelveTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchTwelveMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchTwelveVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchTwelveTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchTwelveMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchTwelveOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchTwelveSetMeshModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? SkeletalMeshPath);

public static class CharactersAssetsBatchTwelveCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 35;

    public static IReadOnlyList<CharactersAssetsBatchTwelveVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchTwelveVisualPartEntry[]
    {
        new(
            "DA_VP_GWRanger_GlovesUnder",
            "/Game/Pioneer/Characters/Assets/GWRanger/GlovesUnder/DA_VP_GWRanger_GlovesUnder",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[GlovesUnder, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_Goggles",
            "/Game/Pioneer/Characters/Assets/GWRanger/Goggles/DA_VP_GWRanger_Goggles",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Goggles, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_Helmet",
            "/Game/Pioneer/Characters/Assets/GWRanger/Helmet/DA_VP_GWRanger_Helmet",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Helmet", "Character.Headgear.Helmet" },
            null,
            null),
        new(
            "DA_VP_GWRanger_LeatherBag",
            "/Game/Pioneer/Characters/Assets/GWRanger/LeatherBag/DA_VP_GWRanger_LeatherBag",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LeatherBag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_LowerBody",
            "/Game/Pioneer/Characters/Assets/GWRanger/LowerBody/DA_VP_GWRanger_LowerBody",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LowerBody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_Scarf",
            "/Game/Pioneer/Characters/Assets/GWRanger/Scarf/DA_VP_GWRanger_Scarf",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Scarf, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_Sleeves",
            "/Game/Pioneer/Characters/Assets/GWRanger/Sleeves/DA_VP_GWRanger_Sleeves",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Sleeves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GWRanger_SleevesShort",
            "/Game/Pioneer/Characters/Assets/GWRanger/SleevesShort/DA_VP_GWRanger_SleevesShort",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[SleevesShort, ObjectReference { Value = -4, IsNull = False }]" },
            new[] { "Character.Body.Show" },
            null,
            new CharactersAssetsBatchTwelveMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_GWRanger_UpperBody",
            "/Game/Pioneer/Characters/Assets/GWRanger/UpperBody/DA_VP_GWRanger_UpperBody",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[UpperBody, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_GWRanger_Walkman",
            "/Game/Pioneer/Characters/Assets/GWRanger/Walkman/DA_VP_GWRanger_Walkman",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Walkman, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Ghillie_Cable",
            "/Game/Pioneer/Characters/Assets/Ghillie/Cable/DA_VP_Ghillie_Cable",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Cable, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.meshtoggle" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.MorphTarget.meshtoggle )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Ghillie_Flower",
            "/Game/Pioneer/Characters/Assets/Ghillie/Flower/DA_VP_Ghillie_Flower",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Flower, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Ghillie_Frame",
            "/Game/Pioneer/Characters/Assets/Ghillie/Frame/DA_VP_Ghillie_Frame",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Frame, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Ghillie_Gloves",
            "/Game/Pioneer/Characters/Assets/Ghillie/Gloves/DA_VP_Ghillie_Gloves",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Ghillie_Hoodie",
            "/Game/Pioneer/Characters/Assets/Ghillie/Hoodie/DA_VP_Ghillie_Hoodie",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Hoodie, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.MorphTarget.default_ears", "Character.MorphTarget.HelmetOn" },
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Ghillie_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Ghillie/Lowerbody/DA_VP_Ghillie_Lowerbody",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Ghillie_PadMiddle",
            "/Game/Pioneer/Characters/Assets/Ghillie/PadMiddle/DA_VP_Ghillie_PadMiddle",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[PadMiddle, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.meshtoggle" },
            null,
            null),
        new(
            "DA_VP_Ghillie_Pads",
            "/Game/Pioneer/Characters/Assets/Ghillie/Pads/DA_VP_Ghillie_Pads",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Pads, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.meshtoggle" },
            null,
            null),
        new(
            "DA_VP_Ghillie_Radio",
            "/Game/Pioneer/Characters/Assets/Ghillie/Radio/DA_VP_Ghillie_Radio",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Radio, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.meshtoggle" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.MorphTarget.meshtoggle )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Ghillie_Sheisty",
            "/Game/Pioneer/Characters/Assets/Ghillie/Sheisty/DA_VP_Ghillie_Sheisty",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Sheisty, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.Headgear.CoversBeard", "Character.MorphTarget.default_ears", "DialogueParameter.Helmet.4" },
            null,
            null),
        new(
            "DA_VP_Ghillie_SheistyOpen",
            "/Game/Pioneer/Characters/Assets/Ghillie/SheistyOpen/DA_VP_Ghillie_SheistyOpen",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[SheistyOpen, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.FacialHair.MorphTarget.ChinCover", "Character.MorphTarget.default_ears" },
            null,
            null),
        new(
            "DA_VP_Ghillie_Tech",
            "/Game/Pioneer/Characters/Assets/Ghillie/Tech/DA_VP_Ghillie_Tech",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Tech, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Ghillie_Upperbody",
            "/Game/Pioneer/Characters/Assets/Ghillie/UpperBody/DA_VP_Ghillie_Upperbody",
            "Ghillie",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTwelveTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchTwelveMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Glitch_ArmTech",
            "/Game/Pioneer/Characters/Assets/Glitch/ArmTech/DA_VP_Glitch_ArmTech",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_Belt",
            "/Game/Pioneer/Characters/Assets/Glitch/Belt/DA_VP_Glitch_Belt",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchTwelveOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchTwelveOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_GWRanger_UpperBody",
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
            "DA_VP_GWRanger_UpperBody",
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
            "DA_VP_Ghillie_Frame",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            30,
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
            "DA_VP_Ghillie_Frame",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            30,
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
            "DA_VP_Ghillie_Hoodie",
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
            "DA_VP_Ghillie_Hoodie",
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
            "DA_VP_Ghillie_Upperbody",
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
            "DA_VP_Ghillie_Upperbody",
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

    public static IReadOnlyList<CharactersAssetsBatchTwelveSetMeshModifierEntry> SetMeshModifierEntries { get; } = new CharactersAssetsBatchTwelveSetMeshModifierEntry[]
    {
        new(
            "DA_VP_Ghillie_Cable",
            "CustomizationVisualPartSetMeshModifier_0",
            "ScriptImport:3ece484f0fa14ea7",
            "/Game/Pioneer/Characters/Assets/Ghillie/Cable/SK_Ghillie_Cable.SK_Ghillie_Cable"),
        new(
            "DA_VP_Ghillie_Radio",
            "CustomizationVisualPartSetMeshModifier_1",
            "ScriptImport:3ece484f0fa14ea7",
            "/Game/Pioneer/Characters/Assets/Ghillie/Radio/SK_Ghillie_Radio.SK_Ghillie_Radio")
    };
}
