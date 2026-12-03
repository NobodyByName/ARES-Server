using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Cosmetics;

namespace Ares.Host.Tests;

/// <summary>The menu descriptions Host serves for the cosmetic items.</summary>
public sealed class CosmeticDescriptionTests : IDisposable
{
    private const long HairSlot = -20;
    private const long LongHair = -10;
    private const long ColorSlot = 30;
    private const long Black = 35;
    private const long ShortHair = 40;
    private const long BackpackSlot = 45;
    private const long Backpack = 46;
    private const long Character = 50;

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ares-host-cosmetics-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void A_slot_requires_one_of_its_children_by_asset_id_and_defaults_to_its_default_child()
    {
        Dictionary<long, ItemDescription> descriptions = Describe();

        Assert.Equal(
            """{"gameAssetId":-20,"itemType":"CharacterItem","maxAmount":1,"stackable":false,"unique":true,"tags":["Character.Slot.Hair","Item.Flag.Unique"],"groupIDs":[],"baseGameAssetId":-20,"qualityLevel":0,"slotConfig":{"discriminator":"singleSlot","allowedSlotAssetIds":[-10,40],"isRequired":true,"defaultSlotAssetId":40}}""",
            Json(descriptions[HairSlot]));
        SingleItemSlot colors = Assert.IsType<SingleItemSlot>(descriptions[ColorSlot].SlotConfig);
        Assert.Equal([Black], colors.AllowedSlotAssetIds);
        Assert.Equal((true, Black), (colors.IsRequired, colors.DefaultSlotAssetId));
    }

    [Fact]
    public void Archetypes_and_skins_hold_their_slots_by_object_path_and_parts_hold_none()
    {
        Dictionary<long, ItemDescription> descriptions = Describe();

        Assert.Equal([BackpackSlot, HairSlot], Assert.IsType<StructuralItemSlots>(descriptions[Character].SlotConfig).SlotAssetIds);
        Assert.Equal([ColorSlot], Assert.IsType<StructuralItemSlots>(descriptions[LongHair].SlotConfig).SlotAssetIds);
        Assert.Equal(
            """{"gameAssetId":40,"itemType":"CharacterItem","maxAmount":1,"stackable":false,"unique":true,"tags":["Item.Flag.Unique"],"groupIDs":[],"baseGameAssetId":40,"qualityLevel":0,"slotConfig":{"discriminator":"structuralSlot","slotAssetIDs":[]}}""",
            Json(descriptions[ShortHair]));
    }

    [Fact]
    public void Tags_add_the_unique_flag_once_in_ordinal_order()
    {
        Assert.Equal(["Character.Slot.Hair", "Character.slot.Hair", "Item.Flag.Unique", "Online.Release.Base"], Describe()[LongHair].Tags);
    }

    [Fact]
    public void The_catalogue_serves_every_cosmetic_item_without_supporting_it_as_an_inventory_item()
    {
        InventoryCatalog catalog = SyntheticHost.Catalog(_directory);
        IReadOnlyList<ItemDescription> served = catalog.GameData(DateTimeOffset.UnixEpoch).ItemDescriptions.ItemDescriptions;

        long[] cosmetics = [.. SyntheticHost.Data.Cosmetics.All.Select(item => item.AssetId)];
        Assert.Equal(cosmetics, served.Where(item => item.ItemType == CosmeticItem.ItemType).Select(item => item.GameAssetId));
        Assert.Empty(served.Where(item => item.ItemType != CosmeticItem.ItemType).Select(item => item.GameAssetId).Intersect(cosmetics));
        Assert.DoesNotContain(SyntheticHost.Data.Names.CharacterCosmetics.AssetId, catalog.ByAsset.Keys);
    }

