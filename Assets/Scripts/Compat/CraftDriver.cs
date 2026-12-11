using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

// Command-line modes for automated checks (used by Craft Anything after each build):
//   --screenshot <file.png>  draw ~120 frames, save the window's picture, exit
//   --self-test <file.json>  start a game the way a player would, drive it with the
//                            game's own APIs, measure the core loop, write results, exit
//   --full-test <file.json>  poke tour of every major subsystem (managers, world gen,
//                            voxels, units, damage, select, camera, time, zones,
//                            crafting, save/load, main-menu load game, HUD); same
//                            report schema, exit
// Started without these options the program opens as usual.
public static class CraftRuntime
{
    static int _startTick;
    public static int WallSeconds() { return (Environment.TickCount - _startTick) / 1000; }

    // BeforeSceneLoad: the game caches Path.GetFullPath("tiles") in a static field
    // at scene load, so the working directory must be fixed before that happens.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        _startTick = Environment.TickCount;
        string[] args = Environment.GetCommandLineArgs();
        string shot = null;
        string selfTest = null;
        string fullTest = null;
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--screenshot") shot = args[i + 1];
            else if (args[i] == "--self-test") selfTest = args[i + 1];
            else if (args[i] == "--full-test") fullTest = args[i + 1];
        }
        if (shot == null && selfTest == null && fullTest == null) return;

        // resolve relative output paths against the launcher's folder, before the
        // working-directory fix below would move it
        if (shot != null) shot = Path.GetFullPath(shot);
        if (selfTest != null) selfTest = Path.GetFullPath(selfTest);
        if (fullTest != null) fullTest = Path.GetFullPath(fullTest);

        // Keep drawing while the window is not focused, so the picture always comes.
        Application.runInBackground = true;

        // The game reads loose tiles/ and writes saves/ next to the working directory;
        // a checker may start us from anywhere (or leave an empty tiles/ behind), so
        // run check modes from the folder holding the deployed data, like a player's
        // launcher does.
        string exeDir = Directory.GetParent(Application.dataPath).FullName;
        if (Directory.Exists(Path.Combine(exeDir, "tiles"))) Directory.SetCurrentDirectory(exeDir);

        GameObject go = new GameObject("CraftRuntime");
        UnityEngine.Object.DontDestroyOnLoad(go);
        CraftDriver driver = go.AddComponent<CraftDriver>();
        // debug runs only (we returned above when no mode was given): keep the window
        // off the workspace the user is working on
        driver.OpenOnWorkspace4();
        if (shot != null) driver.Shoot(shot);
        if (selfTest != null) driver.SelfTest(selfTest);
        if (fullTest != null) driver.FullTest(fullTest);
    }
}

public class CraftDriver : MonoBehaviour
{
    // debug-only knob (env TNS_NOFOG=1): scene fog off, to tell fog wash-out apart
    // from broken terrain materials in captured frames. Normal launches unaffected.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void NoFogIfAsked()
    {
        if (Environment.GetEnvironmentVariable("TNS_NOFOG") == "1") RenderSettings.fog = false;
    }

    // debug-only knob (env TNS_FONTSCALE=<int>): forces GUIStyle.fontSize on every
    // GUI style, to find the size at which the original pixel font fits its boxes
    // under Unity 6 (legacy bitmap fonts render larger here than under the engine
    // the original was built with). Normal launches unaffected.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void FontScaleIfAsked()
    {
        string v = Environment.GetEnvironmentVariable("TNS_FONTSCALE");
        int k;
        if (v == null || !int.TryParse(v, out k) || k <= 0) return;
        GUIManager gm = AManager<GUIManager>.getInstance();
        if (gm == null) return;
        foreach (System.Reflection.FieldInfo f in gm.GetType().GetFields())
        {
            GUIStyle s = f.GetValue(gm) as GUIStyle;
            if (s != null) s.fontSize = k;
            GUISkin sk = f.GetValue(gm) as GUISkin;
            if (sk != null)
            {
                foreach (GUIStyle ss in sk.customStyles)
                    if (ss != null) ss.fontSize = k;
            }
        }
    }

    [Serializable]
    public class Step
    {
        public string step;
        public bool passed;
        public string detail;
    }

    [Serializable]
    public class Report
    {
        public int version = 1;
        public Step[] steps;
    }

    public void Shoot(string path)
    {
        StartCoroutine(ShootCo(path));
    }

    // Debug runs open on workspace 4 (index 3) instead of the user's active one,
    // so automated checks don't cover their work. Normal launches are untouched.
    // shortcut: relies on xdotool being on PATH (it is on the user's machine);
    // replace with Xlib P/Invoke if a target machine lacks it.
    public void OpenOnWorkspace4()
    {
        StartCoroutine(MoveToWorkspace4());
    }

    IEnumerator MoveToWorkspace4()
    {
        // the player's X window is mapped a moment after launch; realtime wait
        // because the self-test pauses the game (timeScale 0) while it runs
        for (int i = 0; i < 25; i++)
        {
            string window = FindPlayerWindow();
            if (window == null)
            {
                yield return new WaitForSecondsRealtime(0.2f);
                continue;
            }
            RunXdotool("set_desktop_for_window " + window + " 3");
            Debug.Log("CraftRuntime: debug window moved to workspace 4");
            yield break;
        }
        Debug.Log("CraftRuntime: window not found after 5 s, staying on the current workspace");
    }

