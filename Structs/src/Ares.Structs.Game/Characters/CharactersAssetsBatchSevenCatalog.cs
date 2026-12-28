namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchSevenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchSevenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchSevenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchSevenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchSevenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchSevenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchSevenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool SetInGameMaterial,
    string? MaterialPath,
    bool SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public static class CharactersAssetsBatchSevenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 35;

    public static IReadOnlyList<CharactersAssetsBatchSevenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchSevenVisualPartEntry[]
    {
        new(
            "DA_VP_Bells_BellsOff",
            "/Game/Pioneer/Characters/Assets/Bells/Bells/DA_VP_Bells_BellsOff",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            null,
            null,
            new[] { "[None, ObjectReference { Value = 0, IsNull = True }]" },
            new[] { "Character.MorphTarget.BellsOff" },
            null,
            null),
        new(
            "DA_VP_Bells_Belt",
            "/Game/Pioneer/Characters/Assets/Bells/Belt/DA_VP_Bells_Belt",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male", "Character.MorphTarget.BellsOff" }, new[] { 0, 1, 5, 2, 1, 1, 0, 3, 1, 1 }, null, " ALL(  ANY( Character.MorphTarget.male ),\n  NONE( Character.MorphTarget.BellsOff ) )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female", "Character.MorphTarget.BellsOff" }, new[] { 0, 1, 5, 2, 1, 1, 0, 3, 1, 1 }, null, " ALL(  ANY( Character.MorphTarget.female ),\n  NONE( Character.MorphTarget.BellsOff ) )", new[] { 3 }),
                new(0, new[] { "Character.MorphTarget.male", "Character.MorphTarget.BellsOff" }, new[] { 0, 1, 2, 2, 0, 1 }, null, " ALL( Character.MorphTarget.male,\n Character.MorphTarget.BellsOff )", new[] { 4 }),
                new(0, new[] { "Character.MorphTarget.female", "Character.MorphTarget.BellsOff" }, new[] { 0, 1, 2, 2, 0, 1 }, null, " ALL( Character.MorphTarget.female,\n Character.MorphTarget.BellsOff )", new[] { 5 })
            },
            null),
        new(
            "DA_VP_Bells_Boots",
            "/Game/Pioneer/Characters/Assets/Bells/Boots/DA_VP_Bells_Boots",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Chain",
            "/Game/Pioneer/Characters/Assets/Bells/Chain/DA_VP_Bells_Chain",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Chain, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Fabric",
            "/Game/Pioneer/Characters/Assets/Bells/Fabric/DA_VP_Bells_Fabric",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Fabric, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_FurBottom",
            "/Game/Pioneer/Characters/Assets/Bells/FurBottom/DA_VP_Bells_FurBottom",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_FurBottomOff",
            "/Game/Pioneer/Characters/Assets/Bells/FurBottom/DA_VP_Bells_FurBottomOff",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            null,
            null,
            new[] { "[None, ObjectReference { Value = 0, IsNull = True }]" },
            new[] { "Character.MorphTarget.FurBottomOff" },
            null,
            null),
        new(
            "DA_VP_Bells_FurTop",
            "/Game/Pioneer/Characters/Assets/Bells/FurTop/DA_VP_Bells_FurTop",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Bells_Gloves",
            "/Game/Pioneer/Characters/Assets/Bells/Gloves/DA_VP_Bells_Gloves",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Jacket",
            "/Game/Pioneer/Characters/Assets/Bells/Jacket/DA_VP_Bells_Jacket",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -4, IsNull = False }]" },
            null,
            null,
            new CharactersAssetsBatchSevenMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_Bells_Mask",
            "/Game/Pioneer/Characters/Assets/Bells/Mask/DA_VP_Bells_Mask",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Mask, ObjectReference { Value = -6, IsNull = False }]", "[MaskGlass, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask" },
            new CharactersAssetsBatchSevenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Bells_MaskAttachment",
            "/Game/Pioneer/Characters/Assets/Bells/MaskAttachment/DA_VP_Bells_MaskAttachment",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Pants",
            "/Game/Pioneer/Characters/Assets/Bells/Pants/DA_VP_Bells_Pants",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_Scarf",
            "/Game/Pioneer/Characters/Assets/Bells/Scarf/DA_VP_Bells_Scarf",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "Character.Hair.MorphTarget.Collar", "Character.MorphTarget.default_ears" },
            null,
            null),
        new(
            "DA_VP_Bells_Tech",
            "/Game/Pioneer/Characters/Assets/Bells/Tech/DA_VP_Bells_Tech",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bodyarmor, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bells_WoodenMask",
            "/Game/Pioneer/Characters/Assets/Bells/WoodenMask/DA_VP_Bells_WoodenMask",
            "Bells",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[WoodenMask, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask", "Character.MorphTarget.MaskOn", "DialogueParameter.Helmet.4" },
            new CharactersAssetsBatchSevenTagOverride[]
            {
                new(0, Array.Empty<string>(), new[] { 0, 1, 2, 0 }, null, " ALL( )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Bomber_Bag",
            "/Game/Pioneer/Characters/Assets/Bomber/Bag/DA_VP_Bomber_Bag",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Bag, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bomber_ElbowGuard",
            "/Game/Pioneer/Characters/Assets/Bomber/ElbowGuard/DA_VP_Bomber_ElbowGuard",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ElbowGuard, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bomber_Helmet",
            "/Game/Pioneer/Characters/Assets/Bomber/Helmet/DA_VP_Bomber_Helmet",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversTopOfHead", "Character.Headgear.Hat", "Character.Hair.MorphTarget.Hat" },
            null,
            null),
        new(
            "DA_VP_Bomber_HelmetPadding",
            "/Game/Pioneer/Characters/Assets/Bomber/HelmetPadding/DA_VP_Bomber_HelmetPadding",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HelmetPadding, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_ears", "Character.Headgear.Headband", "Character.Hair.MorphTarget.Headband" },
            null,
            null),
        new(
            "DA_VP_Bomber_HelmetTech",
            "/Game/Pioneer/Characters/Assets/Bomber/HelmetTech/DA_VP_Bomber_HelmetTech",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[HelmetTech, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversTopOfHead" },
            null,
            null),
        new(
            "DA_VP_Bomber_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Bomber/LowerBody/DA_VP_Bomber_Lowerbody",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Bomber_Mask",
            "/Game/Pioneer/Characters/Assets/Bomber/Mask/DA_VP_Bomber_Mask",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_chin", "Character.Headgear.Mask", "Character.Hair.MorphTarget.Mask", "DialogueParameter.Helmet.2", "Character.FacialHair.MorphTarget.FullCover" },
            null,
            new CharactersAssetsBatchSevenMaterialParameterOverride[]
            {
                new(-4, null, "Body", null)
            }),
        new(
            "DA_VP_Bomber_Upperbody",
            "/Game/Pioneer/Characters/Assets/Bomber/UpperBody/DA_VP_Bomber_Upperbody",
            "Bomber",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchSevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchSevenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Buttero_ArmArmour",
            "/Game/Pioneer/Characters/Assets/Buttero/ArmArmour/DA_VP_Buttero_ArmArmour",
            "Buttero",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ArmArmour, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchSevenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchSevenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Bells_Belt",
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
            "DA_VP_Bells_Belt",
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
            "DA_VP_Bells_Belt",
            "CustomizationVisualPartOffsetBoneModifier_2",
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
            "DA_VP_Bells_Belt",
            "CustomizationVisualPartOffsetBoneModifier_3",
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
            "DA_VP_Bells_FurTop",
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
            "DA_VP_Bells_FurTop",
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
            "DA_VP_Bomber_Upperbody",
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
            "DA_VP_Bomber_Upperbody",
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

    public static IReadOnlyList<CharactersAssetsBatchSevenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchSevenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Bells_Mask",
            "CustomizationVisualPartSetMaterialModifier_1",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Bells/Mask/MI_Bells_Mask_Glass_FrontEnd.MI_Bells_Mask_Glass_FrontEnd",
            1),
        new(
            "DA_VP_Bells_WoodenMask",
            "CustomizationVisualPartSetMaterialModifier_1",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Bells/Mask/MI_Bells_Mask_Glass_FrontEnd.MI_Bells_Mask_Glass_FrontEnd",
            1)
    };
}
