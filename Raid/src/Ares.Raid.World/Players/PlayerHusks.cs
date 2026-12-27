using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>The wrecks of ARCs the map places, as one player sees and uses them while the client has their level.</summary>
/// <param name="channels">The channels of the wrecks; none in a raid without any.</param>
internal sealed class PlayerHusks(ChannelRange channels) : PlayerWrecks
{
    private PlacedDeviceChannels<HuskView> _husks = new(channels);

    /// <inheritdoc />
    public override int Ready => _husks.Ready;

    /// <inheritdoc />
    public override bool ChannelFailed(IPlayerChannelsContext player, int channel) => _husks.Failed(channel);

    /// <inheritdoc />
    protected override HuskStates? States(RaidWorld raid) => raid.Husks;

    /// <inheritdoc />
    protected override IWreckNames? Names(RaidWorld raid) => raid.HuskCatalog;

    /// <inheritdoc />
    protected override bool Has(IPlayerChannelsContext player, int husk) => _husks.Has(husk);

    /// <inheritdoc />
    protected override void Show(IPlayerChannelsContext player, ReliableSender sender, int husk, HuskView view)
    {
        if (player.Raid.HuskCatalog is { } catalog)
        {
            _husks.Service(sender, catalog, husk, view, player.Raid.Husks!.Present(husk) && player.LevelVisible(catalog.Cell(husk)));
        }
    }

    /// <inheritdoc />
    protected override void CopyChannels() => _husks = _husks.Copy();

    /// <inheritdoc />
    protected override void OnOpened(IPlayerChannelsContext player, int husk, int container, double world)
    {
        if (player.Raid.Husks is { } husks && husks.Model(husk).Class is { } modelClass
            && (IsBlueprint(modelClass, HuskClasses.Rocketeer) || IsBlueprint(modelClass, HuskClasses.Wasp)))
        {
            ShockForHuskGraveyard(player, husks.Design(husk).Searches[container].Location, world);
        }
    }
}
