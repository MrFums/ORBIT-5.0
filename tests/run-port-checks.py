"""Run the portable ORBIT regression cases used as a porting baseline.

    python tests/run-port-checks.py                (both SPT versions)
    python tests/run-port-checks.py --spt 4.1      (one)
    python tests/run-port-checks.py --spt 4.1 --only LootLifecycleHarness -- --full-search   (any harness, with its flags)

The source is shared by both versions, so it's first written out as the version compiles it (resolve.py), in a folder of
its own under the system's temp folder, and the harnesses run there.
"""

from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import argparse
import filecmp
import os
import shutil
import subprocess
import sys
import tempfile

import resolve


ROOT = Path(__file__).resolve().parents[1]
CASES = {
    "GhostInventoryHarness": [()],
    "NativeLootPickupHarness": [()],
    "LootHandsHarness": [()],
    "LootLifecycleHarness": [(), ("--inventory",), ("--full-search",)],
    "LootDispatchHarness": [(), ("--corpse-escort",), ("--member-doors",)],
    "BackpackLootHarness": [()],
    "MagazineCompatibilityHarness": [()],
    "LootRoutingRegression": [()],
    "CorpseBeltRegression": [()],
    "WoodsInteractionRegression": [()],
    "ExtractionHarness": [()],
    "BotExclusionHarness": [()],
    "DoorNavMeshCleanupHarness": [()],
    "DoorSelectionHarness": [()],
    "GhostDetectionHarness": [()],
    "GhostEncounterHarness": [()],
    "GhostWeaponVisualHarness": [()],
    "GroundPlacementHarness": [(), ("--raid165",)],
    "NavigationHarness": [("--airdrop",)],
    "LootProgressHarness": [()],
    "MemberAccessHarness": [()],
    "SpawnContactHarness": [()],
}


# The ones ported to 5.0 so far. Their own files for it are in tests-spt5.
CASES_5 = {
    "AirdropClaimRegression": [()],
    "AuthoredPointRegression": [()],
    "BackpackLootHarness": [()],
    "CorpseBeltRegression": [()],
    "ExtractionHarness": [()],
    "GrenadeDetourRegression": [()],
    "LegacyMapsRegression": [()],
    "LootRoutingRegression": [()],
    "NavigationHarness": [("--airdrop",)],
    "WoodsInteractionRegression": [()],
}


def write_source(spt):
    """The resolved source, kept between runs so only what changed is built again."""
    to = Path(tempfile.gettempdir()) / f"orbit-tests-{spt}"
    with tempfile.TemporaryDirectory() as fresh:
        resolve.write(spt, fresh)
        now = {p.relative_to(fresh) for p in Path(fresh).rglob("*") if p.is_file()}
        for rel in now:
            if not (to / rel).is_file() or not filecmp.cmp(Path(fresh, rel), to / rel, shallow=False):
                (to / rel).parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(Path(fresh, rel), to / rel)
    # a source file that's gone from the repo would still be compiled
    for p in [p for p in to.rglob("*.cs") if p.relative_to(to) not in now]:
        if not {"bin", "obj"} & set(p.relative_to(to).parts) and ".Generated." not in p.name:
            p.unlink()
    return to


def run(root, name, scenarios):
    """One harness, its cases in turn: (label, passed, output) for each."""
    project = root / "tests" / name / (name + ".csproj")
    done = []
    for index, flags in enumerate(scenarios):
        cmd = ["dotnet", "run", "--project", str(project), "-c", "Release"]
        if index:
            cmd.append("--no-build")
        result = subprocess.run([*cmd, "--", *flags], cwd=root, capture_output=True, text=True, errors="replace")
        done.append((" ".join((name, *flags)), result.returncode == 0, result.stdout + result.stderr))
    return done


def main():
    args = argparse.ArgumentParser()
    args.add_argument("--spt", choices=("4.1", "5.0"))
    args.add_argument("--only", metavar="HARNESS", help="any project under tests, also one that isn't in the list")
    args.add_argument("flags", nargs="*", help="after --: the flags to run it with")
    args = args.parse_args()
    if not shutil.which("dotnet") or not shutil.which("python"):
        print("Put dotnet (.NET 10 SDK) and python (Python 3) on PATH.", file=sys.stderr)
        return 2
    os.environ["MSBUILDDISABLENODEREUSE"] = "1"
    failed = 0
    for spt in [args.spt] if args.spt else ["4.1", "5.0"]:
        cases = {args.only: [tuple(args.flags)]} if args.only else CASES if spt == "4.1" else CASES_5
        root = write_source(spt)
        with ThreadPoolExecutor(min(6, os.cpu_count() or 1)) as pool:
            results = [r for done in pool.map(lambda c: run(root, *c), cases.items()) for r in done]
        for label, ok, output in results:
            if ok and args.only:
                print(output.strip())
            if not ok:
                failed += 1
                print(f"Failed on {spt}: {label}\n" + "\n".join(output.strip().split("\n")[-15:]), file=sys.stderr)
        print(f"SPT {spt}: passed {sum(ok for _, ok, _ in results)} of {len(results)} cases across {len(cases)} harnesses.")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
