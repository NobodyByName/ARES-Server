using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;

namespace Ares.Host.Tests;

/// <summary>The direct offer calls of the workshop screens.</summary>
public sealed class WorkshopRouteTests : IAsyncLifetime
{
    private readonly HostHarness _host = HostHarness.Synthetic();

    public ValueTask InitializeAsync() => _host.InitializeAsync();

    public ValueTask DisposeAsync() => _host.DisposeAsync();

    [Fact]
    public async Task The_offer_call_buys_the_offer_and_a_refusal_is_logged()
    {
        Inventory.AddItem(ItemTechnicalNames.Coins, DateTimeOffset.UnixEpoch, 25);

        JsonElement reply = await Post(ProgressionPaths.AcceptOffer, new { offerId = SyntheticHost.OfferId, itemsToConsume = Array.Empty<object>(), amount = 2 }, HttpStatusCode.OK);
        await Post(ProgressionPaths.AcceptOffer, new { offerId = SyntheticHost.OfferId, itemsToConsume = Array.Empty<object>(), amount = 2 }, HttpStatusCode.BadRequest);

        Assert.Equal(1, reply.GetProperty("changeset").GetProperty("items").GetProperty("created").GetArrayLength());
        Assert.Equal(5, Assert.Single(Inventory.Inventory.Wallet).Quantity);
        Assert.Contains("\"refused_offer\"", _host.Log, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_station_call_builds_the_station_in_the_named_slot()
    {
        Inventory.AddItem(ItemTechnicalNames.Coins, DateTimeOffset.UnixEpoch, 10);
        string slot = Inventory.Snapshot.Items.Single(item => item.GameAssetId == _host.Catalog.Workshop.RoomAssetId).Slots[1];

        JsonElement reply = await Post(ProgressionPaths.AcceptBuildOffer,
            new { offerId = SyntheticHost.StationOfferId, itemsToConsume = Array.Empty<object>(), slotInstanceId = slot }, HttpStatusCode.OK);

        string built = reply.GetProperty("builtItem").GetString()!;
        Assert.Equal(SyntheticHost.OfferedStation, Inventory.Snapshot.Items.Single(item => item.InstanceId == built).GameAssetId);
        Assert.Equal([built], Inventory.Snapshot.Items.Single(item => item.InstanceId == slot).Slots);
    }

    private InventoryStore Inventory => _host.Players.Find(TestDatabase.UserId)!.Inventory;

    private async Task<JsonElement> Post(string path, object body, HttpStatusCode expected)
    {
        using HttpResponseMessage response = await _host.Client.PostAsJsonAsync(path, body, TestContext.Current.CancellationToken);
        Assert.Equal(expected, response.StatusCode);
        return await HostHarness.Json(response);
    }
}
