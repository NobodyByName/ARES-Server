using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>Reads the items an interaction asks for (<c>UStandardInteractionComponent.RequiredItems</c>).</summary>
internal static class InteractionItems
{
    /// <summary>The items <paramref name="interaction"/> asks for, over its archetypes; empty when it asks for none.</summary>
    /// <exception cref="InvalidDataException">An item names no item class, or it asks for fewer than one.</exception>
    public static ImmutableArray<DoorUnlockItem> Read(MapRuleSources sources, ExportRef interaction)
    {
        ImmutableArray<DoorUnlockItem>.Builder items = ImmutableArray.CreateBuilder<DoorUnlockItem>();
        if (sources.Nearest(interaction, HatchMembers.RequiredItems) is not { } stored)
        {
            return [];
        }

        foreach (PropertyBag item in stored.Values.Get<object[]>(HatchMembers.RequiredItems, []).Cast<PropertyBag>())
        {
            // The reference is resolved in the package of the object that lists the item.
            ObjectReference reference = item.Get(DoorUnlockMembers.RequiredItem, new ObjectReference(0));
            ExportRef type = sources.Packages.Reference(stored.Package, reference.Value) ?? throw new InvalidDataException($"{interaction.Path}: a required item names no item class");
            int amount = item.Get(DoorUnlockMembers.RequiredAmount, 0);
            items.Add(amount >= 1
                ? new DoorUnlockItem(type.Path, amount, item.Get(DoorUnlockMembers.ConsumeItemOnInteract, false))
                : throw new InvalidDataException($"{interaction.Path}: a required item asks for {amount} items"));
        }

        return items.ToImmutable();
    }
}
