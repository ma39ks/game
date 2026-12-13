using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class ResourcesMenu : MonoBehaviour
{
	public Vector2 scrollPosition;

	public Resource selectedResource;

	public int selectedRecipeIndex;

	private GUIManager guiMgr;

	private bool menuSeeds;

	private bool menuRaw;

	private bool menuProcessed;

	private bool menuTools;

	private bool menuWeapons;

	private bool menuArmor;

	private Rect resourceRect;

	private int innerWindowHeight;

	private int adjustAmountCurrentQueue;

	private float? deferTimeoutCurrentQueue;

	private string shownAmountInCurrentQueue;

	private CraftingRecipe deferRecipeCurrentQueue;

	public bool openOnLeft { get; private set; }

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		resourceRect = new Rect(0f, 0f, 436f, 160f);
	}

	public void DrawResourcesMenu(int menuPos, int menuSize)
	{
		float num = Mathf.Floor((float)(Screen.height / 32) * 0.5f) * 32f;
		if (innerWindowHeight < 9)
		{
			num = 230f;
		}
		Rect rect = new Rect(menuPos, 6f, menuSize, num);
		if (rect.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(rect, string.Empty, hideBG: false);
		Rect position = new Rect(menuPos, 38f, menuSize - 6, num - 38f);
		Rect viewRect = new Rect(0f, 0f, 200f, innerWindowHeight * 32);
		float num2 = rect.width - 12f;
		if (viewRect.height > num - 36f)
		{
			num2 -= 24f;
		}
		scrollPosition = GUI.BeginScrollView(position, scrollPosition, viewRect);
		int num3 = 0;
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 192f, 28f), "Seeds");
		num3++;
		if (menuSeeds)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuSeeds = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuSeeds = false;
			}
			for (int i = 0; i < guiMgr.indexesFarmingMats.Count; i++)
			{
				Resource resource = Resource.FromID(guiMgr.indexesFarmingMats[i]);
				if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
				{
					selectedResource = resource;
					selectedRecipeIndex = 0;
					deferTimeoutCurrentQueue = null;
				}
				if (selectedResource == resource)
				{
					GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
					guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource.name);
					guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource]));
				}
				else
				{
					guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource.name);
					guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource]));
				}
				GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource.icon);
				num3++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuSeeds = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuSeeds = true;
			}
		}
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 192f, 28f), "Raw Materials");
		num3++;
		if (menuRaw)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuRaw = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuRaw = false;
			}
			for (int j = 0; j < guiMgr.rawMatsSortType.Length; j++)
			{
				Resource resource2 = Resource.FromID(guiMgr.rawMatsSortType[j]);
				if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
				{
					selectedResource = resource2;
					deferTimeoutCurrentQueue = null;
					selectedRecipeIndex = 0;
				}
				if (selectedResource == resource2)
				{
					GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
					guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource2.name);
					guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource2]));
				}
				else
				{
					guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource2.name);
					guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource2]));
				}
				GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource2.icon);
				num3++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuRaw = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuRaw = true;
			}
		}
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 240f, 28f), "Processed Materials");
		num3++;
		if (menuProcessed)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuProcessed = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuProcessed = false;
			}
			for (int k = 0; k < guiMgr.indexesProcessedMats.Count; k++)
			{
				Resource resource3 = Resource.FromID(guiMgr.indexesProcessedMats[k]);
				if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
				{
					selectedRecipeIndex = 0;
					deferTimeoutCurrentQueue = null;
					selectedResource = resource3;
				}
				if (selectedResource == resource3)
				{
					GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
					guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource3.name);
					guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource3]));
				}
				else
				{
					guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource3.name);
					guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource3]));
				}
				GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource3.icon);
				num3++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuProcessed = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuProcessed = true;
			}
		}
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 192f, 28f), "Hand Tools");
		num3++;
		if (menuTools)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuTools = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuTools = false;
			}
			for (int l = 0; l < guiMgr.toolsSortType.Length; l++)
			{
				Resource resource4 = Resource.FromID(guiMgr.toolsSortType[l]);
				if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
				{
					selectedRecipeIndex = 0;
					deferTimeoutCurrentQueue = null;
					selectedResource = resource4;
				}
				if (selectedResource == resource4)
				{
					GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
					guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource4.name);
					guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource4]));
				}
				else
				{
					guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource4.name);
					guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource4]));
				}
				GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource4.icon);
				num3++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuTools = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuTools = true;
			}
		}
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 192f, 28f), "Weapons");
		num3++;
		if (menuWeapons)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuWeapons = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuWeapons = false;
			}
			for (int m = 0; m < guiMgr.weaponsSortType.Length; m++)
			{
				Resource resource5 = Resource.FromID(guiMgr.weaponsSortType[m]);
				if (m <= 0 || !(resource5.name == Resource.FromID(guiMgr.weaponsSortType[m - 1]).name))
				{
					if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
					{
						selectedResource = resource5;
					}
					if (selectedResource == resource5)
					{
						GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
						guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource5.name);
						guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource5]));
					}
					else
					{
						guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource5.name);
						guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource5]));
					}
					GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource5.icon);
					num3++;
				}
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuWeapons = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuWeapons = true;
			}
		}
		GUI.Box(new Rect(8f, num3 * 32, num2, 28f), string.Empty, guiMgr.boxStyle);
		guiMgr.DrawTextLeftWhite(new Rect(42f, 4 + num3 * 32, 192f, 28f), "Armor");
		num3++;
		if (menuArmor)
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.minimizeButtonStyle))
			{
				menuArmor = false;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuArmor = false;
			}
			for (int n = 0; n < guiMgr.armorSortType.Length; n++)
			{
				Resource resource6 = Resource.FromID(guiMgr.armorSortType[n]);
				if (GUI.Button(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.blankButtonStyle))
				{
					selectedResource = resource6;
				}
				if (selectedResource == resource6)
				{
					GUI.Box(new Rect(8f, 1 + num3 * 32, 272f, 30f), string.Empty, guiMgr.selectedBoxStyle);
					guiMgr.DrawTextLeftWhite(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource6.name);
					guiMgr.DrawTextRightWhite(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource6]));
				}
				else
				{
					guiMgr.DrawTextLeftBlack(new Rect(48f, 4 + num3 * 32, 200f, 24f), resource6.name);
					guiMgr.DrawTextRightBlack(new Rect(rect.width - 150f, 4 + num3 * 32, 116f, 24f), Utility.FormatNumberPostfix(guiMgr.storage[resource6]));
				}
				GUI.DrawTexture(new Rect(12f, num3 * 32, 32f, 32f), resource6.icon);
				num3++;
			}
		}
		else
		{
			if (GUI.Button(new Rect(12f, 5 + (num3 - 1) * 32, 20f, 20f), string.Empty, guiMgr.maximizeButtonStyle))
			{
				menuArmor = true;
			}
			if (GUI.Button(new Rect(8f, (num3 - 1) * 32, num2, 28f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				menuArmor = true;
			}
		}
		innerWindowHeight = num3;
		GUI.EndScrollView();
		if (selectedResource != null)
		{
			DrawResource(rect);
		}
		if (GUI.Button(new Rect(menuPos, 6f, menuSize, 28f), string.Empty, guiMgr.menuButtonStyle2))
		{
			GetComponent<MainMenus>().resourcesOpen = false;
			selectedResource = null;
			deferTimeoutCurrentQueue = null;
			selectedRecipeIndex = 0;
		}
		else
		{
			guiMgr.DrawTextCenteredWhite(new Rect(menuPos, 9f, menuSize, 28f), "Resources");
		}
	}

	private void deferAdjustmentCurrentQueue(int adjustment, CraftingRecipe recipe)
	{
		if (adjustment != adjustAmountCurrentQueue || recipe != deferRecipeCurrentQueue)
		{
			deferRecipeCurrentQueue = recipe;
			adjustAmountCurrentQueue = adjustment;
			deferTimeoutCurrentQueue = Time.realtimeSinceStartup + 1f;
		}
		float? num = deferTimeoutCurrentQueue;
		if (num.HasValue && num.Value > Time.realtimeSinceStartup)
		{
			return;
		}
		deferTimeoutCurrentQueue = null;
		if (adjustment > 0)
		{
			int num2 = Mathf.CeilToInt((float)adjustment / (float)deferRecipeCurrentQueue.amountCrafted);
			for (int i = 0; i < num2; i++)
			{
				AManager<CraftingManager>.getInstance().AddCraft(deferRecipeCurrentQueue);
			}
		}
		else
		{
			if (adjustment >= 0)
			{
				return;
			}
			int num3 = Mathf.FloorToInt(Mathf.Abs(adjustment) / deferRecipeCurrentQueue.amountCrafted);
			for (int j = 0; j < num3; j++)
			{
				int num4 = -1;
				for (int k = 0; k < AManager<CraftingManager>.getInstance().craftingQue.Count; k++)
				{
					WorkCraftResource workCraftResource = AManager<CraftingManager>.getInstance().craftingQue[k];
					if (workCraftResource.resource == selectedResource && workCraftResource.recipe == deferRecipeCurrentQueue)
					{
						num4 = k;
					}
				}
				if (num4 != -1)
				{
					AManager<CraftingManager>.getInstance().craftingQue.RemoveRange(num4, 1);
				}
			}
		}
	}

	public void DrawResource(Rect windowRect)
	{
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		Rect rect2 = new Rect(0f, 0f, 0f, 0f);
		float left = windowRect.xMax;
		if (windowRect.xMax + 356f > (float)Screen.width)
		{
			GetComponent<MainMenus>().queueOpen = false;
			left = windowRect.x - 356f;
			openOnLeft = true;
		}
		else
		{
			openOnLeft = false;
		}
		string text = string.Empty + selectedResource.mass + " Mass";
		switch (selectedResource.storageIndex)
		{
		case 1:
			text += " (Food)";
			break;
		case 2:
			text += " (Wood)";
			break;
		case 3:
			text += " (Masonry)";
			break;
		case 4:
			text += " (Metals)";
			break;
		case 5:
			text += " (Wheat)";
			break;
		case 6:
			text += " (Tools)";
			break;
		case 7:
			text += " (Weapons)";
			break;
		case 8:
			text += " (Armor)";
			break;
		case 9:
			text += " (Treasure)";
			break;
		case 10:
			text += " (Misc.)";
			break;
		}
		bool toggle;
		if (!(selectedResource is CraftableResource))
		{
			rect.height = 160f;
			rect2 = new Rect(left, windowRect.y + 50f, 356f, rect.height);
			guiMgr.DrawWindow(rect2, string.Empty, hideBG: false);
			if (rect2.Contains(Event.current.mousePosition))
			{
				guiMgr.mouseInGUI = true;
			}
			if (GUI.Button(new Rect(rect2.xMax - 26f, rect2.yMin + 4f, 20f, 20f), string.Empty, guiMgr.closeWindowButtonStyle))
			{
				selectedResource = null;
				selectedRecipeIndex = 0;
				deferTimeoutCurrentQueue = null;
				return;
			}
			guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 8f, rect2.yMin + 4f, 368f, 32f), selectedResource.name);
			GUI.Box(new Rect(rect2.xMin + 10f, rect2.yMin + 38f, rect2.width - 20f, 82f), string.Empty, guiMgr.boxStyle);
			guiMgr.DrawTextCenteredWhite(new Rect(rect2.xMin + 12f, rect2.yMin + 40f, rect2.width - 24f, 82f), selectedResource.description);
			if (GUI.Button(new Rect(rect2.xMin + 10f, rect2.yMax - 27f, 100f, 24f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				if (guiMgr.watchedResources.Contains(selectedResource.index))
				{
					guiMgr.watchedResources.Remove(selectedResource.index);
				}
				else
				{
					guiMgr.watchedResources.Add(selectedResource.index);
					guiMgr.watchedResources.Sort();
				}
			}
			toggle = guiMgr.watchedResources.Contains(selectedResource.index);
			guiMgr.DrawCheckBox(new Rect(rect2.xMin + 10f, rect2.yMax - 27f, 100f, 24f), "Track", ref toggle);
			if (GUI.Button(new Rect(rect2.xMin + 150f, rect2.yMax - 27f, 100f, 24f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				if (AManager<ResourceManager>.getInstance().buyList.Contains(selectedResource))
				{
					AManager<ResourceManager>.getInstance().buyList.Remove(selectedResource);
				}
				else
				{
					AManager<ResourceManager>.getInstance().buyList.Add(selectedResource);
				}
			}
			toggle = AManager<ResourceManager>.getInstance().buyList.Contains(selectedResource);
			guiMgr.DrawCheckBox(new Rect(rect2.xMin + 150f, rect2.yMax - 27f, 100f, 24f), "Buy", ref toggle);
			if (GUI.Button(new Rect(rect2.xMin + 286f, rect2.yMax - 27f, 100f, 24f), string.Empty, guiMgr.hiddenButtonStyle))
			{
				if (AManager<ResourceManager>.getInstance().sellList.Contains(selectedResource))
				{
					AManager<ResourceManager>.getInstance().sellList.Remove(selectedResource);
				}
				else
				{
					AManager<ResourceManager>.getInstance().sellList.Add(selectedResource);
				}
			}
			toggle = AManager<ResourceManager>.getInstance().sellList.Contains(selectedResource);
			guiMgr.DrawCheckBox(new Rect(rect2.xMin + 286f, rect2.yMax - 27f, 100f, 24f), "Sell", ref toggle);
			guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f + 24f, 300f, 24f), text);
			return;
		}
		rect.height = 344f;
		rect2 = new Rect(left, windowRect.y + 50f, 356f, rect.height);
		guiMgr.DrawWindow(rect2, string.Empty, hideBG: false);
		if (rect2.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		if (GUI.Button(new Rect(rect2.xMax - 26f, rect2.yMin + 4f, 20f, 20f), string.Empty, guiMgr.closeWindowButtonStyle))
		{
			selectedResource = null;
			selectedRecipeIndex = 0;
			deferTimeoutCurrentQueue = null;
			return;
		}
		guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 8f, rect2.yMin + 4f, 368f, 32f), selectedResource.name);
		GUI.Box(new Rect(rect2.xMin + 10f, rect2.yMin + 38f, rect2.width - 20f, 82f), string.Empty, guiMgr.boxStyle);
		if (selectedResource is Armor)
		{
			Armor armor = (Armor)selectedResource;
			string text2 = string.Empty;
			switch (armor.armorType)
			{
			case EArmorType.HELMET:
				text2 = "Helmet";
				break;
			case EArmorType.CHEST:
				text2 = "Chest";
				break;
			case EArmorType.BOOTS:
				text2 = "Legs";
				break;
			case EArmorType.SHIELD:
				text2 = "Shield";
				break;
			}
			if (armor.blockChance == 0f)
			{
				text2 = ((!armor.heavy) ? (text2 + " (Light)") : (text2 + " (Heavy)"));
			}
			guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f, 200f, 24f), text2);
			if (armor.damageReduction != 0f)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f, 300f, 24f), string.Empty + armor.damageReduction * 100f + "% Damage Protection");
			}
			else
			{
				float? speedMod = armor.speedMod;
				if (speedMod.HasValue)
				{
					float? speedMod2 = armor.speedMod;
					if (speedMod2.HasValue && speedMod2.Value >= 1f)
					{
						guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f, 300f, 24f), string.Empty + Mathf.Floor((armor.speedMod.Value - 1f) * 100f) + "% Speed Increase");
					}
					else
					{
						guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f, 300f, 24f), string.Empty + Mathf.Floor((1f - armor.speedMod.Value) * 100f) + "% Speed Decrease");
					}
				}
				else if (armor.blockChance != 0f)
				{
					guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f, 300f, 24f), string.Empty + armor.blockChance * 100f + "% Block Chance");
				}
			}
		}
		else if (selectedResource is Weapon)
		{
			Weapon weapon = (Weapon)selectedResource;
			if ((float)weapon.damageAdd != 0f)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f, 300f, 24f), string.Empty + weapon.damageAdd + " Damage");
			}
			else if (weapon.range != 0f)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f, 300f, 24f), string.Empty + weapon.range * 5f + " Range");
			}
			if (weapon.criticalChance != 0f)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f, 300f, 24f), string.Empty + weapon.criticalChance * 100f + "% Critical Chance");
			}
		}
		else if (selectedResource is Tool)
		{
			Tool tool = (Tool)selectedResource;
			if (tool.breakable)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f, 300f, 24f), "Breakable");
			}
			else if (tool.criticalChance != 0f)
			{
				guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f, 300f, 24f), string.Empty + tool.criticalChance * 100f + "% Bonus Resources");
			}
		}
		guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 20f, rect2.y + 44f + 24f + 24f, 300f, 24f), text);
		guiMgr.DrawWindow(new Rect(rect2.xMin + 10f, rect2.yMin + 124f, rect2.width - 20f, 184f), string.Empty, hideBG: false);
		CraftableResource craftableResource = (CraftableResource)selectedResource;
		guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 20f, rect2.yMin + 126f, rect2.width - 20f, 24f), "Recipe: (Creates " + craftableResource.craftingRecipies[selectedRecipeIndex].amountCrafted + ")");
		int num = craftableResource.craftingRecipies.Length;
		if (num > 1)
		{
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				if (selectedRecipeIndex == num - num2 - 1)
				{
					guiMgr.DrawButton(new Rect(rect2.xMax - 18f - 24f - (float)(28 * num2), rect2.yMin + 126f, 22f, 24f), string.Empty + (num - num2), selected: true);
					guiMgr.DrawTextCenteredWhite(new Rect(rect2.xMax - 18f - 24f - (float)(28 * num2), rect2.yMin + 128f, 22f, 22f), string.Empty + (num - num2));
				}
				else if (guiMgr.DrawButton(new Rect(rect2.xMax - 18f - 24f - (float)(28 * num2), rect2.yMin + 126f, 22f, 24f), string.Empty + (num - num2)))
				{
					deferTimeoutCurrentQueue = null;
					selectedRecipeIndex = num - num2 - 1;
				}
			}
		}
		GUI.DrawTexture(new Rect(rect2.x + 28f, rect2.y + 162f, 32f, 32f), AManager<AssetManager>.getInstance().GetSkillIconFromProfession(craftableResource.craftingRecipies[selectedRecipeIndex].requiredCrafter));
		guiMgr.TooltipLabel(new Rect(rect2.x + 28f, rect2.y + 162f, 32f, 32f), new GUIContent(string.Empty, "skill tooltip/" + craftableResource.craftingRecipies[selectedRecipeIndex].requiredLevel + "/" + craftableResource.craftingRecipies[selectedRecipeIndex].requiredCrafter));
		guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 28f + 16f, rect2.yMin + 180f, 72f, 28f), "Lv." + craftableResource.craftingRecipies[selectedRecipeIndex].requiredLevel);
		for (int i = 0; i < craftableResource.craftingRecipies[selectedRecipeIndex].requiredResources.Count(); i++)
		{
			GUI.DrawTexture(new Rect(rect2.x + 292f - (float)(i * 48), rect2.y + 162f, 32f, 32f), Resource.FromID(craftableResource.craftingRecipies[selectedRecipeIndex].requiredResources[i].item1).icon);
			guiMgr.TooltipLabel(new Rect(rect2.x + 292f - (float)(i * 48), rect2.y + 162f, 32f, 32f), new GUIContent(string.Empty, "resource tooltip/" + craftableResource.craftingRecipies[selectedRecipeIndex].requiredResources[i].item1));
			guiMgr.DrawTextLeftWhite(new Rect(rect2.x + 292f + 20f - (float)(i * 48), rect2.y + 180f, 32f, 32f), string.Empty + craftableResource.craftingRecipies[selectedRecipeIndex].requiredResources[i].item2);
		}
		string text3 = string.Empty;
		if (craftableResource.craftingRecipies[selectedRecipeIndex].requiredWorkshops == null)
		{
			text3 = "No Workshop";
		}
		else
		{
			for (int j = 0; j < craftableResource.craftingRecipies[selectedRecipeIndex].requiredWorkshops.Length; j++)
			{
				bool flag = false;
				for (int k = 0; k < j; k++)
				{
					if (craftableResource.craftingRecipies[selectedRecipeIndex].requiredWorkshops[j] == craftableResource.craftingRecipies[selectedRecipeIndex].requiredWorkshops[k])
					{
						flag = true;
					}
				}
				if (!flag)
				{
					if (text3 != string.Empty)
					{
						text3 += " & ";
					}
					text3 += craftableResource.craftingRecipies[selectedRecipeIndex].requiredWorkshops[j];
				}
			}
		}
		guiMgr.DrawTextRightBlack(new Rect(rect2.xMin + 8f, rect2.yMin + 210f, 328f, 24f), text3);
		int num3 = 0;
		for (int l = 0; l < AManager<CraftingManager>.getInstance().craftingQue.Count; l++)
		{
			WorkCraftResource workCraftResource = AManager<CraftingManager>.getInstance().craftingQue[l];
			if (workCraftResource.recipe == craftableResource.craftingRecipies[selectedRecipeIndex])
			{
				num3 += craftableResource.craftingRecipies[selectedRecipeIndex].amountCrafted;
			}
		}
		float? num4 = deferTimeoutCurrentQueue;
		if (!num4.HasValue)
		{
			shownAmountInCurrentQueue = num3.ToString();
		}
		shownAmountInCurrentQueue = guiMgr.DrawTextFieldCenteredWhite("inQueue", new Rect(rect2.xMin + 252f, rect2.yMin + 250f, 56f, 24f), shownAmountInCurrentQueue, 4);
		int.TryParse(shownAmountInCurrentQueue, out var result);
		int num5 = result - num3;
		if (num5 != 0)
		{
			deferAdjustmentCurrentQueue(num5, craftableResource.craftingRecipies[selectedRecipeIndex]);
		}
		guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 26f, rect2.yMin + 250f, 300f, 24f), "Currently in queue:");
		if (GUI.Button(new Rect(rect2.xMin + 232f, rect2.yMin + 250f + 2f, 20f, 20f), string.Empty, guiMgr.minusButtonStyle))
		{
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				for (int m = 0; m < 5; m++)
				{
					int num6 = -1;
					for (int n = 0; n < AManager<CraftingManager>.getInstance().craftingQue.Count; n++)
					{
						WorkCraftResource workCraftResource2 = AManager<CraftingManager>.getInstance().craftingQue[n];
						if (workCraftResource2.resource == selectedResource && workCraftResource2.recipe == craftableResource.craftingRecipies[selectedRecipeIndex])
						{
							num6 = n;
						}
					}
					if (num6 != -1)
					{
						AManager<CraftingManager>.getInstance().craftingQue.RemoveRange(num6, 1);
					}
				}
			}
			else
			{
				int num7 = -1;
				for (int num8 = 0; num8 < AManager<CraftingManager>.getInstance().craftingQue.Count; num8++)
				{
					WorkCraftResource workCraftResource3 = AManager<CraftingManager>.getInstance().craftingQue[num8];
					if (workCraftResource3.resource == selectedResource && workCraftResource3.recipe == craftableResource.craftingRecipies[selectedRecipeIndex])
					{
						num7 = num8;
					}
				}
				if (num7 != -1)
				{
					AManager<CraftingManager>.getInstance().craftingQue.RemoveRange(num7, 1);
				}
			}
		}
		if (GUI.Button(new Rect(rect2.xMin + 308f, rect2.yMin + 250f + 2f, 20f, 20f), string.Empty, guiMgr.plusButtonStyle))
		{
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				for (int num9 = 0; num9 < 5; num9++)
				{
					AManager<CraftingManager>.getInstance().AddCraft(craftableResource.craftingRecipies[selectedRecipeIndex]);
				}
			}
			else
			{
				AManager<CraftingManager>.getInstance().AddCraft(craftableResource.craftingRecipies[selectedRecipeIndex]);
			}
		}
		guiMgr.DrawTextLeftWhite(new Rect(rect2.xMin + 26f, rect2.yMin + 276f, rect2.width - 24f - 60f - 16f, 24f), "Maintain in storage:");
		int num10 = 0;
		if (AManager<ResourceManager>.getInstance().maintainInStorage.ContainsKey(craftableResource.craftingRecipies[selectedRecipeIndex]))
		{
			num10 = AManager<ResourceManager>.getInstance().maintainInStorage[craftableResource.craftingRecipies[selectedRecipeIndex]];
		}
		string text4 = num10.ToString();
		text4 = guiMgr.DrawTextFieldCenteredWhite("KeepAmount", new Rect(rect2.xMin + 252f, rect2.yMin + 276f, 56f, 24f), text4, 4);
		int.TryParse(text4, out var result2);
		AManager<ResourceManager>.getInstance().maintainInStorage[craftableResource.craftingRecipies[selectedRecipeIndex]] = result2;
		if (GUI.Button(new Rect(rect2.xMin + 232f, rect2.yMin + 276f + 2f, 20f, 20f), string.Empty, guiMgr.minusButtonStyle) && AManager<ResourceManager>.getInstance().maintainInStorage.ContainsKey(craftableResource.craftingRecipies[selectedRecipeIndex]))
		{
			Dictionary<CraftingRecipe, int> maintainInStorage;
			Dictionary<CraftingRecipe, int> dictionary = (maintainInStorage = AManager<ResourceManager>.getInstance().maintainInStorage);
			CraftingRecipe key;
			CraftingRecipe key2 = (key = craftableResource.craftingRecipies[selectedRecipeIndex]);
			int num11 = maintainInStorage[key];
			dictionary[key2] = num11 - craftableResource.craftingRecipies[selectedRecipeIndex].amountCrafted;
			if (AManager<ResourceManager>.getInstance().maintainInStorage[craftableResource.craftingRecipies[selectedRecipeIndex]] <= 0)
			{
				AManager<ResourceManager>.getInstance().maintainInStorage[craftableResource.craftingRecipies[selectedRecipeIndex]] = 0;
			}
		}
		if (GUI.Button(new Rect(rect2.xMin + 308f, rect2.yMin + 276f + 2f, 20f, 20f), string.Empty, guiMgr.plusButtonStyle))
		{
			if (AManager<ResourceManager>.getInstance().maintainInStorage.ContainsKey(craftableResource.craftingRecipies[selectedRecipeIndex]))
			{
				Dictionary<CraftingRecipe, int> maintainInStorage2;
				Dictionary<CraftingRecipe, int> dictionary2 = (maintainInStorage2 = AManager<ResourceManager>.getInstance().maintainInStorage);
				CraftingRecipe key;
				CraftingRecipe key3 = (key = craftableResource.craftingRecipies[selectedRecipeIndex]);
				int num11 = maintainInStorage2[key];
				dictionary2[key3] = num11 + craftableResource.craftingRecipies[selectedRecipeIndex].amountCrafted;
			}
			else
			{
				AManager<ResourceManager>.getInstance().maintainInStorage.Add(craftableResource.craftingRecipies[selectedRecipeIndex], 1);
			}
		}
		if (GUI.Button(new Rect(rect2.xMin + 10f, rect2.yMax - 27f, 100f, 20f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			if (guiMgr.watchedResources.Contains(selectedResource.index))
			{
				guiMgr.watchedResources.Remove(selectedResource.index);
			}
			else
			{
				guiMgr.watchedResources.Add(selectedResource.index);
			}
		}
		toggle = guiMgr.watchedResources.Contains(selectedResource.index);
		guiMgr.DrawCheckBox(new Rect(rect2.xMin + 10f, rect2.yMax - 27f, 100f, 20f), "Track", ref toggle);
		if (GUI.Button(new Rect(rect2.xMin + 150f, rect2.yMax - 27f, 100f, 24f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			if (AManager<ResourceManager>.getInstance().buyList.Contains(selectedResource))
			{
				AManager<ResourceManager>.getInstance().buyList.Remove(selectedResource);
			}
			else
			{
				AManager<ResourceManager>.getInstance().buyList.Add(selectedResource);
			}
		}
		toggle = AManager<ResourceManager>.getInstance().buyList.Contains(selectedResource);
		guiMgr.DrawCheckBox(new Rect(rect2.xMin + 150f, rect2.yMax - 27f, 100f, 24f), "Buy", ref toggle);
		if (GUI.Button(new Rect(rect2.xMin + 286f, rect2.yMax - 27f, 100f, 24f), string.Empty, guiMgr.hiddenButtonStyle))
		{
			if (AManager<ResourceManager>.getInstance().sellList.Contains(selectedResource))
			{
				AManager<ResourceManager>.getInstance().sellList.Remove(selectedResource);
			}
			else
			{
				AManager<ResourceManager>.getInstance().sellList.Add(selectedResource);
			}
		}
		toggle = AManager<ResourceManager>.getInstance().sellList.Contains(selectedResource);
		guiMgr.DrawCheckBox(new Rect(rect2.xMin + 286f, rect2.yMax - 27f, 100f, 24f), "Sell", ref toggle);
	}

	public void CheckCancelHotkey()
	{
		if (AManager<Options>.getInstance().GetCancelKey())
		{
			if (selectedResource == null)
			{
				GetComponent<MainMenus>().resourcesOpen = false;
			}
			selectedResource = null;
			selectedRecipeIndex = 0;
			deferTimeoutCurrentQueue = null;
			Input.ResetInputAxes();
		}
	}
}
