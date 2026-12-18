using System.Collections.Immutable;
using Ares.Common.Archives;
using Ares.Common.CommandLine;
using Ares.Common.Ipfs;
using Ares.GameDataExtract.Archives;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core;
using Ares.Structs.Game.Collision;

namespace Ares.GameDataExtract;

/// <summary>
/// Read-only diagnostic: dumps the weapon-mod items' authored stat modifiers (the <c>UWeaponModItem.ModData</c> block)
/// so the exact mod values can be read into the game data. Never writes anything.
/// </summary>
internal static class ModProbeCommand
{
    public const string Name = "mods";

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        CommandLineArguments arguments;
        try
        {
            arguments = CommandLineArguments.Parse(args, new HashSet<string>());
        }
        catch (CommandLineException failure)
        {
            error.WriteLine($"mods: {failure.Message}");
            return 2;
        }

        string game = arguments.GetString("game") ?? "";
        string keys = arguments.GetString("keys") ?? "";
        string? tocKeyFile = arguments.GetString("toc-key");
        string? filter = arguments.GetString("name");
        if (game.Length == 0 || keys.Length == 0)
        {
            error.WriteLine("Usage: ARES-GameDataExtract mods --game <dir> --keys <list> [--toc-key <file>] [--name <substring>]");
            return 2;
        }

        IReadOnlyList<string> sources = [.. ArchiveKeysLoader.SplitSources(keys)
            .Select(source => ArchiveKeysLoader.IsRemote(source) ? source : Path.GetFullPath(source))];
        ArchiveKeys archiveKeys;
        try
        {
            archiveKeys = ArchiveKeysLoader.Load(sources, GameBuild.ArchiveKeysSha256, requireTocKey: tocKeyFile is null,
                ArchiveKeysLoader.DefaultCacheFile(GameBuild.SteamBuildId)).Keys;
        }
        catch (ArchiveKeysException failure)
        {
            error.WriteLine($"mods: archive keys: {failure.Message}");
            return 2;
        }

        TocKey tocKey;
        if (tocKeyFile is { Length: > 0 })
        {
            tocKey = TocKey.Parse(File.ReadAllText(tocKeyFile));
        }
        else if (archiveKeys.TocKey is { } bytes)
        {
            tocKey = TocKey.FromBytes(bytes);
        }
        else
        {
            error.WriteLine("mods: keys have no toc-key; pass --toc-key");
            return 2;
        }

        try
        {
            using GameArchive archive = GameArchive.Open(Path.GetFullPath(game), archiveKeys, tocKey);
            AssetRegistry registry;
            using (PakFile configPak = PakFile.Open(Path.Combine(Path.GetFullPath(game), CollisionProfileConfig.ConfigPak), archiveKeys))
            {
                registry = AssetRegistry.Load(configPak);
            }

            PackageCache packages = PackageCache.FromArchive(archive);
            ScriptLayouts layouts = ScriptLayouts.Current;
            ItemSources itemSources = new(packages, registry, layouts);
            ItemClasses classes = new(itemSources, itemSources.AssetsOf(InventoryStructures.ModSlotClass).Select(asset => asset.PackageName));
            ImmutableArray<ItemAsset> items = UsableItemReader.Read(itemSources, classes);
            List<ItemAsset> mods = items.Where(item => itemSources.Derives(item.Class.ScriptClass, "UWeaponModItem"))
                .Where(item => filter is null || item.Row.TechnicalName.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .ToList();
            output.WriteLine($"UWeaponModItem items: {mods.Count}");
            foreach (ItemAsset item in mods)
            {
                PropertyBag values = classes.Defaults(item.Class);
                PropertyBag? modData = values.Get<PropertyBag?>("ModData", null);
                PropertyBag? baked = modData?.Get<PropertyBag?>("BakedModifiersDelta", null);
                if (baked is null)
                {
                    output.WriteLine($"{item.Row.TechnicalName}: <no baked delta> baked={modData?.Get("bHasGeneratedBakedModifiers", false)}");
                    continue;
                }

                List<string> parts = [];
                foreach (string stat in (string[])["ClipSize", "ReloadTime", "FireRate", "PhysicalDamage", "LaunchSpeed", "FalloffDistance", "FalloffDamageMultiplier", "HorizontalRecoil", "VerticalRecoil", "BaseDispersion", "EquipTime", "ZoomSpeed"])
                {
                    PropertyBag? block = baked.Get<PropertyBag?>(stat, null);
                    if (block is not null)
                    {
                        parts.Add($"{stat}[A={Num(block, "Add")} AM={Num(block, "AddMultiply")} M={Num(block, "Multiply")}]");
                    }
                }

                output.WriteLine($"{item.Row.TechnicalName}: {(parts.Count == 0 ? "<no server stat>" : string.Join(" ", parts))}");
            }

            return 0;
        }
        catch (Exception failure) when (failure is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            error.WriteLine($"mods: {failure.Message}");
            return 1;
        }
    }

    private static string Num(PropertyBag block, string member) => block.Get<object>(member, 0.0) switch
    {
        double value => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture),
        float value => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture),
        var other => other?.ToString() ?? "0",
    };
}
