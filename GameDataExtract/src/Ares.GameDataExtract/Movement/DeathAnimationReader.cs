using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Scripts;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the death animation database (<see cref="MovementAssets.DeathAnimationDatabasePackage"/>, a
/// <c>UDeathAnimationsDataAsset</c>) against the script layouts: its branches with their consolidated criteria (the
/// cooked asset holds them, with each entry's animation indices, as its pre-save step computed them) and every animation
/// of its animation list, each with its play length and its horizontal root path at
/// <see cref="MovementAssets.AnimationSampleRate"/>. An animation whose root track the root reader does not support
/// keeps an empty root path.
/// </summary>
internal static class DeathAnimationReader
{
    private const string AssetClass = "UDeathAnimationsDataAsset";
    private const int DataTrailer = 4;
    private const string Branches = "DeathAnimationBranches";
    private const string Entries = "DeathAnimationEntries";
    private const string Animations = "AllAnimSequences";
    private const string Consolidated = "ConsolidatedCriterias";
    private const string CriterionEnum = "EDeathAssetCriteras";

    /// <summary>Reads the database.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="layouts">The script layouts.</param>
    /// <exception cref="InvalidDataException">The asset or an animation is missing or does not decode as expected.</exception>
    public static DeathAnimationTable Read(PackageCache packages, ScriptLayouts layouts)
    {
        CookedPackage package = MovementPackages.Load(packages, MovementAssets.DeathAnimationDatabasePackage);
        ZenExport export = MovementPackages.Named(package, MovementPackages.ShortName(MovementAssets.DeathAnimationDatabasePackage));
        PropertyBag asset = PropertyReader.ReadExport(package, export, layouts.Schemas().Of(AssetClass), DataTrailer);
        string[] sequences =
        [
            .. asset.Get<object[]>(Animations, []).Select((reference, index) =>
                MovementPackages.ImportedPackage(package, (ObjectReference)reference, $"{Animations}[{index}]")
                ?? throw new InvalidDataException($"{package.Name}: {Animations}[{index}] is null")),
        ];
        if (sequences.Length == 0)
        {
            throw new InvalidDataException($"{package.Name}: no death animations");
        }

        EnumValues enums = new(layouts, package.Name);
        DeathAnimationBranch[] branches =
        [
            .. Bags(asset, Branches).Select(branch => new DeathAnimationBranch(
                branch.Get("Name", CookedPackage.NoneName),
                [
                    .. Bags(branch, Entries).Select(entry => new DeathAnimationEntry(
                        entry.Get("Name", CookedPackage.NoneName),
                        [.. entry.Get<object[]>("AnimSequenceIndices", []).Select(index => Index((int)index, sequences.Length, package.Name))],
                        Criteria(entry.Get<PropertyBag?>(Consolidated, null), enums),
                        enums.Of<DeathCriterion>(entry, "RequiredEntryCriterias", CriterionEnum))),
                ],
                Criteria(branch.Get<PropertyBag?>(Consolidated, null), enums),
                enums.Of<DeathCriterion>(branch, "RequiredCriteriasArray", CriterionEnum))),
        ];
        if (branches.Length == 0 || branches.Any(branch => branch.Entries.Count == 0))
        {
            throw new InvalidDataException($"{package.Name}: a death animation branch has no entries");
        }

        return new DeathAnimationTable(branches, [.. sequences.Select(sequence => Clip(packages, sequence))]);
    }

    private static DeathAnimationClip Clip(PackageCache packages, string sequence)
    {
        CookedPackage animation = MovementPackages.Load(packages, sequence);
        string name = MovementPackages.ShortName(sequence);
        ZenExport export = MovementPackages.Named(animation, name);
        IReadOnlyList<BranchWindow> windows = BranchWindowReader.Read(animation, export, MovementAssets.BranchTagExportPrefix, MovementAssets.BranchTagStateIndex);
        ReadOnlySpan<byte> bytes = MovementPackages.Bytes(animation, export);
        IReadOnlyList<RootPoint> root;
        try
        {
            root = RootTrackReader.ReadHorizontalPath(bytes, MovementAssets.AnimationSampleRate);
        }
        catch (InvalidDataException)
        {
            root = [];
        }

        const double Step = 1.0 / MovementAssets.AnimationSampleRate;
        float length = RootTrackReader.PlayLength(bytes, MovementAssets.AnimationSampleRate, root.Count > 1 ? (root.Count - 1) * Step : null, Step);
        return new DeathAnimationClip(name, MovementAssets.AnimationSampleRate, SingleRounding.ToSingle(length),
            [.. root.Select(point => new HeavyLandingRootPoint(SingleRounding.ToSingle(point.Right), SingleRounding.ToSingle(point.Forward)))],
            [.. windows.Select(window => new DeathAnimationWindow(window.State, SingleRounding.ToSingle(window.Start), SingleRounding.ToSingle(window.End)))]);
    }

    private static DeathCriteria Criteria(PropertyBag? criteria, EnumValues enums) => criteria is null
        ? DeathCriteria.None
        : new DeathCriteria(
            enums.Of<CharacterStance>(criteria, "Stances", "ECharacterStance"),
            enums.Of<LocoMode>(criteria, "LocoModes", "ELocoMode"),
            enums.Of<DeathMoveDirection>(criteria, "MoveDirections", "EMoveDirection"),
            [.. criteria.Get<object[]>("ActualBoneNames", []).Cast<string>()],
            enums.Of<DeathHitDirection>(criteria, "HitDirections", "EHitDirection"),
            [.. criteria.Get<string[]>("WeaponTags", [])],
            [.. criteria.Get<string[]>("DamageType", [])],
            SingleRounding.ToSingle(criteria.Get("MinDamage", 0.0)));

    private static IEnumerable<PropertyBag> Bags(PropertyBag bag, string member) => bag.Get<object[]>(member, []).Cast<PropertyBag>();

    /// <summary>Enum arrays, which a cooked block stores as entry names, as values of the matching enum.</summary>
    private sealed class EnumValues(ScriptLayouts layouts, string package)
    {
        public TEnum[] Of<TEnum>(PropertyBag bag, string member, string scriptEnum)
            where TEnum : struct, Enum
        {
            ScriptEnumDefinition definition = layouts.Enum(scriptEnum);
            return
            [
                .. bag.Get<object[]>(member, []).Cast<string>().Select(name =>
                {
                    string entry = name[(name.LastIndexOf(':') + 1)..];
                    int index = definition.Names.ToList().IndexOf(entry);
                    TEnum value = index >= 0 ? (TEnum)Enum.ToObject(typeof(TEnum), definition.Values[index]) : default;
                    return index >= 0 && Enum.IsDefined(value)
                        ? value
                        : throw new InvalidDataException($"{package}: {member} holds {name}, not a known {scriptEnum} entry");
                }),
            ];
        }
    }

    private static int Index(int index, int count, string package) =>
        index >= 0 && index < count ? index : throw new InvalidDataException($"{package}: animation index {index} outside the {count} animations");
}
