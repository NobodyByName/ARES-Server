# WalkTraining

[Back to ARES-Server](../README.md) · [Contributing](../CONTRIBUTING.md)

Teaches an ARC to walk, measures how it walks and makes videos of it. No server needs this: it is for whoever works on a way
of walking and wants to know whether it got better. It works for the ARCs on legs: the Leaper and the Bully on four, the Bastion and
the Bombardier on six. Most of it was made with the Leaper's calm walk.

It uses the physics, the senses and the networks of the raid itself (`Ares.Raid.World`), so what is learned and measured here is
what a raid would show.

It needs the [game data](../docs/game-data.md) you extracted from your own copy of the game. The bodies of the ARCs and the ground
of the maps come from there and are never part of this repository. Don't share files with either in them.

## Measuring

```sh
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- measure --data <folder>
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- climb --data <folder>
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- survey --data <folder> --save <file>
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- speed --data <folder>
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- videos --data <folder> --out <folder>
```

Without more they look at the walk the raid works out by itself. `--walk <file>` takes a learned one instead,
and `--arc <name>` another ARC than the Leaper. A learned walk says by itself which ARC it is for.

- `measure` prints the numbers of the walk. `--save <file>` writes them, and `--targets <file>` scores the walk against such a file.
- `climb` lets it walk over eleven kinds of made-up ground, each with ten levels from tame to harder than any ARC can cross, and
  says how many levels it gets over. Only compare walks that physics moves: nothing can topple the one the raid works out.
  `--places <file>` also lets it try the stretches `survey` kept.
