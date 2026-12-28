using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class PioneerTailBatchFourCatalogTests
{
    [Fact]
    public void ModalConfigs_MatchExtractedCountsAndUnresolvedRefsAreNull()
    {
        IReadOnlyList<PioneerTailBatchFourModalConfigEntry> configs = PioneerTailBatchFourCatalog.ModalConfigs;
        Assert.Equal(2, configs.Count);
        Assert.All(configs, c =>
        {
            Assert.Equal("UI/Notifications", c.FolderKey);
            Assert.Equal("ScriptImport:37d2d2afd289d47e", c.ExportClass);
            Assert.Equal("complete", c.SchemaStatus);
            Assert.Null(c.ModalWidgetPaths);
        });

        PioneerTailBatchFourModalConfigEntry eor = Assert.Single(configs, c => c.AssetName == "DA_UIModalWidgetConfig_EndOfRound");
        Assert.Equal(84, eor.SerialSize);
        Assert.Equal(5, eor.ModalWidgetCount);

        PioneerTailBatchFourModalConfigEntry all = Assert.Single(configs, c => c.AssetName == "DA_UIModalWidgetConfiguration");
        Assert.Equal(770, all.SerialSize);
        Assert.Equal(54, all.ModalWidgetCount);
    }

    [Fact]
    public void TextChatChannels_MatchExtractedSubobjectProperties()
    {
        IReadOnlyList<PioneerTailBatchFourTextChatChannelEntry> channels = PioneerTailBatchFourCatalog.TextChatChannels;
        Assert.Equal(2, channels.Count);
        Assert.All(channels, c =>
        {
            Assert.Equal("UI/TextChat", c.FolderKey);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", c.PrimaryExportClass);
            Assert.Equal("error", c.PrimarySchemaStatus);
            Assert.Equal("ScriptImport:246ccca2365b3809", c.ItemExportClass);
            Assert.Equal("complete", c.ItemSchemaStatus);
        });

        PioneerTailBatchFourTextChatChannelEntry clan = Assert.Single(channels, c => c.AssetName == "DA_Clan_TextChatChannelMetaDataItem");
        Assert.Equal("UI.TextChat.Channel.Clan", clan.ChannelTag);
        Assert.Equal(1, clan.ChannelType);
        Assert.Equal("/Game/Pioneer/Core/UI/UI_Elements/Icons/Harvesters/T_IconHarverster.T_IconHarverster", clan.ChannelIconPath);

        PioneerTailBatchFourTextChatChannelEntry squad = Assert.Single(channels, c => c.AssetName == "DA_Squad_TextChatChannelMetaDataItem");
        Assert.Equal("UI.TextChat.Channel.Squad", squad.ChannelTag);
        Assert.Null(squad.ChannelType);
        Assert.Equal("/Game/Pioneer/UI/Assets/Social/T_Icon_Party.T_Icon_Party", squad.ChannelIconPath);
    }
}
