using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the vault definition sets (<see cref="MovementAssets.VaultPackages"/>, <see cref="MovementAssetSchemas.VaultDefinitionsDataAsset"/>)
/// and their animations: each definition's root path (cooked root positions every sample step) joins its sequence, and
/// each sequence's play length comes from its export. Members a definition does not store take the script defaults
/// (play rates 1, <see cref="MovementAssets.DefaultVaultSampleSeconds"/>, <see cref="MovementAssets.DefaultVaultEntrySeconds"/>).
/// </summary>
internal static class VaultReader
{
    private const double SampleTolerance = 1e-4;
    private static readonly string[] s_tables = ["FallToVaultDefinitions", "InAirVaultDefinitions", "VaultDefinitions"];

    // The jump-off definitions of a set (VaultJumpOffClip order), whose animations its animation list holds too.
    private static readonly string[] s_jumpOffs =
        ["JumpOffBackwards", "JumpOffLeft", "JumpOffRight", "JumpOffDown", "SpringJumpOffForwards", "SpringJumpOffBackwards", "SpringJumpOffDown"];

    // The gameplay tags of the jump windows.
    private static readonly Dictionary<string, (VaultJumpKind Kind, VaultJumpPhase Phase)> s_windowTags = new(StringComparer.Ordinal)
    {
        ["Animation.Pendulum.VaultJumpOff.BufferWindow"] = (VaultJumpKind.JumpOff, VaultJumpPhase.Press),
        ["Animation.Pendulum.VaultJumpOff.TransitionWindow"] = (VaultJumpKind.JumpOff, VaultJumpPhase.Leave),
        ["Animation.Pendulum.VaultSpring.BufferWindow"] = (VaultJumpKind.Spring, VaultJumpPhase.Press),
        ["Animation.Pendulum.VaultSpring.TransitionWindow"] = (VaultJumpKind.Spring, VaultJumpPhase.Leave),
        ["Animation.Pendulum.VaultSpringBackwards.BufferWindow"] = (VaultJumpKind.SpringBackwards, VaultJumpPhase.Press),
        ["Animation.Pendulum.VaultSpringBackwards.TransitionWindow"] = (VaultJumpKind.SpringBackwards, VaultJumpPhase.Leave),
    };

    // A jump-off leaves its root path where this curve of its animation passes the threshold.
    private const string WarpCurve = "Warp_TranslationHorizontal";
    private const float WarpedShare = 0.99f;

    // The transient state a jump-off animation raises when ground movement may take over.
    private const byte ExitState = 3;

    /// <summary>The sets in <see cref="MovementAssets.VaultPackages"/> order.</summary>
    /// <exception cref="InvalidDataException">An asset or an animation does not have the expected layout, or two definitions disagree on a root path.</exception>
    public static IReadOnlyList<VaultDefinitionSet> Read(PackageCache packages)
    {
        Dictionary<string, RootPath> paths = new(StringComparer.Ordinal);
        SetRows[] sets = [.. MovementAssets.VaultPackages.Select(path => Asset(MovementPackages.Load(packages, path), paths))];
        Dictionary<string, VaultSequence> sequences = Sequences(packages, paths);
        return [.. sets.Select(set => Set(packages, set, sequences))];
    }

    private static SetRows Asset(CookedPackage package, Dictionary<string, RootPath> paths)
    {
        ZenExport export = MovementPackages.OnlyExport(package);
        PropertyBag asset = PropertyReader.ReadPrefix(package, CookedPackage.StartOf(export), MovementAssetSchemas.VaultDefinitionsDataAsset, out bool complete);
        if (complete)
        {
            throw new InvalidDataException($"{package.Name}: the vault definitions do not store their sequence list");
        }

        HeightRow[][] tables =
        [
            .. s_tables.Select(table => Bags(asset, table).Select(vertical => new HeightRow(
                VerticalName(vertical),
                vertical.Get("Height", 0.0),
                [.. Bags(vertical, "Speeds").Select(speed => SpeedRowOf(package, speed, paths))])).ToArray()),
        ];
        // The animation list holds one entry per index the definitions refer to.
        int sequences = tables.SelectMany(table => table).SelectMany(row => row.Speeds).SelectMany(speed => new[] { speed.Over.SequenceIndex, speed.Onto.SequenceIndex })
            .Concat(s_jumpOffs.Select(member => asset.Get(member, Empty()).Get("SequenceIndex", -1)))
            .DefaultIfEmpty(-1).Max() + 1;
        ClipDefinition[] jumpOffs = [.. s_jumpOffs.Select(member => Definition(package, asset.Get(member, Empty()), paths)).OfType<ClipDefinition>()];
        return jumpOffs.Length == 0 || jumpOffs.Length == s_jumpOffs.Length
            ? new SetRows(asset.Get("Settings", new PropertyBag(MovementAssetSchemas.VaultDefinitionSettings, [])).Get("GlobalPlayRate", 1.0), tables, sequences, jumpOffs)
            : throw new InvalidDataException($"{package.Name}: {jumpOffs.Length} of {s_jumpOffs.Length} jump-offs");
    }

