using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using Process = System.Diagnostics.Process;
using ProcessStartInfo = System.Diagnostics.ProcessStartInfo;

// Auto-update from GitHub Releases (ma39ks/game), the project's own repo:
//
//   * every build stamps its version into <game>/version.txt (CraftBuild);
//   * a normal launch checks the latest release tag and offers the update;
//   * the download lands in <game>/update/staging and the new build is swapped
//     in and launched right away -- no second click, no wait for the next
//     launch (renames keep the running process alive on its old inodes);
//     saves/ are copied over the fresh build's saves so nothing is lost;
//   * incremental: when the release carries a delta zip for the installed
//     version (TimberAndStone-<plat>.delta.<baseTag>.zip -- changed files
//     only, plus delta.json {baseTag, targetTag, deleted[]}), the delta is
//     overlaid onto a copy of the running folder instead of downloading the
//     whole build (TnsUpdate.StageDelta);
//   * the checkbox "Check for updates on startup." in Options toggles it
//     (PlayerPrefs, independent of saves/config.sav so old configs keep working).
//
// Debug knobs: TNS_UPDATE_AUTO=1 installs without asking; --update-check <file.json>
// writes the check result and exits (no download).
public static class TnsUpdate
{
	public const string RepoApi = "https://api.github.com/repos/ma39ks/game/releases/latest";
	const string PrefKey = "TNS_UpdateCheck";
	const string SkipKey = "TNS_UpdateSkip";

	// The command the game was launched with (set by CraftRuntime before anything
	// moves), so an installed update can relaunch us through the same entry point.
	public static string LaunchCmd;

	public static string GameDir => Directory.GetParent(Application.dataPath).FullName;

	public static bool CheckOnStart
	{
		get => PlayerPrefs.GetInt(PrefKey, 1) == 1;
		set => PlayerPrefs.SetInt(PrefKey, value ? 1 : 0);
	}

	public static string SkippedTag
	{
		get => PlayerPrefs.GetString(SkipKey, "");
		set => PlayerPrefs.SetString(SkipKey, value);
	}

	public static string LocalVersion()
	{
		try { return File.ReadAllText(Path.Combine(GameDir, "version.txt")).Trim(); }
		catch { return "0.0.0"; }
	}

	// Dotted numeric compare, leading "v" ignored; non-numeric segments count as 0.
	public static int CompareVersions(string a, string b)
	{
		string[] pa = (a ?? "0").Trim().TrimStart('v', 'V').Split('.');
		string[] pb = (b ?? "0").Trim().TrimStart('v', 'V').Split('.');
		int n = Math.Max(pa.Length, pb.Length);
		for (int i = 0; i < n; i++)
		{
			int va = Seg(pa, i), vb = Seg(pb, i);
			if (va != vb) return va < vb ? -1 : 1;
		}
		return 0;
	}

	static int Seg(string[] parts, int i)
	{
		if (i >= parts.Length) return 0;
		Match m = Regex.Match(parts[i], @"^[0-9]+");
		return m.Success ? int.Parse(m.Value) : 0;
	}

	public class UpdateInfo
	{
		public string tag;
		public string assetName;
		public string assetUrl;
		public string error;
		public bool hasUpdate;
		public bool delta; // true when a delta zip for the installed version was picked
	}

