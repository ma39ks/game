using System.Collections.Generic;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using UnityEngine;

public class WaterChunk : MonoBehaviour
{
	public Vector2 chunkPosition;

	public List<WaterBlock> waterBlocks;

	public List<Vector3> newVertices;

	public List<int> newTriangles;

	public float voxelSize;

	public float increment;

	public bool hasPartial;

	private void Start()
	{
	}

	private void Update()
	{
		if (hasPartial)
		{
			increment += 1f * Time.deltaTime;
			if (increment > 0.25f)
			{
				IncrementWater();
				increment = 0f;
			}
		}
	}

	public void IncrementWater()
	{
		hasPartial = false;
		for (int i = 0; i < waterBlocks.Count; i++)
		{
			if (waterBlocks[i].fillLevel < 1f)
			{
				hasPartial = true;
				waterBlocks[i].fillLevel += 0.05f;
				if (waterBlocks[i].fillLevel > 1f)
				{
					waterBlocks[i].fillLevel = 1f;
				}
			}
		}
	}

	public void AddWaterBlock(Vector3 block, bool full)
	{
		waterBlocks.Add(new WaterBlock());
		waterBlocks[waterBlocks.Count - 1].position = block;
		waterBlocks[waterBlocks.Count - 1].chunk = new Vector3(chunkPosition.x, block.y, chunkPosition.y);
		if (full)
		{
			waterBlocks[waterBlocks.Count - 1].fillLevel = 1f;
		}
		else
		{
			waterBlocks[waterBlocks.Count - 1].fillLevel = 0.5f;
			hasPartial = true;
		}
		if (!full)
		{
			ParseShoreLine();
		}
	}

	public void ParseShoreLine()
	{
		for (int i = 0; i < waterBlocks.Count; i++)
		{
			if (AManager<ChunkManager>.getInstance().GetBlock(Coordinate.FromChunkBlock(waterBlocks[i].chunk + Vector3.up, new Vector3(waterBlocks[i].position.x, 0f, waterBlocks[i].position.z))).properties is BlockWater)
			{
				waterBlocks[i].onShore = false;
				continue;
			}
			waterBlocks[i].onShore = AManager<ChunkManager>.getInstance().BlockTouchingLand(Coordinate.FromChunkBlock(waterBlocks[i].chunk, new Vector3(waterBlocks[i].position.x, 0f, waterBlocks[i].position.z)));
			if (waterBlocks[i].onShore && Random.Range(0, 5) == 1)
			{
				waterBlocks[i].fish = true;
			}
			else
			{
				waterBlocks[i].fish = false;
			}
		}
	}

	public void RemoveWaterBlock(Vector3 block)
	{
		for (int i = 0; i < waterBlocks.Count; i++)
		{
			if (waterBlocks[i].position == block)
			{
				waterBlocks.RemoveAt(i);
				ParseShoreLine();
				break;
			}
		}
	}

	public WaterBlock FindClosestFish(Transform unit)
	{
		if (waterBlocks.Count == 0)
		{
			return null;
		}
		int num = -1;
		float num2 = 1000f;
		for (int i = 0; i < waterBlocks.Count; i++)
		{
			if (waterBlocks[i].fish)
			{
				float num3 = Vector3.Distance(unit.position, AManager<ChunkManager>.getInstance().GetWorldPosition(waterBlocks[i].chunk, waterBlocks[i].position));
				if (num3 < num2 && AManager<ChunkManager>.getInstance().WalkableNeighbor(waterBlocks[i].chunk, new Vector3(waterBlocks[i].position.x, 0f, waterBlocks[i].position.z), climbWalls: false, excludeWater: false, workCheck: false, underWater: false))
				{
					num = i;
					num2 = num3;
				}
			}
		}
		if (num > -1)
		{
			return waterBlocks[num];
		}
		return null;
	}
}
