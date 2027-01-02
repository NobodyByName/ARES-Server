"""Puts a walk that was learned where a raid of yours finds it.

    python3 WalkTraining/learning/use.py WalkTraining/learning/runs/<name> --into <your my-changes folder> [--walk <number>] [--as <use>]

Only Python's own library is used here.
"""

import argparse
import json
import shutil
import sys
from pathlib import Path

from report import chosen

USES = ("walk", "rough", "run", "stand", "lost-leg")


def arguments():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("run", type=Path, help="the folder of the run, such as WalkTraining/learning/runs/leaper-walk")
    parser.add_argument("--into", type=Path, required=True, metavar="FOLDER", help="the folder my-changes next to your ares-host.conf")
    parser.add_argument("--walk", help="the number of a saved walk, such as 00018.19 (by default the one with the best score, or the last one)")
    parser.add_argument("--as", dest="use", choices=USES, help="what the ARC is to use it for (by default what the recipe says)")
    return parser.parse_args()


def main():
    options = arguments()
    sys.stdout.reconfigure(errors="replace")
    if not (options.run / "recipe.json").exists():
        sys.exit(f"{options.run} is not the folder of a run: it has no recipe.json.")
    # A folder somewhere else would only look as if it worked.
    if not options.into.is_dir():
        sys.exit(f"{options.into} is no folder. Make the folder my-changes next to your ares-host.conf first.")
    recipe = json.loads((options.run / "recipe.json").read_text(encoding="utf-8"))
    use = options.use or recipe.get("use")
    if use not in USES:
        sys.exit(f"The recipe doesn't say what the walk is for. Say it with --as and one of: {', '.join(USES)}")
    arc = recipe.get("lesson", {}).get("arc", "Leaper")
    walk, reason = chosen(options.run, options.walk, scored=bool(recipe.get("aims")))
    folder = options.into / "walks" / arc.lower()
    folder.mkdir(parents=True, exist_ok=True)
    for kind in (".json", ".weights"):
        shutil.copyfile(walk.with_suffix(kind), folder / f"{use}{kind}")
    print(f"The {arc} uses walk {walk.stem} ({reason}) as its {use} now: {folder / use}.json and .weights")
    print("Restart Host. What a raid uses is in its log, under own_walks.")
    print(f'If your game data holds walks of the game too, also set "ownWalks": true in the "walking" of {options.into / "arcs" / arc.lower()}.json.')


if __name__ == "__main__":
    main()
