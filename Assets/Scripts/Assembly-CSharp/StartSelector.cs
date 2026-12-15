using System.Collections.Generic;
using Timber_and_Stone;
using UnityEngine;

public class StartSelector : MonoBehaviour
{
	public bool goodPosition;

	public bool selecting;

	public Material goodTex;

	public Material badTex;

	public List<Vector3> newVertices;

	public List<int> newTriangles;

	public float voxelSize;

	public int[,] heights;

	public Transform wagonObject;

	public Transform wagon;

	public Vector3i pickedChunk;

	public Vector3i pickedBlock;

	private void Start()
	{
		wagon = Object.Instantiate(wagonObject, Vector3.zero, Quaternion.identity) as Transform;
		wagon.GetComponent<BuildStructure>().Init(blue: true);
	}

	private void Update()
	{
		if (selecting)
		{
			CheckPosition();
		}
	}

	public void CheckPosition()
	{
		Vector3[] array = null;
		if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
		{
			if (hitInfo.transform.tag == "PickPlane")
			{
				Vector3 normalized = (hitInfo.point - Camera.main.transform.position).normalized;
				array = AManager<ChunkManager>.getInstance().Pick(hitInfo.point, normalized, mousePick: true);
			}
			else
			{
				array = AManager<ChunkManager>.getInstance().Pick(Camera.main.transform.position, Camera.main.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
				if (array == null)
				{
					RenderBad();
					goodPosition = false;
					return;
				}
			}
		}
		else
		{
			array = AManager<ChunkManager>.getInstance().Pick(Camera.main.transform.position, Camera.main.ScreenPointToRay(Input.mousePosition).direction, mousePick: true);
			if (array == null)
			{
				RenderBad();
				goodPosition = false;
				return;
			}
		}
		Vector3 vector = new Vector3(array[1].x, array[1].y, array[1].z);
		Vector3 vector2 = vector + array[2];
		Vector3 worldPosition = AManager<ChunkManager>.getInstance().GetWorldPosition(array[0], vector2);
		worldPosition += new Vector3(0f, (0f - voxelSize) / 2f, 0f);
		wagon.position = worldPosition;
		wagon.GetComponent<BuildStructure>().SetStartPositions(array[0], vector2);
		pickedChunk = (Vector3i)array[0];
		pickedBlock = (Vector3i)vector2;
		goodPosition = wagon.GetComponent<BuildStructure>().canBuild;
	}

	public void RenderGood()
	{
		base.transform.GetComponent<Renderer>().material = goodTex;
	}

	public void RenderBad()
	{
		base.transform.GetComponent<Renderer>().material = badTex;
	}
}
