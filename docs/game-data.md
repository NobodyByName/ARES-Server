# Game data and archive keys

[Back to ARES-Server](../README.md) · [ARES content](content.md)

## Archive keys

Operators must provide the supported build's pak and container keys in `archive-keys.txt` beside
`ares-host.conf`, or select another file with `archive-keys-file`. Host requires matching keys at
startup and supplies them to ARES-Launcher to read each player's own game files. Keep the key file
private and out of Git.
## Game data

Host and Raid need the game's data: the item catalogue, loot tables, movement tuning, each map's world tables
(loot sockets, loose item sockets, doors, ladders, ziplines, player starts, extraction points…) and its collision (ground, walls,
buildings and other solid objects). ARES does not include it: like the map extractors of other server emulators,
ARES-GameDataExtract reads it from the operator's own game installation and writes ARES's game data files. The files are derived
from the game: keep them on your own servers and never distribute them.

The manifest and collision header identify the source game build. Run the extractor at first setup
and whenever the required **data build** changes. For this trial, run it on an install of game build 26619995 (see
[Requirements](../README.md#requirements)): its files still carry data build 26439197, the build Host and Raid check
for. An extract made by an earlier ARES version does not load.

**What it needs:**

- **Game folder:** an installed copy of the game, build 26619995 for this trial (the folder holding `PioneerGame/`).
  It is only read, never changed.
- **Archive keys file:** the same `archive-keys.txt` Host uses (see [Archive keys](#archive-keys)).
- **TOC key file:** the key of the game's archive index (the `.utoc` files). Only ARES-GameDataExtract needs
  it; Host does not. Operators must provide the supported build's TOC key in its own file, for example
  `toc-key.txt`: the key as 64 hex digits, optionally prefixed with `0x`. Whitespace is ignored and
  `#` starts a comment. Keep the file private and out of Git, like the archive keys.

**Run it** from this repository (the .NET SDK is the only other requirement):

```sh
dotnet run --project GameDataExtract/src/Ares.GameDataExtract -- extract \
  --game "/path/to/Arc Raiders" \
  --keys /path/to/archive-keys.txt \
  --toc-key /path/to/toc-key.txt \
  --out /path/to/gamedata
```

| Option | Meaning |
| --- | --- |
| `--game <dir>` | Game folder, the one holding `PioneerGame/`. |
| `--keys <file>` | Archive keys file (pak and container keys), the same file as Host's `archive-keys-file`. |
| `--toc-key <file>` | TOC key file. |
| `--out <dir>` | Folder for the game data; created when missing; must not be inside the game folder. |
| `--help`, `--version` | Show the usage, or the ARES version and supported game build. |

All four options are required. The run takes up to a minute and about 2 GB of memory. It writes the global
tables at the top of the output folder (items, menu item tables, item values, loot container types and classes, loot
tables, movement tables; JSON, one file per table), each supported map's files under `maps/<map>/` (currently
`TheDam_02_P`: the collision `TheDam_02_P.collision`, about 115 MB, the air navigation octrees flying ARCs path through
`TheDam_02_P.airnav`, about 5 MB, the places where bushes and tree canopies block AI sight `TheDam_02_P.blockers`, about
1 MB, and its JSON world tables, about 7 MB), then
`manifest.json`, which records the game build, the ARES version and the SHA-256 of every file. Each file replaces an
earlier one only once it is complete. It prints what it wrote. Exit code 0 means success, 1 that the game's files
could not be read, and 2 invalid options or inputs: a missing folder or file, keys for another game build, or a TOC
key that does not decrypt the game's archive index. The keys are never printed.

**Point Host at it:** set `game-data-dir` in `ares-host.conf` to the output folder (relative paths are
relative to the configuration file) and restart Host. It is required: Host loads the game data when it
starts and refuses to start (exit code 2, with the reason on standard error) when the setting is empty,
the folder or its `manifest.json` is missing, it was extracted from another game build, a file is missing,
malformed or changed after extraction, or a game name ARES needs (an item, a map, a gameplay tag…) is missing.
Extract again after updating ARES too, with the ARES-GameDataExtract of the same version. Host passes the folder
to every Raid it starts, and each Raid loads it the same way when it starts, so raids started after a new extraction
use the new data.

**Servers without the game:** the server that runs Host and Raid does not need the game. Run
ARES-GameDataExtract on any machine with the supported game build installed, copy the output folder to the
server, for example `scp -r gamedata user@server:/srv/ares/`, and set `game-data-dir` there.

**Check it worked:** at startup the Host log shows `"game_data": "loaded"` with the folder, game build,
item count and maps. When Host starts a raid, the Host log shows the Raid's same event and
`"map_collision": "loaded"` with its placement and height-field counts. Map collision stays optional:
`"map_collision": "unavailable"` comes with a `warning` that says why (the collision file is missing or
unusable), and raids then run without collision.
