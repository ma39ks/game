#!/usr/bin/env python3
"""Publish the game's GitHub release (ma39ks/game) so players auto-update to it.

Flow the maintainer follows:
  1. bump app/VERSION, commit, push main;
  2. rebuild both players (CraftBuild.BuildAll) and update TimberAndStone-win.zip;
  3. run this script: it zips Build/ -> TimberAndStone-linux.zip and
     Build.Windows/ -> TimberAndStone-win.zip (build contents, junk excluded),
     tags main with v<VERSION> (if the tag is missing), creates the release
     (or reuses one with the same tag) and uploads both zips.

Token: $GH_TOKEN, else the github.com entry in ~/.git-credentials.
The game compares its version.txt stamp against the release tag (see
Assets/Scripts/Compat/UpdateManager.cs); the tag must be "v" + VERSION.
"""
import json
import os
import re
import subprocess
import sys
import urllib.error
import urllib.request

APP = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
V = open(os.path.join(APP, "VERSION")).read().strip()
TAG = "v" + V
API = "https://api.github.com/repos/ma39ks/game"
ZIP_EXCLUDES = ["mono_crash*", "update/*", ".ts_update_*", "selftest*", "fulltest*",
                "*.diag.txt", "*.diag.atlas.png"]


def token():
    if os.environ.get("GH_TOKEN"):
        return os.environ["GH_TOKEN"]
    cred = os.path.expanduser("~/.git-credentials")
    if os.path.exists(cred):
        for line in open(cred):
            m = re.match(r"https://[^:]*:([^@]+)@github\.com", line.strip())
            if m:
                return m.group(1)
    sys.exit("no GitHub token: set GH_TOKEN")


TOK = token()


def api(method, path, data=None):
    headers = {"Authorization": "Bearer" + " " + TOK, "Accept": "application/vnd.github+json",
               "User-Agent": "publish-release"}
    body = None
    if data is not None:
        body = json.dumps(data).encode()
        headers["Content-Type"] = "application/json"
    req = urllib.request.Request(API + path, method=method, headers=headers, data=body)
    with urllib.request.urlopen(req) as r:
        raw = r.read()
    return json.loads(raw) if raw else None


def zipdir(src, name):
    out = os.path.join(APP, name)
    if os.path.exists(out):
        os.remove(out)
    subprocess.run(["zip", "-rq", out, "."] + ["-x"] + ZIP_EXCLUDES,
                   cwd=os.path.join(APP, src), check=True)
    print("%s: %.1f MB" % (name, os.path.getsize(out) / 1048576))


zipdir("Build", "TimberAndStone-linux.zip")
zipdir("Build.Windows", "TimberAndStone-win.zip")

try:
    api("GET", "/git/ref/tags/" + TAG)
    print("tag", TAG, "exists")
except urllib.error.HTTPError as e:
    if e.code != 404:
        raise
    sha = api("GET", "/git/ref/heads/main")["object"]["sha"]
    api("POST", "/git/refs", {"ref": "refs/tags/" + TAG, "sha": sha})
    print("tagged", TAG, "at", sha[:10])

try:
    rel = api("GET", "/releases/tags/" + TAG)
    print("release", rel["id"], "exists; replacing assets")
except urllib.error.HTTPError as e:
    if e.code != 404:
        raise
    rel = api("POST", "/releases", {
        "tag_name": TAG,
        "name": "Timber and Stone " + V,
        "body": "Build " + V + ". The game checks this release for updates on startup."})
for a in rel["assets"]:
    api("DELETE", "/releases/assets/%d" % a["id"])

for name in ("TimberAndStone-linux.zip", "TimberAndStone-win.zip"):
    with open(os.path.join(APP, name), "rb") as f:
        blob = f.read()
    req = urllib.request.Request(
        rel["upload_url"].split("{")[0] + "?name=" + name, method="POST",
        data=blob,
        headers={"Authorization": "Bearer" + " " + TOK, "Content-Type": "application/zip",
                 "User-Agent": "publish-release"})
    with urllib.request.urlopen(req) as r:
        print("uploaded", json.loads(r.read())["name"])
print("done:", API + "/releases/tags/" + TAG)