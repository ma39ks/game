using Timber_and_Stone;
using UnityEngine;

public class Scaffolding : MonoBehaviour
{
	public Vector3 chunkPos;

	public Vector3 blockPos;

	public bool blockAbove;

	public bool blockNorthSouth;

	public int rotation;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CheckAbove(bool init)
	{
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos + Vector3i.up)).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos + Vector3i.down)).properties.getID();
		int iD3 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos + new Vector3i(0, 0, -1))).properties.getID();
		int iD4 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos + new Vector3i(0, 0, 1))).properties.getID();
		if (iD2 == -60 && init)
		{
			Transform objAtPosition = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, Vector3.down);
			objAtPosition.GetComponent<Scaffolding>().CheckAbove(init: false);
		}
		if (iD == -60)
		{
			blockAbove = true;
			if (init)
			{
				Transform objAtPosition2 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, Vector3.up);
				objAtPosition2.GetComponent<Scaffolding>().CheckAbove(init: false);
			}
		}
		if (iD4 == -60)
		{
			blockNorthSouth = true;
			rotation = 90;
			if (init)
			{
				Transform objAtPosition3 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(0f, 0f, 1f));
				objAtPosition3.GetComponent<Scaffolding>().CheckAbove(init: false);
			}
		}
		if (iD3 == -60)
		{
			blockNorthSouth = true;
			rotation = 90;
			if (init)
			{
				Transform objAtPosition4 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(0f, 0f, -1f));
				objAtPosition4.GetComponent<Scaffolding>().CheckAbove(init: false);
			}
		}
		if (blockAbove)
		{
			ShowMid();
		}
		else
		{
			ShowTop();
		}
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = rotation;
		base.transform.eulerAngles = eulerAngles;
	}

	public void ShowTop()
	{
		base.transform.Find("scaffolding02").GetComponent<MeshRenderer>().enabled = true;
		base.transform.Find("scaffolding01").GetComponent<MeshRenderer>().enabled = false;
	}

	public void ShowMid()
	{
		base.transform.Find("scaffolding02").GetComponent<MeshRenderer>().enabled = false;
		base.transform.Find("scaffolding01").GetComponent<MeshRenderer>().enabled = true;
	}

	public void ShowScaffolding()
	{
	}
}
