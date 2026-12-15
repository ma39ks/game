using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.Event;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

// Network layer for 2-player co-op: one settlement per player on one shared map.
// Host is authoritative: it simulates the world and pushes snapshots; the client
// sends commands (move orders, designations, wagon placement, diplomacy, save).
// Sync = the game's own save format (GameSave sections) + a compact unit delta.
[Serializable]
public class NetCommand
{
	public string t;          // move | wagon | desig | diplo | save | ready
	public int id;            // unit netId (move)
	public int[] c;           // chunk coords
	public int[] b;           // block coords (move) / start pick (wagon)
	public float[] p;         // world position (wagon)
	public int[][] coords;    // designation coordinates [cx,cy,cz,bx,by,bz]
	public float[] scale;     // designation box scale
	public string type;       // designation eDesignType / unit type
	public int tile;          // build tile (block id)
	public int crop;          // farm crop (block id)
	public string text;       // event text
	public string a;          // diplomacy action
	public int to;            // diplomacy target slot
	public int[][] give;      // trade: [resId, qty]
	public int[][] want;      // trade: [resId, qty]
	public int res;           // trade resource
	public int qty;           // trade quantity
}

public class NetManager : AManager<NetManager>, Timber_and_Stone.API.Event.IEventListener
{
	public const int Port = 7777;
	public const int MinWagonBlocks = 20;

	public const byte F_HELLO = 1;
	public const byte F_WELCOME = 2;
	public const byte F_SNAP_FULL = 3;
	public const byte F_SNAP_UNITS = 4;
	public const byte F_CMD = 5;
	public const byte F_EVT = 6;
	public const byte F_BYE = 7;

	public int Mode;                 // 0 off, 1 host, 2 client
	public int LocalSlot;            // 0 = host player, 1 = guest player
	public string PlayerName = "Player";
	public string HostName = "Host";
	public string GuestName = "";
	public bool ClientConnected;
	public bool GuestPlaced;         // guest wagon placed
	public bool NetPaused;           // pause-lock engaged
	public bool TerrainDirty;
	public bool StructDirty;
	public float UnitsTimer;
	public float FullTimer;
	public float LastFullAt;
	public string NetStatus = "";    // status line shown in menu/join screens

	private TcpListener listener;
	private Thread acceptThread;
	private Thread readThread;
	private NetworkStream connStream;      // host: client stream; client: host stream
	private readonly object sendLock = new object();
	private ConcurrentQueue<byte[]> inbound = new ConcurrentQueue<byte[]>();
	private byte[] frameBuf = new byte[1 << 20];
	private int framePos;
	private int frameNeed = -1;

	public static NetManager Active => getInstance();

	public bool IsHost => Mode == 1;

	public bool IsClient => Mode == 2;

	public bool NetActive => Mode != 0;

	protected override void Awake()
	{
		base.Awake();
		if (!GameSave.sections.ContainsKey("vanilla.diplomacy"))
		{
			GameSave.sections.Add("vanilla.diplomacy", new DiplomacyManager.SaveSection());
		}
	}

	private void Start()
	{
		EventManager.getInstance().Register(this);
	}

	// dirty flags: the host pushes a full snapshot when terrain or structures changed
	[Timber_and_Stone.API.Event.EventHandler(Timber_and_Stone.API.Event.Priority.Monitor)]
	public void OnBlockChanged(Timber_and_Stone.API.Event.Task.EventWalkBlock evt)
	{
		if (IsHost)
		{
			TerrainDirty = true;
		}
	}

	[Timber_and_Stone.API.Event.EventHandler(Timber_and_Stone.API.Event.Priority.Monitor)]
	public void OnStructureChanged(Timber_and_Stone.API.Event.EventStructureFactionChange evt)
	{
		if (IsHost)
		{
			StructDirty = true;
		}
	}

	private void OnDestroy()
	{
		Shutdown();
	}

	// ---------- slots / factions ----------

	// Faction object standing for a player slot: slot 0 is the host player,
	// slot 1 the guest. The local ControlPlayer is whichever slot we are.
	public IFaction SlotFaction(int slot)
	{
		ControlPlayer cp = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (slot == LocalSlot)
		{
			return cp;
		}
		PlayerFaction pf = AManager<WorldManager>.getInstance().NetPlayerFaction(slot);
		return pf;
	}

	public int SlotOf(IFaction faction)
	{
		if (faction == null)
		{
			return -1;
		}
		ControlPlayer cp = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (faction == cp)
		{
			return LocalSlot;
		}
		PlayerFaction pf = faction as PlayerFaction;
		return pf != null ? pf.slot : -1;
	}

	public static bool IsPlayerFaction(IFaction faction)
	{
		return faction is ControlPlayer || faction is PlayerFaction;
	}

	// ---------- host ----------

