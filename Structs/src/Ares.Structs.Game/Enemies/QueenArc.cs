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
        new Dictionary<string, TurretStates>(StringComparer.Ordinal))
    {
        GroundAgent = GroundAgents.Giant,
        PartPosesSlot = PartPosesSlot,
        Feet = new ArcFeetSlots(FeetSlot, StepCycleSlot, [57, 24, 35, 68, 79, 46]),
        HeadPartId = HeadPartId,
        SearchedPart = ("Core", CorePartId),
        // Of each leg the upper and the lower half and the armor on both.
        OtherSearchedParts = [21, 24, 29, 31, 32, 35, 40, 42, 43, 46, 51, 53, 54, 57, 62, 64, 65, 68, 73, 75, 76, 79, 84, 86],
    };
}
