namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchThirteenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchThirteenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchThirteenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchThirteenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchThirteenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchThirteenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchThirteenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool? SetInGameMaterial,
    string? MaterialPath,
    bool? SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot,
    string? PartPath);

public sealed record CharactersAssetsBatchThirteenSetMeshModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? SkeletalMeshPath);

public sealed record CharactersAssetsBatchThirteenSetVisibilityModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? PartPath);

public static class CharactersAssetsBatchThirteenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 34;

    public static IReadOnlyList<CharactersAssetsBatchThirteenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchThirteenVisualPartEntry[]
    {
        new(
            "DA_VP_Glitch_Boots",
            "/Game/Pioneer/Characters/Assets/Glitch/Boots/DA_VP_Glitch_Boots",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_Gloves",
            "/Game/Pioneer/Characters/Assets/Glitch/Gloves/DA_VP_Glitch_Gloves",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_Goggles",
            "/Game/Pioneer/Characters/Assets/Glitch/Goggles/DA_VP_Glitch_Goggles",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Goggles, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Mask" },
            null,
            null),
        new(
            "DA_VP_Glitch_Helmet",
            "/Game/Pioneer/Characters/Assets/Glitch/Helmet/DA_VP_Glitch_Helmet",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.Headgear.CoversBeard", "DialogueParameter.Helmet.1" },
            null,
            null),
        new(
            "DA_VP_Glitch_HoodDown",
            "/Game/Pioneer/Characters/Assets/Glitch/HoodDown/DA_VP_Glitch_HoodDown",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_HoodUp",
            "/Game/Pioneer/Characters/Assets/Glitch/HoodUp/DA_VP_Glitch_HoodUp",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HoodUp, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Hood", "Character.Hair.MorphTarget.Hood" },
            null,
            null),
        new(
            "DA_VP_Glitch_Jacket",
            "/Game/Pioneer/Characters/Assets/Glitch/Jacket/DA_VP_Glitch_Jacket",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            null,
            null,
            new CharactersAssetsBatchThirteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Glitch_JacketSleeves",
            "/Game/Pioneer/Characters/Assets/Glitch/JacketSleeves/DA_VP_Glitch_JacketSleeves",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_Pants",
            "/Game/Pioneer/Characters/Assets/Glitch/Pants/DA_VP_Glitch_Pants",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Glitch_Sweater",
            "/Game/Pioneer/Characters/Assets/Glitch/Sweater/DA_VP_Glitch_Sweater",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Sweater, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchThirteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchThirteenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Glitch_Vest",
            "/Game/Pioneer/Characters/Assets/Glitch/Vest/DA_VP_Glitch_Vest",
            "Glitch",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Boots",
            "/Game/Pioneer/Characters/Assets/Goalie/Boots/DA_VP_Goalie_Boots",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_ChestGuard",
            "/Game/Pioneer/Characters/Assets/Goalie/ChestGuard/DA_VP_Goalie_ChestGuard",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ChestGuard, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Gloves",
            "/Game/Pioneer/Characters/Assets/Goalie/Gloves/DA_VP_Goalie_Gloves",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Helmet",
            "/Game/Pioneer/Characters/Assets/Goalie/Helmet/DA_VP_Goalie_Helmet",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet", "Character.FacialHair.MorphTarget.CollarFront" },
            null,
            null),
        new(
            "DA_VP_Goalie_HelmetUp",
            "/Game/Pioneer/Characters/Assets/Goalie/HelmetUp/DA_VP_Goalie_HelmetUp",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HelmetUp, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet", "Character.FacialHair.MorphTarget.CollarFront" },
            null,
            null),
        new(
            "DA_VP_Goalie_Legbox",
            "/Game/Pioneer/Characters/Assets/Goalie/LegBox/DA_VP_Goalie_Legbox",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LegBox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Pants",
            "/Game/Pioneer/Characters/Assets/Goalie/Pants/DA_VP_Goalie_Pants",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Pants, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Pauldrons",
            "/Game/Pioneer/Characters/Assets/Goalie/Pauldrons/DA_VP_Goalie_Pauldrons",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Pauldrons, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Slot.Armor" },
            null,
            null),
        new(
            "DA_VP_Goalie_RadioBag",
            "/Game/Pioneer/Characters/Assets/Goalie/RadioBag/DA_VP_Goalie_RadioBag",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[RadioBag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Goalie_Shirt",
            "/Game/Pioneer/Characters/Assets/Goalie/Shirt/DA_VP_Goalie_Shirt",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Shirt, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Headgear.Hood", "Character.Hair.MorphTarget.Hood" },
            new CharactersAssetsBatchThirteenTagOverride[]
            {
                new(0, new[] { "Character.Slot.Armor" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Slot.Armor )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Goalie_UpperBody",
            "/Game/Pioneer/Characters/Assets/Goalie/UpperBody/DA_VP_Goalie_UpperBody",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[UpperBody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchThirteenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchThirteenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Goalie_Visor",
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/DA_VP_Goalie_Visor",
            "Goalie",
            "ScriptImport:2640106fd9d5ddad",
            -17,
            null,
            new[] { "[Visor, ObjectReference { Value = -9, IsNull = False }]", "[VisorGlass, ObjectReference { Value = -8, IsNull = False }]" },
            null,
            new CharactersAssetsBatchThirteenTagOverride[]
            {
                new(0, new[] { "Character.Headgear.Helmet" }, new[] { 0, 1, 3, 1, 0 }, null, " NONE( Character.Headgear.Helmet )", new[] { 3, 2 })
            },
            new CharactersAssetsBatchThirteenMaterialParameterOverride[]
            {
                new(-7, null, "Body", null)
            }),
        new(
            "DA_VP_GrandRacer_Boots",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Boots/DA_VP_GrandRacer_Boots",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_GrandRacer_Gloves",
            "/Game/Pioneer/Characters/Assets/GrandRacer/Gloves/DA_VP_GrandRacer_Gloves",
            "GrandRacer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchThirteenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchThirteenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Glitch_Jacket",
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
            "DA_VP_Glitch_Jacket",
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
            "DA_VP_Glitch_Sweater",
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
            "DA_VP_Glitch_Sweater",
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
            "DA_VP_Goalie_UpperBody",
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
            "DA_VP_Goalie_UpperBody",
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

    public static IReadOnlyList<CharactersAssetsBatchThirteenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchThirteenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Goalie_Visor",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            null,
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/MI_Goalie_Visor_Glass.MI_Goalie_Visor_Glass",
            null,
            null,
            1,
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/DA_VP_Goalie_Visor.DA_VP_Goalie_Visor")
    };

    public static IReadOnlyList<CharactersAssetsBatchThirteenSetMeshModifierEntry> SetMeshModifierEntries { get; } = new CharactersAssetsBatchThirteenSetMeshModifierEntry[]
    {
        new(
            "DA_VP_Goalie_Shirt",
            "CustomizationVisualPartSetMeshModifier_0",
            "ScriptImport:3ece484f0fa14ea7",
            "/Game/Pioneer/Characters/Assets/Goalie/Shirt/SK_Goalie_Shirt.SK_Goalie_Shirt")
    };

    public static IReadOnlyList<CharactersAssetsBatchThirteenSetVisibilityModifierEntry> SetVisibilityModifierEntries { get; } = new CharactersAssetsBatchThirteenSetVisibilityModifierEntry[]
    {
        new(
            "DA_VP_Goalie_Visor",
            "CustomizationVisualPartSetVisibilityModifier_0",
            "ScriptImport:1ab80e36abe76901",
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/DA_VP_Goalie_Visor.DA_VP_Goalie_Visor")
    };
}