	public void HostStart()
	{
		Mode = 1;
		LocalSlot = 0;
		HostName = AManager<WorldManager>.getInstance().settlementName;
		PlayerName = HostName;
		listener = new TcpListener(IPAddress.Any, Port);
		for (int attempt = 0; ; attempt++)
		{
			try
			{
				listener.Start();
				break;
			}
			catch (SocketException) when (attempt < 4)
			{
				// shortcut: a crashed startup attempt can hold the port a moment, upgrade to a fixed wait if it ever bites twice in a row
				Thread.Sleep(3000);
			}
		}
		acceptThread = new Thread(AcceptLoop)
		{
			IsBackground = true
		};
		acceptThread.Start();
		// best effort: ask the router to map the port (LAN/internet without manual forwarding)
		Thread upnp = new Thread(() => Upnp.MapPort(Port))
		{
			IsBackground = true
		};
		upnp.Start();
		NetStatus = "Hosting on port " + Port + " — waiting for player 2.";
		Debug.Log("NetManager: hosting on " + Port);
	}

	private void AcceptLoop()
	{
		while (listener != null)
		{
			TcpClient tcp;
			try
			{
				tcp = listener.AcceptTcpClient();
			}
			catch (Exception)
			{
				return;
			}
			tcp.NoDelay = true;
			lock (sendLock)
			{
				connStream = tcp.GetStream();
			}
			StartReadThread(connStream);
		}
	}

	private void StartReadThread(NetworkStream stream)
	{
		readThread = new Thread(() => ReadLoop(stream))
		{
			IsBackground = true
		};
		readThread.Start();
	}

	private void ReadLoop(NetworkStream stream)
	{
		byte[] len = new byte[4];
		while (stream != null)
		{
			int read;
			try
			{
				read = ReadExact(stream, len, 4);
				if (read < 4)
				{
					break;
				}
				int size = (len[0] << 24) | (len[1] << 16) | (len[2] << 8) | len[3];
				if (size <= 0 || size > (1 << 24))
				{
					break;
				}
				byte[] payload = new byte[size];
				if (ReadExact(stream, payload, size) < size)
				{
					break;
				}
				byte[] frame = new byte[size + 1];
				frame[0] = payload[0];
				Array.Copy(payload, 1, frame, 1, size - 1);
				inbound.Enqueue(frame);
			}
			catch (Exception)
			{
				break;
			}
		}
		if (IsHost)
		{
			ClientConnected = false;
			NetStatus = "Player disconnected.";
			Debug.Log("NetManager: client stream ended");
		}
	}

	private static int ReadExact(Stream stream, byte[] buf, int count)
	{
		int total = 0;
		while (total < count)
		{
			int n = stream.Read(buf, total, count - total);
			if (n <= 0)
			{
				break;
			}
			total += n;
		}
		return total;
	}

	// ---------- client ----------

	public void ClientConnect(string ip, string name)
	{
		PlayerName = name;
		Mode = 2;
		LocalSlot = 1;
		try
		{
			TcpClient tcp = new TcpClient();
			tcp.NoDelay = true;
			tcp.Connect(ip, Port);
			connStream = tcp.GetStream();
		}
		catch (Exception ex)
		{
			Mode = 0;
			connStream = null;
			NetStatus = "Connection failed: " + ex.Message;
			return;
		}
		StartReadThread(connStream);
		Send(F_HELLO, Encoding.UTF8.GetBytes(JsonUtility.ToJson(new NetCommand
		{
			t = "hello",
			type = PlayerName
		})));
		NetStatus = "Connected to " + ip + ":" + Port;
		Debug.Log("NetManager: connected to " + ip);
	}

	// ---------- send ----------

	private void Send(byte type, byte[] payload)
	{
		NetworkStream stream;
		lock (sendLock)
		{
			stream = connStream;
		}
		if (stream == null)
		{
			return;
		}
		try
		{
			byte[] frame = new byte[payload.Length + 5];
			int size = payload.Length + 1;
			frame[0] = (byte)(size >> 24);
			frame[1] = (byte)(size >> 16);
			frame[2] = (byte)(size >> 8);
			frame[3] = (byte)size;
			frame[4] = type;
			Array.Copy(payload, 0, frame, 5, payload.Length);
			lock (sendLock)
			{
				stream.Write(frame, 0, frame.Length);
				stream.Flush();
			}
		}
		catch (Exception)
		{
		}
	}

	public void SendCommand(NetCommand cmd)
	{
		if (!IsClient)
		{
			return;
		}
		Send(F_CMD, Encoding.UTF8.GetBytes(JsonUtility.ToJson(cmd)));
	}

	public void SendEvent(string json)
	{
		if (!IsHost)
		{
			return;
		}
		Send(F_EVT, Encoding.UTF8.GetBytes(json));
	}

	public void Notify(string text)
	{
		SendEvent("{\"t\":\"notify\",\"text\":\"" + text.Replace("\"", "'") + "\"}");
		AManager<GUIManager>.getInstance().AddTextLine(text);
	}

