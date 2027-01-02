"""Gets everything the learning needs: a Python environment of its own with PyTorch, and Emote. It asks before it downloads anything.

    python3 WalkTraining/learning/setup.py [--card amd|nvidia|cpu] [--yes]

Everything goes into this folder, and nothing else on the computer changes. The same command goes on after a start that broke off, and repairs.
Only Python's own library is used here. Which versions it gets is written in the folder packages.
"""

import argparse
import ctypes
import importlib.util
import json
import os
import platform
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
CLONE = HERE.parent.parent
VENV = HERE / "venv"
EMOTE = HERE / "emote"
PACKAGES = HERE / "packages"
# Only there while this works. As long as the file is in it, the environment may be half done.
DOWNLOADS = HERE / "downloads"
UNFINISHED = DOWNLOADS / "unfinished"

WINDOWS = sys.platform == "win32"
PYTHON = VENV / ("Scripts/python.exe" if WINDOWS else "bin/python")
OLDEST, NEWEST = (3, 12), (3, 15)
MAKERS = {"0x10de": "nvidia", "0x1002": "amd"}
CARD_NAMES = {"amd": "an AMD card", "nvidia": "an NVIDIA card", "cpu": "the processor, without a graphics card"}
# Gigabytes: to download, on the disk when it is done, and on the disk in between.
SIZES = {("amd", False): (6.5, 16, 23), ("nvidia", False): (3, 8, 12), ("nvidia", True): (2, 5, 8), ("cpu", False): (0.3, 1.5, 2), ("cpu", True): (0.2, 1.5, 2)}


def arguments():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--card", choices=("amd", "nvidia", "cpu"), help="what it is to learn on; without this it looks for a card")
    parser.add_argument("--yes", action="store_true", help="download without asking")
    parser.add_argument("--check", action="store_true", help="only look, and change nothing")
    return parser.parse_args()


def output(*command, **more):
    """What a program prints, or None when it isn't there or fails."""
    try:
        done = subprocess.run(command, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, encoding="utf-8", errors="replace", timeout=60, **more)
    except (OSError, subprocess.TimeoutExpired):
        return None
    return done.stdout.strip() if done.returncode == 0 else None


# Looking: nothing here changes anything.

def cards():
    """The graphics cards: maker, name and memory in gigabytes, which is None when the system doesn't say."""
    found = []
    nvidia = output("nvidia-smi", "--query-gpu=name,memory.total", "--format=csv,noheader,nounits")
    for line in (nvidia or "").splitlines():
        name, _, memory = line.rpartition(", ")
        found.append(("nvidia", name, float(memory) / 1024 if memory.replace(".", "").isdigit() else None))
    if WINDOWS:
        names = output("powershell", "-NoProfile", "-Command", "(Get-CimInstance Win32_VideoController).Name") or ""
        for name in map(str.strip, names.splitlines()):
            maker = "nvidia" if "nvidia" in name.lower() else "amd" if "amd" in name.lower() or "radeon" in name.lower() else None
            if maker == "amd" or maker == "nvidia" and not nvidia:
                found.append((maker, name, None))
        return found
    for device in sorted(Path("/sys/bus/pci/devices").glob("*")):
        try:
            maker = MAKERS.get((device / "vendor").read_text().strip()) if (device / "class").read_text().startswith("0x03") else None
        except OSError:
            continue
        if maker == "amd" or maker == "nvidia" and not nvidia:
            memory = device / "mem_info_vram_total"
            name = "AMD card" if maker == "amd" else "NVIDIA card whose driver does not answer (nvidia-smi)"
            found.append((maker, name, int(memory.read_text()) / 2**30 if memory.exists() else None))
    return found


def best_card(found):
    """What to learn on when nobody says so. An AMD card with next to no memory is a part of the processor, which PyTorch rarely can use."""
    makers = {maker for maker, _, memory in found if maker == "nvidia" or memory is None or memory >= 4}
    return "nvidia" if "nvidia" in makers else "amd" if "amd" in makers and not WINDOWS else "cpu"


def free_memory():
    """Gigabytes that are free, or None."""
    if WINDOWS:
        class Status(ctypes.Structure):
            _fields_ = [("length", ctypes.c_ulong), ("load", ctypes.c_ulong)] + [(name, ctypes.c_ulonglong) for name in ("total", "free", "c", "d", "e", "f", "g")]

        status = Status()
        status.length = ctypes.sizeof(Status)
        return status.free / 2**30 if ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(status)) else None
    for line in Path("/proc/meminfo").read_text().splitlines():
        if line.startswith("MemAvailable:"):
            return int(line.split()[1]) / 2**20
    return None


