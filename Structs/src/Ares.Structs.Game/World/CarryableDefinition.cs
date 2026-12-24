using System.Collections.Immutable;
using Ares.Structs.Game.Loot;

namespace Ares.Structs.Game.World;

/// <summary>A class of objects raiders carry in their hands (<see cref="Carryables"/>).</summary>
/// <param name="Class">Path of the class.</param>
/// <param name="Tags">
/// Its gameplay tags (<c>UCarryableComponent.Tags</c>), by name: a device takes an object that has one of the tags it accepts,
/// or a tag below one.
/// </param>
/// <param name="Body">The outline of its mesh, which it falls and lies with; null when the mesh has no collision.</param>
public sealed record CarryableDefinition(string Class, ImmutableArray<string> Tags, PickupBody? Body)
{
    /// <summary>Whether an object of the class has a tag, or one below it.</summary>
    /// <param name="tag">Name of the tag.</param>
    /// <returns>True when it has.</returns>
    public bool Has(string tag)
    {
        ArgumentException.ThrowIfNullOrEmpty(tag);
        return Tags.Any(own => own.StartsWith(tag, StringComparison.OrdinalIgnoreCase) && (own.Length == tag.Length || own[tag.Length] == '.'));
    }
}