- `survey` measures the ground of all maps wherever spawners send the Leaper, and keeps the hardest stretches in a file.
- `videos` needs [Blender](https://www.blender.org/) 5 and ffmpeg.

## Learning

Many Leapers walk at once, each with the body, the senses and the physics of a raid, and one network decides for all of them. What
comes of it is rewarded or costs something, and the network learns from that (Soft Actor-Critic). It starts with random numbers.

### The short way

Three commands, in the folder of your ARES-Server clone. `<folder>` is your [game data](../docs/game-data.md).

```sh
python3 WalkTraining/learning/setup.py
WalkTraining/learning/venv/bin/python WalkTraining/learning/train.py WalkTraining/learning/recipes/leaper-stand.json --data <folder>
WalkTraining/learning/venv/bin/python WalkTraining/learning/train.py WalkTraining/learning/recipes/leaper-walk.json --data <folder> --targets WalkTraining/learning/recipes/leaper-aims.json
```

The first one [gets everything](#setting-it-up), the second one is [a small test](#first-the-small-test) of a few minutes, and the third one
[learns to walk](#then-the-walk), which takes about 20 minutes on a good card. Then [take a part of the work](#take-a-part-of-the-work).

On Windows, write `py` instead of `python3`, and `WalkTraining\learning\venv\Scripts\python.exe` instead of `WalkTraining/learning/venv/bin/python`,
here and everywhere below.

### What you need

- **Your own extracted game data** of the build this version of ARES supports: the folder `ARES-GameDataExtract extract` writes, as
  [for a server](../docs/game-data.md). Nothing of its `--older-game` option is needed.
- **The .NET 10 SDK** (version in [`global.json`](../global.json)), git and **Python 3.12 to 3.15**.
- **A graphics card** PyTorch can use, with about 5 GB free: an NVIDIA card from the GTX 16 or RTX 20 series on, with driver 580 or newer,
  or on Linux a newer AMD card. It also works without one, only many times slower.
- **Disk:** up to 23 GB free with an AMD card, 12 GB with an NVIDIA card and 2 GB without one. A third of it is free again after the setup.
- **Memory:** about 8 GB free for the recipes here.
- **On Windows** also the [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), which PyTorch uses. Most computers have it.
- Nothing of it needs a server, an account or the game to run.

It was only tried on Linux with an AMD card (a Ryzen 7 9800X3D and a Radeon with 16 GB), and on its processor alone. Windows, NVIDIA cards and
other AMD cards should work, as nothing in it is made for one of them, but nobody tried yet. The times below are of this computer, with 12 threads.

### Setting it up

```sh
python3 WalkTraining/learning/setup.py
```

It looks at your computer first, says what is missing and what it would download from where, and asks before it does. Then it makes a Python
environment of its own in `WalkTraining/learning/venv`, with PyTorch for your card, and gets Emote, the library that does the learning, into
`WalkTraining/learning/emote`. Nothing outside of these folders changes, and it never needs to be root or administrator. With an AMD card that
is a download of 6.5 GB, with an NVIDIA card 3 GB, and without one 0.3 GB.

In the end it tries whether PyTorch can count on your card, and prints the command for the small test. If it breaks off, start it again: it goes
on, and doesn't download again what was complete. Nothing has to be "activated", as the commands here name the Python of the environment.

`--card amd`, `--card nvidia` or `--card cpu` says what to learn on, `--check` only looks, and `--yes` doesn't ask. There is no PyTorch for AMD
cards on Windows, so there it learns on the processor. It was tried on Linux, with an AMD card and with the processor, but not on Windows and
not with an NVIDIA card.

<details>
<summary>The same by hand</summary>

The versions are written in `WalkTraining/learning/packages`. Take the line with `torch` for your computer:

```sh
python3 -m venv WalkTraining/learning/venv
WalkTraining/learning/venv/bin/python -m pip install -r WalkTraining/learning/packages/packages.txt
WalkTraining/learning/venv/bin/python -m pip install -r WalkTraining/learning/packages/torch-amd.txt      # AMD on Linux
WalkTraining/learning/venv/bin/python -m pip install -r WalkTraining/learning/packages/torch-nvidia.txt   # NVIDIA, Linux and Windows
WalkTraining/learning/venv/bin/python -m pip install -r WalkTraining/learning/packages/torch-cpu.txt      # no card
git clone https://github.com/EmbarkStudios/emote WalkTraining/learning/emote
git -C WalkTraining/learning/emote checkout <the commit in packages/emote.txt>
```

On Linux pip unpacks PyTorch in `/tmp`; if that is too small, put `TMPDIR=<another folder>` before the command. Don't install Emote itself:
it asks for versions of PyTorch that are years old, and works with this one from its folder.

This is also the way for cards that need another PyTorch, such as a GTX 10 (`https://download.pytorch.org/whl/cu126` instead of `cu130`).
[PyTorch's own page](https://pytorch.org/get-started/locally/) knows which there are. This says whether it knows your card, with `True` at the end:

```sh
WalkTraining/learning/venv/bin/python -c "import torch; print(torch.cuda.is_available())"
```

</details>

AMD cards may print `(null): No such file or directory`, which means nothing.

### First the small test

It learns to keep standing while it gets pushed, which shows whether everything works:

```sh
WalkTraining/learning/venv/bin/python WalkTraining/learning/train.py WalkTraining/learning/recipes/leaper-stand.json --data <folder>
```

`<folder>` is your game data. The first start also builds the C# part, which takes a minute. Then there is a line every 20 seconds.
Look at `fell`, the share of tries that ended in a fall: it starts at about 0.5 and is below 0.05 after a minute. It ends by itself
after 15 million decisions, which took about 4 minutes here (60,000 to 75,000 a second). Without a graphics card it was about
11,000 a second with 6 threads, so some 25 minutes.

When `fell` doesn't come down, or it stops with an error, something is wrong with the setup, and the walk won't work either.

### Then the walk

```sh
WalkTraining/learning/venv/bin/python WalkTraining/learning/train.py WalkTraining/learning/recipes/leaper-walk.json --data <folder> --targets WalkTraining/learning/recipes/leaper-aims.json
```

It takes about 20 minutes here (22,000 decisions a second) and ends by itself after 25 million decisions. What you should see:

| After | |
| --- | --- |
| 1 minute | It falls in every try (`fell 1.00`) |
| 6 minutes | It walks about as fast as it is told (`262 of 250 cm/s`), and `fell` is below 0.05 |
| The rest | The numbers hardly change any more, but the walk does: it gets calmer, and puts its feet down softer |

**How good is it?** On level ground it is the best one so far: full strides of about 4 metres, a body that sways and has weight, and
feet that are put down and not stabbed into the ground. Two runs came out alike: after 18 to 19 million decisions the front feet landed
at 4.5 to 5.3 metres a second and the front left one went up by about 60 centimetres. Look at every walk it saved, as the best one
need not be the last. It only ever saw level ground, so on anything harder it falls nearly every time.

### And hard ground

```sh
WalkTraining/learning/venv/bin/python WalkTraining/learning/train.py WalkTraining/learning/recipes/leaper-cross.json --data <folder>
```

This starts from nothing and takes about 70 minutes. After 25 million decisions it goes over slopes, ledges, boulders and the maps. It
measures the maps first, which takes a moment. The ground gets harder for whoever gets along, so it falls more again from there on.

**It gets over most of it, and doesn't look good.** Towards the end it got over 6 to 6.5 of the ten levels of made-up ground on average,
and arrived in 39 to 49 of 60 tries on the hardest stretches of the maps. But it stabs its feet into the ground, and never walks calmly.
A walk over hard ground that puts its feet down softer is what we would like help with.

We tried to get both into one walk, three times: each time it lost the calm walk, or the hard ground. So they are two walks now, and this
one doesn't need to look good on level ground.

A third of its tries on hard ground are on the maps of your game data (`"maps"` among the `grounds` of a recipe), wherever spawners
send it, but never on the stretches that `survey` picks. Without them it forgot the ground of the maps the longer it learned. They
take about 3 GB of memory.

### All recipes

| Recipe | What it teaches | How far it is |
| --- | --- | --- |
| `leaper-stand` | To keep standing while it gets pushed | Works, 4 minutes. Made to test the setup, not to look good |
| `leaper-walk` | The calm walk on level ground | Works, 20 minutes. The best one so far |
| `leaper-cross` | To get over hard ground | Works, 70 minutes. It gets over most of it, but stabs its feet into the ground |
| `leaper-run` | To run at 8 metres a second, as it does after somebody it chases | Works on level ground, 27 minutes: full strides, two feet at a time. It learns to go fast first, and after 12 minutes it runs at 8.1 metres a second straight on, but falls in 16 of 100 tries with bends of up to 150 degrees. Then it learns to start and to turn: it falls in 2 of 100, and is down to 6.6 metres a second for it. So far that was tried as two runs, the second one with `--from`. Nobody worked on its look yet |
| `leaper-turn` | To stand high and calm, and turn on the spot | Works, 16 minutes: it steps until its legs are straight again, both ways, and didn't fall once in 160 turns on level ground. But it stops short: 6 to 15 degrees in big turns, and 20 to 24 in a turn of 45, where some of its feet hardly move. So far that was tried as two runs, the second one with `--from` |
| `leaper-lost-leg` | To get along with one or two legs broken off, whole or from the knee on | Only tried for 15 minutes, on level ground: with one leg lost it goes on at 2 metres a second and mostly stays up, but it always falls without its left front one |
| `bastion-walk` | To walk on six legs, half of the time one way while it faces another | Only tried for 10 minutes: it walks at the speed it is told after 5, without falling, but it hops on two or three of its feet, lifts them up to 1.2 metres high, leans, and doesn't face what it should yet |
| `bombardier-walk` | To walk on six legs, half of the time one way while it faces another | Works on level ground, 30 minutes: it walks at the speed it is told with even steps, and fell twice in four hours. It still falls a lot for the first 15 minutes, so don't stop it early. Two seconds after it is told what to face, it is within 15 degrees of it in two of three cases as it walks, and nearly always as it stands. Its middle feet stand for too short a time, and nobody tried it on rough ground yet |
| `bully-walk` | To walk on four heavy legs, as it does while it roams | Only tried for 14 minutes, on level ground: it walks at the speed it is told after 3, with even steps and without falling. It doesn't turn on the spot yet, drifts when it is to stand, and hardly lifts its feet |
| `bully-run` | To run at 8 metres a second, half as fast as it is to charge in a raid | Only tried for 15 minutes, on level ground, and it runs: strides of 6 metres, two feet at a time, hardly ever falling. It is in the air too much for something that heavy, runs about 12 degrees off its way, and can't turn on the spot |

Most of these are beginnings. Their numbers were set once by hand and hardly tuned, so there is a lot to gain: how long a step takes,
when each foot steps, how high the body is, what costs how much.

For another ARC a recipe names it in its `lesson` (`"arc": "Bastion"`), and its drives need to fit what it weighs (`stiffness`,
`damping`, `mostForce`). With `"faces": true` it is also told what to face, and then `sideways` in an `exercise` says how often that is
something else than its way. In the `style` there is one entry for each foot, first the left ones from front to back, then the right ones.
The Bully's are in another order: front left, front right, back left, back right.
With `maimed` in an `exercise` legs break off in that share of the tries, and `missing` in the `lesson` is what it then feels of them: give
it a number that is never felt, such as -1.

`pace` in the `lesson` is how fast it goes when it is measured and filmed, which a run needs to have. `aims` names the file in `recipes`
that the walk is scored against when it is packed to be sent in. Leave it out where those aims don't fit: the ones of the Leaper are for
its calm walk, and say nothing about a run.

Hard ground is made for an ARC of the Leaper's size so far. The Bully is much heavier than the others, so its joints need
more force: it stands with a `stiffness` of 60000, a `damping` of 5000 and a `mostForce` of 5e7.

### Running it

Ctrl+C saves and ends a run, and the same command goes on with it. `--from <folder of another run>` starts with what that one learned, as
long as both networks have the same size. `--minutes` stops it by itself, `--threads` says how much of the
processor it may use, and `--pause-for <programs>` makes it stand aside while one of these programs runs, such as a game.

What each name in a recipe means is said where it is read: the rewards and costs in `learning/rewards.py`, the made-up walk and its
judge in `learning/style.py`, and what the ARCs are told to do in `src/Ares.WalkTraining/Learning/WalkExercise.cs`.

A run writes into `learning/runs/<recipe>`:

| File | What it is |
| --- | --- |
| `log.csv` | How it gets along: speed, falls, every kind of reward |
| `scores.csv` | The score of every saved walk, with `--targets` |
| `walks/*.json` and `*.weights` | The saved walks, as plain numbers, named after how many million decisions they learned from |
| `state.pt` | Everything needed to go on. It stays on your computer |

To look at a walk, next to the one the raid works out by itself (this needs [Blender](https://www.blender.org/) 5 and ffmpeg):

```sh
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- videos --data <folder> --out <folder for videos> --clip flat-side --walk WalkTraining/learning/runs/leaper-walk/walks/<number>.json
```

Without `--clip` it makes all clips. This says how hard the ground is it gets over:

```sh
dotnet run -c Release --project WalkTraining/src/Ares.WalkTraining.Tool -- climb --data <folder> --walk WalkTraining/learning/runs/leaper-walk/walks/<number>.json
```

Watch the videos, and don't trust the score alone: a walk can have all the right numbers and still look dead.

### See it in a raid

This puts the walk with the best score, or the last one of a run without scores, where your raids find it. `my-changes` is the folder next to
your `ares-host.conf`; make it if there is none.

```sh
python3 WalkTraining/learning/use.py WalkTraining/learning/runs/<name of the recipe> --into <folder>/my-changes
```

Then restart Host. `--walk <number>` takes another walk, and `use` in the recipe says what the ARC uses it for; `--as` changes that.
A run, a turn or a walk for lost legs needs one for level or hard ground beside it. What the ARC does without one of them, how to take yours
where your game data holds the game's, and how to get rid of it again is in
[ARC movement](../docs/content-files/arc-movement.md#walks-trained-with-ares).

### Recipes, and sending one in

A recipe is all there is to a walk: the size of the network, what the Leapers are told to do and when it changes, what is rewarded,
the made-up walk it is to look like, and the seed. Copy one, change it and give the copy to `train.py`. The same recipe gives a
similar walk again, though not the very same one, because graphics cards don't count alike.

If yours walks better, or if you learned what doesn't work, send it in. This packs everything for it into one file:

```sh
python3 WalkTraining/learning/report.py WalkTraining/learning/runs/<name of the recipe> --data <folder>
```

It takes the saved walk with the best score, or the last one of a run without scores; `--walk <number>` takes another. It measures that walk,
lets it `climb`, and makes five videos of made-up ground if [Blender](https://www.blender.org/) 5 and ffmpeg are there, which takes some minutes
each (`--clips flat-side rubble` makes only these, `--clips` alone none). On Windows, `--blender` and `--ffmpeg` say where the programs are.

The `.zip` is in the folder of the run afterwards. It has the recipe, the tables, the videos and a text with what is different from the recipe
here, how long it learned, and the models of your card and processor. The trained walk, `state.pt` and your game data are never in it, and it is
not written when it would hold your user name, the name of your computer or one of its folders. Look into it all the same before you send it.

Then open an [issue with the result](https://github.com/NobodyByName/ARES-Server/issues/new?template=walk-training-result.yml), paste the text
and attach the file. If anything here doesn't work, open an [ordinary one](https://github.com/NobodyByName/ARES-Server/issues).

Trained walks are not merged as files: we train again from the recipe. Never send `state.pt` or your game data to anybody, and don't use a
`state.pt` from somebody else.

The aims in the recipes and in `leaper-aims.json` are round numbers, set by hand from how a Leaper walks in the game. The rewards
are the usual ones for robots with legs, and `rewards.py` and `style.py` name the papers.

### Take a part of the work

[Issue #987](https://github.com/NobodyByName/ARES-Server/issues/987) is the whole plan: which ARCs still need a walk of their own, and what each of
them has to be able to do. Every recipe that is missing has an issue of its own there.

**To start today,** take one of the experiments in [issue #990](https://github.com/NobodyByName/ARES-Server/issues/990): they are about the
Leaper's calm walk on hard ground, and need nothing but the two recipes above.

1. Pick an experiment, or an issue that is assigned to nobody, and comment there that you take it, and what you want to try, so that no two
   people train the same thing. Some issues say that the trainer has to learn something else first; they can start once that is done.
2. Say there how it goes, also when it doesn't get better: what didn't work saves the next one a night of learning.
3. Send in what came of it, as above. If you stop, say so, and somebody else can go on.

You don't have to write anything for it. Somebody who watches the videos and says what looks wrong helps too, and so does a run on a card nobody
tried yet.

### Emote's licence

Emote is by Embark Studios. Its repository has an Apache 2.0 and an MIT licence, and its `pyproject.toml` says MIT. Its
`emote/utils/gamma_matrix.py` comes from [agency](https://github.com/jackharmer/agency) (MIT). Nothing of it is part of this repository.

## How it works

| Folder | What it does |
| --- | --- |
| `Places` | Where it walks: level ground, curves, slopes, steps, rubble, a push from the side, ten minutes without a stop, made-up ground with levels, and stretches of a map |
| `Recording` | Lets a way of walking walk over a place and keeps where every part was. The same seed gives the same walk |
| `Measuring` | Turns that into numbers: speed, step cycle, order of the feet, how they stand, lift, slide and stride, body, joints, effort, falls |
| `Scoring` | Compares numbers with what they should be |
| `Videos` | Cuts clips out of walks, drawn by `video/render_walk.py` from plain shapes |
| `Learning` | Many ARCs that learn at once. `learning/` has the part in Python, which shares a file in memory with it |

A `WalkCandidate` is a way of walking: the computed one, or a network. `WalkSuite` lets candidates walk over the places, and
`WalkLadder` over the made-up ground. ARCs never learn on the very ground they are measured at.

## The score

A target is a number with the spread it has from walk to walk. A number that is as near as another walk of the same kind
would be costs nothing; beyond that it costs its distance in spreads, 10 at most. The spread is never taken smaller than what
somebody who watches would notice (`Fine` of a `WalkMeasure`): those limits are estimates. Every topic counts the same at a
place, and every place counts the same. Look at the legs, the topics and the worst numbers too: a good sum can hide one bad leg.