def missing(card, found):
    """What has to be there before this can go on, and what only deserves a word."""
    stops, warnings = [], []
    if platform.machine().lower() not in ("x86_64", "amd64") or sys.maxsize < 2**32:
        stops.append("This needs a 64-bit Python on an x86-64 computer.")
    if importlib.util.find_spec("ensurepip") is None or importlib.util.find_spec("venv") is None:
        stops.append("Python is there without the part that makes environments. On Debian and Ubuntu: sudo apt install python3-venv")
    if output("git", "--version") is None:
        stops.append("git is missing: https://git-scm.com/downloads, or the package git of your system.")
    wanted = json.loads((CLONE / "global.json").read_text())["sdk"]["version"]
    if output("dotnet", "--version", cwd=str(CLONE)) is None:
        stops.append(f"The .NET SDK {wanted}, or a newer one of the same {wanted.split('.')[0]}.{wanted.split('.')[1]}, is missing: "
                     f"https://dotnet.microsoft.com/download/dotnet/{wanted.split('.')[0]}.{wanted.split('.')[1]}")
    if card == "amd" and WINDOWS:
        stops.append("PyTorch has no package for AMD cards on Windows. Start this with --card cpu to learn on the processor.")
    elif card == "amd" and not os.access("/dev/kfd", os.R_OK | os.W_OK):
        warnings.append("This user can't use the AMD card for computing (/dev/kfd). On Debian and Ubuntu: sudo usermod -aG render,video $USER, then log in again. "
                        "In a container or virtual machine the card has to be passed on.")
    if card != "cpu" and card not in {maker for maker, _, _ in found}:
        warnings.append(f"No {card.upper()} card was found here.")
    memory = free_memory()
    if memory is not None and memory < 8:
        warnings.append(f"Only {memory:.0f} GB of memory are free. The walk needs about 8; the small test gets along with less.")
    return stops, warnings


def pins(file):
    """The packages of a file of the folder packages that are for this computer: name and version."""
    found = {}
    for line in (PACKAGES / file).read_text().splitlines():
        package, _, only = line.partition(";")
        if "==" in package and not package.startswith("#"):
            # The only conditions in these files.
            if "linux" in only and WINDOWS or "python_version" in only and environment_version() >= (3, 15):
                continue
            name, _, version = package.strip().partition("==")
            found[plain(name)] = version
    return found


def plain(name):
    """Packages write their own names in several ways: ml_dtypes, ml-dtypes."""
    return name.lower().replace("_", "-").replace(".", "-")


def environment_version():
    """The Python of the environment, or the one it will be made with."""
    said = output(str(PYTHON), "-I", "-c", "import sys; print(*sys.version_info[:2])") if PYTHON.exists() else None
    return tuple(map(int, said.split())) if said else sys.version_info[:2]


def installed():
    """What the environment has, or None when there is none that works."""
    if UNFINISHED.exists() or not PYTHON.exists():
        return None
    said = output(str(PYTHON), "-I", "-c", "import json, pip\nfrom importlib.metadata import distributions\n"
                  "print(json.dumps({d.metadata['Name']: d.version for d in distributions()}))")
    return {plain(name): version for name, version in json.loads(said).items()} if said else None


def size(folder):
    """The bytes in a folder."""
    return sum(os.lstat(os.path.join(at, name)).st_size for at, _, names in os.walk(str(folder)) for name in names)


def emote_source():
    address, commit = (PACKAGES / "emote.txt").read_text().split()
    return address, commit


def git_of(folder):
    """git for exactly this folder. Without the two options git would take the clone of ARES around it when the folder is no repository."""
    return ["git", "--git-dir", str(folder / ".git"), "--work-tree", str(folder)]


def emote_state():
    """Whether Emote is "right", "missing", at "another" commit, or somebody's "own" that must not be touched."""
    if not EMOTE.exists():
        return "missing"
    commit = output(*git_of(EMOTE), "rev-parse", "HEAD")
    if commit == emote_source()[1]:
        return "right"
    return "another" if commit and output(*git_of(EMOTE), "status", "--porcelain") == "" else "own"


# Doing.

def run(*command, **more):
    subprocess.run([str(part) for part in command], check=True, **more)


