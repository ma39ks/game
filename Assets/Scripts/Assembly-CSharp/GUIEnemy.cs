using UnityEngine;

public static class GUIEnemy
{
	public static void DrawGUI(ALivingEntity unit)
	{
		if (unit == null)
		{
			return;
		}
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(unit.transform.position);
		if (!unit.isAlive())
		{
			UnitManager instance2 = AManager<UnitManager>.getInstance();
			Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 280f, 106f);
			if (location.Contains(Event.current.mousePosition))
			{
				AManager<GUIManager>.getInstance().mouseInGUI = true;
			}
			instance.DrawWindow(location, unit.unitName, hideBG: false);
			bool flag = instance2.disposePool.disposeList.Contains(unit);
			bool toggle = flag;
			instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 32f, location.width - 16f, 28f), "Dispose of Corpse.", ref toggle);
			if (toggle && !flag)
			{
				instance2.disposePool.disposeList.Add(unit);
			}
			if (!toggle && flag)
			{
				instance2.disposePool.disposeList.Remove(unit);
			}
			bool flag2 = instance2.lootPool.lootList.Contains(unit);
			bool toggle2 = flag2;
			instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 32f + 32f, location.width - 16f, 28f), "Gather Resources.", ref toggle2);
			if (toggle2 && !flag2)
			{
				instance2.lootPool.lootList.Add(unit);
			}
			if (!toggle2 && flag2)
			{
				instance2.lootPool.lootList.Remove(unit);
			}
		}
		else
		{
			if (!unit.isSpotted())
			{
				return;
			}
			Rect location2 = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 280f, 108f);
			if (location2.Contains(Event.current.mousePosition))
			{
				AManager<GUIManager>.getInstance().mouseInGUI = true;
			}
			instance.DrawWindow(location2, unit.unitName, hideBG: false);
			instance.DrawTextCenteredBlack(new Rect(location2.xMin + 8f, location2.yMin + 28f, location2.width - 16f, 48f), unit.unitName + " appears to be " + GetHealthString(unit) + ".");
			if (AManager<UnitManager>.getInstance().priorityEnemies.Contains(unit.transform))
			{
				if (instance.DrawButton(new Rect(location2.xMin + 20f, location2.yMax - 34f, location2.width - 40f, 28f), "Cancel Charge"))
				{
					AManager<UnitManager>.getInstance().RemovePriorityEnemy(unit.transform);
					AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
				}
			}
			else if (instance.DrawButton(new Rect(location2.xMin + 20f, location2.yMax - 34f, location2.width - 40f, 28f), "Charge this Enemy!"))
			{
				AManager<UnitManager>.getInstance().AddPriorityEnemy(unit.transform);
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			}
		}
	}

	public static string GetHealthString(ALivingEntity unit)
	{
		float num = unit.hitpoints / unit.maxHP;
		if (num <= 0f)
		{
			return "dead";
		}
		if (num <= 0.2f)
		{
			return "near death";
		}
		if (num <= 0.5f)
		{
			return "severely wounded";
		}
		if (num <= 0.8f)
		{
			return "injured";
		}
		return "in good health";
	}
}
