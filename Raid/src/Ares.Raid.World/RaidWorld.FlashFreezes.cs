using Ares.Raid.World.Actors;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The flash freezes: blizzards that come and go on Pendola Pass, unless a map condition leaves them out.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's flash freezes, or null in a raid without any. Advanced on the game loop only.</summary>
    public FlashFreezeStates? FlashFreezes { get; }

    /// <summary>How clients get them, or null on a map without any.</summary>
    public FlashFreezeCatalog? FlashFreezeCatalog { get; }

    /// <summary>Whether raids under a round configuration have flash freezes: their data layer is active and the operator has not turned them off.</summary>
    /// <param name="gameData">The game data.</param>
    /// <param name="round">The round configuration.</param>
    /// <returns>True when they do.</returns>
    internal static bool BringsFlashFreezes(RaidGameData gameData, RoundConfiguration round) =>
        gameData.Map.FlashFreezes is { } freezes && gameData.FlashFreezes.Enabled
        && (freezes.DataLayer is not { } layer || DataLayerNames(gameData.Map, gameData.Map.LightingsOf(round)[0].Tag, round).Active.Contains(layer));
}
