using Ares.Common.Game.Inventory;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Inventory.Firing;

/// <summary>What a firearm's firing reads on one input frame.</summary>
/// <param name="Frame">The input frame.</param>
/// <param name="Gun">The firearm's state, which its firing changes.</param>
/// <param name="Stats">The values it fires with.</param>
/// <param name="Input">The client's weapon controls.</param>
/// <param name="Zoomed">Whether the character aims.</param>
/// <param name="InCombat">Whether the character's mood is combat.</param>
/// <param name="Aim">Where a shot starts and what the firearm points at; null while the client says none.</param>
/// <param name="Magazine">The rounds and durability a shot spends.</param>
internal readonly record struct FiringTick(uint Frame, HeldFirearm Gun, FirearmStats Stats, WeaponInput Input, bool Zoomed, bool InCombat, WeaponAim? Aim,
    IFirearmMagazine Magazine)
{
    /// <summary>What the client says the pellets of its energy shotgun's shot hit; null on a frame that says nothing.</summary>
    internal PelletHits? Pellets { get; init; }

    /// <summary>Whether the trigger is held and allowed to fire.</summary>
    internal bool TriggerHeld => Input is { FireDown: true, FireBlocked: false };

    /// <summary>Whether the magazine holds a round.</summary>
    internal bool Loaded => Magazine.Rounds(Gun) > 0;

    /// <summary>Whether the firearm's durability is used up.</summary>
    internal bool Broken => Magazine.Broken(Gun);
}

/// <summary>The rounds and durability a firearm's shots spend.</summary>
internal interface IFirearmMagazine
{
    /// <summary>Rounds in the firearm's magazine.</summary>
    int Rounds(HeldFirearm gun);

    /// <summary>Whether the firearm's durability is used up.</summary>
    bool Broken(HeldFirearm gun);

    /// <summary>
    /// The firearm fired one shot on a frame, which its shot counter counts already: it spends a round and wears the
    /// firearm.
    /// </summary>
    /// <param name="tick">The input frame, with the firearm, the values it fired with and its aim.</param>
    /// <param name="charge">The charge it was fired with, 0 to 1 (<see cref="ShotDamage.At"/>).</param>
    void Fired(in FiringTick tick, double charge);

    /// <summary>The pellets of the firearm's latest shot hit what its client says.</summary>
    /// <param name="tick">The input frame, with the firearm and its aim.</param>
    /// <param name="pellets">What they hit.</param>
    /// <param name="range">How far the shot reaches, in centimetres.</param>
    void Struck(in FiringTick tick, PelletHits pellets, double range);
}

/// <summary>
/// How one kind of firearm fires: what a trigger press starts, what follows each shot, and what runs on every frame the
/// firearm is in hand. One instance belongs to one firearm and holds what its kind keeps between frames.
/// </summary>
internal abstract class FirearmFiring
{
    /// <summary>The firing of a firearm class.</summary>
    /// <param name="firearm">The firearm class's authored values.</param>
    /// <returns>A new firing state for one firearm of the class.</returns>
    internal static FirearmFiring Of(FirearmDefinition firearm)
    {
        ArgumentNullException.ThrowIfNull(firearm);
        return firearm.Mechanism switch
        {
            DoubleActionMechanism doubleAction => new DoubleActionFiring(doubleAction),
            ChargedBurstMechanism chargedBurst => new ChargedBurstFiring(chargedBurst),
            RailgunMechanism railgun => new RailgunFiring(railgun),
            BeamMechanism beam => new BeamFiring(beam),
            EnergyShotgunMechanism shotgun => new EnergyShotgunFiring(shotgun),
            _ => new TriggerFiring(),
        };
    }

    /// <summary>What the beam a kind shows while it charges or fires points at; null for a kind without one.</summary>
    internal Vector3D? BeamTarget { get; private protected set; }

    /// <summary>How far the firearm is charged, 0 to 1; 0 for a kind that does not charge.</summary>
    internal double ChargeProgress { get; private protected set; }

    /// <summary>Flags the kind sets in its node's weapon flags (<see cref="WeaponProtocol.WeaponFlagsField"/>).</summary>
    internal virtual ulong NodeFlags => 0;

    /// <summary>How often the kind's own node values changed in a way none of the firearm's other values shows.</summary>
    internal int Revision { get; private protected set; }

    /// <summary>What the kind's node holds that the plain weapon node does not (<see cref="FirearmNodeLayout.OwnFields"/>).</summary>
    internal virtual IEnumerable<PendulumValue> NodeValues() => [];

    /// <summary>The trigger is pressed on an idle, loaded firearm whose timer has run out.</summary>
    internal abstract void Press(in FiringTick tick);

    /// <summary>The time between shots has passed since the last shot.</summary>
    internal abstract void Continue(in FiringTick tick);

    /// <summary>Runs on every frame the firearm is in hand, after its timer and trigger.</summary>
    internal virtual void Update(in FiringTick tick)
    {
    }

    /// <summary>Whether the kind lets the character aim in the state the firearm is in.</summary>
    /// <param name="state">The firearm's state (<c>EFireState</c>).</param>
    /// <param name="aiming">Whether the character already aims.</param>
    internal virtual bool AllowsAim(int state, bool aiming) => true;

    /// <summary>One of the firearm's projectiles hit something that takes damage.</summary>
    internal virtual void Landed()
    {
    }
}
