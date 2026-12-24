using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The Emperor Beacons, and the panels the Redirection condition opens to give them out.</content>
public sealed partial class RaidWorld
{
    /// <summary>The Emperor Beacons raiders set down. Used on the game loop only.</summary>
    public WorldBeacons Beacons { get; } = new();

    /// <summary>What clients are sent about the beacons.</summary>
    internal BeaconBunches BeaconBunches { get; }

    /// <summary>The panels with an Emperor Beacon, or null in a raid that opens none.</summary>
    public BeaconPanelStates? BeaconPanels { get; }

    /// <summary>How clients get the panels, or null on a map without any.</summary>
    public BeaconPanelCatalog? BeaconPanelCatalog { get; }

    // Moves the panels on. One that opens calls the ARCs around it, and a lid that shuts pushes away whoever is in its way.
    private void AdvanceBeaconPanels(double now, double world)
    {
        if (BeaconPanels is null)
        {
            return;
        }

        BeaconPanels.Advance(world);
        while (BeaconPanels.TryTakeOpening(out BeaconPanel? opening))
        {
            Arcs.CallTo($"panel {opening.Actor}", opening.Location, BeaconPanelClasses.CallRange, BeaconPanelClasses.MostCalled, GameData.EmperorBeacons.CallSeconds, now);
        }

        while (BeaconPanels.TryTakeClosing(out BeaconPanel? closing))
        {
            foreach (RaidPlayer player in Players)
            {
                if (player is { Left: false, Departed: false, Vitals.IsDead: false, Motion.Motion.Position: var feet } && closing.Lid.Touches(feet, PlayerStartCapsule.Group))
                {
                    player.Shove(new Push(BeaconPanelClasses.LidPush, AwayFrom(closing.Lid.Center, feet)));
                }
            }
        }
    }

    // The way from a place to a character; any one for who stands right on it.
    private static Vector3D AwayFrom(Vector3D place, Vector3D feet) =>
        feet.X.Equals(place.X) && feet.Y.Equals(place.Y) ? new Vector3D(1, 0, 0) : new Vector3D(feet.X - place.X, feet.Y - place.Y, 0);
}