    private static VaultDefinitionSet Set(PackageCache packages, SetRows set, Dictionary<string, VaultSequence> sequences)
    {
        VaultHeightDefinition[][] tables =
        [
            .. set.Tables.Select(table => table.Select(row => new VaultHeightDefinition(row.Name, row.Height,
                [.. row.Speeds.Select(speed => new VaultSpeedDefinition(speed.Speed, Clip(speed.Over, sequences), Clip(speed.Onto, sequences)))])).ToArray()),
        ];
        return new VaultDefinitionSet(set.GlobalPlayRate, tables[0], tables[1], tables[2], set.SequenceCount,
            [.. set.JumpOffs.Select(clip => JumpOff(packages, clip, sequences))]);
    }

    /// <summary>A jump-off: where its animation leaves the root path (the first whole frame past the warp) and where it lets ground movement take over.</summary>
    private static VaultJumpOff JumpOff(PackageCache packages, ClipDefinition definition, Dictionary<string, VaultSequence> sequences)
    {
        CookedPackage package = MovementPackages.Load(packages, definition.Sequence);
        ZenExport export = MovementPackages.Named(package, MovementPackages.ShortName(definition.Sequence));
        VaultClip clip = Clip(definition, sequences);
        FloatCurveReader warp = FloatCurveReader.Read(package, export, WarpCurve)
            ?? throw new InvalidDataException($"{package.Name}: no {WarpCurve} curve");
        float? launch = Enumerable.Range(0, (int)(clip.Sequence.Length * MovementAssets.AnimationSampleRate) + 1)
            .Select(frame => frame / (float)MovementAssets.AnimationSampleRate)
            .Where(seconds => warp.At(seconds) > WarpedShare)
            .Cast<float?>().FirstOrDefault();
        float? exit = BranchWindowReader.Read(package, export, MovementAssets.BranchTagExportPrefix, MovementAssets.BranchTagStateIndex)
            .Where(window => window.State == ExitState)
            .Select(window => (float?)window.Start).FirstOrDefault();
        return launch is { } from && exit is { } until
            ? new VaultJumpOff(clip, SingleRounding.ToSingle(from), SingleRounding.ToSingle(until))
            : throw new InvalidDataException($"{package.Name}: a jump-off without a launch or an exit");
    }

    /// <summary>The windows of an animation that let the character jump off.</summary>
    private static VaultJumpWindow[] JumpWindows(CookedPackage package, ZenExport export) =>
    [
        .. TagWindowReader.Read(package, export)
            .Where(window => s_windowTags.ContainsKey(window.Tag))
            .Select(window => new VaultJumpWindow(s_windowTags[window.Tag].Kind, s_windowTags[window.Tag].Phase, SingleRounding.ToSingle(window.Start),
                SingleRounding.ToSingle(window.End)))
            .OrderBy(window => window.Start).ThenBy(window => window.Kind).ThenBy(window => window.Phase),
    ];

    /// <summary>The over and onto clips of one speed row.</summary>
    private static SpeedRow SpeedRowOf(CookedPackage package, PropertyBag speed, Dictionary<string, RootPath> paths)
    {
        ClipDefinition? over = Definition(package, speed.Get("VaultOver", Empty()), paths);
        ClipDefinition? onto = Definition(package, speed.Get("VaultOnTo", Empty()), paths);
        return over is null || onto is null
            ? throw new InvalidDataException($"{package.Name}: a speed row without both clips")
            : new SpeedRow(speed.Get("Speed", 0.0), over, onto);
    }

