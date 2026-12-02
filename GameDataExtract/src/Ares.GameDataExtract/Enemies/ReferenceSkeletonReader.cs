using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;

namespace Ares.GameDataExtract.Enemies;

/// <summary>A bone of a reference skeleton.</summary>
/// <param name="Name">The bone name.</param>
/// <param name="Parent">Index of its parent bone; -1 for the root.</param>
/// <param name="Pose">Its reference pose, relative to its parent bone (to the mesh for the root).</param>
internal readonly record struct SkeletonBone(string Name, int Parent, Transform Pose);

/// <summary>
/// Reads the reference skeleton of a skeletal mesh from the mesh's native data: the first block laid out as a reference
/// skeleton, which is the bone count, each bone's name and parent index (the root first, with parent -1, every other bone
/// after its parent), the same count of reference poses (a transform of ten doubles each: a unit rotation quaternion, a
/// translation and a scale), and the name-to-index map: the same count of names, each with its bone's index.
/// </summary>
internal static class ReferenceSkeletonReader
{
    private const int MaxBones = 1024;
    private const int BoneInfoSize = 12;
    private const int PoseSize = 80;
    private const int TranslationOffset = 32;
    private const int ScaleOffset = 56;
    private const int NameSize = 8;
    private const double UnitTolerance = 1e-3;

    /// <summary>The bones of the skeletal mesh in <paramref name="export"/>, by bone index.</summary>
    /// <exception cref="InvalidDataException">No block of the export is laid out as a reference skeleton.</exception>
    public static IReadOnlyList<SkeletonBone> Read(CookedPackage package, ZenExport export)
    {
        int start = CookedPackage.StartOf(export);
        int end = CookedPackage.EndOf(export);
        for (int at = start; at + sizeof(int) <= end; at++)
        {
            if (TryRead(package, at, end) is { } bones)
            {
                return bones;
            }
        }

        throw new InvalidDataException($"{package.Name}: the skeletal mesh holds no reference skeleton");
    }

    private static SkeletonBone[]? TryRead(CookedPackage package, int at, int end)
    {
        int count = package.ReadInt32(at);
        int poses = at + sizeof(int) + (count * BoneInfoSize);
        int map = poses + sizeof(int) + (count * PoseSize);
        if (count is < 1 or > MaxBones || map + sizeof(int) + (count * (NameSize + sizeof(int))) > end)
        {
            return null;
        }

        SkeletonBone[] bones = new SkeletonBone[count];
        for (int i = 0; i < count; i++)
        {
            int info = at + sizeof(int) + (i * BoneInfoSize);
            int parent = package.ReadInt32(info + NameSize);
            if (!package.IsName(info) || (i == 0 ? parent != -1 : parent < 0 || parent >= i))
            {
                return null;
            }

            bones[i] = new SkeletonBone(package.ReadName(info), parent, default);
        }

        if (package.ReadInt32(poses) != count || package.ReadInt32(map) != count)
        {
            return null;
        }

        for (int i = 0; i < count; i++)
        {
            int pose = poses + sizeof(int) + (i * PoseSize);
            double x = package.ReadDouble(pose);
            double y = package.ReadDouble(pose + 8);
            double z = package.ReadDouble(pose + 16);
            double w = package.ReadDouble(pose + 24);
            if (!double.IsFinite(x + y + z + w) || Math.Abs((x * x) + (y * y) + (z * z) + (w * w) - 1) > UnitTolerance)
            {
                return null;
            }

            bones[i] = bones[i] with { Pose = new Transform(new Quaternion(x, y, z, w), package.ReadVector(pose + TranslationOffset), package.ReadVector(pose + ScaleOffset)) };
        }

        HashSet<int> mapped = [];
        for (int i = 0; i < count; i++)
        {
            int entry = map + sizeof(int) + (i * (NameSize + sizeof(int)));
            int index = package.ReadInt32(entry + NameSize);
            if (!package.IsName(entry) || index < 0 || index >= count || !mapped.Add(index) || package.ReadName(entry) != bones[index].Name)
            {
                return null;
            }
        }

        return bones;
    }
}
