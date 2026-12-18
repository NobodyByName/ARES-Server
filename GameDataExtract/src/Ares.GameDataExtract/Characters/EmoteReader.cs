using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.Characters;

namespace Ares.GameDataExtract.Characters;

/// <summary>
/// Reads the emote table (<see cref="EmoteTable"/>): every asset of the asset registry whose script class is (or derives
/// from) the emote data asset class and that has a non-zero asset id, ordered by technical name (ordinal); the default
/// lists of the raider character class's emote component (its class default's <c>EmoteComponent</c> over its
/// archetypes); and the default emote of each action slot of the character expression tree's first wheel (the root's
/// first wheel slot, its default wheel, the wheel's action slots in order). Members an emote's data asset does not store
/// take the script's defaults (<see cref="EmoteDefaults"/>).
/// </summary>
internal static class EmoteReader
{
    private const string EmoteScript = "UEmoteDataAsset";
    private const string ExpressionRootScript = "UCharacterExpressionTreeRootItem";
    private const string DefaultEmotesMember = "DefaultEmotes";
    private const string DefaultSelfieEmotesMember = "DefaultSelfieEmotes";
    private const string FirstWheelSlotMember = "CharacterExpressionWheelSlotAsset_01";
    private const string WheelMember = "DefaultItem";
    private const string ActionSlotsMember = "EmoteSlots";
    private const string DefaultExpressionMember = "DefaultExpression";
    private const string PersistenceMember = "PersistenceDataAsset";
    private const string AnimationMember = "AnimationData";

    // The emote data asset members read, which its script's chain must declare: a renamed member would otherwise read as
    // its default.
    private static readonly string[] s_members =
    [
        "EmoteType", "GameplayCue", "EmoteEffect", "bSyncedEmote", "HighestAllowedLocoMode", "bAllowInCrouch", "bBlockShooting",
        "bHasDuration", "Duration", "bCanBeCanceled", "DialogueTag", "DialogueDelay", "bAlwaysLoud", "bAlwaysSubtle", AnimationMember,
    ];

    /// <summary>Reads the emotes and the default lists of the character class <paramref name="characterClass"/>.</summary>
    /// <exception cref="InvalidDataException">
    /// An emote or expression asset does not decode, the character class has no emote component, a default list names an
    /// object that is not an emote with an asset id, or the game has more than one expression tree root.
    /// </exception>
    public static EmoteTable Read(ItemSources sources, string characterClass)
    {
        IReadOnlyList<string> declared = [.. sources.Layouts.ReflectedChain(EmoteScript, out _).Select(member => member.Name)];
        if (s_members.FirstOrDefault(member => !declared.Contains(member)) is { } missing)
        {
            throw new InvalidDataException($"The script class chain of {EmoteScript} has no member {missing}");
        }

        HashSet<string> emoteClasses = ClassesOf(sources, EmoteScript);
        List<(RegistryAsset Asset, EmoteDefinition Emote)> read =
        [
            .. from asset in sources.Registry.Assets
            where emoteClasses.Contains(asset.ClassPath)
            let package = sources.Package(asset)
            let values = sources.ReadMainExport(asset)
            let assetId = values.Get("bOverrideItemAssetId", false) ? values.Get("OverrideItemAssetId", 0L)
                : values.Contains(PersistenceMember) ? sources.PersistenceId(package, values) : 0
            where assetId != 0
            select (asset, Definition(asset, assetId, values, (block, member) => ObjectPath(sources, package, block, member))),
        ];

        Dictionary<string, long> byPath = Index(read.Select(entry => (entry.Asset.ObjectPath, entry.Emote.AssetId)));
        Dictionary<string, long> byPackage = Index(read.Select(entry => (entry.Asset.PackageName, entry.Emote.AssetId)));
        ArcBlueprints blueprints = new(sources);
        ExportRef component = blueprints.Component(blueprints.Export(characterClass), EmoteProtocol.ComponentName)
            ?? throw new InvalidDataException($"{characterClass} has no {EmoteProtocol.ComponentName}");
        PropertyBag componentValues = sources.Defaults.Resolve(component);
        return new EmoteTable(
            characterClass,
            [.. read.Select(entry => entry.Emote).OrderBy(emote => emote.TechnicalName, StringComparer.Ordinal)],
            DefaultList(componentValues.Get<object[]>(DefaultEmotesMember, []), byPath, DefaultEmotesMember),
            DefaultList(componentValues.Get<object[]>(DefaultSelfieEmotesMember, []), byPath, DefaultSelfieEmotesMember),
            DefaultWheel(sources, byPackage));
    }

