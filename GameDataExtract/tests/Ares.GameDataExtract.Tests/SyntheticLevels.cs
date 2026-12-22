using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using static Ares.GameDataExtract.Tests.PropertyBlocks;

namespace Ares.GameDataExtract.Tests;

/// <summary>Parts of made-up level packages: the world and its persistent level, placed actors' native data and components.</summary>
internal static class SyntheticLevels
{
    /// <summary>Index of the first export after <see cref="WorldAndLevel"/>.</summary>
    public const int FirstExport = 2;

    /// <summary>The outer of a placed actor.</summary>
    public static PackageObjectIndex PersistentLevel { get; } = PackageObjectIndex.FromExport(1);

    /// <summary>The exports a level package starts with.</summary>
    public static (string Name, PackageObjectIndex Outer, PackageObjectIndex Class, ulong PublicHash, byte[] Payload)[] WorldAndLevel { get; } =
    [
        ("Test", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(MapWorldClasses.World), 0, []),
        ("PersistentLevel", PackageObjectIndex.FromExport(0), PackageObjectIndex.FromScriptPath(MapWorldClasses.Level), 0, []),
    ];

    /// <summary>The export of imported package <paramref name="package"/> with public export hash number <paramref name="hash"/>.</summary>
    public static PackageObjectIndex Import(int package, int hash = 0) => new(((ulong)PackageObjectKind.PackageImport << 62) | ((ulong)package << 32) | (uint)hash);

    /// <summary>A stored object reference to export <paramref name="export"/> of the same package.</summary>
    public static byte[] ExportReference(int export) => BitConverter.GetBytes(export + 1);

    /// <summary>A stored object reference to import <paramref name="import"/>.</summary>
    public static byte[] ImportReference(int import) => BitConverter.GetBytes(-import - 1);

    /// <summary>The native data that closes a placed actor with <paramref name="label"/>.</summary>
    public static byte[] ActorTrailer(string label) =>
    [
        .. BitConverter.GetBytes(PlacedActorNativeData.FirstWord), .. BitConverter.GetBytes(PlacedActorNativeData.SecondWord), .. String(label),
        .. new byte[PlacedActorNativeData.TailSize],
    ];

    /// <summary>A component that stores only its relative location and rotation, whose scene part starts at <paramref name="scenePart"/>.</summary>
    public static byte[] SceneBlock(int scenePart, byte[] location, byte[] rotation) =>
    [
        .. Header(scenePart + SceneComponentMembers.RelativeLocation, scenePart + SceneComponentMembers.RelativeRotation), .. location, .. rotation,
        .. new byte[ComponentNativeData.HeadSize],
    ];
}
