using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
//   --update-check <file.json>  run the GitHub release update check once, write the
//                            result (local/latest versions, asset, error), exit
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
        string updateCheck = null;
        string netHostSecs = null;
        string netJoinIp = null;
        string netJoinName = null;
        string netJoinSecs = null;
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--screenshot") shot = args[i + 1];
            else if (args[i] == "--self-test") selfTest = args[i + 1];
            else if (args[i] == "--full-test") fullTest = args[i + 1];
            else if (args[i] == "--update-check") updateCheck = args[i + 1];
            else if (args[i] == "--net-host") netHostSecs = args[i + 1];
            else if (args[i] == "--net-join")
            {
                netJoinIp = args[i + 1];
                netJoinName = args[i + 2];
                netJoinSecs = args[i + 3];
                i += 3;
            }
        }

        // A staged update from a previous run (UpdateManager): swap the folders and
        // relaunch through the same entry point; the relaunch finds no staging and
        // boots normally. Resolve the entry before the working directory moves below.
        TnsUpdate.LaunchCmd = Path.GetFullPath(args[0]);
        // The retry shim starts us as Game.real; relaunch through the shim when it
        // sits next to us (it adds the crash retry and the old-glibc compat loader).
        if (Path.GetFileName(TnsUpdate.LaunchCmd) == "Game.real")
        {
            string shim = Path.Combine(Path.GetDirectoryName(TnsUpdate.LaunchCmd), "Game");
            if (File.Exists(shim)) TnsUpdate.LaunchCmd = shim;
        }
        TnsUpdate.Pending pending = TnsUpdate.ApplyPending();
        if (pending != TnsUpdate.Pending.None)
        {
            if (pending == TnsUpdate.Pending.Swapped)
            {
                ProcessStartInfo psi = new ProcessStartInfo(TnsUpdate.LaunchCmd)
                {
                    WorkingDirectory = TnsUpdate.GameDir,
                    UseShellExecute = false
                };
                for (int i = 1; i < args.Length; i++) psi.ArgumentList.Add(args[i]);
                Process.Start(psi);
            }
            // External: the swap helper script relaunches us once we exit.
            Application.Quit();
            return;
        }

        if (shot == null && selfTest == null && fullTest == null && updateCheck == null && netHostSecs == null && netJoinIp == null)
        {
            // Normal launch: check GitHub Releases for an update in the background.
            GameObject upd = new GameObject("TnsUpdate");
            UnityEngine.Object.DontDestroyOnLoad(upd);
            upd.AddComponent<UpdateManager>();
            return;
        }

        // resolve relative output paths against the launcher's folder, before the
        // working-directory fix below would move it
        if (shot != null) shot = Path.GetFullPath(shot);
        if (selfTest != null) selfTest = Path.GetFullPath(selfTest);
        if (fullTest != null) fullTest = Path.GetFullPath(fullTest);
        if (updateCheck != null) updateCheck = Path.GetFullPath(updateCheck);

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
        if (netHostSecs != null) driver.StartCoroutine(driver.NetHost(float.Parse(netHostSecs)));
        if (netJoinIp != null) driver.StartCoroutine(driver.NetJoin(netJoinIp, netJoinName, float.Parse(netJoinSecs)));
        if (fullTest != null) driver.FullTest(fullTest);
        if (updateCheck != null) driver.UpdateCheck(updateCheck);
    }
}

public class CraftDriver : MonoBehaviour
{
    // v14 probe: map camera rendered into this RT and blitted over the map rect
    static RenderTexture s_mapRT;

    void OnGUI()
    {
        if (s_mapRT != null)
            GUI.DrawTexture(new Rect(Screen.width * 0.15f, Screen.height * 0.15f, Screen.width * 0.7f, Screen.height * 0.7f), s_mapRT);
    }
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

    // --- network two-box test drivers (used by the LAN/141 connection test) ---
    public IEnumerator NetHost(float secs)
    {
    	WorldManager world = null;
    	float boot = 0f;
    	while (boot < 60f && (world == null || AManager<GUIManager>.getInstance() == null))
    	{
    		yield return null;
    		boot += Time.unscaledDeltaTime;
    		world = AManager<WorldManager>.getInstance();
    	}
    	GUIManager gui = AManager<GUIManager>.getInstance();
    	world.settlementName = "nethost";
    	world.mapSize = "Small";
    	world.CreateNewGame("nethost", new Timber_and_Stone.Vector3i(8, 48, 8));
    	world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
    	gui.inStartMenu = false;
    	gui.inGame = true;
    	NetManager.Active.HostStart();
    	Debug.Log("NET-HOST started, listening on " + NetManager.Port);
    	float t = 0f;
    	float logT = 0f;
    	while (t < secs)
    	{
    		yield return null;
    		t += Time.unscaledDeltaTime;
    		if (t - logT >= 5f)
    		{
    			logT = t;
    			NetManager net = NetManager.Active;
    			int hostUnits = 0;
    			int guestUnits = 0;
    			if (world.factions[2] != null)
    			{
    				foreach (ALivingEntity u in world.factions[2].units) if (u.isAlive()) hostUnits++;
    			}
    			if (world.factions[7] != null)
    			{
    				foreach (ALivingEntity u in world.factions[7].units) if (u.isAlive()) guestUnits++;
    			}
    			Debug.Log("NET-HOST t=" + t.ToString("0") + " client=" + net.ClientConnected + " guestPlaced=" + net.GuestPlaced + " hostUnits=" + hostUnits + " guestUnits=" + guestUnits + " rel=" + DiplomacyManager.GetRel(0, 1) + " status=" + net.NetStatus);
    		}
    	}
    	NetManager end = NetManager.Active;
    	Debug.Log("NET-HOST done: client=" + end.ClientConnected + " guestPlaced=" + end.GuestPlaced);
    	Application.Quit();
    }