def make_environment(card, works, needed):
    """Everything is downloaded before anything is installed. While it installs, or makes a new environment, that one counts as half done."""
    DOWNLOADS.mkdir(exist_ok=True)
    if not works:
        UNFINISHED.touch()
        print("\nMaking the Python environment", flush=True)
        run(sys.executable, "-m", "venv", *(["--clear"] if VENV.exists() else []), VENV)
    # pip unpacks here too: on many Linux systems the usual folder for that is in memory, and too small.
    temporary = DOWNLOADS / "temporary"
    shutil.rmtree(temporary, ignore_errors=True)
    temporary.mkdir(exist_ok=True)
    places = {**os.environ, "TMPDIR": str(temporary), "TEMP": str(temporary), "TMP": str(temporary)}
    wheels = DOWNLOADS / "wheels"
    # Only finished packages: nothing of what comes is run to install it. The files name every package there is, so pip doesn't look for more.
    pip = [PYTHON, "-I", "-m", "pip", "--isolated", "--disable-pip-version-check", "--no-cache-dir"]
    only = ["--only-binary", ":all:", "--no-deps"]
    small = [f"{name}=={version}" for name, version in pins("packages.txt").items() if name in needed]
    if small:
        print("\nDownloading the small packages", flush=True)
        run(*pip, "download", "-q", *only, "-d", wheels, "--index-url", "https://pypi.org/simple", *small, env=places)
    # One after the other, as pip only keeps what it has downloaded when a whole command went well. PyTorch itself comes last: when a small one
    # can't be had, that shows before the big download.
    index = re.search(r"^--index-url (\S+)", (PACKAGES / f"torch-{card}.txt").read_text(), re.MULTILINE)[1]
    for name, version in sorted(pins(f"torch-{card}.txt").items(), key=lambda pin: pin[0] == "torch"):
        if name in needed:
            print(f"\nDownloading {name}", flush=True)
            run(*pip, "download", *only, "-d", wheels, "--index-url", index, f"{name}=={version}", env=places)
    print("\nInstalling, which takes a few minutes", flush=True)
    UNFINISHED.touch()
    run(*pip, "install", "-q", *only, "--no-index", "--find-links", wheels, *(f"{name}=={version}" for name, version in needed.items()), env=places)
    UNFINISHED.unlink()


def get_emote(state):
    address, commit = emote_source()
    print(f"\nGetting Emote at {commit[:12]}", flush=True)
    if state == "another":
        run(*git_of(EMOTE), "fetch", "-q", address, commit)
        run(*git_of(EMOTE), "-c", "advice.detachedHead=false", "checkout", "-q", commit)
        return
    # A new one only gets its name when it is complete.
    DOWNLOADS.mkdir(exist_ok=True)
    folder = Path(tempfile.mkdtemp(prefix="emote-", dir=str(DOWNLOADS)))
    git = [*git_of(folder), "-c", "init.defaultBranch=main", "-c", "advice.detachedHead=false"]
    run(*git, "init", "-q")
    run(*git, "fetch", "-q", "--depth", "1", address, commit)
    run(*git, "checkout", "-q", commit)
    folder.rename(EMOTE)


TRY = """
import sys
sys.path.insert(0, sys.argv[1])
sys.dont_write_bytecode = True
import emote, torch
print("PyTorch", torch.__version__)
if torch.cuda.is_available():
    numbers = torch.ones(512, 512, device="cuda")
    assert float((numbers @ numbers)[0, 0]) == 512
    free, whole = torch.cuda.mem_get_info()
    print(f"card: {torch.cuda.get_device_name()}, {free / 2**30:.0f} of {whole / 2**30:.0f} GB free")
"""