    [RealDataFact]
    public void Host_serves_the_extracted_customization_trees()
    {
        CosmeticCatalog cosmetics = TestCatalog.Data.Cosmetics;
        Dictionary<long, ItemDescription> served = TestCatalog.Real.GameData(DateTimeOffset.UnixEpoch).ItemDescriptions.ItemDescriptions
            .Where(item => item.ItemType == CosmeticItem.ItemType).ToDictionary(item => item.GameAssetId);

        Assert.Equal(cosmetics.All.Length, served.Count);
        Assert.Equal(Ids(cosmetics, "DA_OI_BackpackAttachment", "DA_OI_BackpackCharm", "DA_OI_BackpackContainer", "DA_OI_BackpackFrame", "DA_OI_Body",
                "DA_OI_Face", "DA_OI_FaceStyle", "DA_OI_FacialHair", "DA_OI_Hair", "DA_OI_Outfit", "DA_OI_RaiderTool"),
            Assert.IsType<StructuralItemSlots>(served[TestCatalog.Data.Names.CharacterCosmetics.AssetId].SlotConfig).SlotAssetIds);
        SingleItemSlot hair = Assert.IsType<SingleItemSlot>(served[cosmetics.ByName["DA_OI_Hair"].AssetId].SlotConfig);
        Assert.Equal(26, hair.AllowedSlotAssetIds.Count);
        Assert.Equal(hair.AllowedSlotAssetIds.Order(), hair.AllowedSlotAssetIds);
        Assert.Equal(cosmetics.ByName["DA_OI_Hair_AfroFade"].AssetId, hair.DefaultSlotAssetId);
        Assert.Equal(Ids(cosmetics, "DA_OI_Outfit_Popstar_Helmet-ChinGuard", "DA_OI_Outfit_Popstar_Helmet"),
            Assert.IsType<StructuralItemSlots>(served[cosmetics.ByName["DA_OI_Outfit_Popstar"].AssetId].SlotConfig).SlotAssetIds
                .Where(id => cosmetics.Get(id).TechnicalName.StartsWith("DA_OI_Outfit_Popstar_Helmet", StringComparison.Ordinal)));
        Assert.Equal(["Character.Archetype.Character_01", "Character.ItemType.Option", "Character.Option.Black", "Character.Setting.Color",
                "Character.Skin.FrenchBraids", "Character.Slot.Hair", "Item.Flag.Unique", "Online.Release.Base"],
            served[cosmetics.ByName["DA_OI_Hair_FrenchBraids_Color_Black"].AssetId].Tags);
    }

    // A character tree (hair slot with a skin holding a colour slot, and a backpack slot), with children in walk order.
    private static Dictionary<long, ItemDescription> Describe()
    {
        GameDataSet data = new SyntheticGameData().With(content => content with
        {
            Cosmetics =
            [
                Item(HairSlot, "DA_OI_Hair", CosmeticKind.Slot, ["Character.Slot.Hair"], [ShortHair, LongHair], ShortHair),
                Item(LongHair, "DA_OI_Hair_Long", CosmeticKind.Skin, ["Online.Release.Base", "Item.Flag.Unique", "Character.slot.Hair", "Character.Slot.Hair"],
                    [ColorSlot]),
                Item(ColorSlot, "DA_OI_Hair_Long_Color", CosmeticKind.Slot, [], [Black], Black),
                Item(Black, "DA_OI_Hair_Long_Color_Black", CosmeticKind.Part, [], []),
                Item(ShortHair, "DA_OI_Hair_Short", CosmeticKind.Part, [], []),
                Item(BackpackSlot, "DA_OI_Backpack", CosmeticKind.Slot, [], [Backpack], Backpack),
                Item(Backpack, "DA_OI_Backpack_Standard", CosmeticKind.Part, [], []),
                Item(Character, GameNames.CosmeticRoots.Character, CosmeticKind.Archetype, [], [HairSlot, BackpackSlot]),
                Item(60, GameNames.CosmeticRoots.Companion, CosmeticKind.Archetype, [], [61]),
                Item(61, "DA_OI_RoosterBody", CosmeticKind.Slot, [], [62], 62),
                Item(62, "DA_OI_RoosterBody_Brown", CosmeticKind.Part, [], []),
            ],
        }).Build();
        return CosmeticDescriptions.Of(data.Cosmetics).ToDictionary(item => item.GameAssetId);
    }

    private static CosmeticItem Item(long assetId, string name, CosmeticKind kind, string[] tags, long[] children, long? defaultChild = null) =>
        new(assetId, name, kind, tags, children, defaultChild, null);

    private static long[] Ids(CosmeticCatalog cosmetics, params string[] names) => [.. names.Select(name => cosmetics.ByName[name].AssetId)];

    private static string Json(ItemDescription description) => JsonSerializer.Serialize(description, BackendJson.Options);
}
