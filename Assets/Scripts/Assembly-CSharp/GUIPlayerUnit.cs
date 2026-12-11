using Timber_and_Stone.Tasks;
using UnityEngine;

public static class GUIPlayerUnit
{
	private static int _frame;

	public static void DrawGUI(ALivingEntity unit)
	{
		if (unit == null)
		{
			return;
		}
		APlayableEntity aPlayableEntity = unit as APlayableEntity;
		if (aPlayableEntity == null)
		{
			return;
		}
		GUIManager instance = AManager<GUIManager>.getInstance();
		if (aPlayableEntity.isAlive())
		{
			float? workPercent = aPlayableEntity.workPercent;
			if (workPercent.HasValue)
			{
				Vector3 vector = Camera.main.WorldToViewportPoint(aPlayableEntity.transform.position + new Vector3(0f, 0.6f, 0f));
				if ((double)vector.z >= 1.5 || (double)vector.z <= 11.0)
				{
					instance.DrawProgressBar(new Rect((float)Screen.width * vector.x - 40f, (float)Screen.height - (float)Screen.height * vector.y, 80f, 16f), aPlayableEntity.workPercent.Value, showBG: true);
				}
				if (aPlayableEntity is HumanEntity && aPlayableEntity.peekTaskStack() is WorkCraftResource)
				{
					Resource resource = (aPlayableEntity.peekTaskStack() as WorkCraftResource).resource;
					GUI.DrawTexture(new Rect((float)Screen.width * vector.x + 46f, (float)Screen.height - (float)Screen.height * vector.y - 8f, 32f, 32f), resource.icon);
				}
			}
			instance.EntityFrameGUI(aPlayableEntity);
			return;
		}
		Vector3 vector2 = Camera.main.WorldToViewportPoint(unit.transform.position);
		UnitManager instance2 = AManager<UnitManager>.getInstance();
		Rect location = new Rect((float)Screen.width * vector2.x + 20f, (float)Screen.height - (float)Screen.height * vector2.y, 280f, 106f);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		instance.DrawWindow(location, unit.unitName, hideBG: false);
		bool flag = instance2.disposePool.disposeList.Contains(unit);
		bool toggle = flag;
		instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 32f, location.width - 16f, 28f), "Dispose of Corpse", ref toggle);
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
		instance.DrawCheckBox(new Rect(location.xMin + 8f, location.yMin + 32f + 32f, location.width - 16f, 28f), "Gather Resources", ref toggle2);
		if (toggle2 && !flag2)
		{
			instance2.lootPool.lootList.Add(unit);
		}
		if (!toggle2 && flag2)
		{
			instance2.lootPool.lootList.Remove(unit);
		}
	}

	public static void Select(ALivingEntity unit)
	{
		ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (component.selectedObject is APlayableEntity && _frame == Time.renderedFrameCount)
		{
			AManager<GUIManager>.getInstance().settlerWindow.OpenWindow((APlayableEntity)component.selectedObject);
		}
		if (component.tempSelectedModel != null)
		{
			Object.DestroyImmediate(component.tempSelectedModel.gameObject);
		}
		component.tempSelectedModel = null;
		component.tempSelectedModel = Object.Instantiate(unit.getModel(), new Vector3(5000f, 5000f, 5000f), Quaternion.identity) as Transform;
		component.tempSelectedModel.GetComponent<Animation>().CrossFade("walk");
		Transform[] componentsInChildren = component.tempSelectedModel.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.layer = 13;
			if (transform.GetComponent<Renderer>() != null && transform.name != "FIRE")
			{
				transform.GetComponent<Renderer>().castShadows = false;
				transform.GetComponent<Renderer>().receiveShadows = false;
				transform.GetComponent<Renderer>().material = component.tempModelMaterial;
			}
		}
	}

	public static void Deselect()
	{
		ControlPlayer component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		if (component.selectedObject is APlayableEntity)
		{
			if (AManager<GUIManager>.getInstance().settlerWindow.isOpen((APlayableEntity)component.selectedObject))
			{
				_frame = Time.renderedFrameCount;
			}
			if (AManager<GUIManager>.getInstance().settlerWindow.isOpen())
			{
				AManager<GUIManager>.getInstance().settlerWindow.CloseWindow();
			}
		}
		if (component.tempSelectedModel != null)
		{
			Object.DestroyImmediate(component.tempSelectedModel.gameObject);
		}
		component.tempSelectedModel = null;
	}
}
