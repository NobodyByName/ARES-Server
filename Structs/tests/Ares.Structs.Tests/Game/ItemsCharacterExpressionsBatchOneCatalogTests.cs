using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCharacterExpressionsBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndVerbatimFieldsMatchExtractedBatch()
    {
        Assert.Single(ItemsCharacterExpressionsBatchOneCatalog.TreeRoots);
        Assert.Equal(14, ItemsCharacterExpressionsBatchOneCatalog.Slots.Length);
        Assert.Equal(10, ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets.Length);

        CharacterExpressionBatchOneTreeRootDefinition root = ItemsCharacterExpressionsBatchOneCatalog.TreeRoots[0];
        Assert.Equal("DA_CharacterExpression_TreeRootItem", root.AssetName);
        Assert.Null(root.CharacterExpressionWheelSlotAsset01);
        Assert.Null(root.CharacterExpressionWheelSlotAsset02);
        Assert.Null(root.PersistenceDataAsset);
        Assert.Equal(
            "/Game/Pioneer/Items/CharacterExpressions/KnockoutAnimationSlots/DA_CharacterExpresssion_KnockoutAnimationSlot_01.DA_CharacterExpresssion_KnockoutAnimationSlot_01",
            root.CharacterExpressionKnockoutAnimationSlotAsset);
        Assert.Equal(2, root.DevelopmentAvailability);
        Assert.Equal(["Item.Flag.Persistent", "Item.Flag.Unique", "Online.Release.Base"], root.Tags);

        CharacterExpressionBatchOneSlotDefinition knockoutSlot = Assert.Single(
            ItemsCharacterExpressionsBatchOneCatalog.Slots,
            static slot => slot.SlotKind == "KnockoutAnimationSlot");
        Assert.Equal("DA_CharacterExpresssion_KnockoutAnimationSlot_01", knockoutSlot.AssetName);
        Assert.Null(knockoutSlot.DefaultItem);
        Assert.Null(knockoutSlot.PersistenceDataAsset);
        Assert.Equal(["Online.Release.3.0", "CharacterExpression.ItemType.KnockoutAnimationSlot"], knockoutSlot.Tags);
        Assert.Equal(["CharacterExpression.ItemType.KnockoutAnimation"], knockoutSlot.AllowedQuery.TagDictionary);

        CharacterExpressionBatchOnePersistenceDefinition knockoutPersistence = Assert.Single(
            ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets,
            static asset => asset.AssetName == "DA_Persistence_CharacterExpresssion_KnockoutAnimationSlot_01");
        Assert.Equal("Online.Item.CharacterExpression.KnockoutAnimationSlot.01", knockoutPersistence.IdentifierTag);
        Assert.Equal(-1827762508, knockoutPersistence.AssetId);
    }

    [Fact]
    public void ActionSlotsAndPersistenceIdsPreserveExactExtractedValues()
    {
        int actionSlotCount = ItemsCharacterExpressionsBatchOneCatalog.Slots.Count(static slot => slot.SlotKind == "ActionSlot");
        Assert.Equal(13, actionSlotCount);
        Assert.All(ItemsCharacterExpressionsBatchOneCatalog.Slots, static slot =>
        {
            Assert.Null(slot.DefaultItem);
            Assert.Null(slot.PersistenceDataAsset);
            Assert.Equal(2, slot.DevelopmentAvailability);
            Assert.NotEmpty(slot.AllowedQuery.AutoDescription);
        });

        CharacterExpressionBatchOneSlotDefinition emoteConfirm = Assert.Single(
            ItemsCharacterExpressionsBatchOneCatalog.Slots,
            static slot => slot.AssetName == "DA_CharacterExpression_ActionSlot_Emote_Confirm");
        Assert.Equal(
            ["CharacterExpression.ItemType.Action.Emote", "CharacterExpression.SlotEarmark.Emote.Confirm"],
            emoteConfirm.AllowedQuery.TagDictionary);
        Assert.Equal([0, 1, 2, 2, 0, 1], emoteConfirm.AllowedQuery.QueryTokenStream);

        CharacterExpressionBatchOnePersistenceDefinition treeRootPersistence = Assert.Single(
            ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets,
            static asset => asset.AssetName == "DA_Persistence_CharacterExpression_TreeRootItem");
        Assert.Equal("Online.Item.CharacterExpression.TreeRoot", treeRootPersistence.IdentifierTag);
        Assert.Equal(-1061882909, treeRootPersistence.AssetId);

        CharacterExpressionBatchOnePersistenceDefinition actionSlot08Persistence = Assert.Single(
            ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets,
            static asset => asset.AssetName == "DA_Persistence_CharacterExpression_ActionSlot_08");
        Assert.Equal("Online.Item.CharacterExpression.ActionSlot.08", actionSlot08Persistence.IdentifierTag);
        Assert.Equal(355732461, actionSlot08Persistence.AssetId);

        Assert.Equal(
            ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets.Length,
            ItemsCharacterExpressionsBatchOneCatalog.PersistenceAssets.Select(static asset => asset.AssetId).Distinct().Count());
    }
}
