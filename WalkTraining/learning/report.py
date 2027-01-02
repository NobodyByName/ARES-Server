"""Packs what came of a run into one file to send in: the recipe, the tables, videos and a text for the issue.

    python3 WalkTraining/learning/report.py WalkTraining/learning/runs/<name> --data <folder> [--walk <number>]

The trained walk, state.pt and everything of the game data stay on this computer. Before the file gets its name, it is looked through for
names and folders of this computer. Only Python's own library is used here.
"""

import argparse
import csv
import getpass
import io
import json
import os
import re
import shutil
import statistics
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path

import setup

HERE = Path(__file__).resolve().parent
CLONE = HERE.parent.parent
RECIPES = HERE / "recipes"
CLIPS = ("flat-side", "curve", "rubble", "push", "boulders")
TEXTS = ("report.md", "recipe.json", "log.csv", "scores.csv", "measure.txt", "climb.txt")
# GitHub takes no bigger attachment.
MOST_MEGABYTES = 25
NEW_ISSUE = "https://github.com/NobodyByName/ARES-Server/issues/new?template=walk-training-result.yml"
# A folder of somebody: /home/me/..., C:\..., \\computer\...
FOLDERS = re.compile(r"(?<![\w./<])/(?:[\w.~-]+/)+[\w.~-]*|(?<!\w)[A-Za-z]:[\\/](?!/)|\\\\\w+")
HOMES = re.compile(rb"/home/|/Users/|[A-Za-z]:[\\/]Users[\\/]")


def arguments():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("run", type=Path, help="the folder of the run, such as WalkTraining/learning/runs/leaper-walk")
    parser.add_argument("--data", type=Path, required=True, help="the folder ARES-GameDataExtract wrote from your copy of the game")
    parser.add_argument("--walk", help="the number of a saved walk, such as 00080.35 (by default the one with the best score, or the last one)")
    parser.add_argument("--clips", nargs="*", default=CLIPS, metavar="CLIP", help=f"the videos to make ({' '.join(CLIPS)}); none with nothing behind it")
    parser.add_argument("--threads", type=int, default=max(1, (os.cpu_count() or 4) - 2), help="how many threads it may use")
    parser.add_argument("--blender", default="blender", help="the Blender program")
    parser.add_argument("--ffmpeg", default="ffmpeg", help="the ffmpeg program")
    parser.add_argument("--tool", nargs="+", help="how to start ARES-WalkTraining (by default it is built from the source)")
    parser.add_argument("--check", action="store_true", help="only say what would be packed")
    return parser.parse_args()


def rows(file):
    if not file.exists():
        return []
    with file.open(newline="", encoding="utf-8") as opened:
        return list(csv.DictReader(opened))


def chosen(run, number, scored):
    """The saved walk to send, and why that one. Its scores only count when there are aims for this kind of walk."""
    walks = {file.stem: file for file in sorted((run / "walks").glob("*.json")) if file.with_suffix(".weights").exists()}
    if not walks:
        sys.exit(f"{run} holds no saved walk.")
    if number:
        found = [name for name in walks if name == number or float(name) == float(number)]
        if not found:
            sys.exit(f"There is no walk {number}. There are: {' '.join(walks)}")
        return walks[found[0]], "chosen by hand"
    scores = {row["walk"]: float(row["score"]) for row in rows(run / "scores.csv") if scored and row["walk"] in walks}
    if scores:
        return walks[min(scores, key=scores.get)], f"the best score of {len(scores)}"
    return walks[max(walks)], "the last one"


def leaves(value, name=""):
    """Every single value of a recipe with where it is."""
    if isinstance(value, dict):
        return {at: leaf for key, part in value.items() for at, leaf in leaves(part, f"{name}.{key}" if name else key).items()}
    if isinstance(value, list) and any(isinstance(part, (dict, list)) for part in value):
        return {at: leaf for index, part in enumerate(value, 1) for at, leaf in leaves(part, f"{name} {index}").items()}
    return {name: value}


