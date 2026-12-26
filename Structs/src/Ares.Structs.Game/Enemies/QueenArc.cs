using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// What the Queen is: a giant on six legs with armour around its core and a head that turns on its body. Unlike the smaller
/// walking ARCs it tells clients where its feet are (<see cref="ArcFeet"/>), and they work out its legs themselves.
/// </summary>
public static class QueenArc
{
    /// <summary>The body, which holds the Queen's life.</summary>
    public const int FramePartId = 0;

    /// <summary>The head, which sits on the body.</summary>
    public const int HeadPartId = 1;

    /// <summary>The core, which is searched once the Queen is dead.</summary>
    public const int CorePartId = 2;

    /// <summary>The capability id of its stomp.</summary>
    public const byte StompCapabilityId = 1;

    /// <summary>
    /// The capability id of the shockwave it lets out at who is close.
    /// </summary>
    public const byte ShockwaveCapabilityId = 2;

    /// <summary>
    /// The capability id of the shockwave it lets out without a ground target (<c>SmartObjectShockwave</c>), used to shake off
    /// players standing on top of it.
    /// </summary>
    public const byte SmartObjectShockwaveCapabilityId = 7;

    /// <summary>Slot of its head (<see cref="ArcPartPoses"/>).</summary>
    public const int PartPosesSlot = 2;

    /// <summary>Slot of its feet (<see cref="ArcFeet"/>).</summary>
    public const int FeetSlot = 6;

    /// <summary>Slot of its transform, whose descriptor (<see cref="TransformDescriptorId"/>) starts with the fields of <see cref="ArcTransform"/>.</summary>
    public const int TransformSlot = 7;

    /// <summary>Descriptor of its transform variable.</summary>
    public const int TransformDescriptorId = 110;

    /// <summary>Slot of its steps (<see cref="ArcStepCycle"/>).</summary>
    public const int StepCycleSlot = 8;

    /// <summary>The blackboard of a giant walking ARC, which the Matriarch has too. It has no debris list (-1).</summary>
    internal static ArcBlackboard Blackboard { get; } = new(14, 20, TransformSlot, 4, 9, 0, -1, 1, 0,
    [
        new PendulumVariable(0, 0, 26, ArcDamageTable.VeryLargeDescriptorId, []),
        new PendulumVariable(1, 26, 5, ArcTurretAim.DescriptorId, []),
        new PendulumVariable(PartPosesSlot, 31, 11, ArcPartPoses.DescriptorId, []),
        new PendulumVariable(3, 42, 2, 30, []),
        new PendulumVariable(4, 44, 1, ArcAiState.DescriptorId, []),
        new PendulumVariable(5, 45, 1, 25, []),
        new PendulumVariable(FeetSlot, 46, 2, ArcFeet.DescriptorId, []),
        new PendulumVariable(TransformSlot, 48, 1, TransformDescriptorId, []),
        new PendulumVariable(StepCycleSlot, 49, 1, ArcStepCycle.DescriptorId, []),
        new PendulumVariable(9, 50, 1, ArcCombatRecord.DescriptorId, []),
        new PendulumVariable(10, 51, 1, 33, []),
    ]);

    /// <summary>The Queen.</summary>
    public static ArcClass Class { get; } = new(
        "queen",
        new ArchetypeClass("/Game/Pioneer/Enemies/MintType/Peppermint/C_Peppermint.C_Peppermint_C", "/Game/Pioneer/Enemies/MintType/Peppermint/C_Peppermint.Default__C_Peppermint_C"),
        "DA_EnemyType_Peppermint",
        Blackboard,
        ArcAttributeSets.ThreePartSets,
        30000,
        new Dictionary<string, TurretStates>(StringComparer.Ordinal) { [QueenGrenades.StateMachineClass] = QueenGrenades.States })
    {
        GroundAgent = GroundAgents.Giant,
        PartPosesSlot = PartPosesSlot,
        Feet = new ArcFeetSlots(FeetSlot, StepCycleSlot, [57, 24, 35, 68, 79, 46]),
        HeadPartId = HeadPartId,
        SearchedPart = ("Core", CorePartId),
        Shockwaves =
        [
            new ArcAbility(ShockwaveCapabilityId, LeaperArc.ShockwaveStates),
            new ArcAbility(SmartObjectShockwaveCapabilityId, LeaperArc.ShockwaveStates),
        ],
        // Its state machine numbers its states like that of a shockwave.
        Stomp = new ArcAbility(StompCapabilityId, LeaperArc.ShockwaveStates),
        OneAttackAtATime = true,
        // Of each leg the upper and the lower half and the armor on both.
        OtherSearchedParts = [21, 24, 29, 31, 32, 35, 40, 42, 43, 46, 51, 53, 54, 57, 62, 64, 65, 68, 73, 75, 76, 79, 84, 86],
    };
}

/// <summary>The rain of grenades the Queen lobs from the launcher on its head: its capability and its state machine.</summary>
public static class QueenGrenades
{
    /// <summary>The launcher's capability id.</summary>
    public const byte CapabilityId = 6;

    /// <summary>Class path of its state machine.</summary>
    public const string StateMachineClass = "/Game/Pioneer/Enemies/Shared/Capabilities/Grenade_Rain/CSM_SharedBoss_Grenade_Rain.CSM_SharedBoss_Grenade_Rain_C";

    /// <summary>
    /// The states of its state machine, which has the same turret twice: for few targets, and for many. The turret can wind up
    /// in three states, two of them for a gun that sweeps; it takes the third, which comes last, when neither is for it.
    /// </summary>
    public static TurretStates States { get; } = Turret(33, windup: 72, ready: 37, shot: 53, wait: 29, patternEnd: 41, cooldown: 42, idle: 22) with
    {
        Crowded = Turret(45, windup: 52, ready: 50, shot: 69, wait: 1, patternEnd: 60, cooldown: 46, idle: 51),
    };

    // A rain cut short winds down like a whole one.
    private static TurretStates Turret(byte turret, byte windup, byte ready, byte shot, byte wait, byte patternEnd, byte cooldown, byte idle) => new(
        Windup: new CapabilityStatePath([turret, windup]),
        Ready: new CapabilityStatePath([turret, ready]),
        Shot: new CapabilityStatePath([turret, shot]),
        Wait: new CapabilityStatePath([turret, wait]),
        PatternEnd: new CapabilityStatePath([turret, patternEnd]),
        Cooldown: new CapabilityStatePath([turret, cooldown]),
        Idle: new CapabilityStatePath([turret, idle]),
        Interrupted: new CapabilityStatePath([turret, cooldown]));
}
