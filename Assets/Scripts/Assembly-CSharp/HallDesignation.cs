using System.Collections.Generic;
using Timber_and_Stone;
using Timber_and_Stone.Utility;
using UnityEngine;

public class HallDesignation : ADesignation
{
	public override void AddCoordinate(Coordinate coord)
	{
		base.AddCoordinate(coord);
	}

	public void RemoveHall()
	{
		for (int i = 0; i < coordinates.Count; i++)
		{
			if (!AManager<DesignManager>.getInstance().roadCoords.Contains(coordinates[i]))
			{
				AManager<ChunkManager>.getInstance().chunkArray[coordinates[i].chunk.x, coordinates[i].chunk.y, coordinates[i].chunk.z].blocks[coordinates[i].block.x, coordinates[i].block.y, coordinates[i].block.z].isHall = false;
			}
			AManager<ChunkManager>.getInstance().chunkArray[coordinates[i].chunk.x, coordinates[i].chunk.y, coordinates[i].chunk.z].blocks[coordinates[i].block.x, coordinates[i].block.y, coordinates[i].block.z].isRoad = false;
			AManager<DesignationManager>.getInstance().Unset(coordinates[i]);
		}
	}

	public HashSet<Coordinate> EntranceRoads()
	{
		HashSet<Coordinate> hashSet = new HashSet<Coordinate>(AManager<DesignManager>.getInstance().roadCoords);
		HashSet<Coordinate> hashSet2 = new HashSet<Coordinate>(coordinates);
		HashSet<Coordinate> hashSet3 = new HashSet<Coordinate>();
		Vector3i[] array = new Vector3i[4]
		{
			Vector3i.forward,
			Vector3i.backward,
			Vector3i.left,
			Vector3i.right
		};
		foreach (Coordinate item2 in StandingLocations())
		{
			Vector3i[] array2 = array;
			foreach (Vector3i vector3i in array2)
			{
				Coordinate item = item2 + vector3i + Vector3i.down;
				if (!hashSet2.Contains(item) && hashSet.Contains(item))
				{
					hashSet3.Add(item);
				}
			}
		}
		return hashSet3;
	}

	public IEnumerable<Coordinate> StandingLocations()
	{
		foreach (Coordinate location in coordinates)
		{
			Coordinate loc = location + Vector3i.up;
			if (!AManager<ChunkManager>.getInstance().BlockObstructed(loc))
			{
				yield return loc;
			}
		}
	}

	public IEnumerable<Coordinate> RandomLocations()
	{
		foreach (Coordinate location in coordinates.Shuffle())
		{
			Coordinate loc = location + Vector3i.up;
			if (!AManager<ChunkManager>.getInstance().BlockObstructed(loc))
			{
				yield return loc;
			}
		}
	}

	public int LocationsCount()
	{
		int num = 0;
		for (int i = 0; i < coordinates.Count; i++)
		{
			if (!AManager<ChunkManager>.getInstance().BlockObstructed(coordinates[i] + Vector3i.up))
			{
				num++;
			}
		}
		return num;
	}

	public void InitHall()
	{
		foreach (Coordinate coordinate in coordinates)
		{
			AManager<DesignationManager>.getInstance().Set(coordinate, DesignationManager.HallColor);
		}
	}

	public string GetHallSaveLine()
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

	public void LoadHallSaveLine(string line)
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
}
