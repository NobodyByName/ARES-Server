using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Game.Inventory;
using static Ares.Raid.World.Inventory.SimulationUnits;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The gun in hand's trigger, as the client's weapon update runs it (<c>UWeaponItem.PendulumUpdate</c>): once the gun's
/// timer has run out, a reload step, a shot, the end of a cycle or a press. How a press becomes shots is the gun's own
/// <see cref="FirearmFiring"/>; an empty gun dry fires into a reload. A shot spends one round, whatever the projectiles
/// it fires.
/// </summary>
public sealed partial class RaidWeapons : IFirearmMagazine
{
    /// <inheritdoc/>
    int IFirearmMagazine.Rounds(HeldFirearm gun) => Loaded(gun).AmmoInClip;

    /// <inheritdoc/>
    bool IFirearmMagazine.Broken(HeldFirearm gun) => Loaded(gun).Durability <= 0;

    /// <inheritdoc/>
    void IFirearmMagazine.Fired(in FiringTick tick, double charge)
    {
        HeldFirearm gun = tick.Gun;
        FiredShot shot = new(gun.Shots, Name(Loaded(gun)), tick.Stats, tick.Stats.Damage.At(charge), gun.Id);
        inventory.Fire(gun.Id, tick.Stats.BurnRate);
        _shots.Add(shot);
        _firedFrame = tick.Frame;
        ShotsFired++;
        Fired?.Invoke(shot);
        if (tick is { Aim: { } aim, Stats.Firearm.Projectile.Launched: not null })
        {
            Launched?.Invoke(shot, aim);
        }
    }

    /// <inheritdoc/>
    void IFirearmMagazine.Struck(in FiringTick tick, PelletHits pellets, double range)
    {
        if (tick.Aim is { } aim && _shots.Latest(tick.Gun.Id) is { } shot)
        {
            Struck?.Invoke(new PelletStrike(shot, aim, pellets, range));
        }
    }

    /// <summary>Called for each shot, whatever it hits.</summary>
    public Action<FiredShot>? Fired { get; set; }

    /// <summary>Called for each shot of an energy shotgun, once its client said what the pellets hit.</summary>
    public Action<PelletStrike>? Struck { get; set; }

    /// <summary>Called for each round a launcher fires, which the raid flies itself, with where it starts and its direction.</summary>
    public Action<FiredShot, WeaponAim>? Launched { get; set; }

    /// <summary>A projectile hit something that takes damage: a beam's damage grows with each hit.</summary>
    /// <param name="projectile">The projectile's number.</param>
    public void Landed(int projectile)
    {
        if (_shots.Of(projectile) is { } shot && _guns.TryGetValue(shot.Gun, out HeldFirearm? gun))
        {
            gun.Firing.Landed();
        }
    }

    /// <summary>What the gun does once its timer has run out: a reload step, a shot, the end of a cycle, or a press.</summary>
    /// <param name="gun">The gun in hand.</param>
    /// <param name="tick">The input frame.</param>
    /// <param name="buffered">Whether the idle gun takes a buffered trigger press.</param>
    private void Dispatch(HeldFirearm gun, in FiringTick tick, bool buffered)
    {
        uint frame = tick.Frame;
        bool pressed = tick.Input.FireDown && (!_fireDown || tick.Input.FirePressed);
        switch (gun.State)
        {
            case WeaponProtocol.ReloadingState when tick.Stats.Firearm.LoopingReload is { } looping:
                LoadRounds(gun, frame, looping);
                break;
            case WeaponProtocol.ReloadingState:
                CompleteReload(gun);
                break;
            case FirearmProtocol.ReloadEnterState:
                // The looping reload's entry ends: its first load starts.
                gun.State = WeaponProtocol.ReloadingState;
                gun.SetTimer(frame, (long)Units(tick.Stats.Firearm.LoopingReload!.LoopSeconds), beforeStep: false);
                break;
            case FirearmProtocol.ReloadExitState or FirearmProtocol.BoltActionState:
                gun.State = WeaponProtocol.IdleState;
                break;
            case WeaponProtocol.FiringState:
                gun.Firing.Continue(tick);
                break;
            case FirearmProtocol.WaitForBoltActionState:
                // The bolt cycles once the character stops aiming, or on a press.
                if (!tick.Zoomed || pressed)
                {
                    gun.State = FirearmProtocol.BoltActionState;
                    gun.SetTimer(frame, (long)Units(tick.Stats.CooldownSeconds), beforeStep: false);
                }

                break;
            case WeaponProtocol.DryFireState:
                // The reload a dry fire asks for; it starts after this tick's timer step.
                if ((Loaded(gun).AmmoInClip >= tick.Stats.ClipSize && gun.ReloadStep == NoReloadStep) || !StartReload(gun, frame, pressed: false))
                {
                    gun.State = WeaponProtocol.IdleState;
                }

                break;
            case WeaponProtocol.IdleState when !tick.Broken && (buffered || (pressed && tick.Input is { AllowPrimary: true, FireBlocked: false })):
                if (tick.Loaded && gun.ReloadStep == NoReloadStep)
                {
                    gun.Firing.Press(tick);
                    break;
                }

                // An empty gun, or one with an interrupted reload, dry fires; the reload follows after the auto-reload delay.
                gun.State = WeaponProtocol.DryFireState;
                gun.SetTimer(frame, (long)Units(tick.Stats.Firearm.AutoReloadDelaySeconds), beforeStep: false);
                break;
        }
    }

    /// <summary>The position of a gun's ammunition in the inventory state's ammunition list.</summary>
    private int AmmoIndex(ContainerItem gun) =>
        _items.Traits.Of(gun.AssetIndex).Ammunition is { } ammo && _items.AmmoIndices.TryGetValue(checked((ushort)ammo), out int index)
            ? index
            : throw new InvalidOperationException("The gun's ammunition is not in the inventory state's list");
}
