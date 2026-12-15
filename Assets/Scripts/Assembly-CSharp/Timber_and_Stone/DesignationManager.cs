using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone
{

internal class DesignationManager : AManager<DesignationManager>
{
	private sealed class DesignationGroup
	{
		public Dictionary<Vector3i, Color> blocks = new Dictionary<Vector3i, Color>();

		public Mesh mesh = new Mesh();

		~DesignationGroup()
		{
			UnityThreading.Dispatch(delegate
			{
				Object.Destroy(mesh);
			});
		}
	}

	public static readonly Color BuildColor = Color.blue;

	public static readonly Color MineColor = Color.red;

	public static readonly Color RoadColor = Color.cyan;

	public static readonly Color LivestockColor = Color.green;

	public static readonly Color FarmColor = Color.yellow;

	public static readonly Color HallColor = new Color(54f / 85f, 0f, 1f);

	private List<DesignationGroup> designationGroups = new List<DesignationGroup>();

	private HashSet<DesignationGroup> dirtyGroups = new HashSet<DesignationGroup>();

	public bool contextDesignToggle;

	public bool showingDesignations { get; private set; }

	public void Start()
	{
		showingDesignations = false;
	}

	public void LateUpdate()
	{
		if (!showingDesignations)
		{
			return;
		}
		foreach (DesignationGroup dirtyGroup in dirtyGroups)
		{
			if (dirtyGroup.blocks.Count != 0)
			{
				Rebuild(dirtyGroup);
			}
			else
			{
				designationGroups.Remove(dirtyGroup);
			}
		}
		dirtyGroups.Clear();
		foreach (DesignationGroup designationGroup in designationGroups)
		{
			// The designated block is the ground block itself, so the zone's top
			// face sits exactly on the terrain surface and z-flickers at equal
			// depth (the "ripple" over farm/hall/road zones). Lift the overlay
			// 1 cm: invisible, but the depth test always resolves.
			Graphics.DrawMesh(designationGroup.mesh, Matrix4x4.Translate(new Vector3(0f, 0.01f, 0f)), AManager<AssetManager>.getInstance().designationMat, 0);
		}
	}

	public bool isSet(Coordinate coord)
	{
		return isSet(coord.absolute);
	}

	public bool isSet(Vector3i coord)
	{
		foreach (DesignationGroup designationGroup in designationGroups)
		{
			if (designationGroup.blocks.ContainsKey(coord))
			{
				return true;
			}
		}
		return false;
	}

	public void Set(Coordinate coord, Color color)
	{
		DesignationGroup designationGroup = null;
		DesignationGroup designationGroup2 = null;
		foreach (DesignationGroup designationGroup3 in designationGroups)
		{
			if (designationGroup3.blocks.ContainsKey(coord.absolute))
			{
				designationGroup = designationGroup3;
				break;
			}
			if (designationGroup2 == null && designationGroup3.blocks.Count < 2500)
			{
				designationGroup2 = designationGroup3;
			}
		}
		if (designationGroup == null)
		{
			if (designationGroup2 == null)
			{
				designationGroup = new DesignationGroup();
				designationGroups.Add(designationGroup);
			}
			else
			{
				designationGroup = designationGroup2;
			}
		}
		if (!designationGroup.blocks.TryGetValue(coord.absolute, out var value) || !(value == color))
		{
			designationGroup.blocks[coord.absolute] = color;
			dirtyGroups.Add(designationGroup);
		}
	}

	public void Unset(Coordinate coord)
	{
		Vector3i[] array = new Vector3i[6]
		{
			coord.absolute + Vector3i.up,
			coord.absolute + Vector3i.down,
			coord.absolute + Vector3i.left,
			coord.absolute + Vector3i.right,
			coord.absolute + Vector3i.forward,
			coord.absolute + Vector3i.backward
		};
		bool flag = false;
		foreach (DesignationGroup designationGroup in designationGroups)
		{
			if (designationGroup.blocks.ContainsKey(coord.absolute))
			{
				designationGroup.blocks.Remove(coord.absolute);
				dirtyGroups.Add(designationGroup);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (DesignationGroup designationGroup2 in designationGroups)
		{
			Vector3i[] array2 = array;
			foreach (Vector3i key in array2)
			{
				if (designationGroup2.blocks.ContainsKey(key))
				{
					dirtyGroups.Add(designationGroup2);
				}
			}
		}
	}

	private void Rebuild(DesignationGroup dg)
	{
		Vector2[] collection = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f)
		};
		List<Vector3> list = new List<Vector3>();
		List<Color> list2 = new List<Color>();
		List<Vector2> list3 = new List<Vector2>();
		List<int> list4 = new List<int>();
		Vector3 vector = new Vector3(0.1f, 0f, 0.1f);
		foreach (KeyValuePair<Vector3i, Color> block in dg.blocks)
		{
			Coordinate coordinate = Coordinate.FromBlock(block.Key);
			Vector3 vector2 = coordinate.world - vector;
			// The overlay faces lie exactly on the terrain walls, so on a
			// vertical mining cut they z-flicker (the "ripple"): nudge every
			// face 5 mm outward along its own normal. Sub-pixel at game zoom,
			// but the depth test always resolves. Block is 0.2 across.
			if (!isSet(coordinate + Vector3i.up))
			{
				Vector3 vector3 = vector2 + new Vector3(0f, 0.005f, 0f);
				Vector3 item = new Vector3(0f, 0.2f, 0f) + vector3;
				Vector3 item2 = new Vector3(0f, 0.2f, 0.2f) + vector3;
				Vector3 item3 = new Vector3(0.2f, 0.2f, 0.2f) + vector3;
				Vector3 item4 = new Vector3(0.2f, 0.2f, 0f) + vector3;
				list.Add(item);
				list.Add(item2);
				list.Add(item3);
				list.Add(item4);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count = list.Count;
				list4.Add(count - 4);
				list4.Add(count - 3);
				list4.Add(count - 2);
				list4.Add(count - 2);
				list4.Add(count - 1);
				list4.Add(count - 4);
			}
			if (!isSet(coordinate + Vector3i.down))
			{
				Vector3 vector3 = vector2 + new Vector3(0f, -0.005f, 0f);
				Vector3 item5 = new Vector3(0f, 0f, 0f) + vector3;
				Vector3 item6 = new Vector3(0.2f, 0f, 0f) + vector3;
				Vector3 item7 = new Vector3(0.2f, 0f, 0.2f) + vector3;
				Vector3 item8 = new Vector3(0f, 0f, 0.2f) + vector3;
				list.Add(item5);
				list.Add(item6);
				list.Add(item7);
				list.Add(item8);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count2 = list.Count;
				list4.Add(count2 - 4);
				list4.Add(count2 - 3);
				list4.Add(count2 - 2);
				list4.Add(count2 - 2);
				list4.Add(count2 - 1);
				list4.Add(count2 - 4);
			}
			if (!isSet(coordinate + Vector3i.backward))
			{
				Vector3 vector3 = vector2 + new Vector3(0f, 0f, -0.005f);
				Vector3 item9 = new Vector3(0f, 0.2f, 0f) + vector3;
				Vector3 item10 = new Vector3(0.2f, 0.2f, 0f) + vector3;
				Vector3 item11 = new Vector3(0f, 0f, 0f) + vector3;
				Vector3 item12 = new Vector3(0.2f, 0f, 0f) + vector3;
				list.Add(item11);
				list.Add(item9);
				list.Add(item10);
				list.Add(item12);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count3 = list.Count;
				list4.Add(count3 - 4);
				list4.Add(count3 - 3);
				list4.Add(count3 - 2);
				list4.Add(count3 - 2);
				list4.Add(count3 - 1);
				list4.Add(count3 - 4);
			}
			if (!isSet(coordinate + Vector3i.forward))
			{
				Vector3 vector3 = vector2 + new Vector3(0f, 0f, 0.005f);
				Vector3 item13 = new Vector3(0f, 0.2f, 0.2f) + vector3;
				Vector3 item14 = new Vector3(0.2f, 0.2f, 0.2f) + vector3;
				Vector3 item15 = new Vector3(0f, 0f, 0.2f) + vector3;
				Vector3 item16 = new Vector3(0.2f, 0f, 0.2f) + vector3;
				list.Add(item16);
				list.Add(item14);
				list.Add(item13);
				list.Add(item15);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count4 = list.Count;
				list4.Add(count4 - 4);
				list4.Add(count4 - 3);
				list4.Add(count4 - 2);
				list4.Add(count4 - 2);
				list4.Add(count4 - 1);
				list4.Add(count4 - 4);
			}
			if (!isSet(coordinate + Vector3i.left))
			{
				Vector3 vector3 = vector2 + new Vector3(-0.005f, 0f, 0f);
				Vector3 item17 = new Vector3(0f, 0.2f, 0f) + vector3;
				Vector3 item18 = new Vector3(0f, 0.2f, 0.2f) + vector3;
				Vector3 item19 = new Vector3(0f, 0f, 0f) + vector3;
				Vector3 item20 = new Vector3(0f, 0f, 0.2f) + vector3;
				list.Add(item20);
				list.Add(item18);
				list.Add(item17);
				list.Add(item19);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count5 = list.Count;
				list4.Add(count5 - 4);
				list4.Add(count5 - 3);
				list4.Add(count5 - 2);
				list4.Add(count5 - 2);
				list4.Add(count5 - 1);
				list4.Add(count5 - 4);
			}
			if (!isSet(coordinate + Vector3i.right))
			{
				Vector3 vector3 = vector2 + new Vector3(0.005f, 0f, 0f);
				Vector3 item21 = new Vector3(0.2f, 0.2f, 0.2f) + vector3;
				Vector3 item22 = new Vector3(0.2f, 0.2f, 0f) + vector3;
				Vector3 item23 = new Vector3(0.2f, 0f, 0.2f) + vector3;
				Vector3 item24 = new Vector3(0.2f, 0f, 0f) + vector3;
				list.Add(item24);
				list.Add(item22);
				list.Add(item21);
				list.Add(item23);
				list2.AddRange(new Color[4] { block.Value, block.Value, block.Value, block.Value });
				list3.AddRange(collection);
				int count6 = list.Count;
				list4.Add(count6 - 4);
				list4.Add(count6 - 3);
				list4.Add(count6 - 2);
				list4.Add(count6 - 2);
				list4.Add(count6 - 1);
				list4.Add(count6 - 4);
			}
		}
		Mesh mesh = dg.mesh;
		mesh.Clear();
		mesh.vertices = list.ToArray();
		mesh.uv = list3.ToArray();
		mesh.colors = list2.ToArray();
		mesh.triangles = list4.ToArray();
		mesh.RecalculateBounds();
	}

	public void HideDesignations()
	{
		DesignManager designManager = AManager<DesignManager>.getInstance();
		if (contextDesignToggle)
		{
			return;
		}
		showingDesignations = false;
		AManager<TerrainObjectManager>.getInstance().HideTreesInQueue();
		foreach (PatrolRoute patrolRoute in designManager.patrolRoutes)
		{
			foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
			{
				Renderer[] componentsInChildren = patrolPoint.markerObj.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in componentsInChildren)
				{
					renderer.enabled = false;
				}
			}
		}
		foreach (GuardPoint guardPosition in designManager.guardPositions)
		{
			Renderer[] componentsInChildren2 = guardPosition.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren2)
			{
				renderer2.enabled = false;
			}
		}
	}

	public void ClearDesignationBlocks()
	{
		foreach (DesignationGroup designationGroup in designationGroups)
		{
			designationGroup.blocks.Clear();
		}
	}

	public void ShowDesignations()
	{
		showingDesignations = true;
		DesignManager designManager = AManager<DesignManager>.getInstance();
		AManager<TerrainObjectManager>.getInstance().ShowTreesInQueue();
		foreach (PatrolRoute patrolRoute in designManager.patrolRoutes)
		{
			foreach (PatrolPoint patrolPoint in patrolRoute.patrolPoints)
			{
				Renderer[] componentsInChildren = patrolPoint.markerObj.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in componentsInChildren)
				{
					renderer.enabled = true;
				}
			}
		}
		foreach (GuardPoint guardPosition in designManager.guardPositions)
		{
			Renderer[] componentsInChildren2 = guardPosition.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer2 in componentsInChildren2)
			{
				renderer2.enabled = true;
			}
		}
	}
}
}