def changes(recipe):
    """The recipe of ARES that is most like this one, and what is different."""
    mine = leaves(recipe)
    best = None
    for file in sorted(RECIPES.glob("*.json")):
        theirs = json.loads(file.read_text(encoding="utf-8"))
        if "phases" not in theirs:
            continue
        theirs = leaves(theirs)
        lines = [f"{name}: {json.dumps(theirs[name]) if name in theirs else 'not there'} -> {json.dumps(mine[name]) if name in mine else 'taken out'}"
                 for name in {**theirs, **mine} if name != "about" and (name not in mine or name not in theirs or theirs[name] != mine[name])]
        if best is None or len(lines) < len(best[1]):
            best = file.stem, lines
    return best


def computer():
    """The models of the card and the processor, and nothing else about the computer."""
    card = None
    if setup.PYTHON.exists():
        card = setup.output(str(setup.PYTHON), "-I", "-c", "import torch\nprint(torch.cuda.get_device_name() if torch.cuda.is_available() else '')")
    card = card or ", ".join(name for _, name, _ in setup.cards()) or "no graphics card"
    processor = None
    if setup.WINDOWS:
        import winreg
        with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0") as key:
            processor = winreg.QueryValueEx(key, "ProcessorNameString")[0]
    else:
        names = re.findall(r"^model name\s*:\s*(.+)$", Path("/proc/cpuinfo").read_text(), re.MULTILINE)
        processor = names[0] if names else None
    return f"{card}, {(processor or 'unknown processor').strip()}, {os.cpu_count()} threads"


def version():
    commit = setup.output("git", "-C", str(CLONE), "rev-parse", "HEAD")
    changed = setup.output("git", "-C", str(CLONE), "status", "--porcelain", "--untracked-files=no")
    return (commit or "unknown") + (" with changes of my own" if changed else "")


def measured(tool, what, walk, options, *more):
    print(f"Running {what}", flush=True)
    done = subprocess.run([*tool, what, "--data", str(options.data), "--walk", str(walk), "--threads", str(options.threads), *more], stdout=subprocess.PIPE, encoding="utf-8", errors="replace")
    if done.returncode != 0:
        sys.exit(f"{what} failed.")
    return done.stdout.strip() + "\n"


def videos(tool, walk, options, folder):
    """Videos of made-up ground, next to the walk the raid works out by itself. Made smaller, and without what programs write into files about themselves."""
    made, why = {}, None
    missing = [program for program in (options.blender, options.ffmpeg) if shutil.which(program) is None]
    if missing:
        return made, f"{' and '.join(missing)} not found"
    for clip in options.clips:
        print(f"Drawing {clip}, which takes some minutes", flush=True)
        work = folder / clip
        done = subprocess.run([*tool, "videos", "--data", str(options.data), "--walk", str(walk), "--threads", str(options.threads), "--out", str(work), "--clip", clip,
                               "--blender", options.blender, "--ffmpeg", options.ffmpeg], stdout=subprocess.PIPE, stderr=subprocess.PIPE, encoding="utf-8", errors="replace")
        small = folder / f"{clip}.mp4"
        if done.returncode == 0 and (work / f"{clip}.mp4").exists():
            done = subprocess.run([options.ffmpeg, "-hide_banner", "-loglevel", "error", "-y", "-i", str(work / f"{clip}.mp4"), "-map_metadata", "-1", "-fflags", "+bitexact",
                                   "-vf", "scale=1280:-2", "-c:v", "libx264", "-crf", "28", "-threads", str(options.threads), "-movflags", "+faststart", str(small)], stderr=subprocess.PIPE,
                                  encoding="utf-8", errors="replace")
        shutil.rmtree(work, ignore_errors=True)
        if done.returncode != 0 or not small.exists():
            print(f"{clip} failed:\n{(done.stderr or '')[-1500:]}", file=sys.stderr)
            why = f"{clip} could not be drawn"
            break
        made[small.name] = small.read_bytes()
    return made, why


