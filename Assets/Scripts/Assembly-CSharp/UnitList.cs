using System;
using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone;
using Timber_and_Stone.Profession.Human;
using UnityEngine;

public class UnitList : MonoBehaviour
{
	public enum SortType
	{
		NONE,
		NAME,
		PROFESSION
	}

	public Rect windowRect;

	public Rect windowViewRect;

	private GUIManager guiMgr;

	private UnitManager unitMgr;

	private ControlPlayer controller;

	private Vector2? lastPivot;

	private Vector2 scrollPosition;

	private Vector2 horizontalScrollPosition;

	public Type professionSort;

	public SortType sortType;

	private bool reverseSort;

	private Dictionary<Type, string> professionList = new Dictionary<Type, string>();

	private float intendedWindowWidth = 1095f;

	private bool _open;

	public void Start()
	{
		guiMgr = AManager<GUIManager>.getInstance();
		unitMgr = AManager<UnitManager>.getInstance();
		controller = guiMgr.controllerObj.GetComponent<ControlPlayer>();
		windowRect = new Rect(0f, 0f, intendedWindowWidth, 430f);
		windowViewRect = new Rect(0f, 0f, intendedWindowWidth, 385f);
		professionList.Add(typeof(Archer), "Archer");
		professionList.Add(typeof(Blacksmith), "Blacksmith");
		professionList.Add(typeof(Builder), "Builder");
		professionList.Add(typeof(Carpenter), "Carpenter");
		professionList.Add(typeof(Engineer), "Engineer");
		professionList.Add(typeof(Farmer), "Farmer");
		professionList.Add(typeof(Fisherman), "Fisherman");
		professionList.Add(typeof(Forager), "Forager");
		professionList.Add(typeof(Herder), "Herder");
		professionList.Add(typeof(Infantry), "Infantry");
		professionList.Add(typeof(Miner), "Miner");
		professionList.Add(typeof(StoneMason), "Stone Mason");
		professionList.Add(typeof(Tailor), "Tailor");
		professionList.Add(typeof(Trader), "Trader");
		professionList.Add(typeof(WoodChopper), "Wood Chopper");
		scrollPosition = Vector2.zero;
		horizontalScrollPosition = Vector2.zero;
	}

	public void Update()
	{
		if (isOpen() && AManager<Options>.getInstance().GetCancelKey())
		{
			CloseWindow();
		}
		if (isOpen() && AManager<Options>.getInstance().GetMenuKey())
		{
			CloseWindow();
		}
	}

	public void OnGUI()
	{
		if (guiMgr.inGame && isOpen())
		{
			windowRect.width = Mathf.Min(intendedWindowWidth, Screen.width - 4);
			windowRect = GUI.Window(10, windowRect, RenderWindow, string.Empty, guiMgr.hiddenButtonStyle);
			GUI.FocusWindow(10);
			windowRect.x = Mathf.Clamp(windowRect.x, 2f, (float)Screen.width - windowRect.width - 2f);
			windowRect.y = Mathf.Clamp(windowRect.y, 40f, (float)Screen.height - windowRect.height - 2f);
		}
	}

	private void Rotate(Vector2 pivot)
	{
		lastPivot = pivot;
		GUIUtility.RotateAroundPivot(-45f, pivot);
	}

	private void EndRotate()
	{
		Vector2? vector = lastPivot;
		if (vector.HasValue)
		{
			Vector2? vector2 = lastPivot;
			GUIUtility.RotateAroundPivot(45f, vector2.Value);
			lastPivot = null;
		}
	}

