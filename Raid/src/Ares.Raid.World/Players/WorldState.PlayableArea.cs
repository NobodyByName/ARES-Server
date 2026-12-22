using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The characters' registration to the raid's playable area: the exports of the component that keeps to it and the call
/// that tells the character's own client which area that is.
/// </summary>
public sealed partial class WorldState
{
    /// <summary>Exports naming the character's playable area component.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The exports; the component is their root.</returns>
    public ObjectExports PlayableAreaExports(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        return new ObjectExports([
            new DynamicActorExport(player.Pawn),
            new StableSubobjectExport(player.PlayableAreaAgent, player.Pawn, PlayableAreaClasses.AgentComponentName,
                Replication.Catalog.Class(ClassPaths.PlayableAreaAgentComponent).Checksum),
        ]);
    }

    /// <summary>
    /// Registers the character to the raid's playable area on its own client (<c>ClientRegisterToPlayableAreas</c>), which
    /// from then on shows its player when the character is outside. The client takes it only for a character it controls.
    /// </summary>
    /// <param name="player">The character's player.</param>
    /// <returns>The call.</returns>
    public StableSubobjectContent PlayableAreaRegistration(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        ulong area = _imports.PlayableAreaGuid;
        Dictionary<string, object?> areas = new() { [PropertyNames.Array] = (object?[])[area] };
        ActorContentBlock call = Replication.Calls(new Dictionary<ulong, string> { [area] = ClassPaths.PlayableAreaLimiter })
            .Call(ClassPaths.PlayableAreaAgentComponent, FunctionNames.ClientRegisterToPlayableAreas,
                new Dictionary<string, object?> { [PropertyNames.InPlayableAreas] = areas }, RpcDirection.Client);
        return new StableSubobjectContent(player.PlayableAreaAgent, call);
    }
}
