using Ares.Raid.Transport;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// What the character carries, for its own client. From the object in its hands the client gives itself the effects: it walks
/// and neither fires, reloads, equips, strikes nor rolls, and only jumps and vaults with the skill for it. The character's
/// simulation follows once the client has it.
/// </summary>
public sealed partial class PlayerChannels
{
    // The character's hands as the client was shown them, and the bunch that names their component.
    private ShownHands _carrying;
    private ReliableKey? _courierNaming;
    private bool _courierNamed;

    /// <inheritdoc />
    SpecialAccess IPlayerChannelsContext.Access => _access;

    private SpecialAccess _access = SpecialAccess.None;

    // What the object the client has in hand keeps the character from.
    private CarriedObject CarriedObjectShown => _carrying.Object is null ? CarriedObject.None
        : _member.Skills.Has(GameNames.SkillTags.CarryableVaulting) ? CarriedObject.HeldVaulting
        : CarriedObject.Held;

    private bool Carrying => _raid.Carryables.Hands(_member.Id).Object is not null;

    // Whether the player holds an object and an interaction needs free hands. One they are putting down is out of the client's
    // hands already.
    private bool HandsTooFull(ulong target) => _raid.Carryables.Hands(_member.Id) is { Object: not null, Dropping: false }
        && _families.Usable.Any(family => family.NeedsFreeHands(this, target));

    /// <inheritdoc />
    void IPlayerChannelsContext.ShowAccess(ReliableSender sender, SpecialAccess access)
    {
        _access = access;
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn, _raid.State.InteractorAccess(_player, access).Write));
    }

    private void ServiceCarrying(ReliableSender sender)
    {
        if (!_abilitiesGranted)
        {
            return;
        }

        if (!_courierNamed)
        {
            if (_courierNaming is not { } naming)
            {
                // The names go out the first time the character carries something.
                if (!Carrying)
                {
                    return;
                }

                (ObjectExports exports, ulong courier) = _raid.State.CourierExports(_player);
                _courierNaming = sender.Queue(Bunches.Exports(exports, [courier]));
                return;
            }

            if (sender.Pending(naming))
            {
                return;
            }

            _courierNamed = true;
        }

        _carrying = _carrying.Show(_raid, sender, _player, _member.Id, ChannelLayout.Pawn);
    }
}