    /// <summary>
    /// The emote that the data asset <paramref name="asset"/> with values <paramref name="values"/> describes;
    /// <paramref name="objectPath"/> gives the object path an object member of a block refers to, or null when unset.
    /// </summary>
    /// <exception cref="InvalidDataException">A member holds a value of another type, or an unknown locomotion mode.</exception>
    internal static EmoteDefinition Definition(RegistryAsset asset, long assetId, PropertyBag values, Func<PropertyBag, string, string?> objectPath)
    {
        PropertyBag? animation = values.Get<PropertyBag?>(AnimationMember, null);
        byte locoMode = values.Get("HighestAllowedLocoMode", (byte)EmoteDefaults.HighestAllowedLocoMode);
        return new EmoteDefinition(
            assetId,
            asset.AssetName,
            asset.ObjectPath,
            values.Get<string[]>("Tags", []),
            Tag(values, "EmoteType"),
            new EmoteAnimation(
                animation is null ? null : objectPath(animation, "Enter"),
                animation is null ? null : objectPath(animation, "Loop"),
                animation is null ? null : objectPath(animation, "AnimSequence"),
                animation is null ? null : Tag(animation, "AnimTag"),
                animation?.Get("bLooping", EmoteDefaults.Looping) ?? EmoteDefaults.Looping,
                animation?.Get("bIsFullbody", EmoteDefaults.Fullbody) ?? EmoteDefaults.Fullbody),
            Enum.IsDefined((EmoteLocoMode)locoMode) ? (EmoteLocoMode)locoMode : throw new InvalidDataException($"{asset.ObjectPath}: unknown locomotion mode {locoMode}"),
            values.Get("bAllowInCrouch", EmoteDefaults.AllowInCrouch),
            values.Get("bSyncedEmote", EmoteDefaults.Synced),
            values.Get("bBlockShooting", EmoteDefaults.BlockShooting),
            values.Get("bHasDuration", EmoteDefaults.HasDuration),
            Number(values, "Duration", EmoteDefaults.Duration),
            values.Get("bCanBeCanceled", EmoteDefaults.CanBeCanceled),
            Tag(values, "GameplayCue"),
            objectPath(values, "EmoteEffect"),
            Tag(values, "DialogueTag"),
            Number(values, "DialogueDelay", EmoteDefaults.DialogueDelay),
            values.Get("bAlwaysLoud", EmoteDefaults.AlwaysLoud),
            values.Get("bAlwaysSubtle", EmoteDefaults.AlwaysSubtle));
    }

    /// <summary>The asset ids of the emotes a list of soft object paths names, in list order.</summary>
    /// <param name="paths">The stored list.</param>
    /// <param name="byPath">Asset ids of the emotes by object path.</param>
    /// <param name="member">The list member, for the error.</param>
    /// <exception cref="InvalidDataException">An entry is not a path to an emote with an asset id.</exception>
    internal static long[] DefaultList(IEnumerable<object> paths, IReadOnlyDictionary<string, long> byPath, string member) =>
    [
        .. paths.Select(value => value is SoftObjectPath path && byPath.TryGetValue(path.Path, out long assetId) ? assetId
            : throw new InvalidDataException($"{member} names {(value as SoftObjectPath)?.Path ?? value.ToString()}, which is not an emote with an asset id")),
    ];

