using UnityEngine;

public static class GUIAnimalEntity
{
	public static void DrawGUI(AAnimalEntity unit)
	{
		if (unit == null)
		{
			return;
		}
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(unit.transform.position);
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 246f, 70f);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		if (!unit.isAlive())
		{
			UnitManager instance2 = AManager<UnitManager>.getInstance();
			instance.DrawWindow(location, unit.unitName + " - Dead", hideBG: false);
			bool flag = instance2.disposePool.disposeList.Contains(unit);
			bool toggle = flag;
			instance.DrawCheckBox(new Rect(location.xMin + 6f, location.yMax - 36f, location.width - 12f, 28f), "Dispose of Corpse", ref toggle);
			if (toggle && !flag)
			{
				instance2.disposePool.disposeList.Add(unit);
			}
			if (!toggle && flag)
			{
				instance2.disposePool.disposeList.Remove(unit);
			}
		}
		else if (unit.faction == AManager<WorldManager>.getInstance().PlayerFaction)
		{
			instance.DrawWindow(location, unit.unitName + " - Domesticated", hideBG: false);
			instance.DrawCheckBox(new Rect(location.x + 8f, location.yMax - 34f, location.width - 8f, 22f), "Slaughter " + unit.unitName + ".", ref unit.slaughter);
		}
		else
		{
			instance.DrawWindow(location, unit.unitName + " - Wild", hideBG: false);
			instance.DrawCheckBox(new Rect(location.x + 8f, location.yMax - 34f, location.width - 8f, 22f), "Domesticate " + unit.unitName + ".", ref unit.domesticate);
		}
	}
}
