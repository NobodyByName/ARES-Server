# Workshop

[All content files](README.md)

These files use the game backend's own format, so items appear as numeric asset ids (`gameAssetId`).

## Stations

`workshop.json` defines the workshop's room and every level of every station.

| Field | Meaning |
| --- | --- |
| `firstRoom` | The room every account has. Its `slotConfig.numberOfSlots` is how many stations fit. |
| `startingStations` | The stations every account has from the start. |
| `currencies` | Items kept in the wallet instead of the stash, by technical name. |
| `definitions` | The room's parts and the station levels. A station's `upgrade` holds the price of its next level. |

A player builds the other stations with the offers in `workshop-offers.json`. Each station can be built once.

In an `upgrade`, `cost` is the price Host charges and `costPackage` is the same price for the game client. **Change them
together.** An empty price can't be bought in the game's menus.

## Recipes

`workshop-offers.json` lists everything the workshop sells: building stations, crafting, learning blueprints and research.
It uses the [trader offer format](stash-and-traders.md#trader-offers). `ownerGameAssetId` is the station level that shows
the offer.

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
