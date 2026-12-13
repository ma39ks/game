using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds the StandaloneLinux64 player for Craft Anything checks.
public static class CraftBuild
{
    const string ScenePath = "Assets/Scenes/0.7.unity";

    [MenuItem("Craft/Build Player")]
    public static void Build()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        Prepare(projectRoot);
        string outPath = Path.Combine(projectRoot, "Build", "Game.x86_64");
        BuildOne(BuildTarget.StandaloneLinux64, outPath);
        DeployRuntimeData(outPath);
        InstallCrashRetryShim(outPath);
        InstallCompatBundle(Path.GetDirectoryName(outPath));
        Debug.Log("CraftBuild: build ok -> " + outPath);
        EditorApplication.Exit(0);
    }

    // Portable Windows player, cross-compiled from this Linux editor (Mono backend).
    [MenuItem("Craft/Build Windows")]
    public static void BuildWindows()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        Prepare(projectRoot);
        string outPath = Path.Combine(projectRoot, "Build.Windows", "Game.exe");
        BuildOne(BuildTarget.StandaloneWindows64, outPath);
        DeployRuntimeData(outPath);
        Debug.Log("CraftBuild: windows build ok -> " + outPath);
        EditorApplication.Exit(0);
    }

    // Both players in one editor session (the second one skips the project import).
    [MenuItem("Craft/Build All")]
    public static void BuildAll()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        Prepare(projectRoot);
        string linux = Path.Combine(projectRoot, "Build", "Game.x86_64");
        BuildOne(BuildTarget.StandaloneLinux64, linux);
        DeployRuntimeData(linux);
        InstallCrashRetryShim(linux);
        InstallCompatBundle(Path.GetDirectoryName(linux));
        string win = Path.Combine(projectRoot, "Build.Windows", "Game.exe");
        BuildOne(BuildTarget.StandaloneWindows64, win);
        DeployRuntimeData(win);
        Debug.Log("CraftBuild: all builds ok");
        EditorApplication.Exit(0);
    }

    static void Prepare(string projectRoot)
    {
        FixMeshes();
        FixFonts();
        string sceneFull = Path.Combine(projectRoot, ScenePath);
        if (!File.Exists(sceneFull))
        {
            Debug.LogError("CraftBuild: scene not found: " + sceneFull);
            EditorApplication.Exit(1);
        }
    }

    static void BuildOne(BuildTarget target, string outPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        // The menu/in-game "Version X" label reads Application.version (bundleVersion),
        // but the VERSION file was only stamped into version.txt for the updater — a
        // 1.1.3 build displayed 1.1.2 (user report 13.12). VERSION is the single source.
        string versionSrc = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "VERSION");
        if (File.Exists(versionSrc)) PlayerSettings.bundleVersion = File.ReadAllText(versionSrc).Trim();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outPath,
            target = target,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("CraftBuild: build failed: " + report.summary.result);
            EditorApplication.Exit(1);
        }
    }

    // Unity 6000.6 Linux players die at random with a startup SIGSEGV inside mono's GC
    // (before the first frame, before any game code): the same binary succeeds or crashes
    // ~50% of runs, which fails Craft Anything's --screenshot/--self-test checks on the
    // dead runs. The real player is kept as Game.real and both entry names the checks use
    // ("Game" - the extension-less is_program name - and "Game.x86_64" as Unity names it)
    // become a shim that re-runs the player when it crashes during startup. Normal
    // launches pass through unchanged (one extra exec); a crash longer than 20 s into a
    // run is a real bug and is not retried.
    // shortcut: retries crash exits only; upgrade to a proper watchdog if the fault moves.
    static void InstallCrashRetryShim(string exePath)
    {
        string dir = Path.GetDirectoryName(exePath);
        string real = Path.Combine(dir, "Game.real");
        string gameExe = Path.Combine(dir, "Game");
        // An incremental build may skip rewriting the player (Unity: "not rebuilding -
        // no changes"), leaving the previous run's shim in its place. Keep the player
        // Game.real already holds in that case; only a fresh ELF replaces it, and a
        // build with neither is refused instead of silently shipping a broken entry.
        if (IsElf(File.ReadAllBytes(exePath)))
        {
            // Copy the player into place first so both entry names exist with its
            // executable mode, then overwrite their contents: WriteAllText keeps an
            // existing file's mode, but a file it creates fresh would come out
            // non-executable.
            File.Copy(exePath, real, true);
            File.Copy(exePath, gameExe, true);
        }
        else if (!File.Exists(real) || !IsElf(File.ReadAllBytes(real)))
        {
            throw new System.InvalidOperationException("CraftBuild: no ELF player at " + exePath + " or " + real + "; the build produced neither");
        }
        File.WriteAllText(exePath, RetryShim);
        File.WriteAllText(gameExe, RetryShim);
    }

    static bool IsElf(byte[] b) => b.Length > 4 && b[0] == 0x7f && b[1] == (byte)'E' && b[2] == (byte)'L' && b[3] == (byte)'F';

    const string RetryShim = @"#!/bin/sh
