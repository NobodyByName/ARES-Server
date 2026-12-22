# Workshop

[All content files](README.md)

These files use the game backend's own format, so items appear as numeric asset ids (`gameAssetId`).

## Stations

`workshop.json` defines the workshop's room and every level of every station.

| Field | Meaning |
| --- | --- |
| `room` | The room every account has. Its `slotConfig.numberOfSlots` is how many stations fit. |
| `startingStations` | The stations every account has from the start. |
| `stationOrder` | Optional. The stations the room shows, in slot order, by their first level. The others can't be built, and are kept but not shown if already built. Without it, each station stands where the player built it. |
| `currencies` | Items kept in the wallet instead of the stash, by technical name. |
| `definitions` | The room's parts and the station levels. A station's `upgrade` holds the price of its next level. |

A player builds the other stations with the offers in `workshop-offers.json`. Each station can be built once.

The default `stationOrder` is the game's own: Workbench, Gunsmith, Gear Bench, Utility Station, Medical Lab, Refiner,
Explosives Station.

**Don't put the Research Station (`117037428`) in this room.** The game's workshop doesn't have it: its place is the Outpost,
which ARES doesn't have yet. With it in the room, clicking Workshop breaks the main menu. Removing `stationOrder` can bring it
back, because each station then stands where it was built. An account that already has one keeps it, but doesn't see it.

Host can't warn about this: nothing in the game data says which stations a room can show. Try any other change to the room or
its stations in the game first.

**Keep the room (`-725542566`).** The game has no 3D scene for the room with 8 slots (`-159098122`): its menus work, but no
station stands in the workshop.

In an `upgrade`, `cost` is the price Host charges and `costPackage` is the same price for the game client. **Change them
together.** An empty price can't be bought in the game's menus.

## Recipes

`workshop-offers.json` lists everything the workshop sells: building stations, crafting, learning blueprints and research.
The offers are grouped by what sells them: `owner` is a station level (`name` says which), and its `offers` are the recipes
that level brings.

| Field | Meaning |
| --- | --- |
| `offerId` | The offer's id. Every offer needs its own, across the traders' and Envoys' files too. |
| `title` | A name for you. The game shows the item's own name. |
| `orderIndex` | The offer's place in the station's list, lowest first. |
| `cost` | The price. An empty list is free, but the game's menus can't buy a free offer. |
| `rewards` | What the player gets. |
| `requiredItems` | Optional. What the player must own first, such as a learned blueprint. |
| `isVisible` | Optional. `false` hides the offer until the player owns the `requiredItems`. |

`recipe-unlocks.json` defines the invisible items a player gets by learning a recipe. An offer that asks for one in
`requiredItems` stays locked until then. To give a recipe to everyone, move its unlock item to
[`unlock-items.json`](stash-and-traders.md#unlock-items).

## Item upgrades

`item-upgrades.json` lists what each weapon or other item can become.

| Field | Meaning |
| --- | --- |
| `gameAssetId` | The item. |
| `upgrades` | What it can become. The first is the normal upgrade. |
| `upgrades[].nextItemGameAssetId` | The upgraded item. |
| `upgrades[].cost` | The price. |
| `upgrades[].requirements` | Items or station levels the player must own. |

An upgraded item keeps its durability and its attachments. Attachments that no longer fit go to the stash.

## Repairs

`item-repairs.json` lists what one repair of an item costs, and the `durability` it gives back: `0.5` is half. Items not
listed can't be repaired.

## Console commands

`inventory <account> add <name>` also takes the technical name of a station level. It builds the station, or sets the level
of the one the player has.
