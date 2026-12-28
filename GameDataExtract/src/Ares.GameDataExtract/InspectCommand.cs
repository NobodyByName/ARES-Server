using System.Text.Json;
using Ares.Common.CommandLine;
using Ares.Common.Ipfs;
using Ares.GameDataExtract.Archives;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.GameDataExtract.World;
using Ares.Structs.Core;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract;

internal static class InspectCommand
{
    public const string ListName = "list";
    public const string InspectName = "inspect";

    private static readonly JsonSerializerOptions s_json = new() { WriteIndented = true };
    private static readonly HashSet<string> s_flags = ["help", "props", "raw-names"];

    public static int RunList(string[] args, TextWriter output, TextWriter error)
    {
        CommandLineArguments parsed = CommandLineArguments.Parse(args, s_flags);
        string game = Required(parsed, "game");
        string keysSrc = Required(parsed, "keys");
        string containsArg = parsed.GetString("contains") ?? "";
        string? outFile = parsed.GetString("out");
        string[] terms = containsArg.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (!TryOpen(game, keysSrc, error, out GameArchive? archive) || archive is null)
        {
            return 1;
        }

        using (archive)
        {
            Dictionary<string, List<string>> matches = new(StringComparer.Ordinal);
            foreach (string term in terms)
            {
                matches[term] =
                [
                    .. archive.PackagePaths
                        .Where(p => p.Contains(term, StringComparison.OrdinalIgnoreCase))
                        .Order(StringComparer.Ordinal),
                ];
            }

            string json = JsonSerializer.Serialize(new
            {
                packageCount = archive.PackageCount,
                listedCount = archive.PackagePaths.Count,
                matches,
            }, s_json);
            WriteOut(json, outFile, output);
        }

        return 0;
    }

    public static int RunInspect(string[] args, TextWriter output, TextWriter error)
    {
        CommandLineArguments parsed = CommandLineArguments.Parse(args, s_flags);
        string game = Required(parsed, "game");
        string keysSrc = Required(parsed, "keys");
        string pkgsArg = Required(parsed, "packages");
        string? outFile = parsed.GetString("out");
        bool readProps = parsed.Has("props");
        bool rawNames = parsed.Has("raw-names");
        string[] pkgPaths = pkgsArg.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (!TryOpen(game, keysSrc, error, out GameArchive? archive) || archive is null)
        {
            return 1;
        }

        using (archive)
        {
            PackageCache cache = PackageCache.FromArchive(archive);
            MapRuleSources sources = new(cache, ScriptLayouts.Current);

            List<object> results = [];
            foreach (string path in pkgPaths)
            {
                CookedPackage? pkg = cache.Load(path);
                if (pkg is null)
                {
                    results.Add(new { path, found = false });
                    continue;
                }

                List<object> exports = [];
                foreach (ZenExport exp in pkg.Exports)
                {
                    string? classPath = archive.ResolveObjectPath(pkg.Header, exp.Class);
                    string? superPath = archive.ResolveObjectPath(pkg.Header, exp.Super);
                    string? templatePath = archive.ResolveObjectPath(pkg.Header, exp.Template);
                    string? outerPath = exp.Outer.Kind == PackageObjectKind.Null ? null : archive.ResolveObjectPath(pkg.Header, exp.Outer);

                    object? declaredMembers = null;
                    if (exp.Class.Kind == PackageObjectKind.ScriptImport && classPath is not null && classPath.Contains("BlueprintGeneratedClass"))
                    {
                        try
                        {
                            IReadOnlyList<PropertyField> members = BlueprintClassReader.DeclaredMembers(pkg, exp, _ => null);
                            declaredMembers = members.Select(m => new { m.Name, type = m.Type.ToString() }).ToArray();
                        }
                        catch (Exception ex)
                        {
                            declaredMembers = new { error = ex.Message };
                        }
                    }

                    object? props = null;
                    string? propError = null;
                    if (readProps && exp.SerialSize > 0)
                    {
                        try
                        {
                            ExportRef eref = new(pkg, exp);
                            StructSchema schema = sources.SchemaFor(eref);
                            PropertyBag bag = PropertyReader.Read(pkg, CookedPackage.StartOf(exp), schema, out _);
                            props = FormatBag(bag, pkg, cache);
                        }
                        catch (Exception ex)
                        {
                            propError = ex.Message;
                        }
                    }

                    exports.Add(new
                    {
                        index = exp.Index,
                        name = exp.Name,
                        exportPath = pkg.Header.ExportPath(exp.Index),
                        @class = classPath,
                        super = superPath,
                        template = templatePath,
                        outer = outerPath,
                        serialSize = exp.SerialSize,
                        declaredMembers,
                        properties = props,
                        propertyError = propError,
                    });
                }

                results.Add(new
                {
                    path,
                    found = true,
                    packageName = pkg.Name,
                    importedPackages = pkg.Header.ImportedPackageNames,
                    names = rawNames ? pkg.Header.Names.ToArray() : null,
                    exportCount = pkg.Exports.Count,
                    exports,
                });
            }

            string json = JsonSerializer.Serialize(results, s_json);
            WriteOut(json, outFile, output);
        }

        return 0;
    }

