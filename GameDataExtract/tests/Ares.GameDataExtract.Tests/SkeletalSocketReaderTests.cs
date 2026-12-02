using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.GameDataExtract.Tests;

/// <summary>The sockets of a skeleton, which place an ARC weapon's muzzles.</summary>
public sealed class SkeletalSocketReaderTests
{
    // Names after the package path and the export names (the skeleton and two sockets).
    private const int SocketName = 4;
    private const int BoneName = 5;

    private static readonly PackageObjectIndex s_socket = PackageObjectIndex.FromScriptPath(SkeletalMeshSocketMembers.ClassPath);

    [Fact]
    public void Sockets_give_their_bone_and_relative_transform()
    {
        // Members 0-2 (one header fragment: last, 3 values), then members 0-3 (last, 4 values).
        byte[] located = [0x00, 0x07, .. Name(SocketName), .. Name(BoneName), .. Doubles(59, 0, -19), 0, 0, 0, 0];
        byte[] rotated = [0x00, 0x09, .. Name(SocketName), .. Name(BoneName), .. Doubles(10, 0, 0), .. Doubles(0, 90, 0), 0, 0, 0, 0];
        CookedPackage package = Package(located, rotated);

        IReadOnlyList<SkeletalSocket> sockets = SkeletalMeshSocketReader.Read(new ExportRef(package, package.Exports[0]));

        Assert.Equal(2, sockets.Count);
        Assert.Equal(("Weapon_Muzzle_Socket", "Weapon_01"), (sockets[0].Name, sockets[0].Bone));
        Assert.Equal(new Transform(Quaternion.Identity, new Vector3D(59, 0, -19), Vector3D.One), sockets[0].Transform);
        Assert.Equal(new Vector3D(10, 0, 0), sockets[1].Transform.Translation);
        Assert.Equal(Math.Sqrt(0.5), sockets[1].Transform.Rotation.W, 1e-12);
    }

    [Fact]
    public void A_socket_without_a_bone_or_with_extra_bytes_is_refused()
    {
        // Members 0 and 2: skip 0, 1 value, then skip 1, last, 1 value.
        byte[] boneless = [0x00, 0x02, 0x01, 0x03, .. Name(SocketName), .. Doubles(1, 2, 3), 0, 0, 0, 0];
        byte[] longer = [0x00, 0x07, .. Name(SocketName), .. Name(BoneName), .. Doubles(1, 2, 3), 0, 0, 0, 0, 0];
        byte[] valid = [0x00, 0x07, .. Name(SocketName), .. Name(BoneName), .. Doubles(1, 2, 3), 0, 0, 0, 0];
        foreach (byte[] payload in new[] { boneless, longer })
        {
            CookedPackage package = Package(valid, payload);
            Assert.Throws<InvalidDataException>(() => SkeletalMeshSocketReader.Read(new ExportRef(package, package.Exports[0])));
        }
    }

    private static CookedPackage Package(byte[] first, byte[] second) => CookedPackage.Parse(SyntheticArchives.Package("/Game/Skeleton",
        [
            ("Skeleton", PackageObjectIndex.Null, PackageObjectIndex.Null, 0, new byte[4]),
            ("Socket0", PackageObjectIndex.FromExport(0), s_socket, 0, first),
            ("Socket1", PackageObjectIndex.FromExport(0), s_socket, 0, second),
        ],
        extraNames: ["Weapon_Muzzle_Socket", "Weapon_01"]));

    private static byte[] Name(int index) => [.. BitConverter.GetBytes(index), .. BitConverter.GetBytes(0)];

    private static byte[] Doubles(params double[] values) => [.. values.SelectMany(BitConverter.GetBytes)];
}
