namespace Ares.Raid.Transport;

/// <summary>What an unreliable bunch carries. The raid log names the kinds that could not be sent.</summary>
public enum UnreliableContent
{
    /// <summary>The state of an ARC.</summary>
    ArcFrame,

    /// <summary>The state of another player's character.</summary>
    CharacterFrame,

    /// <summary>The movement of a flare.</summary>
    FlareFrame,

    /// <summary>The movement of a missile.</summary>
    MissileFrame,

    /// <summary>The movement of an item in the world.</summary>
    PickupFrame,

    /// <summary>The movement of an object that raiders carry in their hands, after one let go of it.</summary>
    CarryableFrame,

    /// <summary>A bullet or its impact.</summary>
    BulletEffect,

    /// <summary>The gameplay cues of hits on the player.</summary>
    HitCues,

    /// <summary>The health attributes of a downed player.</summary>
    HealthAttributes,

    /// <summary>The player's stamina.</summary>
    Stamina,

    /// <summary>The raid's world time.</summary>
    WorldTime,

    /// <summary>A call on the player's controller.</summary>
    ControllerCall,
}
