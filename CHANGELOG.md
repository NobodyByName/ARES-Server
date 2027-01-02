# Changelog

What changed for operators in each ARES-Server release, newest first. Versions are release dates with a counter
(`YYYYMMDDNN`). Downloads are on the [Releases](https://github.com/NobodyByName/ARES-Server/releases) page.

## Unreleased

The first packaged release of ARES-Server. Until now you had to build it yourself.

### Added

- **Downloads for Windows and Linux** with ARES-Host, ARES-Raid and ARES-GameDataExtract. They bring their own .NET. The
  [README](README.md#run-a-server) goes from the download to your first raid.
- ARES-Host finds the ARES-Raid of the download by itself and makes its own `operator-token`. `raid-executable` and
  `session-control-token-file` can stay empty.
- ARES-Host also finds the `ares-host.conf` next to it when you start it from another folder, and looks for the game data in
  `gamedata` next to that file.
- **Expeditions:** players build a caravan, leave with everything they have and start over with a new Raider and lasting rewards.
  They are off, as in the official game: `event on Expeditions` in the console opens them, and
  [the docs](docs/content-files/expeditions.md) say what a departure takes.
- **Seeker Grenade, Wolfpack and Comet Igniter:** raiders can throw them, and their missiles fly. They need game data extracted
  with this version. [`thrown-missiles.json`](docs/content-files/players.md#missiles-of-throwables) sets what the game leaves open.
- **The ARC Turbine** floats over five of the maps, lands, lays mines and throws lightning. It needs game data extracted with this
  version; without, raids do without it. [`arcs/turbine.json`](docs/content-files/arc-movement.md#floating) sets how it moves.
- **The ARC Reclaimer** comes with the ARC Frigate, flies between the ground and the ship and takes raiders along. It needs game data
  extracted with this version. [`arcs/reclaimer.json`](docs/content-files/arc-movement.md#docking-at-the-frigate) sets how many come and
  how they fly.
- **The inside of the fallen Emperor** on Pendola Pass: a lift, doors and [containers with loot](docs/content-files/loot.md#containers-inside-the-fallen-emperor)
  behind the gate. Its traps, its cooling tower and its last fight are still missing, so in about half of the raids the way ends
  after the first rooms. It needs game data extracted with this version.
- **Walks you trained yourself:** a Leaper, a Bastion, a Bombardier or a Bully can walk as it learned to with
  [ARES's training](WalkTraining/README.md). [One command](docs/content-files/arc-movement.md#walks-trained-with-ares) puts a walk
  into `my-changes/`. An ARES-Editor older than this version doesn't open with one in there.
- **The event Soul's Offering** with its project for the fallen of Toledo: give items to build a shrine, then set off fireworks at the
  Santa Maria Houses in Buried City. It is off, as the official one is over: `event on Soul's Offering` in the console opens it.
- **Nine items of Pendola Pass**, such as the Insulation Roll and the Laser Level, lie there and in its containers. Before, they
  dropped nowhere.
- **More places with loot on every map:** crates, suitcases, trash cans, the large ticket booths of Pendola Pass and many more spots for
  single items. They need game data extracted with this version. Resin became rare, as in the official game.
- **Four more hooks for [plugins](docs/plugins.md#what-a-plugins-code-can-do)** (level 3): whom ARCs notice, how much damage players
  and ARCs take, and how much loot a raid has. A plugin can also mark a player for everybody else.

### Changed

- ARES-Host refuses to start when MongoDB runs without a replica set, and says what to do. Before, it started, and
  raids, friends and parties failed later.
- When ARES-Host can't start, its reason stays on the screen. In a terminal it vanished before, for example when MongoDB
  wasn't running.
- Security lockers have a [loot pool](docs/content-files/loot.md) of their own, `SecurityLockers`. What you changed in
  `RaiderWeapons` no longer reaches them: put it into `SecurityLockers` too.
- A shield put on during a raid starts empty and climbs back to the charge it had, as in the official game. The one you start the
  raid with is full right away.
- Squadmates no longer hurt each other with bullets, melee and explosions. Fire and Surge Coils still hurt the squad.
- Weapons on the ground show the mods they carry.
- Raids have raiders' medical bags, grenade crates, backpacks, ammo boxes and ordinary weapon cases, as many as the game sets. A
  `loot-spawn.json` of your own leaves them out until its `spawnerClasses` lists them.
- Raiders find [door keys](docs/content-files/loot.md#door-keys) while looting, each on its own map. Blue Gate and Stella Montis have
  none yet. A `loot-contents.json` of your own gets them with a `keys` section.
- 23 texts of the [Codex](docs/content-files/codex.md) that nobody could unlock, such as the one about Speranza, are open from the start.

### Good to know

- You built ARES yourself until now? [Move your files](README.md#build-it-yourself) to the folders of the download, and empty
  `raid-executable`, or ARES-Host goes on starting your old ARES-Raid.
- Back up your database before an update. An older ARES-Host refuses accounts that a newer one saved with something it
  doesn't know.
- The download for Windows has not been tried yet. If you do, please tell in an
  [issue](https://github.com/NobodyByName/ARES-Server/issues) how it went.