    private static Dictionary<string, object?> FormatBag(PropertyBag bag, CookedPackage pkg, PackageCache cache)
    {
        Dictionary<string, object?> dict = new(StringComparer.Ordinal);
        foreach (string name in bag.Names)
        {
            object raw = bag.Get<object>(name);
            dict[name] = FormatValue(raw, pkg, cache, 0);
        }

        return dict;
    }

    private static object? FormatValue(object? val, CookedPackage pkg, PackageCache cache, int depth)
    {
        if (val is null || depth > 5)
        {
            return val?.ToString();
        }

        return val switch
        {
            bool or byte or sbyte or short or ushort or int or uint or long or ulong or float or double or string => val,
            PropertyBag sub => FormatBag(sub, pkg, cache),
            ObjectReference oref => new { refVal = oref.Value, resolved = ResolveRef(pkg, cache, oref.Value) },
            SoftObjectPath sop => sop.Path,
            TextValue tv => tv.Source,
            byte[] bytes => $"<bytes:{bytes.Length}>",
            object[] arr => arr.Select(x => FormatValue(x, pkg, cache, depth + 1)).ToArray(),
            KeyValuePair<object, object>[] map => map.Select(kv => new { k = FormatValue(kv.Key, pkg, cache, depth + 1), v = FormatValue(kv.Value, pkg, cache, depth + 1) }).ToArray(),
            _ => val.ToString(),
        };
    }

    private static string? ResolveRef(CookedPackage pkg, PackageCache cache, int index)
    {
        try
        {
            switch (index)
            {
                case 0:
                    return null;
                case > 0:
                {
                    int expIdx = index - 1;
                    return expIdx < pkg.Exports.Count ? pkg.Header.ExportPath(expIdx) : $"export:{expIdx}";
                }
            }

            int impIdx = -index - 1;
            if (impIdx >= pkg.Header.Imports.Count)
            {
                return $"import:{impIdx}";
            }

            PackageObjectIndex objIdx = pkg.Header.Imports[impIdx];
            if (objIdx.Kind == PackageObjectKind.ScriptImport)
            {
                return cache.ScriptPath(objIdx);
            }

            ExportRef? target = cache.Resolve(pkg, objIdx);
            return target?.Path;
        }
        catch (Exception ex)
        {
            return $"<unresolved:{ex.Message}>";
        }
    }

    private static bool TryOpen(string game, string keysSrc, TextWriter error, out GameArchive? archive)
    {
        _ = error;
        archive = null;
        IReadOnlyList<string> sources = [.. ArchiveKeysLoader.SplitSources(keysSrc).Select(s => ArchiveKeysLoader.IsRemote(s) ? s : Path.GetFullPath(s))];
        LoadedArchiveKeys loaded = ArchiveKeysLoader.Load(sources, GameBuild.ArchiveKeysSha256, requireTocKey: true, ArchiveKeysLoader.DefaultCacheFile(GameBuild.SteamBuildId));
        TocKey tocKey = TocKey.FromBytes(loaded.Keys.TocKey!);
        archive = GameArchive.Open(Path.GetFullPath(game), loaded.Keys, tocKey);
        return true;
    }

    private static void WriteOut(string json, string? outFile, TextWriter output)
    {
        if (!string.IsNullOrEmpty(outFile))
        {
            string? dir = Path.GetDirectoryName(outFile);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.WriteAllText(outFile, json);
            output.WriteLine($"Wrote {outFile} ({json.Length} chars)");
        }
        else
        {
            output.WriteLine(json);
        }
    }

    private static string Required(CommandLineArguments arguments, string name) =>
        arguments.GetString(name) is { Length: > 0 } value ? value : throw new CommandLineException($"--{name} is required");
}
