using Ares.Common.Game.Inventory;
using Ares.Host.Services;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Host.Tests;

/// <summary>Real-data tier: trader offers of weapons, shields, augments and higher qualities, and what the bought items do.</summary>
public sealed class HeldEquipmentOfferTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public void A_bought_weapon_lands_in_the_stash_with_its_empty_mod_slots()
    {
        InventoryStore store = Create();
        OfferDescription offer = OfferGiving(item => item.Category == ItemCategory.Rifle && item.AssetId != TestCatalog.Data.Names.FerroI.AssetId
            && TestCatalog.Definitions.ByAsset[item.AssetId].SlotConfig is StructuralItemSlots);
        long reward = Reward(offer);

        InventoryItem bought = Buy(store, offer);

        Assert.Equal(reward, bought.GameAssetId);
        IReadOnlyList<long> modSlots = Assert.IsType<StructuralItemSlots>(TestCatalog.Definitions.ByAsset[reward].SlotConfig).SlotAssetIds;
        Assert.Equal(modSlots, bought.Slots.Select(id => store.Snapshot.Items.Single(item => item.InstanceId == id).GameAssetId));
        Assert.All(bought.Slots, id => Assert.Empty(store.Snapshot.Items.Single(item => item.InstanceId == id).Slots));
        Assert.Contains(store.Inventory.Stash.Items, item => item.InstanceId == bought.InstanceId && item.Type == Type(reward));
    }

    [Fact]
    public void A_bought_higher_quality_ferro_keeps_its_quality_asset_id_after_a_restart()
    {
        InventoryStore store = Create();
        ItemDefinition ferro = TestCatalog.Data.Names.FerroI;
        OfferDescription offer = TestCatalog.Content.TraderOffers.Single(candidate => Reward(candidate) != ferro.AssetId && ferro.QualityAssetIds.Contains(Reward(candidate)));
        long reward = Reward(offer);
        Assert.Empty(offer.RewardPackage.RewardedItems.Single().Slots);

        InventoryItem bought = Buy(store, offer);

        InventoryStore restarted = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        InventoryItem reloaded = restarted.Snapshot.Items.Single(item => item.InstanceId == bought.InstanceId);
        Assert.Equal((reward, reward), (bought.GameAssetId, reloaded.GameAssetId));
        Assert.Equal(reward, ferro.QualityAssetIds[checked((int)TestCatalog.Definitions.ByAsset[reward].QualityLevel)]);
        Assert.NotEqual(0, TestCatalog.Definitions.ByAsset[reward].QualityLevel);
        Assert.Equal(ferro.AssetId, TestCatalog.Definitions.ByAsset[reward].BaseGameAssetId);
        Assert.Equal(((StructuralItemSlots)TestCatalog.Definitions.ByAsset[ferro.AssetId].SlotConfig!).SlotAssetIds.Count, reloaded.Slots.Count);
    }

    [Theory]
    [InlineData(ItemTechnicalNames.CombatMk1, true)]
    [InlineData(ItemTechnicalNames.TacticalMk1, true)]
    [InlineData(ItemTechnicalNames.LootingMk1, false)]
    public void A_bought_medium_shield_equips_only_in_a_frame_with_a_medium_shield_slot(string augmentType, bool equips)
    {
        InventoryStore store = Create();
        OfferDescription offer = OfferGiving(item => item.Category == ItemCategory.Armor && item.AssetId != TestCatalog.Data.Names.LightShield.AssetId
            && FramesTaking(item.AssetId) > 0);
        InventoryItem bought = Buy(store, offer);
        Assert.Equal(400, store.Commit(Move(bought.InstanceId, Slot(store, TestCatalog.Branches.Shield), "standard"), DateTimeOffset.UnixEpoch).StatusCode);
        store.AddItem(augmentType, DateTimeOffset.UnixEpoch);
        OwnedItem augment = store.Inventory.Stash.Items.Single(item => item.Type == augmentType);
        Assert.Equal(200, store.Commit(Move(augment.InstanceId, AugmentSlot(store), "augment"), DateTimeOffset.UnixEpoch).StatusCode);

        ServiceReply reply = store.Commit(Move(bought.InstanceId, Slot(store, TestCatalog.Branches.Shield), "shield"), DateTimeOffset.UnixEpoch);

        Assert.Equal(equips ? 200 : 400, reply.StatusCode);
        Assert.Equal(equips ? bought.InstanceId : null, store.Inventory.Loadout.Shield?.InstanceId);
    }

    [Fact]
    public void A_bought_shield_the_standard_frame_does_not_take_stays_in_the_stash()
    {
        InventoryStore store = Create();
        OfferDescription offer = OfferGiving(item => item.Category == ItemCategory.Armor && !StandardFrameTakes(item.AssetId));

        InventoryItem bought = Buy(store, offer);

        Assert.Contains(store.Inventory.Stash.Items, item => item.InstanceId == bought.InstanceId);
        Assert.Equal(400, store.Commit(Move(bought.InstanceId, Slot(store, TestCatalog.Branches.Shield), "shield"), DateTimeOffset.UnixEpoch).StatusCode);
    }

    /// <summary>
    /// Every augment the game ships selects a loadout frame, so a bought one equips; it is also a plain item that a
    /// carried container holds while it is not equipped.
    /// </summary>
    [Fact]
    public void A_bought_augment_equips_into_its_own_frame_and_is_held_while_it_is_not_equipped()
    {
        InventoryStore store = Create();
        OfferDescription offer = OfferGiving(item => item.Category == ItemCategory.Augment);
        InventoryItem bought = Buy(store, offer);
        Assert.True(TestCatalog.Definitions.SupportsAugment(Reward(offer)));
        Assert.IsType<NoItemSlots>(TestCatalog.Definitions.ByAsset[Reward(offer)].SlotConfig);
        Assert.Equal(200, store.Commit(Move(bought.InstanceId, BackpackSlot(store), "carry"), DateTimeOffset.UnixEpoch).StatusCode);
        Assert.Equal(bought.InstanceId, Assert.Single(store.Inventory.Loadout.Backpack.Items).InstanceId);

        ServiceReply reply = store.Commit(Move(bought.InstanceId, AugmentSlot(store), "augment"), DateTimeOffset.UnixEpoch);

        Assert.Equal(200, reply.StatusCode);
        Assert.Equal(bought.InstanceId, store.Inventory.Loadout.Augment!.InstanceId);
        Assert.Empty(store.Inventory.Loadout.Backpack.Items);
    }

    [Fact]
    public void A_bought_zipline_is_held_in_the_stash()
    {
        InventoryStore store = Create();
        OfferDescription offer = OfferGiving(item => item.AssetId == TestCatalog.Data.Names.Zipline.AssetId);

        InventoryItem bought = Buy(store, offer);

        Assert.Equal((TestCatalog.Data.Names.Zipline.AssetId, offer.RewardPackage.RewardedItems.Single().Amount), (bought.GameAssetId, bought.Amount));
    }

    [Fact]
    public void A_swap_offer_paid_with_an_augment_needs_one_owned()
    {
        InventoryStore store = Create();
        OfferDescription offer = TestCatalog.Content.TraderOffers.First(candidate => Assert.IsType<ItemAmountsOfferCost>(candidate.Cost).ItemAmounts
            .Any(price => TestCatalog.Data.Items.ByAssetId.TryGetValue(price.GameAssetId, out ItemDefinition? item) && item.Category == ItemCategory.Augment));
        ItemAssetAmount price = Assert.Single(Assert.IsType<ItemAmountsOfferCost>(offer.Cost).ItemAmounts);
        PlayerInventory before = store.Inventory;

        ServiceReply refused = store.Commit(BuyRequest(offer), DateTimeOffset.UnixEpoch);

        Assert.Equal((400, "offer_cost_not_met"), (refused.StatusCode, Assert.IsType<ErrorResponse>(refused.Body).Error));
        Assert.Equal(before.Revision, store.Inventory.Revision);
        store.AddItem(Type(price.GameAssetId), DateTimeOffset.UnixEpoch, price.Amount);
        ServiceReply bought = store.Commit(BuyRequest(offer), DateTimeOffset.UnixEpoch);
        Assert.Equal(200, bought.StatusCode);
        Assert.DoesNotContain(store.Inventory.Stash.Items, item => item.Type == Type(price.GameAssetId));
        Assert.Contains(store.Inventory.Stash.Items, item => item.Type == Type(Reward(offer)));
    }

    public void Dispose() => _database.Dispose();

    // The first offer whose single reward is a catalogue item matching the condition.
    private static OfferDescription OfferGiving(Func<ItemDefinition, bool> matches) => TestCatalog.Content.TraderOffers.First(offer =>
        TestCatalog.Data.Items.ByAssetId.TryGetValue(Reward(offer), out ItemDefinition? item) && item.AssetId == Reward(offer) && matches(item));

    // How many augment frames' shield slots accept the shield.
    private static int FramesTaking(long shield) => TestCatalog.AugmentFrames.Values.Count(frame =>
        TestCatalog.Definitions.ByAsset[TestCatalog.Definitions.Container(frame, TestCatalog.Branches.Shield).SlotAssetId].SlotConfig is SingleItemSlot allowed
        && allowed.AllowedSlotAssetIds.Contains(shield));

    // Whether the standard (unaugmented) frame's shield slot accepts the shield.
    private static bool StandardFrameTakes(long shield) =>
        TestCatalog.Definitions.ByAsset[TestCatalog.Definitions.Container(TestCatalog.StandardFrame, TestCatalog.Branches.Shield).SlotAssetId].SlotConfig is SingleItemSlot allowed
        && allowed.AllowedSlotAssetIds.Contains(shield);

    private static long Reward(OfferDescription offer) => offer.RewardPackage.RewardedItems.Single().GameAssetId;

    private static string Type(long assetId) => TestCatalog.Definitions.AssetIds.Single(pair => pair.Value == assetId).Key;

    private static InventoryOperationsRequest BuyRequest(OfferDescription offer) => new([new AcceptOffer(offer.OfferId, 1, [], [])], "");

    // Adds the offer's price, buys it once and returns the created reward item.
    private static InventoryItem Buy(InventoryStore store, OfferDescription offer)
    {
        foreach (ItemAssetAmount price in Assert.IsType<ItemAmountsOfferCost>(offer.Cost).ItemAmounts)
        {
            store.AddItem(Type(price.GameAssetId), DateTimeOffset.UnixEpoch, price.Amount);
        }

        ServiceReply reply = store.Commit(BuyRequest(offer), DateTimeOffset.UnixEpoch);
        Assert.Equal(200, reply.StatusCode);
        return Assert.Single(Assert.IsType<InventoryOperationsResponse>(reply.Body).Changeset.Items.Created, item => item.GameAssetId == Reward(offer));
    }

    private static string Slot(InventoryStore store, long branchAsset)
    {
        InventorySnapshot snapshot = store.Snapshot;
        string frameId = snapshot.Items.Single(item => item.GameAssetId == TestCatalog.FrameSlot).Slots[0];
        InventoryItem frame = snapshot.Items.Single(item => item.InstanceId == frameId);
        InventoryItem branch = snapshot.Items.Single(item => frame.Slots.Contains(item.InstanceId) && TestCatalog.Definitions.StandardBranch(item.GameAssetId) == branchAsset);
        return snapshot.Items.Single(item => item.InstanceId == branch.Slots[0]).Slots[0];
    }

    private static string BackpackSlot(InventoryStore store) => Slot(store, TestCatalog.Branches.Backpack);

    private static string AugmentSlot(InventoryStore store) => store.Snapshot.Items.Single(item => item.GameAssetId == TestCatalog.AugmentContentSlot).InstanceId;

    private static InventoryOperationsRequest Move(string item, string target, string id) => new([new SetItemParents(item, [target])], id);

    private InventoryStore Create()
    {
        InventoryStore store = new(_database.Store, TestDatabase.UserId, TestCatalog.Real);
        store.InitializeLayout(DateTimeOffset.UnixEpoch);
        return store;
    }
}
