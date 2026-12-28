namespace Ares.Structs.Game.Items;

public sealed record ItemsRaiderVoiceBatchOneEntry(
    string CategoryFolder,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string IdentifierTag,
    int AssetId);

public static class ItemsRaiderVoiceBatchOneCatalog
{
    public static IReadOnlyList<ItemsRaiderVoiceBatchOneEntry> Entries { get; } = new ItemsRaiderVoiceBatchOneEntry[]
    {
        new("Root", "DA_RaiderVoiceSlot_Persistence", "/Game/Pioneer/Items/RaiderVoice/DA_RaiderVoiceSlot_Persistence", "/Game/Pioneer/Items/RaiderVoice/DA_RaiderVoiceSlot_Persistence.DA_RaiderVoiceSlot_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Slot", 997147605),
        new("Root", "DA_RaiderVoiceTreeRoot_Persistence", "/Game/Pioneer/Items/RaiderVoice/DA_RaiderVoiceTreeRoot_Persistence", "/Game/Pioneer/Items/RaiderVoice/DA_RaiderVoiceTreeRoot_Persistence.DA_RaiderVoiceTreeRoot_Persistence", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.TreeRoot", -1660874047),
        new("Voice01", "DA_Persistence_RaiderVoice_Voice01", "/Game/Pioneer/Items/RaiderVoice/Voice01/DA_Persistence_RaiderVoice_Voice01", "/Game/Pioneer/Items/RaiderVoice/Voice01/DA_Persistence_RaiderVoice_Voice01.DA_Persistence_RaiderVoice_Voice01", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice01", -737796246),
        new("Voice02", "DA_Persistence_RaiderVoice_Voice02", "/Game/Pioneer/Items/RaiderVoice/Voice02/DA_Persistence_RaiderVoice_Voice02", "/Game/Pioneer/Items/RaiderVoice/Voice02/DA_Persistence_RaiderVoice_Voice02.DA_Persistence_RaiderVoice_Voice02", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice02", -1767036252),
        new("Voice03", "DA_Persistence_RaiderVoice_Voice03", "/Game/Pioneer/Items/RaiderVoice/Voice03/DA_Persistence_RaiderVoice_Voice03", "/Game/Pioneer/Items/RaiderVoice/Voice03/DA_Persistence_RaiderVoice_Voice03.DA_Persistence_RaiderVoice_Voice03", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice03", -1002469071),
        new("Voice04", "DA_Persistence_RaiderVoice_Voice04", "/Game/Pioneer/Items/RaiderVoice/Voice04/DA_Persistence_RaiderVoice_Voice04", "/Game/Pioneer/Items/RaiderVoice/Voice04/DA_Persistence_RaiderVoice_Voice04.DA_Persistence_RaiderVoice_Voice04", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice04", 994466881),
        new("Voice05", "DA_Persistence_RaiderVoice_Voice05", "/Game/Pioneer/Items/RaiderVoice/Voice05/DA_Persistence_RaiderVoice_Voice05", "/Game/Pioneer/Items/RaiderVoice/Voice05/DA_Persistence_RaiderVoice_Voice05.DA_Persistence_RaiderVoice_Voice05", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice05", 1542228245),
        new("Voice06", "DA_Persistence_RaiderVoice_Voice06", "/Game/Pioneer/Items/RaiderVoice/Voice06/DA_Persistence_RaiderVoice_Voice06", "/Game/Pioneer/Items/RaiderVoice/Voice06/DA_Persistence_RaiderVoice_Voice06.DA_Persistence_RaiderVoice_Voice06", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice06", -1472357747),
        new("Voice07", "DA_Persistence_RaiderVoice_Voice07", "/Game/Pioneer/Items/RaiderVoice/Voice07/DA_Persistence_RaiderVoice_Voice07", "/Game/Pioneer/Items/RaiderVoice/Voice07/DA_Persistence_RaiderVoice_Voice07.DA_Persistence_RaiderVoice_Voice07", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice07", 421148001),
        new("Voice08", "DA_Persistence_RaiderVoice_Voice08", "/Game/Pioneer/Items/RaiderVoice/Voice08/DA_Persistence_RaiderVoice_Voice08", "/Game/Pioneer/Items/RaiderVoice/Voice08/DA_Persistence_RaiderVoice_Voice08.DA_Persistence_RaiderVoice_Voice08", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice08", 1646830849),
        new("Voice09", "DA_Persistence_RaiderVoice_Voice09", "/Game/Pioneer/Items/RaiderVoice/Voice09/DA_Persistence_RaiderVoice_Voice09", "/Game/Pioneer/Items/RaiderVoice/Voice09/DA_Persistence_RaiderVoice_Voice09.DA_Persistence_RaiderVoice_Voice09", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice09", 2024291267),
        new("Voice10", "DA_Persistence_RaiderVoice_Voice10", "/Game/Pioneer/Items/RaiderVoice/Voice10/DA_Persistence_RaiderVoice_Voice10", "/Game/Pioneer/Items/RaiderVoice/Voice10/DA_Persistence_RaiderVoice_Voice10.DA_Persistence_RaiderVoice_Voice10", "ScriptImport:3a2e3362c240f94b", 24, "Online.Item.RaiderVoice.Voice10", 33405188),
    };
}
