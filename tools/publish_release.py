#!/usr/bin/env python3
"""Publish the game's GitHub release (ma39ks/game) so players auto-update to it.

Flow the maintainer follows:
  1. bump app/VERSION, commit, push main;
  2. rebuild both players (CraftBuild.BuildAll);
  3. run this script: it zips Build/ -> TimberAndStone-linux.zip and
     Build.Windows/ -> TimberAndStone-win.zip (build contents, junk excluded),
     tags main with v<VERSION> (if the tag is missing), creates the release
     (or reuses one with the same tag), uploads both zips, a per-file sha256
     manifest (manifest-<plat>.json) and -- when the previous release's
     manifest is known -- a delta zip holding only the changed files
     (TimberAndStone-<plat>.delta.<baseTag>.zip), so a player sitting on the
     previous version downloads the diff instead of the whole build.

Delta rules (the game mirrors them, see Assets/Scripts/Compat/UpdateManager.cs):
  * base = the most recent previous release; its manifest-<plat>.json asset is
    the comparison basis (bootstrapped from tools/manifest-base-<plat>.json
    when the previous release predates manifests);
  * changed = files whose sha256 differs or that are new; deleted = files the
    new build no longer has; saves/, update/ and junk never enter a manifest;
  * the delta zip holds the changed files plus delta.json
    {baseTag, targetTag, deleted[]}; the game copies the running folder into
    the staging area, overlays the delta and removes the deleted files.

--manifests-only: write tools/manifest-base-<plat>.json ({"tag", "files"})
from the current Build/ and Build.Windows/ without touching GitHub. Used to
bootstrap the first delta release.

Token: $GH_TOKEN, else the github.com entry in ~/.git-credentials.
The game compares its version.txt stamp against the release tag; the tag
must be "v" + VERSION.
"""
import hashlib
import json
import os
import re
import subprocess
import sys
import urllib.error
import urllib.request
import zipfile

APP = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
V = open(os.path.join(APP, "VERSION")).read().strip()
TAG = "v" + V
API = "https://api.github.com/repos/ma39ks/game"
ZIP_EXCLUDES = ["mono_crash*", "update/*", ".ts_update_*", "selftest*", "fulltest*",
                "*.diag.txt", "*.diag.atlas.png"]
# Never part of a manifest (and never in a delta): runtime junk and the two
# folders that live and change on the player's machine.
JUNK_DIRS = {"update", "saves"}
JUNK_FILES = re.compile(r"^(mono_crash.*|\.ts_update_.*|selftest.*|fulltest.*|Game\.so)$")
JUNK_SUBSTR = (".diag.txt", ".diag.atlas.png")


def token():
    if os.environ.get("GH_TOKEN"):
        return os.environ["GH_TOKEN"]
    cred = os.path.expanduser("~/.git-credentials")
    if os.path.exists(cred):
        for line in open(cred):
            m = re.match(r"https://[^:/@\n]+:([^@\n]+)@github\.com", line.strip())
            if m:
                return m.group(1)
    sys.exit("no GitHub token: set GH_TOKEN")


TOK = token()


def api(method, path, data=None):
    headers = {"Authorization": "Bearer " + TOK, "Accept": "application/vnd.github+json",
               "User-Agent": "publish-release"}
    body = None
    if data is not None:
        body = json.dumps(data).encode()
        headers["Content-Type"] = "application/json"
    req = urllib.request.Request(API + path, method=method, headers=headers, data=body)
    with urllib.request.urlopen(req) as r:
        raw = r.read()
    return json.loads(raw) if raw else None


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def manifest(build_dir):
    """{relpath: {sha256, size}} for every shipped file."""
    out = {}
    for root, dirs, files in os.walk(build_dir):
        if os.path.abspath(root) == os.path.abspath(build_dir):
            dirs[:] = [d for d in dirs if d not in JUNK_DIRS]
        for f in files:
            rel = os.path.relpath(os.path.join(root, f), build_dir).replace(os.sep, "/")
            base = os.path.basename(rel)
            if JUNK_FILES.match(base) or any(s in rel for s in JUNK_SUBSTR):
                continue
            p = os.path.join(root, f)
            out[rel] = {"sha256": sha256(p), "size": os.path.getsize(p)}
    return out