	// client-side command helpers
	public void CommandMove(int netId, Vector3i chunk, Vector3i block)
	{
		SendCommand(new NetCommand
		{
			t = "move",
			id = netId,
			c = new int[3] { chunk.x, chunk.y, chunk.z },
			b = new int[3] { block.x, block.y, block.z }
		});
	}

	public void CommandWagon(Vector3 pos, Vector3i chunk, Vector3i block)
	{
		SendCommand(new NetCommand
		{
			t = "wagon",
			p = new float[3] { pos.x, pos.y, pos.z },
			c = new int[3] { chunk.x, chunk.y, chunk.z },
			b = new int[3] { block.x, block.y, block.z }
		});
	}

	public void CommandDesignate(eDesignType type, Vector3 pos, Vector3 scale, int tile, int crop, List<Coordinate> coords)
	{
		int[][] list = new int[coords.Count][];
		for (int i = 0; i < coords.Count; i++)
		{
			list[i] = new int[6]
			{
				coords[i].chunk.x,
				coords[i].chunk.y,
				coords[i].chunk.z,
				coords[i].block.x,
				coords[i].block.y,
				coords[i].block.z
			};
		}
		SendCommand(new NetCommand
		{
			t = "desig",
			type = type.ToString(),
			p = new float[3] { pos.x, pos.y, pos.z },
			scale = new float[3] { scale.x, scale.y, scale.z },
			tile = tile,
			crop = crop,
			coords = list
		});
	}

	public void CommandDiplo(string action, int to, int[][] give, int[][] want)
	{
		SendCommand(new NetCommand
		{
			t = "diplo",
			a = action,
			to = to,
			give = give,
			want = want
		});
	}

	public void CommandSave()
	{
		SendCommand(new NetCommand { t = "save" });
	}

	// ---------- update ----------

	private void Update()
	{
		if (Mode == 0)
		{
			return;
		}
		// drain inbound frames
		while (inbound.Count > 0 && inbound.TryDequeue(out byte[] frame))
		{
			HandleFrame(frame);
		}
		if (IsHost)
		{
			UnitsTimer -= Time.unscaledDeltaTime;
			FullTimer -= Time.unscaledDeltaTime;
			if (UnitsTimer <= 0f)
			{
				UnitsTimer = 1f;
				if (ClientConnected)
				{
					Send(F_SNAP_UNITS, BuildUnitDelta());
				}
			}
			if ((FullTimer <= 0f || TerrainDirty || StructDirty) && Time.time - LastFullAt > 5f && ClientConnected)
			{
				FullTimer = 15f;
				LastFullAt = Time.time;
				TerrainDirty = false;
				StructDirty = false;
				Send(F_SNAP_FULL, Compress(BuildSnapshot()));
			}
			CheckPauseLock();
		}
	}

	private void HandleFrame(byte[] frame)
	{
		byte type = frame[0];
		byte[] payload = new byte[frame.Length - 1];
		Array.Copy(frame, 1, payload, 0, payload.Length);
		switch (type)
		{
		case F_HELLO:
			HandleHello(payload);
			break;
		case F_WELCOME:
			HandleWelcome(payload);
			break;
		case F_SNAP_FULL:
			Decompress(payload, out byte[] raw);
			ApplyFull(raw);
			break;
		case F_SNAP_UNITS:
			ApplyUnitDelta(payload);
			break;
		case F_CMD:
			HostApplyCommand(Encoding.UTF8.GetString(payload));
			break;
		case F_EVT:
			ClientApplyEvent(Encoding.UTF8.GetString(payload));
			break;
		case F_BYE:
			ClientConnected = false;
			NetStatus = "Player disconnected.";
			Debug.Log("NetManager: bye");
			break;
		}
	}

	// ---------- handshake ----------

	private void HandleHello(byte[] payload)
	{
		NetCommand cmd = JsonUtility.FromJson<NetCommand>(Encoding.UTF8.GetString(payload));
		string name = cmd.type;
		if (ClientConnected && !string.IsNullOrEmpty(GuestName) && name != GuestName)
		{
			// a second player tries to join a full game: refuse
			Send(F_EVT, Encoding.UTF8.GetBytes("{\"t\":\"notify\",\"text\":\"Game is full.\"}"));
			return;
		}
		GuestName = name;
		DiplomacyManager.Names[0] = HostName;
		DiplomacyManager.Names[1] = name;
		ClientConnected = true;
		NetStatus = "Connected: " + name;
		Debug.Log("NetManager: client joined: " + name);
		Send(F_WELCOME, Encoding.UTF8.GetBytes(MetaKv()));
		Send(F_SNAP_FULL, Compress(BuildSnapshot()));
		Notify(name + " joined the game.");
		if (NetPaused)
		{
			NetPaused = false;
			AManager<TimeManager>.getInstance().play();
			Notify("Player reconnected — game resumed.");
		}
	}

