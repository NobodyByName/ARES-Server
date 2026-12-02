using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Game.Cosmetics;

namespace Ares.GameDataExtract.Cosmetics;

/// <summary>A cosmetic item data asset as read, before its queries are resolved against the other cosmetic items.</summary>
/// <param name="AssetId">The item's asset id (<see cref="CosmeticItem.AssetId"/>).</param>
/// <param name="TechnicalName">The item data asset's name.</param>
/// <param name="ObjectPath">The item data asset's object path, which orders siblings.</param>
/// <param name="Kind">The item's class.</param>
/// <param name="Tags">The item's gameplay tags.</param>
/// <param name="Items">The <c>ItemsQuery</c>, which selects its children.</param>
/// <param name="Default">The <c>DefaultItemQuery</c>, which selects its default child.</param>
/// <param name="DisplayName">The item's display name (<see cref="CosmeticItem.DisplayName"/>).</param>
internal sealed record CosmeticAsset(
    long AssetId, string TechnicalName, string ObjectPath, CosmeticKind Kind, string[] Tags, GameplayTagQuery Items, GameplayTagQuery Default, string? DisplayName = null);

/// <summary>
/// Reads the cosmetic table (<see cref="CosmeticItem"/>): every asset of the asset registry whose script class is (or
/// derives from) the character visual part or slot class, outside <c>/Game/Developers</c> (ignoring case), that has a
/// non-zero asset id. Rows are ordered by asset id, so a row's position is its net index (<see cref="CosmeticNetRegistry"/>).
/// An item's children are the cosmetic items its items query matches, ordered by object path descending (ordinal), the
/// order the game walks them in; its default child is the one item its default item query matches. Its display name is the
/// <c>DisplayName</c> text of the UI metadata item (character visual skin, skin part or skin slot metadata item, in any UI
/// metadata asset) whose persistence asset has the item's asset id, resolved to its English source string.
/// </summary>
internal static class CosmeticReader
{
    private const string DeveloperFolder = "/Game/Developers";
    private const string UiMetaDataAssetClass = "/Script/EmbarkUI.UIMetaDataAsset";
    private const string DisplayNameMember = "DisplayName";
    private const string PersistenceMember = "PersistenceDataAsset";

    // The UI metadata item classes that describe cosmetic items.
    private static readonly HashSet<string> s_metaDataItemClasses = new(StringComparer.Ordinal)
    {
        ScriptLayouts.ScriptPackage + "UICharacterVisualSkinMetaDataItem",
        ScriptLayouts.ScriptPackage + "UICharacterVisualSkinPartMetaDataItem",
        ScriptLayouts.ScriptPackage + "UICharacterVisualSkinSlotMetaDataItem",
    };

    // Most derived first: a skin is also a part, an archetype also a slot.
    private static readonly (string ScriptClass, CosmeticKind Kind)[] s_kinds =
    [
        ("UCharacterVisualArchetypeOnlineItemDataAsset", CosmeticKind.Archetype),
        ("UCharacterVisualSkinOnlineItemDataAsset", CosmeticKind.Skin),
        ("UCharacterVisualSlotOnlineItemDataAsset", CosmeticKind.Slot),
        ("UCharacterVisualPartOnlineItemDataAsset", CosmeticKind.Part),
    ];

