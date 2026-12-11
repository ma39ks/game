#!/usr/bin/env python3
"""Automated defect sweep for the Timber & Stone rebuild.

Runs the player headless through the two states the CLI can reach (menu and
in-game), then checks the frames and the runtime diagnostics for the defect
classes that have bitten us before:

  blank / mono frame      - nothing drew or one flat colour everywhere
  magenta patches         - missing texture / stripped shader sentinel
  giant uniform-grey region - placeholder slab covering the terrain
  atlas not filled        - TextureManager never packed the shipped tiles
  LoadImage failing       - player cannot read the loose tiles/ PNGs
  unexpected null-material renderer - objects that will draw as magenta

Exit code 0 = clean, 1 = defects found. Report: app/shots/qa/qa_report.json
"""
import json
import os
import re
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
APP = os.path.dirname(HERE)
BUILD = os.path.join(APP, "Build")
GAME = os.path.join(BUILD, "Game.x86_64")
QA = os.path.join(APP, "shots", "qa")
XVFB = "xvfb-run -a --server-args=-screen 0 1280x720x24"


def magenta_frac(path):
    from PIL import Image
    import numpy as np
    a = np.array(Image.open(path).convert("RGB")).astype(int)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    mag = (r > 110) & (b > 110) & (g < 80)
    return float(mag.mean())


def frame_stats(path):
    from PIL import Image
    import numpy as np
    a = np.array(Image.open(path).convert("L"))
    std = float(a.std())
    # largest flat region: share of pixels within +-6 of the modal value
    hist = np.bincount(a.ravel(), minlength=256)
    mode = int(hist.argmax())
    flat = float((np.abs(a - mode) <= 6).mean())
    return std, flat, mode


def magenta_clusters(path, min_px=30):
    """Cluster magenta sentinel pixels (missing-texture / corrupted atlas
    padding). The stray dry-grass quads carry magenta outlines; a bare
    missing texture shows up here too."""
    from PIL import Image
    import numpy as np
    a = np.array(Image.open(path).convert("RGB")).astype(int)
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    mask = (r > 110) & (b > 110) & (g < 80)
    h, w = mask.shape
    seen = np.zeros_like(mask)
    found = []
    for y0 in range(h):
        row = mask[y0]
        for x0 in range(w):
            if not row[x0] or seen[y0, x0]:
                continue
            stack = [(y0, x0)]
            seen[y0, x0] = True
            n = 0
            while stack:
                y, x = stack.pop()
                n += 1
                for dy in (-1, 0, 1):
                    for dx in (-1, 0, 1):
                        ny, nx = y + dy, x + dx
                        if 0 <= ny < h and 0 <= nx < w and mask[ny, nx] and not seen[ny, nx]:
                            seen[ny, nx] = True
                            stack.append((ny, nx))
            if n >= min_px:
                found.append(n)
    return found


def main():
    os.makedirs(QA, exist_ok=True)
    results = []
    menu = os.path.join(QA, "menu.png")
    ingame = os.path.join(QA, "ingame.png")
    st = os.path.join(QA, "ingame.json")
    env = dict(os.environ)
    env["TNS_INGAME_SHOT"] = ingame
    for name, cmd in (
        ("menu shot", [GAME, "--screenshot", menu]),
        ("self-test shot", [GAME, "--self-test", st]),
    ):
        p = subprocess.run(cmd, cwd=BUILD, env=env, capture_output=True, timeout=420)
        results.append({"step": name, "passed": p.returncode == 0, "detail": f"exit {p.returncode}"})

    diag_path = st + ".diag.txt"
    diag = open(diag_path, encoding="utf8", errors="replace").read() if os.path.exists(diag_path) else ""

    for label, path in (("menu frame", menu), ("ingame frame", ingame)):
        if not os.path.exists(path):
            results.append({"step": label, "passed": False, "detail": "missing"})
            continue
        mf = magenta_frac(path)
        std, flat, mode = frame_stats(path)
        results.append({"step": label + " not blank", "passed": std > 8.0,
                        "detail": f"luma std={std:.1f}"})
        results.append({"step": label + " no magenta patches", "passed": mf < 0.005,
                        "detail": f"magenta share={mf*100:.3f}%"})
        if "ingame" in label:
            # the menu is a flat blue field by original design; only in-game frames
            # must not be one giant placeholder-grey slab
            results.append({"step": label + " no placeholder-grey field", "passed": flat < 0.55,
                            "detail": f"largest flat share={flat*100:.1f}% (luma {mode})"})
            found = magenta_clusters(path)
            results.append({"step": label + " no magenta-edged quads / sentinels", "passed": not found,
                            "detail": f"{len(found)} magenta clusters >=30px (sizes {sorted(found, reverse=True)[:6]})"})

    m = re.search(r"textureMap entries: (\d+)", diag)
    results.append({"step": "atlas packed", "passed": bool(m) and int(m.group(1)) >= 30,
                    "detail": m.group(1) if m else "no diag"})
    m = re.search(r"manual LoadImage grassA0: ok=(\w+) size=(\d+)x(\d+)", diag)
    results.append({"step": "tiles load in player", "passed": bool(m) and m.group(1) == "True" and m.group(2) == "16",
                    "detail": m.group(0) if m else "no diag"})
    m = re.search(r"with mesh: (\d+)", diag)
    results.append({"step": "chunk meshes built", "passed": bool(m) and int(m.group(1)) >= 300,
                    "detail": m.group(1) if m else "no diag"})
    bad = [l for l in diag.splitlines() if l.startswith("null-material renderer:") and "xxWATERCHUNK" not in l]
    results.append({"step": "no unexpected null-material renderers", "passed": not bad,
                    "detail": "; ".join(bad[:3]) or "only water chunks"})

    failed = [r for r in results if not r["passed"]]
    report = {"version": 1, "steps": results}
    with open(os.path.join(QA, "qa_report.json"), "w") as f:
        json.dump(report, f, indent=2)
    for r in results:
        print(("PASS " if r["passed"] else "FAIL ") + r["step"] + " :: " + r["detail"])
    print(f"{len(results)-len(failed)}/{len(results)} checks pass")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())