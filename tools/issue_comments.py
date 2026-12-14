#!/usr/bin/env python3
# Issue proof comments for ma39ks/game issues #1 and #2 + proof assets on v1.1.5.
# Usage: python3 issue_comments.py [post]   (no arg = dry run, print bodies)
import json, os, re, sys, urllib.request, mimetypes, uuid

REPO = "ma39ks/game"
SCR = os.path.expanduser("~/.hermes/cache/scratch/issues")
tok = None
for line in open(os.path.expanduser("~/.git-credentials")):
    m = re.search(r"https://[^:/@]+:([^@]+)@", line)
    if m:
        tok = m.group(1)
        break
assert tok, "no token in ~/.git-credentials"

def req(url, data=None, ctype="application/json", method=None):
    r = urllib.request.Request(url, data=data, method=method)
    r.add_header("Authorization", "Bearer " + tok)
    r.add_header("Accept", "application/vnd.github+json")
    if data is not None:
        r.add_header("Content-Type", ctype)
    return urllib.request.urlopen(r, timeout=60)

C1 = """Fixed in **v1.1.5** (auto-update, or the release zip).

**What happened.** The map mesh *was* drawn, but on Windows (D3D11) its color came out as one flat grey rectangle — the Linux path drew the same mesh colored. The map view draws with the sun disabled; a light-less Legacy/Diffuse draw on the D3D11 path doesn't get the full-bright fallback the OpenGL path (and the original Unity 4.3 on Windows) gives it — flat grey instead of the map.

**What was done.** The map now draws through the project's own unlit shader (texture x vertex color, the same family the build-design overlays use), and the map mesh got white vertex colors so both render paths agree.

**Proof, Windows build, new colony -> world map -> 2D view:**

before (grey square):
![before]({URL}proof1_win_before_grey.png)

after (colored map):
![after]({URL}proof1_win_after_grey_fixed.png)

If your build shows the colored map like the second picture, please close the issue as completed. Thank you!"""

C2 = """Fixed in **v1.1.5** (auto-update, or the release zip).

**What happened.** The notification window drew two scroll views: the slim bar on the left (the live one) and a second view around the text content. In Unity 4.3 the content view's scrollbar skin hid its bar; in Unity 6 a bar is drawn even with no background texture, so a second, dead bar appeared at the right edge of the text block. The notification lines themselves were never duplicated — only the bars.

**What was done.** The text area is now clipped without its own scroll view (the mouse wheel still scrolls the same list), leaving the slim left bar as the single one.

**Proof, Windows build:**

before (your screenshot, two bars — left edge and right edge of the text):
![before]({URL}proof2_before_doublebar.png)

after (our Windows frame, one bar):
![after]({URL}proof2_win_singlebar.png)

If your build shows a single bar like the second picture, please close the issue as completed. Thank you!"""

ASSETS = ["proof1_win_before_grey.png", "proof1_win_after_grey_fixed.png", "proof2_before_doublebar.png", "proof2_win_singlebar.png"]

mode = sys.argv[1] if len(sys.argv) > 1 else "dry"

# resolve release v1.1.5 upload url
rel = json.load(req(f"https://api.github.com/repos/{REPO}/releases/tags/v1.1.5"))
up_url = rel["upload_url"].split("{")[0] + "?name=%s"

for a in ASSETS:
    path = {"proof1_win_before_grey.png": SCR + "/proof1_win_before_grey.png",
            "proof1_win_after_grey_fixed.png": SCR + "/proof1_win_after_fixed.png",
            "proof2_before_doublebar.png": SCR + "/issue2.png",
            "proof2_win_singlebar.png": SCR + "/proof2_win_singlebar.png"}[a]
    data = open(path, "rb").read()
    if mode == "post":
        r = req(up_url % a, data=data, ctype="application/octet-stream")
        print("uploaded", a, r.status)
    else:
        print("would upload", a, os.path.getsize(path))

body1 = C1.replace("{URL}", f"https://github.com/{REPO}/releases/download/v1.1.5/")
body2 = C2.replace("{URL}", f"https://github.com/{REPO}/releases/download/v1.1.5/")
for n, body in ((1, body1), (2, body2)):
    print("=" * 20, "issue", n)
    print(body[:300], "...")
    if mode == "post":
        r = req(f"https://api.github.com/repos/{REPO}/issues/{n}/comments",
                data=json.dumps({"body": body}).encode())
        print("comment", n, r.status)