    // The default emote of each action slot of the first wheel, or none without an expression tree root.
    private static long?[] DefaultWheel(ItemSources sources, Dictionary<string, long> emotesByPackage)
    {
        HashSet<string> rootClasses = ClassesOf(sources, ExpressionRootScript);
        RegistryAsset[] roots = [.. sources.Registry.Assets.Where(asset => rootClasses.Contains(asset.ClassPath)).Take(2)];
        switch (roots.Length)
        {
            case 0:
                return [];
            case > 1:
                throw new InvalidDataException($"The game has more than one character expression tree root ({roots[0].ObjectPath}, {roots[1].ObjectPath})");
        }

        ILookup<string, RegistryAsset> byPackage = sources.Registry.Assets.ToLookup(asset => asset.PackageName, StringComparer.Ordinal);
        (CookedPackage Package, PropertyBag Values) wheelSlot = Referenced(sources, byPackage, Read(sources, roots[0]), FirstWheelSlotMember);
        (CookedPackage Package, PropertyBag Values) wheel = Referenced(sources, byPackage, wheelSlot, WheelMember);
        return
        [
            .. wheel.Values.Get<object[]>(ActionSlotsMember, []).Select(slot =>
            {
                (CookedPackage Package, PropertyBag Values) action = Read(sources, AssetIn(byPackage, ItemSources.ImportedPackage(wheel.Package, (ObjectReference)slot)));
                if (action.Values.Get(DefaultExpressionMember, new ObjectReference(0)) is not { IsNull: false } emote)
                {
                    return (long?)null;
                }

                string package = ItemSources.ImportedPackage(action.Package, emote);
                return emotesByPackage.TryGetValue(package, out long assetId) ? assetId
                    : throw new InvalidDataException($"{action.Package.Name}: {DefaultExpressionMember} names {package}, which is not an emote with an asset id");
            }),
        ];
    }

    private static (CookedPackage Package, PropertyBag Values) Referenced(
        ItemSources sources, ILookup<string, RegistryAsset> byPackage, (CookedPackage Package, PropertyBag Values) holder, string member) =>
        Read(sources, AssetIn(byPackage, ItemSources.ImportedPackage(holder.Package, holder.Values.Get<ObjectReference>(member))));

    private static (CookedPackage Package, PropertyBag Values) Read(ItemSources sources, RegistryAsset asset) => (sources.Package(asset), sources.ReadMainExport(asset));

    private static RegistryAsset AssetIn(ILookup<string, RegistryAsset> byPackage, string package) =>
        byPackage[package].ToArray() is [{ } asset] ? asset : throw new InvalidDataException($"The asset registry does not list one asset in {package}");

    // The registry's class paths whose script class is, or derives from, the script class.
    private static HashSet<string> ClassesOf(ItemSources sources, string scriptClass) =>
    [
        .. sources.Registry.Assets.Select(asset => asset.ClassPath).Distinct(StringComparer.Ordinal)
            .Where(classPath => sources.Layouts.NameOf(classPath, "U") is { } name && sources.Derives(name, scriptClass)),
    ];

    private static Dictionary<string, long> Index(IEnumerable<(string Key, long AssetId)> entries)
    {
        Dictionary<string, long> index = new(StringComparer.Ordinal);
        foreach ((string key, long assetId) in entries)
        {
            if (!index.TryAdd(key, assetId))
            {
                throw new InvalidDataException($"Two emotes are in {key}");
            }
        }

        return index;
    }

    // The object path, or script class path, an object member of a block of the package refers to; null when unset.
    private static string? ObjectPath(ItemSources sources, CookedPackage package, PropertyBag values, string member)
    {
        ObjectReference reference = values.Get(member, new ObjectReference(0));
        if (reference.IsNull)
        {
            return null;
        }

        return sources.Packages.Reference(package, reference.Value)?.Path
            ?? sources.Packages.ScriptPath(package.Header.Imports[-reference.Value - 1])
            ?? throw new InvalidDataException($"{package.Name}: {member} refers to an object that cannot be resolved");
    }

    private static string? Tag(PropertyBag values, string member) => values.Get<PropertyBag?>(member, null) is { } tag ? LootAssets.Tag(tag) : null;

    private static double Number(PropertyBag values, string member, double fallback) => values.Get<object?>(member, null) switch
    {
        null => fallback,
        double value => value,
        float value => value,
        { } other => throw new InvalidDataException($"{EmoteScript}.{member} holds a {other.GetType().Name}, not a number"),
    };
}