def zipdir(src, name):
    out = os.path.join(APP, name)
    if os.path.exists(out):
        os.remove(out)
    subprocess.run(["zip", "-rq", out, "."] + ["-x"] + ZIP_EXCLUDES,
                   cwd=os.path.join(APP, src), check=True)
    print("%s: %.1f MB" % (name, os.path.getsize(out) / 1048576))


def delta_zip(build_dir, plat, new, base, base_tag):
    """Delta zip (changed files + delta.json) or None when nothing differs.

    Name trick: "...-<plat>.zip.delta.<base>.zip" sorts AFTER the full zip
    ("...-<plat>.zip") in GitHub's alphabetical asset order, so an old client
    (pre-delta updater, takes the first platform zip) still picks the full
    build; the new client matches the ".delta.<base>.zip" suffix instead."""
    changed = [p for p in new if p not in base or base[p]["sha256"] != new[p]["sha256"]]
    deleted = [p for p in base if p not in new]
    if not changed and not deleted:
        return None
    name = "TimberAndStone-%s.zip.delta.%s.zip" % (plat, base_tag)
    out = os.path.join(APP, name)
    if os.path.exists(out):
        os.remove(out)
    with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as zf:
        for p in changed:
            zf.write(os.path.join(build_dir, p), p)
        zf.writestr("delta.json", json.dumps(
            {"baseTag": base_tag, "targetTag": TAG, "deleted": deleted}))
    print("%s: %.1f MB (%d changed, %d deleted)"
          % (name, os.path.getsize(out) / 1048576, len(changed), len(deleted)))
    return name


def upload(rel, name, path, ctype):
    with open(path, "rb") as f:
        blob = f.read()
    req = urllib.request.Request(
        rel["upload_url"].split("{")[0] + "?name=" + name, method="POST",
        data=blob,
        headers={"Authorization": "Bearer " + TOK, "Content-Type": ctype,
                 "User-Agent": "publish-release"})
    with urllib.request.urlopen(req) as r:
        print("uploaded", json.loads(r.read())["name"])


def base_manifest(plat):
    """(base_tag, {files}) from the previous release's manifest asset, else
    the local bootstrap file, else (None, None)."""
    try:
        rels = api("GET", "/releases?per_page=10")
    except urllib.error.URLError:
        rels = []
    for r in rels:
        if r["tag_name"] == TAG:
            continue
        for a in r["assets"]:
            if a["name"] == "manifest-%s.json" % plat:
                req = urllib.request.Request(a["browser_download_url"],
                                             headers={"User-Agent": "publish-release"})
                with urllib.request.urlopen(req) as resp:
                    m = json.loads(resp.read())
                print("base manifest: release %s" % r["tag_name"])
                return r["tag_name"], m["files"]
        break  # only the newest previous release can be the delta base
    local = os.path.join(APP, "tools", "manifest-base-%s.json" % plat)
    if os.path.exists(local):
        m = json.load(open(local))
        print("base manifest: local bootstrap %s" % m["tag"])
        return m["tag"], m["files"]
    return None, None


def manifests_only():
    for src, plat in (("Build", "linux"), ("Build.Windows", "win")):
        d = os.path.join(APP, src)
        m = {"tag": TAG, "files": manifest(d)}
        out = os.path.join(APP, "tools", "manifest-base-%s.json" % plat)
        with open(out, "w") as f:
            json.dump(m, f)
        print("%s: %d files -> %s" % (plat, len(m["files"]), out))


def publish():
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

    for src, plat, zname in (("Build", "linux", "TimberAndStone-linux.zip"),
                             ("Build.Windows", "win", "TimberAndStone-win.zip")):
        upload(rel, zname, os.path.join(APP, zname), "application/zip")
        new = manifest(os.path.join(APP, src))
        mname = "manifest-%s.json" % plat
        mpath = os.path.join(APP, "tools", mname)
        with open(mpath, "w") as f:
            json.dump({"tag": TAG, "files": new}, f)
        upload(rel, mname, mpath, "application/json")
        base_tag, base = base_manifest(plat)
        if base is None:
            print("%s: no base manifest known, full zip only" % plat)
            continue
        dname = delta_zip(os.path.join(APP, src), plat, new, base, base_tag)
        if dname:
            upload(rel, dname, os.path.join(APP, dname), "application/zip")
    print("done:", API + "/releases/tags/" + TAG)


if __name__ == "__main__":
    if "--manifests-only" in sys.argv:
        manifests_only()
    else:
        publish()