    public IEnumerator NetJoin(string ip, string name, float secs)
    {
    	float boot = 0f;
    	while (boot < 60f && AManager<WorldManager>.getInstance() == null)
    	{
    		yield return null;
    		boot += Time.unscaledDeltaTime;
    	}
    	NetManager.Active.ClientConnect(ip, name);
    	Debug.Log("NET-JOIN connecting to " + ip + ":" + NetManager.Port);
    	float t = 0f;
    	bool wagonSent = false;
    	float logT = 0f;
    	while (t < secs)
    	{
    		yield return null;
    		t += Time.unscaledDeltaTime;
    		NetManager net = NetManager.Active;
    		WorldManager wm = AManager<WorldManager>.getInstance();
    		if (!wagonSent && net != null && net.Mode == 2 && !net.GuestPlaced && wm != null && wm.factions[2] != null)
    		{
    			Vector3 target = new Vector3(5.6f, 0f, 25.6f);
    			Timber_and_Stone.Coordinate coord = Timber_and_Stone.Coordinate.FromWorld(target);
    			net.CommandWagon(target, coord.chunk, coord.block);
    			wagonSent = true;
    			Debug.Log("NET-JOIN wagon command sent at " + target);
    		}
    		if (t - logT >= 5f)
    		{
    			logT = t;
    			int guestUnits = 0;
    			if (wm != null && wm.factions[7] != null)
    			{
    				foreach (ALivingEntity u in wm.factions[7].units) if (u.isAlive()) guestUnits++;
    			}
    			int localSlot = (net != null) ? net.LocalSlot : 0;
    			Debug.Log("NET-JOIN t=" + t.ToString("0") + " mode=" + (net != null ? net.Mode : -1) + " guestPlaced=" + (net != null && net.GuestPlaced) + " guestUnits=" + guestUnits + " rel=" + DiplomacyManager.GetRel(localSlot, 1 - localSlot) + " status=" + (net != null ? net.NetStatus : "?"));
    		}
    	}
    	Debug.Log("NET-JOIN done guestPlaced=" + (NetManager.Active != null && NetManager.Active.GuestPlaced));
    	Application.Quit();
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

    // env TNS_FOCUS=<wolf|tree>[:yaw:pitch:dist]: debug knob — switches to the
    // free camera and parks it a few metres from the named thing (first wolf
    // renderer / first tree), so --screenshot can reproduce the user's
    // close-up angles (13.12 report: white sheets on animals, one-sided lit
    // cutouts). canControl=false stops Update from driving the rig back.
    IEnumerator FocusCo(string spec)
    {
        string[] parts = spec.Split(':');
        string what = parts[0];
        float yaw = parts.Length > 1 ? float.Parse(parts[1]) : 35f;
        float pitch = parts.Length > 2 ? float.Parse(parts[2]) : 30f;
        float dist = parts.Length > 3 ? float.Parse(parts[3]) : 8f;
        for (int i = 0; i < 30; i++) yield return null;
        ControlPlayer cp = AManager<WorldManager>.getInstance() != null && AManager<WorldManager>.getInstance().controllerObj != null ? AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>() : null;
        if (cp == null) { Debug.Log("TNS_FOCUS: no ControlPlayer"); yield break; }
        Vector3 target = Vector3.zero;
        bool found = false;
        if (what == "wolf")
        {
            foreach (Renderer rr in Resources.FindObjectsOfTypeAll<Renderer>())
            {
                if (rr.enabled && rr.gameObject.activeInHierarchy && rr.sharedMaterials.Length > 0 && rr.sharedMaterials[0] != null && rr.sharedMaterials[0].name.Contains("wolf"))
                {
                    target = rr.bounds.center;
                    found = true;
                    MeshFilter mf = rr.GetComponent<MeshFilter>();
                    Material mm = rr.sharedMaterials[0];
                    Mesh wm = mf != null ? mf.sharedMesh : null;
                    List<Vector2> wuvs = new List<Vector2>();
                    if (wm != null) wm.GetUVs(0, wuvs);
                    Debug.Log("TNS_FOCUS wolf mat=" + mm.name + " shader=" + (mm.shader != null ? mm.shader.name : "?")
                        + " verts=" + (wm != null ? wm.vertices.Length : -1) + " uvs=" + wuvs.Count
                        + " bounds=" + rr.bounds.size);
                    for (int q = 0; q < Mathf.Min(6, wuvs.Count); q++) Debug.Log("TNS_FOCUS wolf uv" + q + "=" + wuvs[q]);
                    Texture2D tt = mm.GetTexture("_MainTex") as Texture2D;
                    if (tt != null)
                    {
                        Debug.Log("TNS_FOCUS wolf tex " + tt.name + " " + tt.width + "x" + tt.height);
                        for (int qy = 0; qy < 4; qy++)
                        {
                            string row = "";
                            for (int qx = 0; qx < 4; qx++)
                            {
                                Color cp2 = tt.GetPixel(qx * (tt.width / 4), qy * (tt.height / 4));
                                row += " (" + cp2.r.ToString("0.##") + "," + cp2.g.ToString("0.##") + "," + cp2.b.ToString("0.##") + ")";
                            }
                            Debug.Log("TNS_FOCUS wolf tex row" + qy + row);
                        }
                    }
                    break;
                }
            }
        }
        else if (what == "tree")
        {
            TerrainObjectManager tom = AManager<TerrainObjectManager>.getInstance();
            if (tom != null)
            {
                foreach (TreeFlora tf in tom.treeObjects) { target = tf.transform.position + Vector3.up * 2f; found = true; break; }
            }
        }
        else if (what == "camp")
        {
            // prefer the placed campfire (non-origin template slots) so the
            // census and the frame center on the fire pool, not a unit
            ResourceManager rmC0 = AManager<ResourceManager>.getInstance();
            if (rmC0 != null && rmC0.buildObjects != null)
            {
                foreach (Transform tbC in rmC0.buildObjects)
                {
                    if (tbC == null || tbC.position == Vector3.zero) continue;
                    BuildStructure bsC = tbC.GetComponent<BuildStructure>();
                    if (bsC != null && bsC.name.Contains("CAMPFIRE")) { target = tbC.position + Vector3.up * 0.5f; found = true; break; }
                }
            }
            if (!found && cp.units != null && cp.units.Count > 0) { target = cp.units[0].transform.position; found = true; }
        }
        else if (what == "fire")
        {
            // the campfire, not a unit: night-light repros frame the fire pool
            ResourceManager rmF = AManager<ResourceManager>.getInstance();
            if (rmF != null && rmF.buildObjects != null)
            {
                foreach (Transform tbF in rmF.buildObjects)
                {
                    if (tbF == null) continue;
                    BuildStructure bsF = tbF.GetComponent<BuildStructure>();
                    if (bsF != null && bsF.name.Contains("CAMPFIRE")) { target = tbF.position + Vector3.up * 0.5f; found = true;
                        // loaded saves can leave the campfire GO (or a chunk parent)
                        // inactive, so Update/Campfire never runs: wake the chain
                        Transform paF = tbF;
                        while (paF != null) { if (!paF.gameObject.activeSelf) { paF.gameObject.SetActive(true); Debug.Log("TNS_FOCUS fire: woke " + paF.name); } paF = paF.parent; }
                        break; }
                }
            }
        }
        else if (what == "lamp")
        {
            // an already-enabled point light (the lamp post at night): the clean
            // test of whether the cutout legacy window picks point lights up
            foreach (Light ltL in Resources.FindObjectsOfTypeAll<Light>())
            {
                if (ltL.enabled && ltL.gameObject.activeInHierarchy && ltL.type == LightType.Point)
                {
                    target = ltL.transform.position;
                    found = true;
                    ltL.range = 12f;
                    System.Reflection.FieldInfo fiL = typeof(Light).GetField("lightmapBakeType");
                    Debug.Log("TNS_FOCUS lamp: range 12 @ " + target + " bakeField=" + (fiL != null ? fiL.Name : "null"));
                    if (fiL != null)
                    {
                        Debug.Log("TNS_FOCUS lamp: bake was " + fiL.GetValue(ltL));
                        fiL.SetValue(ltL, System.Enum.ToObject(fiL.FieldType, 0));
                        Debug.Log("TNS_FOCUS lamp: bake now " + fiL.GetValue(ltL));
                    }
                    RaycastHit hitL;
                    if (Physics.Raycast(ltL.transform.position, Vector3.down, out hitL, 60f))
                        Debug.Log("TNS_FOCUS lamp: ground below light y=" + hitL.point.y + " (light y=" + ltL.transform.position.y + ")");
                    ltL.transform.position += Vector3.up * 3f;
                    break;
                }
            }
        }
        if (!found) { Debug.Log("TNS_FOCUS: nothing found for " + what); yield break; }
        if (!cp.fullCameraControl) cp.SwitchCamera();
        cp.canControl = false;
        Camera cam = cp.fullCamera.GetComponent<Camera>();
        Vector3 dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        cam.transform.position = target - dir * dist;
        cam.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        Debug.Log("TNS_FOCUS " + what + " target=" + target + " cam=" + cam.transform.position);
        if (what == "fire" || what == "lamp")
        {
            // the drawn camera is the CP's RTSCamera (Update snaps a directly-set
            // camera back to the CP) — rig the control player at the fire instead
            cp.MoveToPosition(target);
            cp.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            cp.RTScamera.localPosition = new Vector3(0f, 4f, -6f);
            cp.RTScamera.localRotation = Quaternion.Euler(60f, 0f, 0f);
            int ltN = 0;
            foreach (Light ltA in Resources.FindObjectsOfTypeAll<Light>())
            {
                if (ltA != null && ltA.enabled && ltA.gameObject.activeInHierarchy && ltA.type == LightType.Point && ltN < 6)
                {
                    Debug.Log("TNS_FOCUS lit: " + ltA.transform.position + " r=" + ltA.range + " i=" + ltA.intensity);
                    ltN++;
                }
            }
            // what is on screen: raycast forward, +12 and +24 deg up
            foreach (float upD in new float[] { 0f, 12f, 24f })
            {
                Ray rc = new Ray(cp.RTScamera.transform.position, (Quaternion.Euler(upD, 0f, 0f) * cp.RTScamera.transform.forward).normalized);
                RaycastHit hitRc;
                Debug.Log("TNS_FOCUS ray +" + upD + ": " + (Physics.Raycast(rc, out hitRc, 300f) ? hitRc.collider.gameObject.name + " @" + hitRc.distance : "miss"));
            }
            // every camera in the scene: who draws what
            foreach (Camera camA in Resources.FindObjectsOfTypeAll<Camera>())
            {
                if (camA != null && camA.gameObject.activeInHierarchy)
                    Debug.Log("TNS_FOCUS cam: " + camA.name + " depth=" + camA.depth + " mask=" + camA.cullingMask + " rt=" + (camA.targetTexture != null ? camA.targetTexture.name : "screen") + " clear=" + camA.clearFlags);
            }
            // nearest cutout renderer to the lamp: shader + probe usage
            string renLname = "none";
            float bestD = 999f;
            foreach (Renderer renL in Resources.FindObjectsOfTypeAll<Renderer>())
            {
                if (renL == null || !renL.enabled || renL.gameObject.activeInHierarchy == false) continue;
                Shader shL = null;
                if (renL.sharedMaterial != null) shL = renL.sharedMaterial.shader;
                if (shL == null || shL.name != "Custom/ZCutout") continue;
                float dL = Vector3.Distance(renL.transform.position, target);
                if (dL < bestD) { bestD = dL; renLname = renL.name + " mat=" + renL.sharedMaterial.name + " probe=" + renL.lightProbeUsage + " layer=" + renL.gameObject.layer + " d=" + dL.ToString("F2"); }
            }
            Debug.Log("TNS_FOCUS cutout near target: " + renLname);
            Debug.Log("TNS_FOCUS fire rig: cp=" + cp.transform.position);
            // light truth: every enabled light + the distance from the object-
            // texture (cutout) renderers to the nearest enabled point light —
            // settles "why no point light in the cutout legacy window"
            Light near = null; float nearD = 1e9f;
            foreach (Light lt in Resources.FindObjectsOfTypeAll<Light>())
            {
                if (!lt.enabled || !lt.gameObject.activeInHierarchy) continue;
                Debug.Log("TNS_FOCUS fire light " + lt.name + " type=" + lt.type + " range=" + lt.range + " inten=" + lt.intensity + " @ " + lt.transform.position);
                if (lt.type == LightType.Point)
                {
                    float d = Vector3.Distance(lt.transform.position, target);
                    if (d < nearD) { nearD = d; near = lt; }
                }
            }
            Debug.Log("TNS_FOCUS fire nearest point light dist to fire target: " + nearD);
            // fork in the road: enable the campfire's light by hand and see
            // whether the cutout legacy window picks it up (G>0 in the debug
            // shader) or stays empty even with a live light in range
            foreach (BuildStructure bsT in Resources.FindObjectsOfTypeAll<BuildStructure>())
            {
                if (bsT == null || !bsT.name.Contains("CAMPFIRE")) continue;
                if (Vector3.Distance(bsT.transform.position, target) > 1.5f) continue;
                Light ltT = bsT.transform.Find("Point light") != null ? bsT.transform.Find("Point light").GetComponent<Light>() : null;
                if (ltT == null) { Debug.Log("TNS_FOCUS fire: no Point light child on " + bsT.name); continue; }
                Debug.Log("TNS_FOCUS fire pre: " + bsT.name + " enabled=" + ltT.enabled + " range=" + ltT.range + " fire=" + bsT.fire + " tag=" + bsT.tag + " compEnabled=" + bsT.enabled + " goActive=" + bsT.gameObject.activeInHierarchy + " updatable=" + bsT.isActiveAndEnabled);
                if (!bsT.gameObject.activeInHierarchy)
                {
                    bsT.gameObject.SetActive(true);
                    Debug.Log("TNS_FOCUS fire: activated " + bsT.name);
                }
                ltT.enabled = true;
                ltT.range = 12f;
                Debug.Log("TNS_FOCUS fire post: enabled=" + ltT.enabled + " range=" + ltT.range);
                break;
            }
            int cnt = 0;
            foreach (Renderer rrF in Resources.FindObjectsOfTypeAll<Renderer>())
            {
                if (!rrF.enabled || !rrF.gameObject.activeInHierarchy || cnt >= 6) continue;
                if (rrF.sharedMaterials.Length == 0 || rrF.sharedMaterials[0] == null) continue;
                if (!rrF.sharedMaterials[0].name.Contains("objecttextures")) continue;
                if (Vector3.Distance(rrF.bounds.center, target) > 15f) continue;
                cnt++;
                float dF = near != null ? Vector3.Distance(rrF.bounds.center, near.transform.position) : -1f;
                Debug.Log("TNS_FOCUS fire obj " + rrF.name + " @ " + rrF.bounds.center + " distToFire=" + dF);
            }
        }
        if (what == "camp")
        {
            ResourceManager rmC = AManager<ResourceManager>.getInstance();
            if (rmC != null && rmC.buildObjects != null)
            {
                foreach (Transform tb in rmC.buildObjects)
                {
                    if (tb == null) continue;
                    BuildStructure bs = tb.GetComponent<BuildStructure>();
                    if (bs != null) Debug.Log("TNS_FOCUS camp build " + bs.name + " @ " + tb.position);
                }
            }
            // name every renderer near the camp centre: the user's photo shows
            // white/black lumps there and the census alone does not say which
            // material draws them (13.12 picture-4/5).
            foreach (Renderer rr2 in Resources.FindObjectsOfTypeAll<Renderer>())
            {
                if (!rr2.enabled || !rr2.gameObject.activeInHierarchy) continue;
                if (Vector3.Distance(rr2.bounds.center, target) > 25f) continue;
                Material m2 = rr2.sharedMaterials.Length > 0 ? rr2.sharedMaterials[0] : null;
                Texture2D t2 = m2 != null ? m2.GetTexture("_MainTex") as Texture2D : null;
                SkinnedMeshRenderer sm2 = rr2.GetComponent<SkinnedMeshRenderer>();
                Debug.Log("TNS_FOCUS camp near " + rr2.name + " mat=" + (m2 != null ? m2.name : "?") + " tex=" + (t2 != null ? t2.name : "null")
                    + " skinned=" + (sm2 != null ? (sm2.sharedMesh != null ? sm2.sharedMesh.name : "nullmesh") : "-")
                    + " sz=" + rr2.bounds.size + " @ " + rr2.bounds.center);
            }
        }
    }

    IEnumerator ShootCo(string path)
    {
        // env TNS_NIGHT=1: start a game and jump to 22:30 first, so the captured
        // frame shows night lighting instead of the main menu. Normal launches
        // and the platform's menu screenshot are unaffected.
        if (Environment.GetEnvironmentVariable("TNS_NIGHT") == "1") yield return NightGameCo();
        // env TNS_LOAD=<file.tass.gz>: load a save over a fresh Small world and
        // frame it, so --screenshot reproduces a user's saved world (13.12 report:
        // white contours on objects in an old save). Census of every unit goes to
        // the log with its renderer/mesh/material, so one run names the culprit.
        string loadEnv = Environment.GetEnvironmentVariable("TNS_LOAD");
        if (!string.IsNullOrEmpty(loadEnv)) yield return LoadReproCo(loadEnv);
        // env TNS_WMAP=1: spawn a Small world and open the world map the way
        // "Choose Starting Location" does (CreateWorldMap + ShowMap(starting) +
        // View2D), plus 14 notification lines, so one --screenshot reproduces
        // GitHub issues #1 (2D map) and #2 (double notification scrollbar).
        if (Environment.GetEnvironmentVariable("TNS_WMAP") != null) yield return WorldMapCo();
        // TNS_NIGHT runs before TNS_LOAD, so the save's own clock wins the load;
        // re-apply night after it or the repro frame shows the save's daytime.
        if (Environment.GetEnvironmentVariable("TNS_NIGHT") == "1" && !string.IsNullOrEmpty(loadEnv))
        {
            TimeManager tmSh = AManager<TimeManager>.getInstance();
            if (tmSh != null) { tmSh.time = 22f; tmSh.hour = 22; }
        }
        string focusEnv = Environment.GetEnvironmentVariable("TNS_FOCUS");
        if (!string.IsNullOrEmpty(focusEnv)) yield return FocusCo(focusEnv);
        for (int i = 0; i < 120; i++) yield return null;
        // TNS_PATCH=scan (or "x,y;x,y"): raycast through the magenta ground patch
        // (self-located in the captured frame, since camera framing shifts between
        // runs) and log the 3 nearest mesh hits: object, materials, submesh and
        // the triangle's uv / vertex colour
        string patchEnv = Environment.GetEnvironmentVariable("TNS_PATCH");
        if (!string.IsNullOrEmpty(patchEnv))
        {
            ControlPlayer cpP = AManager<WorldManager>.getInstance() != null && AManager<WorldManager>.getInstance().controllerObj != null ? AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>() : null;
            Camera camP = cpP != null && cpP.fullCamera != null ? cpP.fullCamera.GetComponentInChildren<Camera>() : Camera.main;
            List<Vector2> ptsP = new List<Vector2>();
            if (patchEnv == "scan")
            {
                Texture2D capS = ScreenCapture.CaptureScreenshotAsTexture();
                Color[] pc = capS.GetPixels();
                int sw = capS.width, sh = capS.height;
                Dictionary<long, Vector2> buck = new Dictionary<long, Vector2>();
                for (int y = 8; y < sh - 8; y += 4)
                {
                    for (int x = 8; x < sw - 8; x += 4)
                    {
                        Color c = pc[y * sw + x];
                        Color c2 = pc[(y + 4) * sw + x + 4];
                        if (c.r > 0.2f && c.g < 0.18f && c.b > 0.18f && c.r > c.g + 0.08f && c.b > c.g + 0.08f
                            && c2.r > 0.2f && c2.g < 0.18f && c2.b > 0.18f)
                        {
                            long key = (long)(x / 96) * 10000 + y / 96;
                            if (!buck.ContainsKey(key)) buck[key] = new Vector2(x, sh - 1 - y);
                        }
                    }
                }
                Destroy(capS);
                foreach (Vector2 v in buck.Values) { ptsP.Add(v); if (ptsP.Count >= 4) break; }
                ptsP.Add(new Vector2(sw / 2f, sh / 2f));
            }
            else
            {
                foreach (string pair in patchEnv.Split(';'))
                {
                    string[] xy = pair.Split(',');
                    if (xy.Length >= 2) ptsP.Add(new Vector2(float.Parse(xy[0].Trim()), float.Parse(xy[1].Trim())));
                }
            }
            Debug.Log("TNS_PATCH cam=" + (camP != null ? camP.name + " @" + camP.transform.position : "none") + " pts=" + ptsP.Count);
            TextureManager tmP = AManager<TextureManager>.getInstance();
            Material[] cmM = AManager<ChunkManager>.getInstance() != null ? AManager<ChunkManager>.getInstance().materials : null;
            Debug.Log("TNS_PATCH tm inst=" + (tmP != null) + " mtex=" + (tmP != null && tmP.mainTexture != null));
            if (cmM != null && cmM[0] != null)
            {
                Texture2D t1 = cmM[0].GetTexture("_MainTex") as Texture2D;
                Texture2D t0 = tmP != null ? tmP.mainTexture : null;
                try
                {
                    Debug.Log("TNS_PATCH tex mat0 id=" + (t1 != null ? t1.GetEntityId().ToString() : "NULL") + " same=" + (t1 == t0) + " px(32,0)=" + (t1 != null ? t1.GetPixel(32, 0).ToString() : "-") + " px(129,0)=" + (t1 != null ? t1.GetPixel(129, 0).ToString() : "-") + " px(16,16)=" + (t1 != null ? t1.GetPixel(16, 16).ToString() : "-"));
                    if (t0 != null) Debug.Log("TNS_PATCH tex tm id=" + t0.GetEntityId() + " px(32,0)=" + t0.GetPixel(32, 0) + " px(129,0)=" + t0.GetPixel(129, 0) + " px(16,16)=" + t0.GetPixel(16, 16) + " px(0,0)=" + t0.GetPixel(0, 0));
                }
                catch (Exception eP) { Debug.Log("TNS_PATCH tex err " + eP.Message); }
            }
            foreach (Vector2 pt in ptsP)
            {
                if (camP == null) break;
                Ray rayP = camP.ScreenPointToRay(new Vector3(pt.x, pt.y, 0f));
                float[] d3 = new float[3];
                UnityEngine.MeshFilter[] f3 = new UnityEngine.MeshFilter[3];
                int[] t3 = new int[3];
                foreach (UnityEngine.MeshFilter mf0 in FindObjectsByType<UnityEngine.MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    UnityEngine.Mesh mesh0 = mf0.mesh;
                    if (mesh0 == null) continue;
                    Vector3 lo = mf0.transform.InverseTransformPoint(rayP.origin);
                    Vector3 dir = mf0.transform.InverseTransformDirection(rayP.direction);
                    if (!mesh0.bounds.IntersectRay(new Ray(lo, dir))) continue;
                    Vector3[] vs = mesh0.vertices;
                    int[] ts = mesh0.triangles;
                    for (int t = 0; t < ts.Length; t += 3)
                    {
                        Vector3 a = vs[ts[t]], b = vs[ts[t + 1]], c = vs[ts[t + 2]];
                        Vector3 e1 = b - a, e2 = c - a;
                        Vector3 pv = Vector3.Cross(dir, e2);
                        float det = Vector3.Dot(e1, pv);
                        if (Mathf.Abs(det) < 1e-9f) continue;
                        Vector3 tv = lo - a;
                        float u = Vector3.Dot(tv, pv) / det;
                        if (u < 0f || u > 1f) continue;
                        Vector3 qv = Vector3.Cross(tv, e1);
                        float v = Vector3.Dot(dir, qv) / det;
                        if (v < 0f || u + v > 1f) continue;
                        float tt = Vector3.Dot(e2, qv) / det;
                        if (tt <= 0.01f) continue;
                        int slot = -1;
                        for (int s = 0; s < 3; s++) if (f3[s] == null || d3[s] > tt) { slot = s; break; }
                        if (slot >= 0) { d3[slot] = tt; f3[slot] = mf0; t3[slot] = t / 3; }
                    }
                }
                for (int k = 0; k < 3; k++)
                {
                    UnityEngine.MeshFilter mf1 = f3[k];
                    if (mf1 == null) continue;
                    UnityEngine.MeshRenderer mr1 = mf1.GetComponent<UnityEngine.MeshRenderer>();
                    string mats = "-";
                    if (mr1 != null)
                    {
                        mats = "";
                        foreach (Material m in mr1.sharedMaterials) mats += (m != null ? m.name : "NULL") + "/";
                    }
                    Mesh meshP2 = mf1.mesh;
                    int li2 = t3[k], sub2 = -1;
                    for (int s = 0; s < meshP2.subMeshCount; s++)
                    {
                        int trisS = meshP2.GetTriangles(s).Length / 3;
                        if (li2 < trisS) { sub2 = s; break; }
                        li2 -= trisS;
                    }
                    string tri3 = sub2 >= 0 ? "sub" + sub2 : "sub?";
                    int[] subArr = sub2 >= 0 ? meshP2.GetTriangles(sub2) : meshP2.triangles;
                    UnityEngine.Mesh shM = mf1.sharedMesh;
                    Debug.Log("TNS_PATCH inst==" + (mf1.mesh == shM) + " instVerts=" + meshP2.vertexCount + " shVerts=" + (shM != null ? shM.vertexCount.ToString() : "-"));
                    for (int q = 0; q < 3; q++)
                    {
                        int vi = subArr[li2 * 3 + q];
                        Vector2 uv2 = (meshP2.uv != null && meshP2.uv.Length > vi) ? meshP2.uv[vi] : Vector2.zero;
                        Color vc2 = (meshP2.colors != null && meshP2.colors.Length > vi) ? meshP2.colors[vi] : Color.black;
                        Color sc2 = (shM != null && shM.colors != null && shM.colors.Length > vi) ? shM.colors[vi] : Color.black;
                        tri3 += " (" + meshP2.vertices[vi] + " uv=" + uv2 + " col=" + vc2 + " shcol=" + sc2 + ")";
                    }
                    Debug.Log("TNS_PATCH px=(" + pt.x + "," + pt.y + ") k" + k + " d=" + d3[k].ToString("F2") + " obj=" + mf1.name + " mats=" + mats + " " + tri3);
                }
            }
        }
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

    // env TNS_NIGHT=1: start a Small game the way "New Game" does and jump the
    // clock to 22:30, so --screenshot captures night lighting instead of the menu.
    IEnumerator NightGameCo()
    {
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
        if (gui == null || world == null) yield break;
        for (int i = 0; i < 30; i++) yield return null;
        try
        {
            world.settlementName = "nightshot";
            world.mapSize = "Small";
            world.CreateNewGame("nightshot", new Timber_and_Stone.Vector3i(8, 48, 8));
            world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
            gui.inStartMenu = false;
            gui.inGame = true;
            MapManager map = AManager<MapManager>.getInstance();
            if (map != null) map.Free();
        }
        catch (Exception e) { Debug.LogException(e); }
        ControlPlayer cp = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        float sw = 0f;
        while (sw < 120f && (cp == null || cp.units.Count == 0))
        {
            yield return null;
            sw += Time.unscaledDeltaTime;
        }
        // centre the camera rig on the map: the wagon position NewWorldStuff got
        // above is a corner, and the shot would show the void past the edge.
        // MoveToPosition is the game's own move: it snaps the rig to the terrain.
        if (cp != null)
        {
            try { cp.MoveToPosition(new Vector3(0f, 0f, 0f)); }
            catch (Exception e) { Debug.LogException(e); }
            for (int i = 0; i < 10; i++) yield return null;
        }
        TimeManager tmm = AManager<TimeManager>.getInstance();
        if (tmm != null) { tmm.time = 22.5f; tmm.hour = 22; }
        for (int i = 0; i < 90; i++) yield return null;
    }

    IEnumerator WorldMapCo()
    {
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
        if (gui == null || world == null) yield break;
        for (int i = 0; i < 30; i++) yield return null;
        try
        {
            world.settlementName = "wmap";
            world.mapSize = "Small";
            world.CreateNewGame("wmap", new Timber_and_Stone.Vector3i(8, 48, 8));
            world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
            gui.inStartMenu = false;
            gui.inGame = true;
            MapManager map = AManager<MapManager>.getInstance();
            map.CreateWorldMap();
            map.ShowMap(0.15f, 0.15f, 0.7f, 0.7f, true);
            map.View2D();
            for (int i = 0; i < 14; i++) gui.AddTextLine("Notification line " + i, null, notification: false);
            MapManager mmD = AManager<MapManager>.getInstance();
            Camera camD = mmD.mapCamera.GetComponent<Camera>();
            Debug.Log("TNS_WMAP cam ortho=" + camD.orthographic + " size=" + camD.orthographicSize + " pos=" + mmD.mapCamera.transform.position + " rot=" + mmD.mapCamera.transform.eulerAngles);
            Material cmD = mmD.colorMaterial;
            Texture2D t2D = cmD != null ? cmD.mainTexture as Texture2D : null;
            Debug.Log("TNS_WMAP mat=" + (cmD != null ? cmD.name : "null") + " shader=" + (cmD != null && cmD.shader != null ? cmD.shader.name : "?")
                + " tex=" + (t2D != null ? t2D.name + " " + t2D.width + "x" + t2D.height : "null")
                + " px128=" + (t2D != null && t2D.isReadable ? t2D.GetPixel(128, 128).ToString() : "?")
                + " sameAsMat=" + (cmD != null ? cmD.GetTexture("_MainTex") == t2D : false));
            Texture2D tD = mmD.texture;
            Debug.Log("TNS_WMAP tex256 px128=" + (tD != null && tD.isReadable ? tD.GetPixel(128, 128).ToString() : "?"));
            Camera mainD = Camera.main;
            Debug.Log("TNS_WMAP camrect=" + camD.rect + " depth=" + camD.depth + " cull=" + camD.cullingMask + " clear=" + camD.clearFlags + " bg=" + camD.backgroundColor
                + " | main en=" + (mainD != null) + " depth=" + (mainD != null ? mainD.depth : -1) + " ortho=" + (mainD != null ? mainD.orthographic.ToString() : "?")
                + " size=" + (mainD != null ? mainD.orthographicSize.ToString() : "?") + " cull=" + (mainD != null ? mainD.cullingMask.ToString() : "?"));
            Debug.Log("TNS_WMAP layers mapMesh0=" + mmD.mapMesh[0].gameObject.layer + " mapCamGO=" + mmD.mapCamera.gameObject.layer);
            Debug.Log("TNS_WMAP mapCam children=" + mmD.mapCamera.transform.childCount + " parent=" + mmD.mapCamera.transform.parent);
            GUIManager guiD = AManager<GUIManager>.getInstance();
            Texture2D wbgD = guiD.windowStyle != null && guiD.windowStyle.normal.background != null ? guiD.windowStyle.normal.background as Texture2D : null;
            Debug.Log("TNS_WMAP gui startMenu=" + guiD.startMenu + " windowStyleBG=" + (wbgD != null ? wbgD.name + " " + wbgD.width + "x" + wbgD.height : "null") + " windowBG=" + (guiD.windowBG != null ? guiD.windowBG.name + " " + guiD.windowBG.width + "x" + guiD.windowBG.height : "null"));
            Renderer[] allD = FindObjectsOfType<Renderer>();
            int nearD = 0;
            for (int a = 0; a < allD.Length && nearD < 40; a++)
            {
                if (allD[a].bounds.Contains(new Vector3(1000f, 0f, 0f)))
                {
                    Debug.Log("TNS_WMAP near " + allD[a].gameObject.name + " layer=" + allD[a].gameObject.layer + " en=" + allD[a].enabled
                        + " mat=" + (allD[a].sharedMaterial != null ? allD[a].sharedMaterial.name : "?")
                        + " bsize=" + allD[a].bounds.size + " bctr=" + allD[a].bounds.center);
                    nearD++;
                }
            }
            MeshFilter mf0 = mmD.mapMesh[0].GetComponent<MeshFilter>();
            if (mf0.sharedMesh != null && mf0.sharedMesh.vertexCount > 4 && mf0.sharedMesh.uv != null && mf0.sharedMesh.uv.Length > 1 && mf0.sharedMesh.colors != null && mf0.sharedMesh.colors.Length > 0)
            {
                Debug.Log("TNS_WMAP mesh0 uv0=" + mf0.sharedMesh.uv[0] + " uv1=" + mf0.sharedMesh.uv[1] + " col0=" + mf0.sharedMesh.colors[0] + " vert0=" + mf0.sharedMesh.vertices[0]);
            }
            // issue #1 discriminators: "2" = sample the filled 256 texture directly
            // (skips ScaleTexture), "3" = re-Apply texture2 (GPU-upload desync check).
            string wmapV = Environment.GetEnvironmentVariable("TNS_WMAP");
            if (wmapV == "2") { mmD.colorMaterial.mainTexture = mmD.texture; Debug.Log("TNS_WMAP variant 2: mainTexture=texture256"); }
            if (wmapV == "3") { mmD.texture2.Apply(); mmD.colorMaterial.mainTexture = mmD.texture2; Debug.Log("TNS_WMAP variant 3: texture2 re-Apply"); }
            if (wmapV == "4") { camD.enabled = false; Debug.Log("TNS_WMAP variant 4: mapCamera off"); }
            // #1 discriminators round 2: gray survives a texture swap, so split
            // the draw path: 5 = re-instance the renderer materials, 7 = instance
            // + the 256 source texture, 6 = mapMesh renderers off (gray stays =>
            // it is the camera clear, gray goes => the mesh draws the gray).
            if (wmapV == "5" || wmapV == "7")
            {
                for (int q = 0; q < mmD.mapMesh.Length; q++)
                    mmD.mapMesh[q].GetComponent<Renderer>().material = mmD.colorMaterial;
                Debug.Log("TNS_WMAP variant 5: renderer materials re-instanced");
            }
            if (wmapV == "7") { mmD.colorMaterial.mainTexture = mmD.texture; Debug.Log("TNS_WMAP variant 7: instance + 256 tex"); }
            if (wmapV == "6")
            {
                for (int q = 0; q < mmD.mapMesh.Length; q++)
                    mmD.mapMesh[q].GetComponent<Renderer>().enabled = false;
                Debug.Log("TNS_WMAP variant 6: mapMesh renderers off");
            }
            // #1 discriminators round 3: gray survives mesh-off AND camera-off,
            // so it is neither the map mesh nor the map camera: 8 = GUIManager
            // off (gray goes => an IMGUI draw), 9 = every PickPlane cube hidden
            // (gray goes => a stray 3D cube drawn by the main camera).
            if (wmapV == "8") { gui.enabled = false; Debug.Log("TNS_WMAP variant 8: GUIManager off"); }
            if (wmapV == "9")
            {
                foreach (var t in GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                    if (t.tag == "PickPlane") { t.gameObject.SetActive(false); Debug.Log("TNS_WMAP variant 9: hid " + t.name); }
            }
            if (wmapV == "10") { camD.clearFlags = CameraClearFlags.Nothing; Debug.Log("TNS_WMAP variant 10: mapCamera clear=Nothing"); }
            if (wmapV == "13") { camD.backgroundColor = Color.green; Debug.Log("TNS_WMAP variant 13: clear bg=green"); }
            if (wmapV == "14") { camD.depth = 2; Debug.Log("TNS_WMAP variant 14: mapCamera depth=2"); }
            if (wmapV == "15" || wmapV == "16")
            {
                Shader sD = wmapV == "15" ? Shader.Find("Unlit/Color") : null;
                Debug.Log("TNS_WMAP variant 15: unlit shader=" + (sD != null ? sD.name : "NULL"));
                if (sD != null)
                    for (int q = 0; q < mmD.mapMesh.Length; q++)
                    {
                        Material mD = new Material(sD); mD.color = Color.red;
                        mmD.mapMesh[q].GetComponent<Renderer>().material = mD;
                    }
            }
            if (wmapV == "16" || wmapV == "17")
            {
                foreach (var lD in FindObjectsOfType<Light>())
                    if (lD.type == LightType.Directional) { lD.enabled = true; Debug.Log("TNS_WMAP variant 17: sun " + lD.name + " back on"); }
            }
            if (wmapV == "21")
            {
                MeshFilter mfP = mmD.mapMesh[3].GetComponent<MeshFilter>();
                Renderer rP = mmD.mapMesh[3].GetComponent<Renderer>();
                Mesh mshP = mfP.sharedMesh;
                Debug.Log("TNS_WMAP v21 submesh=" + mshP.subMeshCount + " mats=" + rP.materials.Length + " vc=" + mshP.vertexCount);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    int idx2 = (int)(mshP.vertexCount / 2) + i2 * 17;
                    Vector2 uvP = mshP.uv[idx2];
                    Debug.Log("TNS_WMAP v21 uv[" + idx2 + "]=" + uvP + " t2=" + (t2D != null ? t2D.GetPixel(Mathf.Clamp((int)(uvP.x * t2D.width), 0, t2D.width - 1), Mathf.Clamp((int)(uvP.y * t2D.height), 0, t2D.height - 1)).ToString() : "?")
                        + " t256=" + (tD != null ? tD.GetPixel(Mathf.Clamp((int)(uvP.x * tD.width), 0, tD.width - 1), Mathf.Clamp((int)(uvP.y * tD.height), 0, tD.height - 1)).ToString() : "?"));
                }
            }
            if (wmapV == "22")
            {
                Texture2D tN = new Texture2D(t2D.width, t2D.height, TextureFormat.RGBA32, false);
                tN.SetPixels(t2D.GetPixels());
                tN.Apply();
                mmD.colorMaterial.mainTexture = tN;
                Debug.Log("TNS_WMAP v22: fresh RGBA32 nomip texture assigned, fmt=" + t2D.format);
            }
            if (wmapV == "23")
            {
                Shader uD = Shader.Find("Custom/Unlit Vertex Colored");
                Debug.Log("TNS_WMAP v23: unlit shader=" + (uD != null ? uD.name : "NULL"));
                if (uD != null) { mmD.colorMaterial.shader = uD; mmD.colorMaterial.mainTexture = t2D; }
            }
            // #1 discriminators round 4 (gray survives mesh-off, clear-Nothing):
            // it is an IMGUI window box at the map rect: 11 = leave the New5 menu
            // state, 12 = drop the windowStyle background texture.
            if (wmapV == "11") { guiD.startMenu = ""; Debug.Log("TNS_WMAP variant 11: startMenu cleared"); }
            if (wmapV == "12") { guiD.windowStyle.normal.background = null; Debug.Log("TNS_WMAP variant 12: windowStyle bg null"); }
            // #1 discriminators round 5: gray survives mesh-off, GUIManager-off,
            // PickPlane-hide and clear-Nothing => suspect the sub-rect viewport
            // itself under D3D11. 13 = mapCamera full-screen rect, 14 = render the
            // map camera into a RenderTexture and blit it with GUI.DrawTexture.
            if (wmapV == "13") { camD.rect = new Rect(0f, 0f, 1f, 1f); Debug.Log("TNS_WMAP variant 13: mapCamera rect full"); }
            if (wmapV == "14")
            {
                int rwD = (int)(Screen.width * 0.7f), rhD = (int)(Screen.height * 0.7f);
                RenderTexture rtD = new RenderTexture(rwD, rhD, 16, RenderTextureFormat.ARGB32);
                camD.targetTexture = rtD;
                camD.rect = new Rect(0f, 0f, 1f, 1f);
                s_mapRT = rtD;
                Debug.Log("TNS_WMAP variant 14: mapRT " + rwD + "x" + rhD);
            }
            // #1 discriminators round 6: the grey survives every draw-path toggle,
            // so test the camera STACK: 18 = main camera off, 19 = map camera
            // renders before main (depth -1), 20 = after main (depth +2).
            if (wmapV == "18") { mainD.enabled = false; Debug.Log("TNS_WMAP variant 18: main camera off"); }
            if (wmapV == "19") { camD.depth = -1f; Debug.Log("TNS_WMAP variant 19: mapCamera depth -1"); }
            if (wmapV == "20") { camD.depth = 2f; Debug.Log("TNS_WMAP variant 20: mapCamera depth 2"); }
            // #1 discriminators round 7: v19 proved the grey tile (a) and v14's
            // grey RT content proved mesh shading (b); 21 = RT blit + lightmap
            // off on the map renderers, 22 = RT blit + directional light back on.
            if (wmapV == "21" || wmapV == "22")
            {
                int rwE = (int)(Screen.width * 0.7f), rhE = (int)(Screen.height * 0.7f);
                RenderTexture rtE = new RenderTexture(rwE, rhE, 16, RenderTextureFormat.ARGB32);
                camD.targetTexture = rtE;
                camD.rect = new Rect(0f, 0f, 1f, 1f);
                s_mapRT = rtE;
                Debug.Log("TNS_WMAP variant " + wmapV + ": mapRT " + rwE + "x" + rhE);
            }
            if (wmapV == "21")
            {
                for (int q = 0; q < mmD.mapMesh.Length; q++)
                {
                    Renderer rE = mmD.mapMesh[q].GetComponent<Renderer>();
                    rE.lightmapIndex = -1;
                    rE.lightmapScaleOffset = Vector4.zero;
                    rE.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                    rE.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                }
                Debug.Log("TNS_WMAP variant 21: lightmap off on mapMesh");
            }
            if (wmapV == "22")
            {
                foreach (var lE in FindObjectsOfType<Light>())
                    if (lE.type == LightType.Directional) { lE.enabled = true; Debug.Log("TNS_WMAP variant 22: sun " + lE.name + " back on"); }
            }
            // #1 discriminators round 8: is the grey inside the RT (mesh shading)
            // or is the blit never drawn? 24 = RT + mapMesh off + ReadPixels
            // center, 25 = same with mesh on.
            if (wmapV == "25")
            {
                int rwF = (int)(Screen.width * 0.7f), rhF = (int)(Screen.height * 0.7f);
                RenderTexture rtF = new RenderTexture(rwF, rhF, 16, RenderTextureFormat.ARGB32);
                camD.targetTexture = rtF;
                camD.rect = new Rect(0f, 0f, 1f, 1f);
                s_mapRT = rtF;
                StartCoroutine(RtProbeCo(rtF, wmapV));
                Debug.Log("TNS_WMAP variant " + wmapV + ": mapRT " + rwF + "x" + rhF);
            }
            // #1 discriminators round 9: v13 proved the mesh itself shades grey
            // under D3D11 (runtime SetPixels texture never uploads right).
            // 26 = RT + Apply(true,true) every frame x30, 27 = RT + one
            // Apply(true,true); the RT path kills the sub-rect tile so the frame
            // shows the mesh's own shading.
            if (wmapV == "26" || wmapV == "27")
            {
                int rwG = (int)(Screen.width * 0.7f), rhG = (int)(Screen.height * 0.7f);
                RenderTexture rtG = new RenderTexture(rwG, rhG, 16, RenderTextureFormat.ARGB32);
                camD.targetTexture = rtG;
                camD.rect = new Rect(0f, 0f, 1f, 1f);
                s_mapRT = rtG;
                if (wmapV == "26") StartCoroutine(ReapplyCo(30));
                else { mmD.texture2.Apply(true, true); Debug.Log("TNS_WMAP variant 27: single Apply(true,true)"); }
                Debug.Log("TNS_WMAP variant " + wmapV + ": mapRT " + rwG + "x" + rhG);
            }
            // #1 round 10: full vertex-array census (uvs/colors past index 1),
            // plus a GPU readback of texture2 itself (Blit->RT->ReadPixels) to
            // split "texture upload broken on D3D11" from "mesh data broken".
            if (wmapV == "28")
            {
                for (int q = 0; q < mmD.mapMesh.Length && q < 3; q++)
                {
                    Mesh m2 = mmD.mapMesh[q].GetComponent<Mesh>();
                    Vector2[] uv2 = m2.uv; Color[] cl2 = m2.colors;
                    Debug.Log("TNS_WMAP v28 mesh" + q + " n=" + m2.vertexCount
                        + " uv[100]=" + uv2[Mathf.Min(100, uv2.Length - 1)]
                        + " uv[1000]=" + uv2[Mathf.Min(1000, uv2.Length - 1)]
                        + " uv[last]=" + uv2[uv2.Length - 1]
                        + " col[1]=" + cl2[1] + " col[100]=" + cl2[Mathf.Min(100, cl2.Length - 1)]
                        + " col[last]=" + cl2[cl2.Length - 1]);
                }
                StartCoroutine(TexGpuCo(mmD.texture2));
            }
            for (int q = 0; q < mmD.mapMesh.Length && q < 25; q++)
            {
                Renderer rD = mmD.mapMesh[q].GetComponent<Renderer>();
                MeshFilter mfD = mmD.mapMesh[q].GetComponent<MeshFilter>();
                Debug.Log("TNS_WMAP mesh" + q + " en=" + rD.enabled + " bsize=" + rD.bounds.size + " mat=" + (rD.sharedMaterial != null ? rD.sharedMaterial.name : "?")
                    + " verts=" + (mfD.sharedMesh != null ? mfD.sharedMesh.vertexCount : -1) + " pos=" + mmD.mapMesh[q].transform.position);
            }
        }
        catch (Exception e) { Debug.LogException(e); }
        for (int i = 0; i < 90; i++) yield return null;
    }

    // #1 round 8: read one center pixel back out of the map camera's RT to tell
    // "mesh shades grey inside the RT" from "the blit never draws".
    IEnumerator RtProbeCo(RenderTexture rtF, string wmapV)
    {
        for (int i = 0; i < 30; i++) yield return null;
        Texture2D px = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rtF;
        px.ReadPixels(new Rect(rtF.width / 2, rtF.height / 2, 1, 1), 0, 0);
        px.Apply();
        RenderTexture.active = prev;
        Debug.Log("TNS_WMAP v" + wmapV + " rtCenter=" + px.GetPixel(0, 0));
        Destroy(px);
    }

    // #1 round 10: Blit texture2 into an RT and ReadPixels the center: colored
    // readback = upload fine (mesh data is the culprit), grey/white = upload dead.
    IEnumerator TexGpuCo(Texture2D texG)
    {
        for (int i = 0; i < 10; i++) yield return null;
        RenderTexture rtH = new RenderTexture(64, 64, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(texG, rtH);
        Texture2D pxH = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rtH;
        pxH.ReadPixels(new Rect(32, 32, 1, 1), 0, 0);
        pxH.Apply();
        RenderTexture.active = prev;
        Debug.Log("TNS_WMAP v28 texGpuCenter=" + pxH.GetPixel(0, 0));
        Destroy(pxH);
        Destroy(rtH);
    }

    // #1 round 9: re-Apply the map texture every frame; if the grey lifts, the
    // D3D11 upload of a runtime SetPixels texture needs the extra push.
    IEnumerator ReapplyCo(int frames)
    {
        MapManager mmG = AManager<MapManager>.getInstance();
        for (int i = 0; i < frames; i++)
        {
            mmG.texture2.Apply(true, true);
            yield return null;
        }
        Debug.Log("TNS_WMAP reapply x" + frames + " done");
    }

    // env TNS_LOAD=<file.tass.gz>: a saved world (the user's old save) loaded over
    // a fresh Small world, like the menu's Load Game, then framed by the game's
    // own LoadCamera. Logs a per-unit census (type, name, position, renderer,
    // mesh, material, main texture) so one --screenshot run both reproduces the
    // frame and names whatever draws white on it.
    IEnumerator LoadReproCo(string file)
    {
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
        if (gui == null || world == null) { Debug.Log("TNS_LOAD: managers missing"); yield break; }
        for (int i = 0; i < 30; i++) yield return null;
        ControlPlayer cp = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        try
        {
            world.settlementName = "repro";
            world.mapSize = "Small";
            world.CreateNewGame("repro", new Timber_and_Stone.Vector3i(8, 48, 8));
            world.NewWorldStuff(new Vector3(25.6f, 0f, 25.6f));
            gui.inStartMenu = false;
            gui.inGame = true;
            MapManager map = AManager<MapManager>.getInstance();
            if (map != null) map.Free();
        }
        catch (Exception e) { Debug.LogException(e); }
        float sw = 0f;
        while (sw < 120f && (cp == null || cp.units.Count == 0))
        {
            yield return null;
            sw += Time.unscaledDeltaTime;
        }
        try { world.LoadGame(file); }
        catch (Exception e) { Debug.LogException(e); }
        for (int i = 0; i < 90; i++) yield return null;
        ChunkManager cmR = AManager<ChunkManager>.getInstance();
        Debug.Log("TNS_LOAD file=" + file + " worldSize=" + (cmR != null ? cmR.worldSize.ToString() : "?") + " units=" + (cp != null ? cp.units.Count : -1) + " cp@" + (cp != null ? cp.transform.position.ToString() : "?"));
        if (cp == null) yield break;
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (ALivingEntity u in cp.units)
        {
            string tn = u.GetType().Name;
            counts[tn] = counts.TryGetValue(tn, out var c) ? c + 1 : 1;
        }
        foreach (KeyValuePair<string, int> kv in counts) Debug.Log("TNS_LOAD type " + kv.Key + " x" + kv.Value);
        int n = 0;
        foreach (ALivingEntity u in cp.units)
        {
            if (n++ >= 16) break;
            string ri = "no renderer";
            Renderer r0 = u.GetComponentsInChildren<Renderer>(true).FirstOrDefault();
            if (r0 != null)
            {
                MeshFilter mfR = r0.GetComponent<MeshFilter>();
                Material m0 = r0.sharedMaterials.Length > 0 ? r0.sharedMaterials[0] : null;
                Texture2D tR = m0 != null ? m0.GetTexture("_MainTex") as Texture2D : null;
                ri = (mfR != null && mfR.sharedMesh == null ? "NULLMESH" : "mesh") + " mat=" + (m0 != null ? m0.name : "?") + " tex=" + (tR != null ? tR.name : "null") + " enabled=" + r0.enabled;
            }
            Debug.Log("TNS_LOAD unit " + n + " " + u.GetType().Name + " " + u.unitName + " @" + u.transform.position + " " + ri);
        }
        // extended census: units that exist in the scene but never made it into
        // cp.units (save-load holes), every active renderer's material/texture
        // (names the white-silhouette culprit), terrain-object counts, and a
        // forced noon so the frame matches the user's daylight complaint photo.
        int inScene = 0;
        foreach (ALivingEntity anyU in Resources.FindObjectsOfTypeAll<ALivingEntity>())
            if (anyU.gameObject.activeInHierarchy) inScene++;
        Debug.Log("TNS_LOAD inSceneUnits=" + inScene + " cpUnits=" + cp.units.Count);
        TerrainObjectManager tom = AManager<TerrainObjectManager>.getInstance();
        Debug.Log("TNS_LOAD terrain tree=" + (tom != null ? tom.treeObjects.Count.ToString() : "?") + " shrub=" + (tom != null ? tom.shrubObjects.Count.ToString() : "?"));
        Dictionary<string, int> rend = new Dictionary<string, int>();
        foreach (Renderer rr in Resources.FindObjectsOfTypeAll<Renderer>())
        {
            if (!rr.enabled || !rr.gameObject.activeInHierarchy) continue;
            Material mm = rr.sharedMaterials.Length > 0 ? rr.sharedMaterials[0] : null;
            Texture2D tR2 = mm != null ? mm.GetTexture("_MainTex") as Texture2D : null;
            bool nullMesh = rr.GetComponent<MeshFilter>() != null && rr.GetComponent<MeshFilter>().sharedMesh == null;
            string key = (mm != null ? mm.name : "nomat") + "|" + (tR2 != null ? tR2.name : "notex") + "|" + (nullMesh ? "nullmesh" : "mesh");
            rend[key] = rend.TryGetValue(key, out var rc) ? rc + 1 : 1;
        }
        foreach (KeyValuePair<string, int> kv in rend) Debug.Log("TNS_LOAD rend " + kv.Key + " x" + kv.Value);
        TimeManager tmD = AManager<TimeManager>.getInstance();
        if (tmD != null) { tmD.time = 12f; tmD.hour = 12; }
        for (int i = 0; i < 30; i++) yield return null;
    }

    public void SelfTest(string path)
    {
        StartCoroutine(Watchdog(path, new List<Step>
        {
            new Step { step = "move", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "act", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "mechanics", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "sleep", passed = false, detail = "self-test timed out (coroutine died)" },
            new Step { step = "hud", passed = false, detail = "self-test timed out (coroutine died)" }
        }));
        StartCoroutine(SelfTestCo(path));
    }

    // Safety net: if the self-test coroutine dies without writing, report failure anyway.
    // The checker gives the game 90 s from process start, and Unity's own boot eats a
    // variable slice of that before the first frame — so the net counts wall seconds
    // from process start (CraftRuntime.Init), not frames, and fires at 65 s to leave
    // the write+quit inside the window even on a cold first launch. A normal run
    // finishes in ~27 s and writes first; the net only fires on a stuck or dead run.
    IEnumerator Watchdog(string path, List<Step> timeoutSteps, float timeout = 65f)
    {
        while (CraftRuntime.WallSeconds() < timeout)
        {
            yield return null;
            if (File.Exists(path)) yield break;
        }
        Write(path, timeoutSteps);
        Application.Quit();
    }

    IEnumerator SelfTestCo(string path)
    {
        List<Step> steps = new List<Step>();
        yield return RunGuarded(path, steps, RunSelfTest(path, steps), new string[] { "move", "act", "mechanics", "sleep", "hud" });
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
        }, 420f));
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

        // --- 11.12 user report (combat frozen + instant stump), env-gated probes:
        //   TNS_PROBE=combat : a wolf spawns 3 m from the first settler; both
        //                      should fight. Logs task/hitpoints every 3 s for
        //                      45 s, plus every exception Unity logged meanwhile.
        //   TNS_PROBE=chop   : the first settler gets an axe and a WorkChopTree
        //                      on the nearest tree; logs workPercent/tree state
        //                      every 1 s for 30 s.
        //   With any probe: the exact call the decompiled TaskAttack made through
        //   the ILSpy-hoisted null field, x.StartsWith(null), tested directly.
        //   TNS_PROBE_SHOT=<png> frames the fight at the end.
        string probeMode = Environment.GetEnvironmentVariable("TNS_PROBE");
        if (probeMode != null)
        {
            List<string> probeLog = new List<string>();
            List<string> probeEx = new List<string>();
            Application.LogCallback probeOnLog = (string msg, string ctx, LogType type) =>
            {
                if (type == LogType.Exception || type == LogType.Error
                    || (type == LogType.Warning && (msg.Contains("could not play") || msg.Contains("cant play"))))
                {
                    string[] lines = msg.Split('\n');
                    string stack = "";
                    for (int li = 1; li < lines.Length && li < 5; li++)
                    {
                        string sl = lines[li].Trim();
                        if (sl.Length > 0) { stack += (stack.Length > 0 ? " | " : "") + sl; break; }
                    }
                    probeEx.Add(type + ": " + lines[0] + (stack.Length > 0 ? " @ " + stack : ""));
                }
            };
            Application.logMessageReceived += probeOnLog;
            string TaskName(ALivingEntity e) { Timber_and_Stone.Tasks.ATask tk = e != null ? e.peekTaskStack() : null; return tk != null ? tk.name : "-"; }

            // full task stack (taskStack is private): " > A > B > C", top first
            string StackDump(ALivingEntity e)
            {
                if (e == null) return "-";
                try
                {
                    var f = typeof(ALivingEntity).GetField("taskStack", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var st = f.GetValue(e) as System.Collections.IEnumerable;
                    var sb = new System.Text.StringBuilder();
                    foreach (object item in st)
                    {
                        var tf = item.GetType().GetField("task");
                        var tk = tf != null ? tf.GetValue(item) : null;
                        var nf = tk != null ? tk.GetType().GetField("name") : null;
                        sb.Append(" > " + (nf != null ? (nf.GetValue(tk) as string ?? "?") : (tk != null ? tk.GetType().Name : "?")));
                    }
                    return sb.ToString();
                }
                catch (System.Exception ex) { return " dump-err " + ex.Message; }
            }

            // semantics of the decompiled TaskAttack filter (animation2 == null)
            try
            {
                string[] anims = { "punch", "1hattack", "idle" };
                string nullAnim = null;
                int matched = 0;
                foreach (string a in anims) if (a.StartsWith(nullAnim)) matched++;
                probeLog.Add("StartsWith(null): matched " + matched + "/" + anims.Length + " (no throw)");
            }
            catch (Exception eSem) { probeLog.Add("StartsWith(null) THREW " + eSem.GetType().Name + ": " + eSem.Message); }

            APlayableEntity probeUnit = cp != null && cp.units.Count > 0 ? cp.units[0] as APlayableEntity : null;
            if (probeUnit == null)
            {
                probeLog.Add("no APlayableEntity settler to probe");
            }
            else if (probeMode == "combat")
            {
                Vector3 sp = probeUnit.transform.position;
                Timber_and_Stone.WolfEntity wolf = AManager<AssetManager>.getInstance().InstantiateUnit<Timber_and_Stone.WolfEntity>();
                wolf.name = "ProbeWolf";
                wolf.unitName = "ProbeWolf";
                // snap to the block grid like the invasion spawner does, keeping
                // the wolf inside the map: Clifton stood on the east edge chunk,
                // +3 blocks put the wolf in chunk 8 of 8 and every CheckLOS on it
                // threw IndexOutOfRangeException (probe run 11.12)
                Timber_and_Stone.Vector3i off = Timber_and_Stone.Vector3i.right * 3;
                Timber_and_Stone.Coordinate wc = probeUnit.coordinate + off;
                ChunkManager cmp = AManager<ChunkManager>.getInstance();
                if (wc.chunk.x < 0 || wc.chunk.x >= cmp.worldSize.x || wc.chunk.z < 0 || wc.chunk.z >= cmp.worldSize.z)
                {
                    wc = probeUnit.coordinate - off;
                }
                wolf.coordinate = wc;
                wolf.faction = AManager<WorldManager>.getInstance().NeutralHostileFaction;
                // the shim world left sightRange at 0 on both units (no aggro, no
                // fight); force day sight so the probe sees the real combat path
                probeUnit.sightRangeDay = 12f;
                probeUnit.sightRangeNight = 8f;
                wolf.sightRangeDay = 12f;
                wolf.sightRangeNight = 8f;
                float wolfHP0 = wolf.hitpoints, settlerHP0 = probeUnit.hitpoints;
                probeLog.Add("wolf@" + wolf.transform.position + " coord " + wolf.coordinate + " hp " + wolfHP0 + "/" + wolf.maxHP
                    + " | settler@" + sp + " coord " + probeUnit.coordinate + " hp " + settlerHP0 + "/" + probeUnit.maxHP
                    + " weaponR=" + (probeUnit.weaponR != null ? probeUnit.weaponR.name : "none")
                    + " time=" + AManager<TimeManager>.getInstance().time
                    + " settlerSight=" + probeUnit.sightRange + "/" + probeUnit.sightRangeDay
                    + " wolfSight=" + wolf.sightRange + "/" + wolf.sightRangeDay);
                float t = 0f, lastSample = -3f;
                while (t < 45f)
                {
                    yield return null;
                    t += Time.deltaTime;
                    if (t - lastSample >= 3f)
                    {
                        lastSample = t;
                        probeLog.Add(string.Format("t={0:0.0}: settler hp {1:0.0}/{2:0.0} task {3} | wolf hp {4:0.0}/{5:0.0} task {6} | dist {7:0.0}",
                            t, probeUnit.hitpoints, probeUnit.maxHP, TaskName(probeUnit),
                            wolf != null ? wolf.hitpoints : -1f, wolf != null ? wolf.maxHP : -1f, wolf != null ? TaskName(wolf) : "-",
                            wolf != null ? Vector3.Distance(wolf.transform.position, probeUnit.transform.position) : -1f));
                    }
                }
                bool wolfHurt = wolf != null && (wolf.hitpoints < wolfHP0 || !wolf.isAlive());
                bool settlerHurt = probeUnit.hitpoints < settlerHP0 || !probeUnit.isAlive();
                int argCount = 0;
                foreach (string e2 in probeEx) if (e2.Contains("ArgumentNull") || e2.Contains("KeyNotFound") || e2.Contains("NullReference")) argCount++;
                bool combatOk = (wolfHurt || settlerHurt) && argCount == 0;
                probeLog.Add("RESULT: wolfHurt=" + wolfHurt + " settlerHurt=" + settlerHurt + " badExceptions=" + argCount);
                steps.Add(new Step { step = "combat", passed = combatOk,
                    detail = "wolf hp " + wolfHP0 + "->" + (wolf != null ? wolf.hitpoints.ToString("0.0") : "?") + (wolf != null && !wolf.isAlive() ? " (dead)" : "")
                        + ", settler hp " + settlerHP0.ToString("0.0") + "->" + probeUnit.hitpoints.ToString("0.0")
                        + ", settler task " + TaskName(probeUnit) + ", wolf task " + (wolf != null ? TaskName(wolf) : "-")
                        + ", exceptions captured " + probeEx.Count + " (bad " + argCount + ")" });
            }
            else if (probeMode == "chop")
            {
                probeUnit.inventory.Add(Resource.FromID(78), 2);
                probeUnit.inventory.Add(Resource.FromID(77), 2);
                TreeFlora tree = null;
                float bd = float.MaxValue;
                foreach (TreeFlora tr in AManager<TerrainObjectManager>.getInstance().treeObjects)
                {
                    float d = Vector3.Distance(tr.transform.position, probeUnit.transform.position);
                    if (d < bd) { bd = d; tree = tr; }
                }
                if (tree == null)
                {
                    // The shim world's chunks generated without tree-base blocks
                    // (treeObjects was empty in the probe run): plant a tree the
                    // way ChunkManager's generation does (AssetManager.tree prefab,
                    // parented to the surface chunk, Init()).
                    ChunkManager cmp2 = AManager<ChunkManager>.getInstance();
                    int bx = probeUnit.coordinate.absolute.x - 2;
                    int bz = probeUnit.coordinate.absolute.z;
                    int tsurf = -1;
                    for (int y = 47; y >= 0; y--)
                    {
                        var bb = cmp2.GetBlock(Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(bx, y, bz)));
                        if (bb != null && bb.properties != null && !bb.properties.isTransparent()) { tsurf = y; break; }
                    }
                    if (tsurf < 0)
                    {
                        probeLog.Add("no TreeFlora in the world and no surface column to plant at");
                    }
                    else
                    {
                        int bcx = bx >> 5, bcy = tsurf, bcz = bz >> 5;
                        Transform tt = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().tree, Vector3.zero, Quaternion.identity) as Transform;
                        tt.transform.parent = cmp2.chunkArray[bcx, bcy, bcz].chunkObj.transform;
                        tt.localPosition = new Vector3(((bx & 31) + 0.5f) * cmp2.voxelSize, cmp2.voxelSize, ((bz & 31) + 0.5f) * cmp2.voxelSize);
                        tt.GetComponent<TreeFlora>().blockPos = new Vector3(bx & 31, 0f, bz & 31);
                        tt.GetComponent<TreeFlora>().chunkPos = new Vector3(bcx, bcy, bcz);
                        tt.GetComponent<TreeFlora>().health = 100f;
                        AManager<TerrainObjectManager>.getInstance().AddTree(tt.GetComponent<TreeFlora>());
                        tt.GetComponent<TreeFlora>().Init();
                        tree = tt.GetComponent<TreeFlora>();
                        probeLog.Add("planted tree at block (" + bx + "," + tsurf + "," + bz + ") chunk (" + bcx + "," + bcy + "," + bcz + ")");
                    }
                }
                if (tree == null)
                {
                    steps.Add(new Step { step = "chop", passed = false, detail = "no TreeFlora in the world and none could be planted" });
                }
                else
                {
                    float treeHP0 = tree.health;
                    tree.health = 100f; // mature: eligible for the chop pool
                    // stand next to the tree: a long walk would eat the window
                    // teleport the settler next to the tree — pick an offset that
                    // stays inside the world (tree+0.8/+0.8 landed in chunk z=8 of
                    // worldSize 8 and pathfinding threw IndexOutOfRange every frame)
                    Vector3[] offs = { new Vector3(0.8f, 0f, 0.8f), new Vector3(0.8f, 0f, -0.8f), new Vector3(-0.8f, 0f, 0.8f), new Vector3(-0.8f, 0f, -0.8f) };
                    foreach (Vector3 off in offs)
                    {
                        Timber_and_Stone.Coordinate cc = Timber_and_Stone.Coordinate.FromWorld(tree.transform.position + off);
                        if (cc.chunk.x >= 0 && cc.chunk.x < AManager<ChunkManager>.getInstance().worldSize.x && cc.chunk.z >= 0 && cc.chunk.z < AManager<ChunkManager>.getInstance().worldSize.z)
                        {
                            probeUnit.coordinate = cc;
                            break;
                        }
                    }
                    probeLog.Add("tree@" + tree.transform.position + " dist " + bd.ToString("0.0") + " health " + treeHP0.ToString("0.0") + "->100 stage " + tree.stage
                        + " | settler now @" + probeUnit.transform.position + " coord " + probeUnit.coordinate);
                    // deterministic probe: force WoodChopper (the spawn picks a random
                    // active profession) and queue the tree the way the design tab
                    // does — WoodChopper's first work pool is the chop queue.
                    // wagon: the real game's start selector places it (40 mass of
                    // storage for every type); the probe world skips StartSelector,
                    // so place a bare wagon manually — without it wood storage is 0
                    // and the woodcutter never gets chop work (getWork -> null)
                    GameObject wagonGo = new GameObject("ProbeWagon");
                    wagonGo.tag = "Wagon";
                    wagonGo.transform.position = probeUnit.transform.position + new Vector3(2f, 0f, 2f);
                    BuildStructure wbs = wagonGo.AddComponent<BuildStructure>();
                    wbs.storageIndex = 99;
                    wbs.storageAmount = 40;
                    wbs.health = 100f; // isAlive: Start() would otherwise DeConstruct it
                    wbs.isBuilt = true;
                    wbs.faction = probeUnit.faction; // raises -> ControlPlayer: +40 cap all types
                    probeLog.Add("wagon placed, wood cap " + probeUnit.faction.storage.getStorageCap(Timber_and_Stone.StorageType.Wood).ToString("0"));
                    // SetProfession interrupts the current task, so it goes before
                    // the probe's own WorkChopTree assignment.
                    probeUnit.SetProfession(typeof(Timber_and_Stone.Profession.Human.WoodChopper));
                    AManager<TerrainObjectManager>.getInstance().AddToChopQue(tree);
                    // the probe world has no storage building: WorkChopTree.getPriority
                    // returns +inf without wood capacity (original code), so the pool
                    // never re-assigns the chop after the wolf fight interrupts it.
                    // Give the faction wood capacity like a real village has.
                    // faction.storage is typed IStorage; setStorageCap lives on the
                    // IStorageController half both implementations carry
                    ((Timber_and_Stone.IStorageController)probeUnit.faction.storage).setStorageCap(Timber_and_Stone.StorageType.Wood, 100f);
                    probeLog.Add("probe profession: " + (probeUnit.getProfession() != null ? probeUnit.getProfession().GetType().Name : "null") + " inChopQue " + tree.inChopQue);
                    // getProfessionTask assigns work.unit in play; the probe bypasses
                    // it, and WorkChopTree with a null unit NREs in task()/cleanup()
                    Timber_and_Stone.Tasks.WorkChopTree wct = new Timber_and_Stone.Tasks.WorkChopTree(null, tree);
                    wct.unit = probeUnit;
                    probeUnit.interruptTask(wct);
                    // optional (TNS_PROBE_WOLF=1): the user's actual scene — a
                    // woodcutter chopping when a wolf shows up next to him
                    Timber_and_Stone.WolfEntity wolfRef = null;
                    if (Environment.GetEnvironmentVariable("TNS_PROBE_WOLF") == "1")
                    {
                        Timber_and_Stone.WolfEntity wolf2 = AManager<AssetManager>.getInstance().InstantiateUnit<Timber_and_Stone.WolfEntity>();
                        wolfRef = wolf2;
                        wolf2.name = "ProbeWolf";
                        wolf2.unitName = "ProbeWolf";
                        Timber_and_Stone.Vector3i off2 = Timber_and_Stone.Vector3i.right * 3;
                        Timber_and_Stone.Coordinate wc2 = probeUnit.coordinate + off2;
                        ChunkManager cmp3 = AManager<ChunkManager>.getInstance();
                        if (wc2.chunk.x < 0 || wc2.chunk.x >= cmp3.worldSize.x || wc2.chunk.z < 0 || wc2.chunk.z >= cmp3.worldSize.z)
                        {
                            wc2 = probeUnit.coordinate - off2;
                        }
                        wolf2.coordinate = wc2;
                        wolf2.faction = AManager<WorldManager>.getInstance().NeutralHostileFaction;
                        wolf2.sightRangeDay = 12f;
                        wolf2.sightRangeNight = 8f;
                        probeLog.Add("wolf spawned @" + wolf2.transform.position + " coord " + wolf2.coordinate + " hp " + wolf2.hitpoints + "/" + wolf2.maxHP);
                    }
                    float t = 0f, lastSample = -1f;
                    bool chopped = false;
                    float wpAtChop = -2f;
                    // track workPercent directly: the log lines use the current
                    // culture ("0,0098" with a comma), which the old string-scan
                    // re-parse never matched
                    bool progressed = false;
                    float wpFirst = -1f;
                    // the wolf scene needs a longer window: re-assignment happens
                    // after the fight and the chop itself takes ~140 s
                    float window = Environment.GetEnvironmentVariable("TNS_PROBE_WOLF") == "1" ? 260f : 150f;
                    bool workProbed = false;
                    while (t < window)
                    {
                        yield return null;
                        t += Time.deltaTime;
                        if (!chopped && tree.stage == "seed") { chopped = true; wpAtChop = probeUnit.workPercent.HasValue ? probeUnit.workPercent.Value : -1f; probeLog.Add("CHOPPED at t=" + t.ToString("0.0") + " wp=" + wpAtChop.ToString("0.000") + " dist " + Vector3.Distance(tree.transform.position, probeUnit.transform.position).ToString("0.0")); }
                        float wpv = probeUnit.workPercent.HasValue ? probeUnit.workPercent.Value : -1f;
                        if (wpv > 0.001f)
                        {
                            progressed = true;
                            if (wpFirst < 0f) wpFirst = wpv;
                        }
                        if (!workProbed && t > 8f)
                        {
                            // one-shot: why doesn't the woodcutter re-assign after
                            // the fight? ask the faction pool directly
                            workProbed = true;
                            string wkd = "getWork: ";
                            try
                            {
                                Timber_and_Stone.Tasks.AWorkTask wk = probeUnit.faction.getWorkPool().getWork(probeUnit, Timber_and_Stone.Profession.Human.WoodChopper.workPools.ToArray());
                                wkd += wk != null ? wk.GetType().Name + " pri " + wk.getPriority(probeUnit).ToString("0.0") + " beingWorked " + wk.isBeingWorked() : "null";
                                wkd += " | storageWood " + probeUnit.faction.storage.isStorageAvailable(Timber_and_Stone.StorageType.Wood);
                                wkd += " | blacklist " + ((APlayableEntity)probeUnit).taskBlackList.Count;
                            }
                            catch (System.Exception ewk) { wkd += " err " + ewk.Message; }
                            probeLog.Add(wkd);
                        }
                        if (t - lastSample >= 1f)
                        {
                            lastSample = t;
                            probeLog.Add(string.Format("t={0:0.0}: task {1} wp {2} fatigue {3:0.00} tree hp {4:0.0} stage {5} beingChopped {6} dist {7:0.0}{8}{9}",
                                t, TaskName(probeUnit),
                                probeUnit.workPercent.HasValue ? probeUnit.workPercent.Value.ToString("0.0000") : "null",
                                probeUnit.fatigue, tree.health, tree.stage, tree.beingChopped,
                                Vector3.Distance(tree.transform.position, probeUnit.transform.position),
                                " stack" + StackDump(probeUnit),
                                wolfRef != null ? " | wolf hp " + wolfRef.hitpoints + " task " + TaskName(wolfRef) : ""));
                        }
                    }
                    bool chopOk = chopped && progressed;
                    probeLog.Add("RESULT: chopped=" + chopped + " wpProgressed=" + progressed + " wpFirst=" + wpFirst.ToString("0.0000") + " wpAtChop=" + wpAtChop.ToString("0.000"));
                    steps.Add(new Step { step = "chop", passed = chopOk,
                        detail = "tree felled=" + chopped + (chopped ? " at t~" + wpAtChop.ToString("0.0") + "s" : "")
                            + ", workPercent progressed=" + progressed + (wpFirst >= 0f ? " (first " + wpFirst.ToString("0.0000") + ")" : "")
                            + ", exceptions " + probeEx.Count });
                }
                }
                else if (probeMode == "night")
                {
                    // Bug #1 (user's message): object textures degrade after the
                    // first night. No night frame existed yet — set the clock to
                    // Midnight, settle, shoot; jump to morning, settle, shoot again.
                    // The degradation should show in one of the two frames.
                    TimeManager tmN = AManager<TimeManager>.getInstance();
                    float tBefore = tmN.time;
                    tmN.time = 1f;
                    probeLog.Add("time " + tBefore.ToString("0.0") + " -> 1 (Midnight)");
                    for (int i = 0; i < 300; i++) yield return null;
                    probeLog.Add("night settle done: time " + tmN.time.ToString("0.0") + " scale " + tmN.timeScale);
                    string shotN = Environment.GetEnvironmentVariable("TNS_PROBE_SHOT") ?? "../shots/probe_night.png";
                    yield return ProbeShot(cp, probeUnit, shotN);
                    tmN.time = 8f;
                    for (int i = 0; i < 300; i++) yield return null;
                    probeLog.Add("morning settle done: time " + tmN.time.ToString("0.0"));
                    yield return ProbeShot(cp, probeUnit, shotN.EndsWith(".png") ? shotN.Substring(0, shotN.Length - 4) + "_morning.png" : shotN + "_morning.png");
                    tmN.time = 1f; // the end-of-test shot then shows night again
                    probeLog.Add("night probe done");
                }

            foreach (string line in probeLog) Debug.Log("TNS_PROBE: " + line);
            foreach (string line in probeEx) Debug.Log("TNS_PROBE_EX: " + line);
            try
            {
                System.Text.StringBuilder plog = new System.Text.StringBuilder();
                foreach (string line in probeLog) plog.AppendLine(line);
                plog.AppendLine("== exceptions (" + probeEx.Count + ") ==");
                foreach (string line in probeEx) plog.AppendLine(line);
                File.WriteAllText(path + ".probe.log", plog.ToString());
            }
            catch (Exception ePl) { Debug.Log("TNS_PROBE log write failed: " + ePl.Message); }
            string probeShot = Environment.GetEnvironmentVariable("TNS_PROBE_SHOT");
            if (!string.IsNullOrEmpty(probeShot))
            {
                // wait + capture outside the try/catch (no yield inside try, CS1626)
                Transform camP = cp != null && cp.fullCamera != null ? cp.fullCamera : (Camera.main != null ? Camera.main.transform : null);
                if (camP != null && probeUnit != null)
                {
                    camP.position = probeUnit.transform.position + new Vector3(8f, 10f, 8f);
                    camP.LookAt(probeUnit.transform.position);
                }
                for (int i = 0; i < 30; i++) yield return null;
                try
                {
                    Texture2D capP = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(probeShot, capP.EncodeToPNG());
                    Destroy(capP);
                    Debug.Log("TNS_PROBE shot saved to " + probeShot);
                }
                catch (Exception eShot) { Debug.Log("TNS_PROBE shot failed: " + eShot.Message); }
            }
            Application.logMessageReceived -= probeOnLog;
        }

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

