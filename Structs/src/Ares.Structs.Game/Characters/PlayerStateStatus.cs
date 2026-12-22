namespace Ares.Structs.Game.Characters;

/// <summary>
/// A raider's life state (<c>EPlayerStateStatus</c>), replicated on the character (<c>PlayerStatusVar</c>) and on the
/// player state (<c>PlayerStatus</c>).
/// </summary>
public enum PlayerStateStatus : byte
{
    /// <summary>Up and fighting.</summary>
    Alive = 0,

    /// <summary>Downed but not out: bleeding out until revived or dead.</summary>
    Dbno = 1,

    /// <summary>Crabbed.</summary>
    Crabbed = 2,

    /// <summary>Dead; the body stays in the raid.</summary>
    Dead = 3,

    /// <summary>Out of the round after dying.</summary>
    Defeated = 4,
}
