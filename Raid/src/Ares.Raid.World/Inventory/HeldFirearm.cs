using Ares.Raid.World.Inventory.Firing;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The firing and reload state of one firearm in the loadout, as its simulation node holds it, and the timer its update
/// waits for.
/// </summary>
/// <param name="id">Inventory identity of the firearm.</param>
/// <param name="firing">How the firearm fires.</param>
internal sealed class HeldFirearm(Guid id, FirearmFiring firing)
{
    /// <summary>The weapon's reload step while no interrupted reload is kept.</summary>
    internal const int NoReloadStep = -1;

    private IReadOnlyList<ContainerItem?>? _mods;

    internal Guid Id { get; } = id;

    /// <summary>How the firearm fires, with what its kind keeps between frames.</summary>
    internal FirearmFiring Firing { get; } = firing;

    /// <summary>
    /// The state whose changes get a frame. The charge and the beam's target are not part of it: they change on every tick
    /// and the client works them out itself.
    /// </summary>
    internal (int State, uint ReadyAt, int Shots, int ConsecutiveShots, int BurstSize, int Revision) Shown =>
        (State, ReadyAt, Shots, ConsecutiveShots, BurstSize, Firing.Revision);

    /// <summary>The tick the timer runs out on.</summary>
    internal uint ReadyAt { get; set; }

    internal int State { get; set; }

    internal int Shots { get; set; }

    /// <summary>The tick the latest fire cooldown was set (<see cref="WeaponProtocol.WeaponFireCooldownField"/>).</summary>
    internal uint FireCooldownFrom { get; set; }

    /// <summary>The fire cooldown on that tick, in time units; it counts down one tick's time on each later tick.</summary>
    internal ulong FireCooldownUnits { get; set; }

    /// <summary>Shots of the running burst or trigger hold (<see cref="FirearmProtocol.ConsecutiveShotsField"/>).</summary>
    internal int ConsecutiveShots { get; set; }

    /// <summary>Shots of a burst, set when a trigger press starts firing (<see cref="WeaponProtocol.WeaponBurstSizeField"/>).</summary>
    internal int BurstSize { get; set; } = 1;

    /// <summary>Whether a shot or aim press asked the running looping reload to stop after its current load.</summary>
    internal bool WantExitReload { get; set; }

    /// <summary>
    /// How often its installed mods changed, over <see cref="FirearmProtocol.ModStatesVersions"/>: the client works the gun's
    /// values out again when it changes.
    /// </summary>
    internal int ModStatesVersion { get; private set; }

    /// <summary>
    /// Notes the firearm's mod slots: other contents than last time count as a change of its mods.
    /// </summary>
    /// <param name="slots">The contents of its mod slots; a changed list is another object.</param>
    internal void SetMods(IReadOnlyList<ContainerItem?> slots)
    {
        if (_mods is not null && !ReferenceEquals(_mods, slots))
        {
            ModStatesVersion = (ModStatesVersion + 1) % FirearmProtocol.ModStatesVersions;
        }

        _mods = slots;
    }

    /// <summary>The partial reload step an interrupted reload kept, or <see cref="NoReloadStep"/>.</summary>
    internal int ReloadStep { get; set; } = NoReloadStep;

    /// <summary>
    /// How much of the timer's last tick its time does not fill, in time units: the timer runs out on that tick, and its
    /// time until ready reads that much less on every tick before (and that much below zero on that tick).
    /// </summary>
    internal ulong SlackUnits { get; set; }

    /// <summary>Reload time left, in time units, while the gun is put away mid-reload (its reload does not run).</summary>
    internal ulong? FrozenUnits { get; set; }

    /// <summary>The tick its put-away ends while the gun is put away mid-reload: the put-away interrupts the reload then.</summary>
    internal uint? PutAwayAt { get; set; }

    /// <summary>Whether drawing the gun resumes its interrupted reload once the draw ends.</summary>
    internal bool ResumeReload { get; set; }

    /// <summary>Whether the state is part of a reload: a magazine reload, or a looping reload's entry, loads or exit.</summary>
    internal bool Reloading => State is WeaponProtocol.ReloadingState or FirearmProtocol.ReloadEnterState or FirearmProtocol.ReloadExitState;

    /// <summary>Whether the gun allowed its holder to aim on the latest input frame, before its own update.</summary>
    internal bool AimAllowed { get; set; }

    /// <summary>Its bash.</summary>
    internal WeaponBash Bash { get; set; } = WeaponBash.Resting;

    /// <summary>Whether the gun allows its holder to aim now: not while it reloads, dry fires, works its bolt or bashes.</summary>
    /// <param name="aiming">Whether the holder already aims.</param>
    internal bool AllowsAim(bool aiming) =>
        !Bash.Running
        && State is WeaponProtocol.IdleState or WeaponProtocol.FiringState or FirearmProtocol.WaitForBoltActionState or FirearmProtocol.ChargeEnterState
            or FirearmProtocol.ChargeState
        && Firing.AllowsAim(State, aiming);

    /// <summary>
    /// Sets the timer to <paramref name="units"/> on <paramref name="frame"/>. A timer set before the tick's timer step
    /// (a press, an interruption) counts that tick down too and may run out on it; one set after runs out on a later tick.
    /// The client keeps no negative time on a tick that sets nothing new.
    /// </summary>
    internal void SetTimer(uint frame, long units, bool beforeStep)
    {
        const long Tick = PawnBlackboard.TimePerTick;
        long left = beforeStep ? units - Tick : Math.Max(0, units);
        long ticks = left <= 0 ? (beforeStep ? 0 : 1) : (left + Tick - 1) / Tick;
        ReadyAt = frame + checked((uint)ticks);
        SlackUnits = checked((ulong)((ticks * Tick) - left));
    }

    /// <summary>Ends what the firearm was doing on <paramref name="frame"/>: it is idle, with no time until ready.</summary>
    internal void Settle(uint frame)
    {
        State = WeaponProtocol.IdleState;
        ClearTimer(frame);
    }

    /// <summary>Ends the timer on <paramref name="frame"/>, with nothing for a shot to add to.</summary>
    internal void ClearTimer(uint frame)
    {
        ReadyAt = frame;
        SlackUnits = 0;
    }

    /// <summary>
    /// The time until ready after the timer step of <paramref name="frame"/>, which a shot adds to: below zero by the
    /// slack on the tick the timer ran out, one tick below zero on a later tick; zero on a tick that set a timer of no
    /// time.
    /// </summary>
    internal long Carry(uint frame) => frame < ReadyAt ? (long)Remaining(frame)
        : frame == ReadyAt ? -(long)SlackUnits
        : -PawnBlackboard.TimePerTick;

    /// <summary>The time until ready at a tick, in time units: frozen while the gun is put away mid-reload.</summary>
    internal ulong Remaining(uint frame)
    {
        ulong ticks = ReadyAt > frame ? (ulong)(ReadyAt - frame) * PawnBlackboard.TimePerTick : 0;
        return FrozenUnits ?? (ticks > SlackUnits ? ticks - SlackUnits : 0);
    }

    /// <summary>The fire cooldown at a tick, in time units (<see cref="WeaponProtocol.WeaponFireCooldownField"/>).</summary>
    internal ulong FireCooldown(uint frame)
    {
        ulong spent = frame > FireCooldownFrom ? (ulong)(frame - FireCooldownFrom) * PawnBlackboard.TimePerTick : 0;
        return FireCooldownUnits > spent ? FireCooldownUnits - spent : 0;
    }
}
