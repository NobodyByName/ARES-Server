namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Fields and flags of the inventory state (<see cref="InventoryStateFields"/>) that hold the spread
/// (<c>FPendulumDispersion</c>) and the recoil (<c>FRecoilState</c>) of the item in hand. Only the character's own client
/// gets them.
/// </summary>
public static class WeaponHandlingFields
{
    /// <summary>Field of the spread (<c>Current</c>), up to <see cref="MostSpread"/>.</summary>
    public const int SpreadField = 4;

    /// <summary>Field of the spread shots added (<c>FireDispersionTotal</c>), up to <see cref="MostSpread"/>.</summary>
    public const int FireSpreadField = 5;

    /// <summary>Field of how far the pattern of a shot's spread has got (<c>FireGainSampleCurrent</c>), up to <see cref="MostCurveTime"/>.</summary>
    public const int FireGainTimeField = 6;

    /// <summary>Field of the spread moving adds (<c>VelDispersionCurrent</c>), up to <see cref="MostVelocitySpread"/>.</summary>
    public const int VelocitySpreadField = 7;

    /// <summary>First of the three fields of how far the character aims (<c>ZoomBlend</c>), 0 to 1: from, to and now.</summary>
    public const int ZoomBlendField = 8;

    /// <summary>First of the three fields of the spread at rest (<c>BaseAmount</c>), up to <see cref="MostBaseSpread"/>: from, to and now.</summary>
    public const int BaseSpreadField = 11;

    /// <summary>
    /// First of the three fields of the ratio of the spread shots add while aiming (<c>ZoomFireDispersionMultiplier</c>), up
    /// to <see cref="MostRatio"/>: from, to and now.
    /// </summary>
    public const int ZoomFireRatioField = 17;

    /// <summary>First of the three fields of the ratio of the spread at rest while aiming (<c>ZoomScale</c>), up to <see cref="MostRatio"/>: from, to and now.</summary>
    public const int ZoomScaleField = 20;

    /// <summary>Field of the recoil's timer in seconds (<c>RecoilTimer</c>), up to <see cref="MostRecoilTimer"/>.</summary>
    public const int RecoilTimerField = 23;

    /// <summary>Field of the upward recoil (<c>CurrentRecoilPitch</c>), <see cref="MostRecoil"/> either way; the shown one follows (<c>LerpedRecoilPitch</c>).</summary>
    public const int RecoilPitchField = 24;

    /// <summary>Field of the sideways recoil (<c>CurrentRecoilYaw</c>), <see cref="MostRecoil"/> either way; the shown one follows (<c>LerpedRecoilYaw</c>).</summary>
    public const int RecoilYawField = 26;

    /// <summary>Field of how far the curve of the upward recoil has got (<c>PitchCurveCurrentTime</c>), up to <see cref="MostCurveTime"/>.</summary>
    public const int PitchCurveTimeField = 28;

    /// <summary>Field of how far the curve of the sideways recoil has got (<c>YawCurveCurrentTime</c>), up to <see cref="MostCurveTime"/>.</summary>
    public const int YawCurveTimeField = 29;

    /// <summary>Field of where the sideways swing is (<c>WhereIsYawOnTheSineCurve</c>), half a turn either way in radians.</summary>
    public const int YawSwingField = 30;

    /// <summary>Field of where the upward swing is (<c>WhereIsPitchOnTheSineCurve</c>), half a turn either way in radians.</summary>
    public const int PitchSwingField = 31;

    /// <summary>Field of when the spread of the latest shots began to go away (<c>FireTimestamp</c>), a spread timestamp.</summary>
    public const int FireTimestampField = 34;

    /// <summary>Field of when the latest shot was fired (<c>PopTimestamp</c>), a spread timestamp.</summary>
    public const int PopTimestampField = 35;

    /// <summary>Field of when the character last started or stopped aiming (<c>ZoomDispersionTimestamp</c>), a spread timestamp.</summary>
    public const int ZoomTimestampField = 36;

    /// <summary>Field of when the spread at rest last got another target (<c>BlendTimestamp</c>), a spread timestamp.</summary>
    public const int BlendTimestampField = 37;

    /// <summary>Field of the weapon's mod version the spread knows (<c>LastModVersion</c>).</summary>
    public const int ModVersionField = 38;

    /// <summary>Field of the <see cref="SpreadState"/> (<c>State</c>).</summary>
    public const int StateField = 59;

    /// <summary>Field of the network id of the weapon whose spread it is (<c>LastWeapon</c>); 0 for any other item.</summary>
    public const int WeaponField = 65;

    /// <summary>Flag set from a shot until its spread begins to go away (<c>bPendingFireTimestamp</c>).</summary>
    public const ulong FirePendingFlag = 1UL << 2;

    /// <summary>Flag set once shots swing within a range instead of following the recoil curves (<c>bProceduralRecoilEnabled</c>).</summary>
    public const ulong SwingingFlag = 1UL << 8;

    /// <summary>Flag set when the recoil goes away by itself (<c>bCanRecover</c>).</summary>
    public const ulong RecoversFlag = 1UL << 9;

    /// <summary>Flag set after a tick without a shot (<c>bWasDecayingRecoil</c>).</summary>
    public const ulong RecoveringFlag = 1UL << 10;

    /// <summary>Flag set while the recoil waits to go away (<c>bDelayDecay</c>).</summary>
    public const ulong RecoveryDelayedFlag = 1UL << 11;

    /// <summary>Every flag of the spread and the recoil.</summary>
    public const ulong Flags = FirePendingFlag | SwingingFlag | RecoversFlag | RecoveringFlag | RecoveryDelayedFlag;

    /// <summary>What a spread timestamp field holds for time 0.</summary>
    public const long TimestampBias = 1000;

    /// <summary>The largest spread its fields hold.</summary>
    public const double MostSpread = 100;

    /// <summary>The largest spread at rest its fields hold.</summary>
    public const double MostBaseSpread = 60;

    /// <summary>The largest spread of moving its field holds.</summary>
    public const double MostVelocitySpread = 20;

    /// <summary>The largest ratio its fields hold.</summary>
    public const double MostRatio = 10;

    /// <summary>The latest time on a curve its fields hold.</summary>
    public const double MostCurveTime = 200;

    /// <summary>The longest time the recoil's timer holds, in seconds.</summary>
    public const double MostRecoilTimer = 10;

    /// <summary>The largest recoil its fields hold, in degrees.</summary>
    public const double MostRecoil = 180;
}
