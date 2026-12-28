namespace Ares.Structs.Game.Characters;

public sealed record ScrappyVisualPartBatch1Entry(
    string PackageName,
    string AssetPath,
    string? StaticMeshPath,
    string? MeshPath,
    IReadOnlyList<string> MaterialOverrideSlots,
    bool OverrideAttachment,
    string? AttachToSocket,
    IReadOnlyList<string>? BroadcastTags,
    bool HasApplyTransform,
    int TagOverrideCount,
    string? BoneModifierExportName,
    IReadOnlyList<string>? BoneModifierBones);

public static class CharactersScrappyBatch1Catalog
{
    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterAgileAstronautHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_AgileAstronaut_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/AgileAstronaut/Helmet/DA_VP_Scrappy_Rooster_AgileAstronaut_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Audio.Customization.Scrappy.Helmet"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyAnglerHat { get; } = new(
        PackageName: "DA_VP_Scrappy_Angler_Hat",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Angler/Hat/DA_VP_Scrappy_Angler_Hat",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Hat"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterArcCoreHelmetEye { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_ArcCore_HelmetEye",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/ArcCore/HelmetEye/DA_VP_Scrappy_Rooster_ArcCore_HelmetEye",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["HelmetEye"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterArcCoreHelmetInnerShell { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_ArcCore_HelmetInnerShell",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/ArcCore/HelmetInnerShell/DA_VP_Scrappy_Rooster_ArcCore_HelmetInnerShell",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["HelmetInnerShell"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterArcCoreHelmetShell { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_ArcCore_HelmetShell",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/ArcCore/HelmetShell/DA_VP_Scrappy_Rooster_ArcCore_HelmetShell",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["HelmetShell"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartBansheeHelmet { get; } = new(
        PackageName: "DA_VP_Banshee_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Banshee/Helmet/DA_VP_Banshee_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_left"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterBatterHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Batter_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Batter/Helmet/DA_VP_Scrappy_Rooster_Batter_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: null,
        HasApplyTransform: true,
        TagOverrideCount: 1,
        BoneModifierExportName: "CustomizationVisualPartOffsetBoneModifier_0",
        BoneModifierBones: ["comb"]);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterBeekeeperBoonieHat { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Beekeeper_BoonieHat",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Beekeeper/BoonieHat/DA_VP_Scrappy_Rooster_Beekeeper_BoonieHat",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["BoonieHat"],
        OverrideAttachment: true,
        AttachToSocket: null,
        BroadcastTags: null,
        HasApplyTransform: true,
        TagOverrideCount: 1,
        BoneModifierExportName: "CustomizationVisualPartOffsetBoneModifier_0",
        BoneModifierBones: ["comb"]);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterBomberHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Bomber_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Bomber/Helmet/DA_VP_Scrappy_Rooster_Bomber_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterBomberHelmetTech { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Bomber_HelmetTech",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Bomber/HelmetTech/DA_VP_Scrappy_Rooster_Bomber_HelmetTech",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["HelmetTech"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: null,
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterBucket { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Bucket",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Bucket/DA_VP_Scrappy_Rooster_Bucket",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Bucket_01_A_001"],
        OverrideAttachment: true,
        AttachToSocket: null,
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right", "Audio.Customization.Scrappy.Bucket"],
        HasApplyTransform: false,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartButteroStraw { get; } = new(
        PackageName: "DA_VP_Buttero_Straw",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Buttero/Straw/DA_VP_Buttero_Straw",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Straw"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: null,
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterDeepSeaDiverHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Deep_Sea_Diver_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Deep_Sea_Diver/OldHelmet/DA_VP_Scrappy_Rooster_Deep_Sea_Diver_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["OldHelmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Audio.Customization.Scrappy.Diver"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyDraftyBeanie { get; } = new(
        PackageName: "DA_VP_Scrappy_Drafty_Beanie",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Drafty/Beanie/DA_VP_Scrappy_Drafty_Beanie",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Beanie"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyDraftyGoggles { get; } = new(
        PackageName: "DA_VP_Scrappy_Drafty_Goggles",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Drafty/Goggles/DA_VP_Scrappy_Drafty_Goggles",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Goggles"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterFencerGlasses { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Fencer_Glasses",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Fencer/Glasses/DA_VP_Scrappy_Rooster_Fencer_Glasses",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Glasses"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_front"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHelixFacemask { get; } = new(
        PackageName: "DA_VP_Scrappy_Helix_Facemask",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Helix/Facemask/DA_VP_Scrappy_Helix_Facemask",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Facemask"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHelixHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_Helix_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Helix/Helmet/DA_VP_Scrappy_Helix_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartHoplomachusHelmet { get; } = new(
        PackageName: "DA_VP_Hoplomachus_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Hoplomachus/Helmet/DA_VP_Hoplomachus_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_left"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHornetHunterHelmet { get; } = new(
        PackageName: "DA_VP_Scrappy_HornetHunter_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/HornetHunter/Helmet/DA_VP_Scrappy_HornetHunter_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHornetHunterHelmetOuter { get; } = new(
        PackageName: "DA_VP_Scrappy_HornetHunter_HelmetOuter",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/HornetHunter/HelmetOuter/DA_VP_Scrappy_HornetHunter_HelmetOuter",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["HelmetOuter"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHornetHunterHelmetside { get; } = new(
        PackageName: "DA_VP_Scrappy_HornetHunter_Helmetside",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/HornetHunter/Helmetside/DA_VP_Scrappy_HornetHunter_Helmetside",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmetside"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyHornetHunterHorntethead { get; } = new(
        PackageName: "DA_VP_Scrappy_HornetHunter_Horntethead",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/HornetHunter/Horntethead/DA_VP_Scrappy_HornetHunter_Horntethead",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Horntethead"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartIroncladHelmet { get; } = new(
        PackageName: "DA_VP_Ironclad_Helmet",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Ironclad/Helmet/DA_VP_Ironclad_Helmet",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Helmet"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static ScrappyVisualPartBatch1Entry VisualPartScrappyRoosterJanitorCap { get; } = new(
        PackageName: "DA_VP_Scrappy_Rooster_Janitor_Cap",
        AssetPath: "/Game/Pioneer/Characters/Scrappy/Assets/Janitor/Cap/DA_VP_Scrappy_Rooster_Janitor_Cap",
        StaticMeshPath: null,
        MeshPath: null,
        MaterialOverrideSlots: ["Cap"],
        OverrideAttachment: true,
        AttachToSocket: "head",
        BroadcastTags: ["Character.Scrappy.MorphTarget.comb_right"],
        HasApplyTransform: true,
        TagOverrideCount: 0,
        BoneModifierExportName: null,
        BoneModifierBones: null);

    public static IReadOnlyList<ScrappyVisualPartBatch1Entry> Entries { get; } =
    [
        VisualPartScrappyRoosterAgileAstronautHelmet,
        VisualPartScrappyAnglerHat,
        VisualPartScrappyRoosterArcCoreHelmetEye,
        VisualPartScrappyRoosterArcCoreHelmetInnerShell,
        VisualPartScrappyRoosterArcCoreHelmetShell,
        VisualPartBansheeHelmet,
        VisualPartScrappyRoosterBatterHelmet,
        VisualPartScrappyRoosterBeekeeperBoonieHat,
        VisualPartScrappyRoosterBomberHelmet,
        VisualPartScrappyRoosterBomberHelmetTech,
        VisualPartScrappyRoosterBucket,
        VisualPartButteroStraw,
        VisualPartScrappyRoosterDeepSeaDiverHelmet,
        VisualPartScrappyDraftyBeanie,
        VisualPartScrappyDraftyGoggles,
        VisualPartScrappyRoosterFencerGlasses,
        VisualPartScrappyHelixFacemask,
        VisualPartScrappyHelixHelmet,
        VisualPartHoplomachusHelmet,
        VisualPartScrappyHornetHunterHelmet,
        VisualPartScrappyHornetHunterHelmetOuter,
        VisualPartScrappyHornetHunterHelmetside,
        VisualPartScrappyHornetHunterHorntethead,
        VisualPartIroncladHelmet,
        VisualPartScrappyRoosterJanitorCap,
    ];
}
