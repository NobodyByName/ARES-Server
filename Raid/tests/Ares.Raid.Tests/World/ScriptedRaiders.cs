using Ares.Common.Game.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>Scripted players of one raid whose inputs and services go on together, tick by tick, each standing where it was put.</summary>
internal class ScriptedRaiders
{
    private const double Tick = 0.1;

    // What a client takes to get what is always there, tick by tick.
    private const double DeliverySeconds = 2;

    /// <summary>The game's own client starts an interaction that keeps its character in place from up to this far (cm) of its prompt.</summary>
    public const double ClientReach = InteractionMovementParameters.StationaryPromptDistance + InteractionMovementParameters.DistanceLeeway;

    /// <summary>Farther (cm) than that, but a press still counts: the server's prompt may not be exactly where the client has it.</summary>
    public const double ServerReach = 350;

    private const double OutOfReach = 500;

    private readonly Dictionary<ScriptedPlayer, uint> _frames = [];
    private readonly Dictionary<ScriptedPlayer, Vector3D> _places = [];
    private readonly List<ScriptedPlayer> _players = [];
    private double _now = 100;

    /// <summary>Has the first player enter its raid.</summary>
    /// <param name="first">A player whose client has not possessed its character yet.</param>
    public ScriptedRaiders(ScriptedPlayer first)
    {
        First = first;
        Enter(first);
    }

    public ScriptedPlayer First { get; }

    public double World => First.Raid.WorldSeconds(_now);

    public ScriptedPlayer Join(long id, PlayerLoadout? loadout = null)
    {
        ScriptedPlayer player = new(First, id, loadout);
        Enter(player);
        return player;
    }

    public void Press(ScriptedPlayer player, ulong target)
    {
        uint frame = _frames[player];
        player.Input(frame, frame + 3, target, focus: target, position: _places[player]);
        player.Input(frame, frame + 6, position: _places[player]);
        _frames[player] = frame + 6;
    }

    /// <summary>The player presses a button from out of reach of its prompt and holds it while they walk up to this far (cm) of it.</summary>
    public void HoldWhileWalkingUp(ScriptedPlayer player, ulong target, Vector3D prompt, double upTo)
    {
        foreach (double distance in (double[])[OutOfReach, OutOfReach, upTo, upTo])
        {
            uint frame = _frames[player];
            _places[player] = prompt with { X = prompt.X + distance };
            player.Input(frame, frame + 1, target, focus: target, position: _places[player]);
            _frames[player] = frame + 1;
            _now += Tick;
            player.Service(_now);
        }

        Assert.Contains($"0x{target:x} ", Assert.Single(player.Channels.RefusedInteractionRequests), StringComparison.Ordinal);
    }

    /// <summary>The player closes the loot screen they have open.</summary>
    public void CloseMenu(ScriptedPlayer player)
    {
        uint frame = _frames[player];
        player.Input(frame, frame + 3, 0, position: _places[player], request: PendulumInput.LootingMenuClosedRequest | PendulumInput.LastInteractionSuccessfulFlag);
        _frames[player] = frame + 3;
    }

    public void Move(ScriptedPlayer player)
    {
        uint frame = _frames[player];
        player.Input(frame, frame + 3, position: _places[player], forward: 127);
        _frames[player] = frame + 3;
    }

    public void StandAt(ScriptedPlayer player, Vector3D place)
    {
        Assert.Equal(AdminRefusal.None, player.Channels.Teleport(place, 0));
        Run(0.2);
        _places[player] = place;
        Run(0.5);
        Assert.False(player.Channels.TeleportPending);
    }

    /// <summary>One tick in which nothing arrives from the player.</summary>
    public void ServeWithoutInput(ScriptedPlayer player)
    {
        _now += Tick;
        player.Service(_now);
    }

    /// <summary>Ends a player's connection; their character stays where it is.</summary>
    public void Disconnect(ScriptedPlayer player)
    {
        _players.Remove(player);
        player.Channels.Closed();
    }

    public void Run(double seconds) => RunTo(World + seconds);

    public void RunTo(double world)
    {
        while (World < world)
        {
            _now += Tick;
            foreach (ScriptedPlayer player in _players)
            {
                uint frame = _frames[player];
                player.Input(frame, frame + 3, position: _places[player]);
                _frames[player] = frame + 3;
                player.Service(_now);
            }
        }
    }

    private void Enter(ScriptedPlayer player)
    {
        player.Possess();
        (uint frame, _now) = player.Settle(30, _now);
        _players.Add(player);
        _places[player] = player.Member.Spawn.Location;
        _frames[player] = frame;
        Run(DeliverySeconds);
    }
}