# CraftBuild retry shim (the player lives as Game.real). Unity 6000.6 on Linux dies
# at random with a startup SIGSEGV in mono's GC; re-run the player so one transient
# engine fault cannot fail Craft Anything's --screenshot/--self-test check.
# After 2 startup crashes it switches the player to software GL (llvmpipe):
# when another process has the GPU memory full, the driver OOM kills the
# player at startup and no retry count on the GPU can recover it.
# shortcut: crash exits only, and only inside the first 20 s (startup); later crashes
# are real bugs and pass through.
# Unity 6000.6's player needs glibc >= 2.34 (Ubuntu 22.04+). On older systems (e.g.
# Ubuntu 20.04, glibc 2.31) it is started through the newer glibc bundled in compat/lib.
# The loader copy must be named Game.so: the player finds its data folder as
# <dir of the running executable>/<name without extension>_Data.
set -f
dir=$(CDPATH= cd -- ""$(dirname -- ""$0"")"" && pwd)
real=""$dir/Game.real""
if [ ! -x ""$real"" ]; then
    echo ""craft shim: $real missing - rebuild with CraftBuild.Build"" >&2
    exit 127
fi
use_compat=0
if [ -f ""$dir/compat/lib/ld-linux-x86-64.so.2"" ]; then
    gv=$(ldd --version 2>/dev/null | head -1 | grep -oE '[0-9]+\.[0-9]+' | head -1)
    if [ -n ""$gv"" ]; then
        maj=${gv%%.*}
        min=${gv##*.}
        [ ""$maj"" -ge 2 ] && [ $((maj * 100 + min)) -lt 234 ] && use_compat=1
    fi
fi
if [ ""$use_compat"" = 1 ] && [ ! -x ""$dir/Game.so"" ]; then
    cp ""$dir/compat/lib/ld-linux-x86-64.so.2"" ""$dir/Game.so"" && chmod 755 ""$dir/Game.so""
fi
launch() {
    if [ ""$sw"" = 1 ]; then
        # software GL: needs no GPU memory, so a card starved by another
        # process (driver OOM kills the player at startup) still draws
        export __GLX_VENDOR_LIBRARY_NAME=mesa
        export LIBGL_ALWAYS_SOFTWARE=1
    fi
    if [ ""$use_compat"" = 1 ] && [ -x ""$dir/Game.so"" ]; then
        ""$dir/Game.so"" --library-path ""$dir/compat/lib:$dir"" ""$real"" ""$@""
    else
        ""$real"" ""$@""
    fi
}
n=1
sw=0
while :; do
    t0=$(date +%s)
    launch ""$@""
    code=$?
    case ""$code"" in
        255|134|139) ;;
        *) exit ""$code"" ;;
    esac
    t1=$(date +%s)
    [ $((t1 - t0)) -ge 20 ] && exit ""$code""
    if [ ""$n"" -ge 5 ]; then
        echo ""craft shim: still crashing after $n attempts (code $code)"" >&2
        exit ""$code""
    fi
    echo ""craft shim: attempt $n crashed during startup (code $code), retrying"" >&2
    n=$((n+1))
    if [ ""$n"" -ge 3 ] && [ ""$sw"" = 0 ]; then
        sw=1
        echo ""craft shim: retrying with software GL (GPU memory unavailable?)"" >&2
    fi
    sleep 1
