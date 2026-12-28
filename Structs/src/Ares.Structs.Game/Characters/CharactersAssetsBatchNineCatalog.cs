namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchNineTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchNineMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchNineVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchNineTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchNineMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchNineOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchNineSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool SetInGameMaterial,
    string? MaterialPath,
    bool SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public sealed record CharactersAssetsBatchNineSetMeshModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? SkeletalMeshPath);

public static class CharactersAssetsBatchNineCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 33;

    public static IReadOnlyList<CharactersAssetsBatchNineVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchNineVisualPartEntry[]
    {
        new(
            "DA_VP_CasualPilot_Gloves",
            "/Game/Pioneer/Characters/Assets/CasualPilot/Gloves/DA_VP_CasualPilot_Gloves",
            "CasualPilot",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_CasualPilot_Headphones",
            "/Game/Pioneer/Characters/Assets/CasualPilot/Headphones/DA_VP_CasualPilot_Headphones",
            "CasualPilot",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Headphones, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_CasualPilot_LowerBody",
            "/Game/Pioneer/Characters/Assets/CasualPilot/LowerBody/DA_VP_CasualPilot_LowerBody",
            "CasualPilot",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LowerBody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_CasualPilot_Radio",
            "/Game/Pioneer/Characters/Assets/CasualPilot/Radio/DA_VP_CasualPilot_Radio",
            "CasualPilot",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Radio, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_CasualPilot_UpperBody",
            "/Game/Pioneer/Characters/Assets/CasualPilot/UpperBody/DA_VP_CasualPilot_UpperBody",
            "CasualPilot",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[UpperBody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchNineMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Cosmonaut_Chestbox",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Chestbox/DA_VP_Cosmonaut_Chestbox",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Chestbox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Cosmonaut_Helmet",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Helmet/DA_VP_Cosmonaut_Helmet",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Helmet, ObjectReference { Value = -6, IsNull = False }]", "[Helmet_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "DialogueParameter.Helmet.0" },
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Cosmonaut_HelmetUp",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Helmet/DA_VP_Cosmonaut_HelmetUp",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Helmet, ObjectReference { Value = -6, IsNull = False }]", "[Helmet_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead" },
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Cosmonaut_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/LowerBody/DA_VP_Cosmonaut_Lowerbody",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Cosmonaut_Sidebox",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Sidebox/DA_VP_Cosmonaut_Sidebox",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Sidebox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Cosmonaut_Straps",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Straps/DA_VP_Cosmonaut_Straps",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Straps, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Cosmonaut_Upperbody",
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Upperbody/DA_VP_Cosmonaut_Upperbody",
            "Cosmonaut",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male", "Character.MorphTarget.female" }, new[] { 0, 1, 1, 2, 0, 1 }, null, " ANY( Character.MorphTarget.male,\n Character.MorphTarget.female )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Dashwood_Bag",
            "/Game/Pioneer/Characters/Assets/Dashwood/Bag/DA_VP_Dashwood_Bag",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dashwood_Boots",
            "/Game/Pioneer/Characters/Assets/Dashwood/Boots/DA_VP_Dashwood_Boots",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dashwood_Gloves",
            "/Game/Pioneer/Characters/Assets/Dashwood/Gloves/DA_VP_Dashwood_Gloves",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            null,
            null),
        new(
            "DA_VP_Dashwood_Harness",
            "/Game/Pioneer/Characters/Assets/Dashwood/Harness/DA_VP_Dashwood_Harness",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Harness, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dashwood_Helmet",
            "/Game/Pioneer/Characters/Assets/Dashwood/Helmet/DA_VP_Dashwood_Helmet",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "DialogueParameter.Helmet.3", "Character.Headgear.CoversBeard", "Character.Headgear.Helmet", "Character.Headgear.CoversHead", "Character.Headgear.CoversTopOfHead", "Character.Headgear.HidesHead" },
            null,
            null),
        new(
            "DA_VP_Dashwood_Holster",
            "/Game/Pioneer/Characters/Assets/Dashwood/Holster/DA_VP_Dashwood_Holster",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Holster, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dashwood_Jacket",
            "/Game/Pioneer/Characters/Assets/Dashwood/Jacket/DA_VP_Dashwood_Jacket",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Jacket, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchNineMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Dashwood_Mask",
            "/Game/Pioneer/Characters/Assets/Dashwood/Mask/DA_VP_Dashwood_Mask",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask", "DialogueParameter.Helmet.4" },
            null,
            null),
        new(
            "DA_VP_Dashwood_Pants",
            "/Game/Pioneer/Characters/Assets/Dashwood/Pants/DA_VP_Dashwood_Pants",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Pants, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dashwood_Scarf",
            "/Game/Pioneer/Characters/Assets/Dashwood/Scarf/DA_VP_Dashwood_Scarf",
            "Dashwood",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Scarf, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.CollarFront", "Character.Hair.MorphTarget.Collar" },
            new CharactersAssetsBatchNineTagOverride[]
            {
                new(0, new[] { "Character.Headgear.Helmet" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.Headgear.Helmet )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_DeepSeaDiver_HarnessExtras",
            "/Game/Pioneer/Characters/Assets/Deep_Sea_Diver/HarnessExtras/DA_VP_DeepSeaDiver_HarnessExtras",
            "Deep_Sea_Diver",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HarnessExtras, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.CollarFront" },
            null,
            null),
        new(
            "DA_VP_DeepSeaDiver_OldHelmet",
            "/Game/Pioneer/Characters/Assets/Deep_Sea_Diver/OldHelmet/DA_VP_DeepSeaDiver_OldHelmet",
            "Deep_Sea_Diver",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[OldHelmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.Headgear.HidesHead", "DialogueParameter.Helmet.3", "Character.Headgear.CoversBeard" },
            null,
            null),
        new(
            "DA_VP_DeepSeaDiver_Tanks",
            "/Game/Pioneer/Characters/Assets/Deep_Sea_Diver/Tanks/DA_VP_DeepSeaDiver_Tanks",
            "Deep_Sea_Diver",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Tanks, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchNineOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchNineOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_CasualPilot_UpperBody",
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
            "DA_VP_CasualPilot_UpperBody",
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
            "DA_VP_Cosmonaut_Upperbody",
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
            "DA_VP_Dashwood_Jacket",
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
            "DA_VP_Dashwood_Jacket",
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

    public static IReadOnlyList<CharactersAssetsBatchNineSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchNineSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Cosmonaut_Helmet",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            null,
            true,
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd",
            1),
        new(
            "DA_VP_Cosmonaut_HelmetUp",
            "CustomizationVisualPartSetMaterialModifier_0",
            "ScriptImport:3133562cf09a8e65",
            false,
            null,
            true,
            "/Game/Pioneer/Characters/Assets/Cosmonaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd",
            1)
    };

    public static IReadOnlyList<CharactersAssetsBatchNineSetMeshModifierEntry> SetMeshModifierEntries { get; } = new CharactersAssetsBatchNineSetMeshModifierEntry[]
    {
        new(
            "DA_VP_Dashwood_Scarf",
            "CustomizationVisualPartSetMeshModifier_0",
            "ScriptImport:3ece484f0fa14ea7",
            "/Game/Pioneer/Characters/Assets/Dashwood/Scarf/SK_Dashwood_Scarf.SK_Dashwood_Scarf")
    };
}
