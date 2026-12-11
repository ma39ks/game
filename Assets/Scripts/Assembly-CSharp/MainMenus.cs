using Timber_and_Stone;
using UnityEngine;

public class MainMenus : MonoBehaviour
{
	private GUIManager guiMgr;

	private int rSize;

	private int oSize;

	private int spacing;

	private int rPos;

	private int dPos;

	private int oPos;

	private int sPos;

	private int qPos;

	public bool designOpen;

	public bool objectsOpen;

	public bool resourcesOpen;

	public bool storageOpen;

	public bool queueOpen;

	private bool FPSMode;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
	}

	public void Update()
	{
		FPSMode = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().firstPersonUnit != null;
		if (!FPSMode && guiMgr.inGame)
		{
			if (storageOpen)
			{
				GetComponent<StorageMenu>().CheckCancelHotkey();
			}
			if (resourcesOpen)
			{
				GetComponent<ResourcesMenu>().CheckCancelHotkey();
			}
			if (queueOpen)
			{
				GetComponent<CraftingQueueWindow>().CheckCancelHotkey();
			}
			if (designOpen)
			{
				GetComponent<DesignMenu>().CheckCancelHotkey();
			}
		}
	}

	public void OnGUI()
	{
		GUI.depth = -99;
		if (FPSMode)
		{
			guiMgr.DrawTextCenteredWhite(new Rect(0f, 32f, Screen.width, 24f), "Controlling Adventurer, press 'Cancel' key to show/hide mouse cursor. (Default: Tab)");
			return;
		}
		rSize = 308;
		oSize = 234;
		spacing = (Screen.width - rSize - oSize * 3) / 5;
		dPos = (int)((float)spacing * 2.5f);
		qPos = dPos + oSize + spacing / 5;
		rPos = dPos + oSize * 2 + (int)((float)spacing / 2.5f);
		sPos = dPos + oSize * 2 + rSize + (int)((double)spacing / 1.65);
		GUI.skin = guiMgr.skin;
		if (guiMgr.inGame && !guiMgr.gameOver)
		{
			if (Screen.width <= 1520)
			{
				guiMgr.GameSpeedGUI();
			}
			DrawMenus();
			if (GUI.tooltip != string.Empty)
			{
				guiMgr.ParseToolTip();
			}
			if (Screen.width > 1520)
			{
				guiMgr.GameSpeedGUI();
			}
		}
	}

	public void CloseAll()
	{
		storageOpen = false;
		GetComponent<ResourcesMenu>().selectedResource = null;
		resourcesOpen = false;
		GetComponent<CraftingQueueWindow>().queuePosIndex = -1;
		queueOpen = false;
		GetComponent<DesignMenu>().designMenu = eDesignMenu.NONE;
		designOpen = false;
	}

	public void DrawMenus()
	{
		GetComponent<AchievementWindow>().RenderTutorial();
		GUI.DrawTextureWithTexCoords(new Rect(0f, 0f, Screen.width, 40f), guiMgr.windowBG, new Rect(0f, 0f, Screen.width / guiMgr.windowBG.width, 40 / guiMgr.windowBG.height));
		GUI.Box(new Rect(0f, 0f, Screen.width, 40f), string.Empty, guiMgr.windowBoxStyle);
		if (new Rect(0f, 0f, Screen.width, 40f).Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		if (!designOpen)
		{
			if (GUI.Button(new Rect(dPos, 6f, oSize, 28f), string.Empty, guiMgr.menuButtonStyle))
			{
				designOpen = true;
				AManager<DesignationManager>.getInstance().ShowDesignations();
			}
			guiMgr.DrawTextCenteredWhite(new Rect(dPos, 9f, oSize, 28f), "Design");
		}
		else
		{
			GetComponent<DesignMenu>().DrawDesignMenu(dPos, oSize);
		}
		if (!storageOpen)
		{
			if (GUI.Button(new Rect(sPos, 6f, oSize, 28f), string.Empty, guiMgr.menuButtonStyle))
			{
				storageOpen = !storageOpen;
			}
			Color color = Color.white;
			for (int i = 1; i <= 10; i++)
			{
				StorageType storageType = new StorageType(i);
				float storageUsed = guiMgr.storage.getStorageUsed(storageType);
				float storageCap = guiMgr.storage.getStorageCap(storageType);
				Color white = Color.white;
				if ((double)storageUsed > (double)storageCap * 0.95)
				{
					white = Color.red;
					color = Color.red;
				}
				else if ((double)storageUsed > (double)storageCap * 0.75)
				{
					white = Color.yellow;
					if (color != Color.red)
					{
						color = Color.yellow;
					}
				}
			}
			guiMgr.DrawTextCenteredColor(new Rect(sPos, 9f, oSize, 28f), "Storage", color);
		}
		else
		{
			GetComponent<StorageMenu>().DrawStorageMenu(sPos, oSize);
		}
		if (!queueOpen)
		{
			if (GUI.Button(new Rect(qPos, 6f, oSize, 28f), string.Empty, guiMgr.menuButtonStyle))
			{
				queueOpen = !queueOpen;
				if (resourcesOpen && GetComponent<ResourcesMenu>().selectedResource != null && GetComponent<ResourcesMenu>().openOnLeft)
				{
					GetComponent<ResourcesMenu>().selectedResource = null;
				}
			}
			guiMgr.DrawTextCenteredWhite(new Rect(qPos, 9f, oSize, 28f), "Queue");
		}
		else
		{
			GetComponent<CraftingQueueWindow>().DrawQueueMenu(qPos, oSize);
		}
		if (!resourcesOpen)
		{
			if (GUI.Button(new Rect(rPos, 6f, rSize, 28f), string.Empty, guiMgr.menuButtonStyle))
			{
				resourcesOpen = !resourcesOpen;
			}
			guiMgr.DrawTextCenteredWhite(new Rect(rPos, 9f, rSize, 28f), "Resources");
		}
		else
		{
			GetComponent<ResourcesMenu>().DrawResourcesMenu(rPos, rSize);
		}
	}
}
