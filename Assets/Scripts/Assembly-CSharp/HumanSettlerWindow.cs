using System.Collections.Generic;
using Timber_and_Stone;
using UnityEngine;

public class HumanSettlerWindow : MonoBehaviour
{
	public enum EntityWindow
	{
		INFO,
		PROFESSION,
		INVENTORY,
		PREFERENCES
	}

	public Rect windowRect;

	public APlayableEntity entity;

	public EntityWindow entityMenu;

	public bool rename;

	private GUIManager guiMgr;

	private bool prefKeep;

	private bool prefAuto;

	private bool prefNotify;

	private bool prefSleep;

	private string tempName;

	private int inventorySlot;

	private Vector2 inventoryScrollPosition;

	private Vector2 preferencesScrollPosition;

	private Vector2 maintainScrollPosition;

	private int prefWindowHeight;

	public Texture texture;

	private int nestedWindow;

	private bool _UnitListWasOpen;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		// the decompiled default (0,0) renders the window in the top-left corner;
		// the original ships it top-centre (orig config.sav: 318,40 at 1366x768)
		windowRect = new Rect((Screen.width - 704f) * 0.5f, 40f, 704f, 430f);
		prefKeep = true;
		prefAuto = true;
		prefNotify = true;
		prefSleep = true;
	}

	public void Update()
	{
		if (entity == null && guiMgr.controllerObj.GetComponent<ControlPlayer>().firstPersonUnit == null)
		{
			inventorySlot = 0;
		}
		else if (entity == null)
		{
			rename = false;
		}
	}

	public void OnGUI()
	{
		GUI.skin = guiMgr.skin;
		if (guiMgr.inGame && entity != null && !rename)
		{
			if (inventorySlot == 0)
			{
				nestedWindow = 0;
				DrawTabs();
			}
			windowRect = GUI.Window(5, windowRect, RenderWindow, string.Empty, guiMgr.hiddenButtonStyle);
			GUI.depth = 5000;
			if (inventorySlot > 0)
			{
				InventorySlotPrefs(windowRect, entity);
			}
			GUI.depth = 0;
			GUI.FocusWindow(5);
		}
		else if (rename)
		{
			UnitRename();
		}
		windowRect.x = Mathf.Clamp(windowRect.x, 2f, (float)Screen.width - windowRect.width - 2f);
		windowRect.y = Mathf.Clamp(windowRect.y, 40f, (float)Screen.height - windowRect.height - 2f);
	}

	public void DrawTabs()
	{
		Rect location = new Rect(windowRect.x - 46f, windowRect.y + 30f, 48f, 168f);
		guiMgr.DrawWindow(location, string.Empty, hideBG: false, hideTitle: true);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		if (GUI.Button(new Rect(location.x + 6f, location.y + 6f, 36f, 36f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			entityMenu = EntityWindow.INFO;
		}
		if (GUI.Button(new Rect(location.x + 6f, location.y + 6f + 40f, 36f, 36f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			entityMenu = EntityWindow.PROFESSION;
		}
		if (GUI.Button(new Rect(location.x + 6f, location.y + 6f + 40f + 40f, 36f, 36f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			entityMenu = EntityWindow.INVENTORY;
		}
		if (GUI.Button(new Rect(location.x + 6f, location.y + 6f + 40f + 40f + 40f, 36f, 36f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			entityMenu = EntityWindow.PREFERENCES;
		}
		if (entityMenu == EntityWindow.INFO)
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f, 36f, 36f), guiMgr.tile_status2);
		}
		else
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f, 36f, 36f), guiMgr.tile_status);
		}
		if (entityMenu == EntityWindow.PROFESSION)
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f, 36f, 36f), guiMgr.tile_skills2);
		}
		else
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f, 36f, 36f), guiMgr.tile_skills);
		}
		if (entityMenu == EntityWindow.INVENTORY)
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f + 40f, 36f, 36f), guiMgr.tile_inventory2);
		}
		else
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f + 40f, 36f, 36f), guiMgr.tile_inventory);
		}
		if (entityMenu == EntityWindow.PREFERENCES)
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f + 40f + 40f, 36f, 36f), guiMgr.tile_preferences2);
		}
		else
		{
			GUI.DrawTexture(new Rect(location.x + 6f, location.y + 6f + 40f + 40f + 40f, 36f, 36f), guiMgr.tile_preferences);
		}
	}

	public void RenderWindow(int windowID)
	{
		int num = 0;
		Rect rect = new Rect(0f, 0f, windowRect.width, windowRect.height);
		if (rect.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(rect, "Settler - " + entity.unitName, hideBG: false);
		if (GUI.Button(new Rect(rect.xMax - 24f, rect.yMin + 4f, 20f, 20f), string.Empty, guiMgr.closeWindowButtonStyle))
		{
			CloseWindow();
			return;
		}
		if (entityMenu == EntityWindow.INFO)
		{
			int num2 = 188;
			int num3 = 300;
			Rect position = new Rect(rect.width - (float)num2 - 12f, rect.height - (float)num3 - 12f, num2, num3);
			GUI.Box(position, string.Empty, guiMgr.boxStyle);
			GUI.DrawTexture(position, texture, ScaleMode.ScaleAndCrop);
			GUI.Box(new Rect(12f, 36f, rect.width - 24f, 56f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(28f, 40f, 400f, 28f), entity.unitName);
			guiMgr.DrawTextLeftWhite(new Rect(42f, 66f, 500f, 28f), "Lv. " + entity.getProfession().getLevel() + " " + entity.getProfession().getProfessionName());
			string text = "Status: ";
			text = ((!(entity.hitpoints < entity.maxHP * 0.4f)) ? (text + "Normal") : (text + "Wounded"));
			guiMgr.DrawTextRightWhite(new Rect(rect.width - 324f, 66f, 300f, 28f), text);
			if (GUI.Button(new Rect(28f, 40f, 400f, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				tempName = entity.unitName;
				rename = true;
			}
			inventorySlot = 0;
			guiMgr.DrawTextLeftBlack(new Rect(16f, 124f, 120f, 24f), "Health: ");
			guiMgr.DrawProgressBar(new Rect(102f, 124f, 142f, 22f), entity.hitpoints / 100f, showBG: true);
			guiMgr.DrawTextLeftBlack(new Rect(16f, 152f, 120f, 24f), "Morale: ");
			guiMgr.DrawProgressBar(new Rect(102f, 152f, 142f, 22f), 1f, showBG: true);
			guiMgr.DrawTextLeftBlack(new Rect(16f, 180f, 120f, 24f), "Level " + entity.getProfession().getLevel() + ":");
			guiMgr.DrawProgressBar(new Rect(102f, 180f, 142f, 22f), entity.getProfession().PercentToNextLevel(), showBG: true);
			guiMgr.DrawTextLeftBlack(new Rect(262f, 124f, 120f, 24f), "Courage: ");
			guiMgr.DrawProgressBar(new Rect(348f, 124f, 142f, 22f), entity.morale, showBG: true);
			guiMgr.DrawTextLeftBlack(new Rect(262f, 152f, 120f, 24f), "Hunger: ");
			guiMgr.DrawProgressBar(new Rect(348f, 152f, 142f, 22f), Mathf.Max(entity.hunger, 0f), showBG: true);
			GUI.Box(new Rect(12f, rect.yMin + 230f, 474f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(rect.xMin + 20f, rect.yMin + 233f, 200f, 24f), "Traits:");
			num = 0;
			if (entity.preferences["trait.hardworker"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f, rect.yMin + 260f + (float)(num / 3 * 26), 308f, 26f), "Hard Worker");
				num++;
			}
			if (entity.preferences["trait.lazy"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Lazy");
				num++;
			}
			if (entity.preferences["trait.badvision"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Bad Vision");
				num++;
			}
			if (entity.preferences["trait.goodvision"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Good Vision");
				num++;
			}
			if (entity.preferences["trait.charismatic"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Charismatic");
				num++;
			}
			if (entity.preferences["trait.courageous"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Courageous");
				num++;
			}
			if (entity.preferences["trait.disloyal"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Disloyal");
				num++;
			}
			if (entity.preferences["trait.overeater"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Overeater");
				num++;
			}
			if (entity.preferences["trait.athletic"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Athletic");
				num++;
			}
			if (entity.preferences["trait.sluggish"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Sluggish");
				num++;
			}
			if (entity.preferences["trait.clumsy"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Clumsy");
				num++;
			}
			if (entity.preferences["trait.quicklearner"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Quick Learner");
				num++;
			}
			if (entity.preferences["trait.cowardly"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Cowardly");
				num++;
			}
			if (entity.preferences["trait.strongback"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Strong Back");
				num++;
			}
			if (entity.preferences["trait.weakback"])
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.xMin + 24f - 77f + (float)(num % 3 * 154), rect.yMin + 260f + (float)(num / 3 * 26), 308f, 24f), "Weak Back");
				num++;
			}
			GUI.Box(new Rect(12f, rect.yMin + 352f, 436f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(rect.xMin + 20f, rect.yMin + 355f, 400f, 24f), "Current Task:");
			guiMgr.DrawTextLeftBlack(new Rect(rect.xMin + 24f, rect.yMin + 381f, 462f, 48f), entity.getWhatImDoing());
		}
		else if (entityMenu == EntityWindow.PROFESSION)
		{
			GUI.Box(new Rect(12f, 36f, rect.width - 24f, 56f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(28f, 40f, 400f, 28f), entity.unitName);
			guiMgr.DrawTextLeftWhite(new Rect(42f, 66f, 500f, 28f), "Lv. " + entity.getProfession().getLevel() + " " + entity.getProfession().getProfessionName());
			inventorySlot = 0;
			int num4 = 0;
			AProfession[] professions = entity.getProfessions();
			foreach (AProfession aProfession in professions)
			{
				if (!(aProfession.getProfessionName() == "Adventurer"))
				{
					int num5 = num4 % 2 * 260;
					int num6 = num4 / 2 * 40;
					if (guiMgr.DrawButton(new Rect(rect.xMin + (float)num5 + 110f, rect.yMin + (float)num6 + 102f, 240f, 36f), string.Empty, aProfession.getProfessionName() == entity.getProfession().getProfessionName()))
					{
						entity.SetProfession(aProfession.GetType());
						ALivingEntity aLivingEntity = entity;
						entity.Deselect();
						aLivingEntity.Select();
					}
					guiMgr.DrawTextCenteredWhite(new Rect(rect.xMin + (float)num5 + 110f, rect.yMin + (float)num6 + 108f, 240f, 24f), aProfession.getProfessionName());
					GUI.DrawTexture(new Rect(rect.xMin + (float)num5 + 116f, rect.yMin + (float)num6 + 104f, 32f, 32f), AManager<AssetManager>.getInstance().GetSkillIconFromProfession(aProfession.getProfessionName()));
					guiMgr.DrawTextCenteredWhite(new Rect(rect.xMin + (float)num5 + 308f, rect.yMin + (float)num6 + 108f, 36f, 24f), aProfession.getLevel().ToString());
					num4++;
				}
			}
		}
		else if (entityMenu == EntityWindow.INVENTORY)
		{
			GUI.Box(new Rect(14f, 70f, 402f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(22f, 73f, 402f, 24f), "Equipment:");
			if (guiMgr.DrawButton(new Rect(14f, 36f, 402f, 28f), "Maintain in Inventory", inventorySlot != 0))
			{
				inventorySlot = ((inventorySlot == 0) ? 1 : 0);
			}
			int num7 = 105;
			int num8 = 36;
			GUI.Box(new Rect(148f, num7, 248f, 28f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(148f, num7 + num8, 248f, 28f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(148f, num7 + num8 * 2, 248f, 28f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(148f, num7 + num8 * 3, 248f, 28f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(148f, num7 + num8 * 4, 248f, 28f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextRightBlack(new Rect(14f, num7 + 2, 122f, 28f), "Main Hand");
			guiMgr.DrawTextRightBlack(new Rect(14f, num7 + 2 + num8, 122f, 28f), "Off Hand");
			guiMgr.DrawTextRightBlack(new Rect(14f, num7 + 2 + num8 * 2, 122f, 28f), "Helmet");
			guiMgr.DrawTextRightBlack(new Rect(14f, num7 + 2 + num8 * 3, 122f, 28f), "Chest");
			guiMgr.DrawTextRightBlack(new Rect(14f, num7 + 2 + num8 * 4, 122f, 28f), "Legs");
			if (entity.weaponR != null)
			{
				GUI.DrawTexture(new Rect(154f, num7 - 2, 32f, 32f), entity.weaponR.icon);
				GUI.Label(new Rect(194f, num7 + 2, 240f, 24f), new GUIContent(string.Empty, "mass/" + entity.weaponR.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(196f, num7 + 2, 240f, 24f), entity.weaponR.name);
			}
			if (entity.weaponL != null)
			{
				GUI.DrawTexture(new Rect(154f, num7 - 2 + num8, 32f, 32f), entity.weaponL.icon);
				GUI.Label(new Rect(194f, num7 + 2 + num8, 240f, 24f), new GUIContent(string.Empty, "mass/" + entity.weaponL.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(196f, num7 + 2 + num8, 240f, 24f), entity.weaponL.name);
			}
			if (entity.armorHelm != null)
			{
				GUI.DrawTexture(new Rect(154f, num7 - 2 + num8 * 2, 32f, 32f), entity.armorHelm.icon);
				GUI.Label(new Rect(194f, num7 + 2 + num8 * 2, 240f, 24f), new GUIContent(string.Empty, "mass/" + entity.armorHelm.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(196f, num7 + 2 + num8 * 2, 240f, 24f), entity.armorHelm.name);
			}
			if (entity.armorChest != null)
			{
				GUI.DrawTexture(new Rect(154f, num7 - 2 + num8 * 3, 32f, 32f), entity.armorChest.icon);
				GUI.Label(new Rect(194f, num7 + 2 + num8 * 3, 240f, 24f), new GUIContent(string.Empty, "mass/" + entity.armorChest.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(196f, num7 + 2 + num8 * 3, 240f, 24f), entity.armorChest.name);
			}
			if (entity.armorBoots != null)
			{
				GUI.DrawTexture(new Rect(154f, num7 - 2 + num8 * 4, 32f, 32f), entity.armorBoots.icon);
				GUI.Label(new Rect(194f, num7 + 2 + num8 * 4, 240f, 24f), new GUIContent(string.Empty, "mass/" + entity.armorBoots.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(196f, num7 + 2 + num8 * 4, 240f, 24f), entity.armorBoots.name);
			}
			num = 0;
			GUI.Box(new Rect(434f, 36f, 256f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(442f, 39f, 256f, 24f), "Inventory:");
			GUI.Box(new Rect(436f, 66f, 252f, 350f), string.Empty, guiMgr.boxStyle);
			int count = entity.inventory.Count;
			Rect viewRect = new Rect(0f, 0f, 50f, count * 32);
			Rect position2 = new Rect(rect.x + 436f, rect.y + 72f, 250f, 346f);
			inventoryScrollPosition = GUI.BeginScrollView(position2, inventoryScrollPosition, viewRect);
			if (entity.inventory.Count == 0)
			{
				guiMgr.DrawTextCenteredWhite(new Rect(10f, 4 + num * 32, 230f, 24f), "- Empty -");
			}
			foreach (KeyValuePair<Resource, int> item in entity.inventory)
			{
				Resource key = item.Key;
				GUI.DrawTexture(new Rect(10f, num * 32, 32f, 32f), key.icon);
				string text2 = key.name;
				if (item.Value > 1)
				{
					text2 = text2 + " x" + item.Value;
				}
				GUI.Label(new Rect(48f, 4 + num * 32, 240f, 24f), new GUIContent(string.Empty, "mass/" + key.mass), guiMgr.textStyle);
				guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num * 32, 240f, 24f), text2);
				num++;
			}
			int num9 = count * 32;
			GUI.EndScrollView();
			GUI.Box(new Rect(rect.x + 14f, rect.y + 286f, 402f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(rect.x + 22f, rect.y + 289f, 358f, 24f), "Maintaining:");
			if (entity.inventory.requested.Count == 0)
			{
				guiMgr.DrawTextCenteredBlack(new Rect(rect.x + 24f, rect.y + 318f, 132f, 24f), "Nothing");
			}
			else
			{
				int num10 = 0;
				foreach (KeyValuePair<int, int> item2 in entity.inventory.requested)
				{
					string text3 = string.Empty;
					switch (item2.Key)
					{
					case 32:
						text3 = "Food";
						break;
					case 31:
						text3 = "Torch";
						break;
					case 12:
						text3 = "Hammer";
						break;
					case 11:
						text3 = "Axe";
						break;
					case 13:
						text3 = "Hoe";
						break;
					case 15:
						text3 = "Shears";
						break;
					case 10:
						text3 = "Pick";
						break;
					case 34:
						text3 = "Tongs";
						break;
					case 17:
						text3 = "Crook";
						break;
					case 16:
						text3 = "Knife";
						break;
					case 14:
						text3 = "Fishing Rod";
						break;
					case 1:
						text3 = "Sword";
						break;
					case 2:
						text3 = "Polearm";
						break;
					case 3:
						text3 = "Bow";
						break;
					case 5:
						text3 = "LQ Arrows";
						break;
					case 4:
						text3 = "HQ Arrows";
						break;
					case 6:
						text3 = "Fire Arrows";
						break;
					case 7:
						text3 = "Crossbow";
						break;
					case 8:
						text3 = "Bolts";
						break;
					case 9:
						text3 = "Club";
						break;
					case 20:
						text3 = "Light Helm";
						break;
					case 21:
						text3 = "Heavy Helm";
						break;
					case 26:
						text3 = "Shield";
						break;
					case 23:
						text3 = "Light Chest";
						break;
					case 24:
						text3 = "Heavy Chest";
						break;
					case 22:
						text3 = "Light Boots";
						break;
					case 25:
						text3 = "Heavy Boots";
						break;
					}
					if (num10 == 5)
					{
						guiMgr.DrawTextCenteredBlack(new Rect(rect.x + 24f + (float)(134 * (num10 - 3)), rect.y + 318f + 24f, 132f, 24f), "More...");
						break;
					}
					if (num10 < 3)
					{
						guiMgr.DrawTextCenteredBlack(new Rect(rect.x + 24f + (float)(134 * num10), rect.y + 318f, 132f, 24f), text3);
					}
					else
					{
						guiMgr.DrawTextCenteredBlack(new Rect(rect.x + 24f + (float)(134 * (num10 - 3)), rect.y + 318f + 24f, 132f, 24f), text3);
					}
					num10++;
				}
			}
			GUI.Box(new Rect(rect.x + 14f, rect.yMax - 32f - 28f, 402f, 26f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextLeftWhite(new Rect(rect.x + 22f, rect.yMax - 32f - 25f, 358f, 24f), "Encumbrance:");
			guiMgr.DrawTextRightWhite(new Rect(rect.x + 22f, rect.yMax - 32f - 25f, 352f, 24f), string.Empty + Mathf.Round(entity.GetInventoryWeight() * 100f) / 100f + "  /  " + ((!float.IsInfinity(entity.inventoryMaxWeight)) ? entity.inventoryMaxWeight.ToString() : "?"));
			guiMgr.DrawTextLeftBlack(new Rect(rect.x + 30f, rect.yMax - 32f, 156f, 24f), "Limit: ");
			entity.inventoryMaxWeight = Mathf.Round(GUI.HorizontalSlider(new Rect(rect.x + 120f, rect.yMax - 32f, 228f, 24f), entity.inventoryMaxWeight, 4f, 16f));
		}
		else if (entityMenu == EntityWindow.PREFERENCES)
		{
			inventorySlot = 0;
			EntityPreferrences(entity.getProfession().getProfessionName(), rect);
		}
		GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 24f));
	}

	public void EntityPreferrences(string profession, Rect window)
	{
		preferencesScrollPosition = GUI.BeginScrollView(new Rect(window.xMin + 6f, window.yMin + 40f, window.width - 20f, window.height - 52f), viewRect: new Rect(0f, 0f, 40f, (prefWindowHeight + 1) * 24), scrollPosition: preferencesScrollPosition);
		int num = 0;
		GUI.Box(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(16f, 3 + num * 24, 358f, 24f), "Autonomy:");
		if (prefAuto)
		{
			if (GUI.Button(new Rect(632f, 3 + num * 24, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				prefAuto = false;
			}
			if (GUI.Button(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				prefAuto = false;
			}
			num++;
			bool toggle = entity.preferences["preference.waitinhallwhileidle"];
			guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 350f, 24f), "Wait in Hall while idle.", ref toggle);
			entity.preferences["preference.waitinhallwhileidle"] = toggle;
			List<string> list = new List<string>();
			list.Add("Blacksmith");
			list.Add("Carpenter");
			list.Add("Engineer");
			list.Add("Stone Mason");
			list.Add("Tailor");
			List<string> list2 = list;
			if (list2.Contains(profession))
			{
				toggle = entity.preferences["preference.train"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Train under level 3.", ref toggle);
				entity.preferences["preference.train"] = toggle;
			}
			switch (profession)
			{
			case "Wood Chopper":
				toggle = entity.preferences["preference.ChopClosestTree"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Chop nearest trees.", ref toggle);
				entity.preferences["preference.ChopClosestTree"] = toggle;
				num++;
				break;
			case "Forager":
				toggle = entity.preferences["preference.hunt.berries"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Gather berries.", ref toggle);
				entity.preferences["preference.hunt.berries"] = toggle;
				num++;
				toggle = entity.preferences["preference.hunt.grass"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 350f, 24f), "Harvest wild wheat.", ref toggle);
				entity.preferences["preference.hunt.grass"] = toggle;
				toggle = entity.preferences["preference.hunt.chicken"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Hunt chicken.", ref toggle);
				entity.preferences["preference.hunt.chicken"] = toggle;
				num++;
				toggle = entity.preferences["preference.hunt.boar"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 350f, 24f), "Hunt boar.", ref toggle);
				entity.preferences["preference.hunt.boar"] = toggle;
				toggle = entity.preferences["preference.hunt.sheep"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Hunt sheep.", ref toggle);
				entity.preferences["preference.hunt.sheep"] = toggle;
				num++;
				toggle = entity.preferences["preference.corpse.loot"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 350f, 24f), "Loot dead.", ref toggle);
				entity.preferences["preference.corpse.loot"] = toggle;
				toggle = entity.preferences["preference.corpse.dispose"];
				guiMgr.DrawCheckBox(new Rect(374f, 10 + num * 24, 350f, 24f), "Dispose of dead.", ref toggle);
				entity.preferences["preference.corpse.dispose"] = toggle;
				num++;
				break;
			case "Archer":
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Walk patrol routes.", entity.preferences["preference.patrol"]))
				{
					entity.preferences["preference.patrol"] = true;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.archer"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (entity.preferences["preference.attackchargetargets"])
				{
					entity.preferences["preference.archer.pursue"] = true;
				}
				if (!entity.preferences["preference.archer.pursue"])
				{
					entity.preferences["preference.attackchargetargets"] = false;
				}
				toggle = entity.preferences["preference.attackchargetargets"];
				if (guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 310f, 24f), "Seek charge target enemies.", ref toggle) && toggle)
				{
					entity.preferences["preference.archer.pursue"] = true;
				}
				entity.preferences["preference.attackchargetargets"] = toggle;
				toggle = entity.preferences["preference.archer.pursue"];
				if (guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24 + 24, 320f, 24f), "Pursue enemies out of range.", ref toggle) && !toggle)
				{
					entity.preferences["preference.attackchargetargets"] = false;
				}
				entity.preferences["preference.archer.pursue"] = toggle;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Stand at guard positions.", entity.preferences["preference.guard"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = true;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.archer"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Operate siege weapons.", entity.preferences["preference.operatesiege"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = true;
					entity.preferences["preference.train.archer"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Train using archery targets.", entity.preferences["preference.train.archer"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.archer"] = true;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Stay idle.", entity.preferences["preference.default"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.archer"] = false;
					entity.preferences["preference.default"] = true;
				}
				num++;
				break;
			case "Infantry":
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Walk patrol routes.", entity.preferences["preference.patrol"]))
				{
					entity.preferences["preference.patrol"] = true;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.infantry"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				toggle = entity.preferences["preference.attackchargetargets"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 310f, 24f), "Seek charge target enemies.", ref toggle);
				entity.preferences["preference.attackchargetargets"] = toggle;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Stand at guard positions.", entity.preferences["preference.guard"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = true;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.infantry"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Operate siege weapons.", entity.preferences["preference.operatesiege"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = true;
					entity.preferences["preference.train.infantry"] = false;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Combat training using dummies.", entity.preferences["preference.train.infantry"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.infantry"] = true;
					entity.preferences["preference.default"] = false;
				}
				num++;
				if (guiMgr.DrawRadioButton(new Rect(330f, 10 + num * 24, 350f, 24f), "Stay idle.", entity.preferences["preference.default"]))
				{
					entity.preferences["preference.patrol"] = false;
					entity.preferences["preference.guard"] = false;
					entity.preferences["preference.operatesiege"] = false;
					entity.preferences["preference.train.infantry"] = false;
					entity.preferences["preference.default"] = true;
				}
				num++;
				break;
			default:
				num++;
				break;
			}
		}
		else
		{
			if (GUI.Button(new Rect(632f, 3 + num * 24, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				prefAuto = true;
			}
			if (GUI.Button(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				prefAuto = true;
			}
			num++;
		}
		num++;
		GUI.Box(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(16f, 3 + num * 24, 358f, 24f), "Notifications:");
		if (prefNotify)
		{
			if (GUI.Button(new Rect(632f, 3 + num * 24, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				prefNotify = false;
			}
			if (GUI.Button(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				prefNotify = false;
			}
			num++;
			bool toggle = entity.showBubbles;
			guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 300f, 24f), "Show notification bubbles.", ref toggle);
			entity.showBubbles = toggle;
			num++;
			if (profession != "Archer" && profession != "Infantry")
			{
				toggle = entity.preferences["notification.brokentool"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 300f, 24f), "Tool breakage.", ref toggle);
				entity.preferences["notification.brokentool"] = toggle;
				num++;
				toggle = entity.preferences["notification.collect"];
				guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 300f, 24f), "Resources collected.", ref toggle);
				entity.preferences["notification.collect"] = toggle;
				toggle = entity.preferences["notification.craftersuccess"];
				guiMgr.DrawCheckBox(new Rect(330f, 10 + num * 24, 300f, 24f), "Resource crafted.", ref toggle);
				entity.preferences["notification.craftersuccess"] = toggle;
				num++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(632f, 3 + num * 24, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				prefNotify = true;
			}
			if (GUI.Button(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				prefNotify = true;
			}
			num++;
		}
		num++;
		GUI.Box(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(16f, 3 + num * 24, 358f, 24f), "Sleep:");
		if (prefSleep)
		{
			num++;
			bool toggle = entity.preferences["sleep.autonomous"];
			guiMgr.DrawCheckBox(new Rect(14f, 10 + num * 24, 350f, 24f), "Rest when injured.", ref toggle);
			entity.preferences["sleep.autonomous"] = toggle;
			if (entity.preferences["sleep.autonomous"])
			{
				num++;
				guiMgr.DrawTextLeftBlack(new Rect(60f, 12 + num * 24, 380f, 24f), "Rest when health is below: " + Mathf.FloorToInt(entity.sleepWhenInjured * 100f) + "%.");
				entity.sleepWhenInjured = GUI.HorizontalSlider(new Rect(60f, 12 + num * 24 + 24, 310f, 24f), entity.sleepWhenInjured, 0.1f, 0.99f);
			}
			num++;
		}
		else
		{
			if (GUI.Button(new Rect(632f, 3 + num * 24, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				prefSleep = true;
			}
			if (GUI.Button(new Rect(12f, 0 + num * 24, 646f, 26f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				prefSleep = true;
			}
			num++;
		}
		prefWindowHeight = num;
		GUI.EndScrollView();
	}

	public void InventorySlotPrefs(Rect window, APlayableEntity unit)
	{
		Rect location = new Rect(window.x - 232f, window.y + 26f, 240f, 340f);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(location, "Maintain:", hideBG: false);
		int num = 0;
		maintainScrollPosition = GUI.BeginScrollView(new Rect(location.x + 6f, location.y + 36f, location.width - 12f, location.height - 44f), viewRect: new Rect(0f, 0f, 40f, 696f), scrollPosition: maintainScrollPosition);
		Vector2 vector = new Vector2(142f, 74f);
		if (inventorySlot != 1)
		{
			return;
		}
		for (int i = 0; i < 31; i++)
		{
			string text = string.Empty;
			int num2 = 0;
			switch (i)
			{
			case 0:
				text = "Misc.";
				num2 = -1;
				break;
			case 1:
				text = "Food:";
				num2 = 32;
				break;
			case 2:
				text = "Torch:";
				num2 = 31;
				break;
			case 3:
				text = "Tools";
				num2 = -1;
				break;
			case 4:
				text = "Hammer:";
				num2 = 12;
				break;
			case 5:
				text = "Axe:";
				num2 = 11;
				break;
			case 6:
				text = "Hoe:";
				num2 = 13;
				break;
			case 7:
				text = "Shears:";
				num2 = 15;
				break;
			case 8:
				text = "Pick:";
				num2 = 10;
				break;
			case 9:
				text = "Tongs:";
				num2 = 34;
				break;
			case 10:
				text = "Crook:";
				num2 = 17;
				break;
			case 11:
				text = "Knife:";
				num2 = 16;
				break;
			case 12:
				text = "Fishing Rod:";
				num2 = 14;
				break;
			case 13:
				text = "Weapons";
				num2 = -1;
				break;
			case 14:
				text = "Club:";
				num2 = 9;
				break;
			case 15:
				text = "Sword:";
				num2 = 1;
				break;
			case 16:
				text = "Polearm:";
				num2 = 2;
				break;
			case 17:
				text = "Bow:";
				num2 = 3;
				break;
			case 18:
				text = "LQ Arrows:";
				num2 = 5;
				break;
			case 19:
				text = "HQ Arrows:";
				num2 = 4;
				break;
			case 20:
				text = "Fire Arrows:";
				num2 = 6;
				break;
			case 21:
				text = "Crossbow:";
				num2 = -99;
				break;
			case 22:
				text = "Bolts:";
				num2 = -99;
				break;
			case 23:
				text = "Armor";
				num2 = -1;
				break;
			case 24:
				text = "Light Helm:";
				num2 = 20;
				break;
			case 25:
				text = "Heavy Helm:";
				num2 = 21;
				break;
			case 26:
				text = "Shield:";
				num2 = 26;
				break;
			case 27:
				text = "Light Chest:";
				num2 = 23;
				break;
			case 28:
				text = "Heavy Chest:";
				num2 = 24;
				break;
			case 29:
				text = "Light Boots:";
				num2 = 22;
				break;
			case 30:
				text = "Heavy Boots:";
				num2 = 25;
				break;
			}
			switch (num2)
			{
			case -1:
				GUI.Box(new Rect(0f, 1 + num * 24, 300f, 24f), string.Empty, guiMgr.boxStyle);
				guiMgr.DrawTextLeftWhite(new Rect(2f, 2 + num * 24, 140f, 24f), text);
				num++;
				continue;
			case -99:
				continue;
			}
			if (entity.inventory.requested.ContainsKey(num2))
			{
				guiMgr.DrawTextLeftWhite(new Rect(2f, 2 + num * 24, 140f, 24f), text);
				guiMgr.DrawTextCenteredWhite(new Rect(154f, 4 + num * 24, 30f, 24f), entity.inventory.requested[num2].ToString());
			}
			else
			{
				guiMgr.DrawTextLeftBlack(new Rect(2f, 2 + num * 24, 140f, 24f), text);
				guiMgr.DrawTextCenteredBlack(new Rect(154f, 4 + num * 24, 30f, 24f), "0");
			}
			if (GUI.Button(new Rect(132f, 2 + num * 24, 20f, 20f), string.Empty, guiMgr.minusButtonStyle))
			{
				guiMgr.RemoveSpare(entity, num2);
			}
			if (GUI.Button(new Rect(184f, 2 + num * 24, 20f, 20f), string.Empty, guiMgr.plusButtonStyle))
			{
				guiMgr.AddSpare(entity, num2);
			}
			num++;
		}
		GUI.EndScrollView();
	}

	private bool DrawCarryText(Rect location, string text, bool selected)
	{
		if (selected)
		{
			GUI.Box(location, string.Empty, guiMgr.boxStyle);
		}
		bool result = GUI.Button(location, string.Empty, guiMgr.blankButtonStyle);
		location.x += 4f;
		location.width -= 8f;
		if (selected)
		{
			guiMgr.DrawTextLeftWhite(location, text);
		}
		else
		{
			guiMgr.DrawTextLeftBlack(location, text);
		}
		return result;
	}

	private void DrawCarryButtons(Vector2 location, int listID)
	{
		Rect location2 = new Rect(location.x, location.y, 78f, 28f);
		guiMgr.DrawWindow(location2, string.Empty, hideBG: false, hideTitle: true);
		if (entity.inventory.requested.ContainsKey(listID))
		{
			guiMgr.DrawTextCenteredWhite(new Rect(location2.x + 4f + 20f, location2.y + 2f, 30f, 24f), entity.inventory.requested[listID].ToString());
		}
		else
		{
			guiMgr.DrawTextCenteredBlack(new Rect(location2.x + 4f + 20f, location2.y + 2f, 30f, 24f), "0");
		}
		if (GUI.Button(new Rect(location2.x + 4f, location2.y + 2f, 20f, 20f), string.Empty, guiMgr.minusButtonStyle))
		{
			guiMgr.RemoveSpare(entity, listID);
		}
		if (GUI.Button(new Rect(location2.x + 4f + 50f, location2.y + 2f, 20f, 20f), string.Empty, guiMgr.plusButtonStyle))
		{
			guiMgr.AddSpare(entity, listID);
		}
	}

	public void UnitRename()
	{
		Rect location = new Rect(Screen.width / 2 - 160, 150f, 320f, 120f);
		guiMgr.DrawWindow(location, "Rename Settler", hideBG: false);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		GUI.Box(new Rect(location.xMin + 20f, location.yMin + 42f, location.width - 40f, 24f), string.Empty, guiMgr.boxStyle);
		tempName = guiMgr.DrawTextFieldCenteredWhite("Name", new Rect(location.xMin + 16f, location.yMin + 42f, location.width - 32f, 24f), tempName, 20);
		if (guiMgr.DrawButton(new Rect(location.xMin + 24f, location.yMin + 80f, 100f, 28f), "Confirm"))
		{
			if (!tempName.Contains("\\") && !tempName.Contains("/") && !tempName.Contains(":") && !tempName.Contains("?") && !tempName.Contains("*") && !tempName.Contains("\"") && !tempName.Contains("'") && !tempName.Contains("<") && !tempName.Contains(">") && !tempName.Contains("|") && !AManager<UnitManager>.getInstance().CheckDuplicateName(tempName))
			{
				entity.unitName = tempName;
			}
			rename = false;
		}
		if (guiMgr.DrawButton(new Rect(location.xMax - 24f - 100f, location.yMin + 80f, 100f, 28f), "Cancel"))
		{
			rename = false;
		}
	}

	public void ShowAdventurerInventory()
	{
		int storageIndex = guiMgr.adventureStorage.GetComponent<BuildStructure>().storageIndex;
		APlayableEntity firstPersonUnit = guiMgr.controllerObj.GetComponent<ControlPlayer>().firstPersonUnit;
		Rect rect = new Rect(Screen.width / 2 - 234, 140f, 468f, 240f);
		if (firstPersonUnit == null)
		{
			guiMgr.adventureStorage = null;
			return;
		}
		if (!AManager<Options>.getInstance().toggleOptions[10])
		{
			GUI.Box(rect, string.Empty, guiMgr.boxBGStyle);
		}
		GUI.Box(rect, firstPersonUnit.unitName + " ( Adventurer ) Equipment", guiMgr.windowStyle);
		if (storageIndex == 6 || storageIndex == 99)
		{
			if (GUI.Button(new Rect(rect.xMin + 162f, rect.yMin + 50f, 264f, 24f), string.Empty, guiMgr.buttonStyle))
			{
				inventorySlot = 1;
			}
			if (GUI.Button(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f, 264f, 24f), string.Empty, guiMgr.buttonStyle))
			{
				inventorySlot = 2;
			}
		}
		else
		{
			GUI.Box(new Rect(rect.xMin + 162f, rect.yMin + 50f, 264f, 24f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f, 264f, 24f), string.Empty, guiMgr.boxStyle);
		}
		if (storageIndex == 7 || storageIndex == 99)
		{
			if (GUI.Button(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.buttonStyle))
			{
				inventorySlot = 3;
			}
			if (GUI.Button(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.buttonStyle))
			{
				inventorySlot = 4;
			}
			if (GUI.Button(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.buttonStyle))
			{
				inventorySlot = 5;
			}
		}
		else
		{
			GUI.Box(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.boxStyle);
			GUI.Box(new Rect(rect.xMin + 162f, rect.yMin + 50f + 32f + 32f + 32f + 32f, 264f, 24f), string.Empty, guiMgr.boxStyle);
		}
		GUI.Label(new Rect(rect.xMin + 56f, rect.yMin + 54f, 300f, 24f), "Main Hand", guiMgr.textStyle);
		GUI.Label(new Rect(rect.xMin + 56f, rect.yMin + 54f + 32f, 300f, 24f), "Off Hand", guiMgr.textStyle);
		GUI.Label(new Rect(rect.xMin + 56f, rect.yMin + 54f + 32f + 32f, 300f, 24f), "Helmet", guiMgr.textStyle);
		GUI.Label(new Rect(rect.xMin + 56f, rect.yMin + 54f + 32f + 32f + 32f, 300f, 24f), "Chestpiece", guiMgr.textStyle);
		GUI.Label(new Rect(rect.xMin + 56f, rect.yMin + 54f + 32f + 32f + 32f + 32f, 300f, 24f), "Boots", guiMgr.textStyle);
		GUI.DrawTexture(new Rect(rect.xMin + 36f, rect.yMin + 36f, 14f, 200f), guiMgr.equipIcons);
		if (firstPersonUnit.weaponR != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 164f, rect.yMin + 44f, 64f, 64f), firstPersonUnit.weaponR.icon);
			if (firstPersonUnit.weaponR.name.Contains("Arrow"))
			{
				GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f, 240f, 20f), firstPersonUnit.weaponR.name + "  (" + firstPersonUnit.faction.storage[firstPersonUnit.weaponR] + ")", guiMgr.textStyle);
			}
			else
			{
				GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f, 240f, 20f), firstPersonUnit.weaponR.name, guiMgr.textStyle);
			}
		}
		if (firstPersonUnit.weaponL != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 164f, rect.yMin + 44f + 32f, 64f, 64f), firstPersonUnit.weaponL.icon);
			GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f + 32f, 240f, 20f), firstPersonUnit.weaponL.name, guiMgr.textStyle);
		}
		if (firstPersonUnit.armorHelm != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 164f, rect.yMin + 44f + 32f + 32f, 64f, 64f), firstPersonUnit.armorHelm.icon);
			GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f + 32f + 32f, 240f, 20f), firstPersonUnit.armorHelm.name, guiMgr.textStyle);
		}
		if (firstPersonUnit.armorChest != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 164f, rect.yMin + 44f + 32f + 32f + 32f, 64f, 64f), firstPersonUnit.armorChest.icon);
			GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f + 32f + 32f + 32f, 240f, 20f), firstPersonUnit.armorChest.name, guiMgr.textStyle);
		}
		if (firstPersonUnit.armorBoots != null)
		{
			GUI.DrawTexture(new Rect(rect.xMin + 164f, rect.yMin + 44f + 32f + 32f + 32f + 32f, 64f, 64f), firstPersonUnit.armorBoots.icon);
			GUI.Label(new Rect(rect.xMin + 206f, rect.yMin + 54f + 32f + 32f + 32f + 32f, 240f, 20f), firstPersonUnit.armorBoots.name, guiMgr.textStyle);
		}
		if (inventorySlot > 0)
		{
			InventorySlotPrefs(rect, firstPersonUnit);
		}
	}

	public void OpenWindow(APlayableEntity entity)
	{
		_UnitListWasOpen = guiMgr.unitList.isOpen();
		guiMgr.unitList.CloseWindow();
		this.entity = entity;
		// stale config.sav files carry the old top-left corner default (2,40);
		// re-centre it so the window never opens in the corner like the corner
		// reports showed. Dragged positions are kept (the original persists them).
		if (windowRect.x <= 2.01f && windowRect.y <= 40.01f)
		{
			windowRect = new Rect((Screen.width - windowRect.width) * 0.5f, 40f, windowRect.width, windowRect.height);
		}
	}

	public void OpenWindow(APlayableEntity entity, EntityWindow screen)
	{
		OpenWindow(entity);
		entityMenu = screen;
	}

	public void CloseWindow()
	{
		entity = null;
		if (_UnitListWasOpen)
		{
			guiMgr.unitList.OpenWindow();
		}
	}

	public bool isOpen()
	{
		return entity != null;
	}

	public bool isOpen(EntityWindow screen)
	{
		if (!isOpen())
		{
			return false;
		}
		if (entityMenu != screen)
		{
			return false;
		}
		return true;
	}

	public bool isOpen(APlayableEntity entity)
	{
		if (!isOpen())
		{
			return false;
		}
		if (this.entity != entity)
		{
			return false;
		}
		return true;
	}

	public bool isOpen(APlayableEntity entity, EntityWindow screen)
	{
		return isOpen(entity) && isOpen(screen);
	}
}
