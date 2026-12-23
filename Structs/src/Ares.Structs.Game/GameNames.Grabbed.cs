namespace Ares.Structs.Game;

/// <summary>The game names of a raider a Tick holds on to.</summary>
public static partial class GameNames
{
    /// <summary>Gameplay effect classes of a raider a Tick holds on to, by class path.</summary>
    public static class GrabbedEffects
    {
        /// <summary>The slow.</summary>
        public const string Slow = "/Game/Pioneer/Enemies/Tick/Shared/Capabilities/GE_TickGrabSlow.GE_TickGrabSlow_C";

        /// <summary>The bites.</summary>
        public const string Damage = "/Game/Pioneer/Enemies/Tick/Shared/Capabilities/GE_Tick_Damage.GE_Tick_Damage_C";

        /// <summary>What the raider cannot do meanwhile.</summary>
        public const string Block = "/Game/Pioneer/Enemies/Tick/Shared/Capabilities/GE_TickGrabEffect.GE_TickGrabEffect_C";

        /// <summary>The time after a hold in which no other one starts.</summary>
        public const string Release = "/Game/Pioneer/Enemies/Tick/Shared/Capabilities/GE_TickGrabRelease.GE_TickGrabRelease_C";
    }

    /// <summary>Gameplay tags of a raider a Tick holds on to, by tag name.</summary>
    public static class GrabbedTags
    {
        /// <summary>A raider held by a Tick has it.</summary>
        public const string Grabbed = "Status.Grabbed";

        /// <summary>The damage cue of a Tick's bite.</summary>
        public const string BiteDamage = "GameplayCue.Damage.Tick";

        /// <summary>A raider who just got rid of a Tick has it.</summary>
        public const string Interrupt = "AI.Behavior.Grab.Interrupt";

        /// <summary>The tags of what the raider cannot do while held, in the order the effect stores them.</summary>
        public static IReadOnlyList<string> BlockGrantedTags { get; } =
        [
            "Ability.Block.ContextMovement",
            "Ability.Block.Crouch",
            "Ability.Block.ItemUse",
            "Ability.Block.Jump",
            "Ability.Block.Sprint",
            "Ability.Block.Boost",
            "Ability.Block.Snaphook",
            "Player.DisableControllerRotation",
            "Ability.Block.FirePrimary",
            "Animation.Steering.LockTorsoRotation",
            "Ability.Block.Reload",
            "Ability.Block.FireSecondary",
        ];
    }
}
