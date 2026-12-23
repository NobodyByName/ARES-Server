# Distant landings

[All content files](README.md) · [ARC population](arc-population.md)

`distant-landings.json` sets the show around the raid: three huge ARC landings in its last minutes, lights that cross the sky
as it starts and once more a few minutes later, and a smoke column on the horizon. It is sight and sound only: nobody takes
damage from it.

The game files say when each landing comes and around where: at 5 minutes, at 2 minutes and just before the time runs out.
The first two hit a random point 500 m from a spot of their own, the same for every player. The last one hits 200 m in front
of each player, wherever they look at that moment.

The shockwave of the last landing reaches players just before the time runs out, and the end of the raid then kills everyone
still in it, wherever they are. When someone called the last extraction point in time, the raid goes on until it has
left: everyone survives the shockwave, and those it leaves behind die then.

| Field | Meaning |
| --- | --- |
| `landings.enabled` | `false`: no landings. |
| `landings.startEarlySeconds` | How long before its time a landing starts to fall. A trail falls for 16.5 seconds, so 16.5 makes it hit on time. |
| `skyLights.enabled` | `false`: no lights cross the sky. |
| `skyLights.secondFlightSeconds` | When they cross it again: a random time between `min` and `max`, in seconds from the raid's start. Moving the raid's clock doesn't change it. |
| `smokeColumn.enabled` | `false`: no smoke column. |
| `smokeColumn.greatestTiltDegrees` | How far the column can lean to either side, from 0 to 90. |
| `raidEnd.deathDelaySeconds` | Seconds between the last extraction point shutting down (or leaving, when it was called in time) and the death of everyone still in the raid. |

`startEarlySeconds`, `secondFlightSeconds`, `greatestTiltDegrees` and `deathDelaySeconds` are guesses: the game files don't
hold them.

To try out the end of a raid, set `raid-start-elapsed-seconds` in `ares-host.conf`: with `1200`, raids start with 10 minutes
left, and with the sky and the extraction points of that time. The `time-left` command moves only the raid's clock: the clouds follow
the time that really went by.

These need game data extracted with this version of ARES. With older game data, a raid has none of them.
