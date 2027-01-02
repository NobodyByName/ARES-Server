using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// What works inside the fallen Emperor on Pendola Pass. Its gate switches the electric field at the foot of the shaft on,
/// which keeps raiders from the lift. The field goes off once its weak points are destroyed: those one sees at first show the
/// others. The lift and the payload magazines never stand still.
/// </summary>
/// <param name="Cell">The level that places all of it but some of the platforms.</param>
/// <param name="Gate">Name of the actor of the gate, one of the map's doors.</param>
/// <param name="Field">The electric field.</param>
/// <param name="Relays">What counts the weak points, in the order their turn comes.</param>
/// <param name="WeakPoints">The weak points, in the order of the relays.</param>
/// <param name="Platforms">What moves without an end, ordered by level and actor name (ordinal).</param>
public sealed record EmperorInterior(
    string Cell,
    string Gate,
    EmperorField Field,
    ImmutableArray<EmperorRelay> Relays,
    ImmutableArray<EmperorWeakPoint> WeakPoints,
    ImmutableArray<PassivePlatform> Platforms);

/// <summary>The electric field (<c>AWalkerElectrofield</c>). Its magnet turns while it is on, and comes to rest after that.</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="TurnSeconds">Seconds its magnet takes to turn once.</param>
/// <param name="Stops">How many times in one turn the magnet can start to come to rest: it looks the same then.</param>
public sealed record EmperorField(string Actor, double TurnSeconds, int Stops);

/// <summary>A relay that counts destroyed weak points (<c>ASignalRelay</c>).</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Blueprint">Its Blueprint class path.</param>
/// <param name="Counts">The weak points it counts, by their actors' names.</param>
/// <param name="Required">How many of them have to be destroyed.</param>
/// <param name="DelaySeconds">Seconds after the last of them until it does what follows.</param>
/// <param name="Shows">The weak points it then shows; none for the relay that switches the field off.</param>
public sealed record EmperorRelay(string Actor, string Blueprint, ImmutableArray<string> Counts, int Required, double DelaySeconds, ImmutableArray<string> Shows);

/// <summary>A weak point (<c>ASignalWeakPoint</c>). One that does not show is not in the way of anything.</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Location">Where it is, in world centimetres.</param>
/// <param name="Health">The damage that destroys it.</param>
/// <param name="StartsExposed">Whether it shows from the start.</param>
public sealed record EmperorWeakPoint(string Actor, Vector3D Location, double Health, bool StartsExposed);

/// <summary>A platform that moves without anyone asking it to (<c>AMovablePlatform.bEnablePassiveMovement</c>).</summary>
/// <param name="Cell">The level that places it: the one every raid has, or one only some raids pick (<see cref="ChosenLevel"/>).</param>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Seconds">Seconds of its way, in either direction.</param>
public sealed record PassivePlatform(string Cell, string Actor, double Seconds);

/// <summary>The classes of what works inside the fallen Emperor, and the names of their members.</summary>
public static class EmperorInteriorMembers
{
    /// <summary>Class whose replication layout the field uses: its Blueprint adds no replicated member.</summary>
    public const string FieldClass = ClassPaths.WalkerElectrofield;

    /// <summary>Class whose replication layout the weak points use: their Blueprint adds no replicated member.</summary>
    public const string WeakPointClass = ClassPaths.SignalWeakPoint;

    /// <summary>Tags of what is in the containers: that of the hatches in the walls, the one the level gives about half of them instead, and that of the payloads.</summary>
    public static IReadOnlyList<string> LootTypes { get; } = ["Loot.Activity.Collector.Hatch", "Loot.Activity.Collector.HatchLow", "Loot.Activity.Collector.Payload"];

    /// <summary>
    /// Packages of the Blueprints a spawner of payloads can place instead of one to search: a payload that explodes, and one
    /// that is plain scenery. Clients never get the scenery, as its class does not replicate.
    /// </summary>
    public static IReadOnlyList<string> OtherPayloads { get; } =
    [
        "/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/CarrierCoupler/BP_WalkerPayload_Unstable",
        "/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/WalkerInterior/BP_PayloadStatic_02",
    ];

