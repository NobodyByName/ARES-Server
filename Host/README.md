# ARES-Host

[Back to ARES-Server](../README.md) · [Contributing](../CONTRIBUTE.md)

The backend the game signs in to: accounts, the main menu, friends and parties, voice chat, the inventory and matchmaking.
It keeps players in MongoDB and starts a Raid process for each raid.

## Projects

| Project | What it does |
| --- | --- |
| `Ares.Host` | The process: options and `ares-host.conf` (`HostOptions` lists every option once), HTTP, the console and operator commands, and the Raid processes (`RaidProcesses`) |
| `Ares.Host.Services` | What the game asks for. Knows nothing of the command line or of processes |

## Inside `Ares.Host.Services`

| Folder | What is in it |
| --- | --- |
| `Routing` | `BackendRoutes`: every path the game and the launcher ask for, and what answers it. The place to start reading |
| `Accounts`, `Identity`, `Players` | Accounts, sign-in tokens, and the signed-in player |
| `Inventory` | The stash and loadout, traders, workshop, Scrappy, skills and experience. `InventoryStore` makes every change |
| `Matchmaking` | The maps on offer (`RaidScenarios`) and their map conditions, tickets, solo (`MatchmakingService`) and of a party (`PartyMatch`), and the running Raids (`RaidFleet`) |
| `Social`, `Voice` | Friends, blocks, parties and chat; voice rooms and their audio |
| `Persistence` | MongoDB |
| `Content` | What the game expects besides items to reach its menu: settings, level groups, a new player's defaults |
| `Status`, `Telemetry` | Server information for launchers; the game's telemetry calls |

## From queue to stash

1. `match/start` makes a ticket. The client then polls its status.
2. A poll freezes the loadout (`InventoryStore`) and asks `RaidFleet` for a place: in a running raid that still takes
   parties, or in a new one.
3. The client gets the Raid's address and plays there.
4. `InventoryReservationRecovery` asks Raid for results every two seconds. A result is saved first and only then confirmed
   to Raid, so asking again after a failure loses nothing. When Host stops, its Raids stop too, and with them the results
   not saved yet.

While a loadout is frozen, a menu change first settles the last raid. That is why inventory requests go through
`MatchmakingService` and not straight to `InventoryStore`.
