# Plugins

[Back to ARES-Server](../README.md) · [Your changes](content-files/my-changes.md)

A plugin is a folder of changes that somebody made for others to use: harder ARCs, other prices, more loot. For changes of your own
server you don't need one, [`my-changes/`](content-files/my-changes.md) is simpler.

Plugins hold values only for now. This version of ARES can't load plugins with code and refuses their `plugin.json`.

## Install a plugin

1. Make a folder `plugins` next to your `ares-host.conf`.
2. Put the plugin's folder into it, so that its manifest is at `plugins/<id>/plugin.json`.
3. Restart Host.

| To | Do |
| --- | --- |
| See what is loaded | Type `plugins` in Host's console. The start of the log lists them too |
| Turn one off | Add its id to `plugins-off` in `ares-host.conf`, separated by commas, and restart Host |
| Update one | Replace its folder |
| Change a value of one | Set it in [`my-changes/`](content-files/my-changes.md), not in the plugin's folder: your changes survive its updates |
| Keep the folder somewhere else | Set `plugins-dir` in `ares-host.conf` |

An update of ARES doesn't touch the folder.

### Who wins

Three layers set the values, and the later one wins:

1. `content/`, as ARES ships it
2. the plugins, in the order the `plugins` command shows
3. your `my-changes/`

So you always have the last word. When two plugins change the same value, the one that loads later wins.

## Make a plugin

```text
harder-arcs/
  plugin.json
  content/
    player-damage.json
    arcs/wasp.json
```

`plugin.json` says what it is:

```json
{
  "id": "harder-arcs",
  "name": "Harder ARCs",
  "version": "1.0.0",
  "requires": [],
  "after": [],
  "incompatible": []
}
```

| Field | Meaning |
| --- | --- |
| `id` | Lowercase letters, digits and hyphens. The folder has the same name |
| `name`, `version` | What operators see |
| `requires` | Ids of plugins it doesn't work without. They load before it. Optional |
| `after` | Ids of plugins that load before it if they are installed. Optional |
| `incompatible` | Ids of plugins it doesn't work with. Optional |

Plugins that don't name each other load in the order of their ids.

The files in `content/` are written exactly like those in `my-changes/`: the name and place of a shipped file, and only the values that
differ. [Your changes](content-files/my-changes.md#how-a-file-is-merged) explains it. Change as little as you can, then your plugin keeps
working for longer and gets on better with others.

## When Host refuses to start

Host checks the plugins before it starts and names the one at fault: a missing or broken `plugin.json`, a required plugin that is missing
or off, two plugins that don't work together, or a value that ARES refuses. Update the plugin, or add its id to `plugins-off`. A plugin that
is off isn't read at all.

After an update of ARES, a plugin can change something that no longer exists. Host names that too.