	private string MetaKv()
	{
		WorldManager wm = AManager<WorldManager>.getInstance();
		StringBuilder sb = new StringBuilder();
		sb.Append("settlement=").Append(wm.settlementName).Append('\n');
		sb.Append("mapSize=").Append(wm.mapSize).Append('\n');
		sb.Append("day=").Append(AManager<TimeManager>.getInstance().day).Append('\n');
		sb.Append("hostName=").Append(HostName).Append('\n');
		sb.Append("guestName=").Append(GuestName).Append('\n');
		sb.Append("guestPlaced=").Append(GuestPlaced).Append('\n');
		sb.Append("localSlot=").Append(LocalSlot).Append('\n');
		sb.Append("relations=").Append(DiplomacyManager.DumpRelations()).Append('\n');
		sb.Append("proposals=").Append(DiplomacyManager.DumpProposals()).Append('\n');
		return sb.ToString();
	}

	private void HandleWelcome(byte[] payload)
	{
		Dictionary<string, string> kv = ParseKv(Encoding.UTF8.GetString(payload));
		HostName = kv.TryGetValue("hostName", out string hostName) ? hostName : "Host";
		GuestName = kv.TryGetValue("guestName", out string guestName) ? guestName : PlayerName;
		PlayerName = GuestName;
		GuestPlaced = kv.TryGetValue("guestPlaced", out string guestPlaced) && guestPlaced == "True";
		DiplomacyManager.Names[0] = HostName;
		DiplomacyManager.Names[1] = PlayerName;
		DiplomacyManager.LoadRelations(kv.TryGetValue("relations", out string rel) ? rel : "");
		DiplomacyManager.LoadProposals(kv.TryGetValue("proposals", out string prop) ? prop : "");
		AManager<WorldManager>.getInstance().settlementName = kv.TryGetValue("settlement", out string s) ? s : "Network Game";
		AManager<WorldManager>.getInstance().mapSize = kv.TryGetValue("mapSize", out string ms) ? ms : "Medium";
	}

	private static Dictionary<string, string> ParseKv(string text)
	{
		Dictionary<string, string> result = new Dictionary<string, string>();
		foreach (string line in text.Split('\n'))
		{
			string[] pair = line.Split(new char[1] { '=' }, 2);
			if (pair.Length == 2 && pair[0] != "")
			{
				result[pair[0].Trim()] = pair[1].Trim();
			}
		}
		return result;
	}

	// ---------- snapshots ----------

	private byte[] BuildSnapshot()
	{
		return GameSave.ToBytes();
	}

	private static byte[] Compress(byte[] data)
	{
		using MemoryStream memory = new MemoryStream();
		using GZipStream gzip = new GZipStream(memory, CompressionMode.Compress);
		gzip.Write(data, 0, data.Length);
		return memory.ToArray();
	}

	private static void Decompress(byte[] data, out byte[] result)
	{
		using MemoryStream input = new MemoryStream(data);
		using GZipStream gzip = new GZipStream(input, CompressionMode.Decompress);
		using MemoryStream output = new MemoryStream();
		gzip.CopyTo(output);
		result = output.ToArray();
	}

	// Compact unit delta: position/hp for existing units (matched by netId),
	// full record for new ones, destroy for gone ones.
	private byte[] BuildUnitDelta()
	{
		MemoryStream ms = new MemoryStream();
		ALivingEntity[] all = UnityEngine.Object.FindObjectsOfType<ALivingEntity>();
		ms.WriteBytes(SaveHelper.GetBytes((ushort)all.Length));
		foreach (ALivingEntity unit in all)
		{
			if (unit == null)
			{
				continue;
			}
			ms.WriteBytes(SaveHelper.GetBytes(unit.netId));
			ms.WriteBytes(SaveHelper.GetBytes((ushort)((unit.faction != null) ? unit.faction.id : 0)));
			ms.WriteBytes(SaveHelper.GetBytes(unit.transform.position.x));
			ms.WriteBytes(SaveHelper.GetBytes(unit.transform.position.y));
			ms.WriteBytes(SaveHelper.GetBytes(unit.transform.position.z));
			ms.WriteBytes(SaveHelper.GetBytes(unit.transform.localRotation.eulerAngles.y));
			ms.WriteBytes(SaveHelper.GetBytes(unit.hitpoints));
			ms.WriteBytes(SaveHelper.GetBytes(unit.maxHP));
			ms.WriteBytes(SaveHelper.GetBytes(unit.fatigue));
			ms.WriteBytes(SaveHelper.GetBytes(unit.hunger));
			ms.WriteBytes(SaveHelper.GetBytes(unit.GetType().ToString()));
			ms.WriteBytes(SaveHelper.GetBytes(unit.unitName));
			AProfession profession = (unit as APlayableEntity)?.getProfession();
			ms.WriteBytes(SaveHelper.GetBytes(profession != null ? profession.GetType().ToString() : ""));
		}
		return ms.ToArray();
	}

