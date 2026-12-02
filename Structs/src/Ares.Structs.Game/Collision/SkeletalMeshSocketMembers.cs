namespace Ares.Structs.Game.Collision;

/// <summary>
/// Members of a <c>USkeletalMeshSocket</c> subobject of a skeleton or skeletal mesh (a named point on a bone components
/// can attach to).
/// </summary>
public static class SkeletalMeshSocketMembers
{
    /// <summary>Script path of the class.</summary>
    public const string ClassPath = "/Script/Engine.SkeletalMeshSocket";

    /// <summary><c>SocketName</c>: name (8 bytes).</summary>
    public const int SocketName = 0;

    /// <summary><c>BoneName</c>: name (8 bytes).</summary>
    public const int BoneName = 1;

    /// <summary><c>RelativeLocation</c>: vector of three doubles, relative to the bone.</summary>
    public const int RelativeLocation = 2;

    /// <summary><c>RelativeRotation</c>: rotator of three doubles, relative to the bone.</summary>
    public const int RelativeRotation = 3;

    /// <summary><c>RelativeScale</c>: vector of three doubles.</summary>
    public const int RelativeScale = 4;

    /// <summary><c>bForceAlwaysAnimated</c>: bool.</summary>
    public const int ForceAlwaysAnimated = 5;

    /// <summary>Bytes of native data after a socket's properties.</summary>
    public const int NativeDataSize = 4;
}
