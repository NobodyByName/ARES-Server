using System.Globalization;
using System.Text;
using Ares.GameDataExtract.Characters;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game;
using Ares.Structs.Game.Experience;

namespace Ares.GameDataExtract.Tests;

/// <summary>The experience item and categories, found by name in a made-up asset registry.</summary>
public sealed class ExperienceReaderTests
{
    private static readonly string[] s_categories =
    [
        "DA_XPEventCategory_DamageARC", "DA_XPEventCategory_DamageRaider", "DA_XPEventCategory_Explore", "DA_XPEventCategory_Extract",
        "DA_XPEventCategory_KillARC", "DA_XPEventCategory_KillAssistARC", "DA_XPEventCategory_KillAssistRaider", "DA_XPEventCategory_KillRaider",
        "DA_XPEventCategory_QuestObjective", "DA_XPEventCategory_Scavenge", "DA_XPEventCategory_TimeOnSurface",
    ];

    [Fact]
    public void The_item_and_every_category_take_their_registry_asset_ids_ordered_by_name()
    {
        ExperienceAssets experience = ExperienceReader.Read(Registry([.. s_categories.Reverse().Select(Category), (GameNames.Experience.Item, 42L), ("DA_Other", 7L)]));

        Assert.Equal(42, experience.ItemAssetId);
        Assert.Equal(s_categories.Select((name, index) => new ExperienceCategoryAsset(name, Id(index))), experience.Categories);
    }

    [Fact]
    public void A_missing_or_ambiguous_asset_or_one_without_an_id_fails_by_name()
    {
        (string, long?)[] all = [(GameNames.Experience.Item, 42L), .. s_categories.Select(Category)];

        Assert.Contains(GameNames.Experience.Item, Failure(all[1..]), StringComparison.Ordinal);
        Assert.Contains(s_categories[^1], Failure(all[..^1]), StringComparison.Ordinal);
        Assert.Contains("found several", Failure([.. all, all[^1]]), StringComparison.Ordinal);
        Assert.Contains("no asset id", Failure([.. all[..^1], (s_categories[^1], null)]), StringComparison.Ordinal);
    }

    private static string Failure((string Name, long? Id)[] assets) => Assert.Throws<InvalidDataException>(() => ExperienceReader.Read(Registry(assets))).Message;

    private static (string Name, long? Id) Category(string name) => (name, Id(Array.IndexOf(s_categories, name)));

    /// <summary>Ids of both signs, as the game's are.</summary>
    private static long Id(int index) => index % 2 == 0 ? 1000 + index : -1000 - index;

    /// <summary>An asset registry listing <paramref name="assets"/>, each with its asset id tag (none when <see langword="null"/>).</summary>
    private static AssetRegistry Registry((string Name, long? Id)[] assets)
    {
        string[] names = ["None", "/Game/Synthetic", "/Script/Angelscript", "DataAsset", "AssetId", .. assets.Select(asset => asset.Name), .. assets.Select(asset => $"/Game/Synthetic/{asset.Name}")];
        const uint FirstAsset = 5;
        List<byte> ids = [];
        List<uint> offsets = [];
        foreach ((string _, long? id) in assets)
        {
            offsets.Add((uint)ids.Count);
            ids.AddRange(Encoding.UTF8.GetBytes((id ?? 0).ToString(CultureInfo.InvariantCulture) + "\0"));
        }

        uint count = (uint)assets.Length;
        MemoryStream stream = new();
        stream.Write(Convert.FromHexString("E79E7F713A49B0E93291B3880781381B"));
        Words(stream, AssetRegistry.SupportedVersion, 1);
        stream.Write(SyntheticArchives.NameBatch(names));

        // The tag store: one numberless pair (AssetId, narrow string) per asset.
        Words(stream, 0x12345679, 0, 0, 0, 0, 0, count, 0, (uint)ids.Count, 0, count, 0, 0);
        Words(stream, [.. offsets]);
        stream.Write([.. ids]);
        for (uint i = 0; i < count; i++)
        {
            Words(stream, 4, i << 3);
        }

        Words(stream, 0x87654321, count);
        for (uint i = 0; i < count; i++)
        {
            Words(stream, 1, 2, 3, FirstAsset + count + i, FirstAsset + i);
            stream.Write(BitConverter.GetBytes((1UL << 63) | (assets[i].Id is null ? 0 : 1UL << 32) | i));
            Words(stream, 0, 0, 0);
        }

        return AssetRegistry.Parse(stream.ToArray());
    }

    private static void Words(MemoryStream stream, params uint[] words)
    {
        foreach (uint word in words)
        {
            stream.Write(BitConverter.GetBytes(word));
        }
    }
}
