# ARES-Raid

[Back to ARES-Server](../README.md) · [Contributing](../CONTRIBUTE.md)

The game-session server. One process runs one raid on one map: Host starts it, reserves places in it for parties, and
collects each player's result when they leave. The process stops once its raid is over.

## Projects

| Project | What it does |
| --- | --- |
| `Ares.Raid` | The process: configuration, the UDP loop (`RaidServer`), Host's reservations (`RaidAllocations`), operator commands (`RaidAdmin`) and the log |
| `Ares.Raid.Transport` | Connections: handshake, login, packets, reliable channels. Knows nothing of the game beyond the interfaces in `RaidWorldContracts.cs` |
| `Ares.Raid.World` | The game: the raid, its players and everything in it |

## Inside `Ares.Raid.World`

| Folder | What is in it |
| --- | --- |
| (root) | `RaidWorlds` holds the process's raid. `RaidWorld` is that raid: it builds everything, advances it every tick and lands shots. `RaidGameData` is what it reads and never changes |
| `Players` | What a player is (`RaidPlayer`, `PlayerVitals`), what their client has been sent (`PlayerChannels` and its families), and the actors of the players and what is sent about them (`WorldState`) |
| `Movement` | The character simulation, one step per input frame of the client: `PlayerMovement` runs it, `CharacterSimulation` is one step, and each kind of movement has its own type |
| `Inventory` | Carried items and held weapons |
| `Healing` | What healing items do, and heals and repairs over time |
| `Loot` | What lies in containers and in the open |
| `Actors` | The ARCs (`WorldArcs`, `WorldArc` and the `Arc…` types), and the map's objects: doors, hatches, elevators, items on the ground, flares |
| `Collision`, `Navigation`, `Sight` | What is solid, where ARCs can go, what can be seen |
| `Replication` | Helpers every actor sent to a client uses: channel numbers, opening an actor |

## How a raid runs

1. Host reserves places: `RaidAllocations` has `RaidWorlds` build the raid for the first party and add later ones to it.
2. A client connects through `HandshakeServer` and `RaidConnections`. After its join, `PlayerChannels` sends it the world.
3. Every server tick, `RaidWorld.Tick` advances what the players share, then each player's `PlayerChannels.Service` sends
   what changed for them.
4. A client's packet is worked out on a copy of its connection (`Receive`), which replaces the original once the whole
   packet was good. Nothing outside the copy may change before `Commit`. Input ahead of the raid's clock waits there, as
   if it had arrived later (`InputPace`).
5. A player who gets out or dies leaves the raid. `RaidAllocations` keeps their result until Host confirms it,
   for ten minutes at most.

The state of players and world belongs to the loop's thread. Operator commands arrive on another one and wait for the loop
(`RaidAdmin.RunPending`).

## Adding something players can use

Doors, containers, hatches and the like follow one pattern:

- a type in `Actors` or `Loot` holds the state all players share, such as `DoorStates`. `RaidWorld` creates it and, if it
  changes by itself, advances it;
- a type in `Players` holds what one client knows of it and implements `IPlayerFamily`, such as `PlayerDoors`: it sends the
  actors and takes the client's requests.

`PlayerChannels` holds each family in a field, and names it in several other places. The compiler does not notice one that is
forgotten:

| Place in `PlayerChannels` | Needed by | Forgotten, it means |
| --- | --- | --- |
| `Families` | every family | The client never gets the actors, and cannot use them. |
| `Copy` | every family | A refused packet still changes it (see step 4). `PlayerChannelsCopyTests` fails. |
| `Receive` | actors the client sends something on the channel of | Its packets are refused. |
| `RequestOrder` | what players can use | Using it does nothing. The doors come last: they take whatever is left. |
| `KnownInteraction` | what players can use | Requests nobody took are logged as unknown. |
| `LifeAllows` | what a downed raider can use | Only raiders who are up can use it. |
| `HasInteraction` | what others see a raider use | They see the raider stand there without the animation. |
| `InteractionRunning` | what takes time to use | The client's own progress breaks off. |
| `InterruptInteractions` | what a stunned or downed raider must stop using | They go on using it. |
| `ServiceElectrified`, `EndInteractions` | what a downed raider may go on using, such as an elevator | A stunned or dead raider goes on using it, or going down stops it. |
| `Commit` | what stops when the raider walks away, unless its `Service` sees to that | Walking away does not stop it. |
| `HandleRequest` | what opens the looting menu | Closing the menu does not end it: the raid goes on counting it as open. |
| `ReleaseLoot` | what a raider can have open | It stays open to a player who died. |

A family that knows the place of its interactions also names it in `ReachOf`: a press from too far away is then refused and logged
before the family gets it. Without it, a press counts from anywhere unless the family checks the distance itself. The check
goes by the place the client reports for its character, which the raid does not question yet.

Two places are outside it. `RaidWorld.ReleaseHolds` frees what a player holds when their connection is lost; without a line
there, nobody else can use it any more. `PlayerDeparture` ends what must not go on once the player has left the raid.

A status effect the player's own client shows goes through `ShownEffects`, which keeps the client's list of them in step. Its
class belongs in the list in `ClassDefaultExports`; showing an effect that is not in it drops the player.

What the wire looks like (classes, fields, calls) belongs in [Structs](../Structs/), numbers read from the game in the game
data, and numbers an operator may want to change in a [content file](../docs/content-files/README.md) or a Host option.
