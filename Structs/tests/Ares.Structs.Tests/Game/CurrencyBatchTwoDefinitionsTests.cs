using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class CurrencyBatchTwoDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_nine_extracted_currency_items()
    {
        Assert.Equal(9, CurrencyBatchTwoDefinitions.Items.Count);
        Assert.Equal(
            [
                "LiveEvent05",
                "LiveEvent06",
                "LiveEventCurrency",
                "WinterEvent",
                "ResearchPoints",
                "SkillPoints",
                "SubwayPromoA",
                "SubwayPromoB",
                "SubwayPromoC",
            ],
            CurrencyBatchTwoDefinitions.Items.Select(i => i.TechnicalName));

        foreach (CurrencyBatchTwoItemDefinition item in CurrencyBatchTwoDefinitions.Items)
        {
            Assert.Null(item.Weight);
            Assert.Null(item.Purpose);
            Assert.Null(item.InventoryItemTypeTags);
            Assert.Equal(17, item.ItemCategory);
            Assert.False(item.CanDrop);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Contains("Item.Flag.Persistent", item.Tags);
            Assert.Contains("Item.Flag.Unique", item.Tags);
        }
    }

    [Fact]
    public void Event_and_progression_currencies_match_extracted_properties()
    {
        CurrencyBatchTwoItemDefinition live05 = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "LiveEvent05");
        Assert.Equal("/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent05.BP_Item_Currency_LiveEvent05_C", live05.ItemClass);
        Assert.Equal(2_000_000_000, live05.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item", live05.DialogueObjectTag);
        Assert.Contains("Online.Release.1.26", live05.Tags);

        CurrencyBatchTwoItemDefinition live06 = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "LiveEvent06");
        Assert.Equal("/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent06.BP_Item_Currency_LiveEvent06_C", live06.ItemClass);
        Assert.Equal(2_000_000_000, live06.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item", live06.DialogueObjectTag);
        Assert.Contains("Online.Release.1.42", live06.Tags);

        CurrencyBatchTwoItemDefinition liveBase = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "LiveEventCurrency");
        Assert.Equal("/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent.BP_Item_Currency_LiveEvent_C", liveBase.ItemClass);
        Assert.Equal(3_600, liveBase.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item", liveBase.DialogueObjectTag);
        Assert.Contains("Online.Release.Base", liveBase.Tags);

        CurrencyBatchTwoItemDefinition winter = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "WinterEvent");
        Assert.Equal("/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_WinterEvent.BP_Item_Currency_WinterEvent_C", winter.ItemClass);
        Assert.Equal(2_000_000_000, winter.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item", winter.DialogueObjectTag);
        Assert.Contains("Online.Release.1.7", winter.Tags);

        CurrencyBatchTwoItemDefinition research = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "ResearchPoints");
        Assert.Equal("/Game/Pioneer/Items/Currency/ResearchPoints/BP_Item_Currency_ResearchPoints.BP_Item_Currency_ResearchPoints_C", research.ItemClass);
        Assert.Equal(2_000_000_000, research.MaxStackCount);
        Assert.Null(research.DialogueObjectTag);
        Assert.Contains("Online.Release.2.0", research.Tags);

        CurrencyBatchTwoItemDefinition skill = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == "SkillPoints");
        Assert.Equal("/Game/Pioneer/Items/Currency/SkillPoints/BP_Item_Currency_SkillPoints.BP_Item_Currency_SkillPoints_C", skill.ItemClass);
        Assert.Equal(2_000_000_000, skill.MaxStackCount);
        Assert.Equal("DialogueBucketParameter.Item", skill.DialogueObjectTag);
        Assert.Contains("Online.Release.Base", skill.Tags);
    }

    [Fact]
    public void Subway_promo_currencies_match_extracted_properties()
    {
        foreach (string name in (string[])["SubwayPromoA", "SubwayPromoB", "SubwayPromoC"])
        {
            CurrencyBatchTwoItemDefinition promo = CurrencyBatchTwoDefinitions.Items.Single(i => i.TechnicalName == name);
            Assert.Equal($"/Game/Pioneer/Items/Currency/SubwayPromotion/BP_Item_Currency_{name}.BP_Item_Currency_{name}_C", promo.ItemClass);
            Assert.Equal(200_000, promo.MaxStackCount);
            Assert.Equal("DialogueBucketParameter.Item", promo.DialogueObjectTag);
            Assert.Contains("Online.Release.1.42", promo.Tags);
        }
    }
}
