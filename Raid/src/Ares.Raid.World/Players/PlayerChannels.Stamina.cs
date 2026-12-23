using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The character's stamina for its own client. The character's simulation spends and recharges it from the player's
/// profile and the weight the client was last shown; the client gets the resulting attributes, and the exhausted state
/// with its frames.
/// </summary>
public sealed partial class PlayerChannels
{
    private ShownStamina _staminaShown;

    // The player's profile and the weight the simulation was last given.
    private (StaminaProfile Profile, WeightAttributes Weight)? _staminaFed;

    // Gives the simulation the player's stamina profile, slowed down by the load, from its next frame on when either changed,
    // and the stamina that hits gave the character.
    private void FeedStamina()
    {
        if (_frames.Movement is not { } movement)
        {
            return;
        }

        if (_member.StaminaBoost?.Take() is > 0 and { } boost)
        {
            movement.GiveStamina(movement.Frame + 1, boost);
        }

        (StaminaProfile Profile, WeightAttributes Weight) current = (_member.Stamina, _frames.ShownWeight);
        if (current == _staminaFed)
        {
            return;
        }

        bool weighs = _raid.GameData.Settings.OverweightSlowdownPercent != 0;
        movement.SetStamina(movement.Frame + 1, current.Profile with
        {
            CarryingLimit = current.Weight.MaxWeight,
            ExcessWeight = weighs ? Math.Max(0, current.Weight.Weight - current.Weight.MaxWeight) : 0,
        });
        _staminaFed = current;
    }

    // Sends the character's stamina as it changes: every step of its recharge and drain.
    private void ServiceStamina(ReliableSender sender, double now)
    {
        if (_frames.Movement is not { } movement)
        {
            return;
        }

        _member.StaminaLeft = movement.Latest.Stamina;
        _staminaShown = _staminaShown.Send(_raid.State, sender, _player, ChannelLayout.Pawn, StaminaAttributes.Of(movement.Latest.Stamina), now);
    }

    // The stamina a character spawns with.
    private StaminaAttributes SpawnStamina() => StaminaAttributes.Of(_member.StaminaLeft ?? StaminaState.Full(_member.Stamina));
}