    /// <summary>Reads every cosmetic item, by net index.</summary>
    /// <exception cref="InvalidDataException">
    /// A cosmetic item or UI metadata item does not decode, two metadata items name one item differently, or the items break
    /// a rule of <see cref="Build"/>.
    /// </exception>
    public static ImmutableArray<CosmeticItem> Read(ItemSources sources)
    {
        Dictionary<long, string> displayNames = ReadDisplayNames(sources);
        Dictionary<string, CosmeticKind> kinds = sources.Registry.Assets
            .Select(asset => asset.ClassPath)
            .Distinct(StringComparer.Ordinal)
            .Select(classPath => (classPath, Kind: KindOf(sources, classPath)))
            .Where(entry => entry.Kind is not null)
            .ToDictionary(entry => entry.classPath, entry => entry.Kind!.Value, StringComparer.Ordinal);
        List<CosmeticAsset> assets = [];
        foreach (RegistryAsset asset in sources.Registry.Assets)
        {
            if (!kinds.TryGetValue(asset.ClassPath, out CosmeticKind kind) || asset.ObjectPath.StartsWith(DeveloperFolder, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            PropertyBag values = sources.ReadMainExport(asset);
            long assetId = values.Get("bOverrideItemAssetId", false) ? values.Get("OverrideItemAssetId", 0L)
                : values.Contains(PersistenceMember) ? sources.PersistenceId(sources.Package(asset), values) : 0;
            if (assetId != 0)
            {
                assets.Add(new CosmeticAsset(assetId, asset.AssetName, asset.ObjectPath, kind, values.Get<string[]>("Tags", []),
                    Query(values, "ItemsQuery"), Query(values, "DefaultItemQuery"), displayNames.GetValueOrDefault(assetId)));
            }
        }

        return Build(assets);
    }

    /// <summary>Resolves the items' queries against each other and orders them by asset id.</summary>
    /// <exception cref="InvalidDataException">
    /// Two items share an asset id, there are more than <see cref="CosmeticNetRegistry.MaxCount"/>, or a default item query
    /// does not match exactly one item among the item's children.
    /// </exception>
    internal static ImmutableArray<CosmeticItem> Build(IReadOnlyCollection<CosmeticAsset> assets)
    {
        if (assets.Count > CosmeticNetRegistry.MaxCount)
        {
            throw new InvalidDataException($"{assets.Count} cosmetic items do not fit the net registry's 16-bit indices");
        }

        CosmeticAsset[] ordered = [.. assets.OrderBy(asset => asset.AssetId)];
        if (ordered.Zip(ordered.Skip(1)).FirstOrDefault(pair => pair.First.AssetId == pair.Second.AssetId) is ({ } first, { } second))
        {
            throw new InvalidDataException($"The cosmetic items {first.TechnicalName} and {second.TechnicalName} share asset id {first.AssetId}");
        }

        CosmeticAsset[] walkOrder = [.. assets.OrderByDescending(asset => asset.ObjectPath, StringComparer.Ordinal)];
        ImmutableArray<CosmeticItem>.Builder rows = ImmutableArray.CreateBuilder<CosmeticItem>(ordered.Length);
        foreach (CosmeticAsset asset in ordered)
        {
            long[] children = [.. walkOrder.Where(child => asset.Items.Matches(child.Tags)).Select(child => child.AssetId)];
            long? defaultChild = null;
            if (!asset.Default.IsEmpty)
            {
                CosmeticAsset[] matched = [.. ordered.Where(child => asset.Default.Matches(child.Tags)).Take(2)];
                if (matched.Length != 1 || !children.Contains(matched[0].AssetId))
                {
                    string found = matched.Length switch
                    {
                        0 => "no item",
                        1 => $"{matched[0].TechnicalName}, which is not one of its children",
                        _ => "more than one item",
                    };
                    throw new InvalidDataException($"The default item query of {asset.TechnicalName} matches {found}");
                }

                defaultChild = matched[0].AssetId;
            }

            rows.Add(new CosmeticItem(asset.AssetId, asset.TechnicalName, asset.Kind, asset.Tags, children, defaultChild, asset.DisplayName));
        }

        return rows.MoveToImmutable();
    }

    // {asset id: display name} from the cosmetic UI metadata items that name a persistence asset with an asset id and hold a
    // non-empty display name.
    private static Dictionary<long, string> ReadDisplayNames(ItemSources sources)
    {
        StringTables tables = new(sources.Packages);
        Dictionary<long, string> names = [];
        foreach (RegistryAsset asset in sources.AssetsOf(UiMetaDataAssetClass))
        {
            if (sources.Packages.Load(asset.PackageName) is not { } package)
            {
                continue;
            }

            foreach (ZenExport export in package.Exports.Where(export => export.Class.Kind == PackageObjectKind.ScriptImport
                && sources.Packages.ScriptPath(export.Class) is { } classPath && s_metaDataItemClasses.Contains(classPath)))
            {
                PropertyBag values = PropertyReader.ReadPrefix(package, CookedPackage.StartOf(export), sources.ChainOf(new ExportRef(package, export)), out _);
                if (values.Get(PersistenceMember, new ObjectReference(0)) is not { IsNull: false } persistence
                    || sources.PersistenceIdOf(ItemSources.ImportedPackage(package, persistence)) is not { } assetId
                    || tables.Text(values.Get(DisplayNameMember, TextValue.Empty)) is not { } name)
                {
                    continue;
                }

                if (names.TryGetValue(assetId, out string? known) && known != name)
                {
                    throw new InvalidDataException($"{asset.PackageName}: the display name {name} of {assetId} differs from {known}");
                }

                names[assetId] = name;
            }
        }

        return names;
    }

    private static CosmeticKind? KindOf(ItemSources sources, string classPath) =>
        sources.Layouts.NameOf(classPath, "U") is { } scriptClass
            ? s_kinds.Where(entry => sources.Derives(scriptClass, entry.ScriptClass)).Select(entry => (CosmeticKind?)entry.Kind).FirstOrDefault()
            : null;

    private static GameplayTagQuery Query(PropertyBag values, string member) =>
        values.Contains(member) ? GameplayTagQuery.Of(values.Get<PropertyBag>(member)) : new GameplayTagQuery([], []);
}
