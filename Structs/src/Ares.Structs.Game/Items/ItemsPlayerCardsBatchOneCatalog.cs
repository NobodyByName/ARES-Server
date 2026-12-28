namespace Ares.Structs.Game.Items;

public sealed record ItemsPlayerCardsBatchOneEntry(
    string CategoryFolder,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string IdentifierTag,
    int AssetId);

public static class ItemsPlayerCardsBatchOneCatalog
{
    public static IReadOnlyList<ItemsPlayerCardsBatchOneEntry> Entries { get; } = new ItemsPlayerCardsBatchOneEntry[]
    {
        new("Backgrounds", "DA_OI_PlayerCard_Background_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_01_Persistence.DA_OI_PlayerCard_Background_01_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Background.Background01", -708349293),
        new("Backgrounds", "DA_OI_PlayerCard_Background_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_02_Persistence.DA_OI_PlayerCard_Background_02_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Background.Background02", 622441912),
        new("Backgrounds", "DA_OI_PlayerCard_Background_03_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_03_Persistence", "/Game/Pioneer/Items/PlayerCards/Backgrounds/DA_OI_PlayerCard_Background_03_Persistence.DA_OI_PlayerCard_Background_03_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Background.Background03", 679200902),
        new("Badges", "DA_OI_PlayerCard_Badge_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Badges/DA_OI_PlayerCard_Badge_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Badges/DA_OI_PlayerCard_Badge_01_Persistence.DA_OI_PlayerCard_Badge_01_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Badge.Badge01", 615351193),
        new("Badges", "DA_OI_PlayerCard_Badge_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Badges/DA_OI_PlayerCard_Badge_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Badges/DA_OI_PlayerCard_Badge_02_Persistence.DA_OI_PlayerCard_Badge_02_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Badge.Badge02", 1280833957),
        new("Frames", "DA_OI_PlayerCard_Frame_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_01_Persistence.DA_OI_PlayerCard_Frame_01_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Frame.Frame01", -1873772345),
        new("Frames", "DA_OI_PlayerCard_Frame_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_02_Persistence.DA_OI_PlayerCard_Frame_02_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Frame.Frame02", -358708986),
        new("Frames", "DA_OI_PlayerCard_Frame_03_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_03_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_03_Persistence.DA_OI_PlayerCard_Frame_03_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Frame.Frame03", -24500633),
        new("Frames", "DA_OI_PlayerCard_Frame_04_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_04_Persistence", "/Game/Pioneer/Items/PlayerCards/Frames/DA_OI_PlayerCard_Frame_04_Persistence.DA_OI_PlayerCard_Frame_04_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Frame.Frame04", -329564296),
        new("Poses", "DA_OI_PlayerCard_Pose_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Poses/DA_OI_PlayerCard_Pose_01_Persistence", "/Game/Pioneer/Items/PlayerCards/Poses/DA_OI_PlayerCard_Pose_01_Persistence.DA_OI_PlayerCard_Pose_01_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Pose.Pose01", 998988753),
        new("Poses", "DA_OI_PlayerCard_Pose_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Poses/DA_OI_PlayerCard_Pose_02_Persistence", "/Game/Pioneer/Items/PlayerCards/Poses/DA_OI_PlayerCard_Pose_02_Persistence.DA_OI_PlayerCard_Pose_02_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Pose.Pose02", -223832883),
        new("Slot", "DA_OI_PlayerCard_Slot_Background_Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Background_Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Background_Persistence.DA_OI_PlayerCard_Slot_Background_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Slot.Background", 1495432647),
        new("Slot", "DA_OI_PlayerCard_Slot_Badge_01__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Badge_01__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Badge_01__Persistence.DA_OI_PlayerCard_Slot_Badge_01__Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Slot.Badge01", -1227990648),
        new("Slot", "DA_OI_PlayerCard_Slot_Badge_02__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Badge_02__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Badge_02__Persistence.DA_OI_PlayerCard_Slot_Badge_02__Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Slot.Badge02", -2044050911),
        new("Slot", "DA_OI_PlayerCard_Slot_Frame__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Frame__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Frame__Persistence.DA_OI_PlayerCard_Slot_Frame__Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Slot.Frame", 2012562613),
        new("Slot", "DA_OI_PlayerCard_Slot_Pose__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Pose__Persistence", "/Game/Pioneer/Items/PlayerCards/Slot/DA_OI_PlayerCard_Slot_Pose__Persistence.DA_OI_PlayerCard_Slot_Pose__Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.PlayerCard.Slot.Pose", -583960879),
    };
}