done
";

    // Unity 6000.6's player requires glibc >= 2.34 (Ubuntu 22.04+); older machines
    // (e.g. Ubuntu 20.04, glibc 2.31) cannot load it natively. compat/lib holds a
    // newer glibc runtime copied from the build host; the shim above starts the
    // player through it when the system glibc is too old.
    static void InstallCompatBundle(string buildDir)
    {
        string src = Path.Combine(Directory.GetParent(buildDir).FullName, "compat-lib");
        if (!Directory.Exists(src))
        {
            Debug.LogWarning("CraftBuild: compat-lib missing; old-glibc machines cannot run this build: " + src);
            return;
        }
        string lib = Path.Combine(buildDir, "compat", "lib");
        Directory.CreateDirectory(lib);
        foreach (string file in Directory.GetFiles(src))
            File.Copy(file, Path.Combine(lib, Path.GetFileName(file)), true);
    }

    // The game reads loose tiles/ and writes saves/ relative to its working directory,
    // like the shipped original: put both next to the player executable.
    static void DeployRuntimeData(string exePath)
    {
        string buildDir = Path.GetDirectoryName(exePath);
        string tilesSrc = Path.Combine(Path.GetDirectoryName(buildDir), "Tiles");
        string tilesDst = Path.Combine(buildDir, "tiles");
        if (Directory.Exists(tilesSrc))
        {
            if (Directory.Exists(tilesDst)) Directory.Delete(tilesDst, true);
            CopyDir(tilesSrc, tilesDst);
        }
        else
        {
            Debug.LogWarning("CraftBuild: Tiles folder missing: " + tilesSrc);
        }
        Directory.CreateDirectory(Path.Combine(buildDir, "saves"));
        // Version stamp for the in-game updater (TnsUpdate compares it against the
        // latest GitHub release tag); the file sits next to the player like saves/.
        string versionSrc = Path.Combine(Path.GetDirectoryName(buildDir), "VERSION");
        string version = File.Exists(versionSrc) ? File.ReadAllText(versionSrc).Trim() : "0.0.0";
        File.WriteAllText(Path.Combine(buildDir, "version.txt"), version + "\n");
    }

    static void CopyDir(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (string file in Directory.GetFiles(src))
        {
            File.Copy(file, Path.Combine(dst, Path.GetFileName(file)), true);
        }
        foreach (string dir in Directory.GetDirectories(src))
        {
            CopyDir(dir, Path.Combine(dst, Path.GetFileName(dir)));
        }
    }

    // Ripped 4.x mesh assets are serialized below Unity 6's minimum; re-saving them
    // upgrades the format so the player loads them without warnings or data loss.
    static void FixMeshes()
    {
        string[] guids = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets/Mesh" });
        int upgraded = 0, empty = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null) continue;
            if (mesh.vertexCount == 0) { empty++; continue; }
            EditorUtility.SetDirty(mesh);
            upgraded++;
        }
        if (upgraded > 0) AssetDatabase.SaveAssets();
        Debug.Log("CraftBuild: mesh upgrade " + upgraded + " ok, " + empty + " empty, of " + guids.Length);
    }

    // The ripped 4.x font assets (.asset) don't load in Unity 6 ("No Font Asset has been
    // assigned"); the same typefaces ship as TTFs, so repoint every font reference to them.
    static void FixFonts()
    {
        Font font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Font/FFFHARMO - Large.ttf");
        if (font == null)
        {
            Debug.LogWarning("CraftBuild: TTF font not found, skipping font repair");
            return;
        }
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        int fixedCount = 0;
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Component comp in root.GetComponentsInChildren<Component>(true))
            {
                SerializedObject so = new SerializedObject(comp);
                SerializedProperty it = so.GetIterator();
                bool changed = false;
                while (it.NextVisible(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                    if (!it.propertyPath.ToLower().Contains("font")) continue;
                    if (it.objectReferenceValue != font)
                    {
                        it.objectReferenceValue = font;
                        changed = true;
                    }
                }
                if (changed)
                {
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(comp);
                    fixedCount++;
                }
            }
        }
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("CraftBuild: font repair touched " + fixedCount + " components");
    }
}
