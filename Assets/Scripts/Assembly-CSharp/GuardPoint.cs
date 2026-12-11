using System.Collections.Generic;
using Timber_and_Stone;
using Timber_and_Stone.Tasks;
using UnityEngine;

public class GuardPoint : MonoBehaviour, IGUIWindow
{
	public Coordinate coordinate;

	public List<Coordinate> radiusCoords = new List<Coordinate>();

	public int radius;

	public bool allowInfantry = true;

	public bool allowArchers = true;

	public List<Vector3> newVertices = new List<Vector3>();

	public List<int> newTriangles = new List<int>();

	public bool canPlace;

	public bool placed;

	public List<WorkGuardPosition> work { get; private set; }

	public int maxGuards
	{
		get
		{
			return work.Count;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			while (value > work.Count)
			{
				work.Add(new WorkGuardPosition(null, this));
			}
			while (work.Count > value)
			{
				WorkGuardPosition workGuardPosition = work[work.Count - 1];
				if (workGuardPosition.unit != null)
				{
					workGuardPosition.unit.interruptTask();
				}
				work.RemoveAt(work.Count - 1);
			}
		}
	}

	private void Awake()
	{
		work = new List<WorkGuardPosition>();
		maxGuards = 1;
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
		Coordinate coordinate = Coordinate.FromWorld(base.transform.position + new Vector3(0.1f, 0f, 0.1f));
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coordinate.chunk, coordinate.block)).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(coordinate.chunk, coordinate.block) + Vector3i.up).properties.getID();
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
		else if (AManager<DesignManager>.getInstance().isBlockDesignatedForWork(coordinate) || AManager<DesignManager>.getInstance().isBlockDesignatedForWork(coordinate + new Vector3i(0, 1, 0)))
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

	public void RenderBlue()
	{
		base.transform.FindChild("HIGHLIGHT").GetComponent<Renderer>().material = AManager<DesignManager>.getInstance().highlightTextureBlue;
	}

	public void RenderRed()
	{
		base.transform.FindChild("HIGHLIGHT").GetComponent<Renderer>().material = AManager<DesignManager>.getInstance().highlightTextureRed;
	}

	public void UpdateRadiusMesh()
	{
		placed = true;
		int num = maxGuards;
		work.Clear();
		for (int i = 0; i < num; i++)
		{
			work.Add(new WorkGuardPosition(null, this));
		}
		Transform transform = base.transform.FindChild("CHUNKMESH");
		transform.GetComponent<MeshFilter>().mesh.Clear();
		Mesh sharedMesh = transform.GetComponent<MeshFilter>().sharedMesh;
		newVertices.Clear();
		newTriangles.Clear();
		Vector3 vector = base.transform.position + new Vector3(0.1f, 0f, 0.1f);
		radiusCoords.Clear();
		for (int j = -radius; j <= radius; j++)
		{
			int num2 = Mathf.Abs(j) - radius;
			for (int num3 = radius - Mathf.Abs(j); num3 >= num2; num3--)
			{
				radiusCoords.Add(Coordinate.FromChunkBlock(coordinate.chunk, coordinate.block + new Vector3(j, 0f, num3)));
			}
		}
		List<Coordinate> list = new List<Coordinate>();
		for (int k = 0; k < radiusCoords.Count; k++)
		{
			int iD = AManager<ChunkManager>.getInstance().GetBlock(radiusCoords[k]).properties.getID();
			int iD2 = AManager<ChunkManager>.getInstance().GetBlock(radiusCoords[k] + new Vector3i(0, 1, 0)).properties.getID();
			int iD3 = AManager<ChunkManager>.getInstance().GetBlock(radiusCoords[k] + new Vector3i(0, 2, 0)).properties.getID();
			int iD4 = AManager<ChunkManager>.getInstance().GetBlock(radiusCoords[k] + new Vector3i(0, -1, 0)).properties.getID();
			switch (iD)
			{
			case 62:
			case 64:
			case 98:
				list.Add(radiusCoords[k]);
				continue;
			case 0:
				if (iD4 != 0)
				{
					radiusCoords[k] = Coordinate.FromChunkBlock(radiusCoords[k].chunk + Vector3.down, radiusCoords[k].block);
					break;
				}
				list.Add(radiusCoords[k]);
				continue;
			}
			if (iD2 != 0)
			{
				if (iD3 == 0)
				{
					radiusCoords[k] = Coordinate.FromChunkBlock(radiusCoords[k].chunk + Vector3.up, radiusCoords[k].block);
				}
				else
				{
					list.Add(radiusCoords[k]);
				}
			}
		}
		foreach (Coordinate item in list)
		{
			radiusCoords.Remove(item);
		}
		foreach (Coordinate radiusCoord in radiusCoords)
		{
			CreateVoxelMesh(radiusCoord.world - vector, top: true, front: true, back: true, left: true, right: true);
		}
		sharedMesh.vertices = newVertices.ToArray();
		sharedMesh.triangles = newTriangles.ToArray();
		sharedMesh.RecalculateNormals();
		sharedMesh.RecalculateBounds();
	}

	public void CreateVoxelMesh(Vector3 position, bool top, bool front, bool back, bool left, bool right)
	{
		if (top)
		{
			Vector3 item = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item2 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item3 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item4 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			newVertices.Add(item);
			newVertices.Add(item2);
			newVertices.Add(item3);
			newVertices.Add(item4);
			int count = newVertices.Count;
			newTriangles.Add(count - 4);
			newTriangles.Add(count - 3);
			newTriangles.Add(count - 2);
			newTriangles.Add(count - 2);
			newTriangles.Add(count - 1);
			newTriangles.Add(count - 4);
		}
		if (front)
		{
			Vector3 item5 = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item6 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			Vector3 item7 = new Vector3(-0.01f, -0.01f, -0.01f) + position;
			Vector3 item8 = new Vector3(0.21f, -0.01f, -0.01f) + position;
			newVertices.Add(item7);
			newVertices.Add(item5);
			newVertices.Add(item6);
			newVertices.Add(item8);
			int count2 = newVertices.Count;
			newTriangles.Add(count2 - 4);
			newTriangles.Add(count2 - 3);
			newTriangles.Add(count2 - 2);
			newTriangles.Add(count2 - 2);
			newTriangles.Add(count2 - 1);
			newTriangles.Add(count2 - 4);
		}
		if (back)
		{
			Vector3 item9 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item10 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item11 = new Vector3(-0.01f, -0.01f, 0.21f) + position;
			Vector3 item12 = new Vector3(0.21f, -0.01f, 0.21f) + position;
			newVertices.Add(item12);
			newVertices.Add(item10);
			newVertices.Add(item9);
			newVertices.Add(item11);
			int count3 = newVertices.Count;
			newTriangles.Add(count3 - 4);
			newTriangles.Add(count3 - 3);
			newTriangles.Add(count3 - 2);
			newTriangles.Add(count3 - 2);
			newTriangles.Add(count3 - 1);
			newTriangles.Add(count3 - 4);
		}
		if (left)
		{
			Vector3 item13 = new Vector3(-0.01f, 0.21f, -0.01f) + position;
			Vector3 item14 = new Vector3(-0.01f, 0.21f, 0.21f) + position;
			Vector3 item15 = new Vector3(-0.01f, -0.01f, -0.01f) + position;
			Vector3 item16 = new Vector3(-0.01f, -0.01f, 0.21f) + position;
			newVertices.Add(item16);
			newVertices.Add(item14);
			newVertices.Add(item13);
			newVertices.Add(item15);
			int count4 = newVertices.Count;
			newTriangles.Add(count4 - 4);
			newTriangles.Add(count4 - 3);
			newTriangles.Add(count4 - 2);
			newTriangles.Add(count4 - 2);
			newTriangles.Add(count4 - 1);
			newTriangles.Add(count4 - 4);
		}
		if (right)
		{
			Vector3 item17 = new Vector3(0.21f, 0.21f, 0.21f) + position;
			Vector3 item18 = new Vector3(0.21f, 0.21f, -0.01f) + position;
			Vector3 item19 = new Vector3(0.21f, -0.01f, 0.21f) + position;
			Vector3 item20 = new Vector3(0.21f, -0.01f, -0.01f) + position;
			newVertices.Add(item20);
			newVertices.Add(item18);
			newVertices.Add(item17);
			newVertices.Add(item19);
			int count5 = newVertices.Count;
			newTriangles.Add(count5 - 4);
			newTriangles.Add(count5 - 3);
			newTriangles.Add(count5 - 2);
			newTriangles.Add(count5 - 2);
			newTriangles.Add(count5 - 1);
			newTriangles.Add(count5 - 4);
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
		Rect location = new Rect((float)Screen.width * vector.x + 20f, (float)Screen.height - (float)Screen.height * vector.y, 320f, 120f);
		instance.DrawWindow(location, "Guard Position", hideBG: false);
		if (location.Contains(Event.current.mousePosition))
		{
			AManager<GUIManager>.getInstance().mouseInGUI = true;
		}
		if (GUI.Button(new Rect(location.xMin + 76f, location.yMin + 33f, 18f, 18f), string.Empty, instance.minusButtonStyle))
		{
			radius = Mathf.Max(0, radius - 1);
			UpdateRadiusMesh();
			maxGuards = Mathf.Min(maxGuards + 1, (int)Mathf.Max((float)radius / 0.55f, 1f));
		}
		if (GUI.Button(new Rect(location.xMin + 120f, location.yMin + 33f, 18f, 18f), string.Empty, instance.plusButtonStyle))
		{
			radius = Mathf.Min(radius + 1, 5);
			UpdateRadiusMesh();
		}
		instance.DrawTextLeftBlack(new Rect(location.xMin + 16f, location.yMin + 34f, 100f, 22f), "Size:");
		instance.DrawTextCenteredWhite(new Rect(location.xMin + 100f, location.yMin + 34f, 18f, 22f), radius.ToString());
		if (GUI.Button(new Rect(location.xMin + 244f, location.yMin + 33f, 18f, 18f), string.Empty, instance.minusButtonStyle))
		{
			maxGuards = Mathf.Max(1, maxGuards - 1);
		}
		if (GUI.Button(new Rect(location.xMin + 288f, location.yMin + 33f, 18f, 18f), string.Empty, instance.plusButtonStyle))
		{
			maxGuards = Mathf.Min(maxGuards + 1, (int)Mathf.Max((float)radius / 0.55f, 1f));
		}
		instance.DrawTextLeftBlack(new Rect(location.xMin + 158f, location.yMin + 34f, 100f, 22f), "Guards:");
		instance.DrawTextCenteredWhite(new Rect(location.xMin + 268f, location.yMin + 34f, 18f, 22f), maxGuards.ToString());
		instance.DrawCheckBox(new Rect(location.xMin + 40f, location.yMin + 58f, 120f, 22f), "Infantry", ref allowInfantry);
		instance.DrawCheckBox(new Rect(location.xMin + 180f, location.yMin + 58f, 120f, 22f), "Archers", ref allowArchers);
		if (!instance.DrawButton(new Rect(location.xMin + 24f, location.yMax - 34f, location.width - 48f, 28f), "Remove"))
		{
			return;
		}
		AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().selectedObject = null;
		AManager<DesignManager>.getInstance().guardPositions.Remove(this);
		foreach (WorkGuardPosition item in work)
		{
			if (item.unit != null)
			{
				item.unit.interruptTask();
			}
		}
		Object.Destroy(base.gameObject);
	}

	public void Select()
	{
	}

	public void Deselect()
	{
	}
}