	// GET the latest release; pick the zip asset for this platform.
	public static IEnumerator FetchLatest(Action<UpdateInfo> done)
	{
		UpdateInfo info = new UpdateInfo();
		using (UnityWebRequest req = new UnityWebRequest(RepoApi))
		{
			req.downloadHandler = new DownloadHandlerBuffer();
			req.SetRequestHeader("User-Agent", "TimberAndStone-Updater");
			yield return req.Send();
			while (!req.isDone) yield return null;
			if (req.result != UnityWebRequest.Result.Success)
			{
				info.error = req.responseCode == 404
					? "no releases published yet (HTTP 404)"
					: "GitHub API: " + req.error + " (HTTP " + req.responseCode + ")";
				done(info);
				yield break;
			}
			string json = req.downloadHandler.text;
			Match tag = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
			info.tag = tag.Success ? tag.Groups[1].Value : null;
			// Assets appear as {"name": "...", ... "browser_download_url": "..."};
			// pair names with urls by order and keep the one for our platform.
			// Prefer a delta zip whose base is exactly the installed version
			// (only the diff downloads); else the platform's full zip; else any.
			// The release object itself carries a "name" field too; pair asset
			// names with asset urls from the "assets" array on, or every name
			// runs one asset behind its url (assetName in --update-check).
			int assetsAt = json.IndexOf("\"assets\"");
			MatchCollection names = Regex.Matches(assetsAt >= 0 ? json.Substring(assetsAt) : json, "\"name\"\\s*:\\s*\"([^\"]+)\"");
			MatchCollection urls = Regex.Matches(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]+)\"");
			bool win = Application.platform == RuntimePlatform.WindowsPlayer;
			string hint = win ? "win" : "linux";
			string deltaSuffix = ".delta.v" + LocalVersion().TrimStart('v', 'V') + ".zip";
			for (int i = 0; i < urls.Count && i < names.Count; i++)
			{
				string url = urls[i].Groups[1].Value;
				if (!url.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) continue;
				if (url.IndexOf(hint, StringComparison.OrdinalIgnoreCase) < 0) continue;
				if (url.EndsWith(deltaSuffix, StringComparison.OrdinalIgnoreCase))
				{
					info.assetName = names[i].Groups[1].Value;
					info.assetUrl = url;
					info.delta = true;
					break;
				}
				if (info.assetUrl == null
					&& url.IndexOf(".delta.", StringComparison.OrdinalIgnoreCase) < 0)
				{
					info.assetName = names[i].Groups[1].Value;
					info.assetUrl = url;
				}
			}
			if (info.assetUrl == null)
			{
				for (int i = 0; i < urls.Count; i++)
					if (urls[i].Groups[1].Value.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
					{
						info.assetUrl = urls[i].Groups[1].Value;
						info.assetName = i < names.Count ? names[i].Groups[1].Value : info.assetUrl;
						break;
					}
			}
			info.hasUpdate = info.tag != null && info.assetUrl != null
				&& CompareVersions(info.tag, LocalVersion()) > 0
				&& info.tag != SkippedTag;
		}
		done(info);
	}

	public enum Pending { None, Swapped, External }

	// Swaps a staged update (update/staging from a previous run) into the game
	// folder. Renames keep the running process alive on its old inodes; the caller
	// relaunches. None when there is nothing staged. External when the in-process
	// rename was blocked (a locked folder — Wine rejects directory renames while
	// the process holds files inside; NTFS usually allows it): a helper script
	// waits for our exit, finishes the moves and relaunches the game.
	public static Pending ApplyPending()
	{
		string gd = GameDir;
		string staging = Path.Combine(gd, "update", "staging");
		if (!Directory.Exists(staging)) return Pending.None;
		// A staging left by a run that died mid-copy is a half-tree: swapping
		// it in keeps the old version.txt, the update offers again and the
		// player stays on the old version (reported 1.1.4 -> 1.1.5). The
		// marker is written once staging is complete (UpdateManager.Download);
		// without it, drop the staging and let the next launch re-download.
		if (!File.Exists(Path.Combine(gd, "update", "staging.ok")))
		{
			TryDelete(staging);
			return Pending.None;
		}
		string parent = Path.GetDirectoryName(gd.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
		if (string.IsNullOrEmpty(parent)) return Pending.None; // game at a drive root: skip
		return SwapCore(parent, staging, gd);
	}

	// A .ts_update_new left beside the game by a swap that died halfway (a
	// folder lock on the reporter's Windows, issue #3: the new build waits in a
	// second folder on the desktop while the shortcut keeps opening the old one,
	// issue #5 follow-up) is the new build waiting to be installed: a normal
	// launch adopts it -- same swap, saves merged -- instead of leaving the
	// player on the old version. Only when its version.txt is newer.
	public static bool AdoptOrphan()
	{
		string gd = GameDir;
		string parent = Path.GetDirectoryName(gd.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
		if (string.IsNullOrEmpty(parent)) return false;
		string orphan = Path.Combine(parent, ".ts_update_new");
		if (!Directory.Exists(orphan)) return false;
		string ver;
		try { ver = File.ReadAllText(Path.Combine(orphan, "version.txt")).Trim(); }
		catch { return false; }
		if (CompareVersions(ver, LocalVersion()) <= 0) return false;
		UnityEngine.Debug.Log("TnsUpdate: adopting leftover update v" + ver + " from " + orphan);
		Pending r = SwapCore(parent, orphan, gd);
		if (r == Pending.None) return false;
		Relaunch(r);
		return true;
	}

	// The three moves, from whatever state they are in: staging -> newName
	// (skipped when the source IS the target, i.e. adopting the orphan), then
	// the running folder out and the new one in. Renames keep the running
	// process alive on its old inodes; the caller relaunches. External when a
	// rename was blocked (a locked folder -- Wine rejects directory renames
	// while the process holds files inside; NTFS usually allows it): a helper
	// script finishes the moves and relaunches.
	static Pending SwapCore(string parent, string staging, string gd)
	{
		// A double-click/shortcut launch leaves the player's current directory
		// INSIDE the game folder, and a cwd handle blocks Directory.Move of the
		// folder itself; step out first (the helper and the relaunch set their
		// own working directory anyway).
		try { Directory.SetCurrentDirectory(parent); } catch { }
		string newName = Path.Combine(parent, ".ts_update_new");
		string oldName = Path.Combine(parent, ".ts_update_old");
		bool self = SameDir(newName, staging);
		// A game folder literally named .ts_update_new (played from the orphan)
		// is the running game, not junk; and when adopting, the orphan IS the
		// source -- never delete it as junk.
		if (!self && !SameDir(newName, gd)) TryDelete(newName);
		TryDelete(oldName);
		try
		{
			if (!self) Directory.Move(staging, newName);
			Directory.Move(gd, oldName);
			Directory.Move(newName, gd);
		}
		catch (IOException)
		{
			// External helper: it finishes the moves and relaunches us. If the
			// spawn itself failed, undo the first move -- an orphan folder beside
			// the game is exactly what issue #3's desktop showed -- and let the
			// next launch re-download.
			if (WriteSwapScript(parent, staging, newName, oldName, gd)) return Pending.External;
			if (!self)
			{
				TryDelete(staging);
				try { Directory.Move(newName, staging); } catch { }
			}
			return Pending.None;
		}
		MergeSaves(oldName, gd);
		try { Directory.Delete(oldName, true); }
		catch { /* the old build stays beside the game; the next update clears it */ }
		return Pending.Swapped;
	}

	static bool SameDir(string a, string b)
	{
		char[] seps = { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar };
		try
		{
			return string.Equals(Path.GetFullPath(a).TrimEnd(seps), Path.GetFullPath(b).TrimEnd(seps),
				StringComparison.OrdinalIgnoreCase);
		}
		catch { return a == b; }
	}

	// Saves live in <game>/saves; the fresh build ships its own copy, so the
	// player's files win per name.
	static void MergeSaves(string oldName, string gd)
	{
		string oldSaves = Path.Combine(oldName, "saves");
		if (!Directory.Exists(oldSaves)) return;
		string newSaves = Path.Combine(gd, "saves");
		foreach (string f in Directory.GetFiles(oldSaves, "*", SearchOption.AllDirectories))
		{
			string dst = Path.Combine(newSaves, f.Substring(oldSaves.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
			Directory.CreateDirectory(Path.GetDirectoryName(dst));
			File.Copy(f, dst, true);
		}
	}

	// The external half of ApplyPending: a shell script (beside the game folder)
	// that resumes the moves from whatever state they left behind, merges saves
	// and relaunches through LaunchCmd with our arguments. cmd is started with
	// the script as a RELATIVE name and the parent as working directory: wine's
	// cmd rejects quoted script paths, and a relative unquoted name is the one
	// form both platforms parse (spaces in the path are safe: the directory
	// comes from the create-process call, not the command line). False when the
	// spawn itself threw -- the caller rolls the first move back.
	static bool WriteSwapScript(string parent, string staging, string newName, string oldName, string gd)
	{
		string[] argv = Environment.GetCommandLineArgs();
		int pid = Process.GetCurrentProcess().Id;
		bool win = Application.platform == RuntimePlatform.WindowsPlayer;
		if (win)
		{
			string bat = Path.Combine(parent, ".ts_update_swap.bat");
			string log = Path.Combine(parent, ".ts_update_swap.log");
			string args = string.Join(" ", argv.Skip(1).Select(a => "\"" + a.Replace("\"", "\\\"") + "\""));
			// No pid wait: tasklist is unreliable under wine, and the move retry
			// covers the still-shutting-down window (NTFS allows the rename anyway).
			File.WriteAllText(bat,
				"@echo off\r\n" +
				// Re-spawn detached: the game exits right after Process.Start, and
				// wine kills the just-spawned cmd with the dying console session.
				// The inner cmd gets its own console and outlives the game.
				"if defined TS_SWAP_DETACH goto main\r\n" +
				"set TS_SWAP_DETACH=1\r\n" +
				// The inner cmd must ALREADY run under its own prefix: the game's
				// exit collapses its wineserver session and takes every process of
				// that session with it, including one start.exe just spawned.
				// Relative: wine resolves WINEPREFIX against the cwd (the game
				// folder's parent), and %~dp0's Z:\ form is not a unix path.
				// (wine-only; on Windows this variable is inert.)
				"set WINEPREFIX=.ts_swap_prefix\r\n" +
				"start \"ts-swap\" /min cmd /c call .ts_update_swap.bat\r\n" +
				"exit /b\r\n" +
				$":main\r\n" +
				"setlocal enabledelayedexpansion\r\n" +
				// Leave whatever directory handle the spawning shell holds inside
				// the game folder: a cmd whose cwd IS the game folder makes the
				// move of that folder fail with a sharing violation for all 90
				// retries (seen on the VM 12.12: the test script sat in the
				// folder being moved). The bat lives beside the game folder.
				$"cd /d \"{parent}\"\r\n" +
				$"echo [%TIME%] start > \"{log}\"\r\n" +
				// A hung player instance (e.g. a self-test whose coroutine died)
				// holds the game folder for the whole swap and every move fails
				// with "used by another process" (seen on real Windows 12.12:
				// 90 retries, manual taskkill was the only way through). Kill
				// every player before the moves; the relaunch step below brings
				// the game back after the swap. taskkill under wine is inert-ish
				// (no such process name) and fails silently.
				$"taskkill /IM Game.exe /F >nul 2>&1\r\n" +
				$"ping -n 3 127.0.0.1 >nul\r\n" +
				// The updater exits right after spawning this bat; on Windows the
				// dying game keeps its directory handles for a second or two, and a
				// move that hits them fails with "used by another process". Give it
				// a moment, then retry both moves while the source still exists.
				$"ping -n 4 127.0.0.1 >nul\r\n" +
				$"set /a n1=0\r\n" +
				$":retry1\r\n" +
				$"if exist \"{staging}\" if not exist \"{newName}\" move \"{staging}\" \"{newName}\" >> \"{log}\" 2>&1\r\n" +
				$"if exist \"{staging}\" (\r\n" +
				$"  set /a n1+=1\r\n" +
				$"  if !n1! lss 90 (ping -n 2 127.0.0.1 >nul & goto retry1)\r\n" +
				$")\r\n" +
				$"if not exist \"{gd}\" goto postmove\r\n" +
				"set /a n=0\r\n" +
				":retry\r\n" +
				$"move \"{gd}\" \"{oldName}\" >> \"{log}\" 2>&1\r\n" +
				"if errorlevel 1 (\r\n" +
				"  set /a n+=1\r\n" +
				"  if !n! lss 90 (ping -n 2 127.0.0.1 >nul & goto retry)\r\n" +
				")\r\n" +
				":postmove\r\n" +
				$"if exist \"{newName}\" if not exist \"{gd}\" move \"{newName}\" \"{gd}\" >> \"{log}\" 2>&1\r\n" +
				$"if exist \"{oldName}\\saves\" xcopy \"{oldName}\\saves\\*\" \"{gd}\\saves\\\" /s /y /i /e /q >> \"{log}\" 2>&1\r\n" +
				$"rmdir /s /q \"{oldName}\" >> \"{log}\" 2>&1\r\n" +
				$"rmdir /s /q \"{gd}\\update\" >> \"{log}\" 2>&1\r\n" +
				$"echo [%TIME%] relaunch >> \"{log}\"\r\n" +
				$"start \"\" /d \"{gd}\" \"{LaunchCmd}\" {args} >> \"{log}\" 2>&1\r\n" +
				$"echo [%TIME%] done >> \"{log}\"\r\n" +
				$"del \"%~f0\" >nul 2>nul\r\n" +
				$"del \"{log}\" >nul 2>nul\r\n");
			try
			{
				Process.Start(new ProcessStartInfo("cmd.exe", "/c call .ts_update_swap.bat")
				{ UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = parent });
			}
			catch { return false; }
			return true;
		}
		else
		{
			string sh = Path.Combine(parent, ".ts_update_swap.sh");
			string log = Path.Combine(parent, ".ts_update_swap.log");
			string args = string.Join(" ", argv.Skip(1).Select(a => "'" + a.Replace("'", "'\\''") + "'"));
			File.WriteAllText(sh,
				"#!/bin/sh\n" +
				$"echo \"$(date) start\" > '{log}'\n" +
				"n=0\n" +
				$"while kill -0 {pid} 2>/dev/null; do\n" +
				"  n=$((n+1)); [ $n -lt 120 ] && sleep 0.5\n" +
				"done\n" +
				// Same story as the bat: a hung instance holds the game folder;
				// kill every player left before the moves (we are already dead).
				"pkill -x Game 2>/dev/null\n" +
				"pkill -x Game.real 2>/dev/null\n" +
				"sleep 1\n" +
				$"[ -d '{staging}' ] && [ ! -e '{newName}' ] && mv '{staging}' '{newName}' >> '{log}' 2>&1\n" +
				$"[ -d '{gd}' ] && [ ! -e '{oldName}' ] && mv '{gd}' '{oldName}' >> '{log}' 2>&1\n" +
				$"[ -e '{newName}' ] && [ ! -e '{gd}' ] && mv '{newName}' '{gd}' >> '{log}' 2>&1\n" +
				$"[ -d '{oldName}/saves' ] && cp -a '{oldName}/saves/.' '{gd}/saves/' 2>/dev/null\n" +
				$"rm -rf '{oldName}' '{gd}/update' 2>/dev/null\n" +
				$"echo \"$(date) relaunch\" >> '{log}'\n" +
				$"cd '{gd}' && exec '{LaunchCmd}' {args}\n");
			try
			{
				Process.Start(new ProcessStartInfo("/bin/sh", ".ts_update_swap.sh")
				{ UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = parent });
			}
			catch { return false; }
			return true;
		}
	}

	// Apply + relaunch through the original entry point. True when swapped or
	// handed to the external helper (which relaunches us).
	public static bool InstallAndRelaunch()
	{
		Pending r = ApplyPending();
		if (r == Pending.None) return false;
		Relaunch(r);
		return true;
	}

	// Swapped: start the new build through the entry point we were launched
	// with. External: the helper script relaunches us once we exit.
	static void Relaunch(Pending r)
	{
		if (r == Pending.Swapped)
		{
			ProcessStartInfo psi = new ProcessStartInfo(LaunchCmd)
			{
				WorkingDirectory = GameDir,
				UseShellExecute = false
			};
			string[] args = Environment.GetCommandLineArgs();
			for (int i = 1; i < args.Length; i++) psi.ArgumentList.Add(args[i]);
			Process.Start(psi);
		}
		Application.Quit();
	}

	static void TryDelete(string dir)
	{
		try { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
		catch { }
	}

	// ZipFile.ExtractToDirectory drops unix execute bits, so the extracted player
	// would fail relaunch with EACCES; chmod the entry points back.
	// shortcut: spawns chmod per file; a File.SetUnixFileMode call would do it in-proc.
	public static void MakeExecutable(string staging)
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer) return;
		foreach (string f in new[] { "Game", "Game.real", "Game.x86_64" })
		{
			string p = Path.Combine(staging, f);
			if (!File.Exists(p)) continue;
			try
			{
				using (Process ch = Process.Start(new ProcessStartInfo("chmod", "755 \"" + p + "\"") { UseShellExecute = false }))
					ch.WaitForExit();
			}
			catch { }
		}
	}

	// The delta half of a staged update: the delta zip holds only the files that
	// changed since the base version, but the swap replaces the WHOLE game folder,
	// so staging must end up complete. Copy the running folder into it (saves/ and
	// update/ excluded -- ApplyPending merges the old saves back), overlay the
	// delta, drop the files the new version no longer ships, remove the temp dir.
	public static void StageDelta(string zip, string staging)
	{
		string deltaDir = Path.Combine(Path.GetDirectoryName(staging), "_delta");
		if (Directory.Exists(deltaDir)) Directory.Delete(deltaDir, true);
		ZipFile.ExtractToDirectory(zip, deltaDir);
		DeltaMeta meta = JsonUtility.FromJson<DeltaMeta>(File.ReadAllText(Path.Combine(deltaDir, "delta.json")));
		CopyFresh(GameDir, staging);
		foreach (string f in Directory.GetFiles(deltaDir, "*", SearchOption.AllDirectories))
		{
			string rel = f.Substring(deltaDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			if (rel == "delta.json") continue;
			string dst = Path.Combine(staging, rel);
			Directory.CreateDirectory(Path.GetDirectoryName(dst));
			File.Copy(f, dst, true);
		}
		if (meta != null && meta.deleted != null)
			foreach (string rel in meta.deleted)
			{
				string p = Path.Combine(staging, rel);
				if (File.Exists(p)) File.Delete(p);
			}
		Directory.Delete(deltaDir, true);
	}

	public static void CopyFresh(string src, string dst)
	{
		Directory.CreateDirectory(dst);
		foreach (string d in Directory.GetDirectories(src))
		{
			string name = Path.GetFileName(d);
			if (name == "update" || name == "saves") continue;
			CopyFresh(d, Path.Combine(dst, name));
		}
		foreach (string f in Directory.GetFiles(src))
			File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true);
	}

	[Serializable]
	public class DeltaMeta
	{
		public string baseTag;
		public string targetTag;
		public string[] deleted;
	}
}

// Startup checker and dialog. Spawned by CraftRuntime on normal launches only
// (debug modes --screenshot/--self-test/--full-test/--update-check skip it).
public class UpdateManager : MonoBehaviour
{
	enum State { Checking, UpToDate, Available, Downloading, Error }

	State state = State.Checking;
	TnsUpdate.UpdateInfo info;
	string error;
	float progress;
	GUIStyle boxStyle, labelStyle, buttonStyle;

	void Awake()
	{
		if (Environment.GetEnvironmentVariable("TNS_UPDATE_AUTO") == "1")
			Application.runInBackground = true; // the auto-install must run while unfocused
		StartCoroutine(Check());
	}

	IEnumerator Check()
	{
		// A leftover update folder from a swap that died halfway (issues #3/#5)
		// installs itself on this normal launch before anything asks GitHub.
		if (TnsUpdate.AdoptOrphan()) yield break;
		yield return TnsUpdate.FetchLatest(result =>
		{
			info = result;
			if (result.error != null) { error = result.error; state = State.Error; }
			else if (!result.hasUpdate) state = State.UpToDate;
			else state = State.Available;
			UnityEngine.Debug.Log("TnsUpdate: local " + TnsUpdate.LocalVersion()
				+ " latest " + (result.tag ?? "?") + (result.hasUpdate ? " -> update" : " up to date")
				+ (result.error != null ? " error: " + result.error : ""));
		});
		if (state == State.Available && Environment.GetEnvironmentVariable("TNS_UPDATE_AUTO") == "1")
			StartCoroutine(Download());
	}

	IEnumerator Download()
	{
		state = State.Downloading;
		string dir = Path.Combine(TnsUpdate.GameDir, "update");
		Directory.CreateDirectory(dir);
		string zip = Path.Combine(dir, "download.zip");
		string staging = Path.Combine(dir, "staging");
		long want = 0; // total body bytes, derived while streaming
		using (UnityWebRequest req = new UnityWebRequest(info.assetUrl))
		{
			req.downloadHandler = new DownloadHandlerFile(zip);
			req.SetRequestHeader("User-Agent", "TimberAndStone-Updater");
			yield return req.Send();
			while (!req.isDone)
			{
				progress = req.downloadProgress;
				// DownloadHandlerFile can leave isDone false on a keep-alive
				// connection after the whole body arrived; the byte counters
				// are the source of truth.
				if (progress > 0f) want = (long)(req.downloadedBytes / progress);
				if (want > 0 && (long)req.downloadedBytes >= want) break;
				yield return null;
			}
			if (progress > 0f) want = (long)(req.downloadedBytes / progress);
			bool complete = req.result == UnityWebRequest.Result.Success
				|| (want > 0 && (long)req.downloadedBytes >= want);
			if (!complete)
			{
				error = "download: " + req.error;
				state = State.Error;
				yield break;
			}
		}
		long got = new FileInfo(zip).Length;
		if (want > 0 ? got < want - 1 : got <= 0) // -1: float rounding of want
		{
			error = "download incomplete: " + got + " of " + want + " bytes";
			state = State.Error;
			yield break;
		}
		if (Directory.Exists(staging)) Directory.Delete(staging, true);
		try
		{
			if (info.delta) TnsUpdate.StageDelta(zip, staging);
			else ZipFile.ExtractToDirectory(zip, staging);
		}
		catch (Exception e) { error = "extract: " + e.Message; state = State.Error; yield break; }
		TnsUpdate.MakeExecutable(staging);
		File.Delete(zip);
		File.WriteAllText(Path.Combine(dir, "staging.ok"), info.tag);
		UnityEngine.Debug.Log("TnsUpdate: staged " + info.tag
			+ (info.delta ? " (delta)" : "") + " -> " + staging);
		// The player asked for this update: install it and launch the new build
		// right away -- swap the folders and relaunch (or hand the swap to the
		// external helper and quit), no "restart to install" step.
		if (!TnsUpdate.InstallAndRelaunch())
		{
			error = "install: no staged update found after download";
			state = State.Error;
		}
	}

	void EnsureStyles()
	{
		if (boxStyle != null) return;
		boxStyle = new GUIStyle(GUI.skin.box);
		labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true };
		buttonStyle = GUI.skin.button;
	}

	void OnGUI()
	{
		// Silent while checking and when up to date (the log line stays); the
		// dialog appears only when something needs the player.
		if (state == State.Checking || state == State.UpToDate) return;
		EnsureStyles();
		// Bottom-right corner, not screen centre: the main menu's buttons sit in
		// the middle, and two IMGUI windows there could both take the click.
		Rect r = new Rect(Screen.width - 476f, Screen.height - 216f, 460f, 200f);
		GUI.Box(r, GUIContent.none, boxStyle);
		string local = TnsUpdate.LocalVersion();
		switch (state)
		{
			case State.Checking:
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 16f, r.width - 32f, 48f),
					"Checking for updates... (installed: v" + local + ")", labelStyle);
				break;
			case State.UpToDate:
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 16f, r.width - 32f, 72f),
					"You are up to date (v" + local + ").", labelStyle);
				if (GUI.Button(new Rect(r.xMax - 116f, r.yMax - 44f, 100f, 32f), "Close", buttonStyle))
					enabled = false;
				break;
			case State.Available:
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 16f, r.width - 32f, 96f),
					"New version " + info.tag + " is available. Installed: v" + local + ".\nDownload and install? Saves are kept.", labelStyle);
				if (GUI.Button(new Rect(r.xMin + 16f, r.yMax - 44f, 130f, 32f), "Update", buttonStyle))
					StartCoroutine(Download());
				if (GUI.Button(new Rect(r.xMin + 156f, r.yMax - 44f, 170f, 32f), "Skip this version", buttonStyle))
				{
					TnsUpdate.SkippedTag = info.tag;
					state = State.UpToDate;
				}
				if (GUI.Button(new Rect(r.xMax - 116f, r.yMax - 44f, 100f, 32f), "Close", buttonStyle))
					enabled = false;
				break;
			case State.Downloading:
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 16f, r.width - 32f, 48f),
					"Downloading " + info.tag + "...", labelStyle);
				GUI.Box(new Rect(r.xMin + 16f, r.yMin + 72f, r.width - 32f, 24f), GUIContent.none);
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 72f, (r.width - 32f) * progress, 24f),
					(int)(progress * 100) + "%", labelStyle);
				break;
			case State.Error:
				GUI.Label(new Rect(r.xMin + 16f, r.yMin + 16f, r.width - 32f, 96f),
					"Update check failed:\n" + error, labelStyle);
				if (GUI.Button(new Rect(r.xMax - 116f, r.yMax - 44f, 100f, 32f), "Close", buttonStyle))
					enabled = false;
				break;
		}
	}
}