	public void RenderWindow(int windowID)
	{
		float num = 25f;
		float num2 = 9f;
		Rect location = new Rect(0f, 0f, windowRect.width, windowRect.height);
		if (location.Contains(Event.current.mousePosition))
		{
			guiMgr.mouseInGUI = true;
		}
		guiMgr.DrawWindow(location, "Unit List", hideBG: false);
		if (GUI.Button(new Rect(location.xMax - 24f, location.yMin + 4f, 20f, 20f), string.Empty, guiMgr.closeWindowButtonStyle))
		{
			CloseWindow();
			return;
		}
		GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 24f));
		if (windowRect.width < intendedWindowWidth)
		{
			Rect position = new Rect(windowRect.x, windowRect.y - 25f, windowRect.width - num2, windowRect.height - num);
			horizontalScrollPosition = GUI.BeginScrollView(position, horizontalScrollPosition, windowViewRect, alwaysShowHorizontal: true, alwaysShowVertical: false);
		}
		float num3 = 245f;
		float num4 = 55f;
		if (windowRect.width >= intendedWindowWidth)
		{
			num4 += 22f;
		}
		APlayableEntity[] array = (from unit in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>()
			where unit.isAlive()
			select unit).ToArray();
		SortUnits(array);
		Rect location2 = new Rect(-80f, 40f, 200f, 20f);
		AManager<GUIManager>.getInstance().DrawTextRightWhite(location2, "Unit count:");
		location2 = new Rect(130f, 40f, 100f, 20f);
		AManager<GUIManager>.getInstance().DrawTextLeftWhite(location2, array.Length.ToString());
		Rect rect = new Rect(0f + num3 - 45f, 0f + num4, 165f, 20f);
		Rotate(new Vector2(rect.xMin + rect.width / 2f, rect.yMin + rect.height / 2f));
		Rect location3 = new Rect(rect.x, rect.y + 27f, 165f, 2f);
		guiMgr.DrawLineBlack(location3);
		EndRotate();
		Rect rect2 = new Rect(7f, 0f + num4 + 50f, 225f, 25f);
		if (GUI.Button(rect2, string.Empty, guiMgr.hiddenButtonStyle))
		{
			if (sortType == SortType.NAME)
			{
				reverseSort = !reverseSort;
			}
			else
			{
				sortType = SortType.NAME;
				professionSort = null;
			}
		}
		guiMgr.DrawTextCenteredWhite(rect2, "Unit Name");
		foreach (KeyValuePair<Type, string> profession2 in professionList)
		{
			Rect rect3 = new Rect(0f + num3, 0f + num4, 165f, 25f);
			Rotate(new Vector2(rect3.xMin + rect3.width / 2f, rect3.yMin + rect3.height / 2f));
			guiMgr.DrawTextLeftWhite(rect3, profession2.Value);
			if (GUI.Button(rect3, string.Empty, guiMgr.hiddenButtonStyle))
			{
				if (sortType == SortType.PROFESSION && professionSort == profession2.Key)
				{
					reverseSort = !reverseSort;
				}
				else
				{
					sortType = SortType.PROFESSION;
					professionSort = profession2.Key;
				}
			}
			Rect location4 = new Rect(rect3.x, rect3.y + 27f, 165f, 2f);
			guiMgr.DrawLineBlack(location4);
			EndRotate();
			num3 += 45f;
		}
		guiMgr.DrawLineBlack(new Rect(num2, num4 + 80f, windowViewRect.width - num - num2, 2f));
		num3 = 2f;
		num4 = 143f;
		if (windowRect.width >= intendedWindowWidth)
		{
			num4 += 22f;
		}
		Rect position2 = new Rect(num3, num4 - 6f, windowViewRect.width - num3 - 5f, windowViewRect.height - num4 + 6f);
		if (windowRect.width >= intendedWindowWidth)
		{
			position2.height += 37f;
		}
		Rect viewRect = new Rect(num3, num4, windowViewRect.width - num3 - num, array.Length * 32);
		scrollPosition = GUI.BeginScrollView(position2, scrollPosition, viewRect);
		num4 += 5f;
		foreach (APlayableEntity aPlayableEntity in array)
		{
			if (!aPlayableEntity.isAlive())
			{
				continue;
			}
			num3 = 2f;
			Rect location5 = new Rect(0f + num3, 0f + num4, 225f, 25f);
			guiMgr.DrawTextRightWhite(location5, aPlayableEntity.unitName);
			guiMgr.DrawLineBlack(new Rect(num3 + 5f, num4 + 25f, viewRect.width - 5f, 2f));
			num3 += 236f;
			guiMgr.DrawLineBlack(new Rect(num3, num4 - 8f, 2f, 34f));
			foreach (KeyValuePair<Type, string> profession3 in professionList)
			{
				Rect rect4 = new Rect(num3, num4, 45f, 32f);
				Rect position3 = rect4;
				position3.y -= 5f;
				AProfession profession = aPlayableEntity.getProfession(profession3.Key);
				if (aPlayableEntity.getProfession() == profession)
				{
					GUI.Box(position3, string.Empty, guiMgr.hiddenButtonStyle);
				}
				else
				{
					GUI.Box(position3, string.Empty);
				}
				if (GUI.Button(position3, string.Empty, guiMgr.hiddenButtonStyle))
				{
					aPlayableEntity.SetProfession(profession3.Key);
				}
				if (profession == null)
				{
					guiMgr.DrawTextCenteredWhite(rect4, "0");
				}
				else
				{
					guiMgr.DrawTextCenteredWhite(rect4, profession.getLevel().ToString());
				}
				num3 += 45f;
				guiMgr.DrawLineBlack(new Rect(num3 - 2f, num4 - 8f, 2f, 34f));
			}
			num3 += 10f;
			Rect location6 = new Rect(num3, num4, 75f, 25f);
			Rect position4 = new Rect(num3, num4 - 5f, 75f, 25f);
			guiMgr.DrawTextLeftWhite(location6, "Jump");
			if (GUI.Button(position4, string.Empty, guiMgr.hiddenButtonStyle))
			{
				controller.GetComponent<ControlPlayer>().MoveToPosition(aPlayableEntity.transform.position);
				controller.GetComponent<ControlPlayer>().SelectObject(aPlayableEntity.transform, openSettlerWindow: false);
				CloseWindow();
			}
			num4 += 32f;
		}
		GUI.EndScrollView();
		if (windowRect.width < intendedWindowWidth)
		{
			GUI.EndScrollView();
		}
	}

	private APlayableEntity[] SortUnits(APlayableEntity[] sortedUnits)
	{
		switch (sortType)
		{
		case SortType.NAME:
			Array.Sort(sortedUnits, (APlayableEntity U1, APlayableEntity U2) => U1.unitName.CompareTo(U2.unitName));
			if (reverseSort)
			{
				Array.Reverse(sortedUnits);
			}
			break;
		case SortType.PROFESSION:
			Array.Sort(sortedUnits, delegate(APlayableEntity U1, APlayableEntity U2)
			{
				AProfession profession = U1.getProfession(professionSort);
				AProfession profession2 = U2.getProfession(professionSort);
				if (profession == null && profession2 == null)
				{
					return 0;
				}
				if (profession == null)
				{
					return -1;
				}
				if (profession2 == null)
				{
					return 1;
				}
				int num = profession.getLevel().CompareTo(profession2.getLevel());
				if (num == 0)
				{
					AProfession profession3 = U1.getProfession();
					AProfession profession4 = U2.getProfession();
					if (profession3 == profession && profession4 == profession2)
					{
						return 0;
					}
					if (profession3 == profession)
					{
						return 1;
					}
					if (profession4 == profession2)
					{
						return -1;
					}
				}
				return num;
			});
			if (!reverseSort)
			{
				Array.Reverse(sortedUnits);
			}
			break;
		}
		return sortedUnits;
	}

	public void OpenWindow()
	{
		if (guiMgr.settlerWindow.isOpen())
		{
			guiMgr.settlerWindow.CloseWindow();
		}
		_open = true;
	}

	public void CloseWindow()
	{
		_open = false;
	}

	public bool isOpen()
	{
		return _open;
	}

	public void ToggleWindow()
	{
		if (isOpen())
		{
			CloseWindow();
		}
		else
		{
			OpenWindow();
		}
	}
}