    static string FindPlayerWindow()
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo("xdotool",
                "search --onlyvisible --name \"" + Application.productName + "\"")
            { UseShellExecute = false, RedirectStandardOutput = true };
            using (Process p = Process.Start(psi))
            {
                string first = p.StandardOutput.ReadLine();
                p.WaitForExit(2000);
                return string.IsNullOrWhiteSpace(first) ? null : first.Trim();
            }
        }
        catch (Exception)
        {
            return null;
        }
    }

    static void RunXdotool(string args)
    {
        try
        {
            Process.Start(new ProcessStartInfo("xdotool", args) { UseShellExecute = false });
        }
        catch (Exception e)
        {
            Debug.Log("CraftRuntime: window move failed: " + e.Message);
        }
    }

    IEnumerator ShootCo(string path)
    {
        for (int i = 0; i < 120; i++) yield return null;
        try
        {
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Destroy(tex);
            Debug.Log("CraftRuntime: screenshot saved to " + path);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        Application.Quit();
    }

    public void SelfTest(string path)
    {
        StartCoroutine(Watchdog(path, new List<Step>
        {
            new Step { step = "move", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "act", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "mechanics", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "hud", passed = false, detail = "self-test timed out (coroutine died)" }
        }));
        StartCoroutine(SelfTestCo(path));
    }

    // Safety net: if the self-test coroutine dies without writing, report failure anyway.
    // The checker gives the game 90 s, so the net must fire inside that window.
    IEnumerator Watchdog(string path, List<Step> timeoutSteps, float timeout = 80f)
    {
        float t = 0f;
        while (t < timeout)
        {
            yield return null;
            t += Time.unscaledDeltaTime;
            if (File.Exists(path)) yield break;
        }
        Write(path, timeoutSteps);
        Application.Quit();
    }

    IEnumerator SelfTestCo(string path)
    {
        List<Step> steps = new List<Step>();
        yield return RunGuarded(path, steps, RunSelfTest(path, steps), new string[] { "move", "act", "mechanics", "hud" });
    }

    // Drives a test coroutine manually so a crash inside it is reported as a
    // failed step instead of killing the run without a report.
    IEnumerator RunGuarded(string path, List<Step> steps, IEnumerator inner, string[] crashStepNames)
    {
        bool finished = false;
        Exception err = null;
        while (!finished)
        {
            try { finished = !inner.MoveNext(); }
            catch (Exception e) { err = e; break; }
            if (!finished) yield return inner.Current;
        }
        if (err != null)
        {
            steps.Clear();
            foreach (string n in crashStepNames)
            {
                steps.Add(new Step { step = n, passed = false, detail = "crash: " + err.GetType().Name + ": " + err.Message + " | " + err.StackTrace });
            }
            Write(path, steps);
            Application.Quit();
        }
    }

    // Full test: a poke tour of every major subsystem (managers, world gen,
    // voxel editing, units, damage, selection, camera, time, zones, crafting,
    // save/load, HUD). Each step drives the game through its own APIs and
    // measures the result from the game's state. Report uses the same schema
    // as the self-test.
    public void FullTest(string path)
    {
        StartCoroutine(Watchdog(path, new List<Step>
        {
            new Step { step = "full-test", passed = false, detail = "full test timed out (coroutine died)" }
        }, 280f));
        StartCoroutine(FullTestCo(path));
    }

    IEnumerator FullTestCo(string path)
    {
        List<Step> steps = new List<Step>();
        yield return RunGuarded(path, steps, RunFullTest(path, steps), new string[] { "full-test" });
    }

    IEnumerator RunFullTest(string path, List<Step> steps)
    {
        // --- boot: wait for the game's own managers, like a player at the main menu
        GUIManager gui = null;
        WorldManager world = null;
        float waited = 0f;
        while (waited < 60f)
        {
            gui = AManager<GUIManager>.getInstance();
            world = AManager<WorldManager>.getInstance();
            if (gui != null && world != null) break;
            yield return null;
            waited += Time.unscaledDeltaTime;
        }
        if (gui == null || world == null)
        {
            steps.Add(new Step { step = "boot", passed = false, detail = "game did not boot: managers missing after 60 s" });
            Write(path, steps);
            yield break;
        }
        for (int i = 0; i < 30; i++) yield return null;
        steps.Add(new Step { step = "boot", passed = true, detail = "GUIManager + WorldManager alive, scene started" });

        // --- start a new game through the same calls the "Start Game" button makes
        string startDetail = "not started";
        ControlPlayer cp = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        try
        {
            world.settlementName = "fulltest";
            world.mapSize = "Small";
            world.CreateNewGame("fulltest", new Timber_and_Stone.Vector3i(8, 48, 8));
            world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
            gui.inStartMenu = false;
            gui.inGame = true;
            MapManager map = AManager<MapManager>.getInstance();
            if (map != null) map.Free();
            startDetail = "new game started (Small 8x48x8) via CreateNewGame";
        }
        catch (Exception e)
        {
            startDetail = "start failed: " + e.Message;
            Debug.LogException(e);
        }
        float spawnWait = 0f;
        while (spawnWait < 120f && (cp == null || cp.units.Count == 0))
        {
            yield return null;
            spawnWait += Time.unscaledDeltaTime;
        }

        // manager census: which subsystems came up with the scene
        string[] mgrNames = { "GUIManager", "WorldManager", "ChunkManager", "TimeManager", "UnitManager", "TextureManager", "MapManager", "AssetManager", "DesignationManager", "CraftingManager", "ResourceManager", "WaterManager", "MusicManager", "Options", "TerrainObjectManager", "DesignManager", "AchievementManager" };
        object[] mgrInsts = {
            AManager<GUIManager>.getInstance(),
            AManager<WorldManager>.getInstance(),
            AManager<ChunkManager>.getInstance(),
            AManager<TimeManager>.getInstance(),
            AManager<UnitManager>.getInstance(),
            AManager<TextureManager>.getInstance(),
            AManager<MapManager>.getInstance(),
            AManager<AssetManager>.getInstance(),
            AManager<Timber_and_Stone.DesignationManager>.getInstance(),
            AManager<CraftingManager>.getInstance(),
            AManager<ResourceManager>.getInstance(),
            AManager<WaterManager>.getInstance(),
            AManager<MusicManager>.getInstance(),
            AManager<Options>.getInstance(),
            AManager<TerrainObjectManager>.getInstance(),
            AManager<DesignManager>.getInstance(),
            AManager<Timber_and_Stone.AchievementManager>.getInstance()
        };
        int alive = 0;
        string dead = "";
        for (int i = 0; i < mgrInsts.Length; i++)
        {
            if (mgrInsts[i] != null) alive++;
            else dead += mgrNames[i] + " ";
        }
        bool newGameOk = startDetail.StartsWith("new game") && cp != null && cp.units.Count > 0;
        steps.Add(new Step
        {
            step = "newgame",
            passed = newGameOk,
            detail = startDetail + ", " + (cp != null ? cp.units.Count : 0) + " settlers; managers alive " + alive + "/" + mgrInsts.Length + (dead.Length > 0 ? "; dead: " + dead : "")
        });

        // --- world: chunk grid, generated maps, noise fields
        ChunkManager cm = AManager<ChunkManager>.getInstance();
        bool worldOk = false;
        string worldDetail = "no ChunkManager";
        if (cm != null && cm.chunkArray != null)
        {
            int cd = 0;
            int total = cm.chunkArray.GetLength(0) * cm.chunkArray.GetLength(1) * cm.chunkArray.GetLength(2);
            for (int x = 0; x < cm.chunkArray.GetLength(0); x++)
            for (int y = 0; y < cm.chunkArray.GetLength(1); y++)
            for (int z = 0; z < cm.chunkArray.GetLength(2); z++)
                if (cm.chunkArray[x, y, z] != null) cd++;
            bool dimsOk = cm.chunkArray.GetLength(0) == cm.worldSize.x && cm.chunkArray.GetLength(1) == cm.worldSize.y && cm.chunkArray.GetLength(2) == cm.worldSize.z;
            bool mapsOk = cm.heightmap != null && cm.treeMap != null && cm.dirtMap != null && cm.stoneMap != null && cm.wheatMap != null && cm.riverMap != null && cm.sandMap != null;
            Noise noise = UnityEngine.Object.FindFirstObjectByType<Noise>();
            bool noiseOk = noise != null && noise.texture != null && noise.rivers != null && noise.treeMap != null && noise.dirtMap != null && noise.stoneMap != null && noise.wheatMap != null && noise.mountainMap != null && noise.noiseGenerator != null;
            worldOk = cd > 0 && dimsOk && mapsOk && noiseOk;
            worldDetail = string.Format("chunks {0}/{1}, dims {2}x{3}x{4} == worldSize {5}, maps={6}, noise={7}", cd, total,
                cm.chunkArray.GetLength(0), cm.chunkArray.GetLength(1), cm.chunkArray.GetLength(2), cm.worldSize, mapsOk, noiseOk);
        }
        steps.Add(new Step { step = "world", passed = worldOk, detail = worldDetail });

        // --- blocks: damage + restore a surface block through the voxel API
        bool blocksOk = false;
        string blocksDetail = "no ChunkManager";
        if (cm != null && cm.chunkArray != null)
        {
            try
            {
                Timber_and_Stone.Coordinate coord = null;
                int surfY = -1;
                for (int y = 47; y >= 0; y--)
                {
                    var b = cm.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, y, 6)));
                    if (b != null && b.properties != null && !b.properties.isTransparent()) { coord = b.coordinate; surfY = y; break; }
                }
                if (coord == null)
                {
                    blocksDetail = "no solid surface block found in column (6,6)";
                }
                else
                {
                    var b0 = cm.GetBlock(coord);
                    var orig = b0.properties;
                    float hp0 = b0.HP;
                    float hp1;
                    var broken = cm.DamageBlock(coord, Mathf.Max(0.001f, hp0 * 0.25f), out hp1);
                    bool damaged = broken != null || hp1 < hp0;
                    cm.SetBlock(coord, orig); // restore, and exercise SetBlock + mesh rebuild
                    var b1 = cm.GetBlock(coord);
                    bool restored = b1 != null && ReferenceEquals(b1.properties, orig);
                    blocksOk = damaged && restored;
                    blocksDetail = string.Format("surface y={0}: hp {1}->{2}, broken={3}, restored={4}", surfY, hp0, hp1, broken != null, restored);
                }
            }
            catch (Exception e) { blocksDetail = "exception: " + e.Message; }
        }
        steps.Add(new Step { step = "blocks", passed = blocksOk, detail = blocksDetail });

        // --- units: settlers have health, a profession and a roster entry
        bool unitsOk = false;
        string unitsDetail = "no ControlPlayer";
        if (cp != null && cp.units.Count > 0)
        {
            try
            {
                ALivingEntity u = cp.units[0];
                APlayableEntity pe = u as APlayableEntity;
                UnitManager um = AManager<UnitManager>.getInstance();
                bool prof = pe != null && pe.getProfession() != null;
                bool hp = u.hitpoints > 0f && u.maxHP > 0f;
                bool roster = um != null && um.allUnits != null && um.allUnits.Length > 0;
                unitsOk = prof && hp && roster;
                unitsDetail = string.Format("settler {0}: hp {1}/{2}, profession {3}, roster {4}, alive {5}",
                    u.unitName, u.hitpoints, u.maxHP,
                    pe != null && pe.getProfession() != null ? pe.getProfession().GetType().Name : "none",
                    um != null && um.allUnits != null ? um.allUnits.Length : -1, u.isAlive());
            }
            catch (Exception e) { unitsDetail = "exception: " + e.Message; }
        }
        steps.Add(new Step { step = "units", passed = unitsOk, detail = unitsDetail });

        // --- damage: the combat pipeline lowers hitpoints, the unit survives a
        //     small wound, and it is healed back so later steps see a healthy settler
        bool dmgOk = false;
        string dmgDetail = "no unit";
        if (cp != null && cp.units.Count > 0)
        {
            try
            {
                ALivingEntity u = cp.units[0];
                float hp0 = u.hitpoints;
                u.TakeDamage(null, Mathf.Max(0.01f, hp0 * 0.1f), 0f);
                float hp1 = u.hitpoints;
                bool dropped = hp1 < hp0;
                bool survived = u.isAlive();
                u.hitpoints = hp0;
                dmgOk = dropped && survived;
                dmgDetail = string.Format("TakeDamage: hp {0}->{1}, alive={2}, healed back", hp0, hp1, survived);
            }
            catch (Exception e) { dmgDetail = "exception: " + e.Message; }
        }
        steps.Add(new Step { step = "damage", passed = dmgOk, detail = dmgDetail });

        // --- select: clicking a settler selects it
        bool selOk = false;
        string selDetail = "no ControlPlayer";
        if (cp != null && cp.units.Count > 0)
        {
            try
            {
                cp.SelectObject(cp.units[0].transform, false);
                selOk = cp.selectedObject != null;
                selDetail = "SelectObject -> selectedObject=" + (cp.selectedObject != null ? cp.selectedObject.name : "null");
            }
            catch (Exception e) { selDetail = "exception: " + e.Message; }
        }
        steps.Add(new Step { step = "select", passed = selOk, detail = selDetail });

        // --- move: the player's camera rig moves (the game's own MoveToPosition)
        bool moveOk = false;
        string moveDetail = "no ControlPlayer";
        if (cp != null)
        {
            Vector3 before = cp.transform.position;
            try
            {
                cp.MoveToPosition(before + new Vector3(-4f, 0f, -4f));
            }
            catch (Exception e)
            {
                moveDetail += "; MoveToPosition failed: " + e.Message;
            }
            for (int i = 0; i < 30; i++) yield return null;
            float dist = Vector3.Distance(before, cp.transform.position);
            moveOk = dist > 0.01f;
            moveDetail = "camera rig moved " + dist.ToString("F2") + " m";
        }
        steps.Add(new Step { step = "move", passed = moveOk, detail = moveDetail });

        // --- time: the clock advances, pause freezes it, play resumes it
        TimeManager tm = AManager<TimeManager>.getInstance();
        bool timeOk = false;
        string timeDetail = "no TimeManager";
        if (tm != null)
        {
            // waits live outside the try (no yield inside try+catch); the calls
            // that can throw are guarded individually
            float t0 = tm.time;
            for (int i = 0; i < 30; i++) yield return null;
            float t1 = tm.time;
            bool advanced = t1 > t0;
            string timeErr = null;
            float pausedScale = -1f;
            float resumedScale = -1f;
            try { tm.pause(); } catch (Exception e) { timeErr = "pause failed: " + e.Message; }
            for (int i = 0; i < 3; i++) yield return null;
            pausedScale = Time.timeScale;
            try { tm.play(); } catch (Exception e) { timeErr = (timeErr ?? "") + "; play failed: " + e.Message; }
            for (int i = 0; i < 3; i++) yield return null;
            resumedScale = Time.timeScale;
            timeOk = advanced && pausedScale == 0f && resumedScale > 0f;
            timeDetail = timeErr ?? string.Format("time {0:F3}->{1:F3}, pause scale={2}, resume scale={3}, hour={4} day={5} {6}, isDay={7}",
                t0, t1, pausedScale, resumedScale, tm.hour, tm.day, tm.timeOfDay, tm.isDayTime());
        }
        steps.Add(new Step { step = "time", passed = timeOk, detail = timeDetail });

        // --- zones: designation zones can be laid and are shown
        bool zoneOk = false;
        string zoneDetail = "no DesignationManager";
        Timber_and_Stone.DesignationManager dm = AManager<Timber_and_Stone.DesignationManager>.getInstance();
        if (dm != null && cm != null && cm.chunkArray != null)
        {
            try
            {
                dm.ShowDesignations();
                int surfY = 47;
                for (int y = 47; y >= 0; y--)
                {
                    var p = cm.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, y, 6))).properties;
                    if (p != null && !p.isTransparent()) { surfY = y; break; }
                }
                Color[] cols = new Color[4] { Timber_and_Stone.DesignationManager.BuildColor, Timber_and_Stone.DesignationManager.MineColor, Timber_and_Stone.DesignationManager.FarmColor, Timber_and_Stone.DesignationManager.LivestockColor };
                int n = 0;
                for (int x = 0; x < 6; x++)
                {
                    for (int z = 0; z < 6; z++)
                    {
                        dm.Set(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(4 + x, surfY, 4 + z)), cols[(x + z) % 4]);
                        n++;
                    }
                }
                zoneOk = dm.showingDesignations && n == 36;
                zoneDetail = n + " designations at surfY=" + surfY + ", showing=" + dm.showingDesignations;
            }
            catch (Exception e) { zoneDetail = "exception: " + e.Message; }
        }
        steps.Add(new Step { step = "zones", passed = zoneOk, detail = zoneDetail });

        // --- craft: the crafting and resource subsystems are initialised
        CraftingManager crm = AManager<CraftingManager>.getInstance();
        ResourceManager rm = AManager<ResourceManager>.getInstance();
        bool craftOk = crm != null && rm != null && rm.resources != null && rm.resources.Length == 250;
        steps.Add(new Step
        {
            step = "craft",
            passed = craftOk,
            detail = string.Format("CraftingManager={0}, ResourceManager resources={1}", crm != null, rm != null && rm.resources != null ? rm.resources.Length : -1)
        });

        // --- save: the settlement saves to a non-empty file and reloads without a
        //     fatal exception (SaveGame refuses to save before 12 s of level time)
        bool saveOk = false;
        string saveDetail = "not run";
        float wall = 0f;
        while (Time.timeSinceLevelLoad < 13f && wall < 90f) { yield return null; wall += Time.unscaledDeltaTime; }
        try
        {
            world.settlementName = "fulltest";
            world.SaveGame();
            string sf = "saves/fulltest.tass.gz";
            long len = File.Exists(sf) ? new FileInfo(sf).Length : -1;
            saveDetail = "saved bytes=" + len;
            if (len > 0)
            {
                world.LoadGame("fulltest.tass.gz");
                bool fatal = gui.fatalException != null;
                saveOk = !fatal;
                saveDetail += "; reload fatal=" + (fatal ? gui.fatalException.GetType().Name : "none") + ", units after reload=" + (cp != null ? cp.units.Count : -1);
            }
        }
        catch (Exception e) { saveDetail = "probe failed: " + e.Message; }
        steps.Add(new Step { step = "save", passed = saveOk, detail = saveDetail });

        // --- hud: the screen keeps drawing, the notification log accepts new
        //     lines and the captured frame is not a blank uniform colour
        bool hudOk = false;
        string hudDetail = "no GUIManager";
        if (gui != null)
        {
            int frames = Time.frameCount;
            for (int i = 0; i < 10; i++) yield return null;
            bool rendering = Time.frameCount > frames;
            NotificationWindow nw = gui.GetComponent<NotificationWindow>();
            int lines0 = nw != null ? nw.textLines.Count : -1;
            gui.AddTextLine("full-test poke");
            for (int i = 0; i < 3; i++) yield return null;
            int lines1 = nw != null ? nw.textLines.Count : -1;
            bool notified = lines1 > lines0;
            if (tm != null) gui.UpdateTime(tm.day, tm.timeOfDay);
            double stddev = 0;
            string capErr = null;
            try
            {
                Texture2D cap = ScreenCapture.CaptureScreenshotAsTexture();
                Color[] px = cap.GetPixels();
                double sum = 0, sumSq = 0;
                int n = 0;
                for (int i = 0; i < px.Length; i += 97)
                {
                    double lum = (px[i].r + px[i].g + px[i].b) / 3.0;
                    sum += lum; sumSq += lum * lum; n++;
                }
                Destroy(cap);
                double mean = sum / n;
                stddev = Math.Sqrt(Math.Max(0, sumSq / n - mean * mean));
            }
            catch (Exception e) { capErr = e.Message; }
            bool notBlank = stddev > 0.02;
            hudOk = rendering && gui.inGame && notBlank && notified;
            hudDetail = capErr != null
                ? "capture failed: " + capErr
                : string.Format("rendering={0}, inGame={1}, log {2}->{3}, frame colour spread={4:F1}", rendering, gui.inGame, lines0, lines1, stddev);
        }
        steps.Add(new Step { step = "hud", passed = hudOk, detail = hudDetail });

        // --- loadmenu: the main-menu "Load Game" chain, driven through the same
        //     calls the menu buttons make: the "Load Game" button (startMenu="Load"
        //     + the list from WorldManager.GetSaveDataFiles), then the save entry's
        //     own click (settlementName + the private LoadGame coroutine). Uses the
        //     save the "save" step just wrote, proving a player can load back into
        //     the settlement from the main menu.
        bool loadOk = false;
        string loadDetail = "not run";
        string loadErr = null;
        WorldManager.SaveFileData[] mList = null;
        WorldManager.SaveFileData mEntry = null;
        try
        {
            // the state the main menu is in at launch, then the "Load Game" button's calls
            gui.inStartMenu = true;
            gui.startMenu = "Main";
            gui.startMenu = "Load";
            System.Reflection.FieldInfo sdf = typeof(GUIManager).GetField("saveDataFiles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            sdf.SetValue(gui, WorldManager.GetSaveDataFiles());
            mList = (WorldManager.SaveFileData[])sdf.GetValue(gui);
            foreach (WorldManager.SaveFileData d in mList)
                if (d.file == "fulltest.tass.gz") mEntry = d;
            if (mEntry == null)
            {
                loadErr = "Load menu listed " + mList.Length + " saves but not fulltest.tass.gz";
            }
            else
            {
                // the list entry's click, including the coroutine it starts
                gui.inStartMenu = false;
                world.settlementName = mEntry.name;
                LegacyGUIText loadingText = gui.loadingObj != null ? gui.loadingObj.GetComponent<LegacyGUIText>() : null;
                if (loadingText != null) loadingText.text = "Loading " + mEntry.name + ".";
                System.Reflection.MethodInfo lg = typeof(GUIManager).GetMethod("LoadGame", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                gui.StartCoroutine((IEnumerator)lg.Invoke(gui, new object[] { 0.1f, mEntry.file }));
            }
        }
        catch (Exception e) { loadErr = "probe failed: " + e.Message; }
        if (loadErr == null)
        {
            // the load itself runs synchronously inside the coroutine; wait for the
            // game to be back in play (no yield inside try+catch above)
            float lw = 0f;
            ControlPlayer cp2 = null;
            while (lw < 90f)
            {
                cp2 = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
                if (gui.inGame && gui.fatalException == null && cp2 != null && cp2.units.Count > 0) break;
                yield return null;
                lw += Time.unscaledDeltaTime;
            }
            bool fatal = gui.fatalException != null;
            TimeManager tm2 = AManager<TimeManager>.getInstance();
            ChunkManager cm2 = AManager<ChunkManager>.getInstance();
            int chunks2 = 0;
            if (cm2 != null && cm2.chunkArray != null)
            {
                int gx = cm2.chunkArray.GetLength(0), gy = cm2.chunkArray.GetLength(1), gz = cm2.chunkArray.GetLength(2);
                for (int x = 0; x < gx; x++)
                for (int y = 0; y < gy; y++)
                for (int z = 0; z < gz; z++)
                    if (cm2.chunkArray[x, y, z] != null) chunks2++;
            }
            loadOk = !fatal && gui.inGame && cp2 != null && cp2.units.Count > 0 && world.settlementName == "fulltest" && tm2 != null && chunks2 > 0;
            loadDetail = string.Format("menu listed {0} saves, loaded '{1}': inGame={2}, fatal={3}, settlers={4}, name={5}, time={6}, chunks={7}",
                mList.Length, mEntry.file, gui.inGame, fatal ? gui.fatalException.GetType().Name : "none",
                cp2 != null ? cp2.units.Count : -1, world.settlementName, tm2 != null ? tm2.time.ToString("F1") : "?", chunks2);
        }
        else
        {
            loadDetail = loadErr;
        }
        steps.Add(new Step { step = "loadmenu", passed = loadOk, detail = loadDetail });

        Write(path, steps);
        Application.Quit();
    }

    IEnumerator RunSelfTest(string path, List<Step> steps)
    {

        // --- boot: wait for the game's own managers, like a player at the main menu
        GUIManager gui = null;
        WorldManager world = null;
        float waited = 0f;
        while (waited < 60f)
        {
            gui = AManager<GUIManager>.getInstance();
            world = AManager<WorldManager>.getInstance();
            if (gui != null && world != null) break;
            yield return null;
            waited += Time.unscaledDeltaTime;
        }
        if (gui == null || world == null)
        {
            steps.Add(new Step { step = "move", passed = false, detail = "game did not boot: managers missing after 60 s" });
            steps.Add(new Step { step = "act", passed = false, detail = "game did not boot" });
            steps.Add(new Step { step = "hud", passed = false, detail = "game did not boot" });
            Write(path, steps);
            yield break;
        }
        // let every scene Start() run (Noise allocates its textures there) before
        // starting a game, like a player clicking "New Game" seconds after launch
        for (int i = 0; i < 30; i++) yield return null;

        // --- start a new game through the same calls the "Start Game" button makes
        string startDetail = "not started";
        ControlPlayer cp = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        try
        {
            world.settlementName = "selftest";
            world.mapSize = "Small";
            world.CreateNewGame("selftest", new Timber_and_Stone.Vector3i(8, 48, 8));
            world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
            gui.inStartMenu = false;
            gui.inGame = true;
            MapManager map = AManager<MapManager>.getInstance();
            if (map != null) map.Free();
            startDetail = "new game started (Small 8x48x8) via CreateNewGame";
        }
        catch (Exception e)
        {
            startDetail = "start failed: " + e.Message;
            Debug.LogException(e);
            Noise noise = UnityEngine.Object.FindFirstObjectByType<Noise>();
            if (noise != null)
            {
                startDetail += string.Format(
                    "; noise fields: texture={0} rivers={1} riverSand={2} treeMap={3} dirtMap={4} stoneMap={5} wheatMap={6} mountainMap={7} coastal={8} gen={9} curves={10}/{11}",
                    noise.texture == null, noise.rivers == null, noise.riverSand == null, noise.treeMap == null,
                    noise.dirtMap == null, noise.stoneMap == null, noise.wheatMap == null, noise.mountainMap == null,
                    noise.coastal == null ? "null" : noise.coastal.Length + " items, e0null=" + (noise.coastal[0] == null),
                    noise.noiseGenerator == null, noise.riverCurve == null, noise.riverSandCurve == null);
            }
            else
            {
                startDetail += "; no Noise component found";
            }
        }

        // wait for settlers to spawn (the game spawns them right after NewWorldStuff)
        float spawnWait = 0f;
        while (spawnWait < 120f && (cp == null || cp.units.Count == 0))
        {
            yield return null;
            spawnWait += Time.unscaledDeltaTime;
        }
        if (cp != null && cp.units.Count > 0)
        {
            startDetail += ", " + cp.units.Count + " settlers spawned";
        }
        else if (cp != null)
        {
            UnitManager um = AManager<UnitManager>.getInstance();
            startDetail += string.Format(
                "; no roster settlers: allUnits={0} playerUnits={1} roster={2} gameOver={3}",
                um == null ? -1 : um.allUnits.Length,
                um == null ? -1 : um.playerUnits.Count,
                cp.units.Count,
                gui != null && gui.gameOver);
        }

        // --- move: the player's camera rig moves (the game's own MoveToPosition)
        bool movePassed = false;
        // QA tint experiment (env TNS_TINT=1): colour each candidate renderer group a
        // distinct hue so one screenshot shows which objects draw as pale quads.
        if (Environment.GetEnvironmentVariable("TNS_TINT") == "1")
        {
            ChunkManager cmT = AManager<ChunkManager>.getInstance();
            foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                foreach (Material m in mr.sharedMaterials)
                {
                    if (m == null) continue;
                    if (m.name == "objecttextures") m.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
                    else if (cmT != null && m == cmT.materials[2]) m.SetColor("_Color", new Color(0f, 1f, 0f, 1f));
                    else if (cmT != null && m == cmT.materials[0]) m.SetColor("_Color", new Color(0f, 0f, 1f, 1f));
                }
            }
        }
        string moveDetail = startDetail;
        if (cp != null)
        {
            // the game already framed the wagon in NewWorldStuff; only nudge the rig
            // here so the step measures movement without overriding that framing
            Vector3 before = cp.transform.position;
            try
            {
                cp.MoveToPosition(before + new Vector3(-4f, 0f, -4f));
            }
            catch (Exception e)
            {
                moveDetail += "; MoveToPosition failed: " + e.Message;
            }
            for (int i = 0; i < 30; i++) yield return null;
            float dist = Vector3.Distance(before, cp.transform.position);
            movePassed = dist > 0.01f;
            moveDetail += string.Format("; camera rig moved {0:F2} m", dist);
        }
        else
        {
            moveDetail += "; no ControlPlayer";
        }
        steps.Add(new Step { step = "move", passed = movePassed, detail = moveDetail });

        // --- diagnostics side-file: what is actually drawn and with which materials,
        //     for visual-parity work (gray terrain etc.)
        try { DumpDiag(path + ".diag.txt"); } catch (Exception e) { Debug.Log("diag failed: " + e.Message); }

        // --- act: pause and resume the settlement through the game's TimeManager,
        //     plus select a settler like a player's click does
        bool actPassed = false;
        string actDetail = "no TimeManager";
        TimeManager tm = AManager<TimeManager>.getInstance();
        if (tm != null)
        {
            float beforeScale = Time.timeScale;
            string actErr = null;
            try { tm.pause(); } catch (Exception e) { actErr = "pause failed: " + e.Message; }
            for (int i = 0; i < 3; i++) yield return null;
            float pausedScale = Time.timeScale;
            try { tm.play(); } catch (Exception e) { actErr = (actErr == null ? "" : actErr + "; ") + "play failed: " + e.Message; }
            for (int i = 0; i < 3; i++) yield return null;
            float resumedScale = Time.timeScale;
            actPassed = pausedScale == 0f && resumedScale > 0f;
            actDetail = actErr ?? string.Format("pause/resume: timeScale {0} -> {1} -> {2}", beforeScale, pausedScale, resumedScale);
            if (cp != null && cp.units.Count > 0)
            {
                try
                {
                    cp.SelectObject(cp.units[0].transform, false);
                    actDetail += "; settler selected: " + (cp.selectedObject != null);
                }
                catch (Exception e)
                {
                    actDetail += "; select failed: " + e.Message;
                }
            }
        }
        steps.Add(new Step { step = "act", passed = actPassed, detail = actDetail });

        // --- mechanics: measure the live game against the values documented in
        //     app/mechanics.json — every one verified against the original
        //     Assembly-CSharp.dll (function addresses in MECHANICS.md). Read-only
        //     probes; day-1 state cannot exercise everything (animals and the
        //     merchant arrive later, spoilage/regen need elapsed time), so the
        //     remainder is reported as static-only.
        bool mechPassed = true;
        List<string> mech = new List<string>();
        Action<string, bool, string> check = (name, ok, vals) =>
        {
            mech.Add(name + ": " + vals + (ok ? " OK" : " MISMATCH"));
            if (!ok) mechPassed = false;
        };
        TimeManager tmm = AManager<TimeManager>.getInstance();
        // the time increment itself, measured over 20 live frames: game time
        // must advance exactly timeScale * deltaTime * 2.5 per frame
        if (tmm != null)
        {
            float t0 = tmm.time;
            float expected = 0f;
            for (int i = 0; i < 20; i++)
            {
                yield return null;
                expected += tmm.timeScale * Time.deltaTime * 2.5f;
            }
            float measured = tmm.time - t0;
            float ratio = expected > 1e-6f ? measured / expected : 0f;
            check("timeIncrement", Mathf.Abs(ratio - 1f) <= 0.15f,
                string.Format("measured {0:F5} / expected {1:F5} (ratio {2:F3})", measured, expected, ratio));
        }
        else
        {
            check("timeIncrement", false, "no TimeManager");
        }
        try
        {
            ChunkManager cm = AManager<ChunkManager>.getInstance();
            Options opt = AManager<Options>.getInstance();
            ResourceManager rm = AManager<ResourceManager>.getInstance();

            // world geometry: Small 8x48x8 chunks, chunk 32 blocks, voxel 0.2,
            // camera edge (worldSize.x*0.5*chunkSize.x - 0.5)*voxelSize = 25.5 m
            check("worldSize", cm.worldSize.x == 8 && cm.worldSize.y == 48 && cm.worldSize.z == 8, cm.worldSize.ToString());
            check("chunkSize", cm.chunkSize.x == 32 && cm.chunkSize.z == 32, cm.chunkSize.ToString());
            check("voxelSize", Mathf.Approximately(cm.voxelSize, 0.2f), cm.voxelSize.ToString("F2"));
            float edge = world.GetEdgePosition();
            check("cameraEdge", Mathf.Approximately(edge, 25.5f), edge.ToString("F2") + " m");

            // time settings: start hour 8, first attack Range(8,13), first migrant
            // Range(6,13), hour tracks floor(time)
            if (tmm != null)
            {
                check("timeScale", Mathf.Approximately(tmm.timeScale, 0.0064f), tmm.timeScale.ToString("F4"));
                check("startTime", Mathf.Approximately(tmm.startTime, 8f), tmm.startTime.ToString("F1"));
                check("attackHour", tmm.nextAttackHour >= 8 && tmm.nextAttackHour < 13, tmm.nextAttackHour.ToString());
                check("migrantHour", tmm.nextMigrantHour >= 6 && tmm.nextMigrantHour < 13, tmm.nextMigrantHour.ToString());
                check("hourTracksTime", (int)tmm.time >= tmm.hour && (int)tmm.time - tmm.hour <= 1,
                    string.Format("hour={0} time={1:F2}", tmm.hour, tmm.time));
            }

            // units: maxHP 100; walk speed 0.65/(Pow(w/carry,4)+1) with carry
            // 12/15/10 (strong/weak back), water x0.5, boots speedMod, road x1.5,
            // athletic +0.3 / sluggish +0.1 / base +0.2 additive (HumanEntity.getWalkSpeed)
            if (cp != null && cp.units.Count > 0)
            {
                HumanEntity he = cp.units[0] as HumanEntity;
                if (he != null)
                {
                    check("maxHP", Mathf.Approximately(he.maxHP, 100f), he.maxHP.ToString("F0"));
                    try
                    {
                        int carry = he.preferences["trait.strongback"] ? 15 : (he.preferences["trait.weakback"] ? 10 : 12);
                        float w = he.GetInventoryWeight();
                        float s = 0.65f / (Mathf.Pow(w / (float)carry, 4f) + 1f);
                        if (cm.GetBlock(he.coordinate + Timber_and_Stone.Vector3i.down).properties is Timber_and_Stone.Blocks.BlockWater) s *= 0.5f;
                        if (he.armorBoots is Armor armor && armor.speedMod.HasValue) s *= armor.speedMod.Value;
                        if (cm.chunkArray[he.coordinate.chunk.x, he.coordinate.chunk.y - 1, he.coordinate.chunk.z].blocks[he.coordinate.block.x, he.coordinate.block.y, he.coordinate.block.z].isRoad) s *= 1.5f;
                        if (he.preferences["trait.athletic"]) s += 0.3f;
                        else if (he.preferences["trait.sluggish"]) s += 0.1f;
                        else s += 0.2f;
                        float live = he.getWalkSpeed();
                        check("walkSpeed", Mathf.Abs(live - s) <= 0.002f,
                            string.Format("formula {0:F4} vs live {1:F4} (w={2:F2}, carry={3})", s, live, w, carry));
                    }
                    catch (Exception e) { check("walkSpeed", false, "probe failed: " + e.Message); }
                }
                // game-over rule: gameOver exactly when no alive APlayableEntity remains
                check("gameOverRule", !gui.gameOver && cp.units.Count > 0,
                    string.Format("alive={0}, gameOver={1}", cp.units.Count, gui.gameOver));
            }

            // options: draw distance 20..60, pause key P (Options.keys[0])
            check("drawDistance", opt != null && Mathf.Approximately(opt.drawDistanceMin, 20f) && Mathf.Approximately(opt.drawDistanceMax, 60f),
                opt != null ? opt.drawDistanceMin + ".." + opt.drawDistanceMax : "null");
            check("pauseKey", opt != null && opt.keys != null && opt.keys.Length > 0 && opt.keys[0] == KeyCode.P,
                opt != null && opt.keys != null && opt.keys.Length > 0 ? opt.keys[0].ToString() : "null");

            // crafting: 94 recipe initializers, 93 unique uids (handsaw duplicated)
            int recipes = 0;
            HashSet<string> uids = new HashSet<string>();
            if (rm != null && rm.resources != null)
            {
                foreach (Resource r in rm.resources)
                {
                    CraftableResource cr = r as CraftableResource;
                    if (cr == null || cr.craftingRecipies == null) continue;
                    foreach (CraftingRecipe rc in cr.craftingRecipies)
                    {
                        recipes++;
                        uids.Add(rc.uid);
                    }
                }
            }
            check("recipes", recipes == 94 && uids.Count == 93, recipes + " recipes / " + uids.Count + " unique uids");
        }
        catch (Exception e)
        {
            mech.Add("probe error: " + e.Message);
            mechPassed = false;
        }
        mech.Add("static-only (no day-1 state): animal/merchant speeds, water/road/boots multipliers in isolation, food spoilage 2%/h, hp regen, build modifiers, invasion timing");
        steps.Add(new Step { step = "mechanics", passed = mechPassed, detail = string.Join("; ", mech) });

        // --- hud: the game keeps rendering and the in-game HUD state is live;
        //     verify with a captured frame that the screen is not blank
        bool hudPassed = false;
        string hudDetail = "no GUIManager";
        if (gui != null)
        {
            int frames = Time.frameCount;
            for (int i = 0; i < 10; i++) yield return null;
            bool rendering = Time.frameCount > frames;
            double stddev = 0;
            string capErr = null;
            try
            {
                Texture2D cap = ScreenCapture.CaptureScreenshotAsTexture();
                Color[] px = cap.GetPixels();
                // optional: dump the in-game frame for manual verification (env TNS_INGAME_SHOT)
                string ingameShot = Environment.GetEnvironmentVariable("TNS_INGAME_SHOT");
                if (!string.IsNullOrEmpty(ingameShot)) File.WriteAllBytes(ingameShot, cap.EncodeToPNG());
                double sum = 0, sumSq = 0;
                int n = 0;
                for (int i = 0; i < px.Length; i += 97)
                {
                    double lum = (px[i].r + px[i].g + px[i].b) / 3.0; // 0..1
                    sum += lum; sumSq += lum * lum; n++;
                }
                Destroy(cap);
                string atlasShot = Environment.GetEnvironmentVariable("TNS_ATLAS_SHOT");
                TextureManager tmDbg = AManager<TextureManager>.getInstance();
                if (!string.IsNullOrEmpty(atlasShot) && tmDbg != null && tmDbg.mainTexture != null) File.WriteAllBytes(atlasShot, tmDbg.mainTexture.EncodeToPNG());
                double mean = sum / n;
                stddev = Math.Sqrt(Math.Max(0, sumSq / n - mean * mean));
            }
            catch (Exception e)
            {
                capErr = e.Message;
            }
            // uniform frames (blank screen, missing world) sit at ~0; a drawn
            // world plus HUD measures ~0.1 on the 0..1 luminance scale
            bool notBlank = stddev > 0.02;
            hudPassed = rendering && gui.inGame && notBlank;
            hudDetail = capErr != null
                ? "capture failed: " + capErr
                : string.Format("rendering={0}, inGame={1}, frame colour spread={2:F1}", rendering, gui.inGame, stddev);
        }
        steps.Add(new Step { step = "hud", passed = hudPassed, detail = hudDetail });

        // --- debug probes (env-gated, normal runs unaffected): verify the bugs the
        //     user reported on 09.12 that X input cannot reach from here.
        //     TNS_SAVE=1: save round-trip (the 0-byte .tass.gz the user got);
        //     TNS_ZONE=1: lay designation zones so a captured frame shows the overlay.
        if (Environment.GetEnvironmentVariable("TNS_SAVE") == "1")
        {
            string saveDetail = "not run";
            float wall = 0f;
            while (Time.timeSinceLevelLoad < 13f && wall < 60f) { yield return null; wall += Time.unscaledDeltaTime; }
            try
            {
                world.settlementName = "selftest";
                world.SaveGame();
                string sf = "saves/selftest.tass.gz";
                long len = File.Exists(sf) ? new FileInfo(sf).Length : -1;
                saveDetail = "saved bytes=" + len;
                if (len > 0)
                {
                    world.LoadGame("selftest.tass.gz");
                    saveDetail += "; reload fatal=" + (gui != null && gui.fatalException != null ? gui.fatalException.GetType().Name : "none")
                        + " units=" + (cp != null ? cp.units.Count : -1);
                }
            }
            catch (Exception e) { saveDetail = "probe failed: " + e.Message; }
            Debug.Log("TNS_SAVE probe: " + saveDetail);
        }
        if (Environment.GetEnvironmentVariable("TNS_ZONE") == "1")
        {
            try
            {
                Timber_and_Stone.DesignationManager dm = AManager<Timber_and_Stone.DesignationManager>.getInstance();
                dm.ShowDesignations();
                ChunkManager cmz = AManager<ChunkManager>.getInstance();
                int surfY = 47;
                for (int y = 47; y >= 0; y--)
                {
                    Timber_and_Stone.Blocks.BlockProperties p = cmz.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, y, 6))).properties;
                    if (p != null && !p.isTransparent()) { surfY = y; break; }
                }
                Color[] cols = new Color[4] { Timber_and_Stone.DesignationManager.BuildColor, Timber_and_Stone.DesignationManager.MineColor, Timber_and_Stone.DesignationManager.FarmColor, Timber_and_Stone.DesignationManager.LivestockColor };
                for (int x = 0; x < 6; x++)
                {
                    for (int z = 0; z < 6; z++)
                    {
                        dm.Set(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(4 + x, surfY, 4 + z)), cols[(x + z) % 4]);
                    }
                }
                Debug.Log("TNS_ZONE probe: 36 designations at surfY=" + surfY + " showing=" + dm.showingDesignations);
                // 11.12 user report (vertical ripple): dig one designated block
                // out and unset its designation the way mining does, so the
                // capture frames a vertical cut with overlay faces on the walls.
                string cutDetail = "not cut";
                try
                {
                    Timber_and_Stone.Coordinate cutCoord = Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, surfY, 6));
                    var aboveB = cmz.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, surfY + 1, 6)));
                    if (aboveB != null && aboveB.properties != null)
                    {
                        // 3 deep so the cut walls (and the overlay faces on them)
                        // are tall enough to judge in the captured frame
                        for (int y = surfY; y > surfY - 3 && y >= 0; y--)
                        {
                            cmz.SetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, y, 6)), aboveB.properties);
                        }
                        dm.Unset(cutCoord);
                        cutDetail = "cut 3 blocks at (6," + surfY + ".." + (surfY - 2) + ",6), designation unset";
                    }
                    else cutDetail = "no block above the surface to take air properties from";
                }
                catch (Exception eCut) { cutDetail = "cut failed: " + eCut.Message; }
                Debug.Log("TNS_ZONE cut: " + cutDetail);
                // 11.12 user report: marked trees/shrubs grow a "strange shadow"
                // while the design tab is open (queuedTree material). Queue the
                // flora nearest the zone and frame it, so one captured frame
                // shows the zone overlay (ripple fix) and the queued rendering.
                Vector3 zoneWorld = Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, surfY, 6)).world;
                int queuedTrees = 0, queuedShrubs = 0;
                Vector3 firstQueued = Vector3.zero;
                bool haveFirstQueued = false;
                foreach (TreeFlora tr in FindObjectsByType<TreeFlora>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (queuedTrees >= 4) break;
                    if (Vector3.Distance(tr.transform.position, zoneWorld) < 25f)
                    {
                        AManager<TerrainObjectManager>.getInstance().AddToChopQue(tr);
                        queuedTrees++;
                        if (!haveFirstQueued) { firstQueued = tr.transform.position; haveFirstQueued = true; }
                    }
                }
                foreach (Shrub sh in FindObjectsByType<Shrub>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    if (queuedShrubs >= 4) break;
                    if (Vector3.Distance(sh.transform.position, zoneWorld) < 25f)
                    {
                        AManager<TerrainObjectManager>.getInstance().AddToDeBushQue(sh);
                        queuedShrubs++;
                        if (!haveFirstQueued) { firstQueued = sh.transform.position; haveFirstQueued = true; }
                    }
                }
                // AddToDeBushQue does not render the queued look itself (original
                // code); ShowDesignations -> ShowTreesInQueue applies it to both
                // queues, which is what the design tab opening does in play.
                dm.ShowDesignations();
                if (cp != null)
                {
                    // frame the cut zone (the queued plants sit within 25 m of it)
                    try { cp.MoveToPosition(zoneWorld); }
                    catch (Exception eMove) { Debug.Log("TNS_ZONE camera move failed: " + eMove.Message); }
                }
                Debug.Log("TNS_ZONE probe: queued trees=" + queuedTrees + " shrubs=" + queuedShrubs);
            }
            catch (Exception e) { Debug.Log("TNS_ZONE probe failed: " + e.Message); }
            // wait + capture outside the try/catch above (no yield inside try)
            for (int i = 0; i < 45; i++) yield return null;
            string zoneShot = Environment.GetEnvironmentVariable("TNS_ZONE_SHOT");
            if (!string.IsNullOrEmpty(zoneShot))
            {
                try
                {
                    Texture2D cap2 = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(zoneShot, cap2.EncodeToPNG());
                    Destroy(cap2);
                    Debug.Log("TNS_ZONE shot saved to " + zoneShot);
                }
                catch (Exception eShot) { Debug.Log("TNS_ZONE shot failed: " + eShot.Message); }
            }
        }

        // 12.12 user report (visual parity), three probes in one:
        //   TNS_VIS=night : force hour 22, drop a campfire + settlers, capture;
        //   TNS_VIS=model : merchant + farmer side by side, capture;
        //   TNS_VIS=dest  : select a settler, wait for a walk job, capture the
        //                   destination marker + selection highlight.
        string visMode = Environment.GetEnvironmentVariable("TNS_VIS");
        if (visMode != null)
        {
            string visDetail = "not run";
            Transform visSettler = null;
            Vector3 visCenter = Vector3.zero;
            try
            {
                ChunkManager cmv = AManager<ChunkManager>.getInstance();
                int surfY = 47;
                for (int y = 47; y >= 0; y--)
                {
                    Timber_and_Stone.Blocks.BlockProperties pv = cmv.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, y, 6))).properties;
                    if (pv != null && !pv.isTransparent()) { surfY = y; break; }
                }
                Vector3 vc = Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, surfY, 6)).world;
                UnitManager umv = AManager<UnitManager>.getInstance();
                if (visMode == "night")
                {
                    TimeManager tmv = AManager<TimeManager>.getInstance();
                    tmv.time = 22f;
                    tmv.hour = 22;
                    Transform firev = AManager<AssetManager>.getInstance().fireObj;
                    if (firev != null) UnityEngine.Object.Instantiate(firev, vc + new Vector3(2f, 0f, 2f), Quaternion.identity);
                    for (int i = 0; i < 3; i++)
                        umv.AddHumanUnit("settler", vc + new Vector3(4f + i * 2f, 0f, 4f), true, false, i == 1);
                    Texture2D lt = tmv.lightTexture;
                    Debug.Log("TNS_VIS night pre: time=" + tmv.time + " hour=" + tmv.hour + " lightTex=" + (lt != null ? lt.name + " " + lt.width + "x" + lt.height : "NULL")
                        + " px234: " + (lt != null ? lt.GetPixel(234, 0).ToString() + " / " + lt.GetPixel(234, 1).ToString() + " / " + lt.GetPixel(234, 2).ToString() : "-")
                        + " ambient=" + RenderSettings.ambientLight + " fog=" + RenderSettings.fogColor
                        + " fire=" + (firev != null) + " units=" + cp.units.Count);
                    visDetail = "night 22h, fire + 3 settlers, surfY=" + surfY;
                }
                else if (visMode == "model")
                {
                    HumanEntity mv = umv.SpawnMerchant(vc);
                    umv.AddHumanUnit("farmer", vc + new Vector3(3f, 0f, 0f), true, false, false);
                    visDetail = "merchant=" + (mv != null) + " + farmer";
                }
                else if (visMode == "dest")
                {
                    visSettler = umv.AddHumanUnit("settler", vc + new Vector3(2f, 0f, 0f), true, false, false);
                }
                visCenter = vc;
                if (visMode == "night") visCenter = vc + new Vector3(4f, 0f, 4f);
                if (visMode == "model") visCenter = vc + new Vector3(1.5f, 0f, 0f);
                Transform camv = cp != null && cp.fullCamera != null ? cp.fullCamera : (Camera.main != null ? Camera.main.transform : null);
                if (camv != null)
                {
                    camv.position = visCenter + new Vector3(10f, 12f, 10f);
                    camv.LookAt(visCenter);
                }
                Debug.Log("TNS_VIS cam: center=" + visCenter + " cam=" + (camv != null ? camv.position.ToString() : "none") + " cp=" + (cp != null ? cp.transform.position.ToString() : "-"));
            }
            catch (Exception ev) { visDetail = "probe failed: " + ev.Message; }
            Debug.Log("TNS_VIS[" + visMode + "]: " + visDetail);
            if (visMode == "dest" && visSettler != null && cp != null)
            {
                for (int i = 0; i < 180; i++) yield return null; // job search + walk starts
                cp.SelectObject(visSettler, false);
                for (int i = 0; i < 30; i++) yield return null;
                Transform camd = cp != null && cp.fullCamera != null ? cp.fullCamera : (Camera.main != null ? Camera.main.transform : null);
                if (camd != null)
                {
                    camd.position = visSettler.position + new Vector3(8f, 10f, 8f);
                    camd.LookAt(visSettler.position);
                }
                Debug.Log("TNS_VIS dest: settler@" + visSettler.position + " task=" + (visSettler.GetComponent<APlayableEntity>() != null ? visSettler.GetComponent<APlayableEntity>().peekTaskStack() != null ? visSettler.GetComponent<APlayableEntity>().peekTaskStack().name : "null" : "-"));
            }
            for (int i = 0; i < 60; i++) yield return null;
            Transform camf = cp != null && cp.fullCamera != null ? cp.fullCamera : (Camera.main != null ? Camera.main.transform : null);
            if (camf != null)
            {
                Vector3 fc = visCenter;
                if (visMode == "dest" && visSettler != null) fc = visSettler.position;
                camf.position = fc + new Vector3(10f, 12f, 10f);
                camf.LookAt(fc);
            }
            if (visMode == "night")
            {
                TimeManager tmw = AManager<TimeManager>.getInstance();
                UnitManager umw = AManager<UnitManager>.getInstance();
                string pos = "";
                foreach (APlayableEntity u in cp.units) pos += u.name + "@" + u.transform.position + " ";
                Debug.Log("TNS_VIS night post: time=" + tmw.time + " hour=" + tmw.hour + " sun=" + tmw.sunLight.GetComponent<Light>().color + " moon=" + tmw.moonLight.GetComponent<Light>().color + " ambient=" + RenderSettings.ambientLight + " fog=" + RenderSettings.fog + " units: " + pos);
            }
            string visShot = Environment.GetEnvironmentVariable("TNS_VIS_SHOT");
            if (!string.IsNullOrEmpty(visShot))
            {
                try
                {
                    Texture2D capv = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(visShot, capv.EncodeToPNG());
                    Destroy(capv);
                    Debug.Log("TNS_VIS shot saved to " + visShot);
                }
                catch (Exception eShot) { Debug.Log("TNS_VIS shot failed: " + eShot.Message); }
            }
        }

        Write(path, steps);
        Application.Quit();
    }

    // Writes what the renderer actually holds (materials, shaders, atlases, GUI log)
    // next to the self-test report, so visual gaps can be traced to one object.
    void DumpDiag(string path)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        GUIManager gui = AManager<GUIManager>.getInstance();
        NotificationWindow nw = gui != null ? gui.GetComponent<NotificationWindow>() : null;
        if (nw != null)
        {
            sb.AppendLine("== GUI log lines (last 30) ==");
            int start = Mathf.Max(0, nw.textLines.Count - 30);
            for (int i = start; i < nw.textLines.Count; i++) sb.AppendLine(nw.textLines[i]);
        }
        AssetManager am = AManager<AssetManager>.getInstance();
        if (am != null)
        {
            sb.AppendLine("== AssetManager ==");
            sb.AppendLine("terrainShader: " + (am.terrainShader == null ? "NULL" : am.terrainShader.name));
            sb.AppendLine("cutoutShader: " + (am.cutoutShader == null ? "NULL" : am.cutoutShader.name));
        }
        TextureManager tm = AManager<TextureManager>.getInstance();
        if (tm != null)
        {
            sb.AppendLine("== TextureManager ==");
            sb.AppendLine("path: " + TextureManager.path + " exists=" + Directory.Exists(TextureManager.path));
            sb.AppendLine("mainTexture: " + (tm.mainTexture == null ? "NULL" : tm.mainTexture.width + "x" + tm.mainTexture.height));
            sb.AppendLine("grassA0_d.png: " + File.Exists(TextureManager.path + "/vanilla/grass/grassA0_d.png"));
            sb.AppendLine("water.png: " + File.Exists(TextureManager.path + "/vanilla/water/water.png"));
            // QA: does a manual LoadImage of a shipped tile succeed under this player?
            try
            {
                byte[] bytes = File.ReadAllBytes(TextureManager.path + "/vanilla/grass/grassA0_d.png");
                Texture2D t = new Texture2D(1, 1, TextureFormat.ARGB32, false);
                bool ok = t.LoadImage(bytes);
                sb.AppendLine("manual LoadImage grassA0: ok=" + ok + " size=" + t.width + "x" + t.height + " bytes=" + bytes.Length);
                UnityEngine.Object.Destroy(t);
            }
            catch (Exception e) { sb.AppendLine("manual LoadImage failed: " + e.Message); }
            var tmFields = typeof(TextureManager).GetField("textureMap", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (tmFields != null)
            {
                var map = tmFields.GetValue(tm) as System.Collections.IDictionary;
                sb.AppendLine("textureMap entries: " + (map == null ? "?" : map.Count));
            }
            foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Texture at = mr.sharedMaterials.Length > 0 && mr.sharedMaterials[0] != null ? mr.sharedMaterials[0].GetTexture("_MainTex") : null;
                Texture2D a2 = at as Texture2D;
                // skip unreadable asset textures (e.g. objecttextures_0): GetPixel
                // would throw and kill the whole diag before the census runs
                if (a2 == null || a2.width < 64 || !a2.isReadable) continue;
                Color32 p1 = a2.GetPixel(8, 8), p2 = a2.GetPixel(24, 8), p3 = a2.GetPixel(a2.width / 2, a2.height / 2);
                long sum = 0; int n = 0;
                foreach (Color32 c in a2.GetPixels32()) { sum += (c.r + c.g + c.b) / 3; n++; }
                sb.AppendLine("atlas probe: " + a2.width + "x" + a2.height + " p(8,8)=" + p1 + " p(24,8)=" + p2 + " p(mid)=" + p3 + " meanLuma=" + (n == 0 ? 0 : sum / n));
                break;
            }
        }
        ChunkManager cm = AManager<ChunkManager>.getInstance();
        if (cm != null)
        {
            sb.AppendLine("== ChunkManager ==");
            sb.AppendLine("worldSize: " + cm.worldSize);
            if (cm.materials != null)
            {
                for (int i = 0; i < cm.materials.Length; i++)
                {
                    Material m = cm.materials[i];
                    if (m == null) { sb.AppendLine("materials[" + i + "]: NULL"); continue; }
                    Texture mt = m.GetTexture("_MainTex");
                    sb.AppendLine(string.Format("materials[{0}]: shader={1} _MainTex={2} sameAsAtlas={3}",
                        i, m.shader == null ? "NULL" : m.shader.name,
                        mt == null ? "NULL" : mt.name,
                        tm != null && mt == tm.mainTexture));
                }
            }
            else sb.AppendLine("materials: NULL (Start not run?)");
            int withMesh = 0;
            int cdCount = 0, objCount = 0;
            string firstDesc = "none";
            if (cm.chunkArray != null)
            {
                sb.AppendLine("chunkArray dims: " + cm.chunkArray.GetLength(0) + "x" + cm.chunkArray.GetLength(1) + "x" + cm.chunkArray.GetLength(2));
                for (int x = 0; x < cm.chunkArray.GetLength(0); x++)
                for (int y = 0; y < cm.chunkArray.GetLength(1); y++)
                for (int z = 0; z < cm.chunkArray.GetLength(2); z++)
                {
                    ChunkData cd = cm.chunkArray[x, y, z];
                    if (cd == null) continue;
                    cdCount++;
                    if (cd.chunkObj == null) continue;
                    objCount++;
                    MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                    MeshRenderer mr = cd.chunkObj.GetComponent<MeshRenderer>();
                    int vc = mf != null && mf.sharedMesh != null ? mf.sharedMesh.vertexCount : -1;
                    if (vc > 0) withMesh++;
                    if (firstDesc == "none")
                        firstDesc = string.Format("{0} active={1} rendererEnabled={2} meshFilter={3} verts={4} sub={5} mats={6}",
                            cd.chunkObj.name, cd.chunkObj.gameObject.activeInHierarchy,
                            mr != null && mr.enabled, mf != null, vc,
                            mf != null && mf.sharedMesh != null ? mf.sharedMesh.subMeshCount : -1,
                            mr != null ? mr.sharedMaterials.Length : -1);
                }
            }
            else sb.AppendLine("chunkArray: NULL");
            sb.AppendLine("chunkData non-null: " + cdCount + ", chunkObj non-null: " + objCount + ", with mesh: " + withMesh);
            sb.AppendLine("first chunk: " + firstDesc);
        }
        sb.AppendLine("== MeshRenderers with verts>0, incl. inactive (first 12) ==");
        int listed = 0;
        foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            MeshFilter mf = mr.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0) continue;
            if (listed++ >= 12) break;
            sb.Append(mr.gameObject.name + " active=" + mr.gameObject.activeInHierarchy + " verts=" + mf.sharedMesh.vertexCount + " mats:");
            foreach (Material m in mr.sharedMaterials)
            {
                Texture mt = m == null ? null : m.GetTexture("_MainTex");
                sb.Append(" [" + (m == null ? "NULL" : m.name + "/" + (m.shader == null ? "NULL" : m.shader.name) + "/" + (mt == null ? "noTex" : mt.name)) + "]");
            }
            sb.AppendLine();
        }
        // QA: group every MeshRenderer by name and report what each group's mesh uv
        // and material texture actually hold, to identify objects that draw as
        // pale/magenta quads (uv or texture mismatch suspects).
        sb.AppendLine("== Renderer groups (name x count, mat, tex, cutoff, uv0->texel) ==");
        var groups = new System.Collections.Generic.Dictionary<string, int>();
        foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string key = mr.gameObject.name;
            int n;
            groups.TryGetValue(key, out n);
            groups[key] = n + 1;
        }
        int gListed = 0;
        foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (gListed++ >= 60) break;
            string key = mr.gameObject.name;
            if (groups[key] <= 0) continue;
            int first = groups[key];
            groups[key] = -first; // mark listed
            MeshFilter mf = mr.GetComponent<MeshFilter>();
            Material m = mr.sharedMaterials.Length > 0 ? mr.sharedMaterials[0] : null;
            Texture mt = m != null ? m.GetTexture("_MainTex") : null;
            Texture2D t2 = mt as Texture2D;
            sb.Append(string.Format("{0} x{1} enabled={2} mesh={3} mat={4} tex={5} cutoff={6}", key, first,
                mr.enabled, mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "?",
                m == null ? "NULL" : m.name, mt == null ? "noTex" : mt.name,
                m != null ? m.GetFloat("_Cutoff").ToString("0.###") : "?"));
            if (mf != null && mf.sharedMesh != null && mf.sharedMesh.vertexCount > 0 && t2 != null)
            {
                Vector2 u0 = mf.sharedMesh.uv[0];
                sb.Append(string.Format(" uv0=({0:0.###},{1:0.###})", u0.x, u0.y));
                try
                {
                    Color c0 = mf.sharedMesh.colors[0];
                    sb.Append(string.Format(" col0=({0:0.##},{1:0.##},{2:0.##},{3:0.##})", c0.r, c0.g, c0.b, c0.a));
                }
                catch (Exception) { sb.Append(" col0=?"); }
            }
            sb.AppendLine();
        }
        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            sb.AppendLine("== Camera " + cam.name + " pos=" + cam.transform.position + " fwd=" + cam.transform.forward + " ortho=" + cam.orthographic + " far=" + cam.farClipPlane + " main=" + (Camera.main == cam));
        }
        sb.AppendLine("== Fog/fps ==");
        sb.AppendLine("unscaledDeltaTime=" + Time.unscaledDeltaTime + " frameCount=" + Time.frameCount + " wallSeconds=" + CraftRuntime.WallSeconds());
        sb.AppendLine("RenderSettings.fog=" + RenderSettings.fog + " fogColor=" + RenderSettings.fogColor + " start=" + RenderSettings.fogStartDistance + " end=" + RenderSettings.fogEndDistance);
        int enR = 0, disR = 0;
        ChunkManager cm2 = AManager<ChunkManager>.getInstance();
        if (cm2 != null && cm2.chunkArray != null)
        {
            for (int x = 0; x < cm2.chunkArray.GetLength(0); x++)
            for (int y = 0; y < cm2.chunkArray.GetLength(1); y++)
            for (int z = 0; z < cm2.chunkArray.GetLength(2); z++)
            {
                ChunkData cd = cm2.chunkArray[x, y, z];
                if (cd == null || cd.chunkObj == null) continue;
                MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount == 0) continue;
                MeshRenderer mr = cd.chunkObj.GetComponent<MeshRenderer>();
                if (mr == null) continue;
                if (mr.enabled && cd.chunkObj.gameObject.activeInHierarchy) enR++; else disR++;
            }
        }
        sb.AppendLine("chunk renderers enabled=" + enR + " disabled=" + disR);
        // QA: where do the mesh UVs live? dump the first built chunk's vertices and
        // scan for renderers with a null material (magenta suspects).
        if (cm != null && cm.chunkArray != null)
        {
            int dumped = 0;
            for (int x = 0; x < cm.chunkArray.GetLength(0) && dumped < 2; x++)
            for (int y = 0; y < cm.chunkArray.GetLength(1) && dumped < 2; y++)
            for (int z = 0; z < cm.chunkArray.GetLength(2) && dumped < 2; z++)
            {
                ChunkData cd = cm.chunkArray[x, y, z];
                if (cd == null || cd.chunkObj == null) continue;
                MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount < 8) continue;
                Mesh mesh = mf.sharedMesh;
                if (mesh.name == "fullStoneMesh") continue;
                Vector3[] vs = mesh.vertices;
                Color[] cs = mesh.colors;
                sb.AppendLine("== chunk " + x + "," + y + "," + z + " mesh=" + mesh.name + " verts=" + mesh.vertexCount + " hasUV=" + (mesh.uv != null && mesh.uv.Length > 0));
                for (int v = 0; v < 4 && v < vs.Length; v++)
                    sb.AppendLine(string.Format("  v{0} pos={1} color={2} uv0={3}", v, vs[v], cs != null ? cs[v] : Color.black,
                        mesh.uv != null && mesh.uv.Length > v ? mesh.uv[v] : Vector2.zero));
                dumped++;
            }
        }
        // QA: which atlas tiles do the chunk cutout faces (decorations) sample, and
        // what colour sits there? Pale/magenta quads come from wrong cutout uv.
        if (cm != null && cm.chunkArray != null && tm != null && tm.mainTexture != null)
        {
         try
         {
            Texture2D atlas = tm.mainTexture;
            var tileStats = new System.Collections.Generic.Dictionary<string, int[]>();
            int trisSeen = 0;
            int trisUvZero = 0;
            int chunksScanned = 0;
            // true bad-uv signal: the cutout shader samples mesh.uv (vertex colour
            // is only a fallback), so count triangles whose uv centroid falls
            // outside every packed tile rect. Those faces used to draw the
            // uninitialized atlas background as grey quads; with the atlas cleared
            // to transparent (TextureManager.Awake) they draw nothing.
            var coveredCells = new System.Collections.Generic.HashSet<int>();
            foreach (var kv in tm.TextureMap)
            {
                int cx0 = Mathf.Clamp((int)(kv.Value.xMin * 128f), 0, 127);
                int cy0 = Mathf.Clamp((int)(kv.Value.yMin * 128f), 0, 127);
                int cx1 = Mathf.Clamp((int)(kv.Value.xMax * 128f - 0.001f), 0, 127);
                int cy1 = Mathf.Clamp((int)(kv.Value.yMax * 128f - 0.001f), 0, 127);
                for (int cx = cx0; cx <= cx1; cx++)
                {
                    for (int cy = cy0; cy <= cy1; cy++) { coveredCells.Add(cy * 128 + cx); }
                }
            }
            int trisUvOutside = 0;
            for (int x = 0; x < cm.chunkArray.GetLength(0) && chunksScanned < 100000; x++)
            for (int y = 0; y < cm.chunkArray.GetLength(1) && chunksScanned < 100000; y++)
            for (int z = 0; z < cm.chunkArray.GetLength(2) && chunksScanned < 100000; z++)
            {
                ChunkData cd = cm.chunkArray[x, y, z];
                if (cd == null || cd.chunkObj == null) continue;
                MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || mf.sharedMesh.subMeshCount < 3) continue;
                Mesh mesh = mf.sharedMesh;
                if (mesh.name == "fullStoneMesh") continue;
                int[] tris;
                try { tris = mesh.GetTriangles(2); } catch (Exception) { continue; }
                Color[] cs = mesh.colors;
                if (cs == null || tris == null || tris.Length == 0) continue;
                chunksScanned++;
                int printed = 0;
                for (int t = 0; t + 2 < tris.Length; t += 3)
                {
                    trisSeen++;
                    if (mesh.uv[tris[t]] == Vector2.zero && mesh.uv[tris[t + 1]] == Vector2.zero && mesh.uv[tris[t + 2]] == Vector2.zero) trisUvZero++;
                    Vector2 c0 = mesh.uv[tris[t]], c1 = mesh.uv[tris[t + 1]], c2 = mesh.uv[tris[t + 2]];
                    int ocx = Mathf.Clamp((int)((c0.x + c1.x + c2.x) / 3f * 128f), 0, 127);
                    int ocy = Mathf.Clamp((int)((c0.y + c1.y + c2.y) / 3f * 128f), 0, 127);
                    if (!coveredCells.Contains(ocy * 128 + ocx)) trisUvOutside++;
                    if (printed < 24)
                    {
                        printed++;
                        Vector2 uvp = mesh.uv[tris[t]];
                        Vector2 uvc = new Vector2(cs[tris[t]].r, cs[tris[t]].g);
                        int ax = Mathf.Clamp((int)(uvp.x * atlas.width), 0, atlas.width - 1);
                        int ay = Mathf.Clamp((int)(uvp.y * atlas.height), 0, atlas.height - 1);
                        Color cu = atlas.GetPixel(ax, ay);
                        int bx = Mathf.Clamp((int)(uvc.x * atlas.width), 0, atlas.width - 1);
                        int by = Mathf.Clamp((int)(uvc.y * atlas.height), 0, atlas.height - 1);
                        Color cc = atlas.GetPixel(bx, by);
                        sb.AppendLine(string.Format("  tri{0} uv=({1:0.####},{2:0.####})->({3},{4},{5},{6}) col=({7:0.####},{8:0.####})->({9},{10},{11},{12})",
                            trisSeen, uvp.x, uvp.y, (int)(cu.r * 255), (int)(cu.g * 255), (int)(cu.b * 255), (int)(cu.a * 255),
                            uvc.x, uvc.y, (int)(cc.r * 255), (int)(cc.g * 255), (int)(cc.b * 255), (int)(cc.a * 255)));
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        Vector2 uv = new Vector2(cs[tris[t + k]].r, cs[tris[t + k]].g);
                        int tx = Mathf.Clamp((int)(uv.x * 128f), 0, 127);
                        int ty = Mathf.Clamp((int)(uv.y * 128f), 0, 127);
                        int px = Mathf.Clamp((int)(uv.x * atlas.width), 0, atlas.width - 1);
                        int py = Mathf.Clamp((int)(uv.y * atlas.height), 0, atlas.height - 1);
                        Color c = atlas.GetPixel(px, py);
                        string cls;
                        if (c.r > 0.7f && c.b > 0.7f && c.g < 0.3f) cls = "magenta";
                        else if (Mathf.Abs(c.r - c.g) < 0.06f && Mathf.Abs(c.g - c.b) < 0.06f && c.r > 0.5f) cls = "palegrey";
                        else if (Mathf.Abs(c.r - c.g) < 0.06f && Mathf.Abs(c.g - c.b) < 0.06f) cls = "darkgrey";
                        else cls = "colored";
                        string key = cls + " tile(" + tx + "," + ty + ") rgb(" + ((int)(c.r * 255)) + "," + ((int)(c.g * 255)) + "," + ((int)(c.b * 255)) + "," + ((int)(c.a * 255)) + ")";
                        int[] slot;
                        if (!tileStats.TryGetValue(key, out slot)) { slot = new int[2]; tileStats[key] = slot; }
                        slot[0]++;
                        slot[1] = trisSeen;
                    }
                }
            }
            sb.AppendLine("== cutout face uv census (chunks=" + chunksScanned + " tris=" + trisSeen + " uvZero=" + trisUvZero + " uvOutsideTiles=" + trisUvOutside + ") ==");
            var pairs = new System.Collections.Generic.List<KeyValuePair<string, int[]>>();
            foreach (var kv in tileStats) pairs.Add(kv);
            pairs.Sort((a2, b2) => b2.Value[0].CompareTo(a2.Value[0]));
            for (int i = 0; i < pairs.Count && i < 15; i++)
                sb.AppendLine("  " + pairs[i].Key + " samples=" + pairs[i].Value[0]);
         }
         catch (Exception e) { sb.AppendLine("census failed: " + e.Message); }
        }
        int nullMat = 0;
        foreach (MeshRenderer mr in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            bool hasNull = false;
            foreach (Material m in mr.sharedMaterials) if (m == null) hasNull = true;
            if (!hasNull) continue;
            if (nullMat++ < 6) sb.AppendLine("null-material renderer: " + mr.gameObject.name + " mats=" + mr.sharedMaterials.Length + " enabled=" + mr.enabled);
        }
        sb.AppendLine("renderers with null material: " + nullMat);
        TextureManager tm3 = AManager<TextureManager>.getInstance();
        if (tm3 != null && tm3.mainTexture != null)
        {
            try
            {
                File.WriteAllBytes(Path.ChangeExtension(path, ".atlas.png"), tm3.mainTexture.EncodeToPNG());
                sb.AppendLine("atlas dump: " + Path.ChangeExtension(path, ".atlas.png"));
                int empty = 0;
                foreach (var kv in tm3.TextureMap)
                {
                    int cx = Mathf.Clamp((int)(((kv.Value.xMin + kv.Value.xMax) * 0.5f) * tm3.mainTexture.width), 0, tm3.mainTexture.width - 1);
                    int cy = Mathf.Clamp((int)(((kv.Value.yMin + kv.Value.yMax) * 0.5f) * tm3.mainTexture.height), 0, tm3.mainTexture.height - 1);
                    if (tm3.mainTexture.GetPixel(cx, cy).a == 0f)
                    {
                        if (empty < 40) sb.AppendLine("MAP-EMPTY " + kv.Key + " rect=" + kv.Value);
                        empty++;
                    }
                }
                sb.AppendLine("map entries with empty atlas center: " + empty + " / " + tm3.TextureMap.Count);
            }
            catch (Exception e) { sb.AppendLine("atlas dump failed: " + e.Message); }
        }
        WorldManager world = AManager<WorldManager>.getInstance();
        ControlPlayer cp = world != null && world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        if (cp != null) sb.AppendLine("== ControlPlayer pos=" + cp.transform.position);
        File.WriteAllText(path, sb.ToString());
        Debug.Log("CraftRuntime: diag written to " + path);
    }

    void Write(string path, List<Step> steps)
    {
        try
        {
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            Report report = new Report { steps = steps.ToArray() };
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log("CraftRuntime: self-test written to " + path);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }
}
