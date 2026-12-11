using System.Collections.Generic;
using Timber_and_Stone;
using Timber_and_Stone.Utility;
using UnityEngine;

public class StorageMenu : MonoBehaviour
{
	private GUIManager guiMgr;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
	}

	public void DrawStorageMenu(int menuPos, int menuSize)
	{
		Rect location = new Rect(menuPos, 6f, menuSize, 278f);
		guiMgr.DrawWindow(location, string.Empty, hideBG: false);
		List<int> list = new List<int>();
		list.Add(8);
		list.Add(7);
		list.Add(6);
		list.Add(1);
		list.Add(5);
		list.Add(9);
		list.Add(2);
		list.Add(4);
		list.Add(3);
		list.Add(10);
		Color color = Color.white;
		for (int i = 0; i < list.Count; i++)
		{
			StorageType storageType = new StorageType(list[i]);
			float storageUsed = guiMgr.storage.getStorageUsed(storageType);
			float storageCap = guiMgr.storage.getStorageCap(storageType);
			Color col = Color.white;
			if ((double)storageUsed > (double)storageCap * 0.95)
			{
				col = Color.red;
				color = Color.red;
			}
			else if ((double)storageUsed > (double)storageCap * 0.75)
			{
				col = Color.yellow;
				if (color != Color.red)
				{
					color = Color.yellow;
				}
			}
			string text = string.Empty;
			switch (list[i])
			{
			case 1:
				text = "Food";
				break;
			case 2:
				text = "Wood";
				break;
			case 3:
				text = "Masonry";
				break;
			case 4:
				text = "Metals";
				break;
			case 5:
				text = "Wheat";
				break;
			case 6:
				text = "Tools";
				break;
			case 7:
				text = "Weapons";
				break;
			case 8:
				text = "Armor";
				break;
			case 9:
				text = "Treasure.";
				break;
			case 10:
				text = "Misc.";
				break;
			}
			guiMgr.DrawTextLeftWhite(new Rect(location.xMin + 8f, location.yMin + 32f + (float)(i * 24), 200f, 24f), text, col);
			guiMgr.DrawTextRightWhite(new Rect(location.xMin + 8f, location.yMin + 32f + (float)(i * 24), location.width - 16f, 24f), Utility.FormatNumberPostfix((int)storageUsed) + "/" + Utility.FormatNumberPostfix((int)storageCap), col);
			GUI.color = Color.white;
		}
		if (GUI.Button(new Rect(menuPos, 6f, menuSize, 28f), string.Empty, guiMgr.menuButtonStyle2))
		{
			GetComponent<MainMenus>().storageOpen = false;
		}
		else
		{
			guiMgr.DrawTextCenteredColor(new Rect(menuPos, 9f, menuSize, 28f), "Storage", color);
		}
	}

	public void CheckCancelHotkey()
	{
		if (AManager<Options>.getInstance().GetCancelKey())
		{
			GetComponent<MainMenus>().storageOpen = false;
			Input.ResetInputAxes();
		}
	}
}
