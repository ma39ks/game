using System.Collections;
using System.Collections.Generic;
using Timber_and_Stone;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Tasks;
using UnityEngine;

public class WaterManager : AManager<WaterManager>
{
	private class FishWorkPool : IWorkPool
	{
		public AWorkTask getWork(ALivingEntity entity, ref float metric)
		{
			Coordinate coordinate = entity.coordinate;
			AWorkTask result = null;
			if (AManager<WaterManager>.getInstance().waterBlocks.Count == 0)
			{
				return null;
			}
			int x = AManager<ChunkManager>.getInstance().worldSize.x;
			int z = AManager<ChunkManager>.getInstance().worldSize.z;
			Transform[,] waterChunks = AManager<WaterManager>.getInstance().waterChunks;
			for (int i = 0; i < x; i++)
			{
				for (int j = 0; j < z; j++)
				{
					List<WaterBlock> waterBlocks = waterChunks[i, j].GetComponent<WaterChunk>().waterBlocks;
					foreach (WaterBlock item in waterBlocks)
					{
						if (!item.fish)
						{
							continue;
						}
						float num = Vector3.Distance(coordinate.world, AManager<ChunkManager>.getInstance().GetWorldPosition(item.chunk, item.position));
						if (num < metric && AManager<ChunkManager>.getInstance().WalkableNeighbor(item.chunk, new Vector3(item.position.x, 0f, item.position.z), climbWalls: false, excludeWater: false, workCheck: false, underWater: false))
						{
							Vector3 position = item.position;
							position.y = 0f;
							AWorkTask aWorkTask = new WorkFish(this, Coordinate.FromChunkBlock(item.chunk, position));
							if (entity.canPerformWork(aWorkTask))
							{
								result = aWorkTask;
								metric = num;
							}
						}
					}
				}
			}
			return result;
		}

		public void onComplete(AWorkTask t)
		{
			if (t.completedSuccessfully)
			{
				WorkFish workFish = t as WorkFish;
				if (workFish == null)
				{
				}
			}
		}
	}

	public Transform waterChunkObj;

	public Transform[,] waterChunks;

	public List<Vector4> waterBlocks;

	public int chunkSizeX;

	public int chunkSizeZ;

	public int worldSizeX;

	public int worldSizeZ;

	public float voxelSize;

	public Transform waterFillUpObj;

	public Transform waterFillSideObj;

	public Transform waterFillDiagObj;

	private FishWorkPool fishWorkPool = new FishWorkPool();

	private Material waterMaterial;

	private Vector2 uvOffset = Vector2.zero;

	public Vector2 uvAnimationRate = new Vector2(1f, 0f);

	public float offset1;

	public float offset2;

	private void Start()
	{
		IFaction component = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>();
		component.getWorkPool().RegisterPool("vanilla.fish", fishWorkPool);
	}

	private void LateUpdate()
	{
		if (waterMaterial == null)
		{
			waterMaterial = AManager<ChunkManager>.getInstance().materials[1];
		}
		uvOffset += uvAnimationRate * Time.deltaTime;
		waterMaterial.SetTextureOffset("_MainTex", new Vector2(Mathf.Sin(uvOffset.x) * offset1, Mathf.Cos(uvOffset.y) * offset2));
	}

	public void InitWater(int wx, int wz, int cx, int cz, float vs)
	{
		worldSizeX = wx;
		worldSizeZ = wz;
		chunkSizeX = cx;
		chunkSizeZ = cz;
		voxelSize = vs;
		waterChunks = new Transform[worldSizeX, worldSizeZ];
		for (int i = 0; i < worldSizeX; i++)
		{
			for (int j = 0; j < worldSizeZ; j++)
			{
				Vector3 position = new Vector3(0f - (float)(worldSizeX / 2) * voxelSize * (float)chunkSizeX + (float)(i * chunkSizeX) * voxelSize, -4.85f, 0f - (float)(worldSizeZ / 2) * voxelSize * (float)chunkSizeZ + (float)(j * chunkSizeZ) * voxelSize);
				waterChunks[i, j] = (Transform)Object.Instantiate(waterChunkObj, position, Quaternion.identity);
				waterChunks[i, j].GetComponent<WaterChunk>().chunkPosition = new Vector2(i, j);
				waterChunks[i, j].GetComponent<WaterChunk>().voxelSize = voxelSize;
				waterChunks[i, j].GetComponent<WaterChunk>().waterBlocks = new List<WaterBlock>();
			}
		}
	}

	public void ParseAllShores()
	{
		for (int i = 0; i < worldSizeX; i++)
		{
			for (int j = 0; j < worldSizeZ; j++)
			{
				waterChunks[i, j].GetComponent<WaterChunk>().ParseShoreLine();
			}
		}
	}

