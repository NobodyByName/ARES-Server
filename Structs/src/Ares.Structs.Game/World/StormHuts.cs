using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// What belongs to the locked door of a Storm Hut (<c>BP_InteractiveDoor_BlizzardRoom</c>). The hut is the shelter of a
/// <see cref="FlashFreezeArea"/>: the door stands where the shelter has its own one. It opens by itself once someone
/// unlocked it, and powers the hut's lamp then.
/// </summary>
/// <param name="ShelterCell">Level that places the shelter's own door.</param>
/// <param name="Shelter">That door's actor name.</param>
/// <param name="Lamp">The lamp on the hut (<c>BP_BlizzardLight</c>), which sounds its alarm once it has power.</param>
public sealed record StormHut(string ShelterCell, string Shelter, FlashFreezeLamp Lamp);

/// <summary>The classes of the Storm Huts.</summary>
public static class StormHutClasses
{
    /// <summary>Package of the Blueprint of their locked doors.</summary>
    public static IReadOnlyList<string> Doors { get; } = ["/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_BlizzardRoom"];

    /// <summary>Package of their lamps' Blueprint.</summary>
    public static IReadOnlyList<string> Lamps { get; } = ["/Game/Pioneer/GameMode/DynamicEvents/BP_BlizzardLight"];

    /// <summary>Class of their lamps, which adds the alarm to that of the shelters' lamps (<see cref="FlashFreezeClasses.LampClass"/>).</summary>
    public const string LampClass = ClassPaths.BpBlizzardLightC;

    /// <summary>Component of a door that powers other actors.</summary>
    public const string PowerComponent = "PowerComponent";
}
