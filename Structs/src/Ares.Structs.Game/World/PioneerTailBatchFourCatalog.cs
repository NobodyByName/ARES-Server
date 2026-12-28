namespace Ares.Structs.Game.World;

public sealed record PioneerTailBatchFourModalConfigEntry(
    string FolderKey,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string SchemaStatus,
    int ModalWidgetCount,
    IReadOnlyList<string>? ModalWidgetPaths);

public sealed record PioneerTailBatchFourTextChatChannelEntry(
    string FolderKey,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string PrimaryExportClass,
    int PrimarySerialSize,
    string PrimarySchemaStatus,
    string ItemExportClass,
    int ItemSerialSize,
    string ItemSchemaStatus,
    string ChannelTag,
    int? ChannelType,
    string ChannelIconPath);

public static class PioneerTailBatchFourCatalog
{
    public static IReadOnlyList<PioneerTailBatchFourModalConfigEntry> ModalConfigs { get; } = new PioneerTailBatchFourModalConfigEntry[]
    {
        new(
            "UI/Notifications",
            "DA_UIModalWidgetConfig_EndOfRound",
            "/Game/Pioneer/UI/Notifications/DA_UIModalWidgetConfig_EndOfRound",
            "/Game/Pioneer/UI/Notifications/DA_UIModalWidgetConfig_EndOfRound.DA_UIModalWidgetConfig_EndOfRound",
            "ScriptImport:37d2d2afd289d47e",
            84,
            "complete",
            5,
            null),
        new(
            "UI/Notifications",
            "DA_UIModalWidgetConfiguration",
            "/Game/Pioneer/UI/Notifications/DA_UIModalWidgetConfiguration",
            "/Game/Pioneer/UI/Notifications/DA_UIModalWidgetConfiguration.DA_UIModalWidgetConfiguration",
            "ScriptImport:37d2d2afd289d47e",
            770,
            "complete",
            54,
            null),
    };

    public static IReadOnlyList<PioneerTailBatchFourTextChatChannelEntry> TextChatChannels { get; } = new PioneerTailBatchFourTextChatChannelEntry[]
    {
        new(
            "UI/TextChat",
            "DA_Clan_TextChatChannelMetaDataItem",
            "/Game/Pioneer/UI/TextChat/Channels/DA_Clan_TextChatChannelMetaDataItem",
            "/Game/Pioneer/UI/TextChat/Channels/DA_Clan_TextChatChannelMetaDataItem.DA_Clan_TextChatChannelMetaDataItem",
            "ScriptImport:2b79c39079edd6b7",
            14,
            "error",
            "ScriptImport:246ccca2365b3809",
            37,
            "complete",
            "UI.TextChat.Channel.Clan",
            1,
            "/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster"),
        new(
            "UI/TextChat",
            "DA_Squad_TextChatChannelMetaDataItem",
            "/Game/Pioneer/UI/TextChat/Channels/DA_Squad_TextChatChannelMetaDataItem",
            "/Game/Pioneer/UI/TextChat/Channels/DA_Squad_TextChatChannelMetaDataItem.DA_Squad_TextChatChannelMetaDataItem",
            "ScriptImport:2b79c39079edd6b7",
            14,
            "error",
            "ScriptImport:246ccca2365b3809",
            38,
            "complete",
            "UI.TextChat.Channel.Squad",
            null,
            "/Game/Pioneer/UI/Assets/Social/T_Icon_Party.T_Icon_Party"),
    };
}
