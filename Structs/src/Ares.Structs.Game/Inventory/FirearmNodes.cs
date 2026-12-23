using System.Collections.Frozen;
using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The node a firearm has in the character state. Every kind of firearm has the fields of the plain weapon node
/// (<see cref="WeaponProtocol"/>, <see cref="FirearmProtocol"/>) in the same order; a kind with values of its own has them
/// in between.
/// </summary>
/// <param name="Descriptor">Descriptor of the node.</param>
/// <param name="Pages">
/// Pages the node takes in the character state. Only the plain node's count is confirmed for the current game build. The
/// others are derived from the size of the client's node; the railgun's, one byte past a single page, was the same in an
/// older build.
/// </param>
/// <param name="OwnFields">The fields the plain weapon node does not have, in order.</param>
public sealed record FirearmNodeLayout(int Descriptor, int Pages, ImmutableArray<int> OwnFields)
{
    /// <summary>The field that holds what a field of the plain weapon node holds.</summary>
    /// <param name="plain">A field of the plain weapon node.</param>
    /// <returns>The same field of this node.</returns>
    public int Field(int plain)
    {
        int field = plain;
        foreach (int own in OwnFields)
        {
            if (own <= field)
            {
                field++;
            }
        }

        return field;
    }
}

/// <summary>The node layout of each kind of firearm, by the script class its Blueprint derives from.</summary>
public static class FirearmNodes
{
    /// <summary>The script class of the plain firearms, which every other kind of firearm derives from.</summary>
    public const string FirearmScriptClass = "UFirearmItem";

    /// <summary>The script class of the double action revolvers.</summary>
    public const string DoubleActionScriptClass = "UDoubleActionFirearm";

    /// <summary>The script class of the firearms whose burst grows while the trigger is held.</summary>
    public const string ChargedBurstScriptClass = "UChargedBurstWeapon";

    /// <summary>
    /// Charged burst node field holding the simulation time the charge started (<c>ChargeStartTick</c>, biased like the
    /// other times).
    /// </summary>
    public const int ChargedBurstStartField = 16;

    /// <summary>The script class of the railguns.</summary>
    public const string RailgunScriptClass = "URailgunItem";

    /// <summary>The script class of the beam rifles.</summary>
    public const string BeamScriptClass = "UBeamFirearm";

    /// <summary>Script class of the launchers whose rounds explode on ARCs.</summary>
    public const string LauncherScriptClass = "UAntiArcLauncher";

    /// <summary>The script class of the energy shotguns, whose spread narrows while aiming.</summary>
    public const string EnergyShotgunScriptClass = "UAdjustableEnergyShotgunItem";

    /// <summary>
    /// First of the three railgun and beam node fields holding what the beam points at
    /// (<c>BeamAimTarget</c>, <see cref="AimProtocol.BeamTarget"/>).
    /// </summary>
    public const int BeamTargetXField = 1;

    /// <summary>Beam node field holding the damage ramp (<c>DamageRamp</c>, <see cref="FirearmProtocol.ChargeProgress"/>).</summary>
    public const int BeamRampField = 7;

    /// <summary>Beam node field holding the simulation time of the damage ramp (<c>DamageRampTimestamp</c>, biased like the other times).</summary>
    public const int BeamRampTimeField = 20;

    /// <summary>The plain weapon node (<c>UPendulumWeaponNode</c>).</summary>
    public static FirearmNodeLayout Plain { get; } = new(WeaponProtocol.WeaponDescriptor, 1, []);

    /// <summary>The node of a firearm with a charged burst (<c>UPendulumChargedBurstNode</c>).</summary>
    public static FirearmNodeLayout ChargedBurst { get; } = new(49, 1, [ChargedBurstStartField]);

    /// <summary>The node of a railgun (<c>UPendulumRailgunNode</c>).</summary>
    public static FirearmNodeLayout Railgun { get; } = new(78, 2, [BeamTargetXField, BeamTargetXField + 1, BeamTargetXField + 2]);

    /// <summary>The node of a beam rifle (<c>UPendulumBeamFirearmNode</c>).</summary>
    public static FirearmNodeLayout Beam { get; } =
        new(47, 2, [BeamTargetXField, BeamTargetXField + 1, BeamTargetXField + 2, BeamRampField, BeamRampTimeField]);

    /// <summary>
    /// The node of an energy shotgun (<c>UPendulumEnergyShotgunNode</c>), whose own fields hold its latest shot
    /// (<see cref="PelletHits.NodeValues"/>).
    /// </summary>
    public static FirearmNodeLayout EnergyShotgun { get; } = new(57, 4, [16, 17, 18, 19, 20, 21, 22, 23, 27, 50, 51, 54, 55]);

    /// <summary>
    /// The node of each kind of firearm a character can draw. Between such a firearm's Blueprint and <c>UItemBase</c> no
    /// class declares replicated members, so its item class exports with <c>UItemBase</c>'s checksum.
    /// </summary>
    public static FrozenDictionary<string, FirearmNodeLayout> ByScriptClass { get; } = new Dictionary<string, FirearmNodeLayout>(StringComparer.Ordinal)
    {
        [FirearmScriptClass] = Plain,
        [DoubleActionScriptClass] = Plain,
        [ChargedBurstScriptClass] = ChargedBurst,
        [RailgunScriptClass] = Railgun,
        [BeamScriptClass] = Beam,
        [LauncherScriptClass] = Plain,
        [EnergyShotgunScriptClass] = EnergyShotgun,
    }.ToFrozenDictionary(StringComparer.Ordinal);
}