    // --- take one probe screenshot (camera on the probe unit; coroutine so the
    // camera move gets 30 rendered frames before CaptureScreenshotAsTexture)
    IEnumerator ProbeShot(ControlPlayer cpP, APlayableEntity probeP, string path)
    {
        Transform camP = cpP != null && cpP.fullCamera != null ? cpP.fullCamera : (Camera.main != null ? Camera.main.transform : null);
        if (camP != null && probeP != null)
        {
            camP.position = probeP.transform.position + new Vector3(8f, 10f, 8f);
            camP.LookAt(probeP.transform.position);
        }
        for (int i = 0; i < 30; i++) yield return null;
        try
        {
            Texture2D cap = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(path, cap.EncodeToPNG());
            Destroy(cap);
            Debug.Log("TNS_PROBE shot saved to " + path);
        }
        catch (Exception eShot) { Debug.Log("TNS_PROBE shot failed: " + eShot.Message); }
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
        TMark("boot");

        // --- start a new game through the same calls the "Start Game" button makes
        string startDetail = "not started";
        // env TNS_LOAD=<file.tass.gz>: load a save first and run the whole
        // self-test (incl. DumpDiag's cutout uv census) on the LOADED world —
        // the 13.12 white-contour investigation needs the diag on that world.
        string loadEnvS = Environment.GetEnvironmentVariable("TNS_LOAD");
        bool preLoaded = !string.IsNullOrEmpty(loadEnvS);
        if (preLoaded)
        {
            yield return LoadReproCo(loadEnvS);
            startDetail = "save loaded via TNS_LOAD";
        }
        ControlPlayer cp = world.controllerObj != null ? world.controllerObj.GetComponent<ControlPlayer>() : null;
        if (!preLoaded) try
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
        TMark("spawn");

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
            // MoveToPosition snaps the rig (transform.position = pos), so a few
            // frames suffice for the per-frame rig correction to settle
            for (int i = 0; i < 15; i++) yield return null;
            float dist = Vector3.Distance(before, cp.transform.position);
            movePassed = dist > 0.01f;
            moveDetail += string.Format("; camera rig moved {0:F2} m", dist);
        }
        else
        {
            moveDetail += "; no ControlPlayer";
        }
        steps.Add(new Step { step = "move", passed = movePassed, detail = moveDetail });
        TMark("move");

