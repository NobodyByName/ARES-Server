using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.Tests.World;

public sealed class HealthRegenerationTests
{
    private const double MaxHealth = 100;

    private static PlayerVitals CreateVitals(double maxHealth = MaxHealth)
    {
        string contentDir = Path.Combine(Path.GetTempPath(), "ares-health-regen-" + Guid.NewGuid().ToString("N"));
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
                    ItemClass = "/Game/Synthetic/BP_LightShield.BP_LightShield_C",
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

            string Branch(long branchAssetId, string path)
            {
                SingleItemSlot branchSlot = (SingleItemSlot)items.Definitions.ByAsset[branchAssetId].SlotConfig!;
                ItemSlotArray arraySlot = (ItemSlotArray)items.Definitions.ByAsset[branchSlot.DefaultSlotAssetId].SlotConfig!;
                string containerPath = path + "/container";
                List<string> slotIds = [];
                for (int i = 0; i < arraySlot.NumberOfSlots; i++)
                {
                    slotIds.Add(Node(arraySlot.SlotAssetId, $"{containerPath}/{i}", []));
                }

                return Node(branchAssetId, path, [Node(branchSlot.DefaultSlotAssetId, containerPath, slotIds)]);
            }

            StructuralItemSlots frameSlots = (StructuralItemSlots)items.Definitions.ByAsset[content.Loadout.StandardFrameAssetId].SlotConfig!;
            string framePath = Node(
                content.Loadout.StandardFrameAssetId,
                "carried/container",
                [.. frameSlots.SlotAssetIds.Select(branchId => Branch(branchId, $"carried/container/{branchId}"))]);
            _ = Node(content.Loadout.FrameSlotAssetId, "carried", [framePath]);

            RaidInventory inventory = new(items, new PlayerLoadout(1, 1, treeItems));
            return new PlayerVitals(new PlayerBaseVitals(maxHealth, 100), new PlayerDamageRules(true, 0, 1, 0.2, 0.4), inventory);
        }
        finally
        {
            if (Directory.Exists(contentDir))
            {
                Directory.Delete(contentDir, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Non_positive_health_per_period_throws(double healthPerPeriod)
    {
        PlayerVitals vitals = CreateVitals();
        Assert.Throws<ArgumentOutOfRangeException>(() => new HealthRegeneration(vitals, healthPerPeriod: healthPerPeriod));
    }

    [Fact]
    public void Regeneration_stops_at_max_health_when_ceiling_exceeds_max_health()
    {
        PlayerVitals vitals = CreateVitals(maxHealth: 80);
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, 10, ArmorZone.Body));
        HealthRegeneration regen = new(vitals, healthPerPeriod: 5, periodSeconds: 1, ceiling: 120);

        regen.Advance(100);
        Assert.Equal(75, vitals.Health);
        Assert.True(regen.IsRunning);

        regen.Advance(101);
        Assert.Equal(80, vitals.Health);
        Assert.False(regen.IsRunning);
    }

    [Fact]
    public void Regeneration_stops_at_ceiling_below_max_health()
    {
        PlayerVitals vitals = CreateVitals(maxHealth: 100);
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, 80, ArmorZone.Body));
        HealthRegeneration regen = new(vitals, healthPerPeriod: 10, periodSeconds: 1, ceiling: 35);

        regen.Advance(100);
        Assert.Equal(30, vitals.Health);
        Assert.True(regen.IsRunning);

        regen.Advance(101);
        Assert.Equal(40, vitals.Health);
        Assert.False(regen.IsRunning);
    }
}