def try_it(card):
    """Whether PyTorch and Emote start, and whether the card really counts: some are known to PyTorch and then fail at the first number."""
    try:
        done = subprocess.run([str(PYTHON), "-I", "-c", TRY, str(EMOTE)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, universal_newlines=True, timeout=300)
        said, worked = done.stdout.strip(), done.returncode == 0
    except subprocess.TimeoutExpired:
        said, worked = "no answer after 5 minutes", False
    lines = [line for line in said.splitlines() if "No such file or directory" not in line]
    print("\n" + "\n".join(lines[-12:]))
    if not worked:
        print("\nIt is all there, but it doesn't work.\n- If files went missing, delete the folders venv and emote in "
              f"{HERE}, and start this again."
              + ("\n- PyTorch needs the Visual C++ Redistributable: https://aka.ms/vs/17/release/vc_redist.x64.exe" if WINDOWS else "")
              + ("" if card == "cpu" else "\n- PyTorch may not support this card, or its driver is too old. Start this again with --card cpu to learn on the processor."))
        return False
    if card != "cpu" and not any(line.startswith("card: ") for line in lines):
        print("\nPyTorch doesn't see your card, so it would learn on the processor, which is many times slower. "
              + ("Update the driver: this needs version 580 or newer." if card == "nvidia" else "Is the user in the groups render and video?"))
        return False
    return True


def next_step():
    python, train, recipe = (path.relative_to(CLONE) for path in (PYTHON, HERE / "train.py", HERE / "recipes/leaper-stand.json"))
    print(f"\nReady. Next comes the small test, in the folder {CLONE}:\n\n    {python} {train} {recipe} --data <folder>\n\n"
          "<folder> is the game data that ARES-GameDataExtract wrote. WalkTraining/README.md says what you should see.")


def yes():
    try:
        return input("\nGo on? [y/N] ").strip().lower() in ("y", "yes")
    except EOFError:
        print("Nobody is there to answer. Start it with --yes.")
        return False


def main():
    options = arguments()
    # So that this and what pip says come in the right order, also in a file.
    sys.stdout.reconfigure(line_buffering=True)
    if not (sys.platform == "linux" or WINDOWS):
        return "This only works on Linux and Windows."
    found = cards()
    card = options.card or best_card(found)
    print("Graphics card: " + (", ".join(name + (f" with {memory:.0f} GB" if memory else "") for _, name, memory in found) or "none that PyTorch could use"))
    print(f"It will learn on {CARD_NAMES[card]}." + ("" if options.card else " --card takes another one."))
    if card == "cpu" and not options.card:
        if WINDOWS and any(maker == "amd" for maker, _, _ in found):
            print("PyTorch has no package for AMD cards on Windows.")
        print("That works, but it is slow: the small test takes about 25 minutes instead of 4, and nobody has tried how long a whole walk takes.")

    stops, warnings = missing(card, found)
    have = installed()
    wanted = {**pins("packages.txt"), **pins(f"torch-{card}.txt")}
    needed = {name: version for name, version in wanted.items() if (have or {}).get(name) != version}
    other = (have or {}).get("torch")
    if other and "torch" in needed and not options.card:
        stops.append(f"The environment has another PyTorch ({other}), maybe on purpose. Start this with --card {card} to replace it, or go on with train.py.")
    if have is None and not OLDEST <= sys.version_info[:2] <= NEWEST:
        stops.append(f"This is Python {platform.python_version()}, and the packages are for {OLDEST[0]}.{OLDEST[1]} to {NEWEST[0]}.{NEWEST[1]}: https://www.python.org/downloads/. "
                     "With several on the computer, start this with the right one, such as python3.12 or py -3.12.")
    if have is None and VENV.exists() and Path(sys.prefix).resolve() == VENV.resolve():
        stops.append("The environment has to be made anew, which can't be done from inside of it. Start this with the computer's own Python.")
    emote = emote_state()
    if emote == "own":
        stops.append(f"{EMOTE} is not Emote as it was published, or has changes. Move it away, or delete it.")
    download, stays, between = SIZES.get((card, WINDOWS), (0, 0, 0)) if "torch" in needed else (0.2, 0.5, 1)
    # What an earlier start left counts as free: it is used, or goes away.
    free = (shutil.disk_usage(str(HERE)).free + size(DOWNLOADS) + (size(VENV) if have is None else 0)) / 1e9
    if needed and free < between:
        stops.append(f"Only {free:.0f} GB are free on this disk, and it needs {between:g}; {stays:g} of them stay in use.")
    for warning in warnings:
        print(f"Note: {warning}")
    if stops:
        return "\nThis has to be solved first:\n" + "\n".join(f"- {stop}" for stop in stops)

    if not needed and emote == "right":
        print("\nEverything is already there.")
    else:
        print(f"\nThis comes into {HERE}:")
        if needed:
            if have is None and VENV.exists():
                print("- The environment in the folder venv is half done, has no pip or doesn't work any more: it is deleted and made anew.")
            if "torch" in needed:
                print("- PyTorch from download.pytorch.org" + (f" instead of {other}" if other else "") + ", and small packages from pypi.org")
            else:
                print(f"- From pypi.org and download.pytorch.org: {', '.join(needed)}")
            print(f"  Up to {download:g} GB to download, about {stays:g} GB on the disk")
        if emote != "right":
            print(f"- Emote, the library that does the learning, from {emote_source()[0]}: a few MB")
        if options.check:
            return None
        if not options.yes and not yes():
            return "Nothing was changed."
        if needed:
            make_environment(card, have is not None, needed)
        if emote != "right":
            get_emote(emote)
    if options.check:
        return None
    shutil.rmtree(DOWNLOADS, ignore_errors=True)
    if not try_it(card):
        return 1
    next_step()
    return None


if __name__ == "__main__":
    try:
        sys.exit(main())
    except subprocess.CalledProcessError as problem:
        sys.exit(f"\nThis failed: {' '.join(map(str, problem.cmd))}\nWhat it said is above. The same command goes on from here.")
    except KeyboardInterrupt:
        sys.exit("\nStopped. The same command goes on from here.")
