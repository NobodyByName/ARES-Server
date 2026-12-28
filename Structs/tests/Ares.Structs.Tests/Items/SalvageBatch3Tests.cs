using Ares.Structs.Game.Items;

namespace Ares.Structs.Tests.Items;

public sealed class SalvageBatch3Tests
{
    [Fact]
    public void All_ContainsTenExtractedItems()
    {
        Assert.Equal(10, SalvageBatch3Catalog.All.Count);
        foreach (SalvageBatch3ItemDefinition item in SalvageBatch3Catalog.All)
        {
            Assert.Equal(14, item.ItemCategory);
            Assert.Equal(12, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", item.PackagePath, StringComparison.Ordinal);
            Assert.NotEmpty(item.DialogueObjectTag);
            Assert.NotEmpty(item.Tags);
            Assert.NotEmpty(item.InventoryItemTypeTags);
        }
    }

    [Fact]
    public void TryGet_ReturnsExpectedDefinitions_AndNullWhenMissing()
    {
        Assert.False(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_DoesNotExist", out SalvageBatch3ItemDefinition? missing));
        Assert.Null(missing);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BlizzardKeyItem_Expired", out SalvageBatch3ItemDefinition? expiredKey));
        Assert.NotNull(expiredKey);
        Assert.Equal(0.5, expiredKey.Weight);
        Assert.Null(expiredKey.MaxStackCount);
        Assert.False(expiredKey.CanDrop);
        Assert.Null(expiredKey.DropTags);
        Assert.Null(expiredKey.StaticLootAvoidGroups);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BlueGateUtilityKey1", out SalvageBatch3ItemDefinition? key1));
        Assert.NotNull(key1);
        Assert.Null(key1.Weight);
        Assert.Null(key1.MaxStackCount);
        Assert.Null(key1.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.BlueGateConfiscationRoomKey", key1.DialogueObjectTag);
        Assert.Contains("Item.Drop.Rarity.04Epic", key1.DropTags!);
        Assert.Equal(3, key1.StaticLootAvoidGroups!.Count);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BrokenARCMechanism", out SalvageBatch3ItemDefinition? arcMechanism));
        Assert.NotNull(arcMechanism);
        Assert.Null(arcMechanism.Weight);
        Assert.Equal(5, arcMechanism.MaxStackCount);
        Assert.Null(arcMechanism.CanDrop);
        Assert.Null(arcMechanism.StaticLootAvoidGroups);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_Scanner_01", out SalvageBatch3ItemDefinition? scanner));
        Assert.NotNull(scanner);
        Assert.Equal(2, scanner.Weight);
        Assert.Equal(3, scanner.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item.CrackedBioscanner", scanner.DialogueObjectTag);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BronzeMaskFragment_01", out SalvageBatch3ItemDefinition? maskFragment));
        Assert.NotNull(maskFragment);
        Assert.Equal(0.5, maskFragment.Weight);
        Assert.Equal(3, maskFragment.MaxStackCount);
        Assert.Equal(["Inventory.ItemType.Misc.Trinket"], maskFragment.InventoryItemTypeTags);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BronzeStatuette_01", out SalvageBatch3ItemDefinition? statuette));
        Assert.NotNull(statuette);
        Assert.Equal(6, statuette.Weight);
        Assert.Equal(25, statuette.MaxStackCount);
        Assert.False(statuette.CanDrop);
        Assert.Null(statuette.DropTags);
        Assert.Null(statuette.StaticLootAvoidGroups);

        Assert.True(SalvageBatch3Catalog.TryGet("DA_Item_Salvage_BureauDeskLamp", out SalvageBatch3ItemDefinition? deskLamp));
        Assert.NotNull(deskLamp);
        Assert.Equal(0.5, deskLamp.Weight);
        Assert.Null(deskLamp.MaxStackCount);
        Assert.Null(deskLamp.CanDrop);
        Assert.Null(deskLamp.StaticLootAvoidGroups);
    }

    [Fact]
    public void BlueGateUtilityKeys_HaveDistinctRaritiesAndDialogueTags()
    {
        string[] expectedKeys =
        [
            "DA_Item_Salvage_BlueGateUtilityKey1",
            "DA_Item_Salvage_BlueGateUtilityKey2",
            "DA_Item_Salvage_BlueGateUtilityKey3",
            "DA_Item_Salvage_BlueGateUtilityKey4",
        ];

        string[] dialogueTags = new string[expectedKeys.Length];
        for (int i = 0; i < expectedKeys.Length; i++)
        {
            Assert.True(SalvageBatch3Catalog.TryGet(expectedKeys[i], out SalvageBatch3ItemDefinition? key));
            Assert.NotNull(key);
            Assert.Null(key.Weight);
            Assert.Null(key.MaxStackCount);
            Assert.Null(key.CanDrop);
            Assert.Equal(["Online.Release.Base"], key.Tags);
            dialogueTags[i] = key.DialogueObjectTag;
        }

        Assert.Equal(expectedKeys.Length, dialogueTags.Distinct(StringComparer.Ordinal).Count());
    }
}
