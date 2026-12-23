# Hidden Bunker

[All content files](README.md) · [Content map](../content-map/README.md) (what works)

In a raid with the Hidden Bunker condition ([map conditions](map-conditions.md)), the bunker of the Spaceport is shut. Four
antennas stand around the map, one per direction, and each raid draws where. A player holds an antenna to request its
connection, waits 40 seconds, then presses it to activate it. Once all four are activated, in any order, the bunker's
doors get power and open.

ARCs come for whoever requests a connection. The game files say which ones, how many waves and how far apart.
`hidden-bunker.json` sets how they arrive:

| Field | Meaning |
| --- | --- |
| `waves.enabled` | `false`: no ARCs come. |
| `waves.delaySeconds` | How long the trail of an ARC falls before it arrives, drawn for each between `min` and `max`. |
| `waves.spacing` | Distance between the places the ARCs of a wave arrive at, in centimetres. |
| `waves.height` | How high above the ground flying ones arrive, in centimetres. |
| `waves.awareness` | How aware of the player they arrive, from 0 to 255 ([ARC awareness](arc-awareness.md)). |
| `waves.roamRadius` | How far around the antenna they roam once they calm down, in centimetres. |

## What is a guess

The game files hold the places, the times and the texts, but not the server's rules. These are ARES's guesses:

- The ARCs come when the connection is requested, not when the antenna is activated.
- Moving, going down or being stunned stops the hold, and the next one starts over.
- Everyone in the raid is told about an antenna once it is activated. Who joins later isn't told about the earlier ones.
- The announcement that the bunker opens comes 5 seconds after the fourth antenna, and the doors open 60 seconds after
  it. Its text says 90, but the door's own logic only waits 60.
- The doors behind the main one open together with it.
- Without power, the main door doesn't take a Hidden Bunker Key. In raids without the condition it has power from the
  start, and one key opens the whole entrance for everyone.
