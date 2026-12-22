using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.GameplayTags;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Actors;

/// <summary>How the ARCs with a flamethrower use it: the flamethrower (game data) and the profile (content) of each.</summary>
/// <param name="data">The loaded game data.</param>
/// <param name="profiles">The profile of each ARC with a flamethrower.</param>
public sealed class ArcFlameData(GameDataSet data, IReadOnlyDictionary<ArcClass, ArcFlameProfile> profiles)
{
    private readonly GameDataSet _data = data ?? throw new ArgumentNullException(nameof(data));

    /// <summary>
    /// An ARC's flamethrower: the first of its game data whose state machine is the one its class knows the states of.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The flamethrower and its profile, or null for an ARC without either.</returns>
    public (ArcFlame Flame, ArcFlameProfile Profile)? Of(ArcClass arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArcFlame? flame = arc.Flamethrower is { } known
            ? _data.ArcFlames.ByClass.GetValueOrDefault(arc.Class.Class)?.Flames.FirstOrDefault(flame => flame.StateMachineClass == known.StateMachineClass)
            : null;
        return flame is not null && profiles.GetValueOrDefault(arc) is { } profile ? (flame, profile) : null;
    }

    /// <summary>The gameplay cue of an ARC's flame: the tags of the part it leaves, then the flamethrower's.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="ability">Static id of its flamethrower's ability class.</param>
    /// <returns>The cue, or null for an ARC without a flamethrower.</returns>
    /// <exception cref="GameDataException">The game data lacks one of its tags.</exception>
    public SourcedGameplayCue? Cue(ArcClass arc, ulong ability)
    {
        if (Of(arc) is not { } thrower)
        {
            return null;
        }

        IReadOnlyList<string> part = _data.ArcDamage.ByClass[arc.Class.Class].Parts[thrower.Flame.PartIds[0]].Tags;
        return new SourcedGameplayCue(Tag(GameNames.BurningTags.Flame), [.. part.Select(Tag), Tag(GameNames.BurningTags.Flamethrower)], new NetObjectReference(ability));
    }

    private NetGameplayTag Tag(string name) => _data.GameplayTags.Find(name) ?? throw new GameDataException($"The game data has no gameplay tag {name}");
}
