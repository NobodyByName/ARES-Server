# Bridges

[All content files](README.md) · [Content map](../content-map/README.md) (what works)

Stella Montis has three bridges that stand upright when a raid starts, and the Dam has four pairs that meet in the middle. A
raider pulls a lever beside one and it comes down, which takes 12 seconds. Pulling a lever again raises it, and pulling one
while it moves turns it back where it is. Anyone can pull any lever, and it costs nothing. Everyone sees the same bridge, and
whoever joins later does too.

Only a bridge that lies flat carries anyone. While it moves, items on it fall, and so do ARCs that crawl or roll. ARCs only look
for a way over a bridge while it lies flat.

`bridges.json` sets how the levers work:

| Field | Meaning |
| --- | --- |
| `canBeRaised` | `false`: a lever only lowers its bridge. After that the levers beside it do nothing for the rest of the raid. |
| `leverSeconds` | How long a lever stays down after somebody pulled it, in seconds (1 to 600). It can be pulled again after that. |

Where the bridges and levers are, how they start and how long they take come from the game files, so they can't be set here.
They need game data extracted with this version of ARES. With older data the bridges can't be moved, and ARES takes those of
Stella Montis for flat.

## What is a guess

- How long a lever stays down. The game files say that it comes up again, but not when.
- That a bridge holds nothing while it moves. On the player's own screen it still does, since the game moves raiders with it
  there.

## What is missing

- ARCs on foot never cross the bridges of the Dam. The game's own map of the ground has no way over them.
- An ARC on legs that stands on a bridge when it moves doesn't fall.
- Wiring the new lift/platform foundation (`MovableLifts`, `MovableLiftReader`, `LiftStates`, `LiftCatalog`, `PlayerLifts`) into map extraction and raid channels once open extraction/raid PRs land, and extracting `lifts.json` map data.