    /// <summary>One vault definition; its root path joins its sequence's. Null when the definition names no sequence.</summary>
    private static ClipDefinition? Definition(CookedPackage package, PropertyBag definition, Dictionary<string, RootPath> paths)
    {
        if (MovementPackages.ImportedPackage(package, definition.Get("Sequence", new ObjectReference(0)), "a vault sequence") is not { } sequence)
        {
            return null;
        }

        PropertyBag matching = definition.Get("DistanceMatchingRuntimeData", new PropertyBag(MovementAssetSchemas.RootMotionDistanceMatchingRuntimeData, []));
        float[][] points =
        [
            .. Bags(matching, "PositionAtTimes").Select(point =>
            {
                Vector3D position = point.Get("Position", default(Vector3D));
                return new[] { (float)position.X, (float)position.Y, (float)position.Z, point.Get("Time", 0f) };
            }),
        ];
        float step = matching.Get("SampleFreq", MovementAssets.DefaultVaultSampleSeconds);
        if (points.Where((point, k) => Math.Abs(point[3] - (k * (double)step)) > SampleTolerance).Any())
        {
            throw new InvalidDataException($"{sequence}: the root path is not sampled every {step} s");
        }

        RootPath? known = paths.GetValueOrDefault(sequence);
        if (known is { Points.Length: > 0 } && points.Length > 0 && (!SamePoints(known.Points, points) || !known.SampleSeconds.Equals(step)))
        {
            throw new InvalidDataException($"{sequence}: definitions disagree on its root path");
        }

        if (known is null || (points.Length > 0 && known.Points.Length == 0))
        {
            paths[sequence] = new RootPath(step, points);
        }

        byte matched = definition.Get("RootMotionAnimMatchingType", (byte)0);
        if (matched > 1 || (matched == 1 && points.Length == 0))
        {
            throw new InvalidDataException($"{sequence}: distance matching without a root path");
        }

        return new ClipDefinition(
            sequence,
            definition.Get("AssetPlayRate", 1.0),
            definition.Get("bKeepDirection", false),
            definition.Get("bStepUp", false),
            matched == 1,
            matching.Get("MaxAllowedEntryTimeFromOnGround", MovementAssets.DefaultVaultEntrySeconds),
            matching.Get("MaxAllowedEntryTime", MovementAssets.DefaultVaultEntrySeconds),
            definition.Get("SequenceIndex", 0));
    }

    /// <summary>The sequences with their play lengths, by package path.</summary>
    private static Dictionary<string, VaultSequence> Sequences(PackageCache packages, Dictionary<string, RootPath> paths)
    {
        Dictionary<string, VaultSequence> sequences = new(StringComparer.Ordinal);
        foreach ((string path, RootPath root) in paths.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            CookedPackage package = MovementPackages.Load(packages, path);
            string name = MovementPackages.ShortName(path);
            ZenExport export = MovementPackages.Named(package, name);
            double? last = root.Points.Length > 0 ? root.Points[^1][3] : null;
            float length = RootTrackReader.PlayLength(MovementPackages.Bytes(package, export), MovementAssets.AnimationSampleRate, last, root.SampleSeconds);
            sequences[path] = new VaultSequence(name, SingleRounding.ToSingle(length), SingleRounding.ToSingle(root.SampleSeconds),
                [.. root.Points.Select(point => new VaultPathPoint(SingleRounding.ToSingle(point[0]), SingleRounding.ToSingle(point[1]), SingleRounding.ToSingle(point[2])))],
                JumpWindows(package, export));
        }

        return sequences;
    }

    private static VaultClip Clip(ClipDefinition clip, Dictionary<string, VaultSequence> sequences)
    {
        return new VaultClip(sequences[clip.Sequence], clip.PlayRate, clip.KeepDirection, clip.StepUp, clip.DistanceMatching,
            SingleRounding.ToSingle(clip.MaxEntrySecondsFromGround), SingleRounding.ToSingle(clip.MaxEntrySeconds), clip.SequenceIndex);
    }

    /// <summary>A vertical row's name; a row marked as zero is named <c>None</c>.</summary>
    private static string VerticalName(PropertyBag vertical) => vertical.Get("Name", "") is { Length: > 0 } name ? name : CookedPackage.NoneName;

    private static IEnumerable<PropertyBag> Bags(PropertyBag bag, string member) => bag.Get(member, Array.Empty<object>()).Cast<PropertyBag>();

    private static bool SamePoints(float[][] left, float[][] right) =>
        left.Length == right.Length && left.Zip(right).All(pair => pair.First.SequenceEqual(pair.Second));

    private static PropertyBag Empty() => new(MovementAssetSchemas.VaultDefinition, []);

    /// <summary>A vault definition set before its sequences are read.</summary>
    private sealed record SetRows(double GlobalPlayRate, HeightRow[][] Tables, int SequenceCount, ClipDefinition[] JumpOffs);

    /// <summary>A vertical row before its sequences are read.</summary>
    private sealed record HeightRow(string Name, double Height, SpeedRow[] Speeds);

    /// <summary>A speed row before its sequences are read.</summary>
    private sealed record SpeedRow(double Speed, ClipDefinition Over, ClipDefinition Onto);

    /// <summary>A sequence's root path: points (X, Y, Z, time) every <paramref name="SampleSeconds"/>.</summary>
    private sealed record RootPath(float SampleSeconds, float[][] Points);

    /// <summary>A vault definition before its sequence is read.</summary>
    private sealed record ClipDefinition(
        string Sequence,
        double PlayRate,
        bool KeepDirection,
        bool StepUp,
        bool DistanceMatching,
        float MaxEntrySecondsFromGround,
        float MaxEntrySeconds,
        int SequenceIndex);
}