	private void ApplyUnitDelta(byte[] data)
	{
		MemoryStream ms = new MemoryStream(data);
		ushort count = SaveHelper.GetUInt16(ms);
		Dictionary<int, ALivingEntity> known = new Dictionary<int, ALivingEntity>();
		foreach (ALivingEntity unit in UnityEngine.Object.FindObjectsOfType<ALivingEntity>())
		{
			known[unit.netId] = unit;
		}
		HashSet<int> seen = new HashSet<int>();
		for (int i = 0; i < count; i++)
		{
			int netId = SaveHelper.GetInt32(ms);
			ushort facId = SaveHelper.GetUInt16(ms);
			float x = SaveHelper.GetSingle(ms);
			float y = SaveHelper.GetSingle(ms);
			float z = SaveHelper.GetSingle(ms);
			float rotY = SaveHelper.GetSingle(ms);
			float hp = SaveHelper.GetSingle(ms);
			float maxHP = SaveHelper.GetSingle(ms);
			float fatigue = SaveHelper.GetSingle(ms);
			float hunger = SaveHelper.GetSingle(ms);
			string typeName = SaveHelper.GetString(ms);
			string name = SaveHelper.GetString(ms);
			string profName = SaveHelper.GetString(ms);
			seen.Add(netId);
			if (known.TryGetValue(netId, out ALivingEntity existing) && existing != null)
			{
				IFaction existF = (facId < 8) ? AManager<WorldManager>.getInstance().factions[facId] : null;
				if (existF != null && !existF.units.Contains(existing))
				{
					// PlayerFaction subscribes to the faction-change event in Start(); units
					// applied before that (full snapshot) miss it, so re-raise via the setter
					existing.faction = null;
					existing.faction = existF;
				}
				existing.transform.position = new Vector3(x, y, z);
				Vector3 angles = existing.transform.localRotation.eulerAngles;
				angles.y = rotY;
				existing.transform.localRotation = Quaternion.Euler(angles);
				existing.hitpoints = hp;
				existing.maxHP = maxHP;
				existing.fatigue = fatigue;
				existing.hunger = hunger;
				if (existing.coordinate != null)
				{
					existing.coordinate = Coordinate.FromWorld(existing.transform.position);
				}
				continue;
			}
			// new unit: spawn it
			ALivingEntity spawned = SpawnUnitByName(typeName);
			if (spawned == null)
			{
				continue;
			}
			spawned.netId = netId;
			spawned.unitName = name;
			spawned.hitpoints = hp;
			spawned.maxHP = maxHP;
			spawned.fatigue = fatigue;
			spawned.hunger = hunger;
			spawned.transform.position = new Vector3(x, y, z);
			spawned.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
			spawned.coordinate = Coordinate.FromWorld(spawned.transform.position);
			IFaction faction = (facId < 8) ? AManager<WorldManager>.getInstance().factions[facId] : null;
			if (faction != null)
			{
				spawned.faction = faction;
			}
			if (spawned is APlayableEntity playable && profName != "")
			{
				Type type = ResolveType(profName);
				if (type != null)
				{
					// SetProfession(Type) only picks from the registered professions dict;
					// a fresh spawn has it empty, so register first like AddHumanUnit does.
					if (playable.getProfession(type) == null)
					{
						playable.addProfession((AProfession)Activator.CreateInstance(type, spawned, 0));
					}
					playable.SetProfession(type);
				}
			}
			known[netId] = spawned;
		}
		Debug.Log("NET delta: count=" + count + " known=" + known.Count + " seen=" + seen.Count);
		if (!IsHost && !GuestPlaced)
		{
			// our settlers alive on the client means the guest settlement is live
			IFaction gf = AManager<WorldManager>.getInstance().factions[7];
			if (gf != null && gf.units.Count > 0)
			{
				GuestPlaced = true;
				AManager<GUIManager>.getInstance().netWagonPlacing = false;
			}
		}
		// units gone from the snapshot (dead / removed)
		foreach (KeyValuePair<int, ALivingEntity> pair in known)
		{
			if (!seen.Contains(pair.Key) && pair.Value != null && pair.Value.isAlive())
			{
				UnityEngine.Object.Destroy(pair.Value.gameObject);
			}
		}
	}

	private ALivingEntity SpawnUnitByName(string typeName)
	{
		// same resolution as UnitData.Load: the saved type name is the full type name
		Type type = Type.GetType(typeName, false);
		if (type == null)
		{
			type = typeof(HumanEntity);
		}
		return AManager<AssetManager>.getInstance().InstantiateUnit(type);
	}

	private static Type ResolveType(string fullName)
	{
		Type type = Type.GetType(fullName, false);
		if (type != null)
		{
			return type;
		}
		foreach (Type candidate in typeof(ALivingEntity).Assembly.GetTypes())
		{
			if (candidate.FullName == fullName)
			{
				return candidate;
			}
		}
		return null;
	}

	// ---------- full apply ----------

