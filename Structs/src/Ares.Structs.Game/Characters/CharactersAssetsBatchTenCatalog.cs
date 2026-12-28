namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchTenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchTenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchTenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchTenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchTenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchTenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchTenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool SetInGameMaterial,
    string? MaterialPath,
    bool SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public static class CharactersAssetsBatchTenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 34;

    public static IReadOnlyList<CharactersAssetsBatchTenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchTenVisualPartEntry[]
    {
        new(
            "DA_VP_DeepSeaDiver_Tubes",
            "/Game/Pioneer/Characters/Assets/Deep_Sea_Diver/Tubes/DA_VP_DeepSeaDiver_Tubes",
            "Deep_Sea_Diver",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Tubes, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Drafty_Beanie",
            "/Game/Pioneer/Characters/Assets/Drafty/Beanie/DA_VP_Drafty_Beanie",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Beanie, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversTopOfHead", "Character.Hair.MorphTarget.Hat" },
            null,
            null),
        new(
            "DA_VP_Drafty_ChestBag",
            "/Game/Pioneer/Characters/Assets/Drafty/ChestBag/DA_VP_Drafty_ChestBag",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ChestBag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Drafty_Goggles",
            "/Game/Pioneer/Characters/Assets/Drafty/Goggles/DA_VP_Drafty_Goggles",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Goggles, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Drafty_Jacket",
            "/Game/Pioneer/Characters/Assets/Drafty/Jacket/DA_VP_Drafty_Jacket",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Jacket, ObjectReference { Value = -6, IsNull = False }]" },
            new[] { "Character.FacialHair.MorphTarget.CollarFront" },
            new CharactersAssetsBatchTenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchTenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Drafty_LegRadio",
            "/Game/Pioneer/Characters/Assets/Drafty/LegRadio/DA_VP_Drafty_LegRadio",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LegRadio, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Drafty_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Drafty/LowerBody/DA_VP_Drafty_Lowerbody",
            "Drafty",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Airbox",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Airbox/DA_VP_Driftcoat_Airbox",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Airbox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Boots",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Boots/DA_VP_Driftcoat_Boots",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Helmet",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Helmet/DA_VP_Driftcoat_Helmet",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet", "DialogueParameter.Helmet.2", "Character.Headgear.CoversBeard" },
            null,
            null),
        new(
            "DA_VP_Driftcoat_InnerSleeves",
            "/Game/Pioneer/Characters/Assets/Driftcoat/InnerSleeves/DA_VP_Driftcoat_InnerSleeves",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[InnerSleeves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Jacket",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Jacket/DA_VP_Driftcoat_Jacket",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Jacket, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Collar" },
            new CharactersAssetsBatchTenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 }),
                new(0, new[] { "Character.MorphTarget.female", "Character.MorphTarget.male" }, new[] { 0, 1, 1, 2, 0, 1 }, null, " ANY( Character.MorphTarget.female,\n Character.MorphTarget.male )", new[] { 4 })
            },
            null),
        new(
            "DA_VP_Driftcoat_JacketSleeves",
            "/Game/Pioneer/Characters/Assets/Driftcoat/JacketSleeves/DA_VP_Driftcoat_JacketSleeves",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[JacketSleeves, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Pants",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Pants/DA_VP_Driftcoat_Pants",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Pants, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Pipe",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Pipe/DA_VP_Driftcoat_Pipe",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Pipe, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Driftcoat_Upperbody",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Upperbody/DA_VP_Driftcoat_Upperbody",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchTenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Driftcoat_Visor",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/DA_VP_Driftcoat_Visor",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Visor, ObjectReference { Value = -6, IsNull = False }]", "[Visor_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Driftcoat_VisorUp",
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/DA_VP_Driftcoat_VisorUp",
            "Driftcoat",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[VisorUp, ObjectReference { Value = -6, IsNull = False }]", "[Visor_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchTenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Dweller_Armguard",
            "/Game/Pioneer/Characters/Assets/Dweller/Armguard/DA_VP_Dweller_Armguard",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Armguard, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_Armor",
            "/Game/Pioneer/Characters/Assets/Dweller/Armor/DA_VP_Dweller_Armor",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Armor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_Bag",
            "/Game/Pioneer/Characters/Assets/Dweller/Bag/DA_VP_Dweller_Bag",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_Gloves",
            "/Game/Pioneer/Characters/Assets/Dweller/Gloves/DA_VP_Dweller_Gloves",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Gloves, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.meshtoggle" },
            null,
            null),
        new(
            "DA_VP_Dweller_Goggles",
            "/Game/Pioneer/Characters/Assets/Dweller/Goggles/DA_VP_Dweller_Goggles",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Goggles, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask" },
            null,
            null),
        new(
            "DA_VP_Dweller_Harness",
            "/Game/Pioneer/Characters/Assets/Dweller/Harness/DA_VP_Dweller_Harness",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Harness, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_HoodieFur",
            "/Game/Pioneer/Characters/Assets/Dweller/HoodieFur/DA_VP_Dweller_HoodieFur",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HoodieFur_Fur, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.MorphTarget.default_ears" },
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchTenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchTenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Drafty_Jacket",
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
            "DA_VP_Drafty_Jacket",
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
            "DA_VP_Driftcoat_Jacket",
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
            "DA_VP_Driftcoat_Jacket",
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
            "DA_VP_Driftcoat_Jacket",
            "CustomizationVisualPartOffsetBoneModifier_2",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[PistolStowSlot_1, Ares.GameDataExtract.Properties.PropertyBag]",
                "[PistolStowSlot_2, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Driftcoat_Upperbody",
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
            "DA_VP_Driftcoat_Upperbody",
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

    public static IReadOnlyList<CharactersAssetsBatchTenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchTenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Driftcoat_Visor",
            "CustomizationVisualPartSetMaterialModifier_1",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            1),
        new(
            "DA_VP_Driftcoat_VisorUp",
            "CustomizationVisualPartSetMaterialModifier_1",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            1)
    };
}
