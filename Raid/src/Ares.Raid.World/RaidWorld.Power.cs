using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>What gives the raid's doors and devices power, and what players pay for it.</content>
public sealed partial class RaidWorld
{
    /// <summary>The switches, relays and powered doors of the raid, such as the Locked Gate's, or null in a raid without any.</summary>
    public PowerCircuitStates? Circuits { get; }

    /// <summary>How clients get the switches and relays, or null on a map without any.</summary>
    public PowerCircuitCatalog? CircuitCatalog { get; }

    /// <summary>The generators of the raid, such as the launch towers', or null in a raid without any.</summary>
    public PowerGeneratorStates? Generators { get; }

    /// <summary>How clients get the generators, or null on a map without any.</summary>
    public PowerGeneratorCatalog? GeneratorCatalog { get; }

    /// <summary>
    /// The items the raid's switches ask for that nothing in it gives, so that a circuit stays without power unless a player
    /// brings them: the operator's loot settings can leave out the containers that hold them, or fill them with something else.
    /// </summary>
    /// <returns>Their technical names, in switch order; none in a raid without switches.</returns>
    public IReadOnlyList<string> MissingSwitchItems()
    {
        if (Circuits is null)
        {
            return [];
        }

        HashSet<int> given = [.. Loot.Containers.SelectMany(container => container.Contents.Stacks).Concat(LooseLoot.Placements.Select(placed => placed.Stack))
            .Select(stack => stack.Item.UsableIndex)];
        return
        [
            .. Enumerable.Range(0, CircuitCatalog!.Switches).SelectMany(CircuitCatalog.Keys)
                .Where(key => !key.AssetIndexes.Any(index => given.Contains(index)))
                .Select(key => GameData.Data.Items.All[key.AssetIndexes.Min()].TechnicalName)
                .Distinct(StringComparer.Ordinal),
        ];
    }

    /// <summary>Whether a player has an object in their hands that the drop box of a generator takes.</summary>
    /// <param name="player">User id of the player.</param>
    /// <param name="generator">Generator index.</param>
    /// <returns>True when they have.</returns>
    internal bool CarriesFor(long player, int generator) => Accepted(player, generator) is not null;

    // Takes the object out of the hands of the player who puts it into a generator, unless they hold none by now.
    private bool TakeForGenerator(long player, int generator) => Accepted(player, generator) is { } tag && Carryables.Take(player, tag) is not null;

    // The tag for which a generator takes the object a player holds, or null when it does not.
    private string? Accepted(long player, int generator) => Generators!.Design(generator).Box.Accepts.FirstOrDefault(tag => Carryables.HeldBy(player, tag) is not null);

    // Takes the items a switch asks for from the player who used it, unless one is missing by now.
    private bool PayForSwitch(long player, int device)
    {
        if (Player(player)?.Inventory is not { } inventory || !UnlockKeys.Carried(inventory, CircuitCatalog!.Keys(device)))
        {
            return false;
        }

        UnlockKeys.Consume(inventory, CircuitCatalog.Keys(device));
        return true;
    }
}
