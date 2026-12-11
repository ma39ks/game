using Timber_and_Stone;
using UnityEngine;

public class Minetrack : MonoBehaviour
{
	public Vector3 chunkPos;

	public Vector3 blockPos;

	public int rotation;

	public bool trackNorth;

	public bool trackSouth;

	public bool trackEast;

	public bool trackWest;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CheckNeighbors(bool init)
	{
		int iD = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos) + new Vector3i(-1, 0, 0)).properties.getID();
		int iD2 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos) + new Vector3i(1, 0, 0)).properties.getID();
		int iD3 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos) + new Vector3i(0, 0, -1)).properties.getID();
		int iD4 = AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(chunkPos, blockPos) + new Vector3i(0, 0, 1)).properties.getID();
		if (iD == -75 || iD == -76)
		{
			trackWest = true;
			if (init)
			{
				Transform objAtPosition = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(-1f, 0f, 0f));
				objAtPosition.GetComponent<Minetrack>().CheckNeighbors(init: false);
			}
		}
		if (iD2 == -75 || iD2 == -76)
		{
			trackEast = true;
			if (init)
			{
				Transform objAtPosition2 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(1f, 0f, 0f));
				objAtPosition2.GetComponent<Minetrack>().CheckNeighbors(init: false);
			}
		}
		if (iD3 == -75 || iD3 == -76)
		{
			trackSouth = true;
			if (init)
			{
				Transform objAtPosition3 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(0f, 0f, -1f));
				objAtPosition3.GetComponent<Minetrack>().CheckNeighbors(init: false);
			}
		}
		if (iD4 == -75 || iD4 == -76)
		{
			trackNorth = true;
			if (init)
			{
				Transform objAtPosition4 = AManager<ChunkManager>.getInstance().GetObjAtPosition(chunkPos, blockPos, new Vector3(0f, 0f, 1f));
				objAtPosition4.GetComponent<Minetrack>().CheckNeighbors(init: false);
			}
		}
		SetProperRotation();
	}

	public void SetProperRotation()
	{
		if (trackNorth && trackEast)
		{
			ShowTrack2(90);
		}
		else if (trackNorth && trackWest)
		{
			ShowTrack2(0);
		}
		else if (trackSouth && trackEast)
		{
			ShowTrack2(180);
		}
		else if (trackSouth && trackWest)
		{
			ShowTrack2(270);
		}
		else if (trackSouth || trackNorth)
		{
			ShowTrack1(0);
		}
		else
		{
			ShowTrack1(90);
		}
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.y = rotation;
		base.transform.eulerAngles = eulerAngles;
	}

	public void ShowTrack1(int angle)
	{
		base.transform.Find("minetrack").GetComponent<MeshRenderer>().enabled = true;
		base.transform.Find("minetrack2").GetComponent<MeshRenderer>().enabled = false;
		base.transform.Find("minetrack3").GetComponent<MeshRenderer>().enabled = false;
		rotation = angle;
	}

	public void ShowTrack2(int angle)
	{
		base.transform.Find("minetrack").GetComponent<MeshRenderer>().enabled = false;
		base.transform.Find("minetrack2").GetComponent<MeshRenderer>().enabled = true;
		base.transform.Find("minetrack3").GetComponent<MeshRenderer>().enabled = false;
		rotation = angle;
	}

	public void ShowTrack3(int angle)
	{
		base.transform.Find("minetrack").GetComponent<MeshRenderer>().enabled = false;
		base.transform.Find("minetrack2").GetComponent<MeshRenderer>().enabled = false;
		base.transform.Find("minetrack3").GetComponent<MeshRenderer>().enabled = true;
		rotation = angle;
	}

	public void ShowTrack()
	{
		CheckNeighbors(init: true);
	}
}
