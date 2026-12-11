using System.Collections.Generic;
using Timber_and_Stone;
using UnityEngine;

public class RoadDesignation : ADesignation, IGUIWindow
{
	public List<Coordinate> edgeCoordinates;

	public List<Coordinate> hallCoordinates;

	public void Awake()
	{
		edgeCoordinates = new List<Coordinate>();
	}

	public void RemoveRoad()
	{
		for (int i = 0; i < coordinates.Count; i++)
		{
			Vector3 vector = coordinates[i].chunk;
			Vector3 vector2 = coordinates[i].block;
			AManager<ChunkManager>.getInstance().chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[(int)vector2.x, (int)vector2.y, (int)vector2.z].isRoad = false;
		}
		foreach (Coordinate edgeCoordinate in edgeCoordinates)
		{
			AManager<DesignManager>.getInstance().edgeRoads.Remove(edgeCoordinate);
		}
		AManager<DesignManager>.getInstance().ParseAllRoads();
		Object.Destroy(base.gameObject);
	}

	public void UpdateWorldRoads()
	{
		for (int i = 0; i < coordinates.Count; i++)
		{
			if (coordinates[i].chunk.x == 0 && coordinates[i].block.x == 0)
			{
				edgeCoordinates.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoads.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoadWest = true;
			}
			if (coordinates[i].chunk.x == AManager<ChunkManager>.getInstance().worldSize.x - 1 && coordinates[i].block.x == 31)
			{
				edgeCoordinates.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoads.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoadEast = true;
			}
			if (coordinates[i].chunk.z == 0 && coordinates[i].block.z == 0)
			{
				edgeCoordinates.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoads.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoadSouth = true;
			}
			if (coordinates[i].chunk.z == AManager<ChunkManager>.getInstance().worldSize.z - 1 && coordinates[i].block.z == 31)
			{
				edgeCoordinates.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoads.Add(coordinates[i]);
				AManager<DesignManager>.getInstance().edgeRoadNorth = true;
			}
		}
	}

	public string GetRoadSaveLine()
	{
		string empty = string.Empty;
		string text = empty;
		empty = text + base.transform.position.x + "/" + base.transform.position.y + "/" + base.transform.position.z + "/";
		text = empty;
		empty = text + base.transform.localScale.x + "/" + base.transform.localScale.y + "/" + base.transform.localScale.z + "/";
		text = empty;
		empty = text + string.Empty + coordinates.Count + "/";
		string text2 = string.Empty;
		for (int i = 0; i < coordinates.Count; i++)
		{
			text = empty;
			empty = text + string.Empty + coordinates[i].block.x + "," + coordinates[i].block.y + "," + coordinates[i].block.z + "/";
			text = text2;
			text2 = text + string.Empty + coordinates[i].chunk.x + "," + coordinates[i].chunk.y + "," + coordinates[i].chunk.z + "/";
		}
		return empty + text2;
	}

	public void LoadRoadSaveLine(string line)
	{
		string[] array = line.Split("/"[0]);
		base.transform.position = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
		base.transform.localScale = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
		int num = int.Parse(array[6]);
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < num; i++)
		{
			string[] array2 = array[7 + i].Split(","[0]);
			list.Add(new Vector3(int.Parse(array2[0]), int.Parse(array2[1]), int.Parse(array2[2])));
		}
		for (int j = 0; j < num; j++)
		{
			string[] array3 = array[7 + num + j].Split(","[0]);
			coordinates.Add(Coordinate.FromChunkBlock(new Vector3(int.Parse(array3[0]), int.Parse(array3[1]), int.Parse(array3[2])), list[j]));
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
		Rect position = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 300f, 80f);
		if (position.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		if (!AManager<Options>.getInstance().toggleOptions[10])
		{
			GUI.Box(position, string.Empty, AManager<GUIManager>.getInstance().boxBGStyle);
		}
		GUI.Box(position, "Road Designation", AManager<GUIManager>.getInstance().windowStyle);
		if (GUI.Button(new Rect(position.xMin + 56f, position.yMin + 36f, 184f, 28f), string.Empty, AManager<GUIManager>.getInstance().buttonStyle))
		{
			RemoveRoad();
			AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		}
		GUI.Label(new Rect(position.xMin + 56f, position.yMin + 36f, 184f, 28f), "Remove This Road", AManager<GUIManager>.getInstance().centeredTextStyle);
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}
}