        // --- fps: the options menu's Max FPS cap reaches the engine (Options.Update
        //     applies Options.maxFps via Application.targetFrameRate every frame)
        bool fpsPassed = false;
        string fpsDetail = "no Options";
        Options opts = AManager<Options>.getInstance();
        if (opts != null)
        {
            int savedFps = opts.maxFps;
            opts.maxFps = 60;
            for (int i = 0; i < 3; i++) yield return null;
            int applied = Application.targetFrameRate;
            opts.maxFps = savedFps;
            for (int i = 0; i < 2; i++) yield return null;
            fpsPassed = applied == 60;
            fpsDetail = string.Format("maxFps 60 -> targetFrameRate {0}, restored to {1}", applied, Application.targetFrameRate);
        }
        steps.Add(new Step { step = "fps", passed = fpsPassed, detail = fpsDetail });
        TMark("fps");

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
        TMark("act");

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
        // he2 declared here (the block below uses it); the hpRegen frames
        // live after the catch — a yield inside try+catch is CS1626
        HumanEntity he2 = cp != null && cp.units.Count > 0 ? cp.units[0] as HumanEntity : null;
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

            // --- round 2: the values day-1 state can still reach, measured live ---
            // ore chances CreateNewGame sets on the world
            check("silverGold", world.silverChance == 2 && world.goldChance == 1,
                "silver=" + world.silverChance + " gold=" + world.goldChance);

