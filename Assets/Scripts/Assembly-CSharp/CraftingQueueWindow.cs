using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

public class CraftingQueueWindow : MonoBehaviour
{
	public Vector2 scrollPosition;

	private int totalQueue;

	private int quePosY;

	private GUIManager guiMgr;

	public int queuePosIndex;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		queuePosIndex = -1;
	}

	public void DrawQueueMenu(int menuPos, int menuSize)
	{
		float num = Mathf.Min(Mathf.Floor((float)(Screen.height / 24) * 0.45f) * 24f + 8f, Mathf.Max(58, 34 + totalQueue * 24));
		Rect rect = new Rect(menuPos, 6f, menuSize, num);
		Rect position = new Rect(rect.xMin + 6f, rect.yMin + 28f, 220f, num - 32f);
		Rect viewRect = new Rect(0f, 0f, 198f, totalQueue * 24);
		if (rect.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(rect, string.Empty, hideBG: false);
		float num2 = rect.width - 16f;
		if (viewRect.height > num - 32f)
		{
			num2 -= 22f;
		}
		scrollPosition = GUI.BeginScrollView(position, scrollPosition, viewRect);
		int num3 = 0;
		quePosY = 0;
		for (int i = 0; i < AManager<CraftingManager>.getInstance().craftingQue.Count; i++)
		{
			bool flag = false;
			WorkCraftResource workCraftResource = AManager<CraftingManager>.getInstance().craftingQue[i];
			if (GUI.Button(new Rect(0f, 3 + num3 * 24, num2 + 2f, 24f), string.Empty, guiMgr.blankButtonStyle))
			{
				if (queuePosIndex == i)
				{
					queuePosIndex = -1;
				}
				else
				{
					queuePosIndex = i;
				}
			}
			int num4 = 0;
			for (; i < AManager<CraftingManager>.getInstance().craftingQue.Count; i++)
			{
				if (i == queuePosIndex)
				{
					GUI.Box(new Rect(0f, 3 + num3 * 24, num2 + 2f, 24f), string.Empty, guiMgr.selectedBoxStyle);
					quePosY = num3;
					flag = true;
				}
				num4 += AManager<CraftingManager>.getInstance().craftingQue[i].recipe.amountCrafted;
				if (i + 1 < AManager<CraftingManager>.getInstance().craftingQue.Count && workCraftResource.resource.index != AManager<CraftingManager>.getInstance().craftingQue[i + 1].resource.index)
				{
					break;
				}
			}
			if (workCraftResource.unit != null)
			{
				GUIManager gUIManager = guiMgr;
				Rect positionRect = new Rect(0f, 4 + num3 * 24, num2, 22f);
				float? workPercent = workCraftResource.unit.workPercent;
				gUIManager.DrawProgressBar(positionRect, (!workPercent.HasValue) ? 0f : workPercent.Value, showBG: true);
				flag = true;
			}
			string text = workCraftResource.resource.name;
			if (num4 > 1)
			{
				text = text + " x" + num4;
			}
			if (flag)
			{
				guiMgr.DrawTextLeftWhite(new Rect(4f, 4 + num3 * 24, num2, 24f), text);
			}
			else
			{
				guiMgr.DrawTextLeftBlack(new Rect(4f, 4 + num3 * 24, num2, 24f), text);
			}
			GUI.color = Color.white;
			num3++;
		}
		totalQueue = num3;
		GUI.EndScrollView();
		if (AManager<CraftingManager>.getInstance().craftingQue.Count == 0)
		{
			guiMgr.DrawTextCenteredBlack(new Rect(rect.x + 4f, rect.y + 32f, rect.width - 8f, 24f), "Empty");
		}
		if (GUI.Button(new Rect(menuPos, 6f, menuSize, 28f), string.Empty, guiMgr.menuButtonStyle2))
		{
			GetComponent<MainMenus>().queueOpen = false;
			queuePosIndex = -1;
			return;
		}
		guiMgr.DrawTextCenteredWhite(new Rect(menuPos, 9f, menuSize, 28f), "Queue");
		if (queuePosIndex != -1)
		{
			RenderControls(rect);
		}
	}

	private void RenderControls(Rect window)
	{
		float num = window.width - 4f;
		if (GetComponent<MainMenus>().resourcesOpen)
		{
			num = -134f;
		}
		CraftingManager instance = AManager<CraftingManager>.getInstance();
		Rect location = new Rect(window.x + num, window.yMin + 28f + (float)(quePosY * 20) - scrollPosition.y, 140f, 148f);
		if (location.yMin < window.yMin + 28f || location.yMin > window.yMax - 4f)
		{
			return;
		}
		guiMgr.DrawWindow(location, string.Empty, hideBG: false, hideTitle: true);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		if (guiMgr.DrawButton(new Rect(location.xMin + 2f, location.yMin + 2f, location.width - 4f, 26f), "Move Up"))
		{
			int num2 = queuePosIndex;
			int num3 = 0;
			int length = 1;
			int index = instance.craftingQue[num2].resource.index;
			while (num2 != 0)
			{
				if (instance.craftingQue[--num2].resource.index != index)
				{
					num2++;
					break;
				}
			}
			if (!Input.GetKey(KeyCode.LeftShift))
			{
				int index2 = instance.craftingQue[num2].resource.index;
				int num4 = num2;
				while (++num4 < instance.craftingQue.Count && instance.craftingQue[num4].resource.index == index2)
				{
				}
				length = num4 - num2;
			}
			if (num2 > 0)
			{
				num3 = num2 - 1;
				int index3 = instance.craftingQue[num3].resource.index;
				while (num3 != 0)
				{
					if (instance.craftingQue[--num3].resource.index != index3)
					{
						num3++;
						break;
					}
				}
			}
			instance.craftingQue.Shift(num2, num3, length);
			queuePosIndex = num3;
		}
		if (guiMgr.DrawButton(new Rect(location.xMin + 2f, location.yMin + 2f + 28f, location.width - 4f, 26f), "Move Down"))
		{
			int num5 = queuePosIndex;
			int num6 = 0;
			int num7 = 1;
			int index4 = instance.craftingQue[num5].resource.index;
			while (num5 != 0)
			{
				if (instance.craftingQue[--num5].resource.index != index4)
				{
					num5++;
					break;
				}
			}
			int index5 = instance.craftingQue[num5].resource.index;
			int num8 = num5;
			while (++num8 < instance.craftingQue.Count && instance.craftingQue[num8].resource.index == index5)
			{
			}
			num7 = num8 - num5;
			num6 = num5 + num7;
			if (num6 >= instance.craftingQue.Count)
			{
				num6 = instance.craftingQue.Count - 1;
			}
			int index6 = instance.craftingQue[num6].resource.index;
			while (++num6 < instance.craftingQue.Count && instance.craftingQue[num6].resource.index == index6)
			{
			}
			if (Input.GetKey(KeyCode.LeftShift))
			{
				num7 = 1;
			}
			num6 -= num7;
			instance.craftingQue.Shift(num5, num6, num7);
			queuePosIndex = num6;
		}
		if (guiMgr.DrawButton(new Rect(location.xMin + 2f, location.yMin + 2f + 28f + 28f, location.width - 4f, 26f), "Move To Top"))
		{
			int num9 = queuePosIndex;
			int length2 = 1;
			int index7 = instance.craftingQue[num9].resource.index;
			while (num9 != 0)
			{
				if (instance.craftingQue[--num9].resource.index != index7)
				{
					num9++;
					break;
				}
			}
			if (!Input.GetKey(KeyCode.LeftShift))
			{
				int index8 = instance.craftingQue[num9].resource.index;
				int num10 = num9;
				while (++num10 < instance.craftingQue.Count && instance.craftingQue[num10].resource.index == index8)
				{
				}
				length2 = num10 - num9;
			}
			instance.craftingQue.Shift(num9, 0, length2);
			queuePosIndex = 0;
		}
		if (guiMgr.DrawButton(new Rect(location.xMin + 2f, location.yMin + 2f + 28f + 28f + 28f, location.width - 4f, 26f), "Select"))
		{
			GetComponent<MainMenus>().resourcesOpen = true;
			GetComponent<ResourcesMenu>().selectedResource = instance.craftingQue[queuePosIndex].resource;
		}
		if (!guiMgr.DrawButton(new Rect(location.xMin + 2f, location.yMin + 2f + 28f + 28f + 28f + 28f, location.width - 4f, 26f), "Remove"))
		{
			return;
		}
		int num11 = queuePosIndex;
		int count = 1;
		int index9 = instance.craftingQue[num11].resource.index;
		while (num11 != 0)
		{
			if (instance.craftingQue[--num11].resource.index != index9)
			{
				num11++;
				break;
			}
		}
		if (!Input.GetKey(KeyCode.LeftShift))
		{
			int index10 = instance.craftingQue[num11].resource.index;
			int num12 = num11;
			while (++num12 < instance.craftingQue.Count)
			{
				if (instance.craftingQue[num12 - 1].resource.index != index10)
				{
					num12--;
					break;
				}
			}
			count = num12 - num11;
		}
		instance.craftingQue.RemoveRange(num11, count);
		if (queuePosIndex >= instance.craftingQue.Count)
		{
			queuePosIndex = -1;
		}
	}

	public void CheckCancelHotkey()
	{
		if (AManager<Options>.getInstance().GetCancelKey())
		{
			if (queuePosIndex == -1)
			{
				GetComponent<MainMenus>().queueOpen = false;
			}
			else
			{
				queuePosIndex = -1;
			}
			Input.ResetInputAxes();
		}
	}
}
