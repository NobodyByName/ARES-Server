using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

public sealed class WearShieldTests
{
    private const string ShieldClass = "/Game/Synthetic/BP_LightShield.BP_LightShield_C";

    private static RaidInventory CreateInventory(double durability = 100, double maxDurability = 100, double wearRate = 1.0)
    {
        string contentDir = Path.Combine(Path.GetTempPath(), "ares-wear-shield-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(contentDir);
            File.WriteAllText(Path.Combine(contentDir, "item-quality-levels.json"), "{}");
            AresContent content = AresContent.Load(contentDir);
            SyntheticGameData builder = new SyntheticGameData()
                .AddItem("DA_Item_Currency_ResearchPoints", item => item with { Category = ItemCategory.Currency })
                .AddItem("DA_Item_Currency_Hard", item => item with { Category = ItemCategory.Currency })
                .AddItem(GameNames.Items.LightShield, item => item with
                {
                    AssetId = 1505999062,
                    ItemClass = ShieldClass,
                    Category = ItemCategory.Armor,
                });
            foreach (string name in ItemTechnicalNames.All)
            {
                if (!string.Equals(name, GameNames.Items.LightShield, StringComparison.Ordinal))
                {
                    builder.AddItem(name);
                }
            }

            GameDataSet data = builder.Build();
            RaidItems items = new(data, content);
            ItemDescription shieldDef = items.Definitions.ByAsset[data.Items.ByTechnicalName[GameNames.Items.LightShield].AssetId];
            string shieldInstanceId = Guid.NewGuid().ToString("D");
            InventoryItem shieldItem = new(
                InstanceId: shieldInstanceId,
                GameAssetId: shieldDef.GameAssetId,
                Amount: 1,
                Slots: [],
                Durability: durability,
                MaxDurability: maxDurability,
                LockedInRound: "",
                ETag: "1",
                UpdatedAt: 0);
            List<InventoryItem> treeItems = [];
            string Node(long assetId, string path, IReadOnlyList<string> children)
            {
                treeItems.Add(new InventoryItem(
                    InstanceId: path,
                    GameAssetId: assetId,
                    Amount: 1,
                    Slots: [.. children],
                    Durability: 1,
                    MaxDurability: 1,
                    LockedInRound: "",
                    ETag: "1",
                    UpdatedAt: 0));
                return path;
            }

            string Branch(long branchAssetId, string path, InventoryItem? firstItem = null)
            {
                SingleItemSlot branchSlot = (SingleItemSlot)items.Definitions.ByAsset[branchAssetId].SlotConfig!;
                ItemSlotArray arraySlot = (ItemSlotArray)items.Definitions.ByAsset[branchSlot.DefaultSlotAssetId].SlotConfig!;
                string containerPath = path + "/container";
                List<string> slotIds = [];
                for (int i = 0; i < arraySlot.NumberOfSlots; i++)
                {
                    IReadOnlyList<string> slotChildren = i == 0 && firstItem is not null ? [firstItem.InstanceId] : [];
                    if (i == 0 && firstItem is not null)
                    {
                        treeItems.Add(firstItem);
                    }

                    slotIds.Add(Node(arraySlot.SlotAssetId, $"{containerPath}/{i}", slotChildren));
                }

                return Node(branchAssetId, path, [Node(branchSlot.DefaultSlotAssetId, containerPath, slotIds)]);
            }

            StructuralItemSlots frameSlots = (StructuralItemSlots)items.Definitions.ByAsset[content.Loadout.StandardFrameAssetId].SlotConfig!;
            string framePath = Node(
                content.Loadout.StandardFrameAssetId,
                "carried/container",
                [.. frameSlots.SlotAssetIds.Select(branchId =>
                    Branch(branchId, $"carried/container/{branchId}", branchId == content.Loadout.Branches.Shield ? shieldItem : null))]);
            _ = Node(content.Loadout.FrameSlotAssetId, "carried", [framePath]);

            PlayerLoadout loadout = new(1, 1, treeItems);
            return new RaidInventory(items, loadout, wearRate: wearRate);
        }
        finally
        {
            if (Directory.Exists(contentDir))
            {
                Directory.Delete(contentDir, recursive: true);
            }
        }
    }

    [Fact]
    public void Sub_ulp_wear_returns_false_without_bumping_version()
    {
        RaidInventory inventory = CreateInventory();
        uint before = inventory.Version;

        Assert.False(inventory.WearShield(1e-20));
        Assert.Equal(1.0, inventory.Shield!.Durability);
        Assert.Equal(before, inventory.Version);
    }

    [Fact]
    public void Zero_wear_and_zero_wear_rate_return_false_without_bumping_version()
    {
        RaidInventory inventory = CreateInventory();
        uint before = inventory.Version;
        Assert.False(inventory.WearShield(0));
        Assert.Equal(before, inventory.Version);

        RaidInventory noWear = CreateInventory(wearRate: 0);
        uint noWearBefore = noWear.Version;
        Assert.False(noWear.WearShield(0.25));
        Assert.Equal(1.0, noWear.Shield!.Durability);
        Assert.Equal(noWearBefore, noWear.Version);
    }

    [Fact]
    public void Positive_wear_changes_durability_until_broken_then_returns_false()
    {
        RaidInventory inventory = CreateInventory();
        uint before = inventory.Version;

        Assert.True(inventory.WearShield(0.25));
        Assert.Equal(0.75, inventory.Shield!.Durability, precision: 9);
        Assert.Equal(before + 1, inventory.Version);

        Assert.True(inventory.WearShield(1.0));
        Assert.Equal(0.0, inventory.Shield!.Durability);
        Assert.Equal(0.0, inventory.ShieldHealth);
        Assert.Equal(before + 2, inventory.Version);

        Assert.False(inventory.WearShield(0.5));
        Assert.Equal(before + 2, inventory.Version);
    }
}