def text_of(recipe, arc, walk, reason, run, tables, about_videos):
    """What goes into the issue."""
    base, different = changes(recipe)
    log = rows(run / "log.csv")
    until = next((row for row in log if float(row["decisions"]) >= float(walk.stem) * 1e6), log[-1] if log else None)
    speeds = [float(row["per second"]) for row in log]
    score = re.search(r"^in all +(\S+)", tables["measure.txt"], re.MULTILINE)
    lines = [f"**{arc}**: {recipe.get('about', 'no description')}", "", f"- Walk {walk.stem}, {reason}: {float(walk.stem):.2f} million decisions"
             + (f" in {float(until['minutes']):.0f} minutes, {statistics.median(speeds):,.0f} a second" if until else "")]
    if log:
        lines.append(f"- The whole run: {float(log[-1]['decisions']) / 1e6:.2f} million decisions in {float(log[-1]['minutes']):.0f} minutes")
    lines += [f"- Packed on: {computer()}", f"- ARES at {version()}"]
    if score:
        lines.append(f"- Score against the aims for the {arc}: {score[1]} (0 is as it should be, 10 the farthest off)")
    if about_videos:
        lines.append(f"- No videos, or not all: {about_videos}")
    lines += ["", f"Recipe: like `{base}`" + (", with these changes:" if different else ", unchanged."), ""]
    if different:
        lines += ["```text", *different[:60], *([f"and {len(different) - 60} more"] if len(different) > 60 else []), "```", ""]
    return "\n".join([*lines, "```text", tables["climb.txt"].rstrip(), "```", ""])


def personal():
    """What nobody should learn from the file: the names of this user and this computer."""
    names = {getpass.getuser(), Path.home().name, setup.platform.node(), setup.platform.node().split(".")[0]}
    for key in ("user.name", "user.email"):
        name = setup.output("git", "-C", str(CLONE), "config", key) or ""
        # Also a first name alone, and what is before the @.
        names |= {name, name.split("@")[0], *(part for part in re.split(r"[\s.@+_]+", name.split("@")[0]) if len(part) > 2)}
    return {name for name in names if len(name) > 1}


def ordinary(tables):
    """Every word that is in such a file anyway: of the recipes here, the tables, the text around them and the models of card and processor."""
    public = [HERE.parent / "README.md", Path(__file__), *RECIPES.glob("*.json")]
    return "\n".join([*(file.read_text(encoding="utf-8") for file in public), *tables.values(), computer()])


def has_word(word, text):
    return re.search(rf"(?<![^\W_]){re.escape(word)}(?![^\W_])", text, re.IGNORECASE) is not None


def problems(file, options, known):
    """Looks through the finished file. Words of `known` give nobody away, also when a user is called like one of them."""
    found = []
    names = {name for name in personal() if not has_word(name, known)}
    folders = {str(folder) for folder in (Path.home(), CLONE, options.data.resolve(), options.run.resolve())}
    with zipfile.ZipFile(file) as packed:
        for name in packed.namelist():
            content = packed.read(name)
            if name in TEXTS:
                text = content.decode("utf-8")
                if name == "recipe.json":
                    # Letters can be written as numbers in there.
                    text += json.dumps(json.loads(text), ensure_ascii=False)
                found += [f"{name} has the folder {match[0]}" for match in FOLDERS.finditer(text)]
                found += [f"{name} has the folder {folder}" for folder in folders if folder in text]
                # The other files are numbers and the words of the program.
                found += [f"{name} has the name {word}" for word in names if name in ("recipe.json", "report.md") and has_word(word, text)]
            elif name.removesuffix(".mp4") in options.clips and content[4:8] == b"ftyp":
                # Short names come up by chance in the pictures of a video.
                found += [f"{name} has the name or folder {word}" for word in names | folders if len(word) > 5 and word.encode() in content]
                found += [f"{name} has a folder"] if HOMES.search(content) else []
            else:
                found.append(f"{name} doesn't belong into it")
            if name.endswith(".csv") and not only_numbers(content.decode("utf-8")):
                found.append(f"{name} has more than numbers in it")
    return sorted(set(found))


