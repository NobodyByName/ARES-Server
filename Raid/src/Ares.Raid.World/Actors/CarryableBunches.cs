using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// How clients get the objects raiders carry (<see cref="WorldCarryables"/>): each its own actor with its interactions, where
/// it is and who has it. Clients attach it to the hands of its carrier themselves.
/// </summary>
public sealed class CarryableBunches
{
    // Static ids of the classes' defaults: clear of the other static ranges.
    private const ulong FirstExportGuid = 0x3DE001;

    // Dynamic ids, clear of every other family's. Each object takes its actor id and those of its components after it.
    private const ulong FirstGuid = 0x3E000000;
    private const ulong GuidStride = 16;
    private const ulong CarryOffset = 4;
    private const ulong TransformOffset = 6;
    private const ulong CarryInteractionOffset = 8;
    private const ulong MeshOffset = 10;
    private const ulong DropInteractionOffset = 12;

    private readonly ReplicationContext _replication;
    private readonly WorldState _state;
    private readonly WorldCarryables _carryables;
    private readonly Dictionary<string, ulong> _archetypes = new(StringComparer.Ordinal);
    private readonly ObjectExports _exports;

    /// <summary>Names the classes of a raid's objects.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="state">The raid's actors: the characters that carry.</param>
    /// <param name="carryables">The objects.</param>
    public CarryableBunches(ReplicationContext replication, WorldState state, WorldCarryables carryables)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _carryables = carryables ?? throw new ArgumentNullException(nameof(carryables));
        List<StaticObjectExport> records = [];
        foreach (string path in carryables.Definitions.Keys.Order(StringComparer.Ordinal))
        {
            int dot = path.LastIndexOf('.');
            ulong package = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(package, 0, path[..dot], 0, false));
            ulong archetype = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(archetype, package, $"Default__{path[(dot + 1)..]}", 0, false));
            _archetypes[path] = archetype;
        }

        _exports = new ObjectExports(records);
    }

    /// <summary>The actor of an object.</summary>
    /// <param name="index">Index of the object.</param>
    /// <returns>Its dynamic id.</returns>
    public static ulong Guid(int index) => FirstGuid + (GuidStride * (ulong)index);

    /// <summary>The interaction that picks an object up.</summary>
    /// <param name="index">Index of the object.</param>
    /// <returns>Its id.</returns>
    public static ulong CarryInteraction(int index) => Guid(index) + CarryInteractionOffset;

    /// <summary>The interaction with which its carrier puts an object down.</summary>
    /// <param name="index">Index of the object.</param>
    /// <returns>Its id.</returns>
    public static ulong DropInteraction(int index) => Guid(index) + DropInteractionOffset;

    /// <summary>The class default of an object, which a client needs before the object.</summary>
    /// <param name="carryable">The object.</param>
    /// <returns>Its static id.</returns>
    public ulong Archetype(WorldCarryable carryable)
    {
        ArgumentNullException.ThrowIfNull(carryable);
        return _archetypes[carryable.Definition.Class];
    }

    /// <summary>The object one of whose interactions a client names.</summary>
    /// <param name="target">Object id.</param>
    /// <returns>The object, and whether the interaction puts it down; null for another target.</returns>
    public (WorldCarryable Object, bool PutsDown)? ByTarget(ulong target)
    {
        if (target < FirstGuid || NetGuid.IsStatic(target) || (target - FirstGuid) / GuidStride >= (ulong)_carryables.All.Count)
        {
            return null;
        }

        WorldCarryable carryable = _carryables.All[(int)((target - FirstGuid) / GuidStride)];
        return ((target - FirstGuid) % GuidStride) switch
        {
            CarryInteractionOffset => (carryable, false),
            DropInteractionOffset => (carryable, true),
            _ => null,
        };
    }

    /// <summary>Exports class defaults by name; the client loads them.</summary>
    /// <param name="archetype">The class default (<see cref="Archetype"/>).</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch ExportBunch(ulong archetype) => Bunches.Exports(_exports, [archetype]);

    /// <summary>Opens an object's channel: spawns it where it is, or names the one a client keeps dormant.</summary>
    /// <param name="carryable">The object.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(WorldCarryable carryable, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(carryable);
        ActorContentBlock actor = _replication.Encode(Carryables.ActorClass, new Dictionary<string, object?>
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.MyRepCollisionEnabled] = Carryables.CollisionEnabled,
        });
        ActorSpawn spawn = new(Guid(carryable.Index), Archetype(carryable), 0, carryable.Location, carryable.Rotation);
        return new ActorInitialization(spawn, null, [actor]).ToBunch(channel, sequence, []);
    }

    /// <summary>Names an object's components.</summary>
    /// <param name="carryable">The object.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(WorldCarryable carryable)
    {
        ArgumentNullException.ThrowIfNull(carryable);
        ulong actor = Guid(carryable.Index);
        (ulong Offset, string Name)[] components =
        [
            (CarryOffset, Carryables.CarryComponent),
            (TransformOffset, Carryables.TransformComponent),
            (CarryInteractionOffset, Carryables.CarryInteraction),
            (MeshOffset, Carryables.Mesh),
            (DropInteractionOffset, Carryables.DropInteraction),
        ];
        ObjectExports exports = new([new DynamicActorExport(actor), .. components.Select(component => new StableSubobjectExport(actor + component.Offset, actor, component.Name, 0))]);
        return Bunches.Exports(exports, [.. components.Select(component => actor + component.Offset)]);
    }

    /// <summary>
    /// The state of an object: where it is, who carries it, and its interactions. One that lies there can be picked up; one in a
    /// raider's hands can be put down, by that raider.
    /// </summary>
    /// <param name="carryable">The object.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch StateBunch(WorldCarryable carryable, int channel)
    {
        ArgumentNullException.ThrowIfNull(carryable);
        ulong actor = Guid(carryable.Index);
        ulong mesh = actor + MeshOffset;
        Dictionary<ulong, string> meshes = new() { [mesh] = Carryables.MeshClass };
        bool carried = carryable.Carrier is not null;
        ulong carrier = carryable.Carrier is { } player && _state.FindPlayer(player) is { } raider ? raider.Pawn : 0;
        StableSubobjectContent[] contents =
        [
            Component(CarryOffset, Carryables.CarryComponentClass, new Dictionary<string, object?> { [PropertyNames.RepCourier] = carrier },
                carrier == 0 ? null : _state.Objects([carrier])),
            Component(CarryInteractionOffset, Carryables.InteractionClass, new Dictionary<string, object?>
            {
                [PropertyNames.AttachParent] = mesh,
                [PropertyNames.CurrentInteractionState] = (ulong)(carried ? CurrentInteractionState.Disabled : CurrentInteractionState.Idle),
                [PropertyNames.ProxyPromptComponentOrStyle] = new ComponentOrStyle(mesh),
            }, meshes),
            Component(DropInteractionOffset, Carryables.InteractionClass, new Dictionary<string, object?>
            {
                [PropertyNames.AttachParent] = mesh,
                [PropertyNames.InteractionAccess] = (ulong)InteractionAccess.AllowedById,
                [PropertyNames.CurrentInteractionState] = (ulong)(carried ? CurrentInteractionState.Idle : CurrentInteractionState.Disabled),
            }, meshes),
            .. carried ? (StableSubobjectContent[])[] : [Place(carryable)],
        ];
        return Bunches.Actor(channel, writer =>
        {
            foreach (StableSubobjectContent content in contents)
            {
                content.Write(writer);
            }
        });

        StableSubobjectContent Component(ulong offset, string path, Dictionary<string, object?> values, Dictionary<ulong, string>? objects) =>
            new(actor + offset, _replication.Encode(path, values, objects));
    }

    /// <summary>Where an object that flies or falls is; clients move it there smoothly.</summary>
    /// <param name="carryable">The object.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch MovementBunch(WorldCarryable carryable, int channel)
    {
        ArgumentNullException.ThrowIfNull(carryable);
        return Bunches.Actor(channel, Place(carryable).Write);
    }

    /// <summary>Destroys an object whose channel is closed (dormant) on the client: opens and closes it naming only the actor.</summary>
    /// <param name="index">Index of the object.</param>
    /// <param name="channel">A free channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch DestroyBunch(int index, int channel)
    {
        BitWriter writer = new();
        NetGuid.Write(writer, Guid(index));
        return new ChannelBunch(channel, writer.ToArray(), writer.Length) { Name = ChannelName.Actor, Opened = true, CloseReason = Bunches.Destroyed };
    }

    private StableSubobjectContent Place(WorldCarryable carryable) => new(Guid(carryable.Index) + TransformOffset,
        _replication.Encode(Carryables.TransformComponentClass, new Dictionary<string, object?>
        {
            [PropertyNames.ReplicatedRootTransform] = new ReplicatedTransform(carryable.Location, carryable.Rotation) { Unsettled = carryable.Falling },
        }));
}
