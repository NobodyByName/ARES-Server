using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the bodies of the ARCs that walk on legs, which are the classes with the component that chooses a gait. Its bodies
/// are the ones of its mesh's physics asset that are not kinematic, with the joints between them; its feet are the bones the
/// tag config marks as feet. Any other class gets no walker.
/// </summary>
internal sealed class ArcWalkerReader
{
    private const string GaitsClass = "/Script/Angelscript.MLTickableMultiPolicyComponentAS";
    private const string PhysicsAssetClass = "/Script/Engine.PhysicsAsset";
    private const string BodyClass = "/Script/Engine.SkeletalBodySetup";
    private const string JointClass = "/Script/Engine.PhysicsConstraintTemplate";
    private const string FootTag = "ML.Observed.Foot";

    // Engine values: a body that physics does not move, and the ways a joint's axis can move.
    private const byte Kinematic = 1;
    private const byte Limited = 1;
    private const byte Locked = 2;
    private const double DefaultLimit = 45;

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcWalkerReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
    }

    /// <summary>The walkers among <paramref name="arcs"/>, ordered by class path (ordinal).</summary>
    /// <exception cref="InvalidDataException">A walker's data does not decode or is of a kind that is not known.</exception>
    public ImmutableArray<ArcWalker> Read(IEnumerable<ArchetypeClass> arcs) =>
    [
        .. from arc in arcs.Select(arc => arc.Class).Order(StringComparer.Ordinal)
           let classExport = _blueprints.Export(arc)
           where _blueprints.Template(classExport, GaitsClass) is not null
           select new ArcWalker(arc, Bodies(arc, classExport)),
    ];

    private List<ArcWalkerBody> Bodies(string arc, ExportRef classExport)
    {
        (ExportRef tagConfig, ExportRef mesh) = _blueprints.StyleAssets(_blueprints.StyleClass(classExport)) ?? throw new InvalidDataException($"{arc} walks but has no skeletal mesh");
        IReadOnlyList<SkeletonBone> skeleton = ReferenceSkeletonReader.Read(mesh.Package, mesh.Export);
        ILookup<string, string> tags = StyleTagConfigReader.Read(tagConfig.Package, tagConfig.Export).PartTags.SelectMany(part => part.Value, (part, tag) => (part.Key, tag))
            .ToLookup(entry => entry.Key, entry => entry.tag, StringComparer.Ordinal);
        CookedPackage asset = PhysicsAsset(mesh);
        HashSet<string> simulated =
        [
            .. Exports(asset, BodyClass).Select(export => PropertyReader.ReadPrefix(asset, CookedPackage.StartOf(export), PhysicsAssetStructs.SkeletalBodySetup, out _))
            .Where(body => body.Get<byte>("PhysicsType", 0) != Kinematic).Select(body => body.Get<string>("BoneName")),
        ];
        Dictionary<string, PropertyBag> joints = [];
        foreach (ZenExport export in Exports(asset, JointClass))
        {
            PropertyBag joint = PropertyReader.ReadPrefix(asset, CookedPackage.StartOf(export), PhysicsAssetStructs.ConstraintTemplate, out _).Get<PropertyBag>("DefaultInstance");
            string child = joint.Get<string>("ConstraintBone1");
            if (simulated.Contains(child) && simulated.Contains(joint.Get<string>("ConstraintBone2")) && !joints.TryAdd(child, joint))
            {
                throw new InvalidDataException($"{asset.Name}: {child} hangs from two joints");
            }
        }

        // Bones come after their parents, so bodies do too.
        List<ArcWalkerBody> bodies = [];
        for (int bone = 0; bone < skeleton.Count; bone++)
        {
            if (simulated.Contains(skeleton[bone].Name))
            {
                bodies.Add(Body(asset, skeleton, tags, bone, joints.GetValueOrDefault(skeleton[bone].Name)));
            }
        }

        return bodies.Count == simulated.Count && bodies.Count(body => body.Joint is null) == 1
            ? bodies
            : throw new InvalidDataException($"{asset.Name}: the bodies do not hang together");
    }

    private static ArcWalkerBody Body(CookedPackage asset, IReadOnlyList<SkeletonBone> skeleton, ILookup<string, string> tags, int bone, PropertyBag? joint)
    {
        string name = skeleton[bone].Name;
        int[] feet = [.. Enumerable.Range(0, skeleton.Count).Where(index => skeleton[index].Parent == bone && tags[skeleton[index].Name].Contains(FootTag))];
        if (feet.Length > 1)
        {
            throw new InvalidDataException($"{asset.Name}: the body {name} has {feet.Length} feet");
        }

        Vector3D? foot = feet.Length == 1 ? skeleton[feet[0]].Pose.Translation : null;
        if (joint is null)
        {
            return new ArcWalkerBody(bone, name, null, Quaternion.Identity, foot);
        }

        int parent = Enumerable.Range(0, skeleton.Count).First(index => skeleton[index].Name == joint.Get<string>("ConstraintBone2"));
        return new ArcWalkerBody(bone, name, Joint(asset, joint, parent), Relative(skeleton, bone, parent).Rotation, foot);
    }

    private static ArcWalkerJoint Joint(CookedPackage asset, PropertyBag joint, int parent)
    {
        PropertyBag profile = joint.Get<PropertyBag>("ProfileInstance");
        PropertyBag cone = profile.Get<PropertyBag>("ConeLimit");
        PropertyBag twist = profile.Get<PropertyBag>("TwistLimit");
        return new ArcWalkerJoint(parent, Frame(1), Frame(2), Limit(cone, "Swing1"), Limit(cone, "Swing2"), Limit(twist, "Twist"));

        double Limit(PropertyBag limits, string axis) => limits.Get<byte>($"{axis}Motion", 0) switch
        {
            Limited => ArcDamageModelReader.Number(limits, $"{axis}LimitDegrees", DefaultLimit),
            Locked => 0,
            _ => throw new InvalidDataException($"{asset.Name}: the joint {joint.Get<string>("JointName")} moves freely"),
        };

        ArcJointFrame Frame(int end) => new(joint.Get($"Pos{end}", default(Vector3D)), joint.Get($"PriAxis{end}", new Vector3D(1, 0, 0)), joint.Get($"SecAxis{end}", new Vector3D(0, 1, 0)));
    }

    /// <summary>Where a bone is in the space of a bone above it, in the reference pose.</summary>
    private static Transform Relative(IReadOnlyList<SkeletonBone> skeleton, int bone, int above)
    {
        Transform pose = skeleton[bone].Pose;
        for (int parent = skeleton[bone].Parent; parent != above; parent = skeleton[parent].Parent)
        {
            if (parent < 0)
            {
                throw new InvalidDataException($"The bone {skeleton[bone].Name} does not hang from {skeleton[above].Name}");
            }

            pose = TransformMath.Compose(pose, skeleton[parent].Pose);
        }

        return pose;
    }

    private CookedPackage PhysicsAsset(ExportRef mesh)
    {
        CookedPackage[] assets = [.. mesh.Package.Header.ImportedPackageNames.Where(name => name.StartsWith("/Game/", StringComparison.Ordinal)).Select(_sources.Packages.Load)
            .OfType<CookedPackage>().Where(package => Exports(package, PhysicsAssetClass).Any())];
        return assets.Length == 1 ? assets[0] : throw new InvalidDataException($"{mesh.Path} has {assets.Length} physics assets");
    }

    private IEnumerable<ZenExport> Exports(CookedPackage package, string scriptClass) => package.Exports.Where(export => _sources.Packages.ScriptPath(export.Class) == scriptClass);
}