            if (cp != null && cp.units.Count > 0)
            {
                // carry capacity: the population only ever uses 10/12/15
                HashSet<int> carries = new HashSet<int>();
                foreach (APlayableEntity u in cp.units)
                {
                    HumanEntity h = u as HumanEntity;
                    if (h != null) carries.Add(h.preferences["trait.strongback"] ? 15 : (h.preferences["trait.weakback"] ? 10 : 12));
                }
                check("carryCapacity", carries.Count > 0, "carry values in population: " + string.Join(",", carries));

                if (he2 != null) // he2 declared above the try (hpRegen yields there)
                {
                    try
                    {
                        int carry2 = he2.preferences["trait.strongback"] ? 15 : (he2.preferences["trait.weakback"] ? 10 : 12);
                        float w2 = he2.GetInventoryWeight();
                        float base2 = 0.65f / (Mathf.Pow(w2 / (float)carry2, 4f) + 1f);
                        bool water0 = cm.GetBlock(he2.coordinate + Timber_and_Stone.Vector3i.down).properties is Timber_and_Stone.Blocks.BlockWater;
                        bool road0 = cm.chunkArray[he2.coordinate.chunk.x, he2.coordinate.chunk.y - 1, he2.coordinate.chunk.z].blocks[he2.coordinate.block.x, he2.coordinate.block.y, he2.coordinate.block.z].isRoad;
                        float boots0 = (he2.armorBoots is Armor ar0 && ar0.speedMod.HasValue) ? ar0.speedMod.Value : 1f;
                        float wm = water0 ? 0.5f : 1f;
                        float rm2 = road0 ? 1.5f : 1f;
                        bool a0 = he2.preferences["trait.athletic"], sl0 = he2.preferences["trait.sluggish"];
                        float tb0 = a0 ? 0.3f : (sl0 ? 0.1f : 0.2f);

                        // trait bonuses are additive on top of the rest of the formula
                        he2.preferences["trait.athletic"] = true; he2.preferences["trait.sluggish"] = false;
                        float vAth = he2.getWalkSpeed();
                        he2.preferences["trait.athletic"] = false; he2.preferences["trait.sluggish"] = true;
                        float vSlu = he2.getWalkSpeed();
                        he2.preferences["trait.athletic"] = a0; he2.preferences["trait.sluggish"] = sl0;
                        float vCur = he2.getWalkSpeed();
                        float core = base2 * wm * boots0 * rm2;
                        check("traitAthletic", Mathf.Abs(vAth - (core + 0.3f)) <= 0.002f,
                            string.Format("live {0:F4} expected {1:F4}", vAth, core + 0.3f));
                        check("traitSluggish", Mathf.Abs(vSlu - (core + 0.1f)) <= 0.002f,
                            string.Format("live {0:F4} expected {1:F4}", vSlu, core + 0.1f));
                        check("traitBase", Mathf.Abs(vCur - (core + tb0)) <= 0.002f,
                            string.Format("live {0:F4} expected {1:F4} (trait {2})", vCur, core + tb0, tb0));

                        // water: the block under the settler becomes water, speed halves
                        var below = he2.coordinate + Timber_and_Stone.Vector3i.down;
                        Timber_and_Stone.Blocks.BlockProperties origProps = cm.GetBlock(below).properties; // the value: GetBlock's wrapper reads live, so .properties after SetBlock would return the water
                        // .properties can be null (then SetBlock silently refuses and the
                        // water stays active through the road/boots checks) — keep the ID too
                        int origId = origProps != null ? origProps.getID() : -1;
                        cm.SetBlock(below, Timber_and_Stone.Blocks.BlockProperties.BlockWater);
                        float vW = he2.getWalkSpeed();
                        Timber_and_Stone.Blocks.BlockProperties restore = origProps ?? (origId >= 0 ? Timber_and_Stone.Blocks.BlockProperties.fromID(origId) : null);
                        if (restore != null) cm.SetBlock(below, restore);
                        else mech.Add("waterMult: restore skipped (no block under settler)");
                        check("waterMult", Mathf.Abs(vW - (base2 * 0.5f * boots0 * rm2 + tb0)) <= 0.002f,
                            string.Format("live {0:F4} expected {1:F4}", vW, base2 * 0.5f * boots0 * rm2 + tb0));

                        // road: the block the settler stands in is flagged road, speed x1.5
                        var blkArr = cm.chunkArray[he2.coordinate.chunk.x, he2.coordinate.chunk.y - 1, he2.coordinate.chunk.z].blocks;
                        var bc = he2.coordinate.block;
                        bool rSaved = blkArr[bc.x, bc.y, bc.z].isRoad;
                        blkArr[bc.x, bc.y, bc.z].isRoad = true;
                        float vR = he2.getWalkSpeed();
                        blkArr[bc.x, bc.y, bc.z].isRoad = rSaved;
                        check("roadMult", Mathf.Abs(vR - (base2 * wm * boots0 * 1.5f + tb0)) <= 0.002f,
                            string.Format("live {0:F4} expected {1:F4}", vR, base2 * wm * boots0 * 1.5f + tb0));

                        // boots: an Armor with speedMod multiplies the speed
                        Armor bootsA = null;
                        if (rm != null)
                            foreach (Resource r in rm.resources)
                            {
                                Armor a = r as Armor;
                                if (a != null && a.speedMod.HasValue) { bootsA = a; break; }
                            }
                        if (bootsA != null)
                        {
                            Armor savedB = he2.armorBoots as Armor;
                            he2.armorBoots = bootsA;
                            float vB = he2.getWalkSpeed();
                            he2.armorBoots = savedB;
                            check("bootsMod", Mathf.Abs(vB - (base2 * wm * bootsA.speedMod.Value * rm2 + tb0)) <= 0.002f,
                                string.Format("{0} x{1}: live {2:F4} expected {3:F4}", bootsA.name, bootsA.speedMod, vB, base2 * wm * bootsA.speedMod.Value * rm2 + tb0));
                        }
                        else mech.Add("bootsMod: static-only (no Armor with speedMod among resources)");
                    }
                    catch (Exception e) { mech.Add("unit probe error: " + e.Message); }
                }

                // animals and enemies: spawn through the game's own APIs, read
                // getWalkSpeed, then clean up so the world stays as we found it
                UnitManager um = AManager<UnitManager>.getInstance();
                AssetManager am = AManager<AssetManager>.getInstance();
                if (um != null && am != null)
                {
                    Vector3 pos = cp.units[0].transform.position + new Vector3(0.5f, 0.5f, 0.5f);
                    List<Transform> spawned = new List<Transform>();
                    AAnimalEntity boar = um.AddAnimal("boar", pos, false);
                    AAnimalEntity chicken = um.AddAnimal("chicken", pos, false);
                    AAnimalEntity sheep = um.AddAnimal("sheep", pos, false);
                    check("boarSpeed", boar != null && Mathf.Approximately(boar.getWalkSpeed(), 0.2f), boar != null ? boar.getWalkSpeed().ToString("F2") : "null");
                    check("chickenSpeed", chicken != null && Mathf.Approximately(chicken.getWalkSpeed(), 0.4f), chicken != null ? chicken.getWalkSpeed().ToString("F2") : "null");
                    check("sheepSpeed", sheep != null && Mathf.Approximately(sheep.getWalkSpeed(), 0.35f), sheep != null ? sheep.getWalkSpeed().ToString("F2") : "null");
                    if (boar != null) spawned.Add(boar.transform);
                    if (chicken != null) spawned.Add(chicken.transform);
                    if (sheep != null) spawned.Add(sheep.transform);
                    Transform wolfT = um.AddEnemy("wolf", pos, false, -1);
                    Transform skelT = um.AddEnemy("skeleton", pos, false, -1);
                    Transform necroT = um.AddEnemy("necromancer", pos, false, -1);
                    ALivingEntity wolf = wolfT != null ? wolfT.GetComponent<ALivingEntity>() : null;
                    ALivingEntity skel = skelT != null ? skelT.GetComponent<ALivingEntity>() : null;
                    ALivingEntity necro = necroT != null ? necroT.GetComponent<ALivingEntity>() : null;
                    check("wolfSpeed", wolf != null && Mathf.Approximately(wolf.getWalkSpeed(), 0.6f), wolf != null ? wolf.getWalkSpeed().ToString("F2") : "null");
                    check("necromancerSpeed", necro != null && Mathf.Approximately(necro.getWalkSpeed(), 0.5f), necro != null ? necro.getWalkSpeed().ToString("F2") : "null");
                    // skeleton: 0.3 by day, 0.35 at night (hour < 5 || hour > 22)
                    if (skel != null && tmm != null)
                    {
                        int hourSaved = tmm.hour;
                        tmm.hour = 10;
                        float vDay = skel.getWalkSpeed();
                        tmm.hour = 23;
                        float vNight = skel.getWalkSpeed();
                        tmm.hour = hourSaved;
                        check("skeletonSpeed", Mathf.Approximately(vDay, 0.3f) && Mathf.Approximately(vNight, 0.35f),
                            string.Format("day {0:F2} night {1:F2}", vDay, vNight));
                    }
                    else check("skeletonSpeed", false, "no skeleton spawned");
                    ALivingEntity goblin = am.InstantiateUnit<Timber_and_Stone.GoblinEntity>();
                    ALivingEntity spider = am.InstantiateUnit<Timber_and_Stone.SpiderEntity>();
                    check("goblinSpeed", goblin != null && Mathf.Approximately(goblin.getWalkSpeed(), 0.5f), goblin != null ? goblin.getWalkSpeed().ToString("F2") : "null");
                    check("spiderSpeed", spider != null && Mathf.Approximately(spider.getWalkSpeed(), 0.5f), spider != null ? spider.getWalkSpeed().ToString("F2") : "null");
                    if (wolfT != null) spawned.Add(wolfT);
                    if (skelT != null) spawned.Add(skelT);
                    if (necroT != null) spawned.Add(necroT);
                    if (goblin != null) spawned.Add(goblin.transform);
                    if (spider != null) spawned.Add(spider.transform);
                    // merchant: profession override 0.37
                    HumanEntity merch = um.SpawnMerchant(pos + new Vector3(0f, 1f, 0f));
                    check("merchantSpeed", merch != null && Mathf.Approximately(merch.getWalkSpeed(), 0.37f), merch != null ? merch.getWalkSpeed().ToString("F2") : "null (no edge road?)");
                    if (merch != null) { spawned.Add(merch.transform); um.visitors.Remove(merch.transform); }
                    foreach (Transform t in spawned)
                    {
                        um.wildFaunaUnits.Remove(t);
                        um.enemyUnits.Remove(t);
                        Destroy(t.gameObject);
                    }
                }
            }

