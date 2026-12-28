namespace Ares.Structs.Game.Characters;

public sealed record CharactersSkinConfigsBatchOneEntry(
    string CategoryFolder,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    int SkinConfigCount,
    IReadOnlyList<string>? SkinConfigPaths);

public static class CharactersSkinConfigsBatchOneCatalog
{
    public static IReadOnlyList<CharactersSkinConfigsBatchOneEntry> Entries { get; } = new CharactersSkinConfigsBatchOneEntry[]
    {
        new("NPC", "DA_SkinConfig_All", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_All", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_All.DA_SkinConfig_All", "ScriptImport:3f541a2db3bb2571", 190, 45, null),
        new("NPC", "DA_SkinConfig_AllNoRaiders", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_AllNoRaiders", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_AllNoRaiders.DA_SkinConfig_AllNoRaiders", "ScriptImport:3f541a2db3bb2571", 90, 20, null),
        new("NPC", "DA_SkinConfig_Civilians", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Civilians", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Civilians.DA_SkinConfig_Civilians", "ScriptImport:3f541a2db3bb2571", 34, 6, null),
        new("NPC", "DA_SkinConfig_Janitors", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Janitors", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Janitors.DA_SkinConfig_Janitors", "ScriptImport:3f541a2db3bb2571", 42, 8, null),
        new("NPC", "DA_SkinConfig_Raiders", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Raiders", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Raiders.DA_SkinConfig_Raiders", "ScriptImport:3f541a2db3bb2571", 110, 25, null),
        new("NPC", "DA_SkinConfig_Recruits", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Recruits", "/Game/Pioneer/Characters/SkinConfigs/NPC/DA_SkinConfig_Recruits.DA_SkinConfig_Recruits", "ScriptImport:3f541a2db3bb2571", 34, 6, null),
    };
}
