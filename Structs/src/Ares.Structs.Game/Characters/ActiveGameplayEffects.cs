using Ares.Structs.Core.Serialization;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// An effect in the ability component's list of active effects. By default it is applied with no instigator at level 0
/// and sends its empty attribute, modifier and granted-ability arrays.
/// </summary>
/// <param name="ReplicationId">Element replication id (unique in the list).</param>
/// <param name="Definition">Exported class default object of the effect.</param>
/// <param name="Duration">How long the effect lasts, in seconds. The server ends it; clients do not.</param>
/// <param name="StartServerWorldTime">Server world time the effect started at, in seconds.</param>
public readonly record struct ActiveEffect(int ReplicationId, ulong Definition, float Duration, float StartServerWorldTime)
{
    /// <summary>Seconds between two executions of a periodic effect; 0 for an effect that does not repeat.</summary>
    public float Period { get; init; }

    /// <summary>Network id of the actor that applied the effect (its context's <c>Instigator</c>); 0 for none.</summary>
    public ulong Instigator { get; init; }

    /// <summary>Network id of what applied the effect (its context's <c>EffectCauser</c>); 0 for none.</summary>
    public ulong EffectCauser { get; init; }

    /// <summary>The effect's level.</summary>
    public float Level { get; init; }

    /// <summary>
    /// The magnitude of each modifier of the effect's class, in the class's order. A client drops the modifiers of an effect
    /// that does not name as many as its class has.
    /// </summary>
    public IReadOnlyList<float> ModifierMagnitudes { get; init; } = [];

    /// <summary>
    /// Whether the element sends its empty arrays (modified attributes, modifiers, granted ability specs and handles); an
    /// effect a character applies to itself leaves them out.
    /// </summary>
    public bool SendsEmptyArrays { get; init; } = true;
}

/// <summary>
/// The effect a character carries while it spawns in. It grants the tags that keep the character immobile and its
/// input disabled; while they are set, the client turns the character's body to the view direction.
/// </summary>
public static class SpawnInEffect
{
    /// <summary>How long a spawning character carries the effect, in seconds.</summary>
    public const float Seconds = 4.0f;

    /// <summary>The effect's class.</summary>
    public static AbilityGrant ClassDefault { get; } = new("/Script/Angelscript", "CharacterSpawnInEffect");
}

/// <summary>
/// The ability component's active effects (<c>ActiveGameplayEffects</c>), a fast array sent through its own delta
/// serializer, each element as a stream of numbered members. The list's replication key starts at 1 and grows by one
/// with each element added or removed. This game's fast-array header has one more bit after the base replication key
/// than the stock engine's.
/// </summary>
public static class ActiveGameplayEffects
{
    /// <summary>Largest number of elements in one update.</summary>
    public const int MaxEffects = 64;

    /// <summary>The list's replication key before its first change.</summary>
    public const int InitialKey = 1;

    /// <summary>The level of an effect applied at its default level.</summary>
    public const float DefaultLevel = 1;

    /// <summary>The duration of an effect that lasts until it is removed (<c>FGameplayEffectConstants::INFINITE_DURATION</c>).</summary>
    public const float InfiniteDuration = -1;

    private const int ContextBits = 12;
    private const uint UnknownContext = 2;
    private const int ContextReplicatedMembers = 7;
    private const uint ContextInstigatorBit = 1 << 0;
    private const uint ContextEffectCauserBit = 1 << 1;

    // Members of an element, numbered from 1 in the order they are sent.
    private enum Member
    {
        End,
        Definition,
        ModifiedAttributes,
        Duration,
        Period,
        ChanceToApplyToTarget,
        DynamicGrantedTags,
        DynamicAssetTags,
        Modifiers,
        StackCount,
        GrantedAbilitySpecs,
        EffectContext,
        Level,
        PredictionKey,
        GrantedAbilityHandles,
        StartServerWorldTime,
    }

    /// <summary>Writes the field payload that adds effects to the list.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="arrayKey">The list's replication key after the change.</param>
    /// <param name="baseKey">The list's replication key the client last received (0 before the first update).</param>
    /// <param name="effects">The added effects.</param>
    public static void WriteAdded(BitWriter writer, int arrayKey, int baseKey, IReadOnlyList<ActiveEffect> effects)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(effects);
        if (effects.Count is < 1 or > MaxEffects
            || effects.Any(effect => effect.Definition < 3 || !NetGuid.IsStatic(effect.Definition) || !float.IsFinite(effect.Duration)
                || !float.IsFinite(effect.StartServerWorldTime) || !float.IsFinite(effect.Period) || effect.Period < 0 || !float.IsFinite(effect.Level)
                || !effect.ModifierMagnitudes.All(float.IsFinite)))
        {
            throw new InvalidPacketException("Invalid effect list");
        }

