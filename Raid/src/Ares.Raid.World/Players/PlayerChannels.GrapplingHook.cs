namespace Ares.Raid.World.Players;

/// <summary>The wear of the Grappling Hook: each hook that held on to something costs durability once it is back in hand.</summary>
public sealed partial class PlayerChannels
{
    // How many hooks that held on the item was worn for. Ticks that run again may count one less for a moment.
    private int _detachesWorn;

    // Read after each simulated frame.
    private void FeedGrapplingHook()
    {
        // While a teleport waits, the simulation is about to start again from the hooks counted so far.
        if (_teleport is not null || _frames.Movement?.Latest.GrapplingHook is not { } use || use.Detaches <= _detachesWorn)
        {
            return;
        }

        int hooks = use.Detaches - _detachesWorn;
        _detachesWorn = use.Detaches;
        _member.Weapons.WearGrapplingHook(hooks * _raid.GameData.GrapplingHook.DurabilityPerHook);
    }
}
