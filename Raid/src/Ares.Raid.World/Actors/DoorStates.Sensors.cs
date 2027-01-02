using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <content>Doors that open by themselves for raiders near them (<see cref="DoorPlacement.Sensors"/>) and stay open.</content>
public sealed partial class DoorStates
{
    // The doors of this raid with sensors that nobody set off yet.
    private List<int>? _sensing;

    /// <summary>Whether a raider is in a box, asked for the doors with sensors; without it nobody is.</summary>
    public Predicate<TriggerBox> RaiderIn { get; init; } = _ => false;

    // Lets the doors open that a raider came near.
    private void Sense()
    {
        _sensing ??= [.. _placements.Index().Where(door => door.Item.Sensors is not null && !door.Item.StartAsOpened && Present(door.Index)).Select(door => door.Index)];
        for (int at = _sensing.Count - 1; at >= 0; at--)
        {
            int index = _sensing[at];
            DoorSensors sensors = _placements[index].Sensors!;
            if ((sensors.NeedPower && _states[index].State.Power != DoorPowerState.Powered) || !sensors.Boxes.Any(box => RaiderIn(box)))
            {
                continue;
            }

            _sensing.RemoveAt(at);
            _opening.Enqueue(index);
        }
    }
}
