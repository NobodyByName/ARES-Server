namespace Ares.Structs.Game.Characters;

public sealed record CharactersAssetsBatchElevenTagOverride(
    int TokenStreamVersion,
    IReadOnlyList<string> TagDictionary,
    IReadOnlyList<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription,
    IReadOnlyList<int> ModifierExportIndices);

public sealed record CharactersAssetsBatchElevenMaterialParameterOverride(
    int? MaterialTemplateImportIndex,
    string? MaterialTemplateTargetPath,
    string? FilterOnMaterialSlotName,
    int? FilterOnParentMaterialImportIndex);

public sealed record CharactersAssetsBatchElevenVisualPartEntry(
    string AssetName,
    string PackagePath,
    string OutfitFolder,
    string ExportClass,
    int? MeshImportIndex,
    string? MeshTargetPath,
    IReadOnlyList<string>? MaterialOverrides,
    IReadOnlyList<string>? BroadcastTags,
    IReadOnlyList<CharactersAssetsBatchElevenTagOverride>? TagOverrides,
    IReadOnlyList<CharactersAssetsBatchElevenMaterialParameterOverride>? MaterialParameterOverrides);

public sealed record CharactersAssetsBatchElevenOffsetBoneModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    int? BonePriority,
    IReadOnlyList<string> BoneTransforms);

public sealed record CharactersAssetsBatchElevenSetMaterialModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    bool SetInGameMaterial,
    string? MaterialPath,
    bool SetFrontEndMaterial,
    string? FrontEndMaterialPath,
    int? MaterialSlot);

public sealed record CharactersAssetsBatchElevenSetMeshModifierEntry(
    string OwnerAssetName,
    string ExportName,
    string ExportClass,
    string? SkeletalMeshPath);

public static class CharactersAssetsBatchElevenCatalog
{
    public const int PackageCount = 25;
    public const int CompleteExportCount = 35;

