#!/usr/bin/env python3
"""Pixel probe for QA frames: magenta cluster boxes, fill colors, atlas census.

Read-only analysis of shots/qa frames and the atlas dump. Prints everything;
writes nothing. Usage: python3 tools/probe_pixels.py
"""
import os
from collections import deque

import numpy as np
from PIL import Image

APP = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FRAME = os.path.join(APP, "shots", "qa", "ingame.png")
ATLAS = os.path.join(APP, "shots", "qa", "ingame.json.diag.atlas.png")


def clusters(mask, min_px=30):
    h, w = mask.shape
    seen = np.zeros_like(mask)
    out = []
    ys, xs = np.nonzero(mask)
    for y, x in zip(ys, xs):
        if seen[y, x]:
            continue
        q = deque([(y, x)])
        seen[y, x] = True
        px = []
        while q:
            cy, cx = q.popleft()
            px.append((cy, cx))
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    ny, nx = cy + dy, cx + dx
                    if 0 <= ny < h and 0 <= nx < w and mask[ny, nx] and not seen[ny, nx]:
                        seen[ny, nx] = True
                        q.append((ny, nx))
        if len(px) >= min_px:
            ay = [p[0] for p in px]
            ax = [p[1] for p in px]
            out.append((min(ax), min(ay), max(ax), max(ay), len(px)))
    return out


def main():
    frame = np.array(Image.open(FRAME).convert("RGB")).astype(int)
    print("frame shape", frame.shape)
    r, g, b = frame[..., 0], frame[..., 1], frame[..., 2]
    mag = (r > 110) & (b > 110) & (g < 80)
    print("magenta px:", int(mag.sum()))
    boxes = clusters(mag)
    print("clusters>=30px:", len(boxes))
    for x0, y0, x1, y1, n in sorted(boxes, key=lambda t: -t[4])[:10]:
        cx, cy = (x0 + x1) // 2, (y0 + y1) // 2
        fill = frame[cy, cx]
        # palette of the 6x6 patch around center
        patch = frame[max(0, cy - 3):cy + 3, max(0, cx - 3):cx + 3].reshape(-1, 3)
        uniq, cnt = np.unique(patch, axis=0, return_counts=True)
        top = uniq[np.argsort(-cnt)][:3]
        print(f"box x{x0}-{x1} y{y0}-{y1} n={n} center={tuple(fill)} patch_top={ [tuple(c) for c in top] }")

    atlas = np.array(Image.open(ATLAS).convert("RGBA")).astype(int)
    print("atlas shape", atlas.shape)
    cols, counts = np.unique(atlas.reshape(-1, 4), axis=0, return_counts=True)
    order = np.argsort(-counts)
    for i in order[:6]:
        print("atlas color", tuple(cols[i]), int(counts[i]))
    # where is non-grey content? bounding box of pixels != dominant color
    dom = cols[order[0]]
    diff = (np.abs(atlas - dom).sum(axis=2) > 12)
    ys, xs = np.nonzero(diff)
    if len(xs):
        print("non-dominant bbox x", xs.min(), xs.max(), "y", ys.min(), ys.max(), "count", len(xs))


if __name__ == "__main__":
    main()