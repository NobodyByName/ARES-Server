# Emperor Beacons

[All content files](README.md) · [Content map](../content-map/README.md) (what works)

In a raid with the Redirection condition ([map conditions](map-conditions.md)), panels on Pendola Pass open one after another.
Each has an Emperor Beacon inside, which calls a drop out of the sky.

**The panels.** There are ten, in two groups. Each group has at most one panel open. It opens one after 80 to 100 seconds and
leaves it open for 230 seconds. One raider at a time can search it and take the beacon. An opening panel calls up to five ARCs
within 300 metres. A lid that shuts pushes away whoever is in its way.

**The beacon.** A raider holds the button for 2.5 seconds to set it down, on ground that slopes 30 degrees at most, under open
sky and at least 40 metres from another beacon. That uses it up. A place that doesn't fit ends the hold. A raid takes 32 beacons;
after that, raiders keep theirs.

**The drop.** It starts to come down 7 seconds later and lands after another 15, where the beacon stands. Landing does 100 damage
within 5 metres, less towards the edge, and pushes away whoever is within 3 metres, the raider who set the beacon down too. It
also calls ARCs, like a panel. The drop opens 10 seconds after it landed. The first raider breaches it with the raider tool in 5
seconds, and a breach that is cut short goes on from there next time. One raider at a time can search it, and what they leave
inside stays for the others. Nothing can be put in. The drop stays where it is for the rest of the raid.

`emperor-beacons.json` sets the rest:

| Field | Meaning |
| --- | --- |
| `panels.callSeconds` | How long the ARCs a panel or a drop calls stay on their way to it. |
| `panels.shutWhenEmptied` | `true`: a panel shuts as soon as it is empty and nobody is at it. `false`: it stays open until its time is over. |

What is in a panel and in a drop comes from the type pools `Emperor Beacon panel` and `Emperor Beacon drop` in
`loot-contents.json` ([loot](loot.md)).

The beacons need game data extracted with this version of ARES. ARES doesn't start with older data that has map conditions, and
says which file is missing.

## In other raids

A beacon a raider keeps can be carried into any raid, but it can only be set down in one that opens the panels: Pendola Pass
under Redirection. Anywhere else the hold ends at once and the raider keeps the beacon. That and the limit of 32 are choices of
ARES, not rules from the game files.

## What is a guess

The game files hold the places, the times, the damage and how a breach works, but not the server's rules. These are ARES's
guesses:

- Which panel of a group opens next: any but the one before.
- That an emptied panel shuts at once.
- What the ARCs do that are called, how long they stay on their way, and that a drop calls them when it lands.
- That the drop appears when it starts to fall, and faces the way the beacon does.
- What is in a drop. The files only say that it holds four to six stacks, mostly four; ARES draws the number evenly.
- Which things block the sky above a beacon.

## What is missing

- The debris that falls around the drop before it lands, and the loot in its large pieces.
- The beacon itself doesn't draw ARCs, and nothing flies over before the drop.
- The panels don't show on the map, and the ARCs that walk to them don't sound their alarm.
- Only the game itself keeps a raider from setting a beacon down on something that moves, such as an ARC. ARES doesn't check.
- Raiders, bullets and ARCs go through a drop as far as the server knows, and a beacon can be set down right beside one.
