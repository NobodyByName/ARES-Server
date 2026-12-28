using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class DeployablesFinalBatchCatalogTests
{
    [Fact]
    public void All_ContainsAllEightFinalDeployables()
    {
        IReadOnlyList<DeployableFinalBatchEntry> all = DeployablesFinalBatchCatalog.All;

        Assert.Equal(8, all.Count);
        Assert.Equal(8, all.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(all, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/Deployables/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Equal(3, entry.MaxStackCount);
            Assert.NotEmpty(entry.Tags);
            Assert.NotEmpty(entry.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void Mines_MatchExtractedStatsAndTags()
    {
        DeployableFinalBatchEntry explosive = DeployablesFinalBatchCatalog.JumpMineExplosive;
        Assert.Equal(7, explosive.ItemCategory);
        Assert.Null(explosive.Purpose);
        Assert.Null(explosive.CanDrop);
        Assert.Equal(0.4, explosive.Weight);
        Assert.True(explosive.ConsumedOnUse);
        Assert.Equal(0.25, explosive.EquipTime);
        Assert.Null(explosive.UnequipTime);
        Assert.Equal(0.25, explosive.ReEquipTimeFromItem);
        Assert.Equal(["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], explosive.StaticLootAvoidGroups);
        Assert.Equal(["Quest.Groups.Items.Deployable.AllTrapsAndMines"], explosive.QuestTags);
        Assert.Equal(["UI.HUD.SimpleItemWithContextAndCount"], explosive.DisplayTags);

        DeployableFinalBatchEntry impulse = DeployablesFinalBatchCatalog.JumpMineImpulse;
        Assert.Equal(4, impulse.Purpose);
        Assert.Equal(0.25, impulse.Weight);
        Assert.Null(impulse.StaticLootAvoidGroups);
        Assert.Contains("Online.Release.1.2", impulse.Tags);

        DeployableFinalBatchEntry staminaDot = DeployablesFinalBatchCatalog.JumpMineStaminaDoT;
        Assert.Equal(4, staminaDot.Purpose);
        Assert.Equal(0.25, staminaDot.Weight);
        Assert.Null(staminaDot.StaticLootAvoidGroups);
        Assert.Equal(["Item.Drop.Type.Consumable.Deployable", "Item.Drop.Tier.Low"], staminaDot.DropTags);

        DeployableFinalBatchEntry jolt = DeployablesFinalBatchCatalog.JoltMine;
        Assert.Equal(1, jolt.Purpose);
        Assert.Equal(0.2, jolt.Weight);
        Assert.NotNull(jolt.ItemActorClass);
        Assert.Equal(["Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"], jolt.StaticLootAvoidGroups);
    }

    [Fact]
    public void SalvageAndTransmitter_PreserveExplicitNulls()
    {
        DeployableFinalBatchEntry meerkat = DeployablesFinalBatchCatalog.SalvageMeerkatPart;
        Assert.Equal(14, meerkat.ItemCategory);
        Assert.Equal(12, meerkat.Purpose);
        Assert.False(meerkat.CanDrop);
        Assert.Equal(0.6, meerkat.Weight);
        Assert.Null(meerkat.ItemActorClass);
        Assert.Null(meerkat.ConsumedOnUse);
        Assert.Null(meerkat.SecondaryUsableWhileConsumed);
        Assert.Null(meerkat.EquipTime);
        Assert.Null(meerkat.UnequipTime);
        Assert.Null(meerkat.ReEquipTimeFromItem);
        Assert.Null(meerkat.QuestTags);
        Assert.Null(meerkat.DisplayTags);

        DeployableFinalBatchEntry turret = DeployablesFinalBatchCatalog.SalvageMeerkatPartTurret;
        Assert.Equal(7, turret.ItemCategory);
        Assert.Null(turret.Purpose);
        Assert.Null(turret.CanDrop);
        Assert.Equal(1.0, turret.Weight);
        Assert.True(turret.ConsumedOnUse);
        Assert.True(turret.SecondaryUsableWhileConsumed);
        Assert.Equal(0.2, turret.EquipTime);
        Assert.Equal(0.2, turret.UnequipTime);
        Assert.Null(turret.ReEquipTimeFromItem);

        DeployableFinalBatchEntry pinger = DeployablesFinalBatchCatalog.SalvagePingerPart;
        Assert.Equal(12, pinger.Purpose);
        Assert.Null(pinger.CanDrop);
        Assert.Equal(1.0, pinger.Weight);
        Assert.True(pinger.ConsumedOnUse);
        Assert.Null(pinger.QuestTags);

        DeployableFinalBatchEntry transmitter = DeployablesFinalBatchCatalog.Transmitter;
        Assert.Equal(1, transmitter.Purpose);
        Assert.False(transmitter.CanDrop);
        Assert.Equal(2.0, transmitter.Weight);
        Assert.True(transmitter.ConsumedOnUse);
        Assert.Null(transmitter.DropTags);
        Assert.Null(transmitter.QuestTags);
        Assert.Contains("Inventory.ItemType.Misc.Transmitter", transmitter.InventoryItemTypeTags);
    }
}
