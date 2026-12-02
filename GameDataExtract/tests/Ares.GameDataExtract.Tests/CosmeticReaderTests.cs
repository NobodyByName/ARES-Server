using System.Collections.Immutable;
using Ares.GameDataExtract.Cosmetics;
using Ares.GameDataExtract.Items;
using Ares.Structs.Game.Cosmetics;

namespace Ares.GameDataExtract.Tests;

/// <summary>How the cosmetic table resolves the items' queries against each other.</summary>
public sealed class CosmeticReaderTests
{
    private const string SlotTag = "Character.ItemType.Slot";
    private const string OptionTag = "Character.ItemType.Option";
    private const string DefaultTag = "Character.Option.Default";

    [Fact]
    public void Rows_follow_asset_ids_children_descending_paths_and_the_default_query_picks_one_child()
    {
        CosmeticAsset root = Asset(30, "DA_Root", CosmeticKind.Archetype, [], All(SlotTag));
        CosmeticAsset hair = Asset(-5, "DA_Hair", CosmeticKind.Slot, [SlotTag], All(OptionTag), All(OptionTag, DefaultTag));
        CosmeticAsset face = Asset(7, "DA_Face", CosmeticKind.Slot, [SlotTag]);
        CosmeticAsset hairA = Asset(12, "DA_Hair_a", CosmeticKind.Part, [OptionTag, DefaultTag + ".Sub"]) with { DisplayName = "Buzzcut" };
        CosmeticAsset hairB = Asset(2, "DA_Hair_B", CosmeticKind.Part, [OptionTag]);

        ImmutableArray<CosmeticItem> rows = CosmeticReader.Build([root, hair, face, hairA, hairB]);

        Assert.Equal([-5L, 2, 7, 12, 30], rows.Select(row => row.AssetId));
        Assert.Equal([-5L, 7], rows.Single(row => row.TechnicalName == "DA_Root").Children);
        Assert.Equal([12L, 2], rows.Single(row => row.TechnicalName == "DA_Hair").Children);
        Assert.Equal(12, rows.Single(row => row.TechnicalName == "DA_Hair").DefaultChild);
        Assert.Null(rows.Single(row => row.TechnicalName == "DA_Root").DefaultChild);
        Assert.Empty(rows.Single(row => row.TechnicalName == "DA_Face").Children);
        Assert.Equal("Buzzcut", rows.Single(row => row.AssetId == 12).DisplayName);
        Assert.Null(rows.Single(row => row.AssetId == 2).DisplayName);
    }

    [Fact]
    public void Shared_asset_ids_and_defaults_that_are_not_one_child_are_refused()
    {
        CosmeticAsset hair = Asset(1, "DA_Hair", CosmeticKind.Slot, [SlotTag], All(OptionTag), All(DefaultTag));
        CosmeticAsset option = Asset(2, "DA_Hair_A", CosmeticKind.Part, [OptionTag, DefaultTag]);
        CosmeticAsset stray = Asset(3, "DA_Stray", CosmeticKind.Part, [DefaultTag]);

        Assert.Single(CosmeticReader.Build([hair, option]), row => row.DefaultChild == 2);
        Assert.Throws<InvalidDataException>(() => CosmeticReader.Build([hair, option, stray]));
        Assert.Throws<InvalidDataException>(() => CosmeticReader.Build([hair, Asset(2, "DA_Hair_A", CosmeticKind.Part, [OptionTag])]));
        Assert.Throws<InvalidDataException>(() => CosmeticReader.Build([hair, Asset(3, "DA_Stray", CosmeticKind.Part, [DefaultTag])]));
        Assert.Throws<InvalidDataException>(() => CosmeticReader.Build([hair, option, Asset(2, "DA_Hair_B", CosmeticKind.Part, [OptionTag])]));
    }

    // The object path is /Game/C/<name>.<name>; names differ in case so that the order shows it is case-sensitive.
    private static CosmeticAsset Asset(long assetId, string name, CosmeticKind kind, string[] tags, GameplayTagQuery? items = null, GameplayTagQuery? defaultItem = null) =>
        new(assetId, name, $"/Game/C/{name}.{name}", kind, tags, items ?? new GameplayTagQuery([], []), defaultItem ?? new GameplayTagQuery([], []));

    // ALL(tags): version 0, a root expression, all-tags-match over each dictionary index.
    private static GameplayTagQuery All(params string[] tags) => new(tags, [0, 1, 2, (byte)tags.Length, .. Enumerable.Range(0, tags.Length).Select(index => (byte)index)]);
}
