using Ares.Common.GameData;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The characters' emotes: the emote component's exports, its content for an emote (the animation data and the voice
/// line's dialogue data), the emote ability's tag in the character's tag counts while an emote plays, the emote list and
/// the confirmation of an emote activation for the character's own client.
/// </summary>
public sealed partial class WorldState
{
    /// <summary>Exports naming the character's emote component.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The exports and the component id.</returns>
    public (ObjectExports Exports, ulong Root) EmoteExports(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        return (new ObjectExports([
            new DynamicActorExport(player.Pawn),
            new StableSubobjectExport(player.Emote, player.Pawn, EmoteProtocol.ComponentName, Replication.Catalog.Class(EmoteProtocol.ComponentClass).Checksum),
        ]), player.Emote);
    }

    /// <summary>
    /// The emote component's content for an emote: its dialogue data (the voice line: the emote's asset id, who it
    /// answers and when it started) and its animation data (the emote's sequences and how they play, with the
    /// activation's dirty flag). The animation sequences must be exported first (<see cref="WorldImports.Animations"/>).
    /// </summary>
    /// <param name="player">The character's player.</param>
    /// <param name="emote">The emote.</param>
    /// <returns>The content.</returns>
    public StableSubobjectContent EmoteContent(WorldPlayer player, PlayerEmote emote)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(emote);
        const string Dialogue = PropertyNames.DialogueData;
        Dictionary<string, object?> values = new()
        {
            [$"{Dialogue}.{PropertyNames.EmoteAssetId}"] = emote.Emote.AssetId,
            [$"{Dialogue}.{PropertyNames.QuickReplyState}"] = (ulong)emote.QuickReply,
            [$"{Dialogue}.{PropertyNames.ServerTimeStamp}"] = emote.ServerTimeStamp,
        };
        Dictionary<ulong, string> objects = Objects([]);
        string sequenceClass = WorldImports.AnimationSequenceClass(Replication.Catalog);
        const string Animation = PropertyNames.EmoteAnimationData;
        (string Member, string? Path)[] sequences =
        [
            (PropertyNames.Enter, emote.Emote.Animation.Enter),
            (PropertyNames.Loop, emote.Emote.Animation.Loop),
            (PropertyNames.AnimSequence, emote.Emote.Animation.AnimSequence),
        ];
        foreach ((string member, string? path) in sequences)
        {
            ulong sequence = path is null ? 0 : _imports.Animations[path];
            values[$"{Animation}.{member}"] = sequence;
            if (sequence != 0)
            {
                objects[sequence] = sequenceClass;
            }
        }

        values[$"{Animation}.{PropertyNames.AnimTag}"] = new GameplayTag(emote.Emote.Animation.AnimTag ?? "");
        values[$"{Animation}.{PropertyNames.Looping}"] = emote.Emote.Animation.Looping;
        values[$"{Animation}.{PropertyNames.IsFullbody}"] = emote.Emote.Animation.Fullbody;
        values[$"{Animation}.{PropertyNames.IsSyncedEmote}"] = emote.Emote.Synced;
        values[$"{Animation}.{PropertyNames.HighestAllowedLocoMode}"] = (ulong)emote.Emote.HighestAllowedLocoMode;
        values[$"{Animation}.{PropertyNames.AllowInCrouch}"] = emote.Emote.AllowInCrouch;
        values[$"{Animation}.{PropertyNames.DirtyFlag}"] = emote.DirtyFlag;

        return new StableSubobjectContent(player.Emote, Replication.Encode(EmoteProtocol.ComponentClass, values, objects));
    }

    /// <summary>
    /// The emote ability's tag added to or removed from the character's tag counts as other clients see them: their
    /// animation graphs play the emote only while the character has it.
    /// </summary>
    /// <param name="player">The character's player.</param>
    /// <param name="emoteTag">The emote ability's tag (<see cref="ResolvedGameNames.AbilityEmoteTag"/>).</param>
    /// <param name="playing">Whether an emote starts playing (the tag is added) or stops (it is removed).</param>
    /// <returns>The ability system's content.</returns>
    public StableSubobjectContent EmoteTagChange(WorldPlayer player, NetGameplayTag emoteTag, bool playing)
    {
        ArgumentNullException.ThrowIfNull(player);
        NetGameplayTag[] tag = [emoteTag];
        GameplayTagCountDelta change = playing ? new GameplayTagCountDelta([], tag) : new GameplayTagCountDelta(tag, []);
        return new StableSubobjectContent(player.AbilitySystem, Field(CharacterDefaults.AbilitySystem.Class, PropertyNames.GameplayTagCountContainer, change.Write));
    }

    /// <summary>
    /// The character's emote list for its own client (<c>Client_SetEmoteActions</c> on the emote component): the emotes'
    /// asset ids, in the order the index of the client's emote picks points into.
    /// </summary>
    /// <param name="player">The character's player.</param>
    /// <param name="emotes">The emotes.</param>
    /// <returns>The call.</returns>
    public StableSubobjectContent EmoteActions(WorldPlayer player, IEnumerable<EmoteDefinition> emotes)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(emotes);
        Dictionary<string, object?> list = new() { [PropertyNames.AssetIds] = emotes.Select(emote => (object?)emote.AssetId).ToArray() };
        return new StableSubobjectContent(player.Emote, Replication.Calls(Objects([])).Call(EmoteProtocol.ComponentClass, FunctionNames.ClientSetEmoteActions,
            new Dictionary<string, object?> { [PropertyNames.InEmoteActions] = list }, RpcDirection.Client));
    }

    /// <summary>
    /// Confirms an ability activation the character's own client predicted (<c>ClientActivateAbilitySucceed</c> on its
    /// ability system), with the activation's spec handle and prediction key.
    /// </summary>
    /// <param name="player">The character's player.</param>
    /// <param name="handle">The ability's spec handle.</param>
    /// <param name="key">The client's prediction key of the activation.</param>
    /// <returns>The call.</returns>
    public StableSubobjectContent AbilityActivationConfirmed(WorldPlayer player, int handle, PredictionKey key)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(key);
        return new StableSubobjectContent(player.AbilitySystem, Replication.Calls(Objects([])).Call(CharacterDefaults.AbilitySystem.Class,
            FunctionNames.ClientActivateAbilitySucceed, new Dictionary<string, object?>
            {
                [PropertyNames.AbilityToActivate] = new Dictionary<string, object?> { [PropertyNames.Handle] = handle },
                [PropertyNames.PredictionKey] = key,
            }, RpcDirection.Client));
    }
}