	public void DeleteWater()
	{
		waterBlocks.Clear();
		for (int i = 0; i < worldSizeX; i++)
		{
			for (int j = 0; j < worldSizeZ; j++)
			{
				Object.Destroy(waterChunks[i, j].GetComponent<MeshFilter>().mesh);
				Object.Destroy(waterChunks[i, j].gameObject);
				waterChunks[i, j] = null;
			}
		}
	}

	public void RemoveWaterBlock(Vector3 chunk, Vector3 block)
	{
		if (block.x > (float)(chunkSizeX - 1))
		{
			block.x -= chunkSizeX;
			chunk.x += 1f;
		}
		else if (block.x < 0f)
		{
			block.x += chunkSizeX;
			chunk.x -= 1f;
		}
		if (block.z > (float)(chunkSizeZ - 1))
		{
			block.z -= chunkSizeZ;
			chunk.z += 1f;
		}
		else if (block.z < 0f)
		{
			block.z += chunkSizeZ;
			chunk.z -= 1f;
		}
		waterChunks[(int)chunk.x, (int)chunk.z].GetComponent<WaterChunk>().RemoveWaterBlock(new Vector3(block.x, chunk.y, block.z));
	}

	public void ParseShore(Vector3 chunk, Vector3 block)
	{
		waterChunks[(int)chunk.x, (int)chunk.z].GetComponent<WaterChunk>().ParseShoreLine();
	}

	public void AddWaterBlock(Vector3 chunk, Vector3 block, bool physics, bool fullBlock)
	{
		if (block.x > (float)(chunkSizeX - 1))
		{
			block.x -= chunkSizeX;
			chunk.x += 1f;
		}
		else if (block.x < 0f)
		{
			block.x += chunkSizeX;
			chunk.x -= 1f;
		}
		if (block.z > (float)(chunkSizeZ - 1))
		{
			block.z -= chunkSizeZ;
			chunk.z += 1f;
		}
		else if (block.z < 0f)
		{
			block.z += chunkSizeZ;
			chunk.z -= 1f;
		}
		waterBlocks.Add(new Vector4(chunk.x, chunk.z, block.x, block.z));
		waterChunks[(int)chunk.x, (int)chunk.z].GetComponent<WaterChunk>().AddWaterBlock(new Vector3(block.x, chunk.y, block.z), fullBlock);
		if (physics)
		{
			WaterPhysics(chunk, block);
		}
	}

	public void WaterPhysics(Vector3 chunk, Vector3 block)
	{
		if (AManager<ChunkManager>.getInstance().CheckEmpty(chunk, block, Vector3.right, occlusion: false, water: true))
		{
			StartCoroutine(AddNewWater(chunk, new Vector3(block.x + 1f, block.y, block.z)));
		}
		if (AManager<ChunkManager>.getInstance().CheckEmpty(chunk, block, Vector3.left, occlusion: false, water: true))
		{
			StartCoroutine(AddNewWater(chunk, new Vector3(block.x - 1f, block.y, block.z)));
		}
		if (AManager<ChunkManager>.getInstance().CheckEmpty(chunk, block, Vector3.back, occlusion: false, water: true))
		{
			StartCoroutine(AddNewWater(chunk, new Vector3(block.x, block.y, block.z - 1f)));
		}
		if (AManager<ChunkManager>.getInstance().CheckEmpty(chunk, block, Vector3.forward, occlusion: false, water: true))
		{
			StartCoroutine(AddNewWater(chunk, new Vector3(block.x, block.y, block.z + 1f)));
		}
		if (AManager<ChunkManager>.getInstance().CheckEmpty(chunk, block, Vector3.down, occlusion: false, water: true))
		{
			StartCoroutine(AddNewWater(new Vector3(chunk.x, chunk.y - 1f, chunk.z), block));
		}
	}

	private IEnumerator AddNewWater(Vector3 chunk, Vector3 block)
	{
		Coordinate coord = Coordinate.FromChunkBlock(chunk, block);
		AManager<ChunkManager>.getInstance().GetBlock(coord).properties = BlockProperties.BlockWaterFlowing;
		yield return new WaitForSeconds(0.25f);
		for (int i = Random.Range(0, 5); i > 0; i--)
		{
			yield return new WaitForEndOfFrame();
		}
		if (AManager<ChunkManager>.getInstance().GetBlock(coord).properties == BlockProperties.BlockWaterFlowing)
		{
			AManager<ChunkManager>.getInstance().GetBlock(coord).properties = BlockProperties.BlockWater;
			AddWaterBlock(chunk, block, physics: true, fullBlock: false);
		}
	}
}