def only_numbers(table):
    try:
        for row in list(csv.reader(io.StringIO(table)))[1:]:
            for cell in row:
                float(cell or 0)
    except ValueError:
        return False
    return True


def main():
    options = arguments()
    # Some consoles can't show every letter a description may have.
    sys.stdout.reconfigure(errors="replace")
    run = options.run
    if not (run / "recipe.json").exists():
        sys.exit(f"{run} is not the folder of a run: it has no recipe.json.")
    if not options.data.is_dir():
        sys.exit(f"{options.data} is no folder.")
    recipe = json.loads((run / "recipe.json").read_text(encoding="utf-8"))
    arc = recipe.get("lesson", {}).get("arc", "Leaper")
    # A score only says something for the kind of walk the aims were set for, so the recipe has to name them.
    aims = RECIPES / Path(recipe["aims"]).name if recipe.get("aims") else None
    walk, reason = chosen(run, options.walk, scored=aims is not None)
    print(f"{arc}, walk {walk.stem} ({reason})")
    if options.check:
        print(f"It would pack {', '.join(name for name in TEXTS if name not in ('log.csv', 'scores.csv') or (run / name).exists())} and the videos {' '.join(options.clips) or '(none)'}.")
        return

    tool = options.tool
    if not tool:
        project = HERE.parent / "src/Ares.WalkTraining.Tool"
        subprocess.run(["dotnet", "build", "-c", "Release", "-v", "q", "-nologo", str(project)], check=True)
        tool = ["dotnet", str(project / "bin/Release/net10.0/ARES-WalkTraining.dll")]
    if aims and not aims.exists():
        sys.exit(f"The recipe names {aims.name} as its aims, but {RECIPES} has no such file.")
    tables = {"measure.txt": measured(tool, "measure", walk, options, *(["--targets", str(aims)] if aims else [])), "climb.txt": measured(tool, "climb", walk, options)}
    # The pictures of a video take a lot of room for a moment, so they don't go into the system's folder for that, which often is in memory.
    with tempfile.TemporaryDirectory(prefix="report-", dir=run) as folder:
        made, why = videos(tool, walk, options, Path(folder)) if options.clips else ({}, "left out")
    text = text_of(recipe, arc, walk, reason, run, tables, why)
    content = {"report.md": text, "recipe.json": (run / "recipe.json").read_text(encoding="utf-8"), **tables, **made}
    content.update({name: (run / name).read_text(encoding="utf-8") for name in ("log.csv", "scores.csv") if (run / name).exists()})

    packed = run / f"{arc.lower()}-{walk.stem}.zip"
    unchecked = run / "report.new"
    with zipfile.ZipFile(unchecked, "w", zipfile.ZIP_DEFLATED) as file:
        for name, value in content.items():
            file.writestr(name, value)
    found = problems(unchecked, options, ordinary(tables))
    if found:
        unchecked.unlink()
        sys.exit("Nothing was packed, because it would tell something about you or this computer:\n" + "\n".join(f"- {problem}" for problem in found)
                 + f"\nIf it comes from a description in the recipe, change it in {run / 'recipe.json'}.")
    os.replace(unchecked, packed)

    megabytes = packed.stat().st_size / 1e6
    print(f"\n{text}\nThat text is for the issue: {NEW_ISSUE}\nAttach {packed} to it ({megabytes:.1f} MB). Watch the videos first, and say what you see.")
    if megabytes > MOST_MEGABYTES:
        print(f"GitHub only takes {MOST_MEGABYTES} MB. Make fewer videos with --clips.")


if __name__ == "__main__":
    main()