	private void ApplyFull(byte[] container)
	{
		ClearWorld();
		GameSave.FromBytes(container);
		TerrainDirty = false;
		StructDirty = false;
		WorldManager wm = AManager<WorldManager>.getInstance();
		wm.campfireObj = null;
		wm.goblinFireObj = null;
		if (!IsHost)
		{
			// entering / re-entering the game from a snapshot
			GUIManager gui = AManager<GUIManager>.getInstance();
			gui.inStartMenu = false;
			gui.inGame = true;
			gui.escapeMenu = -1;
			gui.netWagonPlacing = !GuestPlaced;
			ControlPlayer cp = wm.controllerObj != null ? wm.controllerObj.GetComponent<ControlPlayer>() : null;
			if (cp != null)
			{
				cp.canControl = true;
				cp.SwitchCamera();
				cp.SwitchCamera();
			}
			// latch: if the snapshot already carries a faction-7 wagon, the guest wagon is placed
			foreach (BuildStructure bs in UnityEngine.Object.FindObjectsOfType<BuildStructure>())
			{
				if (bs != null && bs.faction != null && bs.faction.id == 7)
				{
					GuestPlaced = true;
					gui.netWagonPlacing = false;
					break;
				}
			}
			Debug.Log("NET applyfull: units=" + UnityEngine.Object.FindObjectsOfType<ALivingEntity>().Length);
		}
		else
		{
			// host re-applies its own snapshot (file load) - keep menus as they are
		}
		Debug.Log("NetManager: full snapshot applied");
	}

	// Destroy everything the sections will rebuild, so applying a snapshot into a
	// live world replaces state instead of appending to it.
	private void ClearWorld()
	{
		ChunkManager cm = AManager<ChunkManager>.getInstance();
		// units
		foreach (ALivingEntity unit in UnityEngine.Object.FindObjectsOfType<ALivingEntity>())
		{
			UnityEngine.Object.Destroy(unit.gameObject);
		}
		// structures
		foreach (BuildStructure structure in UnityEngine.Object.FindObjectsOfType<BuildStructure>())
		{
			UnityEngine.Object.Destroy(structure.gameObject);
		}
		// designations (zone boxes and block designations)
		foreach (ADesignation designation in UnityEngine.Object.FindObjectsOfType<ADesignation>())
		{
			UnityEngine.Object.Destroy(designation.gameObject);
		}
		DesignManager design = AManager<DesignManager>.getInstance();
		if (design != null)
		{
			design.farmZones = new List<Transform>();
			design.roadZones = new List<Transform>();
			design.livestockZones = new List<Transform>();
			design.hallZone = null;
		}
		DesignationManager desig = AManager<DesignationManager>.getInstance();
		if (desig != null)
		{
			desig.ClearDesignationBlocks();
		}
		// terrain objects (wild wheat / trees / shrubs)
		TerrainObjectManager tom = AManager<TerrainObjectManager>.getInstance();
		if (tom != null)
		{
			tom.ClearTerrainObjects();
		}
		// chunks: destroy old chunk objects, the chunkdata section recreates them
		if (cm.chunkArray != null)
		{
			for (int x = 0; x < cm.chunkArray.GetLength(0); x++)
			{
				for (int y = 0; y < cm.chunkArray.GetLength(1); y++)
				{
					for (int z = 0; z < cm.chunkArray.GetLength(2); z++)
					{
						ChunkData chunk = cm.chunkArray[x, y, z];
						if (chunk != null && chunk.chunkObj != null)
						{
							UnityEngine.Object.Destroy(chunk.chunkObj.gameObject);
						}
					}
				}
			}
			cm.chunkArray = null;
		}
		// faction storages
		ControlPlayer cp = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (cp.storage is ResourceStorage)
		{
			((ResourceStorage)cp.storage).Clear();
		}
		PlayerFaction netA = AManager<WorldManager>.getInstance().NetPlayerFaction(0);
		PlayerFaction netB = AManager<WorldManager>.getInstance().NetPlayerFaction(1);
		foreach (PlayerFaction pf in new PlayerFaction[2] { netA, netB })
		{
			if (pf != null && pf.storage is ResourceStorage)
			{
				((ResourceStorage)pf.storage).Clear();
			}
		}
		// unit manager caches
		UnitManager unitManager = AManager<UnitManager>.getInstance();
		unitManager.deadUnitList = new List<ALivingEntity>();
	}

	// ---------- host: commands ----------

	private void HostApplyCommand(string json)
	{
		NetCommand cmd = JsonUtility.FromJson<NetCommand>(json);
		switch (cmd.t)
		{
		case "move":
		{
			ALivingEntity unit = FindUnitByNetId(cmd.id);
			if (unit != null && unit is APlayableEntity)
			{
				Vector3i chunk = new Vector3i(cmd.c[0], cmd.c[1], cmd.c[2]);
				Vector3i block = new Vector3i(cmd.b[0], cmd.b[1], cmd.b[2]);
				((APlayableEntity)unit).interruptTask();
				((APlayableEntity)unit).interruptTask(new TaskForcedMove((APlayableEntity)unit, chunk, block));
			}
			break;
		}
		case "wagon":
			StartCoroutine(PlaceGuestWagonCo(cmd));
			break;
		case "desig":
			ReplayDesignation(cmd);
			break;
		case "diplo":
			DiplomacyManager.ApplyCommand(cmd, 1);
			SendEvent(DiploEventJson());
			break;
		case "save":
			AManager<WorldManager>.getInstance().SaveGame();
			break;
		}
	}

