using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Invasion;
using Timber_and_Stone.Utility;
using UnityEngine;

public class WorldManager : AManager<WorldManager>
{
	public class SaveFileData
	{
		public string file;

		public string name;

		public string size;

		public string units;

		public string day;

		public string date;
	}

	private class WorldManagerSave : ISaveSection
	{
		private WorldManager wm;

		public float priority => -70f;

		public WorldManagerSave(WorldManager worldManager)
		{
			wm = worldManager;
		}

		public void Load(Stream stream, ushort version)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (stream == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array = new byte[256];
			int count;
			while ((count = stream.Read(array, 0, array.Length)) > 0)
			{
				stringBuilder.Append(Encoding.UTF8.GetString(array, 0, count));
			}
			string text = stringBuilder.ToString();
			string[] array2 = text.Split('\n');
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				string[] array4 = text2.Split(new char[1] { '=' }, 2, StringSplitOptions.None);
				if (array4.Length != 2)
				{
					Array.Resize(ref array4, 2);
				}
				array4[0] = array4[0].Trim();
				if (!(array4[0] == string.Empty))
				{
					if (array4[1] != null)
					{
						array4[1] = array4[1].Trim();
					}
					else
					{
						array4[1] = string.Empty;
					}
					dictionary.Add(array4[0], array4[1]);
				}
			}
			if (dictionary.TryGetValue("vanilla.mineral.copper", out var value) && float.TryParse(value, out var result))
			{
				wm.mineralCopper = result;
			}
			if (dictionary.TryGetValue("vanilla.mineral.iron", out value) && float.TryParse(value, out result))
			{
				wm.mineralIron = result;
			}
			if (dictionary.TryGetValue("vanilla.mineral.coal", out value) && float.TryParse(value, out result))
			{
				wm.mineralCoal = result;
			}
			if (dictionary.TryGetValue("vanilla.mineral.tin", out value) && float.TryParse(value, out result))
			{
				wm.mineralTin = result;
			}
			if (dictionary.TryGetValue("vanilla.animal.boar", out value) && float.TryParse(value, out result))
			{
				wm.animalBoar = result;
			}
			if (dictionary.TryGetValue("vanilla.animal.chicken", out value) && float.TryParse(value, out result))
			{
				wm.animalChicken = result;
			}
			if (dictionary.TryGetValue("vanilla.animal.sheep", out value) && float.TryParse(value, out result))
			{
				wm.animalSheep = result;
			}
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 1;
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.mineral.copper=" + wm.mineralCopper + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.mineral.iron=" + wm.mineralIron + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.mineral.coal=" + wm.mineralCoal + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.mineral.tin=" + wm.mineralTin + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.animal.boar=" + wm.animalBoar + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.animal.chicken=" + wm.animalChicken + "\n"));
			stream.WriteBytes(Encoding.UTF8.GetBytes("vanilla.animal.sheep=" + wm.animalSheep + "\n"));
		}
	}

	public Transform newChunkObj;

	public Transform controllerObj;

	public Transform waterChunk;

	public Transform pickBox;

	public Transform bedRock;

	public Transform campfireObj;

	public Transform goblinFireObj;

	public float mineralCopper;

	public float mineralTin;

	public float mineralIron;

	public float mineralCoal;

	public float animalSheep;

	public float animalBoar;

	public float animalChicken;

	public int silverChance;

	public int goldChance;

	public float topHeight;

	public Vector3 pickArray;

	public string settlementName;

	public string mapSize;

	public bool paused;

	public List<string> loadSettlementNames;

	public List<string> loadDayCounters;

	public List<string> loadUnitCounters;

	public List<string> loadWorldSizes;

	public List<string> loadLastPlays;

	public int numberOfLoadGames;

	public float mountains;

	public float trees;

	public bool river;

	public bool coast;

	private GameSave gamesave;

	public bool enableSaving = true;

	public VanillaEventHandler vanillaEventHandler;

	private GaiaFactionController _GaiaFaction = new GaiaFactionController();

	private UndeadFaction _UndeadFaction = new UndeadFaction();

	private GoblinFaction _GoblinFaction = new GoblinFaction();

	private NeutralHostileFaction _NeutralHostileFaction = new NeutralHostileFaction();

	private IFaction[] _factions;

	private bool _factionsNetOn;

	private int _factionsSlot = -1;

	private PlayerFaction[] _netFactions;

	public PlayerFaction NetPlayerFaction(int slot)
	{
		return (_netFactions != null) ? _netFactions[slot] : null;
	}

	private Dictionary<KeyCode, IInvasionGenerator> invasions;

	public SaveFileData[] availableSaveFileDatas { get; private set; }

	public GaiaFactionController GaiaFaction => _GaiaFaction;

	public UndeadFaction UndeadFaction => _UndeadFaction;

	public GoblinFaction GoblinFaction => _GoblinFaction;

	public NeutralHostileFaction NeutralHostileFaction => _NeutralHostileFaction;

	public ControlPlayer PlayerFaction => controllerObj.GetComponent<ControlPlayer>();

	public MigrantFactionController MigrantFaction => controllerObj.GetComponent<MigrantFactionController>();

	public IFaction[] factions
	{
		get
		{
			NetManager net = NetManager.Active;
			bool netOn = (net != null && net.NetActive);
			// shortcut: rebuild only when the net state changed, upgrade to events if it ever goes stale mid-game
			if (_factions == null || _factionsNetOn != netOn || _factionsSlot != (net != null ? net.LocalSlot : 0))
			{
				_factionsNetOn = netOn;
				_factionsSlot = (net != null) ? net.LocalSlot : 0;
				ControlPlayer controlPlayer = controllerObj.GetComponent<ControlPlayer>();
				IFaction slotA;
				IFaction slotB;
				if (netOn && net.LocalSlot == 1)
				{
					slotA = NetPlayerFaction(0);
					slotB = controlPlayer;
				}
				else
				{
					slotA = controlPlayer;
					slotB = (netOn) ? NetPlayerFaction(1) : null;
				}
				_factions = new IFaction[8]
				{
					null,
					GaiaFaction,
					slotA,
					controllerObj.GetComponent<MigrantFactionController>(),
					UndeadFaction,
					GoblinFaction,
					NeutralHostileFaction,
					slotB
				};
			}
			return _factions;
		}
	}

	public List<IInvasionGenerator> InvasionGenerators { get; private set; }

	private void Start()
	{
		GameSave.sections.Add("vanilla.worlddata", new WorldManagerSave(this));
		StartCoroutine(LoadConfig(0.75f));
		new GameObject("UnityThreading", typeof(UnityThreading));
		new GameObject("Achievement Manager", typeof(AchievementManager));
		new GameObject("Plugin Manager", typeof(PluginManager));
		new GameObject("Designation Manager", typeof(DesignationManager));
		new GameObject("Net Manager", typeof(NetManager));
		_netFactions = new PlayerFaction[2];
		for (int netSlot = 0; netSlot < 2; netSlot++)
		{
			GameObject netFactionObj = new GameObject("Net Faction " + netSlot);
			_netFactions[netSlot] = netFactionObj.AddComponent<PlayerFaction>();
			_netFactions[netSlot].slot = netSlot;
		}
		vanillaEventHandler = new VanillaEventHandler();
		EventManager.getInstance().Register(vanillaEventHandler);
		InvasionGenerators = new List<IInvasionGenerator>
		{
			new GoblinInvasionGenerator(),
			new NecromancerInvasionGenerator(),
			new SkeletonInvasionGenerator(),
			new SpiderInvasionGenerator(),
			new WolfInvasionGenerator()
		};
		invasions = new Dictionary<KeyCode, IInvasionGenerator>
		{
			{
				KeyCode.Keypad1,
				InvasionGenerators[0]
			},
			{
				KeyCode.Keypad2,
				InvasionGenerators[1]
			},
			{
				KeyCode.Keypad3,
				InvasionGenerators[2]
			},
			{
				KeyCode.Keypad4,
				InvasionGenerators[3]
			},
			{
				KeyCode.Keypad5,
				InvasionGenerators[4]
			}
		};
	}

	private IEnumerator LoadConfig(float delay)
	{
		yield return new WaitForSeconds(delay);
		AManager<Options>.getInstance().LoadConfig();
	}

	public static Dictionary<string, SaveFileData> ReadSavesSav()
	{
		Dictionary<string, SaveFileData> dictionary = new Dictionary<string, SaveFileData>();
		try
		{
			// using: the decompiled original never closed this reader, and the
			// leaked handle made the very next File.CreateText("saves/saves.sav")
			// in SaveGame fail with a sharing violation (second save always broke)
			using (TextReader textReader = File.OpenText("saves/saves.sav"))
			{
				textReader.ReadLine();
				string text;
				while ((text = textReader.ReadLine()) != null)
				{
					string[] array = text.Split('/');
					dictionary.Add(array[0], new SaveFileData
					{
						name = array[0],
						day = array[1],
						units = array[2],
						date = array[3],
						size = array[4]
					});
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public static SaveFileData[] GetSaveDataFiles()
	{
		Dictionary<string, SaveFileData> dictionary = ReadSavesSav();
		List<SaveFileData> list = new List<SaveFileData>();
		HashSet<string> hashSet = new HashSet<string>();
		if (!Directory.Exists("saves"))
		{
			Directory.CreateDirectory("saves");
		}
		string[] files = Directory.GetFiles("saves/", "*.tass.gz", SearchOption.TopDirectoryOnly);
		foreach (string path in files)
		{
			string fileName = Path.GetFileName(path);
			string text = fileName.Remove(fileName.Length - 8);
			if (hashSet.Add(text))
			{
				if (dictionary.TryGetValue(text, out var value))
				{
					value.file = fileName;
				}
				else
				{
					SaveFileData saveFileData = new SaveFileData();
					saveFileData.file = fileName;
					saveFileData.name = text;
					value = saveFileData;
				}
				value.date = File.GetLastWriteTime(path).ToString("MMMM dd yyyy h:mm tt");
				list.Add(value);
			}
		}
		string[] files2 = Directory.GetFiles("saves/", "*.tass", SearchOption.TopDirectoryOnly);
		foreach (string path2 in files2)
		{
			string fileName2 = Path.GetFileName(path2);
			string text2 = fileName2.Remove(fileName2.Length - 5);
			if (hashSet.Add(text2))
			{
				if (dictionary.TryGetValue(text2, out var value2))
				{
					value2.file = fileName2;
				}
				else
				{
					SaveFileData saveFileData = new SaveFileData();
					saveFileData.file = fileName2;
					saveFileData.name = text2;
					value2 = saveFileData;
				}
				value2.date = File.GetLastWriteTime(path2).ToString("MMMM dd yyyy h:mm tt");
				list.Add(value2);
			}
		}
		list.Sort(delegate(SaveFileData a, SaveFileData b)
		{
			DateTime.TryParseExact(a.date, "MMMM dd yyyy h:mm tt", null, DateTimeStyles.AllowWhiteSpaces, out var result);
			DateTime.TryParseExact(b.date, "MMMM dd yyyy h:mm tt", null, DateTimeStyles.AllowWhiteSpaces, out var result2);
			return result2.CompareTo(result);
		});
		return list.ToArray();
	}

	public void takeScreenshot(bool forceDay)
	{
		StartCoroutine(_takeScreenshot(forceDay));
	}

	private IEnumerator _takeScreenshot(bool forceDay)
	{
		float timeScale = Time.timeScale;
		float currentTime = AManager<TimeManager>.getInstance().time;
		Time.timeScale = 0f;
		if (forceDay)
		{
			AManager<TimeManager>.getInstance().time = 12f;
			AManager<TimeManager>.getInstance().hour = 12;
		}
		yield return 0;
		string folder = Path.GetFullPath("screenshots");
		if (!Directory.Exists(folder))
		{
			Directory.CreateDirectory(folder);
		}
		string screenshotName = string.Format("{0}/{2}_{1}.png", folder, DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"), settlementName);
		ScreenCapture.CaptureScreenshot(screenshotName);
		yield return 0;
		AManager<GUIManager>.getInstance().AddTextLine("Screenshot: " + screenshotName);
		AManager<TimeManager>.getInstance().time = currentTime;
		AManager<TimeManager>.getInstance().hour = (int)Mathf.Floor(currentTime);
		Time.timeScale = timeScale;
	}

	private void Update()
	{
		if (AManager<GUIManager>.getInstance().inGame && AManager<Options>.getInstance().GetPauseKey())
		{
			if (!AManager<WorldManager>.getInstance().paused)
			{
				AManager<TimeManager>.getInstance().pause();
			}
			else
			{
				AManager<TimeManager>.getInstance().play();
			}
		}
		if (AManager<Options>.getInstance().GetGridToggleKey())
		{
			AManager<Options>.getInstance().ToggleGrid();
		}
		if (Input.GetKeyDown(KeyCode.F6))
		{
			bool forceDay = true;
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				forceDay = false;
			}
			takeScreenshot(forceDay);
		}
		IInvasion invasion = null;
		foreach (KeyValuePair<KeyCode, IInvasionGenerator> invasion2 in invasions)
		{
			if (Input.GetKeyDown(invasion2.Key))
			{
				invasion = invasion2.Value.CreateInvasion(200);
			}
		}
		if (invasion != null)
		{
			SpawnInvasion(invasion);
			AManager<GUIManager>.getInstance().AddTextLine("Spawned " + invasion.getName() + " invasion!");
			int num = 0;
			foreach (ALivingEntity unit in invasion.getUnits())
			{
				if (!Input.GetKey(KeyCode.KeypadMinus))
				{
					unit.spottedTimer = float.PositiveInfinity;
				}
				if (Input.GetKey(KeyCode.KeypadPlus))
				{
					unit.coordinate = Coordinate.FromWorld(PlayerFaction.WorldPositionAtMouse());
				}
				AManager<GUIManager>.getInstance().AddTextLine("Unit " + ++num, unit.transform, notification: false);
			}
		}
		if (Input.GetKeyDown(KeyCode.Keypad8))
		{
			invasion = SpawnInvasion();
			if (invasion != null)
			{
				AManager<GUIManager>.getInstance().AddTextLine("Spawned random invasion!");
				AManager<GUIManager>.getInstance().AddTextLine("Invasion type: " + invasion.getName());
				List<ALivingEntity> units = invasion.getUnits();
				AManager<GUIManager>.getInstance().AddTextLine("Invasion count: " + units.Count);
				AManager<GUIManager>.getInstance().AddTextLine("Invasion Location (first unit)", units.First().transform, notification: false);
			}
		}
		if (Input.GetKeyDown(KeyCode.Keypad9))
		{
			IFaction playerFaction = AManager<WorldManager>.getInstance().PlayerFaction;
			ALivingEntity[] array = (ALivingEntity[])UnityEngine.Object.FindObjectsOfType(typeof(ALivingEntity));
			foreach (ALivingEntity aLivingEntity in array)
			{
				if (playerFaction.getAlignmentToward(aLivingEntity.faction) == Alignment.Enemy)
				{
					aLivingEntity.hitpoints = 0f;
					aLivingEntity.spottedTimer = float.PositiveInfinity;
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.Keypad6))
		{
			AManager<UnitManager>.getInstance().SpawnMerchant(Vector3.zero);
		}
		if (Input.GetKeyDown(KeyCode.Keypad7))
		{
			AManager<UnitManager>.getInstance().Migrate(Vector3.zero);
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			if (Input.GetKey(KeyCode.LeftShift))
			{
				AManager<TimeManager>.getInstance().time = 16f;
				AManager<TimeManager>.getInstance().hour = 16;
			}
			else
			{
				AManager<TimeManager>.getInstance().time = 10f;
				AManager<TimeManager>.getInstance().hour = 10;
			}
		}
	}

	public void CreateNewGame(string gameFile, Vector3i worldSize)
	{
		enableSaving = true;
		silverChance = 2;
		goldChance = 1;
		controllerObj.GetComponent<ControlPlayer>().canControl = true;
		AManager<ChunkManager>.getInstance().shownZLevel = 48;
		gamesave = GameSave.Create("saves/" + gameFile + ".tass.gz");
		GetComponent<Noise>().NewMap(mountains, trees, river, coast);
		AManager<ChunkManager>.getInstance().CreateChunkData(worldSize);
		worldSize = AManager<ChunkManager>.getInstance().worldSize;
		Vector2i chunkSize = AManager<ChunkManager>.getInstance().chunkSize;
		float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		controllerObj.GetComponent<ControlPlayer>().worldEdge = GetEdgePosition();
		pickBox.localScale = new Vector3(chunkSize.x * worldSize.x - 1, worldSize.y - 1, chunkSize.z * worldSize.z - 1) * voxelSize;
		bedRock.localScale = new Vector3(chunkSize.x * worldSize.x - 1, 0f, chunkSize.z * worldSize.z - 1) * voxelSize * 0.1f;
		bedRock.position = new Vector3(0f, (float)worldSize.y * -0.1f - 0.1f, 0f);
		topHeight = (float)worldSize.y * 0.1f - 0.1f;
		LoadCamera();
		AEvent e = new EventGameLoad(newGame: true);
		EventManager.getInstance().InvokePre(e);
		EventManager.getInstance().InvokePost(e);
	}

	public IEnumerator startPause()
	{
		yield return new WaitForSeconds(0.25f);
		AManager<TimeManager>.getInstance().pause();
	}

	public void LoadGame(string fileName)
	{
		enableSaving = true;
		silverChance = 2;
		goldChance = 1;
		controllerObj.GetComponent<ControlPlayer>().MoveToPosition(new Vector3(203f, -218f, 158f));
		controllerObj.GetComponent<ControlPlayer>().canControl = true;
		AManager<ChunkManager>.getInstance().shownZLevel = 48;
		StartCoroutine(startPause());
		enableSaving = false;
		try
		{
			if (!(fileName != string.Empty) || !File.Exists("saves/" + fileName))
			{
				throw new FileNotFoundException("File Not Found", "saves/" + fileName);
			}
			if (gamesave == null || gamesave.file != "saves/" + fileName)
			{
				gamesave = GameSave.Create("saves/" + fileName);
			}
			if (!gamesave.Load())
			{
				// empty/corrupted .tass.gz (e.g. left 0-byte by an old crash): fail
				// into the error menu instead of playing on a half-loaded world
				throw new InvalidDataException("Save file is empty or corrupted: " + fileName);
			}
			enableSaving = true;
		}
		catch (Exception fatalException)
		{
			enableSaving = false;
			AManager<GUIManager>.getInstance().fatalException = fatalException;
		}
		Vector3i worldSize = AManager<ChunkManager>.getInstance().worldSize;
		Vector2i chunkSize = AManager<ChunkManager>.getInstance().chunkSize;
		float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		controllerObj.GetComponent<ControlPlayer>().worldEdge = GetEdgePosition();
		pickBox.localScale = new Vector3(chunkSize.x * worldSize.x - 1, worldSize.y - 1, chunkSize.z * worldSize.z - 1) * voxelSize;
		bedRock.localScale = new Vector3(chunkSize.x * worldSize.x - 1, 0f, chunkSize.z * worldSize.z - 1) * voxelSize * 0.1f;
		bedRock.position = new Vector3(0f, (float)worldSize.y * -0.1f - 0.1f, 0f);
		topHeight = (float)worldSize.y * 0.1f - 0.1f;
		AManager<AchievementManager>.getInstance().RegisterAchievements(tutorial: false);
		LoadCamera();
		AManager<GUIManager>.getInstance().inGame = true;
		AEvent e = new EventGameLoad(newGame: false);
		EventManager.getInstance().InvokePre(e);
		EventManager.getInstance().InvokePost(e);
	}

	private void LoadCamera()
	{
		LegacyGUIText loadingText = AManager<GUIManager>.getInstance().loadingObj.GetComponent<LegacyGUIText>();
		if (loadingText != null)
		{
			loadingText.text = string.Empty;
		}
		ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		int num = (from unit in component.units.OfType<APlayableEntity>()
			where unit.isAlive()
			select unit).Count();
		if (num > 0)
		{
			component.lastKeyedIndex = UnityEngine.Random.Range(0, num);
			component.UnitTab(back: false);
		}
		else
		{
			component.MoveToPosition(new Vector3(0f, 1f, 0f));
		}
	}

	public void NewWorldStuff(Vector3 startPosition)
	{
		int num = UnityEngine.Random.Range(20, 30);
		for (int i = 0; i <= num; i++)
		{
			if ((float)UnityEngine.Random.Range(0, 100) < animalBoar * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("boar", Vector3.zero, load: false);
			}
			if ((float)UnityEngine.Random.Range(0, 100) < animalChicken * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("chicken", Vector3.zero, load: false);
			}
			if ((float)UnityEngine.Random.Range(0, 100) < animalSheep * 100f)
			{
				AManager<UnitManager>.getInstance().AddAnimal("sheep", Vector3.zero, load: false);
			}
		}
		CreateNewWorldUnits(startPosition);
		CreateStartMats();
	}

	public void CreateNewWorldUnits(Vector3 startPosition, IFaction forFaction = null)
	{
		Vector3 vector = new Vector3(startPosition.x, 0f, startPosition.z);
		Vector3 zero = Vector3.zero;
		List<int> list = new List<int>();
		List<Vector3> list2 = new List<Vector3>();
		for (int i = 0; i < 8; i++)
		{
			while (true)
			{
				zero = new Vector3((float)UnityEngine.Random.Range(-5, 6) * 0.2f, 0f, (float)UnityEngine.Random.Range(-5, 6) * 0.2f);
				Vector3[] array = AManager<ChunkManager>.getInstance().Pick(new Vector3(vector.x + zero.x, topHeight, vector.z + zero.z), Vector3.down, mousePick: false);
				if (array != null)
				{
					int iD = AManager<ChunkManager>.getInstance().GetBlockOnTop(Coordinate.FromChunkBlock(array[0], array[1])).properties.getID();
					if (iD < 60 && iD > 0 && !list2.Contains(zero))
					{
						break;
					}
				}
			}
			list2.Add(zero);
			bool flag;
			int num;
			do
			{
				flag = true;
				num = UnityEngine.Random.Range(1, 14);
				for (int j = 0; j < list.Count; j++)
				{
					if (num == list[j])
					{
						flag = false;
					}
				}
			}
			while (!flag);
			list.Add(num);
			switch (num)
			{
			case 1:
				AManager<UnitManager>.getInstance().AddHumanUnit("builder", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 2:
				AManager<UnitManager>.getInstance().AddHumanUnit("miner", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 3:
				AManager<UnitManager>.getInstance().AddHumanUnit("wood chopper", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 4:
				AManager<UnitManager>.getInstance().AddHumanUnit("farmer", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 5:
				AManager<UnitManager>.getInstance().AddHumanUnit("forager", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 6:
				AManager<UnitManager>.getInstance().AddHumanUnit("archer", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 7:
				AManager<UnitManager>.getInstance().AddHumanUnit("blacksmith", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 8:
				AManager<UnitManager>.getInstance().AddHumanUnit("infantry", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 9:
				AManager<UnitManager>.getInstance().AddHumanUnit("carpenter", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 10:
				AManager<UnitManager>.getInstance().AddHumanUnit("stone mason", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 11:
				AManager<UnitManager>.getInstance().AddHumanUnit("tailor", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 12:
				AManager<UnitManager>.getInstance().AddHumanUnit("herder", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			case 13:
				AManager<UnitManager>.getInstance().AddHumanUnit("trader", vector + zero, brandNew: true, migrant: false, UnityEngine.Random.Range(0, 3) == 1, forFaction);
				break;
			}
		}
		if (forFaction == null)
		{
			controllerObj.GetComponent<ControlPlayer>().MoveToPosition(vector);
		}
		Vector3 eulerAngles = controllerObj.eulerAngles;
		eulerAngles.y = UnityEngine.Random.Range(130, 210);
		controllerObj.eulerAngles = eulerAngles;
	}

	public void CreateStartMats(IStorage forStorage = null)
	{
		IStorage storage = (forStorage != null) ? forStorage : controllerObj.GetComponent<ControlPlayer>().storage;
		ResourceManager resourceManager = AManager<ResourceManager>.getInstance();
		storage.addResource(Resource.FromID(2), UnityEngine.Random.Range(3, 8));
		storage.addResource(Resource.FromID(3), UnityEngine.Random.Range(0, 11));
		storage.addResource(Resource.FromID(4), UnityEngine.Random.Range(26, 44));
		storage.addResource(Resource.FromID(13), UnityEngine.Random.Range(8, 15));
		storage.addResource(Resource.FromID(42), UnityEngine.Random.Range(0, 4));
		storage.addResource(Resource.FromID(43), UnityEngine.Random.Range(0, 2));
		storage.addResource(Resource.FromID(46), UnityEngine.Random.Range(0, 4));
		storage.addResource(Resource.FromID(47), UnityEngine.Random.Range(0, 3));
		storage.addResource(Resource.FromID(55), UnityEngine.Random.Range(12, 31));
		for (int num = UnityEngine.Random.Range(4, 9); num > 0; num--)
		{
			storage.addResource(Resource.FromID(UnityEngine.Random.Range(1, 24)), UnityEngine.Random.Range(0, 3));
		}
		storage.addResource(Resource.FromID(99), UnityEngine.Random.Range(8, 17));
		storage.addResource(Resource.FromID(94), UnityEngine.Random.Range(1, 3));
		storage.addResource(Resource.FromID(70), UnityEngine.Random.Range(1, 4));
		storage.addResource(Resource.FromID(76), UnityEngine.Random.Range(1, 4));
		storage.addResource(Resource.FromID(67), UnityEngine.Random.Range(1, 4));
		storage.addResource(Resource.FromID(73), UnityEngine.Random.Range(1, 4));
		if (UnityEngine.Random.Range(0, 4) != 0)
		{
			storage.addResource(Resource.FromID(20), UnityEngine.Random.Range(0, 6));
			storage.addResource(Resource.FromID(19), UnityEngine.Random.Range(0, 4));
			storage.addResource(Resource.FromID(21), UnityEngine.Random.Range(0, 3));
		}
		int num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(30), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(31), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(32), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(33), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(34), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(35), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(36), num2 * UnityEngine.Random.Range(4, 8));
		num2 = UnityEngine.Random.Range(0, 2);
		storage.addResource(Resource.FromID(37), num2 * UnityEngine.Random.Range(4, 8));
		int num3 = 0;
		for (int i = 30; i <= 37; i++)
		{
			num3 += storage.getResource(Resource.FromID(i));
		}
		if (num3 < 4)
		{
			storage.addResource(Resource.FromID(35), UnityEngine.Random.Range(3, 7));
		}
	}

	public void OnApplicationQuit()
	{
	}

	public void SaveGame()
	{
		if (!enableSaving)
		{
			return;
		}
		Debug.Log(Time.timeSinceLevelLoad);
		if (Time.timeSinceLevelLoad < 12f)
		{
			return;
		}
		try
		{
			if (gamesave == null || gamesave.file != "saves/" + settlementName + ".tass.gz")
			{
				gamesave = GameSave.Create("saves/" + settlementName + ".tass.gz");
			}
			gamesave.Save();
		}
		catch (Exception ex)
		{
			AManager<GUIManager>.getInstance().AddTextLine("Game failed to save: " + ex.GetType().Name, ex);
			return;
		}
		Dictionary<string, SaveFileData> dictionary = ReadSavesSav();
		dictionary[settlementName] = new SaveFileData
		{
			name = settlementName,
			file = gamesave.file,
			day = AManager<TimeManager>.getInstance().day.ToString(),
			units = (from unit in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>()
				where unit.isAlive()
				select unit).Count().ToString(),
			date = AManager<TimeManager>.getInstance().GetRealtimeDate(),
			size = mapSize
		};
		using (TextWriter textWriter = File.CreateText("saves/saves.sav"))
		{
			textWriter.WriteLine("// save cache");
			foreach (SaveFileData value in dictionary.Values)
			{
				textWriter.WriteLine(value.name + "/" + value.day + "/" + value.units + "/" + value.date + "/" + value.size + "/");
			}
		}
		AManager<Options>.getInstance().SaveConfig();
		AManager<GUIManager>.getInstance().AddTextLine("Game saved.", null, notification: false);
	}

	public float GetEdgePosition()
	{
		ChunkManager chunkManager = AManager<ChunkManager>.getInstance();
		float num = (float)chunkManager.worldSize.x * 0.5f;
		Vector2i chunkSize = chunkManager.chunkSize;
		return (num * (float)chunkSize.x - 0.5f) * chunkManager.voxelSize;
	}

	public IInvasion GenerateInvasion(int points)
	{
		IInvasionGenerator invasionGenerator = InvasionGenerators.WeightedRandomElement((IInvasionGenerator element) => element.getPriority());
		IInvasion result;
		if (invasionGenerator == null)
		{
			IInvasion invasion = null;
			result = invasion;
		}
		else
		{
			result = invasionGenerator.CreateInvasion(points);
		}
		return result;
	}

	public IInvasion SpawnInvasion()
	{
		float num = -650f;
		num += AManager<ResourceManager>.getInstance().getWealth();
		num += 100f * (float)AManager<WorldManager>.getInstance().PlayerFaction.LiveUnitCount();
		num += 50f * (float)AManager<TimeManager>.getInstance().day;
		return SpawnInvasion(Mathf.FloorToInt(num));
	}

	public IInvasion SpawnInvasion(int points)
	{
		IInvasion invasion = GenerateInvasion(points);
		if (invasion != null)
		{
			SpawnInvasion(invasion);
		}
		return invasion;
	}

	public void SpawnInvasion(IInvasion invasion)
	{
		if (invasion == null)
		{
			throw new ArgumentNullException("invasion");
		}
		invasion.CreateUnits();
		AEvent aEvent = new EventInvasion(invasion);
		EventManager.getInstance().InvokePre(aEvent);
		if (aEvent.result == Result.Deny)
		{
			invasion.CancelInvasion();
		}
		EventManager.getInstance().InvokePost(aEvent);
	}
}
