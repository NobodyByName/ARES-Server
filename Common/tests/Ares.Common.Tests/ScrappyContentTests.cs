using System.Text.Json.Nodes;
using Ares.Common.Game.Content;
using Ares.Common.Testing;
using Ares.Structs.Backend.Progression;

namespace Ares.Common.Tests;

/// <summary><c>scrappy.json</c> in a content folder: what Scrappy gathers, eats and costs.</summary>
public sealed class ScrappyContentTests : IDisposable
{
    private static readonly int[] s_raidSeconds = [60, 360, 900];

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-scrappy-" + Guid.NewGuid().ToString("N"));

    private static ScrappyContent Shipped => ShippedContent.Value.Scrappy;

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    // Each material of the first five, and the seeds, of the finds of 1, 6 and 15 minutes.
    [Theory]
    [InlineData(0, false, new[] { 5, 9, 12 }, new[] { 3, 4, 5 })]
    [InlineData(0, true, new[] { 3, 4, 6 }, new[] { 3, 4, 5 })]
    [InlineData(1, false, new[] { 5, 10, 13 }, new[] { 3, 5, 7 })]
    [InlineData(1, true, new[] { 3, 5, 7 }, new[] { 3, 5, 7 })]
    [InlineData(2, false, new[] { 5, 11, 14 }, new[] { 3, 6, 9 })]
    [InlineData(2, true, new[] { 3, 6, 7 }, new[] { 3, 6, 9 })]
    [InlineData(3, false, new[] { 6, 12, 15 }, new[] { 3, 7, 11 })]
    [InlineData(3, true, new[] { 3, 5, 8 }, new[] { 3, 7, 11 })]
    [InlineData(4, false, new[] { 5, 13, 16 }, new[] { 3, 8, 13 })]
    [InlineData(4, true, new[] { 3, 8, 8 }, new[] { 3, 8, 13 })]
    public void Each_level_brings_more_the_longer_the_raid_and_less_after_an_extraction(int level, bool extracted, int[] materials, int[] seeds)
    {
        IReadOnlyList<OfferRewardedItem>[] finds = [.. s_raidSeconds.Select(seconds => Shipped.Offer(Shipped.Find(Shipped.Levels[level], seconds, extracted)!.Value).RewardPackage.RewardedItems)];

        Assert.All(finds, find => Assert.Equal(6, find.Count));
        Assert.Equal(materials.Select(amount => Enumerable.Repeat((long)amount, 5)), finds.Select(find => find.Take(5).Select(item => item.Amount)));
        Assert.Equal(seeds.Select(amount => (long)amount), finds.Select(find => find[5].Amount));
    }

    [Fact]
    public void Every_level_but_the_last_upgrades_into_the_next()
    {
        Assert.Contains(AresContent.ScrappyFile, AresContent.FileNames);
        Assert.Equal((5, 6, 5, 8), (Shipped.StoredRounds, Shipped.FoodQueue, Shipped.Levels.Count, Shipped.Offers.Count(offer => Shipped.IsFood(offer.OfferId))));
        Assert.Equal(Shipped.Levels.Skip(1).Select(level => (long?)level).Append(null), Shipped.Definitions.Select(definition => definition.Upgrade?.NextItemGameAssetId));
        Assert.All(Shipped.Definitions, definition => Assert.Equal(Shipped.Levels[0], definition.BaseGameAssetId));
    }

    [Theory]
    [InlineData("storedRounds", 0, "storedRounds must be positive")]
    [InlineData("foodQueue", -1, "foodQueue zero or more")]
    public void A_limit_that_makes_no_sense_is_refused(string field, int value, string problem) => Refused(file => file[field] = value, problem);

    [Fact]
    public void A_level_without_a_price_two_finds_for_the_same_raid_and_an_offer_of_another_file_are_refused()
    {
        Refused(file => file["levels"]![0]!["upgradeCost"] = new JsonArray(), "every level but the last needs an upgradeCost");
        Refused(file => file["levels"]![0]!["finds"]![1]!["minutes"] = 1, "one find for the same minutes");
        Refused(file => file["foods"]![0]!["offerId"] = ShippedContent.Value.WorkshopOffers[0].OfferId, "which another offer file lists too");
        Refused(file => file["foods"]![0]!["offerId"] = file["foods"]![1]!["offerId"]!.GetValue<long>(), "twice");
    }

    private void Refused(Action<JsonObject> change, string problem)
    {
        ShippedContent.CopyTo(_directory);
        string path = Path.Combine(_directory, AresContent.ScrappyFile);
        JsonObject file = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        change(file);
        File.WriteAllText(path, file.ToJsonString());

        AresContentException error = Assert.Throws<AresContentException>(() => AresContent.Load(_directory));

        Assert.Contains(problem, error.Message, StringComparison.Ordinal);
        Assert.Contains(AresContent.ScrappyFile, error.Message, StringComparison.Ordinal);
    }
}