    public static IReadOnlyList<CharactersAssetsBatchElevenVisualPartEntry> VisualPartEntries { get; } = new CharactersAssetsBatchElevenVisualPartEntry[]
    {
        new(
            "DA_VP_Dweller_Lowerbody",
            "/Game/Pioneer/Characters/Assets/Dweller/LowerBody/DA_VP_Dweller_Lowerbody",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Lowerbody, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_Mask",
            "/Game/Pioneer/Characters/Assets/Dweller/Mask/DA_VP_Dweller_Mask",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_chin", "DialogueParameter.Helmet.4" },
            null,
            null),
        new(
            "DA_VP_Dweller_RobotArm",
            "/Game/Pioneer/Characters/Assets/Dweller/RobotArm/DA_VP_Dweller_RobotArm",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[RobotArm, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.meshtoggle" }, new[] { 0, 1, 2, 1, 0 }, null, " ALL( Character.MorphTarget.meshtoggle )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Dweller_Sleeves",
            "/Game/Pioneer/Characters/Assets/Dweller/Sleeves/DA_VP_Dweller_Sleeves",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Sleeves, ObjectReference { Value = -4, IsNull = False }]" },
            null,
            null,
            new CharactersAssetsBatchElevenMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_Dweller_SleevesOff",
            "/Game/Pioneer/Characters/Assets/Dweller/Sleeves/DA_VP_Dweller_SleevesOff",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            null,
            null,
            new[] { "[Sleeves, ObjectReference { Value = -4, IsNull = False }]" },
            null,
            null,
            new CharactersAssetsBatchElevenMaterialParameterOverride[]
            {
                new(-3, null, "Body", null)
            }),
        new(
            "DA_VP_Dweller_SleevesFur",
            "/Game/Pioneer/Characters/Assets/Dweller/SleevesFur/DA_VP_Dweller_SleevesFur",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[SleevesFur_Fur, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Dweller_Upperbody",
            "/Game/Pioneer/Characters/Assets/Dweller/Upperbody/DA_VP_Dweller_Upperbody",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Upperbody, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Dweller_Visor",
            "/Game/Pioneer/Characters/Assets/Dweller/Visor/DA_VP_Dweller_Visor",
            "Dweller",
            "ScriptImport:2640106fd9d5ddad",
            -5,
            null,
            null,
            null,
            null,
            null),
        new(
            "DA_VP_Enforcer_Accessories",
            "/Game/Pioneer/Characters/Assets/Enforcer/Accessories/DA_VP_Enforcer_Accessories",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Accessories, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Enforcer_Body",
            "/Game/Pioneer/Characters/Assets/Enforcer/Body/DA_VP_Enforcer_Body",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Body, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Body.Hide" },
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Enforcer_Boots",
            "/Game/Pioneer/Characters/Assets/Enforcer/Boots/DA_VP_Enforcer_Boots",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Boots, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Enforcer_Cape",
            "/Game/Pioneer/Characters/Assets/Enforcer/Cape/DA_VP_Enforcer_Cape",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -11,
            null,
            new[] { "[Cape, ObjectReference { Value = -5, IsNull = False }]" },
            null,
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            null),
        new(
            "DA_VP_Enforcer_Goggles",
            "/Game/Pioneer/Characters/Assets/Enforcer/Goggles/DA_VP_Enforcer_Goggles",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Goggles, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask" },
            null,
            null),
        new(
            "DA_VP_Enforcer_Helmet",
            "/Game/Pioneer/Characters/Assets/Enforcer/Helmet/DA_VP_Enforcer_Helmet",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.Helmet", "Character.Hair.MorphTarget.Helmet" },
            null,
            null),
        new(
            "DA_VP_Enforcer_LeftItems",
            "/Game/Pioneer/Characters/Assets/Enforcer/LeftItems/DA_VP_Enforcer_LeftItems",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[LeftItems, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Enforcer_Mask",
            "/Game/Pioneer/Characters/Assets/Enforcer/Mask/DA_VP_Enforcer_Mask",
            "Enforcer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Mask, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_nose", "Character.MorphTarget.default_chin", "DialogueParameter.Helmet.4", "Character.Headgear.CoversBeard" },
            null,
            null),
        new(
            "DA_VP_Fencer_ArmPad",
            "/Game/Pioneer/Characters/Assets/Fencer/ArmPad/DA_VP_Fencer_ArmPad",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ArmPad, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Fencer_Body",
            "/Game/Pioneer/Characters/Assets/Fencer/Body/DA_VP_Fencer_Body",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[TempName, ObjectReference { Value = -6, IsNull = False }]" },
            null,
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.MorphTarget.male" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.male )", new[] { 2 }),
                new(0, new[] { "Character.MorphTarget.female" }, new[] { 0, 1, 1, 1, 0 }, null, " ANY( Character.MorphTarget.female )", new[] { 3 })
            },
            new CharactersAssetsBatchElevenMaterialParameterOverride[]
            {
                new(-5, null, "Body", null)
            }),
        new(
            "DA_VP_Fencer_ChestPlate",
            "/Game/Pioneer/Characters/Assets/Fencer/ChestPlate/DA_VP_Fencer_ChestPlate",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[ChestPlate, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Fencer_Glasses",
            "/Game/Pioneer/Characters/Assets/Fencer/Glasses/DA_VP_Fencer_Glasses",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -13,
            null,
            new[] { "[Glasses, ObjectReference { Value = -6, IsNull = False }]", "[Glasses_Glass, ObjectReference { Value = -5, IsNull = False }]" },
            new[] { "Character.Hair.MorphTarget.Mask" },
            new CharactersAssetsBatchElevenTagOverride[]
            {
                new(0, new[] { "Character.Headgear.CoversHead" }, new[] { 0, 1, 3, 1, 0 }, null, " NONE( Character.Headgear.CoversHead )", new[] { 2 })
            },
            null),
        new(
            "DA_VP_Fencer_Helmet",
            "/Game/Pioneer/Characters/Assets/Fencer/Helmet/DA_VP_Fencer_Helmet",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Helmet, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.MorphTarget.default_ears", "Character.FacialHair.MorphTarget.ChinCover" },
            null,
            null),
        new(
            "DA_VP_Fencer_HipBox",
            "/Game/Pioneer/Characters/Assets/Fencer/HipBox/DA_VP_Fencer_HipBox",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[HipBox, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Fencer_Sash",
            "/Game/Pioneer/Characters/Assets/Fencer/Sash/DA_VP_Fencer_Sash",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Sash, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null),
        new(
            "DA_VP_Fencer_Visor",
            "/Game/Pioneer/Characters/Assets/Fencer/Visor/DA_VP_Fencer_Visor",
            "Fencer",
            "ScriptImport:2640106fd9d5ddad",
            -9,
            null,
            new[] { "[Visor, ObjectReference { Value = -3, IsNull = False }]" },
            new[] { "Character.Headgear.CoversHead", "DialogueParameter.Helmet.0" },
            null,
            null),
        new(
            "DA_VP_GWRanger_Ammeter",
            "/Game/Pioneer/Characters/Assets/GWRanger/Ammeter/DA_VP_GWRanger_Ammeter",
            "GWRanger",
            "ScriptImport:2640106fd9d5ddad",
            -7,
            null,
            new[] { "[Ammeter, ObjectReference { Value = -3, IsNull = False }]" },
            null,
            null,
            null)
    };

    public static IReadOnlyList<CharactersAssetsBatchElevenOffsetBoneModifierEntry> OffsetBoneModifierEntries { get; } = new CharactersAssetsBatchElevenOffsetBoneModifierEntry[]
    {
        new(
            "DA_VP_Dweller_Upperbody",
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
            "DA_VP_Dweller_Upperbody",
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
            "DA_VP_Enforcer_Body",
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
            "DA_VP_Enforcer_Body",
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
            "DA_VP_Enforcer_Cape",
            "CustomizationVisualPartOffsetBoneModifier_0",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Enforcer_Cape",
            "CustomizationVisualPartOffsetBoneModifier_1",
            "ScriptImport:2dbd119ebef0a1ba",
            20,
            new[]
            {
                "[backpackframe, Ares.GameDataExtract.Properties.PropertyBag]"
            }),
        new(
            "DA_VP_Fencer_Body",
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
            "DA_VP_Fencer_Body",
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

    public static IReadOnlyList<CharactersAssetsBatchElevenSetMaterialModifierEntry> SetMaterialModifierEntries { get; } = new CharactersAssetsBatchElevenSetMaterialModifierEntry[]
    {
        new(
            "DA_VP_Fencer_Glasses",
            "CustomizationVisualPartSetMaterialModifier_5",
            "ScriptImport:3133562cf09a8e65",
            false,
            "/Game/Pioneer/Characters/Assets/Fencer/Visor/MI_Visor_Visor_Glass_FrontEnd.MI_Visor_Visor_Glass_FrontEnd",
            true,
            "/Game/Pioneer/Characters/Assets/Fencer/Glasses/MI_Glasses_Glasses_Glass_FrontEnd.MI_Glasses_Glasses_Glass_FrontEnd",
            1)
    };

    public static IReadOnlyList<CharactersAssetsBatchElevenSetMeshModifierEntry> SetMeshModifierEntries { get; } = new CharactersAssetsBatchElevenSetMeshModifierEntry[]
    {
        new(
            "DA_VP_Dweller_RobotArm",
            "CustomizationVisualPartSetMeshModifier_1",
            "ScriptImport:3ece484f0fa14ea7",
            "/Game/Pioneer/Characters/Assets/Dweller/RobotArm/SK_Dweller_RobotArmGlovesOn.SK_Dweller_RobotArmGlovesOn")
    };
}
