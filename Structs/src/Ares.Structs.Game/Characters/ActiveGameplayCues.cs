using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>A gameplay cue an ability keeps playing: its tag, the tags of what plays it and the ability.</summary>
/// <param name="CueTag">The cue's tag.</param>
/// <param name="SourceTags">The tags of its source, in the order its container has them.</param>
/// <param name="SourceObject">The object it comes from: the ability's class.</param>
public sealed record SourcedGameplayCue(NetGameplayTag CueTag, IReadOnlyList<NetGameplayTag> SourceTags, NetObjectReference SourceObject);

/// <summary>
/// The gameplay cues that go on on an ability system component (<c>ActiveGameplayCues</c>, a fast array), as an ability
/// adds and removes one. An added cue is its array element and, in the same block, the call
/// <c>NetMulticast_InvokeGameplayCueAdded_WithParams</c>; a removed one is the array's change alone. The cue parameters are
/// written by their own serializer: the bits of the members that follow, the source tags, the target tags, then the
/// members, here the source object only.
/// </summary>
public static class ActiveGameplayCues
{
    /// <summary>Most tags a tag container sends.</summary>
    public const int MaxTags = (1 << TagCountBits) - 1;

    private const int TagCountBits = 6;
    private const int PredictionKeyBits = 2;
    private const int SourceObjectBit = 7;

    // Members of an element, numbered from 1 in the order they are sent.
    private const uint CueTagMember = 1;
    private const uint PredictionKeyMember = 2;
    private const uint ParametersMember = 3;
    private const uint End = 0;

    private static readonly NetFieldTable s_fields = new(GameReplication.Catalog, CharacterDefaults.AbilitySystem.Class);
    private static readonly int s_array = s_fields.Field(PropertyNames.ActiveGameplayCues).Index;
    private static readonly int s_added = s_fields.Field(FunctionNames.NetMulticastInvokeGameplayCueAddedWithParams).RequireDirection(RpcDirection.Multicast).Index;

    /// <summary>Adds a cue.</summary>
    /// <param name="cue">The cue.</param>
    /// <param name="arrayKey">The array's key after the change.</param>
    /// <param name="baseKey">The array's key before it.</param>
    /// <param name="replicationId">The new element's id.</param>
    /// <returns>The ability system component's block.</returns>
    public static ActorContentBlock Added(SourcedGameplayCue cue, int arrayKey, int baseKey, int replicationId)
    {
        ArgumentNullException.ThrowIfNull(cue);
        if (cue.SourceTags.Count is < 1 or > MaxTags || cue.SourceObject.Guid == 0)
        {
            throw new InvalidPacketException("A sourced gameplay cue needs source tags and a source object");
        }

        BitWriter array = new();
        WriteHeader(array, arrayKey, baseKey, 0, 1);
        WriteInt(array, replicationId);
        array.WriteBit(true); // Set on every element.
        array.WritePacked(CueTagMember);
        cue.CueTag.Write(array);
        array.WritePacked(PredictionKeyMember);
        array.WriteBits(0, PredictionKeyBits);
        array.WritePacked(ParametersMember);
        WriteParameters(array, cue);
        array.WritePacked(End);

        BitWriter call = new();
        call.WriteBit(true);
        cue.CueTag.Write(call);
        call.WriteBit(true);
        call.WriteBits(0, PredictionKeyBits);
        call.WriteBit(true);
        WriteParameters(call, cue);
        return Block(new ActorFieldPayload(s_array, array.ToArray(), array.Length), new ActorFieldPayload(s_added, call.ToArray(), call.Length));
    }

    /// <summary>Removes a cue.</summary>
    /// <param name="arrayKey">The array's key after the change.</param>
    /// <param name="baseKey">The array's key before it.</param>
    /// <param name="replicationId">The element's id.</param>
    /// <returns>The ability system component's block.</returns>
    public static ActorContentBlock Removed(int arrayKey, int baseKey, int replicationId)
    {
        BitWriter array = new();
        WriteHeader(array, arrayKey, baseKey, 1, 0);
        WriteInt(array, replicationId);
        return Block(new ActorFieldPayload(s_array, array.ToArray(), array.Length));
    }

    private static void WriteParameters(BitWriter writer, SourcedGameplayCue cue)
    {
        writer.WriteBits(1U << SourceObjectBit, GameplayCueParameters.MemberBits);
        writer.WriteBit(false); // The source tags are not empty.
        writer.WriteBits((uint)cue.SourceTags.Count, TagCountBits);
        foreach (NetGameplayTag tag in cue.SourceTags)
        {
            tag.Write(writer);
        }

        writer.WriteBit(true); // No target tags.
        cue.SourceObject.Write(writer);
    }

    private static void WriteHeader(BitWriter writer, int arrayKey, int baseKey, int removed, int changed)
    {
        writer.WriteBit(true); // The delta-struct form.
        WriteInt(writer, arrayKey);
        WriteInt(writer, baseKey);
        writer.WriteBit(false);
        WriteInt(writer, removed);
        WriteInt(writer, changed);
    }

    private static void WriteInt(BitWriter writer, int value) => writer.WriteBits(unchecked((uint)value), 32);

    private static ActorContentBlock Block(params ReadOnlySpan<ActorFieldPayload> fields)
    {
        BitWriter writer = new();
        foreach (ActorFieldPayload field in fields)
        {
            field.Write(writer, s_fields.Count);
        }

        return new ActorContentBlock(writer.ToArray(), writer.Length, false);
    }
}
