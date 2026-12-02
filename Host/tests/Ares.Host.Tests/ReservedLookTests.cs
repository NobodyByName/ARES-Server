using System.Net;
using Ares.Common.Control;
using Ares.Common.Game.Identity;
using Ares.Common.GameData;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>A raid reservation freezes the loadout, not the look: a look changed while queued reaches the reserved raid.</summary>
public sealed class ReservedLookTests : IAsyncLifetime
{
    private const string Hair = "DA_OI_Hair_AfroFade_Color";

    private readonly HostHarness _host = new();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task An_equip_while_reserved_reaches_the_raid_and_a_loadout_change_is_still_refused()
    {
        (string bearer, InventoryStore store, string ticket, InventoryOperationsRequest swap) = await _host.ReserveLootingAugment();
        PlayerAppearance allocated = Assert.Single(_host.Raid.LastRequest!.Appearances!);
        string saved = _host.Database.InventoryJson;

        Assert.Equal(HttpStatusCode.Conflict, (await _host.Post("/v1/pioneer/v1/batch-operation", swap, bearer)).StatusCode);
        Assert.Equal(saved, _host.Database.InventoryJson);
        Assert.Equal(HttpStatusCode.OK, (await Equip(store, bearer, Hair + "_Red")).StatusCode);

        AllocationAppearanceRequest update = Assert.Single(_host.Raid.AppearanceUpdates);
        Assert.Equal(ticket, update.TicketId);
        Assert.Equal(store.Appearance(), update.Appearance);
        Assert.NotEqual(allocated, update.Appearance);
        Assert.Contains(NetIndex(Hair + "_Red"), update.Appearance.SkinIndices);
        Assert.Contains("\"raid_appearance\":\"updated\"", _host.Log, StringComparison.Ordinal);
        Assert.Equal(ticket, store.ReservedTicketId);

        // Equipping what is already equipped leaves the look as it is: nothing more is sent.
        Assert.Equal(HttpStatusCode.OK, (await Equip(store, bearer, Hair + "_Red")).StatusCode);
        Assert.Single(_host.Raid.AppearanceUpdates);
    }

    [Fact]
    public async Task A_failed_push_is_logged_and_the_equip_still_succeeds()
    {
        (string bearer, InventoryStore store, string ticket, _) = await _host.ReserveLootingAugment();
        _host.Raid.AppearanceUnavailable = true;

        Assert.Equal(HttpStatusCode.OK, (await Equip(store, bearer, Hair + "_Red")).StatusCode);

        Assert.Empty(_host.Raid.AppearanceUpdates);
        Assert.Contains("\"raid_appearance\":\"update_failed\"", _host.Log, StringComparison.Ordinal);
        Assert.Contains(NetIndex(Hair + "_Red"), store.Appearance().SkinIndices);
        Assert.Equal(ticket, store.ReservedTicketId);
    }

    [Fact]
    public async Task A_grant_while_reserved_is_taken_and_sends_nothing_while_the_look_stays()
    {
        (string bearer, InventoryStore store, string ticket, _) = await _host.ReserveLootingAugment();
        PlayerAppearance look = store.Appearance();

        Assert.True(store.GrantCosmetics(CosmeticSet.All).Granted > 0);
        await Synchronize(bearer);

        Assert.Equal(look, store.Appearance());
        Assert.Empty(_host.Raid.AppearanceUpdates);
        Assert.Equal(ticket, store.ReservedTicketId);
        Assert.Equal(TestCatalog.Real.CosmeticNames.Count, store.Inventory.Cosmetics!.Owned.Count);
    }

    [Fact]
    public async Task A_reservation_retry_after_a_look_change_carries_that_look()
    {
        string bearer = await _host.SignIn();
        InventoryStore store = _host.HostInventory();
        await _host.Post("/v1/shared/social/party/v2/create", new { });
        string ticket = await _host.StartMatch(bearer);
        _host.Raid.Ready = false;
        Assert.Equal(HttpStatusCode.OK, (await _host.Post("/v1/shared/match/status", new { ticketId = ticket }, bearer)).StatusCode);
        PlayerAppearance first = Assert.Single(_host.Raid.LastRequest!.Appearances!);

        Assert.Equal(HttpStatusCode.OK, (await Equip(store, bearer, Hair + "_Red")).StatusCode);
        _host.Raid.Ready = true;
        Assert.Equal(HttpStatusCode.OK, (await _host.Post("/v1/shared/match/status", new { ticketId = ticket }, bearer)).StatusCode);

        PlayerAppearance retried = Assert.Single(_host.Raid.LastRequest!.Appearances!);
        Assert.NotEqual(first, retried);
        Assert.Equal(store.Appearance(), retried);
        Assert.Equal(ticket, store.ReservedTicketId);
        Assert.Empty(_host.Raid.AppearanceUpdates);
    }

    private static ushort NetIndex(string name)
    {
        CosmeticCatalog cosmetics = TestCatalog.Data.Cosmetics;
        return cosmetics.NetIndex(cosmetics.ByName[name].AssetId)!.Value;
    }

    private static string Id(InventoryStore store, string name) =>
        store.Snapshot.Items.Single(item => item.GameAssetId == TestCatalog.Data.Cosmetics.ByName[name].AssetId).InstanceId;

    private Task<HttpResponseMessage> Equip(InventoryStore store, string bearer, string item) =>
        _host.Post("/v1/pioneer/v1/batch-operation",
            new { operations = new[] { new { discriminator = "setParents", itemInstanceId = Id(store, item), parentInstanceIds = new[] { Id(store, Hair) } } } }, bearer);

    // A menu save answers once the looks saved before it have reached the raid; an empty one changes nothing.
    private async Task Synchronize(string bearer) =>
        await _host.Post("/v1/pioneer/v1/batch-operation", new { operations = Array.Empty<object>() }, bearer);
}