    /// <summary>Whether a class is one of <see cref="OtherPayloads"/>.</summary>
    /// <param name="path">Path of the class.</param>
    /// <returns>True for a payload nobody can search.</returns>
    public static bool IsOtherPayload(string path) =>
        OtherPayloads.Any(blueprint => path.StartsWith(blueprint + ".", StringComparison.Ordinal));

    /// <summary>Whether a class is the payload that spawners place and raiders search.</summary>
    /// <param name="path">Path of the class.</param>
    /// <returns>True for that payload.</returns>
    public static bool IsPayloadToSearch(string path) =>
        path.StartsWith("/Game/Pioneer/Environment/POI/FrozenTrail/Walker_01/WalkerInterior/BP_WalkerPayload_Dynamic_01.", StringComparison.Ordinal);

    /// <summary>Packages of the Blueprint of the field.</summary>
    public static IReadOnlyList<string> FieldBlueprints { get; } = ["/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Electrofield_01"];

    /// <summary>Packages of the Blueprints of the platforms that never stand still: the lift and the payload magazines.</summary>
    public static IReadOnlyList<string> PlatformBlueprints { get; } =
    [
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_Piston_01",
        "/Game/Pioneer/Interactables/MovingPlatforms/Collector/BP_Collector_PayloadMagazine_01",
    ];

    /// <summary>Packages of the Blueprint of the weak points.</summary>
    public static IReadOnlyList<string> WeakPointBlueprints { get; } = ["/Game/Pioneer/Interactables/Puzzles/BP_SignalWeakPoint"];

    /// <summary><c>AWalkerElectrofield.Blocker</c>: lets no raider through while the field is on.</summary>
    public const string Blocker = "Blocker";

    /// <summary><c>AWalkerElectrofield.ElectrofieldMesh</c>: the magnet, on which raiders can walk once it does not turn any more.</summary>
    public const string Magnet = "ElectrofieldMesh";

    /// <summary><c>AWalkerElectrofield.WalkableCollisionProfile</c>: what the magnet's collision is then.</summary>
    public const string MagnetProfile = "WalkableCollisionProfile";

    /// <summary>Its class default.</summary>
    public const string DefaultMagnetProfile = "BlockPlayerAndClimbable";

    /// <summary><c>AWalkerElectrofield.LoopableAnimationComponent</c>: turns the magnet once.</summary>
    public const string TurnAnimation = "LoopableAnimationComponent";

    /// <summary><c>AWalkerElectrofield.SpinSymmetryFoldCount</c>.</summary>
    public const string Stops = "SpinSymmetryFoldCount";

    /// <summary>Its class default.</summary>
    public const int DefaultStops = 4;

    /// <summary><c>ASignalWeakPoint.bStartExposed</c>; <c>false</c> when nothing sets it.</summary>
    public const string StartsExposed = "bStartExposed";

    /// <summary><c>ASignalWeakPoint.Mesh</c>, which comes out when the weak point shows.</summary>
    public const string WeakPointMesh = "Mesh";

    /// <summary>The component that moves it out.</summary>
    public const string WeakPointAnimation = "AnimationSequenceComponent";

    /// <summary>Name of the component with a weak point's health.</summary>
    public const string WeakPointHealth = "ActorHealthComponent";

    /// <summary><c>UActorHealthComponent.MaxHealth</c>.</summary>
    public const string MaxHealth = "MaxHealth";

    /// <summary>Its class default.</summary>
    public const double DefaultMaxHealth = 100;

    /// <summary><c>USignalComponent.Triggers</c>: what makes a signal progress.</summary>
    public const string Triggers = "Triggers";

    /// <summary>Script class of the trigger that counts other actors that were destroyed.</summary>
    public const string HealthTrigger = "/Script/Angelscript.SignalTrigger_ActorHealthExternal";

    /// <summary><c>USignalPropagator_Delayed.PropagationDelay</c>, in seconds.</summary>
    public const string Delay = "PropagationDelay";

    /// <summary><c>AMovablePlatform.bEnablePassiveMovement</c>; <c>false</c> when nothing sets it.</summary>
    public const string Passive = "bEnablePassiveMovement";

    /// <summary><c>AMovablePlatform.StartTimeOffset</c>, which no platform of this kind sets.</summary>
    public const string StartOffset = "StartTimeOffset";

    /// <summary>What a member of the field's timing has while it is not set.</summary>
    public const double NoTime = -1;
}
