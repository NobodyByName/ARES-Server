using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.GameDataExtract.Enemies;

/// <summary>A socket of a skeleton or skeletal mesh.</summary>
/// <param name="Name">The socket name.</param>
/// <param name="Bone">The bone it is on.</param>
/// <param name="Transform">Its transform relative to the bone.</param>
internal sealed record SkeletalSocket(string Name, string Bone, Transform Transform);

/// <summary>Reads the sockets of a skeleton or skeletal mesh: its <c>USkeletalMeshSocket</c> subobjects.</summary>
internal static class SkeletalMeshSocketReader
{
    private const int NameSize = 8;
    private const int VectorSize = 24;

    private static readonly PackageObjectIndex s_socket = PackageObjectIndex.FromScriptPath(SkeletalMeshSocketMembers.ClassPath);

    /// <summary>The sockets of <paramref name="owner"/>, in export order.</summary>
    /// <exception cref="InvalidDataException">A socket does not decode, or stores no socket or bone name.</exception>
    public static IReadOnlyList<SkeletalSocket> Read(ExportRef owner) =>
        [.. owner.Package.ChildrenOf(owner.Export.Index).Where(export => export.Class == s_socket).Select(export => ReadSocket(owner.Package, export))];

    private static SkeletalSocket ReadSocket(CookedPackage package, ZenExport export)
    {
        string where = package.Header.ExportPath(export.Index);
        UnversionedHeader header = UnversionedHeader.Read(package.Data, CookedPackage.StartOf(export));
        int at = header.ValuesOffset;
        string? name = null;
        string? bone = null;
        Vector3D location = default;
        Rotator rotation = default;
        Vector3D scale = Vector3D.One;
        foreach (UnversionedMember member in header.Members)
        {
            switch (member.Index)
            {
                case SkeletalMeshSocketMembers.SocketName:
                    name = member.IsNonZero ? package.ReadName(at) : null;
                    at += member.IsNonZero ? NameSize : 0;
                    break;
                case SkeletalMeshSocketMembers.BoneName:
                    bone = member.IsNonZero ? package.ReadName(at) : null;
                    at += member.IsNonZero ? NameSize : 0;
                    break;
                case SkeletalMeshSocketMembers.RelativeLocation:
                    location = member.IsNonZero ? package.ReadVector(at) : default;
                    at += member.IsNonZero ? VectorSize : 0;
                    break;
                case SkeletalMeshSocketMembers.RelativeRotation:
                    rotation = member.IsNonZero ? package.ReadRotator(at) : default;
                    at += member.IsNonZero ? VectorSize : 0;
                    break;
                case SkeletalMeshSocketMembers.RelativeScale:
                    scale = member.IsNonZero ? package.ReadVector(at) : default;
                    at += member.IsNonZero ? VectorSize : 0;
                    break;
                case SkeletalMeshSocketMembers.ForceAlwaysAnimated:
                    at += member.IsNonZero ? sizeof(byte) : 0;
                    break;
                default:
                    throw new InvalidDataException($"Socket {where} has an unexpected member {member.Index}");
            }
        }

        if (CookedPackage.EndOf(export) - at != SkeletalMeshSocketMembers.NativeDataSize)
        {
            throw new InvalidDataException($"Socket {where} does not end where expected");
        }

        return name is not null && bone is not null
            ? new SkeletalSocket(name, bone, TransformMath.FromParts(location, rotation, scale))
            : throw new InvalidDataException($"Socket {where} stores no socket or bone name");
    }
}
