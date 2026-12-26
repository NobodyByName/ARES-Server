using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Host.Tests;

/// <summary>Raider Tokens (<c>DA_Item_Currency_Hard</c>) wallet registration, persistence, projection, and store reconcile route.</summary>
public sealed class RaiderTokensTests : IDisposable
{
    private const string RaiderTokens = "DA_Item_Currency_Hard";
    private const long RaiderTokensAssetId = 941631263;
    private const int RaiderTokensMaxAmount = 2_000_000_000;

    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public void Shipped_workshop_content_registers_raider_tokens()
    {
        IReadOnlyList<string> currencies = ShippedContent.Value.Workshop.Currencies;

        Assert.Contains("DA_Item_Currency_ResearchPoints", currencies);
        Assert.Contains(RaiderTokens, currencies);
    }

    [Fact]
    public void Raider_tokens_wallet_lifecycle_works_on_synthetic_game_data()
    {
        GameDataSet data = BuildSyntheticData();
        string folder = Path.Combine(Path.GetTempPath(), "ares-raider-tokens-" + Guid.NewGuid().ToString("N"));
        try
        {
            _ = SyntheticHost.Content(folder);
            string workshopPath = Path.Combine(folder, AresContent.WorkshopFile);
            JsonObject workshop = JsonNode.Parse(File.ReadAllText(workshopPath))!.AsObject();
            workshop["currencies"] = new JsonArray(RaiderTokens);
            File.WriteAllText(workshopPath, workshop.ToJsonString());
            AresContent content = AresContent.Load(folder);

            InventoryCatalog catalog = new(data, content, StashUpgradePrices.Of(content.Stash));
            AssertRegistration(catalog);
            AssertWalletLifecycle(catalog);
            AssertStashRejected(catalog);
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }

    [Fact]
    public async Task Store_reconcile_route_returns_an_empty_changeset_and_product_list()
    {
        await using HostHarness host = HostHarness.Synthetic();
        await host.InitializeAsync();
        using HttpResponseMessage response = await host.Client.PostAsJsonAsync(ProgressionPaths.ReconcileStore, new { },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement root = await HostHarness.Json(response);
        Assert.Equal(0, root.GetProperty("changeset").GetProperty("items").GetProperty("created").GetArrayLength());
        Assert.Equal(0, root.GetProperty("productIds").GetArrayLength());
    }

    [RealDataFact]
    public void Raider_tokens_are_registered_in_the_wallet_catalog() => AssertRegistration(TestCatalog.Real);

    [RealDataFact]
    public void Raider_tokens_add_join_persist_and_project_in_the_wallet() => AssertWalletLifecycle(TestCatalog.Real);

    [RealDataFact]
    public void Raider_tokens_in_the_stash_are_rejected_by_projection() => AssertStashRejected(TestCatalog.Real);

    private void AssertRegistration(InventoryCatalog catalog)
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, catalog);

        Assert.True(catalog.IsCurrency(RaiderTokens));
        Assert.Equal(RaiderTokensAssetId, catalog.AssetId(RaiderTokens));
        Assert.Contains(RaiderTokens, catalog.ItemNames);
        Assert.False(catalog.Items.SupportsCarriedItem(RaiderTokensAssetId));
        Assert.True(catalog.Capacity(store.Inventory, InventoryArea.Wallet) >= 2);

        ItemDescription description = catalog.ByAsset[RaiderTokensAssetId];
        Assert.True(description.Stackable);
        Assert.Equal(RaiderTokensMaxAmount, description.MaxAmount);
    }

    private void AssertWalletLifecycle(InventoryCatalog catalog)
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, catalog);

        store.AddItem(RaiderTokens, DateTimeOffset.UnixEpoch, 250);
        store.AddItem(RaiderTokens, DateTimeOffset.UnixEpoch, 750);

        OwnedItem wallet = Assert.Single(store.Inventory.Wallet, item => item.Type == RaiderTokens);
        Assert.Equal(1000, wallet.Quantity);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.Type == RaiderTokens);

        InventoryStore reloaded = new(_database.Store, TestDatabase.UserId, catalog);
        OwnedItem persisted = Assert.Single(reloaded.Inventory.Wallet, item => item.Type == RaiderTokens);
        Assert.Equal(wallet.InstanceId, persisted.InstanceId);
        Assert.Equal(1000, persisted.Quantity);

        InventoryItem projected = Assert.Single(reloaded.Snapshot.Items, item => item.GameAssetId == RaiderTokensAssetId);
        Assert.Equal(wallet.InstanceId, projected.InstanceId);
        Assert.Equal(1000, projected.Amount);

        long remaining = catalog.ByAsset[RaiderTokensAssetId].MaxAmount - persisted.Quantity;
        Assert.Throws<InvalidDataException>(() => reloaded.AddItem(RaiderTokens, DateTimeOffset.UnixEpoch, remaining + 1));
    }

    private void AssertStashRejected(InventoryCatalog catalog)
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, catalog);
        OwnedItem misplaced = new("raider-tokens-in-stash", RaiderTokens, 50, OwnedItem.FullDurability, OwnedItem.FullDurability,
            "ares-test", 0)
        {
            Slot = 0,
        };
        PlayerInventory invalid = store.Inventory with
        {
            Stash = store.Inventory.Stash with { Items = [.. store.Inventory.Stash.Items, misplaced] },
        };

        Assert.Throws<InvalidDataException>(() => store.Import(invalid, store.Inventory.Revision));
    }

    private static GameDataSet BuildSyntheticData()
    {
        SyntheticGameData builder = new();
        foreach (ItemDefinition existing in SyntheticHost.Data.Items.All)
        {
            ItemDefinition copy = existing;
            _ = builder.AddItem(copy.TechnicalName, _ => copy);
        }

        _ = builder.AddItem(RaiderTokens, item => item with
        {
            AssetId = RaiderTokensAssetId,
            BaseAssetId = RaiderTokensAssetId,
            Category = ItemCategory.Currency,
            MaxStack = RaiderTokensMaxAmount,
            Unique = true,
        });
        return builder.With(content => content with
        {
            LoadoutFrames = [.. SyntheticHost.Data.Items.LoadoutFrames],
            MenuAugments = [.. SyntheticHost.Data.Menu.Augments.Items],
        }).Build();
    }
}
