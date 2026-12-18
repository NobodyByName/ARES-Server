using System.Collections.Immutable;
using Ares.GameDataExtract.Movement;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the ammunition items the character's inventory state counts, in order: the <c>AmmoAssets</c> list of the local
/// simulation logic's root export (<see cref="MovementAssets.SimulationLogicPackage"/>), which the inventory node copies.
/// A firearm's ammunition index is its ammunition item's position in that list, and the inventory state's reserve array
/// holds the carried rounds of each entry in the same order. Entries are kept by asset name, which is a usable item's
/// technical name; the list also names ammunition that is no usable item (bow arrows).
/// </summary>
internal static class AmmoTypeReader
{
    private const string LogicClass = "UPioneerCharacterLocalSimLogic";
    private const string AmmoAssets = "AmmoAssets";

    /// <summary>Reads the list as the asset names of the ammunition items.</summary>
    /// <param name="sources">The item sources.</param>
    /// <returns>The asset names, in list order.</returns>
    /// <exception cref="InvalidDataException">The list is missing or empty, or an entry is no package import.</exception>
    public static ImmutableArray<string> Read(ItemSources sources)
    {
        ArgumentNullException.ThrowIfNull(sources);
        CookedPackage logic = MovementPackages.Load(sources.Packages, MovementAssets.SimulationLogicPackage);
        ZenExport root = MovementPackages.Named(logic, MovementPackages.ShortName(MovementAssets.SimulationLogicPackage));
        StructSchema full = sources.Layouts.Schemas().Of(LogicClass);
        int last = full.Members.Select((member, index) => (member, index)).FirstOrDefault(entry => entry.member?.Name == AmmoAssets, (null, -1)).index;
        if (last < 0)
        {
            throw new InvalidDataException($"{LogicClass} has no {AmmoAssets} member");
        }

        // The members after the list are not needed, and the native ones among them have no known layout.
        StructSchema prefix = new(full.Name, [.. full.Members.Select((member, index) => index <= last ? member : null)], full.Super);
        PropertyBag values = PropertyReader.ReadPrefix(logic, CookedPackage.StartOf(root), prefix, out _);
        object[] listed = values.Get<object[]>(AmmoAssets, []);
        return listed.Length == 0
            ? throw new InvalidDataException($"{logic.Name}: the ammunition list is empty")
            : [.. listed.Select(entry => MovementPackages.ShortName(ItemSources.ImportedPackage(logic, (ObjectReference)entry)))];
    }
}
