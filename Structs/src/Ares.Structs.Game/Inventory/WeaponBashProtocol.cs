namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The bash of a gun in hand: its fields of the plain weapon node (<see cref="FirearmNodes.Plain"/>), its control, and the
/// literals of the client's bash (<c>UPendulumWeaponNodeData.UpdateMeleeBash</c>). The values that differ between guns are in
/// the game data (<see cref="MeleeAttackDefinition"/>).
/// </summary>
public static class WeaponBashProtocol
{
    /// <summary>Weapon state field holding which way the bash goes (<c>BashAimDirection</c>).</summary>
    public const int DirectionField = 0;

    // The two times follow from the order in which the client's node class declares them, as the only two times of the node; no
    // node that sets them has confirmed which is which.

    /// <summary>Weapon state field holding when the latest bash started (<c>LastBashTimeStamp</c>, biased like the other times); derived.</summary>
    public const int StartTimeField = 11;

    /// <summary>Weapon state field holding when a bash last hit something (<c>LastBashHitTimeStamp</c>, biased like the other times); derived.</summary>
    public const int HitTimeField = 12;

    /// <summary>Weapon state field holding what the bash is doing (<c>BashAttackPhase</c>, <see cref="MeleeAttackPhase"/>).</summary>
    public const int PhaseField = 39;

    /// <summary>The value of the two times before there is one.</summary>
    public const long NoTime = -1;

    // The two bits follow from the order in which the client's input class declares its flags, between the known ones; no input
    // that sets them has confirmed them.

    /// <summary>Weapon input flag: the control of the skill of the item in hand is held (<c>bActivateSkillDown</c>); derived.</summary>
    public const int SkillDownBit = WeaponProtocol.ReloadOldBit + 1;

    /// <summary>Weapon input flag: that control was held on the previous input (<c>bActivateSkillDownOld</c>); derived.</summary>
    public const int SkillOldBit = SkillDownBit + 1;

    /// <summary>Height above the character's centre where the bash starts, in centimetres.</summary>
    public const double OriginHeight = 50;

    /// <summary>How far the bash reaches, in centimetres.</summary>
    public const double Reach = 150;

    /// <summary>Lowest pitch of the aim the bash follows, in degrees.</summary>
    public const double MinimumPitch = -80;

    /// <summary>Highest pitch of the aim the bash follows, in degrees.</summary>
    public const double MaximumPitch = 70;
}