	public ALivingEntity FindUnitByNetId(int netId)
	{
		foreach (ALivingEntity unit in UnityEngine.Object.FindObjectsOfType<ALivingEntity>())
		{
			if (unit.netId == netId)
			{
				return unit;
			}
		}
		return null;
	}

	// Host places the guest's starting wagon (20-block minimum distance rule)
	// and spawns the guest settlement: 8 settlers + starting materials.
	private System.Collections.IEnumerator PlaceGuestWagonCo(NetCommand cmd)
	{
		WorldManager wm = AManager<WorldManager>.getInstance();
		GUIManager gui = AManager<GUIManager>.getInstance();
		if (gui.mapSelector == null || cmd.p == null || cmd.c == null || cmd.b == null)
		{
			yield break;
		}
		Vector3 pos = new Vector3(cmd.p[0], cmd.p[1], cmd.p[2]);
		Vector3i chunk = new Vector3i(cmd.c[0], cmd.c[1], cmd.c[2]);
		Vector3i block = new Vector3i(cmd.b[0], cmd.b[1], cmd.b[2]);
		// snap the wagon onto the terrain surface: scan the column down from the top
		ChunkManager cmSnap = AManager<ChunkManager>.getInstance();
		Timber_and_Stone.Coordinate col = Timber_and_Stone.Coordinate.FromWorld(pos);
		for (int by = (int)(AManager<WorldManager>.getInstance().topHeight / cmSnap.voxelSize) + 2; by > 0; by--)
		{
			Timber_and_Stone.Coordinate probe2 = Timber_and_Stone.Coordinate.FromBlock(col.absolute.x, by, col.absolute.z);
			if (cmSnap.GetBlock(probe2).properties != Timber_and_Stone.Blocks.BlockProperties.BlockAir)
			{
				pos = new Vector3(pos.x, by * cmSnap.voxelSize, pos.z);
				chunk = Coordinate.FromWorld(pos).chunk;
				block = Coordinate.FromWorld(pos).block;
				break;
			}
		}
		Debug.Log("NET wagon snapped to " + pos + " chunk " + chunk + " block " + block);
		Debug.Log("NET wagon at " + pos + " chunk " + chunk + " block " + block);
		// 20-block rule: no other player's wagon closer than MinWagonBlocks
		IFaction guest = SlotFaction(1);
		foreach (BuildStructure wagon in UnityEngine.Object.FindObjectsOfType<BuildStructure>())
		{
			if (wagon.transform.tag != "Wagon" || wagon.faction == guest)
			{
				continue;
			}
			Coordinate a = Coordinate.FromWorld(wagon.transform.position);
			Coordinate b = Coordinate.FromWorld(pos);
			float dx = a.block.x - b.block.x;
			float dy = a.block.y - b.block.y;
			float dz = a.block.z - b.block.z;
			if (Mathf.Sqrt(dx * dx + dy * dy + dz * dz) < MinWagonBlocks)
			{
				Notify("Too close to the other wagon — pick a spot at least " + MinWagonBlocks + " blocks away.");
				yield break;
			}
		}
		// instantiate the selector (its Start() creates the wagon), commit the wagon
		Transform selector = UnityEngine.Object.Instantiate(gui.mapSelector, Vector3.zero, Quaternion.identity) as Transform;
		StartSelector startSelector = selector.GetComponent<StartSelector>();
		yield return null;
		Transform wagonTransform = startSelector.wagon;
		wagonTransform.position = pos;
		BuildStructure guestWagon = wagonTransform.GetComponent<BuildStructure>();
		Debug.Log("NET wagon commit: ssp");
		guestWagon.SetStartPositions(chunk, block);
		Debug.Log("NET wagon commit: choosing");
		guestWagon.choosing = false;
		guestWagon.RenderTextured();
		Debug.Log("NET wagon commit: rendered");
		guestWagon.isBuilt = true;
		Debug.Log("NET wagon commit: addblocks");
		try
		{
			guestWagon.AddBlocks(98);
		}
		catch (Exception ex)
		{
			Debug.Log("NET wagon AddBlocks failed at " + pos + ": " + ex.Message);
		}
		Debug.Log("NET wagon commit: faction");
		guestWagon.faction = guest;
		GuestPlaced = true;
		UnityEngine.Object.Destroy(selector.gameObject);
		// guest settlers + starting materials
		Debug.Log("NET wagon tail: units");
		wm.CreateNewWorldUnits(pos, guest);
		Debug.Log("NET wagon tail: mats");
		wm.CreateStartMats(guest.storage);
		Notify(GuestName + "'s settlers have arrived.");
		Debug.Log("NET wagon tail: snapshot");
		// immediate full snapshot so both sides see the new settlement
		Send(F_SNAP_FULL, Compress(BuildSnapshot()));
		Debug.Log("NET wagon tail: done guestUnits placed");
	}

