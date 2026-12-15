using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class GUIManager : AManager<GUIManager>
{
	public bool inStartMenu;

	public bool inGame;

	public Transform controllerObj;

	public List<int> indexesWorkshops;

	public List<int> indexesDoors;

	public List<int> indexesFurniture;

	public List<int> indexesMilitary;

	public List<int> indexesSiegecraft;

	public List<int> indexesLighting;

	public List<int> indexesDecor;

	public List<int> indexesStorage;

	public List<int> indexesBuildMats;

	public List<int> indexesFarmingMats;

	public List<int> indexesProcessedMats;

	public int topTotal;

	public int topStartY;

	public int topButtonHeight;

	public int topButtonWidth;

	public int topXSpacing;

	public int designationTotal;

	public int designationButtonHeight;

	public int designationButtonWidth;

	public int escapeMenu;

	public int inventorySlot;

	public bool escapePaused;

	public bool mouseInGUI;

	// Stale-tooltip guard (Unity 6 keeps GUI.tooltip after the mouse leaves the
	// control, issuetracker #16434): DrawTooltipButton records the rect of the
	// tooltip button the mouse is really over this frame; ParseToolTip only
	// draws build/material hints while that rect is still under the mouse.
	public Rect tooltipHotRect;

	public int tooltipHotFrame = -1;

	public bool DrawTooltipButton(Rect rect, string tooltip)
	{
		bool clicked = GUI.Button(rect, new GUIContent(string.Empty, tooltip), blankButtonStyle);
		if (rect.Contains(Event.current.mousePosition))
		{
			tooltipHotRect = rect;
			tooltipHotFrame = Time.frameCount;
		}
		return clicked;
	}

	// Tooltip-bearing labels record their rect the way DrawTooltipButton does,
	// so ParseToolTip can drop a stale GUI.tooltip (Unity 6 keeps the last one
	// after the mouse leaves the control): one hovered skill tooltip used to
	// stay on top of every later button (13.12 user report).
	public void TooltipLabel(Rect rect, GUIContent content)
	{
		// rect may live in window/scrollview GUI space (the settler window's mass
		// labels do), while mousePosition is screen space — compare in screen space.
		Rect hot = GUIUtility.GUIToScreenRect(rect);
		if (content.tooltip != null && content.tooltip.Length > 0 && hot.Contains(Event.current.mousePosition))
		{
			tooltipHotRect = hot;
			tooltipHotFrame = Time.frameCount;
		}
		GUI.Label(rect, content);
	}

	public Vector2 creditsScrollPosition;

	public APlayableEntity migrant;

	public APlayableEntity unit;

	public int unitMenu;

	public Transform siegeObj;

	public int clickX;

	public int clickY;

	public int nestedSlot;

	public Transform designSelection;

	public Transform loadingObj;

	public string startMenu;

	public string tutorText;

	// Unity 6 Linux player bug (issuetracker #16434 + sub-4px mouse-move drop):
	// GUI.tooltip keeps its last value after the mouse leaves the control, so a
	// tooltip window drawn from it never goes away. AchievementWindow reports
	// whether the mouse is really over the tutorial panel; ParseToolTip trusts
	// it for tutorial tooltips and skips stale ones.
	public bool tutorialPanelHot;

	public Vector2 grabPosition;

	private bool showStructures;

	public bool showDesign;

	private bool showCrafting;

	private bool showBuild;

	private bool buildTypeChosen;

	private bool showFarm;

	private bool farmTypeChosen;

	private bool showMine;

	private bool showChop;

	private bool showRoad;

	private bool showHall;

	private bool showLivestock;

	private bool showStorage;

	public bool showMilitary;

	private int craftingMenu;

	private int structuresMenu;

	public int militaryMenu;

	public int totalQueue;

	public int totalRes;

	public bool showResPref;

	public int selectedRes;

	public bool showUnitRename;

	public bool structureRename;

	public bool structureOwnership;

	public bool structureListUnits;

	public bool deconstructure;

	public string tempName;

	// ---------- network game UI state ----------

	public string netMode;

	public string netIp = "127.0.0.1";

	public string netPlayerName = "Player";

	public bool netWagonPlacing;

	public bool diplomacyOpen;

	public bool diploTradeOpen;

	public bool diploPicking;

	public string diploQty = "10";

	public int diploPickRes = -1;

	public List<int> diploGiveRes = new List<int>();

	public List<int> diploGiveQty = new List<int>();

	public List<int> diploWantRes = new List<int>();

	public List<int> diploWantQty = new List<int>();

	public Vector2 diploScroll1;

	public Vector2 diploScroll2;

	public bool showEquipment;

	public string equipSlot;

	public float halfSecond;

	public bool sleepDropBox;

	public bool sleepDropBox2;

	public Vector2 queScrollPos;

	public Vector2 loadgameScroll;

	public Vector2 EquipScrollPosition;

	public Vector2 controlsScrollPosition;

	public Vector2 controlsScrollPosition2;

	public Vector2 optionsScrollPosition;

	public string GUIMode;

	public Font myFont;

	public int[] materials;

	public GUISkin skin;

	public GUIStyle boxStyle;

	public GUIStyle bubbleStyle;

	public GUIStyle selectedBoxStyle;

	public GUIStyle contextBoxStyle;

	public GUIStyle textStyle;

	public GUIStyle buttonStyle;

	public GUIStyle buttonStyle2;

	public GUIStyle buttonStyleBlue;

	public GUIStyle rightClickButtonStyle;

	public GUIStyle blankButtonStyle;

	public GUIStyle centeredTextStyle;

	public GUIStyle largeCenteredTextStyle;

	public GUIStyle largeTextStyle;

	public GUIStyle rightTextStyle;

	public GUIStyle largeRightTextStyle;

	public GUIStyle leftBlankButton;

	public GUIStyle windowStyle;

	public GUIStyle windowStyleBlank;

	public GUIStyle windowBoxStyle;

	public GUIStyle textlineStyle;

	public GUIStyle notificationlineStyle;

	public GUIStyle hiddenButtonStyle;

	public GUIStyle boxBGStyle;

	public GUIStyle closeWindowButtonStyle;

	public GUIStyle minimizeButtonStyle;

	public GUIStyle maximizeButtonStyle;

	public GUIStyle checkBoxStyle;

	public GUIStyle radioButtonStyle;

	public GUIStyle menuButtonStyle;

	public GUIStyle menuButtonStyle2;

	public GUIStyle plusButtonStyle;

	public GUIStyle tinyButtonStyle;

	public GUIStyle minusButtonStyle;

	public GUIStyle battleTextStyle;

	public GUIStyle progressBGStyle;

	private WorldManager.SaveFileData[] saveDataFiles;

	public List<string> loadSettlementNames;

	public List<string> loadDayCounters;

	public List<string> loadUnitCounters;

	public List<string> loadWorldSizes;

	public List<string> loadLastPlays;

	public List<int> watchedResources;

	public int numberOfLoadGames;

	public int day;

	public string timeOfDay;

	public bool gameOver;

	public Texture2D tileWoodH;

	public Texture2D tileWood2H;

	public Texture2D progressBar;

	public Texture2D progressFG;

	public Texture2D progressRed;

	public Texture2D equipIcons;

	public Texture2D arrowButtons;

	public Texture2D arrowButtons2;

	public Texture2D rightArrow;

	public Texture2D bubble;

	public Texture2D tile_stop;

	public Texture2D tile_stop2;

	public Texture2D tile_skills;

	public Texture2D tile_skills2;

	public Texture2D tile_preferences;

	public Texture2D tile_preferences2;

	public Texture2D tile_inventory;

	public Texture2D tile_inventory2;

	public Texture2D tile_information;

	public Texture2D tile_information2;

	public Texture2D tile_status;

	public Texture2D tile_status2;

	public Texture2D tile_tasks;

	public Texture2D tile_tasks2;

	public Texture2D biomeKey;

	public Texture2D logo;

	public Texture2D merchantTexure;

	public Texture2D traderTexture;

	public Texture2D gameSpeedButtons;

	public Texture2D gameSpeedSelector;

	public Texture2D windowBG;

	public Texture2D button_cube;

	public Texture2D button_slope;

	public Texture2D button_stair;

	public Texture2D button_wedge;

	public Texture2D button_trim;

	public Texture2D button_pillar;

	public int matsSort;

	public int resPosIndex;

	public int resPosTab;

	public int resPosTabTotal;

	public int queuePosIndex;

	public int[] rawMatsSortType;

	public int[] craftSortType;

	public int[] toolsSortType;

	public int[] weaponsSortType;

	public int[] armorSortType;

	public string[] thankYou;

	public int keyboardMapIndex;

	public bool keyboardMod;

	public string keyboardKey;

	public string saveError;

	public Exception fatalException;

	public MapData selectedBlock;

	public Transform mapSelectorObj;

	public Transform mapSelector;

	public Transform adventureStorage;

	public Trade merchantTrade;

	public Texture constructionTexture;

	public Transform cube;

	public IStorage storage;

	public Texture2D lineTex;

	private string version;

	private bool wantTutorial = true;

	private GameObject revealMapCube;

	private HumanSettlerWindow _settlerwindow;

	private UnitList _unitList;

	public HumanSettlerWindow settlerWindow
	{
		get
		{
			if (_settlerwindow == null)
			{
				_settlerwindow = GetComponent<HumanSettlerWindow>();
			}
			return _settlerwindow;
		}
	}

	public UnitList unitList
	{
		get
		{
			if (_unitList == null)
			{
				_unitList = GetComponent<UnitList>();
			}
			return _unitList;
		}
	}

	private void Start()
	{
		version = "Version " + Application.version; // our build's version, not the orig's "Beta Version 1.71" (user 13.12); bundleVersion in ProjectSettings is the single source
		inStartMenu = true;
		inGame = false;
		resPosIndex = -1;
		queuePosIndex = -1;
		keyboardMapIndex = -1;
		escapeMenu = -1;
		mouseInGUI = false;
		startMenu = "Main";
		GUIMode = "normal";
		AddTextLine(" ", null, notification: false);
		AddTextLine("  ", null, notification: false);
		AddTextLine("   ", null, notification: false);
		AddTextLine("    ", null, notification: false);
		AddTextLine("     ", null, notification: false);
		AddTextLine("      ", null, notification: false);
		AddTextLine("       ", null, notification: false);
		AddTextLine("Timber and Stone", null, notification: false);
		AddTextLine(version, null, notification: false);
		AddTextLine("Welcome.", null, notification: false);
		selectedBlock = null;
		selectedRes = -1;
		base.gameObject.AddComponent(typeof(UnitList));
		lineTex = progressBar;
		storage = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().storage;
	}

	private void Update()
	{
		CheckHotKeys();
		if (unit == null && controllerObj.GetComponent<ControlPlayer>().firstPersonUnit == null)
		{
			inventorySlot = 0;
		}
	}

	public void CheckHotKeys()
	{
		if (AManager<Options>.getInstance().GetMenuKey() && escapeMenu < 0 && inGame)
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().DeSelect();
			if (Time.timeScale == 0f)
			{
				escapePaused = true;
			}
			else
			{
				escapePaused = false;
			}
			escapeMenu = 0;
			AManager<TimeManager>.getInstance().pause();
			AManager<WorldManager>.getInstance().SaveGame();
		}
		else if (AManager<Options>.getInstance().GetMenuKey() && escapeMenu == 0 && inGame)
		{
			escapeMenu = -1;
			if (!escapePaused)
			{
				AManager<TimeManager>.getInstance().play();
			}
		}
	}

	public void DesignRestart()
	{
		showBuild = false;
		showFarm = false;
		showMilitary = false;
		militaryMenu = 0;
		showMine = false;
		showChop = false;
		buildTypeChosen = false;
		farmTypeChosen = false;
	}

	public void LateUpdate()
	{
		mouseInGUI = false;
	}

	public void OnGUI()
	{
		GUI.skin = skin;
		tutorText = " ";
		if (fatalException != null)
		{
			ErrorMenu();
			return;
		}
		if (gameOver)
		{
			GameOverMenu();
			return;
		}
		if (inGame)
		{
			InGameGUI();
		}
		else if (inStartMenu)
		{
			StartMenuGUI();
		}
		if (designSelection != null)
		{
			DrawTextLeftWhite(new Rect(Event.current.mousePosition.x + 8f, Event.current.mousePosition.y + 24f, 200f, 24f), Mathf.Abs(designSelection.localScale.x) + " x " + Mathf.Abs(designSelection.localScale.z) + " x " + Mathf.Abs(designSelection.localScale.y));
		}
	}

	private IEnumerator LoadGame(float delay, string name)
	{
		yield return new WaitForSeconds(delay);
		AManager<WorldManager>.getInstance().LoadGame(name);
		AManager<GUIManager>.getInstance().inGame = true;
		controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
		controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
		if (netMode == "HostLoad")
		{
			NetManager.Active.HostStart();
			netMode = string.Empty;
		}
	}

	public void StartMenuGUI()
	{
		int num = 0;
		if (startMenu == "Main")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			if (DrawButton(new Rect(Screen.width / 2 - 140, 342f, 280f, 36f), string.Empty))
			{
				startMenu = "New1";
				tempName = "New Settlement";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 386f, 280f, 36f), string.Empty))
			{
				startMenu = "Load";
				saveDataFiles = WorldManager.GetSaveDataFiles();
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 430f, 280f, 36f), string.Empty))
			{
				startMenu = "Options";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 474f, 280f, 36f), string.Empty))
			{
				startMenu = "Controls";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 518f, 280f, 36f), string.Empty))
			{
				startMenu = "Credits";
				creditsScrollPosition = Vector2.zero;
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 562f, 280f, 36f), string.Empty))
			{
				startMenu = "Net";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 140, 600f, 280f, 36f), string.Empty))
			{
				Application.Quit();
			}
			DrawTextCenteredBlack(new Rect(0f, 350f, Screen.width, 24f), "New Game");
			DrawTextCenteredBlack(new Rect(0f, 394f, Screen.width, 24f), "Load Game");
			DrawTextCenteredBlack(new Rect(0f, 438f, Screen.width, 24f), "Options");
			DrawTextCenteredBlack(new Rect(0f, 482f, Screen.width, 24f), "Controls");
			DrawTextCenteredBlack(new Rect(0f, 526f, Screen.width, 24f), "Credits");
			DrawTextCenteredBlack(new Rect(0f, 570f, Screen.width, 24f), "Network Game");
			DrawTextCenteredBlack(new Rect(0f, 608f, Screen.width, 24f), "Exit");
		}
		else if (startMenu == "New1")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			string text = string.Empty;
			Rect location = new Rect(Screen.width / 2 - 180, 320f, 360f, 120f);
			DrawWindow(location, "Name your settlement:", hideBG: false);
			GUI.Box(new Rect(location.xMin + 16f, location.yMin + 42f, location.width - 32f, 24f), string.Empty, boxStyle);
			tempName = DrawTextFieldCenteredWhite("tempName", new Rect(location.xMin + 16f, location.yMin + 42f, location.width - 32f, 24f), tempName, 22);
			if (tempName.IndexOfAny(new char[10] { '\\', '/', ':', '?', '*', '"', '\'', '<', '>', '|' }) != -1)
			{
				text = "Settlement name cannot contain the following characters:  / \\ : * ? \" ' < > | ";
			}
			DrawTextCenteredWhite(new Rect(0f, 292f, Screen.width, 24f), text);
			if (DrawButton(new Rect(location.xMin + 30f, location.yMin + 80f, 130f, 28f), "Confirm") && text == string.Empty && tempName != string.Empty)
			{
				string text2 = Path.GetFullPath(".") + Path.DirectorySeparatorChar + "saves" + Path.DirectorySeparatorChar;
				if (File.Exists(text2 + tempName + ".tass.gz"))
				{
					startMenu = "New3";
				}
				else
				{
					startMenu = "New4";
					AManager<WorldManager>.getInstance().settlementName = tempName;
				}
			}
			if (DrawButton(new Rect(location.xMax - 30f - 130f, location.yMin + 80f, 130f, 28f), "Cancel"))
			{
				startMenu = "Main";
			}
		}
		else if (startMenu == "New3")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			Rect location2 = new Rect(Screen.width / 2 - 220, 320f, 440f, 120f);
			DrawWindow(location2, "Overwrite existing save?", hideBG: false);
			DrawTextCenteredBlack(new Rect(location2.xMin, location2.yMin + 30f, location2.width, 24f), "A settlement with that name already exists.");
			DrawTextCenteredBlack(new Rect(location2.xMin, location2.yMin + 52f, location2.width, 24f), "Do you wish to overwrite?");
			if (DrawButton(new Rect(location2.xMin + 40f, location2.yMin + 80f, 140f, 28f), "Yes"))
			{
				startMenu = "New4";
				AManager<WorldManager>.getInstance().settlementName = tempName;
			}
			if (DrawButton(new Rect(location2.xMax - 40f - 140f, location2.yMin + 80f, 140f, 28f), "No"))
			{
				startMenu = "New1";
			}
		}
		else if (startMenu == "New2")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			Rect position = new Rect(Screen.width / 2 - 300, 320f, 600f, 320f);
			GUI.Box(position, "Disclaimer ", windowStyle);
			GUI.Label(new Rect(position.xMin + 12f, position.yMin + 32f, position.width - 24f, 160f), "Please note that this is a beta version of Timber and Stone, and is still undergoing testing before its official release. This version and all content within is provided for testing purposes only and does not represent the quality of the final product. Bugs, glitches, lack of functionality, loss of save games, and other problems are to be expected during beta testing, and can be brought to the attention of the developer on the game's forum. www.timberandstonegame.com/forum/ ", centeredTextStyle);
			GUI.Label(new Rect(position.xMin + 12f, position.yMin + 214f, position.width - 24f, 160f), "Thank you for playing.", rightTextStyle);
			GUI.Label(new Rect(position.xMin + 12f, position.yMin + 240f, position.width - 24f, 160f), "-Robert", rightTextStyle);
			if (GUI.Button(new Rect(position.xMin + 100f, position.yMin + 280f, position.width - 200f, 24f), "Continue", buttonStyle))
			{
				startMenu = "New4";
			}
		}
		else if (startMenu == "New4")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			Rect location3 = new Rect(Screen.width / 2 - 210, 320f, 420f, 80f);
			DrawWindow(location3, "Choose your map size:", hideBG: false);
			if (DrawButton(new Rect(location3.xMin + 24f, location3.yMin + 36f, 108f, 28f), "Small"))
			{
				AManager<WorldManager>.getInstance().mapSize = "Small";
				startMenu = "New5";
				AManager<MapManager>.getInstance().CreateWorldMap();
				AManager<MapManager>.getInstance().ShowMap(0.15f, 0.15f, 0.7f, 0.7f, starting: true);
			}
			else if (DrawButton(new Rect(location3.xMax - 24f - 108f - 132f, location3.yMin + 36f, 108f, 28f), "Medium"))
			{
				AManager<WorldManager>.getInstance().mapSize = "Medium";
				startMenu = "New5";
				AManager<MapManager>.getInstance().CreateWorldMap();
				AManager<MapManager>.getInstance().ShowMap(0.15f, 0.15f, 0.7f, 0.7f, starting: true);
			}
			else if (DrawButton(new Rect(location3.xMax - 24f - 108f, location3.yMin + 36f, 108f, 28f), "Large"))
			{
				AManager<WorldManager>.getInstance().mapSize = "Large";
				startMenu = "New5";
				AManager<MapManager>.getInstance().CreateWorldMap();
				AManager<MapManager>.getInstance().ShowMap(0.15f, 0.15f, 0.7f, 0.7f, starting: true);
			}
		}
		else if (startMenu == "New5")
		{
			AManager<TimeManager>.getInstance().pause();
			Rect location4 = new Rect((float)Screen.width * 0.15f - 1f, (float)Screen.height * 0.15f - 23f, (float)Screen.width * 0.7f + 2f, (float)Screen.height * 0.7f + 25f);
			DrawWindow(location4, "World Map - Choose Starting Location", hideBG: true);
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f, location4.width - 36f, 24f), "Water");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f, location4.width - 36f, 24f), "Mountains");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f - 24f, location4.width - 36f, 24f), "Tundra");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f - 24f - 24f, location4.width - 36f, 24f), "Desert");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f - 24f - 24f - 24f, location4.width - 36f, 24f), "Swamp");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f - 24f - 24f - 24f - 24f, location4.width - 36f, 24f), "Forest");
			DrawTextRightWhite(new Rect(location4.xMin, location4.yMax - 32f - 24f - 24f - 24f - 24f - 24f - 24f, location4.width - 36f, 24f), "Grassland");
			GUI.DrawTexture(new Rect(location4.xMax - 32f - 4f, location4.yMax - 256f - 8f, 32f, 256f), biomeKey);
			if (DrawButton(new Rect(location4.xMin + 6f, location4.yMin + 32f, 48f, 28f), "2D"))
			{
				AManager<MapManager>.getInstance().View2D();
			}
			if (DrawButton(new Rect(location4.xMin + 58f, location4.yMin + 32f, 48f, 28f), "3D"))
			{
				AManager<MapManager>.getInstance().View3D();
			}
			if (new Rect(location4.xMin + 4f, location4.yMin + 26f, 54f, 24f).Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			if (new Rect(location4.xMin + 60f, location4.yMin + 26f, 54f, 24f).Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			if (selectedBlock == null)
			{
				return;
			}
			num = 0;
			Rect location5 = new Rect(Screen.width / 2 - 150, Screen.height / 2 - 222, 300f, 444f);
			DrawWindow(location5, "Selected Location:", hideBG: false);
			AManager<MapManager>.getInstance().controlMap = false;
			GUI.Box(new Rect(location5.xMin + 16f, location5.yMin + 36f + (float)(num * 24), location5.width - 32f, 24f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(location5.xMin + 30f, location5.yMin + 38f + (float)(num * 24), 160f, 24f), "Terrain ");
			num++;
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Biome: ");
			DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), selectedBlock.biome);
			num++;
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 140f, 24f), "Topography: ");
			if (selectedBlock.typography == 3)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Water");
			}
			else if (selectedBlock.typography == 2)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Mountainous");
			}
			else if (selectedBlock.typography == 1)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Hills");
			}
			else if (selectedBlock.typography == 0)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Flat");
			}
			num++;
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Trees: ");
			if (selectedBlock.trees < 0.1f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "None");
			}
			else if (selectedBlock.trees < 0.4f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Sparse");
			}
			else if (selectedBlock.trees < 0.7f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Medium");
			}
			else
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Dense");
			}
			num++;
			if (selectedBlock.river && selectedBlock.coast)
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Water: ");
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Coastal, River");
				num++;
			}
			else if (selectedBlock.coast)
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Water: ");
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Coastal");
				num++;
			}
			else if (selectedBlock.river)
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Water: ");
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "River");
				num++;
			}
			GUI.Box(new Rect(location5.xMin + 16f, location5.yMin + 36f + (float)(num * 24), location5.width - 32f, 24f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(location5.xMin + 30f, location5.yMin + 38f + (float)(num * 24), 160f, 24f), "Minerals ");
			num++;
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Tin: ");
			int num2 = (int)Mathf.Round(selectedBlock.mine_tin * 100f);
			if (selectedBlock.mine_tin < 0.2f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
			}
			else if (selectedBlock.mine_tin < 0.4f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
			}
			else if (selectedBlock.mine_tin < 0.6f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
			}
			else if (selectedBlock.mine_tin < 0.8f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
			}
			else
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
			}
			num++;
			num2 = (int)Mathf.Round(selectedBlock.mine_copper * 100f);
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Copper: ");
			if (selectedBlock.mine_copper < 0.2f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
			}
			else if (selectedBlock.mine_copper < 0.4f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
			}
			else if (selectedBlock.mine_copper < 0.6f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
			}
			else if (selectedBlock.mine_copper < 0.8f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
			}
			else
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
			}
			num++;
			num2 = (int)Mathf.Round(selectedBlock.mine_iron * 100f);
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Iron: ");
			if (selectedBlock.mine_iron < 0.2f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
			}
			else if (selectedBlock.mine_iron < 0.4f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
			}
			else if (selectedBlock.mine_iron < 0.6f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
			}
			else if (selectedBlock.mine_iron < 0.8f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
			}
			else
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
			}
			num++;
			num2 = (int)Mathf.Round(selectedBlock.mine_coal * 100f);
			DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Coal: ");
			if (selectedBlock.mine_coal < 0.2f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
			}
			else if (selectedBlock.mine_coal < 0.4f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
			}
			else if (selectedBlock.mine_coal < 0.6f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
			}
			else if (selectedBlock.mine_coal < 0.8f)
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
			}
			else
			{
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
			}
			num++;
			GUI.Box(new Rect(location5.xMin + 16f, location5.yMin + 36f + (float)(num * 24), location5.width - 32f, 24f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(location5.xMin + 30f, location5.yMin + 38f + (float)(num * 24), 200f, 24f), "Wildlife");
			num++;
			num2 = (int)Mathf.Round(selectedBlock.animals_boar * 100f);
			if (selectedBlock.biome == "Grassland" || selectedBlock.biome == "Forest")
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Boar: ");
				if (selectedBlock.animals_boar < 0.2f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
				}
				else if (selectedBlock.animals_boar < 0.4f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
				}
				else if (selectedBlock.animals_boar < 0.6f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
				}
				else if (selectedBlock.animals_boar < 0.8f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
				}
				else
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
				}
				num++;
			}
			num2 = (int)Mathf.Round(selectedBlock.animals_sheep * 100f);
			if (selectedBlock.biome == "Grassland" || selectedBlock.biome == "Forest")
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Sheep: ");
				if (selectedBlock.animals_sheep < 0.2f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
				}
				else if (selectedBlock.animals_sheep < 0.4f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
				}
				else if (selectedBlock.animals_sheep < 0.6f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
				}
				else if (selectedBlock.animals_sheep < 0.8f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
				}
				else
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
				}
				num++;
			}
			num2 = (int)Mathf.Round(selectedBlock.animals_chicken * 100f);
			if (selectedBlock.biome == "Grassland" || selectedBlock.biome == "Forest")
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Chicken: ");
				if (selectedBlock.animals_chicken < 0.2f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Rare (" + num2 + ")");
				}
				else if (selectedBlock.animals_chicken < 0.4f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Occasional (" + num2 + ")");
				}
				else if (selectedBlock.animals_chicken < 0.6f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Frequent (" + num2 + ")");
				}
				else if (selectedBlock.animals_chicken < 0.8f)
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Common (" + num2 + ")");
				}
				else
				{
					DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (" + num2 + ")");
				}
				num++;
			}
			if (selectedBlock.river || selectedBlock.coast || selectedBlock.biome == "Marine")
			{
				DrawTextLeftBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), 120f, 24f), "Fish: ");
				DrawTextRightBlack(new Rect(location5.xMin + 30f, location5.yMin + 40f + (float)(num * 24), location5.width - 48f, 24f), "Abundant (100)");
			}
			if (DrawButton(new Rect(location5.xMin + 12f, location5.yMax - 34f, 132f, 28f), "Confirm") && selectedBlock.biome != "Marine")
			{
				AManager<WorldManager>.getInstance().mountains = selectedBlock.position.y / 32f;
				AManager<WorldManager>.getInstance().trees = selectedBlock.trees;
				AManager<WorldManager>.getInstance().river = selectedBlock.river;
				AManager<WorldManager>.getInstance().coast = selectedBlock.coast;
				AManager<WorldManager>.getInstance().mineralTin = selectedBlock.mine_tin;
				AManager<WorldManager>.getInstance().mineralCopper = selectedBlock.mine_copper;
				AManager<WorldManager>.getInstance().mineralCoal = selectedBlock.mine_coal;
				AManager<WorldManager>.getInstance().mineralIron = selectedBlock.mine_iron;
				AManager<WorldManager>.getInstance().animalChicken = selectedBlock.animals_chicken;
				AManager<WorldManager>.getInstance().animalSheep = selectedBlock.animals_sheep;
				AManager<WorldManager>.getInstance().animalBoar = selectedBlock.animals_boar;
				if (revealMapCube == null)
				{
					revealMapCube = (UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().highResBox, Vector3.zero, Quaternion.identity) as Transform).gameObject;
				}
				switch (AManager<WorldManager>.getInstance().mapSize)
				{
				default:
				{
					bool medium = AManager<WorldManager>.getInstance().mapSize == "Medium";
					if (medium)
					{
						AManager<WorldManager>.getInstance().CreateNewGame(AManager<WorldManager>.getInstance().settlementName, new Vector3i(12, 48, 12));
						revealMapCube.transform.localScale = new Vector3(64f, 12f, 64f);
					}
					else
					{
						AManager<WorldManager>.getInstance().CreateNewGame(AManager<WorldManager>.getInstance().settlementName, new Vector3i(8, 48, 8));
						revealMapCube.transform.localScale = new Vector3(38.4f, 12f, 38.4f);
					}
					break;
				}
				case "Large":
					AManager<WorldManager>.getInstance().CreateNewGame(AManager<WorldManager>.getInstance().settlementName, new Vector3i(16, 48, 16));
					revealMapCube.transform.localScale = new Vector3(89.6f, 12f, 89.6f);
					break;
				}
				AManager<MapManager>.getInstance().HideMap();
				startMenu = "New6";
				controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
				controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
			}
			if (DrawButton(new Rect(location5.xMin + 156f, location5.yMax - 34f, 132f, 28f), "Cancel"))
			{
				selectedBlock = null;
				AManager<MapManager>.getInstance().controlMap = true;
			}
		}
		else if (startMenu == "New6")
		{
			if (selectedBlock != null)
			{
				Rect location6 = new Rect(Screen.width / 2 - 270, 32f, 580f, 180f);
				DrawWindow(location6, "Selected Location:", hideBG: false);
				DrawTextCenteredBlack(new Rect(location6.xMin + 8f, location6.yMin + 30f, location6.width - 16f, 110f), "This map has been generated based on the location you've chosen. Use the mouse controls along with the 'WASD' keys (by default) to move the camera and view the terrain. If satisfied with the map, press 'Settle Here' to continue.");
				if (DrawButton(new Rect(location6.xMin + 94f, location6.yMax - 34f, 160f, 28f), "Settle Here"))
				{
					startMenu = "New7";
					Input.ResetInputAxes();
					mapSelectorObj = (Transform)UnityEngine.Object.Instantiate(mapSelector, Vector3.zero, Quaternion.identity);
					mapSelectorObj.GetComponent<StartSelector>().selecting = true;
				}
				if (DrawButton(new Rect(location6.xMin + 306f, location6.yMax - 34f, 160f, 28f), "Go Back"))
				{
					AManager<ChunkManager>.getInstance().DeleteChunkData();
					selectedBlock = null;
					startMenu = "New5";
					AManager<WorldManager>.getInstance().controllerObj.transform.position = new Vector3(0.1f, 2f, -0.1f);
					AManager<WorldManager>.getInstance().bedRock.transform.position = new Vector3(0f, 200f, 0f);
					AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().canControl = false;
					AManager<MapManager>.getInstance().View2D();
					AManager<MapManager>.getInstance().ShowMap(0.15f, 0.15f, 0.7f, 0.7f, starting: true);
					AManager<MapManager>.getInstance().controlMap = true;
					UnityEngine.Object.Destroy(revealMapCube);
				}
			}
		}
		else if (startMenu == "New7")
		{
			Rect location7 = new Rect(Screen.width / 2 - 270, 32f, 580f, 172f);
			DrawWindow(location7, "Select Settling Point", hideBG: false);
			DrawTextCenteredBlack(new Rect(location7.xMin + 8f, location7.yMin + 30f, location7.width - 16f, 100f), "Use the selector and left click to choose the starting location of your settlers' wagon. Press the 'Find New Location' button to return to the World Map. When a settling point has been chosen, the game will begin.");
			if (location7.Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			if (DrawButton(new Rect(location7.xMin + 40f, location7.yMax - 36f, location7.width - 80f, 28f), "Find New Location"))
			{
				UnityEngine.Object.Destroy(mapSelectorObj.GetComponent<StartSelector>().wagon.gameObject);
				UnityEngine.Object.Destroy(mapSelectorObj.gameObject);
				AManager<ChunkManager>.getInstance().DeleteChunkData();
				selectedBlock = null;
				startMenu = "New5";
				AManager<WorldManager>.getInstance().controllerObj.transform.position = new Vector3(0.1f, 2f, -0.1f);
				AManager<WorldManager>.getInstance().bedRock.transform.position = new Vector3(0f, 200f, 0f);
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().canControl = false;
				AManager<MapManager>.getInstance().View2D();
				AManager<MapManager>.getInstance().ShowMap(0.15f, 0.15f, 0.7f, 0.7f, starting: true);
				AManager<MapManager>.getInstance().controlMap = true;
				UnityEngine.Object.Destroy(revealMapCube);
			}
			if (Input.GetMouseButtonDown(0) && !mouseInGUI)
			{
				Input.ResetInputAxes();
				if (mapSelectorObj.GetComponent<StartSelector>().goodPosition)
				{
					Input.ResetInputAxes();
					mapSelectorObj.GetComponent<StartSelector>().selecting = false;
					startMenu = "New8";
					mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().choosing = false;
					mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().RenderTextured();
					mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().isBuilt = true;
					mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().AddBlocks(98);
					mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
				}
			}
		}
		else if (startMenu == "New8")
		{
			Rect location8 = new Rect(Screen.width / 2 - 170, Screen.height / 2 - 120, 340f, 94f);
			DrawWindow(location8, "Position Chosen", hideBG: false);
			if (location8.Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			if (DrawButton(new Rect(location8.xMin + 12f, location8.yMax - 62f, 152f, 28f), "Start Game"))
			{
				AManager<WorldManager>.getInstance().NewWorldStuff(mapSelectorObj.GetComponent<StartSelector>().wagon.position);
				inStartMenu = false;
				inGame = true;
				UnityEngine.Object.Destroy(mapSelectorObj.gameObject);
				AManager<MapManager>.getInstance().Free();
				AManager<WorldManager>.getInstance().GetComponent<Noise>().Free();
				AManager<AchievementManager>.getInstance().RegisterAchievements(wantTutorial);
				if (netMode == "HostNew")
				{
					NetManager.Active.HostStart();
					netMode = string.Empty;
				}
				UnityEngine.Object.Destroy(revealMapCube);
			}
			if (DrawButton(new Rect(location8.xMin + 176f, location8.yMax - 62f, 152f, 28f), "Go Back"))
			{
				startMenu = "New7";
				mapSelectorObj.GetComponent<StartSelector>().selecting = true;
				mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().choosing = true;
				mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().RenderBlue();
				mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().isBuilt = false;
				mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().AddBlocks(0);
				mapSelectorObj.GetComponent<StartSelector>().wagon.GetComponent<BuildStructure>().faction = null;
			}
			DrawCheckBox(new Rect(location8.x + 72f, location8.yMax - 30f, 200f, 24f), "Display Tutorials.", ref wantTutorial);
		}
		else if (startMenu == "Load")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			DrawTextCenteredWhite(new Rect(0f, 290f, Screen.width, 28f), "Choose a Game to Load:");
			loadgameScroll = GUI.BeginScrollView(new Rect(Screen.width / 2 - 250, 342f, 540f, 340f), viewRect: new Rect(0f, 0f, 500f, saveDataFiles.Length * 120), scrollPosition: loadgameScroll);
			num = 0;
			for (int i = 0; i < saveDataFiles.Length; i++)
			{
				WorldManager.SaveFileData saveFileData = saveDataFiles[i];
				if (GUI.Button(new Rect(0f, 120 * i, 500f, 100f), string.Empty, buttonStyle))
				{
					inStartMenu = false;
					AManager<WorldManager>.getInstance().settlementName = saveFileData.name;
					LegacyGUIText loadingText = loadingObj.GetComponent<LegacyGUIText>();
					if (loadingText != null)
					{
						loadingText.text = "Loading " + saveFileData.name + ".";
					}
					StartCoroutine(LoadGame(0.1f, saveFileData.file));
					return;
				}
				DrawTextCenteredWhite(new Rect(0f, 8 + 120 * i, 500f, 24f), saveFileData.name);
				DrawTextCenteredBlack(new Rect(0f, 42 + 120 * i, 500f, 24f), ((saveFileData.day == null) ? string.Empty : ("Day " + saveFileData.day + ".  ")) + ((saveFileData.units == null) ? string.Empty : ("  " + saveFileData.units + " Units.")));
				DrawTextLeftBlack(new Rect(10f, 74 + 120 * i, 500f, 24f), "Map Size:  " + ((saveFileData.size == null) ? "Unknown" : saveFileData.size));
				DrawTextRightBlack(new Rect(0f, 74 + 120 * i, 490f, 24f), string.Empty + ((saveFileData.date == null) ? string.Empty : saveFileData.date));
			}
			GUI.EndScrollView();
			if (DrawButton(new Rect(Screen.width - 16 - 156, Screen.height - 28 - 16, 156f, 28f), "Back To Main"))
			{
				startMenu = "Main";
			}
		}
		else if (startMenu == "Net")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			DrawTextCenteredWhite(new Rect(0f, 290f, Screen.width, 28f), "Network Game (2 players):");
			if (DrawButton(new Rect(Screen.width / 2 - 160, 342f, 320f, 36f), string.Empty))
			{
				netMode = "HostNew";
				startMenu = "New1";
				tempName = "New Settlement";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 160, 386f, 320f, 36f), string.Empty))
			{
				netMode = "HostLoad";
				saveDataFiles = WorldManager.GetSaveDataFiles();
				startMenu = "Load";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 160, 430f, 320f, 36f), string.Empty))
			{
				startMenu = "NetJoin";
			}
			if (DrawButton(new Rect(Screen.width / 2 - 160, 600f, 320f, 36f), "Back"))
			{
				netMode = string.Empty;
				startMenu = "Main";
			}
			DrawTextCenteredBlack(new Rect(0f, 350f, Screen.width, 24f), "Host New Game");
			DrawTextCenteredBlack(new Rect(0f, 394f, Screen.width, 24f), "Host Loaded Game");
			DrawTextCenteredBlack(new Rect(0f, 438f, Screen.width, 24f), "Direct Connect");
			if (NetManager.Active != null && NetManager.Active.NetActive)
			{
				DrawTextCenteredWhite(new Rect(0f, 500f, Screen.width, 24f), NetManager.Active.NetStatus);
			}
		}
		else if (startMenu == "NetJoin")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			Rect location9 = new Rect(Screen.width / 2 - 220, 320f, 440f, 190f);
			DrawWindow(location9, "Direct Connect:", hideBG: false);
			DrawTextLeftBlack(new Rect(location9.xMin + 16f, location9.yMin + 40f, 120f, 24f), "Address:");
			GUI.Box(new Rect(location9.xMin + 140f, location9.yMin + 42f, location9.width - 156f, 24f), string.Empty, boxStyle);
			netIp = DrawTextFieldCenteredWhite("netIp", new Rect(location9.xMin + 140f, location9.yMin + 42f, location9.width - 156f, 24f), netIp, 22);
			DrawTextLeftBlack(new Rect(location9.xMin + 16f, location9.yMin + 72f, 120f, 24f), "Your name:");
			GUI.Box(new Rect(location9.xMin + 140f, location9.yMin + 74f, location9.width - 156f, 24f), string.Empty, boxStyle);
			netPlayerName = DrawTextFieldCenteredWhite("netPlayerName", new Rect(location9.xMin + 140f, location9.yMin + 74f, location9.width - 156f, 24f), netPlayerName, 22);
			if (location9.Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			if (DrawButton(new Rect(location9.xMin + 16f, location9.yMax - 40f, 130f, 28f), "Connect"))
			{
				NetManager.Active.ClientConnect(netIp, netPlayerName);
				if (NetManager.Active.Mode == 2)
				{
					inStartMenu = false;
					inGame = true;
					controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
					controllerObj.GetComponent<ControlPlayer>().SwitchCamera();
				}
				else
				{
					startMenu = "Net";
				}
			}
			if (DrawButton(new Rect(location9.xMax - 146f, location9.yMax - 40f, 130f, 28f), "Back"))
			{
				startMenu = "Net";
			}
			if (NetManager.Active != null && NetManager.Active.NetStatus != string.Empty && NetManager.Active.Mode != 2)
			{
				DrawTextCenteredWhite(new Rect(0f, 530f, Screen.width, 24f), NetManager.Active.NetStatus);
			}
		}
		else if (startMenu == "Options")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			DrawOptions(Screen.height / 2 - 200);
		}
		else if (startMenu == "Controls")
		{
			GUI.DrawTexture(new Rect(Screen.width / 2 - 512, 24f, 1024f, 256f), logo);
			DrawTextLeftWhite(new Rect(8f, Screen.height - 32, 600f, 28f), version);
			DrawControls(Screen.height / 2 - 200);
		}
		else if (startMenu == "Credits")
		{
			creditsScrollPosition.y -= 20f * Time.deltaTime;
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 500f, Screen.width, 36f), "Additional Programming by:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 524f, Screen.width, 36f), "Clayton Singh", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 548f, Screen.width, 36f), "Nathaniel Heintz", centeredTextStyle);
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 616f, Screen.width, 36f), "Music by:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 640f, Screen.width, 36f), "Joseph Toscano", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 664f, Screen.width, 36f), "(http://musicbyjt.com)", centeredTextStyle);
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 748f, Screen.width, 36f), "Resource Descriptions by:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 772f, Screen.width, 36f), "Steve Adamo", centeredTextStyle);
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 844f, Screen.width, 36f), "Logo by:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 868f, Screen.width, 36f), "Pedro Litwinski", centeredTextStyle);
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 1000f, Screen.width, 36f), "Special Thanks To:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 24f, Screen.width, 24f), "Katie Reed", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 48f, Screen.width, 24f), "Michael Milford", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 72f, Screen.width, 24f), "Pamela Reip", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 96f, Screen.width, 24f), "Matthew Schulz", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 120f, Screen.width, 24f), "Richard Reip", centeredTextStyle);
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1024f + 144f, Screen.width, 24f), "GenerikB", centeredTextStyle);
			int num4 = 0;
			for (num4 = 0; num4 < thankYou.Length; num4++)
			{
				GUI.Label(new Rect(0f, creditsScrollPosition.y + 1200f + (float)(num4 * 24), Screen.width, 24f), thankYou[num4], centeredTextStyle);
			}
			num4 += 5;
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 1200f + (float)(num4 * 24), Screen.width, 36f), "And to everyone who pledged, donated, and purchased the game.");
			num4 += 10;
			DrawTextCenteredWhite(new Rect(0f, creditsScrollPosition.y + 1200f + (float)(num4 * 24), Screen.width, 36f), "Timber and Stone created by:");
			GUI.Label(new Rect(0f, creditsScrollPosition.y + 1230f + (float)(num4 * 24), Screen.width, 24f), "Robert Reed", centeredTextStyle);
			if (DrawButton(new Rect(Screen.width - 16 - 156, Screen.height - 28 - 16, 156f, 28f), "Back To Main"))
			{
				startMenu = "Main";
			}
		}
	}

	public void InGameGUI()
	{
		AManager<UnitManager>.getInstance().CheckForGameOver();
		if (gameOver)
		{
			GameOverMenu();
		}
		MonoBehaviour selectedObject = controllerObj.GetComponent<ControlPlayer>().selectedObject;
		if (selectedObject is IGUIWindow)
		{
			((IGUIWindow)selectedObject).DrawGUI();
		}
		if (new Rect(Screen.width / 2 - topButtonWidth * topTotal / 2 - topXSpacing, topStartY, topTotal * topButtonWidth + (topTotal - 1) * topXSpacing, topButtonHeight).Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		if (migrant != null)
		{
			Migrant(migrant);
		}
		if (merchantTrade != null)
		{
			TradeWindow();
		}
		if (adventureStorage != null)
		{
			ShowAdventurerInventory();
		}
		if (netWagonPlacing)
		{
			DrawNetWagonOverlay();
		}
		if (escapeMenu > -1)
		{
			EscapeMenu();
		}
		if (watchedResources.Count > 0)
		{
			WatchResources();
		}
		if (GUI.tooltip != string.Empty)
		{
			ParseToolTip();
			// Unity 6 keeps GUI.tooltip after the mouse leaves the control that
			// set it (the stuck "mass 0,1" hint). Dropping it at the end of the
			// pass makes every tooltip one frame fresh: no geometry, no frame
			// counters, no scrollview matrix tricks.
			GUI.tooltip = string.Empty;
		}
	}

	public void GameSpeedGUI()
	{
		int num = Screen.width - 120;
		int num2 = 44;
		if (Screen.width > 1520)
		{
			num2 -= 40;
		}
		DrawTextLeftWhite(new Rect(10f, num2 + 5, 300f, 24f), "Day " + day + ",   " + timeOfDay);
		// network game: only the host controls the game speed
		NetManager netSpeed = NetManager.Active;
		bool speedHost = (netSpeed == null || !netSpeed.IsClient);
		if (speedHost && GUI.Button(new Rect(num - 5, num2 + 4, 26f, 26f), string.Empty, blankButtonStyle))
		{
			AManager<TimeManager>.getInstance().pause();
		}
		if (speedHost && GUI.Button(new Rect(num + 27, num2 + 4, 26f, 26f), string.Empty, blankButtonStyle))
		{
			AManager<TimeManager>.getInstance().play(1f);
		}
		if (speedHost && GUI.Button(new Rect(num + 58, num2 + 4, 26f, 26f), string.Empty, blankButtonStyle))
		{
			AManager<TimeManager>.getInstance().play(2f);
		}
		if (speedHost && GUI.Button(new Rect(num + 84, num2 + 4, 26f, 26f), string.Empty, blankButtonStyle))
		{
			AManager<TimeManager>.getInstance().pause();
			StartCoroutine(AManager<TimeManager>.getInstance().AdvanceOneFrame());
		}
		if (Time.timeScale == 0f)
		{
			GUI.DrawTexture(new Rect(num - 8, num2 + 1, 32f, 32f), gameSpeedSelector);
		}
		else if (Time.timeScale == 1f)
		{
			GUI.DrawTexture(new Rect(num + 26, num2 + 1, 32f, 32f), gameSpeedSelector);
		}
		else
		{
			GUI.DrawTexture(new Rect(num + 57, num2 + 1, 32f, 32f), gameSpeedSelector);
		}
		GUI.DrawTexture(new Rect(num - 20, num2 + 5, 128f, 24f), gameSpeedButtons);
		if (new Rect(num - 8, num2 - 2, 110f, 28f).Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		string text = string.Empty;
		if (AManager<Options>.getInstance().toggleOptions[12])
		{
			text += GetComponent<FPSCounter>().FPSText;
		}
		if (AManager<Options>.getInstance().toggleOptions[11])
		{
			if (text != string.Empty)
			{
				text += ", ";
			}
			text = text + "Depth: " + AManager<ChunkManager>.getInstance().shownZLevel;
		}
		DrawTextLeftWhite(new Rect(8f, num2 + 38, 180f, 24f), text);
	}

	public void ParseToolTip()
	{
		int num = 0;
		string[] array = GUI.tooltip.Split("/"[0]);
		switch (array[0])
		{
		case "mass":
		{
			// Stale GUI.tooltip (Unity 6 engine bug) is dropped at the end of
			// every OnGUI pass in the caller, so anything reaching here was set
			// by a mass label under the mouse this frame (user report 13.12).
			float num3 = float.Parse(array[1]);
			Rect position = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 88f, 24f);
			GUI.Box(position, string.Empty, boxStyle);
			GUI.Label(new Rect(position.xMin + 6f, position.yMin + 4f, position.width, 24f), "Mass: " + num3, textStyle);
			return;
		}
		case "trade tooltip":
		{
			// TradeWindow() draws only while merchantTrade != null; this is its rect.
			Rect tradeRect = new Rect(Screen.width / 2 - 280f, 172f, 560f, 162f);
			if (merchantTrade == null || !tradeRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug): trade window closed or mouse left it.
				return;
			}
			int id = int.Parse(array[1]);
			Rect rect2 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 4f, 200f, 28f);
			DrawTextLeftWhite(new Rect(rect2.xMin + 6f, rect2.yMin + 4f, rect2.width, 28f), "Stockpiled: " + Utility.FormatNumberPostfix(storage[Resource.FromID(id)]));
			return;
		}
		case "upgrade tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug): only trust it while the
				// mouse is still over the control that set it.
				return;
			}
			BuildStructure component2 = AManager<ResourceManager>.getInstance().buildObjects[int.Parse(array[1])].GetComponent<BuildStructure>();
			BuildStructure component3 = AManager<ResourceManager>.getInstance().buildObjects[int.Parse(array[2])].GetComponent<BuildStructure>();
			Rect location4 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 300f, 106f);
			DrawWindow(location4, string.Empty, hideBG: false);
			GUI.Box(new Rect(location4.x + 6f, location4.yMax - 52f, location4.width - 12f, 46f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(location4.x + 8f, location4.yMin + 4f, location4.width, 24f), component3.structureName + " Upgrade");
			num = 0;
			GUI.DrawTexture(new Rect(location4.x + 16f, location4.yMax - 46f, 32f, 32f), AManager<AssetManager>.getInstance().GetSkillIconFromProfession(component3.requiredCrafter));
			DrawTextLeftWhite(new Rect(location4.x + 16f + 22f, location4.yMax - 46f + 18f, 32f, 32f), string.Empty + component3.requiredCrafterLevel);
			if (component3.requiresHammer)
			{
				GUI.DrawTexture(new Rect(location4.x + 72f, location4.yMax - 46f, 32f, 32f), AManager<AssetManager>.getInstance().resourceIcons[67]);
			}
			for (int j = 0; j < component3.resourceTypes.Length; j++)
			{
				GUI.DrawTexture(new Rect(location4.xMax - 8f - 46f - (float)(j * 46), location4.yMax - 46f, 32f, 32f), Resource.FromID(component3.resourceTypes[j]).icon);
				if (storage[Resource.FromID(component3.resourceTypes[j])] < component3.resourceAmounts[j])
				{
					GUI.color = Color.gray;
				}
				DrawTextLeftWhite(new Rect(location4.xMax - 8f - 46f - (float)(j * 46) + 22f, location4.yMax - 46f + 18f, 32f, 32f), string.Empty + component3.resourceAmounts[j], GUI.color);
				GUI.color = Color.white;
			}
			DrawTextCenteredBlack(new Rect(location4.xMin + 8f, location4.yMin + 28f, location4.width - 16f, 72f), "Increases capacity by " + (component3.storageAmount - component2.storageAmount) + ".");
			return;
		}
		case "buildstructure tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 keeps the last value after the mouse
				// leaves the control): the mouse is not over a build button this
				// frame (it moved to the menu header, the title bar or the world),
				// so this hint belongs to a build button hovered earlier.
				return;
			}
			int num4 = int.Parse(array[1]);
			BuildStructure component = AManager<ResourceManager>.getInstance().buildObjects[num4].GetComponent<BuildStructure>();
			Rect location3 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 356f, 140f);
			DrawWindow(location3, string.Empty, hideBG: false);
			GUI.Box(new Rect(location3.x + 6f, location3.yMax - 52f, location3.width - 12f, 46f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(location3.xMin + 8f, location3.yMin + 4f, location3.width, 24f), component.structureName);
			num = 0;
			GUI.DrawTexture(new Rect(location3.x + 16f, location3.yMax - 46f, 32f, 32f), AManager<AssetManager>.getInstance().GetSkillIconFromProfession(component.requiredCrafter));
			DrawTextLeftWhite(new Rect(location3.x + 16f + 22f, location3.yMax - 46f + 18f, 32f, 32f), string.Empty + component.requiredCrafterLevel);
			if (component.requiresHammer)
			{
				GUI.DrawTexture(new Rect(location3.x + 72f, location3.yMax - 46f, 32f, 32f), AManager<AssetManager>.getInstance().resourceIcons[67]);
			}
			for (int i = 0; i < component.resourceTypes.Length; i++)
			{
				GUI.DrawTexture(new Rect(location3.xMax - 8f - 46f - (float)(i * 46), location3.yMax - 46f, 32f, 32f), Resource.FromID(component.resourceTypes[i]).icon);
				if (storage[Resource.FromID(component.resourceTypes[i])] < component.resourceAmounts[i])
				{
					GUI.color = Color.gray;
				}
				DrawTextLeftWhite(new Rect(location3.xMax - 8f - 46f - (float)(i * 46) + 22f, location3.yMax - 46f + 18f, 32f, 32f), string.Empty + component.resourceAmounts[i], GUI.color);
				GUI.color = Color.white;
			}
			DrawTextLeftBlack(new Rect(location3.xMin + 8f, location3.yMin + 28f, location3.width - 16f, 72f), component.tooltipInfo);
			return;
		}
		case "constructionmaterial tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug), same precise guard as
				// buildstructure above.
				return;
			}
			BlockProperties blockProperties = BlockProperties.blocks[int.Parse(array[1])];
			Rect location2 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + -2f, 44f, 88f);
			if (blockProperties.getConstructingResource().Count == 1)
			{
				location2.height = 48f;
			}
			DrawWindow(location2, string.Empty, hideBG: false, hideTitle: true);
			int num2 = 0;
			{
				foreach (KeyValuePair<Resource, ushort> item in blockProperties.getConstructingResource())
				{
					GUI.DrawTexture(new Rect(location2.x + 6f, location2.y + 6f + (float)(num2 * 40), 32f, 32f), item.Key.icon);
					if (storage[item.Key] < item.Value)
					{
						GUI.color = Color.gray;
					}
					DrawTextLeftWhite(new Rect(location2.x + 6f + 22f, location2.y + (float)(num2 * 40) + 6f + 18f, 32f, 32f), string.Empty + item.Value, GUI.color);
					GUI.color = Color.white;
					num2++;
				}
				return;
			}
		}
		case "tutorial tooltip":
		{
			if (!tutorialPanelHot)
			{
				// stale GUI.tooltip (engine bug): mouse is no longer over the panel
				return;
			}
			AAchievement aAchievement = AManager<AchievementManager>.getInstance().Get(array[1]);
			if (aAchievement == null)
			{
				return;
			}
			aAchievement.viewed = true;
			Rect location = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 660f, 148f);
			DrawWindow(location, string.Empty, hideBG: false);
			DrawTextLeftWhite(new Rect(location.xMin + 8f, location.yMin + 4f, location.width, 24f), aAchievement.Name);
			DrawTextLeftBlack(new Rect(location.xMin + 8f, location.yMin + 30f, location.width - 16f, 120f), aAchievement.Description);
			return;
		}
		case "unitname tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug): only trust it while the
				// mouse is still over the control that set it.
				return;
			}
			int index = int.Parse(array[1]);
			Rect position4 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 180f, 24f);
			APlayableEntity aPlayableEntity = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>().ElementAtOrDefault(index);
			if (aPlayableEntity != null)
			{
				GUI.Box(position4, "Lv. " + aPlayableEntity.getProfession().getLevel() + " " + aPlayableEntity.getProfession().getProfessionName(), boxStyle);
			}
			return;
		}
		case "skill tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug): only trust it while the
				// mouse is still over the control that set it.
				return;
			}
			string text2 = "Lv. " + array[1] + " " + array[2];
			Rect rect3 = new Rect(Event.current.mousePosition.x - 16f, Event.current.mousePosition.y + 12f, text2.Length * 12, 24f);
			GUI.Box(rect3, string.Empty, boxStyle);
			DrawTextCenteredWhite(rect3, text2);
			return;
		}
		case "resource tooltip":
		{
			if (tooltipHotFrame != Time.frameCount || !tooltipHotRect.Contains(Event.current.mousePosition))
			{
				// Stale GUI.tooltip (Unity 6 engine bug): only trust it while the
				// mouse is still over the control that set it.
				return;
			}
			Resource resource = Resource.FromID(int.Parse(array[1]));
			string text = resource.name + " (" + storage[resource] + ")";
			Rect rect = new Rect(Event.current.mousePosition.x - 16f, Event.current.mousePosition.y + 12f, text.Length * 12, 24f);
			if (rect.xMax > (float)Screen.width)
			{
				rect.x -= rect.xMax - (float)Screen.width;
			}
			GUI.Box(rect, string.Empty, boxStyle);
			DrawTextCenteredWhite(rect, text);
			return;
		}
		case "pixel lighting":
		{
			Rect position3 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 228f, 116f);
			GUI.Box(position3, string.Empty, boxStyle);
			GUI.Label(new Rect(position3.xMin + 4f, position3.yMin + 4f, position3.width - 8f, position3.height - 8f), "Per-Pixel lighting allows for advanced lighting functions such as dynamic shadows and SSAO.", centeredTextStyle);
			return;
		}
		case "vertex lighting":
		{
			Rect position2 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 248f, 116f);
			GUI.Box(position2, string.Empty, boxStyle);
			GUI.Label(new Rect(position2.xMin + 4f, position2.yMin + 4f, position2.width - 8f, position2.height - 8f), "Per-Vertex lighting is fast, but may cause seams when many light sources are present. Use this if you have an slower computer or old gfx card.", centeredTextStyle);
			return;
		}
		}
		string[] array2 = GUI.tooltip.Split("/"[0]);
		string[] array3 = GUI.tooltip.Split("'"[0]);
		int num5 = int.Parse(array2[0]);
		Rect position5 = new Rect(Event.current.mousePosition.x + 16f, Event.current.mousePosition.y + 12f, 228f, 32 + num5 * 32);
		GUI.Box(position5, string.Empty, boxStyle);
		GUI.Box(new Rect(position5.xMin, position5.yMin, position5.width, 24f), "Crafting Requirements:", boxStyle);
		num = 0;
		for (int k = 0; k < array2.Length; k++)
		{
			switch (int.Parse(array2[k]))
			{
			case -1:
				GUI.Label(new Rect(position5.xMin, position5.yMin + 28f + (float)(num * 28), position5.width, 24f), "Any Crafter", centeredTextStyle);
				num++;
				break;
			case -20:
				GUI.Label(new Rect(position5.xMin, position5.yMin + 28f + (float)(num * 28), position5.width, 24f), "Woodworking Bench", centeredTextStyle);
				num++;
				break;
			}
		}
		GUI.color = Color.black;
		GUI.Label(new Rect(position5.xMin + 12f, position5.yMin + (float)(num * 28) + 5f, position5.width - 24f, 24f), "___________________", centeredTextStyle);
		GUI.Label(new Rect(position5.xMin + 12f, position5.yMin + (float)(num * 28) + 6f, position5.width - 24f, 24f), "___________________", centeredTextStyle);
		GUI.color = Color.white;
		for (int l = 1; l < array2.Length; l += 2)
		{
			switch (int.Parse(array2[l]))
			{
			case 0:
				GUI.Label(new Rect(position5.xMin + 50f, position5.yMin + 38f + (float)(num * 28), 120f, 24f), "Dirt", textStyle);
				GUI.Label(new Rect(position5.xMin + 160f, position5.yMin + 38f + (float)(num * 28), 100f, 24f), int.Parse(array2[l + 1]) + "   (" + storage[Resource.FromID(0)].ToString() + ")", textStyle);
				num++;
				break;
			case 1:
				GUI.Label(new Rect(position5.xMin + 50f, position5.yMin + 38f + (float)(num * 28), 120f, 24f), "Raw Stone", textStyle);
				GUI.Label(new Rect(position5.xMin + 160f, position5.yMin + 38f + (float)(num * 28), 100f, 24f), int.Parse(array2[l + 1]) + "   (" + storage[Resource.FromID(1)].ToString() + ")", textStyle);
				num++;
				break;
			case 2:
				GUI.Label(new Rect(position5.xMin + 50f, position5.yMin + 38f + (float)(num * 28), 120f, 24f), "Wood Logs", textStyle);
				GUI.Label(new Rect(position5.xMin + 160f, position5.yMin + 38f + (float)(num * 28), 100f, 24f), int.Parse(array2[l + 1]) + "   (" + storage[Resource.FromID(2)].ToString() + ")", textStyle);
				num++;
				break;
			}
		}
	}

	public void DrawProgressBar(Rect positionRect, float percent, bool showBG)
	{
		if (showBG)
		{
			GUI.Box(positionRect, string.Empty, progressBGStyle);
		}
		if (percent < 0f)
		{
			GUI.DrawTexture(new Rect(positionRect.xMax - 4f + positionRect.width * percent, positionRect.y + 4f, (0f - positionRect.width) * percent, positionRect.height - 6f), progressRed);
		}
		else
		{
			GUI.DrawTexture(new Rect(positionRect.x + 4f, positionRect.y + 4f, (positionRect.width - 6f) * percent, positionRect.height - 6f), progressFG);
		}
	}

	public void DrawBattleDamage(DamageTaken damage, Transform entity, bool playerDelivered)
	{
		damage.counter -= 0.5f * Time.deltaTime; // orig 1.5 (lifespan 2/1.5 = 1.3 s); slowed 3x so the number is readable; rise distance unchanged (35*counter)
		if (AManager<Options>.getInstance().toggleOptions[10])
		{
			Vector3 vector = Camera.main.WorldToViewportPoint(entity.position + new Vector3(0f, 0.5f, 0f));
			GUI.color = new Color(255f, 255f, 255f, damage.counter);
			if (!playerDelivered)
			{
				GUI.color = new Color(255f, 0f, 0f, damage.counter);
			}
			if (damage.critical)
			{
				GUI.color = new Color(255f, 255f, 0f, damage.counter);
			}
			GUI.Label(new Rect((float)Screen.width * vector.x - 30f, (float)Screen.height - (float)Screen.height * vector.y - 50f + 35f * damage.counter, 60f, 40f), string.Empty + damage.damage, battleTextStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawLineBlack(Rect location)
	{
		DrawLine(location, Color.black);
	}

	public void DrawLine(Rect location, Color color)
	{
		Color color2 = GUI.color;
		GUI.color = color;
		GUI.DrawTexture(location, lineTex);
		GUI.color = color2;
	}

	public void DrawTextLeftBlack(Rect location, string text)
	{
		if (!(text == string.Empty))
		{
			GUI.color = new Color(0f, 0f, 0f, 0.2f);
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, textStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin + 2f, location.width, location.height), text, textStyle);
			GUI.color = Color.black;
			GUI.Label(location, text, textStyle);
			GUI.Label(location, text, textStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawTextRightBlack(Rect location, string text)
	{
		if (!(text == string.Empty))
		{
			GUI.color = new Color(0f, 0f, 0f, 0.2f);
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, rightTextStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin + 2f, location.width, location.height), text, rightTextStyle);
			GUI.color = Color.black;
			GUI.Label(location, text, rightTextStyle);
			GUI.Label(location, text, rightTextStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawTextCenteredBlack(Rect location, string text)
	{
		if (!(text == string.Empty))
		{
			GUI.color = new Color(0f, 0f, 0f, 0.2f);
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, centeredTextStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin + 2f, location.width, location.height), text, centeredTextStyle);
			GUI.color = Color.black;
			GUI.Label(location, text, centeredTextStyle);
			GUI.Label(location, text, centeredTextStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawTextLeftWhite(Rect location, string text)
	{
		DrawTextLeftWhite(location, text, Color.white);
	}

	public void DrawTextRightWhite(Rect location, string text)
	{
		DrawTextRightWhite(location, text, Color.white);
	}

	public void DrawTextCenteredWhite(Rect location, string text)
	{
		DrawTextCenteredColor(location, text, Color.white);
	}

	public string DrawTextFieldCenteredWhite(string name, Rect location, string text, int maxLength)
	{
		return DrawTextFieldCenteredWhite(name, location, text, Color.white, maxLength);
	}

	public void DrawWindow(Rect location, string text, bool hideBG)
	{
		DrawWindow(location, text, hideBG, hideTitle: false);
	}

	public void DrawWindow(Rect location, string text, bool hideBG, bool hideTitle)
	{
		if (!hideBG)
		{
			GUI.DrawTextureWithTexCoords(location, windowBG, new Rect(0f, 0f, location.width / (float)windowBG.width, location.height / (float)windowBG.height));
		}
		if (!hideTitle)
		{
			GUI.Box(location, string.Empty, windowStyle);
		}
		else
		{
			GUI.Box(location, string.Empty, windowBoxStyle);
		}
		DrawTextCenteredWhite(new Rect(location.x, location.y + 4f, location.width, 32f), text);
	}

	public void DrawNotification(Rect location, string text, float alpha)
	{
		if (!(text == string.Empty) && !(alpha <= 0f))
		{
			GUI.color = new Color(0f, 0f, 0f, alpha);
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, textStyle);
			GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height - 2f), text, textStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, textStyle);
			GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, textStyle);
			GUI.color = new Color(1f, 1f, 1f, alpha);
			GUI.Label(location, text, textStyle);
			GUI.Label(location, text, textStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawUrgentNotification(Rect location, string text, Color col)
	{
		GUI.color = Color.black;
		GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, textStyle);
		GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height - 2f), text, textStyle);
		GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, textStyle);
		GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, textStyle);
		GUI.color = col;
		GUI.Label(location, text, textStyle);
		GUI.Label(location, text, textStyle);
		GUI.color = Color.white;
	}

	public void DrawTextLeftWhite(Rect location, string text, Color col)
	{
		if (!(text == string.Empty))
		{
			GUI.color = Color.black;
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, textStyle);
			GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height - 2f), text, textStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, textStyle);
			GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, textStyle);
			GUI.color = col;
			GUI.Label(location, text, textStyle);
			GUI.Label(location, text, textStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawTextRightWhite(Rect location, string text, Color col)
	{
		if (!(text == string.Empty))
		{
			GUI.color = Color.black;
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height + 2f), text, rightTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height - 2f), text, rightTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin, location.width + 2f, location.height), text, rightTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin, location.width - 2f, location.height), text, rightTextStyle);
			GUI.color = col;
			GUI.Label(location, text, rightTextStyle);
			GUI.Label(location, text, rightTextStyle);
			GUI.color = Color.white;
		}
	}

	public void DrawLargeTextCenteredWhite(Rect location, string text)
	{
		if (!(text == string.Empty))
		{
			GUI.color = Color.black;
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height), text, largeCenteredTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height), text, largeCenteredTextStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, largeCenteredTextStyle);
			GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, largeCenteredTextStyle);
			GUI.color = Color.white;
			GUI.Label(location, text, largeCenteredTextStyle);
			GUI.Label(location, text, largeCenteredTextStyle);
		}
	}

	public void DrawTextCenteredColor(Rect location, string text, Color col)
	{
		if (!(text == string.Empty))
		{
			GUI.color = Color.black;
			GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height), text, centeredTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height), text, centeredTextStyle);
			GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, centeredTextStyle);
			GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, centeredTextStyle);
			GUI.color = col;
			GUI.Label(location, text, centeredTextStyle);
			GUI.Label(location, text, centeredTextStyle);
			GUI.color = Color.white;
		}
	}

	public string DrawTextFieldCenteredWhite(string name, Rect location, string text, Color col, int maxLength)
	{
		GUI.color = col;
		text = GUI.TextField(new Rect(location.xMin - 1f, location.yMin, location.width, location.height), text.Replace("\n", string.Empty).Replace("\r", string.Empty), maxLength, centeredTextStyle);
		GUI.color = Color.black;
		GUI.Label(new Rect(location.xMin, location.yMin + 2f, location.width, location.height), text, centeredTextStyle);
		GUI.Label(new Rect(location.xMin, location.yMin - 2f, location.width, location.height), text, centeredTextStyle);
		GUI.Label(new Rect(location.xMin + 2f, location.yMin, location.width, location.height), text, centeredTextStyle);
		GUI.Label(new Rect(location.xMin - 2f, location.yMin, location.width, location.height), text, centeredTextStyle);
		GUI.color = col;
		GUI.Label(location, text, centeredTextStyle);
		GUI.Label(location, text, centeredTextStyle);
		GUI.color = Color.white;
		return text;
	}

	public bool DrawCheckBox(Rect location, string text, ref bool toggle)
	{
		return DrawCheckBox(location, text, ref toggle, checkBoxStyle);
	}

	public bool DrawCheckBox(Rect location, string text, ref bool toggle, GUIStyle style)
	{
		bool flag = toggle;
		toggle = GUI.Toggle(location, toggle, string.Empty, style);
		DrawTextLeftBlack(new Rect(location.x + 24f, location.y, location.width - 24f, location.height), text);
		return flag != toggle;
	}

	public bool DrawButton(Rect location, string text)
	{
		return DrawButton(location, text, selected: false);
	}

	public bool DrawButton(Rect location, string text, bool selected)
	{
		bool result = ((!selected) ? GUI.Button(location, string.Empty, buttonStyle) : GUI.Button(location, string.Empty, buttonStyle2));
		DrawTextCenteredBlack(new Rect(location.x, location.y + 4f, location.width, location.height), text);
		return result;
	}

	public bool DrawRadioButton(Rect location, string text, bool toggle)
	{
		bool result = GUI.Button(location, string.Empty, hiddenButtonStyle);
		GUI.Toggle(location, toggle, string.Empty, radioButtonStyle);
		DrawTextLeftBlack(new Rect(location.x + 24f, location.y, location.width - 24f, location.height), text);
		return result;
	}

	public void WatchResources()
	{
		List<int> list = new List<int>();
		int num = Screen.width - 46;
		int num2 = 96;
		for (int i = 0; i < watchedResources.Count; i++)
		{
			if (AManager<ResourceManager>.getInstance().resources.Length <= 0 || AManager<ResourceManager>.getInstance().resources.Length < watchedResources[i] || AManager<ResourceManager>.getInstance().resources[watchedResources[i]] == null)
			{
				list.Add(watchedResources[i]);
				continue;
			}
			Resource resource = AManager<ResourceManager>.getInstance().resources[watchedResources[i]];
			if (num2 > Screen.height - 120)
			{
				num -= 84;
				num2 = 96;
			}
			GUI.DrawTexture(new Rect(num, num2, 32f, 32f), resource.icon);
			DrawTextRightWhite(new Rect(num - 52, num2 + 22, 78f, 24f), Utility.FormatNumberPostfix(storage[resource]));
			if (GUI.Button(new Rect(num, num2, 32f, 32f), string.Empty, hiddenButtonStyle) && Event.current.button == 1)
			{
				mouseInGUI = true;
				watchedResources.RemoveAt(i);
			}
			num2 += 46;
		}
		foreach (int item in list)
		{
			bool flag = false;
			int num3 = -1;
			foreach (int watchedResource in watchedResources)
			{
				if (item == watchedResources[watchedResource])
				{
					flag = true;
					num3 = watchedResource;
					break;
				}
			}
			if (flag && num3 > 0)
			{
				watchedResources.RemoveAt(num3);
			}
		}
	}

	public void AddSpare(APlayableEntity unit, int id)
	{
		unit.inventory.addRequestedItem(id);
		Input.ResetInputAxes();
	}

	public void RemoveSpare(APlayableEntity unit, int id)
	{
		unit.inventory.removeRequestedItem(id);
		Input.ResetInputAxes();
	}

	public void InventorySlotPrefs(Rect window, APlayableEntity unitI)
	{
		Rect location = new Rect(0f, 0f, 0f, 0f);
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		if (inventorySlot == 1 && unitI.getProfession() is Adventurer)
		{
			List<int> list = new List<int>();
			list.AddRange(AManager<ResourceManager>.getInstance().listIndexSword);
			list.AddRange(AManager<ResourceManager>.getInstance().listIndexPolearm);
			list.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowFire);
			list.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowWorst);
			location = new Rect(window.xMin + 438f, window.yMin + 50f, 260f, 56 + list.Count * 24);
			DrawWindow(location, "<  Main Hand", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 8f, location.yMin + 28f, location.width - 16f, 28f), "- Remove -"))
			{
				if (unitI.weaponR != null)
				{
					IStorage storage;
					IStorage obj = (storage = unitI.faction.storage);
					Resource weaponR;
					Resource r = (weaponR = unitI.weaponR);
					int num = storage[weaponR];
					obj[r] = num + 1;
				}
				unitI.SetHandR(null);
				inventorySlot = 0;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Resource resource = Resource.FromID(list[i]);
				bool flag = false;
				if (unitI.faction.storage[resource] > 0)
				{
					flag = true;
					if (GUI.Button(new Rect(location.xMin + 2f, location.yMin + 23f + 30f + (float)(i * 24), location.width - 4f, 24f), string.Empty, blankButtonStyle))
					{
						if (unitI.weaponR != null)
						{
							unitI.faction.storage.addResource(unitI.weaponR, 1);
						}
						if (unitI.faction.storage.removeResource(resource, 1))
						{
							unitI.SetHandR(resource);
						}
						inventorySlot = 0;
					}
				}
				if (flag)
				{
					DrawTextLeftWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(i * 24), 194f, 24f), resource.name);
					DrawTextRightWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(i * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource]);
				}
				else
				{
					DrawTextLeftBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(i * 24), 194f, 24f), resource.name);
					DrawTextRightBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(i * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource]);
				}
			}
		}
		if (inventorySlot == 2 && unitI.getProfession() is Adventurer)
		{
			List<int> list2 = new List<int>();
			list2.AddRange(AManager<ResourceManager>.getInstance().listIndexBow);
			list2.AddRange(AManager<ResourceManager>.getInstance().listIndexShield);
			location = new Rect(window.xMin + 438f, window.yMin + 50f, 260f, 56 + list2.Count * 24);
			DrawWindow(location, "<  Off Hand", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 8f, location.yMin + 28f, location.width - 16f, 28f), "- Remove -"))
			{
				if (unitI.weaponL != null)
				{
					unitI.faction.storage.addResource(unitI.weaponL, 1);
				}
				unitI.SetHandL(null);
				inventorySlot = 0;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				Resource resource2 = Resource.FromID(list2[j]);
				bool flag2 = false;
				if (unitI.faction.storage[resource2] > 0)
				{
					flag2 = true;
					if (GUI.Button(new Rect(location.xMin + 2f, location.yMin + 23f + 30f + (float)(j * 24), location.width - 4f, 24f), string.Empty, blankButtonStyle))
					{
						if (unitI.weaponL != null)
						{
							unitI.faction.storage.addResource(unitI.weaponL, 1);
						}
						if (unitI.faction.storage.removeResource(resource2, 1))
						{
							unitI.SetHandL(resource2);
						}
						inventorySlot = 0;
					}
				}
				if (flag2)
				{
					DrawTextLeftWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(j * 24), 194f, 24f), resource2.name);
					DrawTextRightWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(j * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource2]);
				}
				else
				{
					DrawTextLeftBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(j * 24), 194f, 24f), resource2.name);
					DrawTextRightBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(j * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource2]);
				}
			}
		}
		if (inventorySlot == 3 && unitI.getProfession() is Adventurer)
		{
			List<int> list3 = new List<int>();
			list3.AddRange(AManager<ResourceManager>.getInstance().listIndexLightHelm);
			list3.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyHelm);
			location = new Rect(window.xMin + 438f, window.yMin + 50f, 260f, 56 + list3.Count * 24);
			DrawWindow(location, "<  Helmet", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 8f, location.yMin + 28f, location.width - 16f, 28f), "- Remove -"))
			{
				if (unitI.armorHelm != null)
				{
					unitI.faction.storage.addResource(unitI.armorHelm, 1);
				}
				unitI.SetHelm(null);
				inventorySlot = 0;
			}
			for (int k = 0; k < list3.Count; k++)
			{
				Resource resource3 = Resource.FromID(list3[k]);
				bool flag3 = false;
				if (unitI.faction.storage[resource3] > 0)
				{
					flag3 = true;
					if (GUI.Button(new Rect(location.xMin + 2f, location.yMin + 23f + 30f + (float)(k * 24), location.width - 4f, 24f), string.Empty, blankButtonStyle))
					{
						if (unitI.armorHelm != null)
						{
							unitI.faction.storage.addResource(resource3, 1);
						}
						if (unitI.faction.storage.removeResource(resource3, 1))
						{
							unitI.SetHelm(resource3);
						}
						inventorySlot = 0;
					}
				}
				if (flag3)
				{
					DrawTextLeftWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(k * 24), 194f, 24f), resource3.name);
					DrawTextRightWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(k * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource3]);
				}
				else
				{
					DrawTextLeftBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(k * 24), 194f, 24f), resource3.name);
					DrawTextRightBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(k * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource3]);
				}
			}
		}
		if (inventorySlot == 4 && unitI.getProfession() is Adventurer)
		{
			List<int> list4 = new List<int>();
			list4.AddRange(AManager<ResourceManager>.getInstance().listIndexLightChest);
			list4.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyChest);
			location = new Rect(window.xMin + 438f, window.yMin + 50f, 260f, 56 + list4.Count * 24);
			DrawWindow(location, "<  Chestpiece", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 8f, location.yMin + 28f, location.width - 16f, 28f), "- Remove -"))
			{
				if (unitI.armorChest != null)
				{
					unitI.faction.storage.addResource(unitI.armorChest, 1);
				}
				unitI.SetChest(null);
				inventorySlot = 0;
			}
			for (int l = 0; l < list4.Count; l++)
			{
				Resource resource4 = Resource.FromID(list4[l]);
				bool flag4 = false;
				if (unitI.faction.storage[resource4] > 0)
				{
					flag4 = true;
					if (GUI.Button(new Rect(location.xMin + 2f, location.yMin + 23f + 30f + (float)(l * 24), location.width - 4f, 24f), string.Empty, blankButtonStyle))
					{
						if (unitI.armorChest != null)
						{
							unitI.faction.storage.addResource(unitI.armorChest, 1);
						}
						if (unitI.faction.storage.removeResource(resource4, 1))
						{
							unitI.SetChest(resource4);
						}
						inventorySlot = 0;
					}
				}
				if (flag4)
				{
					DrawTextLeftWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(l * 24), 194f, 24f), resource4.name);
					DrawTextRightWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(l * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource4]);
				}
				else
				{
					DrawTextLeftBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(l * 24), 194f, 24f), resource4.name);
					DrawTextRightBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(l * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource4]);
				}
			}
		}
		if (inventorySlot == 5 && unitI.getProfession() is Adventurer)
		{
			List<int> list5 = new List<int>();
			list5.AddRange(AManager<ResourceManager>.getInstance().listIndexLightLegs);
			list5.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyLegs);
			location = new Rect(window.xMin + 438f, window.yMin + 50f, 260f, 56 + list5.Count * 24);
			DrawWindow(location, "<  Leggings", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 8f, location.yMin + 28f, location.width - 16f, 28f), "- Remove -"))
			{
				if (unitI.armorBoots != null)
				{
					unitI.faction.storage.addResource(unitI.armorBoots, 1);
				}
				unitI.SetBoots(null);
				inventorySlot = 0;
			}
			for (int m = 0; m < list5.Count; m++)
			{
				Resource resource5 = Resource.FromID(list5[m]);
				bool flag5 = false;
				if (unitI.faction.storage[resource5] > 0)
				{
					flag5 = true;
					if (GUI.Button(new Rect(location.xMin + 2f, location.yMin + 23f + 30f + (float)(m * 24), location.width - 4f, 24f), string.Empty, blankButtonStyle))
					{
						if (unitI.armorBoots != null)
						{
							unitI.faction.storage.addResource(unitI.armorBoots, 1);
						}
						if (unitI.faction.storage.removeResource(resource5, 1))
						{
							unitI.SetBoots(resource5);
						}
						inventorySlot = 0;
					}
				}
				if (flag5)
				{
					DrawTextLeftWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(m * 24), 194f, 24f), resource5.name);
					DrawTextRightWhite(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(m * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource5]);
				}
				else
				{
					DrawTextLeftBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(m * 24), 194f, 24f), resource5.name);
					DrawTextRightBlack(new Rect(location.xMin + 6f, location.yMin + 25f + 30f + (float)(m * 24), 248f, 24f), string.Empty + unitI.faction.storage[resource5]);
				}
			}
		}
		if (Input.GetMouseButtonDown(0) && !location.Contains(Event.current.mousePosition) && !rect.Contains(Event.current.mousePosition))
		{
			inventorySlot = 0;
		}
		else if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		else if (rect.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
	}

	public void ShowAdventurerInventory()
	{
		int storageIndex = adventureStorage.GetComponent<BuildStructure>().storageIndex;
		APlayableEntity firstPersonUnit = controllerObj.GetComponent<ControlPlayer>().firstPersonUnit;
		Rect rect = new Rect(Screen.width / 2 - 234, 140f, 468f, 240f);
		if (firstPersonUnit == null)
		{
			adventureStorage = null;
			inventorySlot = 0;
			return;
		}
		DrawWindow(rect, firstPersonUnit.unitName + " (Adventurer) Equipment", hideBG: false);
		if (storageIndex == 7 || storageIndex == 99)
		{
			if (GUI.Button(new Rect(rect.xMin + 172f, rect.yMin + 48f, 264f, 28f), string.Empty, buttonStyle))
			{
				inventorySlot = 1;
			}
			if (GUI.Button(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f, 264f, 28f), string.Empty, buttonStyle))
			{
				inventorySlot = 2;
			}
		}
		else
		{
			GUI.Box(new Rect(rect.xMin + 172f, rect.yMin + 48f, 264f, 24f), string.Empty, boxStyle);
			GUI.Box(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f, 264f, 24f), string.Empty, boxStyle);
		}
		if (storageIndex == 8 || storageIndex == 99)
		{
			if (GUI.Button(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f, 264f, 28f), string.Empty, buttonStyle))
			{
				inventorySlot = 3;
			}
			if (GUI.Button(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f + 32f, 264f, 28f), string.Empty, buttonStyle))
			{
				inventorySlot = 4;
			}
			if (GUI.Button(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f + 32f + 32f, 264f, 28f), string.Empty, buttonStyle))
			{
				inventorySlot = 5;
			}
		}
		else
		{
			GUI.Box(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f, 264f, 28f), string.Empty, boxStyle);
			GUI.Box(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f + 32f, 264f, 28f), string.Empty, boxStyle);
			GUI.Box(new Rect(rect.xMin + 172f, rect.yMin + 48f + 32f + 32f + 32f + 32f, 264f, 28f), string.Empty, boxStyle);
		}
		DrawTextLeftBlack(new Rect(rect.xMin + 50f, rect.yMin + 54f, 300f, 24f), "Main Hand");
		DrawTextLeftBlack(new Rect(rect.xMin + 50f, rect.yMin + 54f + 32f, 300f, 24f), "Off Hand");
		DrawTextLeftBlack(new Rect(rect.xMin + 50f, rect.yMin + 54f + 32f + 32f, 300f, 24f), "Helmet");
		DrawTextLeftBlack(new Rect(rect.xMin + 50f, rect.yMin + 54f + 32f + 32f + 32f, 300f, 24f), "Chestpiece");
		DrawTextLeftBlack(new Rect(rect.xMin + 50f, rect.yMin + 54f + 32f + 32f + 32f + 32f, 300f, 24f), "Boots");
		if (firstPersonUnit.weaponR != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 174f, rect.yMin + 46f, 32f, 32f), firstPersonUnit.weaponR.icon);
			DrawTextLeftBlack(new Rect(rect.xMin + 216f, rect.yMin + 54f, 240f, 24f), firstPersonUnit.weaponR.name);
		}
		if (firstPersonUnit.weaponL != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 174f, rect.yMin + 46f + 32f, 32f, 32f), firstPersonUnit.weaponL.icon);
			DrawTextLeftBlack(new Rect(rect.xMin + 216f, rect.yMin + 54f + 32f, 240f, 24f), firstPersonUnit.weaponL.name);
		}
		if (firstPersonUnit.armorHelm != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 174f, rect.yMin + 46f + 32f + 32f, 32f, 32f), firstPersonUnit.armorHelm.icon);
			DrawTextLeftBlack(new Rect(rect.xMin + 216f, rect.yMin + 54f + 32f + 32f, 240f, 24f), firstPersonUnit.armorHelm.name);
		}
		if (firstPersonUnit.armorChest != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 174f, rect.yMin + 46f + 32f + 32f + 32f, 32f, 32f), firstPersonUnit.armorChest.icon);
			DrawTextLeftBlack(new Rect(rect.xMin + 216f, rect.yMin + 54f + 32f + 32f + 32f, 240f, 24f), firstPersonUnit.armorChest.name);
		}
		if (firstPersonUnit.armorBoots != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 174f, rect.yMin + 46f + 32f + 32f + 32f + 32f, 32f, 32f), firstPersonUnit.armorBoots.icon);
			DrawTextLeftBlack(new Rect(rect.xMin + 216f, rect.yMin + 54f + 32f + 32f + 32f + 32f, 240f, 24f), firstPersonUnit.armorBoots.name);
		}
		if (inventorySlot > 0)
		{
			InventorySlotPrefs(rect, firstPersonUnit);
		}
	}

	public void AddTextLine(string msg, Exception ex)
	{
		AddTextLine(msg);
		AddTextLine(ex.GetType().Name + ": " + ex.Message);
		string[] array = ex.StackTrace.Split('\n');
		foreach (string newLine in array)
		{
			AddTextLine(newLine);
		}
	}

	public void AddTextLine(string newLine)
	{
		AddTextLine(newLine, null, notification: false);
	}

	public void AddTextLine(string newLine, Transform linkObject, bool notification)
	{
		NotificationWindow component = GetComponent<NotificationWindow>();
		if (!notification)
		{
			if (component.textLines.Count > 0 && newLine == component.textLines[component.textLines.Count - 1])
			{
				return;
			}
			if (component.textLines.Count >= 50)
			{
				component.textLines.RemoveAt(0);
				component.textAlpha.RemoveAt(0);
				component.textLinkObjects.RemoveAt(0);
			}
			component.textLines.Add(newLine);
			component.textAlpha.Add(1f);
			component.textLinkObjects.Add(linkObject);
		}
		else if (notification)
		{
			if (component.notificationLines.Count > 0)
			{
				for (int i = 0; i < component.notificationLines.Count; i++)
				{
					if (newLine == component.notificationLines[i])
					{
						return;
					}
				}
			}
			component.notificationLines.Add(newLine);
			component.notificationObjects.Add(linkObject);
		}
		component.chatScrollPosition.y = (component.textLines.Count + component.notificationLines.Count - 10) * component.lineHeight;
	}

	public void TradeWindow()
	{
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().DeSelect();
		AManager<TimeManager>.getInstance().pause();
		Rect location = new Rect(Screen.width / 2 - 280, 172f, 560f, 162f);
		DrawWindow(location, "A transaction has been negotiated:", hideBG: false);
		if (merchantTrade.playerSell)
		{
			GUI.Box(new Rect(location.x + 48f, location.y + 80f, 450f, 36f), string.Empty, boxStyle);
			GUI.DrawTexture(new Rect(location.xMin - 10f, location.yMin - 65f, 128f, 256f), merchantTexure);
			GUI.DrawTexture(new Rect(location.xMax - 118f, location.yMin - 65f, 128f, 256f), traderTexture);
			DrawTextCenteredBlack(new Rect(location.xMin + 110f, location.yMin + 32f, location.width - 220f, 48f), "The merchant is willing to buy " + merchantTrade.amount + " " + merchantTrade.resource.name + " for " + merchantTrade.value + " coin.");
			TooltipLabel(new Rect(location.x + 174f, location.yMin + 86f, 80f, 24f), new GUIContent(string.Empty, "trade tooltip/55"));
			GUI.DrawTexture(new Rect(location.xMin + 174f, location.yMin + 82f, 32f, 32f), Resource.FromID(55).icon);
			DrawTextLeftWhite(new Rect(location.xMin + 174f + 48f, location.yMin + 88f, 72f, 24f), "x " + Utility.FormatNumberPostfix(merchantTrade.value));
			TooltipLabel(new Rect(location.xMax - 164f - 32f - 44f, location.yMin + 86f, 80f, 24f), new GUIContent(string.Empty, "trade tooltip/" + merchantTrade.resource.index));
			GUI.DrawTexture(new Rect(location.xMax - 164f - 32f, location.yMin + 82f, 32f, 32f), merchantTrade.resource.icon);
			DrawTextRightWhite(new Rect(location.xMax - 164f - 32f - 40f - 44f, location.yMin + 88f, 72f, 24f), Utility.FormatNumberPostfix(merchantTrade.amount) + " x");
			if (DrawButton(new Rect(location.xMin + 124f, location.yMax - 38f, 154f, 28f), "Accept"))
			{
				storage.addResource(Resource.FromID(55), merchantTrade.value);
				storage.removeResource(merchantTrade.resource, merchantTrade.amount);
				AManager<TimeManager>.getInstance().play();
				merchantTrade = null;
			}
			if (DrawButton(new Rect(location.xMax - 124f - 144f, location.yMax - 38f, 154f, 28f), "Decline"))
			{
				merchantTrade = null;
				AManager<TimeManager>.getInstance().play();
			}
		}
		else
		{
			GUI.Box(new Rect(location.x + 48f, location.y + 80f, 450f, 36f), string.Empty, boxStyle);
			GUI.DrawTexture(new Rect(location.xMin - 10f, location.yMin - 65f, 128f, 256f), merchantTexure);
			GUI.DrawTexture(new Rect(location.xMax - 118f, location.yMin - 65f, 128f, 256f), traderTexture);
			DrawTextCenteredBlack(new Rect(location.xMin + 110f, location.yMin + 32f, location.width - 220f, 48f), "The merchant is willing to sell " + merchantTrade.amount + " " + merchantTrade.resource.name + " for " + merchantTrade.value + " coin.");
			TooltipLabel(new Rect(location.x + 174f, location.yMin + 86f, 80f, 24f), new GUIContent(string.Empty, "trade tooltip/" + merchantTrade.resource.index));
			GUI.DrawTexture(new Rect(location.xMin + 174f, location.yMin + 82f, 32f, 32f), merchantTrade.resource.icon);
			DrawTextLeftWhite(new Rect(location.xMin + 174f + 48f, location.yMin + 88f, 72f, 24f), "x " + Utility.FormatNumberPostfix(merchantTrade.amount));
			TooltipLabel(new Rect(location.xMax - 164f - 32f - 44f, location.yMin + 86f, 80f, 24f), new GUIContent(string.Empty, "trade tooltip/55"));
			GUI.DrawTexture(new Rect(location.xMax - 164f - 32f, location.yMin + 82f, 32f, 32f), Resource.FromID(55).icon);
			DrawTextRightWhite(new Rect(location.xMax - 164f - 32f - 40f - 44f, location.yMin + 88f, 72f, 24f), Utility.FormatNumberPostfix(merchantTrade.value) + " x");
			if (DrawButton(new Rect(location.xMin + 124f, location.yMax - 38f, 154f, 28f), "Accept"))
			{
				storage.addResource(merchantTrade.resource, merchantTrade.amount);
				storage.removeResource(Resource.FromID(55), merchantTrade.value);
				AManager<TimeManager>.getInstance().play();
				merchantTrade = null;
			}
			if (DrawButton(new Rect(location.xMax - 124f - 144f, location.yMax - 38f, 154f, 28f), "Decline"))
			{
				merchantTrade = null;
				AManager<TimeManager>.getInstance().play();
			}
		}
	}

	public void UpdateTime(int newDay, string newtime)
	{
		day = newDay;
		timeOfDay = newtime;
	}

	public void GameOverMenu()
	{
		Rect location = new Rect(Screen.width / 2 - 150, 14f, 300f, 102f);
		DrawWindow(location, "Game Over", hideBG: false);
		DrawTextCenteredBlack(new Rect(location.xMin, location.yMin + 34f, location.width, 48f), "All settlers have perished.");
		if (DrawButton(new Rect(location.xMin + 20f, location.yMax + -36f, location.width - 40f, 28f), "Exit Game"))
		{
			AManager<WorldManager>.getInstance().SaveGame();
			Application.Quit();
		}
	}

	public void Migrant(APlayableEntity migrantUnit)
	{
		controllerObj.GetComponent<ControlPlayer>().DeSelect();
		EventMigrantControl eventMigrantControl = new EventMigrantControl(migrantUnit);
		EventManager.getInstance().InvokePre(eventMigrantControl);
		EventManager.getInstance().InvokePost(eventMigrantControl);
		if (eventMigrantControl.result == Result.Deny)
		{
			return;
		}
		if (eventMigrantControl.acceptMigrant == Result.Allow)
		{
			AddTextLine(migrantUnit.unitName + " is accepted into " + AManager<WorldManager>.getInstance().settlementName + ".", migrantUnit.transform, notification: true);
			migrantUnit.interruptTask();
			migrantUnit.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
			AManager<UnitManager>.getInstance().visitors.Remove(migrant.transform);
			migrant = null;
		}
		if (eventMigrantControl.acceptMigrant == Result.Deny)
		{
			AddTextLine(migrantUnit.unitName + " was denied migration to " + AManager<WorldManager>.getInstance().settlementName + ".", null, notification: false);
			migrantUnit.preferences["migrant.leaving"] = true;
			migrantUnit.interruptTaskIgnoreAlive(new TaskExitMapViaRoads(migrantUnit));
			migrant = null;
		}
		AManager<TimeManager>.getInstance().pause();
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		showStructures = false;
		structuresMenu = 0;
		showDesign = false;
		showMilitary = false;
		showCrafting = false;
		showBuild = false;
		buildTypeChosen = false;
		showFarm = false;
		farmTypeChosen = false;
		showMine = false;
		unit = null;
		craftingMenu = 0;
		Rect location = new Rect(Screen.width / 2 - 340, 100f, 670f, 380f);
		if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		DrawWindow(location, "A new migrant wishes to join your settlement!", hideBG: false);
		GUI.Box(new Rect(location.x + 12f, location.y + 36f, 372f, 56f), string.Empty, boxStyle);
		DrawTextLeftWhite(new Rect(location.x + 28f, location.y + 40f, 300f, 28f), migrantUnit.unitName);
		DrawTextLeftWhite(new Rect(location.x + 48f, location.y + 66f, 300f, 28f), "Lv. " + migrantUnit.getProfession().getLevel() + " " + migrantUnit.getProfession().getProfessionName());
		GUI.Box(new Rect(location.xMin + 24f, location.yMin + 102f, 360f, 24f), string.Empty, boxStyle);
		DrawTextLeftWhite(new Rect(location.xMin + 28f, location.yMin + 102f, 360f, 24f), "Professions:");
		int num = 0;
		AProfession[] professions = migrantUnit.getProfessions();
		foreach (AProfession aProfession in professions)
		{
			int num2 = num % 2 * 190;
			int num3 = num / 2 * 24;
			DrawTextLeftBlack(new Rect(location.xMin + (float)num2 + 30f, location.yMin + (float)num3 + 128f, 160f, 24f), aProfession.getProfessionName());
			DrawTextLeftBlack(new Rect(location.xMin + (float)num2 + 180f, location.yMin + (float)num3 + 128f, 32f, 24f), aProfession.getLevel().ToString());
			num++;
		}
		GUI.Box(new Rect(location.xMin + 392f, location.yMin + 46f, 250f, 24f), string.Empty, boxStyle);
		DrawTextLeftWhite(new Rect(location.xMin + 396f, location.yMin + 46f, 334f, 24f), "Inventory:");
		GUI.Box(new Rect(location.xMin + 392f, location.yMin + 236f, 250f, 24f), string.Empty, boxStyle);
		DrawTextLeftWhite(new Rect(location.xMin + 396f, location.yMin + 236f, 334f, 24f), "Traits:");
		int num4 = 0;
		if (migrant.preferences["trait.hardworker"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f, location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Hard Worker");
			num4++;
		}
		if (migrant.preferences["trait.lazy"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Lazy");
			num4++;
		}
		if (migrant.preferences["trait.badvision"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Bad Vision");
			num4++;
		}
		if (migrant.preferences["trait.goodvision"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Good Vision");
			num4++;
		}
		if (migrant.preferences["trait.charismatic"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Charismatic");
			num4++;
		}
		if (migrant.preferences["trait.courageous"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Courageous");
			num4++;
		}
		if (migrant.preferences["trait.disloyal"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Disloyal");
			num4++;
		}
		if (migrant.preferences["trait.overeater"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Overeater");
			num4++;
		}
		if (migrant.preferences["trait.clumsy"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Clumsy");
			num4++;
		}
		if (migrant.preferences["trait.quicklearner"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Quick Learner");
			num4++;
		}
		if (migrant.preferences["trait.cowardly"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Cowardly");
			num4++;
		}
		if (migrant.preferences["trait.strongback"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Strong Back");
			num4++;
		}
		if (migrant.preferences["trait.weakback"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Weak Back");
			num4++;
		}
		if (migrant.preferences["trait.athletic"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Athletic");
			num4++;
		}
		if (migrant.preferences["trait.sluggish"])
		{
			DrawTextLeftBlack(new Rect(location.xMin + 404f + (float)(num4 % 2 * 126), location.yMin + 268f + (float)(num4 / 2 * 24), 308f, 24f), "Sluggish");
			num4++;
		}
		int num5 = 0;
		foreach (KeyValuePair<Resource, int> item in migrantUnit.inventory)
		{
			if (item.Key != null)
			{
				DrawTextLeftBlack(new Rect(location.xMin + 404f, location.yMin + 76f + (float)(num5 * 24), 240f, 36f), item.Key.name + " x " + item.Value);
				num5++;
			}
		}
		if (DrawButton(new Rect(location.xMin + 100f, location.yMin + 340f, 200f, 28f), "Accept Migrant"))
		{
			migrantUnit.inventoryMaxWeight = 12f;
			EventMigrantAccept e = new EventMigrantAccept(migrantUnit);
			EventManager.getInstance().InvokePre(e);
			EventManager.getInstance().InvokePost(e);
			AddTextLine(migrantUnit.unitName + " is accepted into " + AManager<WorldManager>.getInstance().settlementName + ".", migrantUnit.transform, notification: true);
			migrantUnit.interruptTask();
			migrantUnit.faction = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
			AManager<UnitManager>.getInstance().visitors.Remove(migrant.transform);
			migrant = null;
			AManager<TimeManager>.getInstance().play();
		}
		if (DrawButton(new Rect(location.xMax - 100f - 200f, location.yMin + 340f, 200f, 28f), "Deny Migrant"))
		{
			EventMigrantDeny e2 = new EventMigrantDeny(migrantUnit);
			EventManager.getInstance().InvokePre(e2);
			EventManager.getInstance().InvokePost(e2);
			AddTextLine(migrantUnit.unitName + " was denied migration to " + AManager<WorldManager>.getInstance().settlementName + ".", null, notification: false);
			migrantUnit.preferences["migrant.leaving"] = true;
			migrantUnit.interruptTaskIgnoreAlive(new TaskExitMapViaRoads(migrantUnit));
			migrant = null;
			AManager<TimeManager>.getInstance().play();
		}
	}

	public void EscapeMenu()
	{
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().DeSelect();
		GetComponent<MainMenus>().CloseAll();
		Rect location = default(Rect);
		if (escapeMenu == 0)
		{
			location = new Rect(Screen.width / 2 - 120, 120f, 210f, 400f);
			DrawWindow(location, "Menu", hideBG: false);
			if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 48f, 170f, 28f), "Resume Game"))
			{
				escapeMenu = -1;
				if (!escapePaused)
				{
					AManager<TimeManager>.getInstance().play();
				}
			}
			if (GUI.Button(new Rect(location.xMax - 24f, location.yMin + 4f, 20f, 18f), string.Empty, closeWindowButtonStyle))
			{
				escapeMenu = -1;
				if (!escapePaused)
				{
					AManager<TimeManager>.getInstance().play();
				}
			}
			if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 102f, 170f, 28f), "Options"))
			{
				escapeMenu = 1;
			}
			if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 142f, 170f, 28f), "Controls"))
			{
				escapeMenu = 2;
			}
			DrawButton(new Rect(location.xMin + 20f, location.yMin + 182f, 170f, 28f), "Statistics");
			NetManager netMenu = NetManager.Active;
			if (netMenu != null && netMenu.NetActive)
			{
				if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 222f, 170f, 28f), "Save Network Game"))
				{
					if (netMenu.IsHost)
					{
						AManager<WorldManager>.getInstance().SaveGame();
					}
					else
					{
						netMenu.CommandSave();
					}
				}
				if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 262f, 170f, 28f), "Disconnect"))
				{
					netMenu.HostDisconnect();
					DiplomacyManager.Reset();
					DiplomacyManager.Names[0] = "Host";
					DiplomacyManager.Names[1] = "Player";
					GetComponent<MainMenus>().diplomacyOpen = false;
					escapeMenu = -1;
					inGame = false;
					inStartMenu = true;
					startMenu = "Main";
					controllerObj.GetComponent<ControlPlayer>().DeSelect();
				}
			}
			if (DrawButton(new Rect(location.xMin + 20f, location.yMin + 338f, 170f, 28f), "Exit Game"))
			{
				escapeMenu = 6;
			}
		}
		else if (escapeMenu == 1)
		{
			DrawOptions(100);
		}
		else if (escapeMenu == 2)
		{
			DrawControls(100);
		}
		else if (escapeMenu == 6)
		{
			location = new Rect(Screen.width / 2 - 180, Screen.height / 2 - 200, 360f, 120f);
			DrawWindow(location, "Quit Game?", hideBG: false);
			DrawTextCenteredBlack(new Rect(location.xMin, location.yMin + 40f, location.width, 24f), "Exit Game, are you sure?");
			if (DrawButton(new Rect(location.xMin + 58f, location.yMin + 80f, 100f, 28f), "Yes"))
			{
				Application.Quit();
			}
			if (DrawButton(new Rect(location.xMin + 192f, location.yMin + 80f, 100f, 28f), "No"))
			{
				escapeMenu = 0;
			}
		}
		else if (escapeMenu == 8)
		{
			location = new Rect(Screen.width / 2 - 400, 80f, 800f, 400f);
			DrawWindow(location, "Save Error", hideBG: false);
			GUI.Label(new Rect(location.xMin, location.yMin + 40f, location.width, 48f), "Unable to save game files, the following exception has been thrown.", centeredTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin + 100f, location.width, 120f), saveError, centeredTextStyle);
			GUI.Label(new Rect(location.xMin, location.yMin + 240f, location.width, 120f), "Please report the error at www.timberandstonegame.com/forum/viewforum.php?f=5, include the above error and any other relevant data. Your game will be rolled back to the last successful save, but must be reloaded to prevent further save corruption. Thank you.", centeredTextStyle);
			if (GUI.Button(new Rect(location.xMin + location.width / 2f - 100f, location.yMin + 360f, 200f, 24f), "Exit Game", buttonStyle))
			{
				Application.Quit();
			}
		}
		if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
	}

	// client: starting wagon placement overlay after the first snapshot
	public void DrawNetWagonOverlay()
	{
		NetManager net = NetManager.Active;
		if (net == null || !net.IsClient || net.GuestPlaced || !inGame)
		{
			netWagonPlacing = false;
			if (mapSelectorObj != null)
			{
				UnityEngine.Object.Destroy(mapSelectorObj.gameObject);
			}
			return;
		}
		if (mapSelectorObj == null)
		{
			mapSelectorObj = (Transform)UnityEngine.Object.Instantiate(mapSelector, Vector3.zero, Quaternion.identity);
			mapSelectorObj.GetComponent<StartSelector>().selecting = true;
		}
		Rect location = new Rect(Screen.width / 2 - 270, 32f, 540f, 150f);
		DrawWindow(location, "Place Your Wagon", hideBG: false);
		DrawTextCenteredBlack(new Rect(location.xMin + 8f, location.yMin + 30f, location.width - 16f, 90f), "Left click to place your starting wagon. It has to be at least 20 blocks away from the other settlement's wagon. Press ESC for the menu.");
		if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		StartSelector startSelector = mapSelectorObj.GetComponent<StartSelector>();
		if (Input.GetMouseButtonDown(0) && !mouseInGUI && startSelector.goodPosition)
		{
			Input.ResetInputAxes();
			BuildStructure wagon = startSelector.wagon.GetComponent<BuildStructure>();
			wagon.choosing = false;
			wagon.RenderTextured();
			wagon.isBuilt = true;
			wagon.AddBlocks(98);
			wagon.faction = controllerObj.GetComponent<ControlPlayer>();
			net.CommandWagon(startSelector.wagon.position, startSelector.pickedChunk, startSelector.pickedBlock);
		}
	}

	public void DiploAction(NetCommand cmd)
	{
		NetManager net = NetManager.Active;
		if (net.IsHost)
		{
			DiplomacyManager.ApplyCommand(cmd, net.LocalSlot);
			net.SendEvent(net.DiploEventJson());
		}
		else
		{
			net.CommandDiplo(cmd.a, cmd.to, cmd.give, cmd.want);
		}
	}

	private int CountAliveUnits(IFaction faction)
	{
		int num = 0;
		if (faction != null)
		{
			foreach (ALivingEntity unit in faction.units)
			{
				if (unit.isAlive())
				{
					num++;
				}
			}
		}
		return num;
	}

	private int CoinCount(IFaction faction)
	{
		if (faction == null || faction.storage == null)
		{
			return 0;
		}
		return faction.storage.getResource(Resource.FromID(55));
	}

	public void DrawDiplomacyMenu(int x, int oSize)
	{
		NetManager net = NetManager.Active;
		if (net == null || !net.NetActive)
		{
			return;
		}
		int localSlot = net.LocalSlot;
		int otherSlot = 1 - localSlot;
		Rect location = new Rect((float)x - 40f, 44f, 640f, 430f);
		DrawWindow(location, "Diplomacy", hideBG: false);
		if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		IFaction localFaction = net.SlotFaction(localSlot);
		IFaction otherFaction = net.SlotFaction(otherSlot);
		DiplomacyManager.Rel relation = DiplomacyManager.GetRel(localSlot, otherSlot);
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 40f, 240f, 24f), DiplomacyManager.Names[localSlot] + " (you)");
		DrawTextRightBlack(new Rect(location.xMin + 16f, location.yMin + 40f, location.width - 32f, 24f), "Population: " + CountAliveUnits(localFaction) + "    Coins: " + CoinCount(localFaction));
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 68f, 240f, 24f), DiplomacyManager.Names[otherSlot]);
		DrawTextRightBlack(new Rect(location.xMin + 16f, location.yMin + 68f, location.width - 32f, 24f), "Population: " + CountAliveUnits(otherFaction) + "    Coins: " + CoinCount(otherFaction));
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 96f, location.width - 32f, 24f), "Relations: " + relation);
		if (diploTradeOpen)
		{
			DrawTradeBuilder(net, localSlot, otherSlot, location);
		}
		else
		{
			float buttonY = location.yMin + 126f;
			if (relation != DiplomacyManager.Rel.Enemy)
			{
				if (DrawButton(new Rect(location.xMin + 16f, buttonY, 190f, 28f), (relation == DiplomacyManager.Rel.Ally) ? "Relations: Ally" : "Propose Alliance"))
				{
					if (relation != DiplomacyManager.Rel.Ally)
					{
						DiploAction(new NetCommand { t = "diplo", a = "ally", to = otherSlot });
					}
				}
			}
			else if (DrawButton(new Rect(location.xMin + 16f, buttonY, 190f, 28f), "Propose Ceasefire"))
			{
				DiploAction(new NetCommand { t = "diplo", a = "ceasefire", to = otherSlot });
			}
			if (DrawButton(new Rect(location.xMin + 218f, buttonY, 190f, 28f), "Propose Trade"))
			{
				diploTradeOpen = true;
				diploGiveRes.Clear();
				diploGiveQty.Clear();
				diploWantRes.Clear();
				diploWantQty.Clear();
			}
			if (relation != DiplomacyManager.Rel.Enemy && DrawButton(new Rect(location.xMin + 420f, buttonY, 190f, 28f), "Declare War"))
			{
				DiploAction(new NetCommand { t = "diplo", a = "war", to = otherSlot });
			}
			float proposalY = location.yMin + 168f;
			foreach (DiplomacyManager.Proposal proposal in DiplomacyManager.proposals)
			{
				if (proposal.to != localSlot)
				{
					continue;
				}
				string text = DiplomacyManager.Names[proposal.from] + " proposes";
				if (proposal.kind == "ally")
				{
					text = text + " an alliance.";
				}
				else if (proposal.kind == "ceasefire")
				{
					text = text + " a ceasefire.";
				}
				else
				{
					text = text + " a trade.";
				}
				DrawTextLeftBlack(new Rect(location.xMin + 16f, proposalY, 420f, 24f), text);
				if (DrawButton(new Rect(location.xMin + 452f, proposalY, 80f, 24f), "Accept"))
				{
					DiploAction(new NetCommand { t = "diplo", a = "accept", to = proposal.from });
				}
				if (DrawButton(new Rect(location.xMin + 540f, proposalY, 80f, 24f), "Decline"))
				{
					DiploAction(new NetCommand { t = "diplo", a = "decline", to = proposal.from });
				}
				proposalY += 32f;
			}
		}
	}

	private void DrawTradeBuilder(NetManager net, int localSlot, int otherSlot, Rect location)
	{
		IFaction localFaction = net.SlotFaction(localSlot);
		IFaction otherFaction = net.SlotFaction(otherSlot);
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 128f, 280f, 24f), "Your offer (click to add):");
		diploScroll1 = GUI.BeginScrollView(new Rect(location.xMin + 16f, location.yMin + 154f, 280f, 180f), diploScroll1, new Rect(0f, 0f, 264f, TradeResourceCount(localFaction) * 26f + 1f));
		int row = 0;
		foreach (Resource resource in AManager<ResourceManager>.getInstance().resources)
		{
			if (resource == null || localFaction == null || localFaction.storage.getResource(resource) <= 0)
			{
				continue;
			}
			if (GUI.Button(new Rect(0f, row * 26f, 256f, 24f), resource.name))
			{
				int qty;
				int.TryParse(diploQty, out qty);
				if (qty <= 0)
				{
					qty = 1;
				}
				qty = Mathf.Min(qty, localFaction.storage.getResource(resource));
				diploGiveRes.Add(resource.index);
				diploGiveQty.Add(qty);
			}
			row++;
		}
		GUI.EndScrollView();
		DrawTextLeftBlack(new Rect(location.xMin + 320f, location.yMin + 128f, 280f, 24f), "Their offer (click to add):");
		diploScroll2 = GUI.BeginScrollView(new Rect(location.xMin + 320f, location.yMin + 154f, 280f, 180f), diploScroll2, new Rect(0f, 0f, 264f, TradeResourceCount(otherFaction) * 26f + 1f));
		row = 0;
		foreach (Resource resource2 in AManager<ResourceManager>.getInstance().resources)
		{
			if (resource2 == null || otherFaction == null || otherFaction.storage.getResource(resource2) <= 0)
			{
				continue;
			}
			if (GUI.Button(new Rect(0f, row * 26f, 256f, 24f), resource2.name))
			{
				int qty2;
				int.TryParse(diploQty, out qty2);
				if (qty2 <= 0)
				{
					qty2 = 1;
				}
				qty2 = Mathf.Min(qty2, otherFaction.storage.getResource(resource2));
				diploWantRes.Add(resource2.index);
				diploWantQty.Add(qty2);
			}
			row++;
		}
		GUI.EndScrollView();
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 344f, 80f, 24f), "Amount:");
		diploQty = DrawTextFieldCenteredWhite("diploQty", new Rect(location.xMin + 96f, location.yMin + 344f, 80f, 24f), diploQty, 22);
		string offer = string.Empty;
		for (int i = 0; i < diploGiveRes.Count; i++)
		{
			offer = offer + ResourceManager.getInstance().resources[diploGiveRes[i]].name + " x" + diploGiveQty[i] + "  ";
		}
		string request = string.Empty;
		for (int j = 0; j < diploWantRes.Count; j++)
		{
			request = request + ResourceManager.getInstance().resources[diploWantRes[j]].name + " x" + diploWantQty[j] + "  ";
		}
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 376f, 608f, 24f), "You give: " + offer);
		DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 398f, 608f, 24f), "You want: " + request);
		if (DrawButton(new Rect(location.xMin + 420f, location.yMin + 344f, 100f, 28f), "Propose"))
		{
			int[][] give = new int[diploGiveRes.Count][];
			int[][] want = new int[diploWantRes.Count][];
			for (int k = 0; k < diploGiveRes.Count; k++)
			{
				give[k] = new int[2] { diploGiveRes[k], diploGiveQty[k] };
			}
			for (int l = 0; l < diploWantRes.Count; l++)
			{
				want[l] = new int[2] { diploWantRes[l], diploWantQty[l] };
			}
			DiploAction(new NetCommand { t = "diplo", a = "trade", to = otherSlot, give = give, want = want });
			diploTradeOpen = false;
		}
		if (DrawButton(new Rect(location.xMin + 532f, location.yMin + 344f, 92f, 28f), "Cancel"))
		{
			diploTradeOpen = false;
		}
	}

	private int TradeResourceCount(IFaction faction)
	{
		int num = 0;
		if (faction != null && faction.storage != null)
		{
			foreach (Resource resource in AManager<ResourceManager>.getInstance().resources)
			{
				if (resource != null && faction.storage.getResource(resource) > 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetTextLength(string text)
	{
		return (int)textStyle.CalcSize(new GUIContent(text)).x;
	}

	public void DrawControls(int startHeight)
	{
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		if (keyboardMapIndex == -1)
		{
			rect = new Rect(Screen.width / 2 - 250, startHeight, 500f, 500f);
			DrawWindow(rect, "Menu - Controls", hideBG: false);
			GUI.Box(new Rect(rect.xMin + 8f, rect.yMin + 32f, 484f, 24f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(rect.xMin + 58f, rect.yMin + 32f, 80f, 24f), "Action");
			DrawTextLeftWhite(new Rect(rect.xMin + 273f, rect.yMin + 32f, 80f, 24f), "Key");
			DrawTextLeftWhite(new Rect(rect.xMin + 384f, rect.yMin + 32f, 80f, 24f), "Modifier");
			controlsScrollPosition = GUI.BeginScrollView(new Rect(rect.xMin + 8f, rect.yMin + 60f, 488f, 254f), viewRect: new Rect(0f, 0f, 200f, 782f), scrollPosition: controlsScrollPosition);
			for (int i = 0; i < 24; i++)
			{
				DrawTextLeftBlack(new Rect(0f, 4 + i * 32, 220f, 24f), AManager<Options>.getInstance().actions[i]);
				if (DrawButton(new Rect(218f, i * 32, 124f, 28f), Enum.GetName(typeof(KeyCode), AManager<Options>.getInstance().keys[i])))
				{
					keyboardMapIndex = i;
					keyboardMod = false;
					keyboardKey = Enum.GetName(typeof(KeyCode), AManager<Options>.getInstance().keys[i]);
				}
				if (DrawButton(new Rect(342f, i * 32, 124f, 28f), Enum.GetName(typeof(KeyCode), AManager<Options>.getInstance().modifiers[i])))
				{
					keyboardMapIndex = i;
					keyboardMod = true;
					keyboardKey = Enum.GetName(typeof(KeyCode), AManager<Options>.getInstance().modifiers[i]);
				}
			}
			GUI.EndScrollView();
			GUI.Box(new Rect(rect.xMin + 8f, rect.yMin + 320f, 484f, 24f), string.Empty, boxStyle);
			DrawTextLeftWhite(new Rect(rect.xMin + 58f, rect.yMin + 324f, 80f, 24f), "Action");
			DrawTextLeftWhite(new Rect(rect.xMin + 324f, rect.yMin + 324f, 80f, 24f), "Speed");
			DrawTextLeftBlack(new Rect(rect.xMin + 8f, rect.yMin + 352f, 200f, 24f), "Camera Movement");
			AManager<Options>.getInstance().scrollSpeed = GUI.HorizontalSlider(new Rect(rect.xMin + 228f, rect.yMin + 356f, 248f, 24f), AManager<Options>.getInstance().scrollSpeed, 0.1f, 3f);
			DrawTextLeftBlack(new Rect(rect.xMin + 8f, rect.yMin + 380f, 200f, 24f), "Camera Zooming");
			AManager<Options>.getInstance().zoomSpeed = GUI.HorizontalSlider(new Rect(rect.xMin + 228f, rect.yMin + 384f, 248f, 24f), AManager<Options>.getInstance().zoomSpeed, 1f, 150f);
			DrawTextLeftBlack(new Rect(rect.xMin + 8f, rect.yMin + 408f, 200f, 24f), "Camera Rotation");
			AManager<Options>.getInstance().rotateSpeed = GUI.HorizontalSlider(new Rect(rect.xMin + 228f, rect.yMin + 412f, 248f, 24f), AManager<Options>.getInstance().rotateSpeed, 0.1f, 6f);
			if (DrawButton(new Rect(rect.xMin + 40f, rect.yMax - 38f, 200f, 28f), "Save Changes"))
			{
				AManager<Options>.getInstance().SaveConfig();
				if (inGame)
				{
					escapeMenu = 0;
				}
				else
				{
					startMenu = "Main";
				}
			}
			if (DrawButton(new Rect(rect.xMin + 260f, rect.yMax - 38f, 200f, 28f), "Discard Changes"))
			{
				AManager<Options>.getInstance().LoadConfig();
				if (inGame)
				{
					escapeMenu = 0;
				}
				else
				{
					startMenu = "Main";
				}
			}
		}
		else if (keyboardMod)
		{
			rect = new Rect(Screen.width / 2 - 200, startHeight, 400f, 250f);
			DrawWindow(rect, "Map Modifier", hideBG: false);
			DrawTextCenteredBlack(new Rect(rect.xMin + 8f, rect.yMin + 34f, rect.width - 16f, 24f), "Choose a modifier key to use for:");
			DrawTextCenteredBlack(new Rect(rect.xMin + 8f, rect.yMin + 60f, rect.width - 16f, 24f), string.Empty + AManager<Options>.getInstance().actions[keyboardMapIndex]);
			if (Event.current.keyCode != 0)
			{
				keyboardKey = Enum.GetName(typeof(KeyCode), Event.current.keyCode);
			}
			if (DrawButton(new Rect(rect.xMin + 32f, rect.yMin + 104f, 160f, 28f), "Left Alt"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.LeftAlt;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 48f + 160f, rect.yMin + 104f, 160f, 28f), "Right Alt"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.RightAlt;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 32f, rect.yMin + 104f + 32f, 160f, 28f), "Left Ctrl"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.LeftControl;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 48f + 160f, rect.yMin + 104f + 32f, 160f, 28f), "Right Ctrl"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.RightControl;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 32f, rect.yMin + 104f + 64f, 160f, 28f), "Left Shift"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.LeftShift;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 48f + 160f, rect.yMin + 104f + 64f, 160f, 28f), "Right Shift"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.RightShift;
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 48f + 80f, rect.yMin + 104f + 96f, 120f, 28f), "None"))
			{
				AManager<Options>.getInstance().modifiers[keyboardMapIndex] = KeyCode.None;
				keyboardMapIndex = -1;
			}
		}
		else
		{
			rect = new Rect(Screen.width / 2 - 230, startHeight, 460f, 140f);
			DrawWindow(rect, "Map Key", hideBG: false);
			DrawTextCenteredBlack(new Rect(rect.xMin + 8f, rect.yMin + 34f, rect.width - 16f, 24f), "Press a key to use for:   " + AManager<Options>.getInstance().actions[keyboardMapIndex]);
			DrawTextCenteredWhite(new Rect(rect.xMin + 8f, rect.yMin + 66f, rect.width - 16f, 32f), keyboardKey);
			if (Event.current.keyCode != 0)
			{
				keyboardKey = Enum.GetName(typeof(KeyCode), Event.current.keyCode);
			}
			if (DrawButton(new Rect(rect.xMin + 18f, rect.yMin + 104f, 120f, 28f), "Confirm") && (keyboardMapIndex != 0 || !(keyboardKey == "None")))
			{
				AManager<Options>.getInstance().keys[keyboardMapIndex] = (KeyCode)(int)Enum.Parse(typeof(KeyCode), keyboardKey);
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 170f, rect.yMin + 104f, 120f, 28f), "Cancel"))
			{
				keyboardMapIndex = -1;
			}
			if (DrawButton(new Rect(rect.xMin + 322f, rect.yMin + 104f, 120f, 28f), "None"))
			{
				keyboardKey = Enum.GetName(typeof(KeyCode), KeyCode.None);
			}
		}
	}

	public void DrawOptions(int startHeight)
	{
		Resolution[] resolutions = Screen.resolutions;
		int num = 0;
		for (int i = 0; i < resolutions.Length; i++)
		{
			if (resolutions[i].height > 700)
			{
				num++;
			}
			if (selectedRes == -1 && resolutions[i].height == Screen.height && resolutions[i].width == Screen.width)
			{
				selectedRes = i;
			}
		}
		Rect location = new Rect(Screen.width / 2 - 250, startHeight, 500f, 500f);
		DrawWindow(location, "Menu - Options", hideBG: false);
		if (location.Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		optionsScrollPosition = GUI.BeginScrollView(new Rect(location.xMin + 8f, location.yMin + 30f, 488f, 426f), viewRect: new Rect(0f, 0f, 200f, 644 + num * 32), scrollPosition: optionsScrollPosition);
		Rect location2 = new Rect(0f, 0f, 466f, 256f);
		DrawWindow(location2, "Gameplay", hideBG: false);
		bool toggle = AManager<Options>.getInstance().toggleOptions[4];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f, location2.width - 16f, 24f), "Allow the game to run in the background.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[4] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[0];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f, location2.width - 16f, 24f), "Pause the game when enemies are spotted.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[0] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[2];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f + 24f, location2.width - 16f, 24f), "Pause the game upon settler death.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[2] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[10];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f + 24f + 24f, location2.width - 16f, 24f), "Display battle damage.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[10] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[5];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f + 24f + 24f + 24f, location2.width - 16f, 24f), "Keep Lamps lit during daytime hours.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[5] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[12];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f + 24f + 24f + 24f + 24f, location2.width - 16f, 24f), "Display framerate.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[12] = toggle;
		toggle = AManager<Options>.getInstance().toggleOptions[11];
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f + 24f + 24f + 24f + 24f + 24f, location2.width - 16f, 24f), "Display current depth level.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[11] = toggle;
		// Not part of toggleOptions/config.sav: kept in PlayerPrefs so configs saved
		// by older builds (fixed line count) keep loading.
		bool checkUpdates = TnsUpdate.CheckOnStart;
		DrawCheckBox(new Rect(location2.xMin + 8f, location2.yMin + 34f + 24f * 7, location2.width - 16f, 24f), "Check for updates on startup.", ref checkUpdates);
		TnsUpdate.CheckOnStart = checkUpdates;
		Rect location3 = new Rect(0f, location2.height + 8f, 466f, 282 + num * 32 - 50);
		DrawWindow(location3, "Video", hideBG: false);
		DrawTextLeftBlack(new Rect(location3.xMin + 8f, location3.yMin + 34f, location3.width - 16f, 24f), "Draw Distance:");
		float minValue = AManager<Options>.getInstance().drawDistanceMin;
		float maxValue = AManager<Options>.getInstance().drawDistanceMax;
		MinMaxSlider.Draw(new Rect(location3.xMin + 160f, location3.yMin + 34f, location3.width - 16f - 160f, 24f), ref minValue, ref maxValue, 15f, 100f);
		AManager<Options>.getInstance().drawDistanceMin = minValue;
		AManager<Options>.getInstance().drawDistanceMax = maxValue;
		toggle = AManager<Options>.getInstance().toggleOptions[3];
		DrawCheckBox(new Rect(location3.xMin + 258f, location3.yMin + 34f + 32f, 250f, 24f), "Vertical-Sync.", ref toggle);
		AManager<Options>.getInstance().toggleOptions[3] = toggle;
		toggle = AManager<Options>.getInstance().fullScreen;
		DrawCheckBox(new Rect(location3.xMin + 16f, location3.yMin + 34f + 32f, 220f, 24f), "Full-Screen", ref toggle);
		AManager<Options>.getInstance().fullScreen = toggle;
		DrawTextLeftBlack(new Rect(location3.xMin + 8f, location3.yMin + 34f + 72f, location3.width - 16f, 24f), "Resolution: ");
		int num2 = 0;
		for (int j = 0; j < resolutions.Length; j++)
		{
			if (resolutions[j].height >= 700)
			{
				bool selected = selectedRes == j;
				if (DrawButton(new Rect(location3.xMin + 16f, location3.yMin + 34f + 72f + 32f + (float)(num2 * 32), location3.width - 32f, 28f), resolutions[j].width + " x " + resolutions[j].height, selected))
				{
					selectedRes = j;
				}
				num2++;
			}
		}
		DrawTextLeftBlack(new Rect(location3.xMin + 8f, location3.yMin + 34f + 72f + 48f - 12f + (float)(num2 * 32), location3.width - 16f, 24f), "Shadows: ");
		if (DrawRadioButton(new Rect(location3.xMin + 32f, location3.yMin + 34f + 48f + 96f - 14f + (float)(num2 * 32), 150f, 24f), "Off", !AManager<Options>.getInstance().toggleOptions[7]))
		{
			AManager<Options>.getInstance().toggleOptions[7] = false;
			AManager<Options>.getInstance().toggleOptions[8] = false;
			AManager<Options>.getInstance().toggleOptions[8] = false;
		}
		if (DrawRadioButton(new Rect(location3.xMin + 192f, location3.yMin + 34f + 48f + 96f - 14f + (float)(num2 * 32), 150f, 24f), "Hard", !AManager<Options>.getInstance().toggleOptions[8] && AManager<Options>.getInstance().toggleOptions[7]))
		{
			AManager<Options>.getInstance().toggleOptions[7] = true;
			AManager<Options>.getInstance().toggleOptions[8] = false;
			AManager<Options>.getInstance().toggleOptions[8] = false;
		}
		if (DrawRadioButton(new Rect(location3.xMin + 342f, location3.yMin + 34f + 48f + 96f - 14f + (float)(num2 * 32), 150f, 24f), "Soft", AManager<Options>.getInstance().toggleOptions[8]))
		{
			AManager<Options>.getInstance().toggleOptions[7] = true;
			AManager<Options>.getInstance().toggleOptions[8] = false;
			AManager<Options>.getInstance().toggleOptions[8] = true;
		}
		AManager<Options>.getInstance().ChangeLighting();
		AManager<Options>.getInstance().ChangeShadows();
		// Max FPS cap (person's request 13.12): 0 = unlimited, else a ceiling
		// applied every frame by Options.Update
		DrawTextLeftBlack(new Rect(location3.xMin + 8f, location3.yMin + 192f + (float)(num2 * 32), location3.width - 16f, 24f), "Max FPS: ");
		int[] fpsChoices = new int[] { 0, 60, 120, 144, 240 };
		string[] fpsNames = new string[] { "Unlimited", "60", "120", "144", "240" };
		for (int fps = 0; fps < fpsChoices.Length; fps++)
		{
			// "Unlimited" needs a wider button than the numbers (54px clipped it)
			float bx = location3.xMin + 160f + (fps == 0 ? 0f : 80f + (float)((fps - 1) * 56));
			float bw = fps == 0 ? 76f : 52f;
			if (DrawButton(new Rect(bx, location3.yMin + 192f + (float)(num2 * 32), bw, 24f), fpsNames[fps], AManager<Options>.getInstance().maxFps == fpsChoices[fps]))
			{
				AManager<Options>.getInstance().maxFps = fpsChoices[fps];
			}
		}
		Rect location4 = new Rect(0f, location2.height + location3.height + 16f, 466f, 90f);
		DrawWindow(location4, "Audio", hideBG: false);
		DrawTextLeftBlack(new Rect(location4.xMin + 8f, location4.yMin + 34f, location4.width - 16f, 24f), "Music Volume");
		AManager<Options>.getInstance().musicVolume = GUI.HorizontalSlider(new Rect(location4.xMin + 160f, location4.yMin + 34f, location4.width - 16f - 160f, 24f), AManager<Options>.getInstance().musicVolume, 0f, 1f);
		DrawTextLeftBlack(new Rect(location4.xMin + 8f, location4.yMin + 34f + 24f, location4.width - 16f, 24f), "SFX Volume");
		AManager<Options>.getInstance().soundfxVolume = GUI.HorizontalSlider(new Rect(location4.xMin + 160f, location4.yMin + 34f + 24f, location4.width - 16f - 160f, 24f), AManager<Options>.getInstance().soundfxVolume, 0f, 1f);
		GUI.EndScrollView();
		if (DrawButton(new Rect(location.xMin + 40f, location.yMax - 38f, 200f, 28f), "Save Changes"))
		{
			AManager<MusicManager>.getInstance().GetComponent<AudioSource>().volume = AManager<Options>.getInstance().musicVolume;
			if (inGame)
			{
				escapeMenu = 0;
			}
			else
			{
				startMenu = "Main";
			}
			Application.runInBackground = AManager<Options>.getInstance().toggleOptions[4];
			AManager<Options>.getInstance().resolution = new Vector2i(resolutions[selectedRes].width, resolutions[selectedRes].height);
			Screen.SetResolution(AManager<Options>.getInstance().resolution.x, AManager<Options>.getInstance().resolution.z, AManager<Options>.getInstance().fullScreen);
			AManager<Options>.getInstance().SaveConfig();
		}
		if (DrawButton(new Rect(location.xMin + 260f, location.yMax - 38f, 200f, 28f), "Discard Changes"))
		{
			AManager<Options>.getInstance().LoadConfig();
			if (inGame)
			{
				escapeMenu = 0;
			}
			else
			{
				startMenu = "Main";
			}
		}
	}

	private void ErrorMenu()
	{
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().DeSelect();
		GetComponent<MainMenus>().CloseAll();
		Rect location = new Rect((Screen.width - 800) / 2, (Screen.height - 400) / 2, 800f, 400f);
		DrawWindow(location, "Error", hideBG: false);
		GUI.Label(new Rect(location.xMin, location.yMin + 40f, location.width, 48f), "The following exception has been thrown.", centeredTextStyle);
		GUI.Label(new Rect(location.xMin, location.yMin + 100f, location.width, 120f), fatalException.Message + "\n" + fatalException.StackTrace, centeredTextStyle);
		GUI.Label(new Rect(location.xMin, location.yMin + 240f, location.width, 120f), "Please report the error at www.timberandstonegame.com/bugs/, include the above error and any other relevant data. Your game will be rolled back to the last successful save, but must be reloaded to prevent further save corruption. Thank you.", centeredTextStyle);
		if (GUI.Button(new Rect(location.xMin + location.width / 2f - 100f, location.yMin + 360f, 200f, 24f), "Exit Game", buttonStyle))
		{
			Application.Quit();
		}
	}

	public void EntityFrameGUI(APlayableEntity entity)
	{
		if (new Rect(Screen.width - 342, Screen.height - 96, 342f, 96f).Contains(Event.current.mousePosition))
		{
			mouseInGUI = true;
		}
		Rect location = new Rect(new Rect(Screen.width - 342, Screen.height - 96, 344f, 96f));
		DrawWindow(location, string.Empty, hideBG: false);
		DrawTextLeftWhite(new Rect(Screen.width - 336, Screen.height - 92, 300f, 42f), entity.unitName);
		GUI.DrawTexture(new Rect(Screen.width - 140, Screen.height - 232, 161f, 322f), entity.getAvatar());
		GUI.Box(new Rect(Screen.width - 336, Screen.height - 66, 134f, 16f), string.Empty, boxStyle);
		GUI.DrawTexture(new Rect(Screen.width - 334, Screen.height - 64, 130f * entity.hitpoints * 0.01f, 12f), progressFG, ScaleMode.ScaleAndCrop);
		if (entity.getProfession() is Adventurer)
		{
			Rect location2 = new Rect(Screen.width - 342, Screen.height - 132, 174f, 36f);
			DrawWindow(location2, string.Empty, hideBG: false, hideTitle: true);
			if (location2.Contains(Event.current.mousePosition))
			{
				mouseInGUI = true;
			}
			ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
			if (component.firstPersonUnit == null)
			{
				if (DrawButton(new Rect(location2.xMin + 6f, location2.yMin + 3f, 162f, 28f), "Take Control"))
				{
					entity.interruptTask();
					AManager<ChunkManager>.getInstance().ZLevelUp(showAll: true);
					component.CreateFirstPersonView(entity);
				}
			}
			else if (DrawButton(new Rect(location2.xMin + 6f, location2.yMin + 3f, 162f, 28f), "Back to Game"))
			{
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().CancelFirstPersonView();
			}
		}
		if (entity.peekTaskStack() is TaskStopped)
		{
			if (GUI.Button(new Rect(Screen.width - 152, Screen.height - 46, 36f, 36f), string.Empty, buttonStyle))
			{
				((TaskStopped)entity.peekTaskStack()).stopWaiting();
			}
			GUI.DrawTexture(new Rect(Screen.width - 152, Screen.height - 46, 36f, 36f), tile_stop2);
		}
		else
		{
			if (GUI.Button(new Rect(Screen.width - 152, Screen.height - 46, 36f, 36f), string.Empty, buttonStyle))
			{
				entity.interruptTask(new TaskStopped());
			}
			GUI.DrawTexture(new Rect(Screen.width - 152, Screen.height - 46, 36f, 36f), tile_stop);
		}
		HumanSettlerWindow component2 = GetComponent<HumanSettlerWindow>();
		if (GUI.Button(new Rect(Screen.width - 152 - 46, Screen.height - 46, 36f, 36f), string.Empty, hiddenButtonStyle))
		{
			component2.OpenWindow(entity, HumanSettlerWindow.EntityWindow.PREFERENCES);
		}
		GUI.DrawTexture(new Rect(Screen.width - 152 - 46, Screen.height - 46, 36f, 36f), tile_preferences);
		if (GUI.Button(new Rect(Screen.width - 152 - 46 - 46, Screen.height - 46, 36f, 36f), string.Empty, hiddenButtonStyle))
		{
			component2.OpenWindow(entity, HumanSettlerWindow.EntityWindow.INVENTORY);
		}
		GUI.DrawTexture(new Rect(Screen.width - 152 - 46 - 46, Screen.height - 46, 36f, 36f), tile_inventory);
		if (GUI.Button(new Rect(Screen.width - 152 - 46 - 46 - 46, Screen.height - 46, 36f, 36f), string.Empty, hiddenButtonStyle))
		{
			component2.OpenWindow(entity, HumanSettlerWindow.EntityWindow.PROFESSION);
		}
		GUI.DrawTexture(new Rect(Screen.width - 152 - 46 - 46 - 46, Screen.height - 46, 36f, 36f), tile_skills);
		if (GUI.Button(new Rect(Screen.width - 152 - 46 - 46 - 46 - 46, Screen.height - 46, 36f, 36f), string.Empty, hiddenButtonStyle))
		{
			component2.OpenWindow(entity, HumanSettlerWindow.EntityWindow.INFO);
		}
		GUI.DrawTexture(new Rect(Screen.width - 152 - 46 - 46 - 46 - 46, Screen.height - 46, 36f, 36f), tile_status);
	}
}
