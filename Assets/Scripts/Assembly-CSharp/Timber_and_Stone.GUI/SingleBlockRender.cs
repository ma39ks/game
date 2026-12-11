using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.GUI
{

public class SingleBlockRender
{
	private class Block : IBlock
	{
		private BlockProperties blockProperties;

		private SingleBlockRender parrent;

		private Vector3i vec;

		public BlockProperties properties
		{
			get
			{
				return blockProperties;
			}
			set
			{
			}
		}

		public Coordinate coordinate => Coordinate.FromBlock(vec);

		public bool inWorld => true;

		public float HP
		{
			get
			{
				return (!(vec == Vector3i.zero)) ? 0f : parrent.block.getDurability();
			}
			set
			{
			}
		}

		public Block(SingleBlockRender parrent, Vector3i pos, BlockProperties blockProperties)
		{
			this.parrent = parrent;
			vec = pos;
			this.blockProperties = blockProperties;
		}

		public IBlock relative(int x, int y, int z)
		{
			return parrent.getBlock(vec + new Vector3i(x, y, z));
		}

		public T getMeta<T>() where T : IBlockData
		{
			return parrent.getBlockData<T>(vec);
		}

		public bool setMeta(IBlockData meta, bool overwrite)
		{
			return parrent.setBlockData(meta, overwrite);
		}

		public void removeMeta<T>() where T : IBlockData
		{
		}
	}

	private static Vector3i[] blockList;

	private Vector3i arraySize;

	private List<Transform> models = new List<Transform>();

	private BlockProperties[,,] blocks = new BlockProperties[0, 0, 0];

	private IBlockData[,,][] datas = new IBlockData[0, 0, 0][];

	public BlockProperties block { get; private set; }

	public GameObject rootObj { get; private set; }

	public SingleBlockRender(GameObject rootObj)
	{
		this.rootObj = rootObj;
	}

	static SingleBlockRender()
	{
		blockList = new Vector3i[64];
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					ref Vector3i reference = ref blockList[num++];
					reference = new Vector3i(i, j, k);
				}
			}
		}
	}

	private IBlock getBlock(Vector3i vec)
	{
		if (vec.x < 0 || vec.x > arraySize.x || vec.z < 0 || vec.z > arraySize.z || vec.y < 0 || vec.y > arraySize.y)
		{
			return new Block(this, vec, BlockProperties.BlockAir);
		}
		return new Block(this, vec, blocks[vec.x, vec.y, vec.z] ?? BlockProperties.BlockAir);
	}

	private T getBlockData<T>(Vector3i vec) where T : IBlockData
	{
		if (datas == null)
		{
			return default(T);
		}
		if (vec.x >= 0 && vec.x <= arraySize.x && vec.z >= 0 && vec.z <= arraySize.z && vec.y >= 0 && vec.y <= arraySize.y)
		{
			IBlockData[] array = datas[vec.x, vec.y, vec.z];
			if (array != null)
			{
				IBlockData[] array2 = array;
				foreach (IBlockData blockData in array2)
				{
					if (blockData is T)
					{
						return (T)blockData;
					}
				}
			}
		}
		return default(T);
	}

	private bool setBlockData(IBlockData data, bool overwrite)
	{
		return false;
	}

	public void SetBlock(BlockProperties block, IBlockData[] data)
	{
		BlockProperties[,,] array = new BlockProperties[4, 4, 4];
		IBlockData[,,][] array2 = new IBlockData[4, 4, 4][];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					array[i, k, j] = block;
					array2[i, k, j] = data;
				}
			}
		}
		SetBlocks(array, array2);
	}

	public void SetBlocks(BlockProperties[,,] blocks, IBlockData[,,][] datas)
	{
		rootObj.transform.localScale = Vector3.one;
		for (int i = 0; i < models.Count; i++)
		{
			if (models[i] != null)
			{
				Object.Destroy(models[i].gameObject);
			}
		}
		models.Clear();
		arraySize = new Vector3i(blocks.GetLength(0) - 1, blocks.GetLength(1) - 1, blocks.GetLength(2) - 1);
		this.blocks = blocks.TClone();
		this.datas = new IBlockData[arraySize.x + 1, arraySize.y + 1, arraySize.z + 1][];
		if (datas != null)
		{
			foreach (Vector3i item in Vector3i.zero.EnumerateTo(arraySize))
			{
				if (item.x < datas.GetLength(0) && item.y < datas.GetLength(1) && item.z < datas.GetLength(2))
				{
					this.datas[item.x, item.y, item.z] = datas[item.x, item.y, item.z];
				}
			}
		}
		Mesh mesh = rootObj.GetComponent<MeshFilter>().mesh;
		if (mesh == null)
		{
			return;
		}
		Vector3 vector = new Vector3(arraySize.x + 1, arraySize.y + 1, arraySize.z + 1) / 2f;
		float num = 0.5f / Mathf.Max(vector.x, vector.y, vector.z, 1f);
		List<BlockRenderCords.Triangle> list = new List<BlockRenderCords.Triangle>();
		foreach (Vector3i item2 in Vector3i.zero.EnumerateTo(arraySize))
		{
			BlockProperties blockProperties = this.blocks[item2.x, item2.y, item2.z] ?? BlockProperties.BlockAir;
			Transform model = null;
			BlockRenderCords blockRenderCords = blockProperties.getBlockRenderCords(getBlock(item2), ref model);
			if (model != null)
			{
				models.Add(model);
				model.transform.parent = rootObj.transform;
				model.localPosition = (item2 - new Vector3(vector.x - 0.5f, vector.y, vector.z - 0.5f)) * num;
				model.localScale *= num * 4f;
			}
			if (blockRenderCords == null)
			{
				continue;
			}
			Vector3 vector2 = item2 - vector;
			foreach (BlockRenderCords.Triangle triangle2 in blockRenderCords.triangles)
			{
				BlockRenderCords.Triangle triangle = triangle2;
				triangle.v0.position = (triangle.v0.position + vector2) * num;
				triangle.v1.position = (triangle.v1.position + vector2) * num;
				triangle.v2.position = (triangle.v2.position + vector2) * num;
				list.Add(triangle);
			}
		}
		BlockRenderCords.GenerateMesh(mesh, list);
		mesh.Optimize();
		mesh.RecalculateBounds();
		rootObj.transform.localScale = Vector3.one * 1f;
	}
}
}
