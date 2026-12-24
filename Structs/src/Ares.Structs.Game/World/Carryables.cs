using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// An object raiders carry in their hands (<c>ACarryableBase</c>): a fuel cell, a field crate. The raider names the object
/// (<see cref="Courier"/>) and the object the raider, and clients attach it to the hands themselves. While nobody carries
/// it, clients move it to the root transform of its <see cref="TransformComponent"/>.
/// </summary>
public static class Carryables
{
    /// <summary>Class whose replication layout an object uses.</summary>
    public const string ActorClass = ClassPaths.CarryableBase;

    /// <summary>Name of the component that names who carries the object.</summary>
    public const string CarryComponent = "CarryableComponent";

    /// <summary>Class of that component.</summary>
    public const string CarryComponentClass = ClassPaths.CarryableComponent;

    /// <summary>Name of the component that says where the object is.</summary>
    public const string TransformComponent = "StateInterpolatorComponent";

    /// <summary>Class of that component.</summary>
    public const string TransformComponentClass = ClassPaths.EmbarkActorTransformInterpolatorComponent;

    /// <summary>Name of the interaction that picks the object up, for everybody.</summary>
    public const string CarryInteraction = "CarryInteraction";

    /// <summary>Name of the interaction that puts it down, for the raider who carries it.</summary>
    public const string DropInteraction = "DropInteraction";

    /// <summary>Class of the interactions.</summary>
    public const string InteractionClass = ClassPaths.StandardInteractionComponent;

    /// <summary>Who may use an interaction (<c>EInteractionAccess</c>), as replication needs it.</summary>
    public static EnumDefinition InteractionAccess { get; } = new(EnumPaths.EInteractionAccess, 8,
        ["Everyone", "InSquadOnly", "NotSelfAndInSquadOnly", "NotInSquadOnlyOrDead", "AllowedById", "DisallowedById", "SelfOnly", "OnlyWhenDead"]);

    /// <summary>Name of the mesh the interactions are attached to.</summary>
    public const string Mesh = "Mesh";

    /// <summary>Class of the mesh.</summary>
    public const string MeshClass = ClassPaths.StaticMeshComponent;

    /// <summary>Name of the raider's component that names what they carry.</summary>
    public const string Courier = "CourierComponent";

    /// <summary>Class of that component.</summary>
    public const string CourierClass = ClassPaths.CourierComponent;

    /// <summary>
    /// The call that a raider lets go: clients take the object out of the hands before the server says where it is. Its
    /// number counts the raider's pickups and drops, and clients leave out one they had.
    /// </summary>
    public const string BeginDrop = FunctionNames.MulticastBeginPredictiveDrop;

    /// <summary>Collision an object replicates (<c>MyRepCollisionEnabled</c>): query and physics.</summary>
    public const ulong CollisionEnabled = 3;

    /// <summary>How long a raider lines up before the object is in their hands, in seconds (<c>AlignmentTime</c>).</summary>
    public const double AlignmentSeconds = 0.5;

    /// <summary>Speed an object leaves the hands with, in cm/s (<c>BaseThrowVelocity</c>), on top of the raider's own.</summary>
    public const double ThrowSpeed = 100;

    /// <summary>Its share when the raider crouches (<c>CrouchThrowMultiplier</c>).</summary>
    public const double CrouchedThrowShare = 0.5;

    /// <summary>How far up a raider throws at most, in degrees (<c>MaxVerticalThrowAngleUp</c>).</summary>
    public const double HighestThrow = 70;

    /// <summary>How far down a raider throws at most, in degrees (<c>MaxVerticalThrowAngleDown</c>).</summary>
    public const double LowestThrow = 5;

    /// <summary>
    /// Where a standing raider holds an object, ahead of, to the right of and above their feet (<c>CourierHoldOffset</c>, which
    /// is relative to the character's mesh: its Y axis points ahead and its X axis to the left).
    /// </summary>
    public static HoldOffset Standing { get; } = new(32, 17.6, 120);

    /// <summary>Where a crouching raider holds it (<c>CourierCrouchHoldOffset</c>).</summary>
    public static HoldOffset Crouching { get; } = new(32, 17.6, 70);

    /// <summary>A place relative to a raider's feet and heading, in centimetres.</summary>
    /// <param name="Forward">Ahead.</param>
    /// <param name="Right">To the right.</param>
    /// <param name="Up">Above the feet.</param>
    public readonly record struct HoldOffset(double Forward, double Right, double Up);
}
