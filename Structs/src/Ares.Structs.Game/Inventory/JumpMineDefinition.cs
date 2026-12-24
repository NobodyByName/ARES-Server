using System.Text.Json.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// An item a raider puts down as a mine that jumps at who comes near (an item class below <c>UDeployableItem</c> whose
/// actor checks how fast its targets move and jumps).
/// </summary>
/// <param name="TechnicalName">Name of the item data asset (<see cref="ItemDefinition.TechnicalName"/>).</param>
/// <param name="ItemClass">Class path of the item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ActorClass">Class path of the mine that is put down (<c>DeployableActorClass</c>).</param>
/// <param name="HoldDuration">Seconds the use button is held before the mine is down (<c>DeploymentTime</c>); 0 when it is put down at once.</param>
/// <param name="Cooldown">Seconds between two mines (<c>CooldownAfterDeploy</c>).</param>
/// <param name="ConsumedOnUse">Whether a mine put down is taken from the stack (<c>bConsumedOnUse</c>).</param>
/// <param name="WalkOnPrimaryUse">Whether the raider can only walk during the hold (<c>bWalkOnPrimaryUse</c>).</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether the raider cannot sprint during the hold (<c>bBlockSprintDuringPrimaryUse</c>).</param>
/// <param name="Placement">Where it can be put down.</param>
/// <param name="Trigger">When it goes off.</param>
/// <param name="Burst">What it does then.</param>
public sealed record JumpMineDefinition(
    string TechnicalName,
    string ItemClass,
    string ActorClass,
    double HoldDuration,
    double Cooldown,
    bool ConsumedOnUse,
    bool WalkOnPrimaryUse,
    bool BlockSprintDuringPrimaryUse,
    DeployPlacementRules Placement,
    JumpMineTrigger Trigger,
    JumpMineBurst Burst);

/// <summary>When a mine goes off, and how it jumps before it does.</summary>
/// <param name="ArmDelay">Seconds from being put down until it is armed.</param>
/// <param name="Radius">The sphere around it that it watches, in centimetres.</param>
/// <param name="Speed">Slowest speed it notices, in cm/s (<c>SpeedThreshold</c>).</param>
/// <param name="JumpDelay">Seconds from noticing somebody until it jumps.</param>
/// <param name="JumpSpeed">Speed of the jump away from the surface it stands on, in cm/s (<c>Server_Force</c>, whatever its mass).</param>
/// <param name="Fuse">Seconds from the jump until it bursts, if it hits nothing before.</param>
/// <param name="Health">Damage that breaks it (<c>MaxHealth</c>).</param>
/// <param name="FriendlyFire">Whether the squad of its owner can break it (<c>bFriendlyFire</c>).</param>
public sealed record JumpMineTrigger(
    double ArmDelay,
    double Radius,
    double Speed,
    double JumpDelay,
    double JumpSpeed,
    double Fuse,
    double Health,
    bool FriendlyFire)
{
    /// <summary>Seconds the interact button is held to disarm a mine, which its script sets for all of them.</summary>
    public const double DisarmDuration = 2;
}

/// <summary>What a mine does when it bursts; each part is null when it does nothing of the kind.</summary>
/// <param name="Blast">What it applies to those around it.</param>
/// <param name="Push">How it pushes those around it.</param>
/// <param name="Leaves">Class path of what it leaves behind, such as a cloud of gas (<c>Server_WorldItemToSpawn</c>).</param>
public sealed record JumpMineBurst(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] JumpMineBlast? Blast = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] JumpMinePush? Push = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Leaves = null);

/// <summary>The blast of a mine (<c>UDamageWorldItemComponent</c>).</summary>
/// <param name="Area">The sphere it reaches.</param>
/// <param name="HurtsOwner">Whether it reaches who put the mine down (<c>bServer_CanDamageInstigator</c>).</param>
/// <param name="Effects">Class paths of the effects it applies in place of the usual damage effect, in stored order.</param>
/// <param name="Damage">Its damage; null for a mine that only stuns.</param>
public sealed record JumpMineBlast(
    BlastArea Area,
    bool HurtsOwner,
    IReadOnlyList<string> Effects,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] ArcAttackDamage? Damage = null);

/// <summary>The push of a mine (<c>URadialForceWorldItemComponent</c>).</summary>
/// <param name="Force">Its strength (<c>ForceMagnitude</c>).</param>
/// <param name="Reach">The class of its reach (<c>RadiusMagnitude</c>).</param>
/// <param name="Weakens">Whether it weakens with the distance (<c>FalloffType</c>).</param>
public sealed record JumpMinePush(ForceMagnitude Force, ForceMagnitude Reach, bool Weakens);
