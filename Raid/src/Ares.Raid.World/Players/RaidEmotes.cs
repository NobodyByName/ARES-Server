using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>
/// The emotes a raid plays: the character's emote list, which the server sends each client at join and the index a
/// client picks an emote by points into (the game's default wheel; without one, the character's fallback list without
/// sprays, as clients that are sent no list have it); the selfie emotes; the animation sequences of both; and the spec
/// handle of the emote ability among the abilities a character is granted.
/// </summary>
public sealed class RaidEmotes
{
    /// <summary>Builds the list from the game's emotes.</summary>
    /// <param name="emotes">The game's emotes and default lists.</param>
    public RaidEmotes(EmoteCatalog emotes)
    {
        ArgumentNullException.ThrowIfNull(emotes);
        EmoteDefinition[] wheel = [.. emotes.DefaultWheel.OfType<EmoteDefinition>()];
        List = wheel.Length != 0 ? [.. wheel] : [.. emotes.DefaultEmotes.Where(emote => emote.EmoteType != EmoteProtocol.SprayType)];
        Selfies = [.. emotes.DefaultSelfieEmotes.Where(emote => emote.EmoteType == EmoteProtocol.SelfieType)];
        Animations = [.. List.Concat(Selfies).SelectMany(Sequences).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>
    /// Spec handle of the emote ability: abilities are granted in <see cref="DefaultAbilities.Raider"/> order with handles
    /// counted from 1.
    /// </summary>
    public static int AbilityHandle { get; } = DefaultAbilityIndex() + 1;

    /// <summary>The emotes a client picks by index, in list order.</summary>
    public ImmutableArray<EmoteDefinition> List { get; }

    /// <summary>
    /// The emotes a client picks by index while its camera is turned to the raider, in list order. Every client has this list
    /// from the game's files, so it is never sent.
    /// </summary>
    public ImmutableArray<EmoteDefinition> Selfies { get; }

    /// <summary>Object paths of the animation sequences of <see cref="List"/> and <see cref="Selfies"/>, each once.</summary>
    public ImmutableArray<string> Animations { get; }

    /// <summary>The animation sequences an emote names, in member order (enter, loop, single sequence).</summary>
    /// <param name="emote">The emote.</param>
    /// <returns>Object paths of the sequences it sets.</returns>
    public static IEnumerable<string> Sequences(EmoteDefinition emote)
    {
        ArgumentNullException.ThrowIfNull(emote);
        return ((string?[])[emote.Animation.Enter, emote.Animation.Loop, emote.Animation.AnimSequence]).OfType<string>();
    }

    private static int DefaultAbilityIndex()
    {
        int index = DefaultAbilities.Raider.ToList().FindIndex(grant => grant is { Package: EmoteProtocol.AbilityPackage, ClassName: EmoteProtocol.AbilityClassName });
        return index >= 0 ? index : throw new InvalidOperationException("The Raider is granted no emote ability");
    }
}
