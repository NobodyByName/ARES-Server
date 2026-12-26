using System.Collections.Immutable;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads what a ping on an object shows (<see cref="PingInfo"/>): every Blueprint whose script class declares a ping info
/// component, with that component's settings and the ping info asset it names.
/// </summary>
internal sealed class PingInfoReader
{
    private const string ComponentScript = "UPioneerPingInfoComponent";
    private const string AssetMember = "PingInfoDataAsset";
    private const string ClassSuffix = "_C";

    // The registry's name for a Blueprint's first script class.
    private const string ScriptParentTag = "NativeParentClass";

    // The script's default for a component that stores none.
    private const double DefaultVerticalOffset = 75;

    // The names scripts give the component.
    private static readonly string[] s_components = ["PioneerPingInfoComponent", "PingInfoComponent"];

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly Dictionary<string, RegistryAsset> _assets;

    /// <summary>A reader over the game's assets.</summary>
    /// <param name="sources">The assets.</param>
    public PingInfoReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _assets = sources.Registry.Assets.DistinctBy(asset => asset.PackageName).ToDictionary(asset => asset.PackageName, StringComparer.Ordinal);
    }

    /// <summary>Reads the classes, by path. A class whose component names no ping info asset is left out.</summary>
    /// <returns>The classes' ping information.</returns>
    /// <exception cref="InvalidDataException">There is none, or one does not decode.</exception>
    public ImmutableArray<PingInfo> Read()
    {
        ImmutableArray<PingInfo> infos =
        [
            .. (from asset in _sources.Registry.Assets
                let component = ComponentOf(asset)
                where component is not null
                let path = ClassOf(asset)
                where path is not null
                let info = Read(path, component)
                where info is not null
                select info).DistinctBy(info => info.Class).OrderBy(info => info.Class, StringComparer.Ordinal),
        ];
        return infos.IsEmpty ? throw new InvalidDataException("No Blueprint has ping information") : infos;
    }

    // The name of the ping info component the asset's script class declares, or null.
    private string? ComponentOf(RegistryAsset asset) =>
        _sources.Registry.Tags(asset).TryGetValue(ScriptParentTag, out string? parent) && ScriptName(parent) is { } name && _sources.Layouts.Contains($"A{name}")
            ? s_components.FirstOrDefault(component => _sources.Layouts.ReflectedChain($"A{name}", out _).Any(member => member.Name == component))
            : null;

    // The path of the Blueprint's class: the registry lists a Blueprint by its own name or by its class's.
    private string? ClassOf(RegistryAsset asset)
    {
        string? name = _sources.Packages.Load(asset.PackageName)?.Exports.Select(export => export.Name)
            .FirstOrDefault(export => export == asset.AssetName + ClassSuffix || (export == asset.AssetName && export.EndsWith(ClassSuffix, StringComparison.Ordinal)));
        return name is null ? null : $"{asset.PackageName}.{name}";
    }

    private static string? ScriptName(string parent)
    {
        string path = parent.Trim('\'', '"');
        int dot = path.LastIndexOf('.');
        return dot < 0 ? null : path[(dot + 1)..].TrimEnd('\'', '"');
    }

    private PingInfo? Read(string path, string name)
    {
        if (_blueprints.Component(_blueprints.Export(path), name) is not { } component || _sources.Holder(component, AssetMember) is not { } holder
            || holder.Values.Get(AssetMember, new ObjectReference(0)).IsNull)
        {
            return null;
        }

        PropertyBag settings = _sources.Defaults.Resolve(component);
        PropertyBag info = _sources.ReadMainExport(_assets[ItemSources.ImportedPackage(holder.Package, holder.Values.Get<ObjectReference>(AssetMember))]);
        return new PingInfo(
            path,
            Text(info, "Title"),
            SoftPath(info, "Icon"),
            Tag(info, "ObjectTag"),
            Tag(info, "DialogueTag"),
            _sources.Number(settings, ComponentScript, "VerticalOffset", DefaultVerticalOffset),
            _sources.Flag(settings, ComponentScript, "bAlwaysAttachToRoot", false),
            _sources.Flag(settings, ComponentScript, "bResetPositionOnTick", false),
            _sources.Flag(settings, ComponentScript, "bSkipPingAttachment", false));
    }

    /// <summary>The string table entry a text member names, or null when it names none.</summary>
    /// <param name="values">The block.</param>
    /// <param name="member">The member.</param>
    /// <returns>The entry.</returns>
    internal static GameText? Text(PropertyBag values, string member) =>
        values.Get(member, TextValue.Empty) is { History: TextHistory.StringTableEntry } text ? new GameText(text.Namespace, text.Key) : null;

    /// <summary>The object path a soft reference member names, or null when it names none.</summary>
    /// <param name="values">The block.</param>
    /// <param name="member">The member.</param>
    /// <returns>The path.</returns>
    internal static string? SoftPath(PropertyBag values, string member) => values.Get(member, SoftObjectPath.Null) is { IsNull: false } path ? path.Path : null;

    /// <summary>The gameplay tag a member holds, or null when it holds none.</summary>
    /// <param name="values">The block.</param>
    /// <param name="member">The member.</param>
    /// <returns>The tag's name.</returns>
    internal static string? Tag(PropertyBag values, string member) => values.Get<PropertyBag?>(member, null) is { } tag ? LootAssets.Tag(tag) : null;
}