	// Replay a client designation on the host through the same DesignManager path.
	private void ReplayDesignation(NetCommand cmd)
	{
		ControlPlayer cp = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		eDesignType type;
		if (!Enum.TryParse(cmd.type, out type))
		{
			return;
		}
		Transform prefab;
		switch (type)
		{
		case eDesignType.FARM:
			prefab = cp.FarmDesignationSelector;
			break;
		case eDesignType.HALL:
			prefab = cp.HallDesignationSelector;
			break;
		case eDesignType.LIVESTOCK:
			prefab = cp.LivestockDesignationSelector;
			break;
		default:
			prefab = cp.GenericDesignationSelector;
			break;
		}
		if (prefab == null)
		{
			return;
		}
		Vector3 pos = (cmd.p != null) ? new Vector3(cmd.p[0], cmd.p[1], cmd.p[2]) : Vector3.zero;
		Transform box = UnityEngine.Object.Instantiate(prefab, pos, Quaternion.identity) as Transform;
		if (cmd.scale != null)
		{
			box.localScale = new Vector3(cmd.scale[0], cmd.scale[1], cmd.scale[2]);
		}
		if (type == eDesignType.CHOP)
		{
			box.tag = "Chop Designation";
		}
		ADesignation designation = box.GetComponent<ADesignation>();
		if (designation != null && cmd.coords != null)
		{
			foreach (int[] coord in cmd.coords)
			{
				designation.AddCoordinate(Coordinate.FromChunkBlock(new Vector3(coord[0], coord[1], coord[2]), new Vector3(coord[3], coord[4], coord[5])));
			}
		}
		GenericDesignation generic = box.GetComponent<GenericDesignation>();
		if (generic != null)
		{
			generic.designType = type;
			generic.tile = cmd.tile;
		}
		FarmDesignation farm = box.GetComponent<FarmDesignation>();
		if (farm != null)
		{
			farm.crop = cmd.crop;
		}
		AManager<DesignManager>.getInstance().AddDesignation(box, type);
		TerrainDirty = true;
	}

	// ---------- client: events ----------

	private void ClientApplyEvent(string json)
	{
		NetCommand cmd = JsonUtility.FromJson<NetCommand>(json);
		switch (cmd.t)
		{
		case "notify":
			AManager<GUIManager>.getInstance().AddTextLine(cmd.text);
			break;
		case "diplo":
			DiplomacyManager.Names[0] = HostName;
			DiplomacyManager.Names[1] = PlayerName;
			DiplomacyManager.LoadRelations(cmd.type);
			DiplomacyManager.LoadProposals(cmd.text);
			break;
		}
	}

	public string DiploEventJson()
	{
		return "{\"t\":\"diplo\",\"type\":\"" + DiplomacyManager.DumpRelations() + "\",\"text\":\"" + DiplomacyManager.DumpProposals() + "\"}";
	}

	// ---------- pause lock ----------

	// A settlement with living settlers must stay connected: if the guest drops
	// out, the game pauses until they reconnect.
	private void CheckPauseLock()
	{
		if (!GuestPlaced)
		{
			return;
		}
		IFaction guest = SlotFaction(1);
		int alive = 0;
		if (guest != null)
		{
			foreach (ALivingEntity unit in guest.units)
			{
				if (unit.isAlive())
				{
					alive++;
				}
			}
		}
		bool guestActive = alive > 0;
		if (guestActive && !ClientConnected && !NetPaused)
		{
			NetPaused = true;
			AManager<TimeManager>.getInstance().pause();
			AManager<GUIManager>.getInstance().AddTextLine("Player 2 disconnected — game paused until they reconnect.");
		}
		else if (ClientConnected && NetPaused)
		{
			NetPaused = false;
			AManager<TimeManager>.getInstance().play();
			AManager<GUIManager>.getInstance().AddTextLine("Player reconnected — game resumed.");
		}
	}

	// ---------- shutdown / disconnect ----------

	public void Shutdown()
	{
		try
		{
			if (connStream != null)
			{
				connStream.Close();
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (listener != null)
			{
				listener.Stop();
			}
		}
		catch (Exception)
		{
		}
		connStream = null;
		listener = null;
		ClientConnected = false;
		Mode = 0;
		NetPaused = false;
		inbound = new ConcurrentQueue<byte[]>();
	}

	public void HostDisconnect()
	{
		if (IsHost)
		{
			Send(F_BYE, Array.Empty<byte>());
		}
		else if (IsClient)
		{
			Send(F_BYE, Array.Empty<byte>());
		}
		Shutdown();
		Mode = 0;
	}

	// dirty hooks (called from event listeners / block changes)
	public void MarkTerrainDirty()
	{
		TerrainDirty = true;
	}

	public void MarkStructDirty()
	{
		StructDirty = true;
	}
}