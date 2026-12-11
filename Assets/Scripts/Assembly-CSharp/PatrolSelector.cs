using Timber_and_Stone;
using UnityEngine;

public class PatrolSelector : MonoBehaviour, IGUIWindow
{
	public bool canPlace;

	public bool placed;

	public Coordinate position;

	public PatrolRoute route;

	public int index;

	public Transform line;

	public void Init(bool blue)
	{
		if (blue)
		{
			RenderBlue();
		}
		base.GetComponent<Animation>().CrossFade("cone");
	}

	public void RenderBlue()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.material = AManager<DesignManager>.getInstance().highlightTextureBlue;
		}
		line.GetComponent<Renderer>().material = AManager<DesignManager>.getInstance().guardTexture;
	}

	public void RenderRed()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			renderer.material = AManager<DesignManager>.getInstance().highlightTextureRed;
		}
	}

	private void Update()
	{
		if (!placed)
		{
			CheckPlacement();
		}
	}

	public void CheckPlacement()
	{
		position = Coordinate.FromWorld(base.transform.position);
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(position.chunk, position.block) + Vector3i.down).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(position.chunk, position.block)).properties.getID();
		if (iD < 1 || iD2 < 0)
		{
			RenderRed();
			canPlace = false;
		}
		else if (iD == 63 || iD == 64)
		{
			RenderRed();
			canPlace = false;
		}
		else if (AManager<DesignManager>.getInstance().isBlockDesignatedForWork(position) || AManager<DesignManager>.getInstance().isBlockDesignatedForWork(position + new Vector3i(0, -1, 0)))
		{
			RenderRed();
			canPlace = false;
		}
		else if (!canPlace)
		{
			RenderBlue();
			canPlace = true;
		}
	}

	private void OnGUI()
	{
		if (placed && line.GetComponent<Renderer>().enabled)
		{
			Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position + new Vector3(0f, 0.7f, 0f));
			AManager<GUIManager>.getInstance().DrawTextCenteredWhite(new Rect((float)Screen.width * vector.x - 15f, (float)Screen.height - (float)Screen.height * vector.y - 15f, 30f, 30f), string.Empty + index);
		}
	}

	public void DrawGUI()
	{
		if (!AManager<DesignationManager>.getInstance().showingDesignations)
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			return;
		}
		GUIManager instance = AManager<GUIManager>.getInstance();
		GUI.skin = instance.skin;
		Vector3 vector = Camera.main.WorldToViewportPoint(base.transform.position);
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 412f, 164f);
		instance.DrawWindow(location, "Patrol Route  (Point " + index + " of " + route.patrolPoints.Count + ")", hideBG: false);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		if (GUI.Button(new Rect(location.xMin + 94f, location.yMin + 33f, 18f, 18f), string.Empty, instance.minusButtonStyle))
		{
			route.maxWorkers = Mathf.Max(1, route.maxWorkers - 1);
		}
		if (GUI.Button(new Rect(location.xMin + 138f, location.yMin + 33f, 18f, 18f), string.Empty, instance.plusButtonStyle))
		{
			route.maxWorkers = Mathf.Min(route.maxWorkers + 1, 8);
		}
		instance.DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 34f, 100f, 22f), "Guards:");
		instance.DrawTextCenteredWhite(new Rect(location.xMin + 118f, location.yMin + 34f, 18f, 22f), route.maxWorkers.ToString());
		instance.DrawCheckBox(new Rect(location.xMin + 178f, location.yMin + 34f, 108f, 22f), "Infantry", ref route.allowInfantry);
		instance.DrawCheckBox(new Rect(location.xMin + 290f, location.yMin + 34f, 108f, 22f), "Archers", ref route.allowArchers);
		bool loop = route.loop;
		instance.DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 34f + 24f, 150f, 22f), "Route Path:");
		if (instance.DrawRadioButton(new Rect(location.xMin + 178f, location.yMin + 34f + 24f, 108f, 22f), "Loop", route.loop))
		{
			route.loop = true;
		}
		if (instance.DrawRadioButton(new Rect(location.xMin + 290f, location.yMin + 34f + 24f, 118f, 22f), "PingPong", !route.loop))
		{
			route.loop = false;
		}
		if (loop != route.loop)
		{
			route.UpdatePaths();
		}
		if (instance.DrawButton(new Rect(location.x + 70f, location.yMax - 64f, 134f, 28f), "Previous"))
		{
			if (index > 1)
			{
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = route.patrolPoints[index - 2].markerObj.GetComponent<MonoBehaviour>();
			}
			else
			{
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = route.patrolPoints[route.patrolPoints.Count - 1].markerObj.GetComponent<MonoBehaviour>();
			}
		}
		if (instance.DrawButton(new Rect(location.x + 208f, location.yMax - 64f, 134f, 28f), "Next"))
		{
			if (index < route.patrolPoints.Count)
			{
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = route.patrolPoints[index].markerObj.GetComponent<MonoBehaviour>();
			}
			else
			{
				AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = route.patrolPoints[0].markerObj.GetComponent<MonoBehaviour>();
			}
		}
		if (instance.DrawButton(new Rect(location.x + 60f, location.yMax - 34f, location.width - 120f, 28f), "Edit Route"))
		{
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().StartDesigning(eDesignType.PATROL);
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().patrolroute = route;
			AManager<DesignationManager>.getInstance().ShowDesignations();
		}
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}
}