            // food spoilage: each hour removes floor(food * 0.02)
            if (tmm != null && cp != null)
            {
                try
                {
                    Resource food = Resource.FromID(4);
                    int before = cp.storage[food];
                    cp.storage.addResource(food, 100);
                    int mid = cp.storage[food];
                    System.Reflection.MethodInfo fs = typeof(TimeManager).GetMethod("FoodSpoilage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    fs.Invoke(tmm, null);
                    int removed = mid - cp.storage[food];
                    cp.storage.removeResource(food, cp.storage[food] - before);
                    check("foodSpoilage", removed == Mathf.FloorToInt(mid * 0.02f),
                        string.Format("stock {0} -> removed {1} (expected {2})", mid, removed, Mathf.FloorToInt(mid * 0.02f)));
                }
                catch (Exception e) { check("foodSpoilage", false, "probe failed: " + e.Message); }
            }

            // camera offset (0, 2.5, -3) and the menu key Escape.
            // 1 cm tolerance: the sheet value is a source literal (ControlPlayer.cs:249)
            // and the rig can carry ~1e-4 of transform round-trip noise; F6 detail keeps
            // the true numbers visible instead of F2 hiding them behind a boolean.
            check("cameraOffset", cp != null && cp.RTScamera != null
                && Mathf.Abs(cp.RTScamera.localPosition.x) <= 0.01f
                && Mathf.Abs(cp.RTScamera.localPosition.y - 2.5f) <= 0.01f
                && Mathf.Abs(cp.RTScamera.localPosition.z + 3f) <= 0.01f,
                cp != null && cp.RTScamera != null
                    ? string.Format("({0:F6}, {1:F6}, {2:F6})", cp.RTScamera.localPosition.x, cp.RTScamera.localPosition.y, cp.RTScamera.localPosition.z)
                    : "null");
            check("menuKey", opt != null && opt.keys != null && opt.keys.Length > 19 && opt.keys[19] == KeyCode.Escape,
                opt != null && opt.keys != null && opt.keys.Length > 19 ? opt.keys[19].ToString() : "null");
        }
        catch (Exception e)
        {
            mech.Add("probe error: " + e.Message);
            mechPassed = false;
        }
        // hp regen: damage the settler, measure over 30 frames. Outside the try
        // above because yield inside try+catch is CS1626.
        if (cp != null && cp.units.Count > 0)
        {
            HumanEntity heR = cp.units[0] as HumanEntity;
            if (heR != null)
            {
                heR.hitpoints = 50f;
                float expRegen = 0f;
                for (int i = 0; i < 30; i++)
                {
                    yield return null;
                    expRegen += Time.deltaTime * (heR.maxHP / 16000f + 1f / 160f) * heR.hitpointsRegen;
                }
                float gotRegen = heR.hitpoints - 50f;
                check("hpRegen", expRegen > 1e-4f && Mathf.Abs(gotRegen / expRegen - 1f) <= 0.35f,
                    string.Format("+{0:F4} hp over 30 frames, expected {1:F4}", gotRegen, expRegen));
            }
        }
        mech.Add("static-only (code constants, verified vs decompiled source): world medium/large sizes, build modifiers, camera rotate, depth-level keys, units key U");
        steps.Add(new Step { step = "mechanics", passed = mechPassed, detail = string.Join("; ", mech) });
        TMark("mechanics");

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
        TMark("hud");
        // --- sleep: a wounded settler walks to a bed and heals while sleeping
        //     (TaskSleep: fatigueRate -11, hitpointsRegen 2, hp += -fatigueRate*1.5*0.006/s;
        //     user 13.12 had never seen the sleep/recovery mechanic run)
        bool sleepPassed = false;
        string sleepDetail = "no settler";
        APlayableEntity su = null;
        if (cp != null)
        {
            foreach (APlayableEntity cand in cp.units.OfType<APlayableEntity>())
                if (cand.isAlive()) { su = cand; break; }
        }
        if (su == null) sleepDetail = cp == null ? "no ControlPlayer" : "no living playable settler";
        else
        {
            GameObject bedGo = new GameObject("SleepBed");
            bedGo.tag = "Bed";
            bedGo.transform.position = su.coordinate.world + new Vector3(1.6f, 0f, 0f);
            BuildStructure bs = bedGo.AddComponent<BuildStructure>();
            bs.structureName = "Straw Bed";
            bs.shape = "1X1";
            bs.isBuilt = true;
            bs.health = 100f;
            bs.faction = su.faction;
            bs.startingChunk = su.coordinate.chunk;
            bs.startingBlock = su.coordinate.block;
            bs.standPos2 = new Vector2[] { Vector2.zero };
            bs.bedQuality = 1f;
            // TaskSleep instantiates AssetManager.sleepParticles over the sleeping unit;
            // a null reference would throw inside the coroutine and kill the step.
            if (AManager<AssetManager>.getInstance().sleepParticles == null)
                AManager<AssetManager>.getInstance().sleepParticles = new GameObject("ProbeSleepFx").transform;
            su.sleepWhenInjured = 0.5f;
            su.hitpoints = su.maxHP * 0.35f;
            // CS1626: every yield lives AFTER the catches; the try blocks only call
            Timber_and_Stone.Tasks.TaskSleep sleepTask = null;
            string sleepErr = null;
            try { sleepTask = Timber_and_Stone.Utility.UnitAIHelper.GetSleepTask(su); }
            catch (Exception eS) { sleepErr = "GetSleepTask: " + eS.Message; }
            if (sleepErr == null && sleepTask != null)
                try { su.interruptTask(sleepTask); }
                catch (Exception eS) { sleepErr = "interruptTask: " + eS.Message; }
            if (sleepErr != null) sleepDetail = sleepErr;
            else if (sleepTask == null) sleepDetail = "GetSleepTask returned null (bed not seen / not safe / no sleep.autonomous preference)";
            else
            {
                float tw = 0f;
                while (tw < 15f && su.hitpointsRegen < 2f) { yield return null; tw += Time.deltaTime; }
                float hpA = su.hitpoints;
                float fatA = su.fatigue;
                tw = 0f;
                while (tw < 3f) { yield return null; tw += Time.deltaTime; }
                float hpB = su.hitpoints;
                sleepPassed = hpB > hpA + 0.01f;
                sleepDetail = string.Format("settler {0} hp {1:F1}/{2:F1}: regen engaged={3}, hp {4:F2}->{5:F2} over 3 s, fatigue {6:F1}->{7:F1}, task {8}",
                    su.unitName, hpA, su.maxHP, su.hitpointsRegen >= 2f, hpA, hpB, fatA, su.fatigue, sleepTask.GetType().Name);
            }
        }
        steps.Add(new Step { step = "sleep", passed = sleepPassed, detail = sleepDetail });
        TMark("sleep");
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
            HumanEntity visMerchant = null;
            Transform visFarmer = null;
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
                float vy = Timber_and_Stone.Coordinate.FromBlock(new Timber_and_Stone.Vector3i(6, surfY + 1, 6)).world.y;
                UnitManager umv = AManager<UnitManager>.getInstance();
                if (visMode == "night")
                {
                    TimeManager tmv = AManager<TimeManager>.getInstance();
                    tmv.time = 22f;
                    tmv.hour = 22;
                    Transform firev = AManager<AssetManager>.getInstance().fireObj;
                    if (firev != null) UnityEngine.Object.Instantiate(firev, new Vector3(vc.x + 2f, vy, vc.z + 2f), Quaternion.identity);
                    for (int i = 0; i < 3; i++)
                        umv.AddHumanUnit("settler", new Vector3(vc.x + 4f + i * 2f, vy, vc.z + 4f), true, false, i == 1);
                    Texture2D lt = tmv.lightTexture;
                    Debug.Log("TNS_VIS night pre: time=" + tmv.time + " hour=" + tmv.hour + " lightTex=" + (lt != null ? lt.name + " " + lt.width + "x" + lt.height : "NULL")
                        + " px234: " + (lt != null ? lt.GetPixel(234, 0).ToString() + " / " + lt.GetPixel(234, 1).ToString() + " / " + lt.GetPixel(234, 2).ToString() : "-")
                        + " ambient=" + RenderSettings.ambientLight + " fog=" + RenderSettings.fogColor
                        + " fire=" + (firev != null) + " units=" + cp.units.Count);
                    visDetail = "night 22h, fire + 3 settlers, surfY=" + surfY;
                }
                else if (visMode == "model")
                {
                    HumanEntity mv = umv.SpawnMerchant(new Vector3(vc.x, vy, vc.z));
                    visMerchant = mv;
                    visFarmer = umv.AddHumanUnit("farmer", new Vector3(vc.x + 3f, vy, vc.z), true, false, false);
                    visDetail = "merchant=" + (mv != null) + " + farmer";
                }
                else if (visMode == "dest")
                {
                    visSettler = umv.AddHumanUnit("settler", new Vector3(vc.x + 2f, vy, vc.z), true, false, false);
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
            Vector3 fc = visCenter;
            if (visMode == "dest" && visSettler != null) fc = visSettler.position;
            Transform camf = null;
            if (cp != null)
            {
                // rig the CP itself: RTSCamera rides FACTIONS and RTSCamera()
                // snaps a directly-set camera transform back every frame
                cp.MoveToPosition(fc + new Vector3(0f, 0.2f, 0f));
                cp.RTScamera.localPosition = new Vector3(0f, 2.5f, -3f);
                cp.RTScamera.localRotation = Quaternion.Euler(41.4f, 0f, 0f);
                if (visMode == "model")
                {
                    cp.transform.rotation = Quaternion.Euler(0f, 0f, 0f); // units lie along +x: face them from -z
                    // the in-game view camera is fullCamera, not RTSCamera: rig it too
                    if (cp.fullCamera != null)
                    {
                        cp.fullCamera.position = fc + new Vector3(0f, 1.6f, -3f);
                        cp.fullCamera.rotation = Quaternion.Euler(41.4f, 0f, 0f);
                    }
                }
            }
            else
            {
                camf = cp != null && cp.fullCamera != null ? cp.fullCamera : (Camera.main != null ? Camera.main.transform : null);
                if (camf != null)
                {
                    camf.position = fc + new Vector3(10f, 12f, 10f);
                    camf.LookAt(fc);
                }
            }
            Debug.Log("TNS_VIS cam final: cp=" + (cp != null ? cp.transform.position.ToString() : "-")
                + " rtscam=" + (cp != null && cp.RTScamera != null ? cp.RTScamera.position.ToString() + " " + cp.RTScamera.rotation.eulerAngles.ToString() : "-")
                + " cp=" + (cp != null ? cp.transform.position.ToString() : "-"));
            if (visMode == "model")
            {
                for (int i = 0; i < 5; i++) yield return null; // let the rig settle
                Camera camS = cp != null && cp.fullCamera != null ? cp.fullCamera.GetComponent<Camera>() : null;
                if (camS == null && cp != null && cp.RTScamera != null) camS = cp.RTScamera.GetComponent<Camera>();
                if (camS == null) camS = Camera.main;
                if (camS != null)
                {
                    string sl = "TNS_VIS model screens cam=" + camS.name + " fov=" + camS.fieldOfView + " pos=" + camS.transform.position + " rot=" + camS.transform.rotation.eulerAngles;
                    if (visMerchant != null) sl += " | merchant@" + visMerchant.transform.position + " scr=" + camS.WorldToScreenPoint(visMerchant.transform.position + Vector3.up * 0.5f);
                    if (visFarmer != null) sl += " | farmer@" + visFarmer.position + " scr=" + camS.WorldToScreenPoint(visFarmer.position + Vector3.up * 0.5f);
                    Debug.Log(sl);
                }
            }
            if (visMode == "night")
            {
                TimeManager tmw = AManager<TimeManager>.getInstance();
                UnitManager umw = AManager<UnitManager>.getInstance();
                string pos = "";
                foreach (APlayableEntity u in cp.units) pos += u.name + "@" + u.transform.position + " ";
                Debug.Log("TNS_VIS night post: time=" + tmw.time + " hour=" + tmw.hour + " sun=" + tmw.sunLight.GetComponent<Light>().color + " moon=" + tmw.moonLight.GetComponent<Light>().color + " ambient=" + RenderSettings.ambientLight + " fog=" + RenderSettings.fog + " units: " + pos);
                foreach (Light lv in FindObjectsOfType<Light>())
                    Debug.Log("TNS_VIS light: " + lv.name + " en=" + lv.enabled + " type=" + lv.type + " inten=" + lv.intensity + " range=" + lv.range + " color=" + lv.color + " shadow=" + lv.shadowStrength);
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

    // --update-check <file.json>: run the GitHub release check once, write the
    // result and exit (no download). Debug mode for the updater, like Shoot/SelfTest.
    public void UpdateCheck(string path)
    {
        StartCoroutine(TnsUpdate.FetchLatest(info =>
        {
            string json = "{\n"
                + "  \"local\": \"" + TnsUpdate.LocalVersion() + "\",\n"
                + "  \"latest\": " + Q(info.tag) + ",\n"
                + "  \"asset\": " + Q(info.assetUrl) + ",\n"
                + "  \"delta\": " + (info.delta ? "true" : "false") + ",\n"
                + "  \"update_available\": " + (info.hasUpdate ? "true" : "false") + ",\n"
                + "  \"error\": " + Q(info.error) + "\n"
                + "}\n";
            File.WriteAllText(path, json);
            Debug.Log("CraftDriver: update-check -> " + path);
            Application.Quit();
        }));
    }

    static string Q(string s) => s == null ? "null" : "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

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
            for (int x = 0; x < cm.chunkArray.GetLength(0) && dumped < 3; x++)
            for (int y = 0; y < cm.chunkArray.GetLength(1) && dumped < 3; y++)
            for (int z = 0; z < cm.chunkArray.GetLength(2) && dumped < 3; z++)
            {
                ChunkData cd = cm.chunkArray[x, y, z];
                if (cd == null || cd.chunkObj == null) continue;
                MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || mf.sharedMesh.vertexCount < 8) continue;
                Mesh mesh = mf.sharedMesh;
                if (mesh.name == "fullStoneMesh") continue;
                Vector3[] vs = mesh.vertices;
                Color[] cs = mesh.colors;
                Vector4[] ts = mesh.tangents;
                Vector3[] ns = mesh.normals;
                sb.AppendLine("== chunk " + x + "," + y + "," + z + " mesh=" + mesh.name + " verts=" + mesh.vertexCount + " hasUV=" + (mesh.uv != null && mesh.uv.Length > 0));
                // top-face vertices (the 4-layer transition faces): first 6 with |ny|>0.5
                int shown = 0;
                for (int v = 0; v < vs.Length && shown < 6; v++)
                {
                    if (ns == null || Mathf.Abs(ns[v].y) <= 0.5f) continue;
                    sb.AppendLine(string.Format("  top v{0} pos={1} color={2} uv0={3} tang={4}", v, vs[v], cs != null ? cs[v] : Color.black,
                        mesh.uv != null && mesh.uv.Length > v ? mesh.uv[v] : Vector2.zero,
                        ts != null && ts.Length > v ? ts[v] : Vector4.zero));
                    shown++;
                }
                if (shown == 0)
                    for (int v = 0; v < 4 && v < vs.Length; v++)
                        sb.AppendLine(string.Format("  v{0} pos={1} color={2} uv0={3} tang={4}", v, vs[v], cs != null ? cs[v] : Color.black,
                            mesh.uv != null && mesh.uv.Length > v ? mesh.uv[v] : Vector2.zero,
                            ts != null && ts.Length > v ? ts[v] : Vector4.zero));
                dumped++;
            }
        }
        // QA: runtime truth about the 4-layer top faces across ALL chunks:
        // how many top vertices carry nonzero layer uvs and what sits in the
        // atlas there (magenta sentinel would poison the whole face).
        // TNS_SCAN=1: the scan walks millions of vertices and pushes DumpDiag
        // past the platform's 90 s self-test window - opt-in diag only
        if (cm != null && cm.chunkArray != null && tm != null && tm.mainTexture != null
            && System.Environment.GetEnvironmentVariable("TNS_SCAN") == "1")
        {
            Texture2D atlas2 = tm.mainTexture;
            int tops = 0, withBa = 0, withT1 = 0, withT2 = 0, magentaSamp = 0, dumpPatch = 0;
            string sampleUv = "";
            var layerUv = new System.Collections.Generic.Dictionary<string, int>();
            for (int x = 0; x < cm.chunkArray.GetLength(0); x++)
            for (int y = 0; y < cm.chunkArray.GetLength(1); y++)
            for (int z = 0; z < cm.chunkArray.GetLength(2); z++)
            {
                ChunkData cd = cm.chunkArray[x, y, z];
                if (cd == null || cd.chunkObj == null) continue;
                MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                Mesh mesh = mf.sharedMesh;
                Vector3[] vs = mesh.vertices;
                Color[] cs = mesh.colors;
                Vector4[] ts = mesh.tangents;
                Vector3[] ns = mesh.normals;
                if (cs == null || ns == null || ns.Length != vs.Length) continue;
                for (int v = 0; v < vs.Length; v++)
                {
                    if (Mathf.Abs(ns[v].y) <= 0.5f) continue;
                    tops++;
                    bool ba = System.Math.Abs(cs[v].b) > 1e-7f || System.Math.Abs(cs[v].a) > 1e-7f;
                    bool t1 = ts != null && (System.Math.Abs(ts[v].x) > 1e-7f || System.Math.Abs(ts[v].y) > 1e-7f);
                    bool t2 = ts != null && (System.Math.Abs(ts[v].z) > 1e-7f || System.Math.Abs(ts[v].w) > 1e-7f);
                    if (ba) withBa++;
                    if (t1) withT1++;
                    if (t2) withT2++;
                    if (ts != null && t2 && sampleUv == "")
                        sampleUv = "(" + ts[v].z + "," + ts[v].w + ")";
                    // sample atlas at each nonzero layer uv of this vertex
                    // (every 8th vertex: GetPixel is a CPU copy, millions of
                    // tops would blow the self-test watchdog)
                    if (ts != null && (v & 7) == 0)
                    {
                        foreach (Vector2 uv in new Vector2[] { new Vector2(cs[v].b, cs[v].a), ts != null ? new Vector2(ts[v].x, ts[v].y) : Vector2.zero, ts != null ? new Vector2(ts[v].z, ts[v].w) : Vector2.zero })
                        {
                            if (System.Math.Abs(uv.x) <= 1e-7f && System.Math.Abs(uv.y) <= 1e-7f) continue;
                            int ax = (int)(uv.x * (float)atlas2.width), ay = (int)(uv.y * (float)atlas2.height);
                            if (ax < 0 || ay < 0 || ax >= atlas2.width || ay >= atlas2.height) continue;
                            Color p = atlas2.GetPixel(ax, ay);
                            if (p.r > 0.7f && p.b > 0.7f && p.g < 0.3f) magentaSamp++;
                            // find the grey-patch faces: brown base + grey layer
                            Color pb = atlas2.GetPixel(Mathf.Clamp((int)(cs[v].r * atlas2.width), 0, atlas2.width - 1), Mathf.Clamp((int)(cs[v].g * atlas2.height), 0, atlas2.height - 1));
                            if (pb.r > 0.45f && pb.r < 0.65f && pb.g > 0.3f && pb.g < 0.48f && pb.b < 0.3f
                                && p.r > 0.38f && p.r < 0.58f && p.g > 0.3f && p.g < 0.48f && p.b > 0.26f && p.b < 0.45f
                                && dumpPatch < 10)
                            {
                                dumpPatch++;
                                sb.AppendLine(string.Format("  patchv pos={0} color={1} uv0={2} tang={3}", vs[v], cs[v],
                                    mesh.uv != null && mesh.uv.Length > v ? mesh.uv[v] : Vector2.zero,
                                    ts != null && ts.Length > v ? ts[v] : Vector4.zero));
                            }
                            string key = (ax / 16) + ":" + (ay / 16);
                            layerUv.TryGetValue(key, out int cc);
                            layerUv[key] = cc + 1;
                        }
                    }
                }
            }
            sb.AppendLine("== top-face layer scan: tops=" + tops + " withBa=" + withBa + " withT1=" + withT1 + " withT2=" + withT2 + " magentaSamp=" + magentaSamp + " sampleT2uv=" + sampleUv);
            int shownSlots = 0;
            foreach (var kv in System.Linq.Enumerable.OrderByDescending(layerUv, (System.Collections.Generic.KeyValuePair<string, int> e) => e.Value))
            {
                if (shownSlots++ > 40) break;
                int n = kv.Key.IndexOf(':');
                int sx = int.Parse(kv.Key.Substring(0, n)), sy = int.Parse(kv.Key.Substring(n + 1));
                int cx = Mathf.Min(sx * 16 + 8, atlas2.width - 1), cy = Mathf.Min(sy * 16 + 8, atlas2.height - 1);
                Color pc = atlas2.GetPixel(cx, cy);
                sb.AppendLine("  layerSlot " + kv.Key + " n=" + kv.Value + " rgb=" + pc.r * 255 + "," + pc.g * 255 + "," + pc.b * 255 + "," + pc.a * 255);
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

    // Phase marks in the player log: which phase ate the clock when a check
    // times out (wall seconds from process start, same clock as the watchdog).
    void TMark(string phase) { Debug.Log("CraftRuntime: " + phase + " t=" + CraftRuntime.WallSeconds() + "s"); }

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
