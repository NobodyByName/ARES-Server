using System.Collections.Immutable;
using Ares.Structs.Game.Cosmetics;

namespace Ares.Common.GameData;

/// <summary>
/// The cosmetic items (<see cref="CosmeticItem"/>), checked as a customization tree: ordered by asset id (the net
/// registry), every child listed, archetypes and items holding slots and slots holding items, every slot with a default
/// child, no item in more than one slot, and no item below itself.
/// </summary>
public sealed class CosmeticCatalog
{
    private readonly Dictionary<long, int> _netIndices;

    internal CosmeticCatalog(GameDataContent content)
    {
        All = content.Cosmetics;
        if (All.Length > CosmeticNetRegistry.MaxCount || All.Zip(All.Skip(1)).Any(pair => pair.First.AssetId >= pair.Second.AssetId)
            || All.Any(item => item.AssetId == 0))
        {
            throw Invalid($"The cosmetic items must be at most {CosmeticNetRegistry.MaxCount}, with non-zero asset ids in increasing order");
        }

        _netIndices = GameDataIndex.Unique(All.Select((item, index) => (item.AssetId, index)), "cosmetic item of asset id");
        ByName = GameDataIndex.Unique(All.Select(item => (item.TechnicalName, item)), "cosmetic item", StringComparer.Ordinal);
        RegistryHash = CosmeticNetRegistry.Hash(All.Select(item => item.AssetId));
        foreach (CosmeticItem item in All)
        {
            Check(item);
        }

        CheckAcyclic();
        CheckSlotsPerTree();
    }

    /// <summary>Every cosmetic item, by net index.</summary>
    public ImmutableArray<CosmeticItem> All { get; }

    /// <summary>The cosmetic items by technical name.</summary>
    public IReadOnlyDictionary<string, CosmeticItem> ByName { get; }

    /// <summary>The net registry's hash (<see cref="CosmeticNetRegistry.Hash"/>), which a skin selection carries.</summary>
    public ushort RegistryHash { get; }

    /// <summary>The cosmetic item with asset id <paramref name="assetId"/>, or null when there is none.</summary>
    public CosmeticItem? Find(long assetId) => _netIndices.TryGetValue(assetId, out int index) ? All[index] : null;

    /// <summary>The net index of the cosmetic item with asset id <paramref name="assetId"/>, or null when there is none.</summary>
    public ushort? NetIndex(long assetId) => _netIndices.TryGetValue(assetId, out int index) ? (ushort)index : null;

    /// <summary>The cosmetic item with asset id <paramref name="assetId"/>, for example a child or default child of a listed item.</summary>
    /// <exception cref="KeyNotFoundException">The catalogue has no such item.</exception>
    public CosmeticItem Get(long assetId) => _netIndices.TryGetValue(assetId, out int index) ? All[index]
        : throw new KeyNotFoundException($"No cosmetic item has asset id {assetId}.");

    /// <summary>
    /// The children of <paramref name="item"/> in the order item descriptions and inventory slots list them: a slot's by
    /// asset id (signed), an archetype's or skin's by object path ascending (<see cref="CosmeticItem.Children"/> reversed).
    /// </summary>
    public static IReadOnlyList<long> ListedChildren(CosmeticItem item) =>
        item.Kind == CosmeticKind.Slot ? [.. item.Children.Order()] : [.. item.Children.Reverse()];

    private void Check(CosmeticItem item)
    {
        bool slot = item.Kind == CosmeticKind.Slot;
        foreach (long child in item.Children)
        {
            if (Find(child) is not { } found || (found.Kind is CosmeticKind.Slot) == slot || found.Kind == CosmeticKind.Archetype)
            {
                throw Invalid($"The cosmetic item {item.TechnicalName} lists a child {child} that is not a cosmetic {(slot ? "part or skin" : "slot")}");
            }
        }

        if (slot ? item.DefaultChild is not { } defaultChild || !item.Children.Contains(defaultChild) : item.DefaultChild is not null)
        {
            throw Invalid($"The cosmetic item {item.TechnicalName} needs a default child among its children if it is a slot, and none otherwise");
        }
    }

    // Walks every item's children depth first, so that a customization walk always ends.
    private void CheckAcyclic()
    {
        byte[] state = new byte[All.Length];
        Stack<(int Index, int Next)> path = [];
        for (int start = 0; start < All.Length; start++)
        {
            if (state[start] != 0)
            {
                continue;
            }

            state[start] = 1;
            path.Push((start, 0));
            while (path.TryPop(out (int Index, int Next) top))
            {
                IReadOnlyList<long> children = All[top.Index].Children;
                if (top.Next == children.Count)
                {
                    state[top.Index] = 2;
                    continue;
                }

                path.Push((top.Index, top.Next + 1));
                int child = _netIndices[children[top.Next]];
                switch (state[child])
                {
                    case 1:
                        throw Invalid($"The cosmetic item {All[child].TechnicalName} is listed below itself");
                    case 0:
                        state[child] = 1;
                        path.Push((child, 0));
                        break;
                }
            }
        }
    }

    // Within one tree (the character, the companion, each Outpost mannequin slot) an item sits in at most one slot.
    // Trees may share items: a mannequin slot lists the character's backpack attachments.
    private void CheckSlotsPerTree()
    {
        HashSet<long> listed = [.. All.SelectMany(item => item.Children)];
        foreach (CosmeticItem root in All.Where(item => !listed.Contains(item.AssetId)))
        {
            HashSet<long> held = [];
            HashSet<long> seen = [];
            Stack<CosmeticItem> pending = new([root]);
            while (pending.TryPop(out CosmeticItem? item))
            {
                if (!seen.Add(item.AssetId))
                {
                    continue;
                }

                if (item.Kind == CosmeticKind.Slot && item.Children.FirstOrDefault(child => !held.Add(child)) is var shared and not 0)
                {
                    throw Invalid($"The cosmetic item {shared} sits in more than one slot below {root.TechnicalName}");
                }

                foreach (long child in item.Children)
                {
                    pending.Push(Get(child));
                }
            }
        }
    }

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