        WriteHeader(writer, arrayKey, baseKey, 0, effects.Count);
        foreach (ActiveEffect effect in effects)
        {
            WriteInt(writer, effect.ReplicationId);
            writer.WriteBit(true); // Unknown; set on every element.
            WriteMember(writer, Member.Definition);
            NetGuid.Write(writer, effect.Definition);
            WriteEmptyArray(writer, Member.ModifiedAttributes, effect.SendsEmptyArrays);
            WriteFloat(writer, Member.Duration, effect.Duration);
            WriteFloat(writer, Member.Period, effect.Period);
            WriteFloat(writer, Member.ChanceToApplyToTarget, 1);
            WriteMember(writer, Member.DynamicGrantedTags);
            writer.WriteBit(true); // No tags.
            WriteMember(writer, Member.DynamicAssetTags);
            writer.WriteBit(true); // No tags.
            WriteModifiers(writer, effect);
            WriteMember(writer, Member.StackCount);
            WriteInt(writer, 1);
            WriteEmptyArray(writer, Member.GrantedAbilitySpecs, effect.SendsEmptyArrays);
            WriteContext(writer, effect);
            WriteFloat(writer, Member.Level, effect.Level);
            WriteMember(writer, Member.PredictionKey);
            writer.WriteBits(0, 2); // Not predicted.
            WriteEmptyArray(writer, Member.GrantedAbilityHandles, effect.SendsEmptyArrays);
            WriteFloat(writer, Member.StartServerWorldTime, effect.StartServerWorldTime);
            WriteMember(writer, Member.End);
        }
    }

    /// <summary>Writes the field payload that removes effects from the list.</summary>
    /// <param name="writer">Destination.</param>
    /// <param name="arrayKey">The list's replication key after the change.</param>
    /// <param name="baseKey">The list's replication key the client last received.</param>
    /// <param name="replicationIds">Replication ids of the removed elements.</param>
    public static void WriteRemoved(BitWriter writer, int arrayKey, int baseKey, IReadOnlyList<int> replicationIds)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(replicationIds);
        if (replicationIds.Count is < 1 or > MaxEffects)
        {
            throw new InvalidPacketException("Invalid effect list");
        }

        WriteHeader(writer, arrayKey, baseKey, replicationIds.Count, 0);
        foreach (int id in replicationIds)
        {
            WriteInt(writer, id);
        }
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

    // The context: the game's own member, then the replicated members present (instigator and causer by network id).
    private static void WriteContext(BitWriter writer, ActiveEffect effect)
    {
        WriteMember(writer, Member.EffectContext);
        writer.WriteBit(true); // Has a context.
        writer.WriteBits(UnknownContext, ContextBits);
        writer.WriteBits((effect.Instigator != 0 ? ContextInstigatorBit : 0) | (effect.EffectCauser != 0 ? ContextEffectCauserBit : 0), ContextReplicatedMembers);
        if (effect.Instigator != 0)
        {
            NetGuid.Write(writer, effect.Instigator);
        }

        if (effect.EffectCauser != 0)
        {
            NetGuid.Write(writer, effect.EffectCauser);
        }
    }

    // Each modifier has one replicated member, its magnitude: the array numbers them from 1.
    private static void WriteModifiers(BitWriter writer, ActiveEffect effect)
    {
        IReadOnlyList<float> magnitudes = effect.ModifierMagnitudes;
        if (magnitudes.Count == 0)
        {
            WriteEmptyArray(writer, Member.Modifiers, effect.SendsEmptyArrays);
            return;
        }

        WriteMember(writer, Member.Modifiers);
        writer.WriteBits((uint)magnitudes.Count, 16);
        for (int index = 0; index < magnitudes.Count; index++)
        {
            writer.WritePacked((uint)index + 1);
            writer.WriteBits(BitConverter.SingleToUInt32Bits(magnitudes[index]), 32);
        }

        WriteMember(writer, Member.End);
    }

    private static void WriteEmptyArray(BitWriter writer, Member member, bool sent)
    {
        if (!sent)
        {
            return;
        }

        WriteMember(writer, member);
        writer.WriteBits(0, 16); // Element count.
        WriteMember(writer, Member.End);
    }

    private static void WriteFloat(BitWriter writer, Member member, float value)
    {
        WriteMember(writer, member);
        writer.WriteBits(BitConverter.SingleToUInt32Bits(value), 32);
    }

    private static void WriteMember(BitWriter writer, Member member) => writer.WritePacked((uint)member);

    private static void WriteInt(BitWriter writer, int value) => writer.WriteBits(unchecked((uint)value), 32);
}
