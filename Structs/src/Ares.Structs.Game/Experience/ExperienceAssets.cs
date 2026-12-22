namespace Ares.Structs.Game.Experience;

/// <summary>The assets the client knows experience by.</summary>
/// <param name="ItemAssetId">Asset id of the item whose owned amount is a player's total experience; it also names the level group.</param>
/// <param name="Categories">The categories experience is earned in, ordered by name (ordinal).</param>
public sealed record ExperienceAssets(long ItemAssetId, IReadOnlyList<ExperienceCategoryAsset> Categories);

/// <summary>A category experience is earned in: a line of the end-of-round experience screen.</summary>
/// <param name="Name">Asset name.</param>
/// <param name="AssetId">Asset id, which the experience calls name the category by.</param>
public sealed record ExperienceCategoryAsset(string Name, long AssetId);
