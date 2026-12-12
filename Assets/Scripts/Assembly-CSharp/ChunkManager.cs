using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Timber_and_Stone;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

public class ChunkManager : AManager<ChunkManager>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct Block : IBlock
	{
		public Coordinate coordinate { get; private set; }

		public bool inWorld { get; private set; }

		public BlockProperties properties
		{
			get
			{
				if (!inWorld)
				{
					return BlockProperties.BlockTechnical98;
				}
				ChunkManager instance = AManager<ChunkManager>.getInstance();
				ChunkData chunkData = instance.chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z];
				if (chunkData.fullAir)
				{
					return BlockProperties.BlockAir;
				}
				if (chunkData.fullStone)
				{
					return BlockProperties.BlockStone;
				}
				int blockType = chunkData.blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType;
				if (blockType < 0 || blockType >= BlockProperties.blocks.Length)
				{
					return null;
				}
				return BlockProperties.blocks[blockType] ?? BlockProperties.BlockTechnical98;
			}
			set
			{
				if (!inWorld)
				{
					throw new InvalidOperationException("Block is not in the world");
				}
				AManager<ChunkManager>.getInstance().SetBlock(coordinate, value);
			}
		}

		public float HP
		{
			get
			{
				return getMeta<BlockDataHealth>()?.HitPoints ?? properties.getDurability();
			}
			set
			{
				setMeta(new BlockDataHealth(value), overwrite: true);
			}
		}

		public Block(Coordinate coordinate)
		{
			this.coordinate = coordinate;
			inWorld = AManager<ChunkManager>.getInstance().isCoordInMap(coordinate);
		}

		public override bool Equals(object obj)
		{
			return obj is IBlock && coordinate == ((IBlock)obj).coordinate;
		}

		public override int GetHashCode()
		{
			return coordinate.GetHashCode();
		}

		public IBlock relative(int x, int y, int z)
		{
			return AManager<ChunkManager>.getInstance().GetBlock(coordinate + new Vector3i(x, y, z));
		}

		public T getMeta<T>() where T : IBlockData
		{
			if (!inWorld)
			{
				return default(T);
			}
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			if (instance.blockData.TryGetValue(coordinate.absolute, out var value))
			{
				foreach (IBlockData item in value)
				{
					if (item is T)
					{
						return (T)item;
					}
				}
			}
			return default(T);
		}

		public void removeMeta<T>() where T : IBlockData
		{
			if (!inWorld)
			{
				return;
			}
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			if (!instance.blockData.TryGetValue(coordinate.absolute, out var value))
			{
				return;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value[num] is T)
				{
					value.RemoveAt(num);
				}
			}
			if (value.Count < 1)
			{
				instance.blockData.Remove(coordinate.absolute);
			}
		}

		public bool setMeta(IBlockData o, bool overwrite)
		{
			if (!inWorld)
			{
				throw new InvalidOperationException("Block is not in the world");
			}
			ChunkManager instance = AManager<ChunkManager>.getInstance();
			Type type = o.GetType();
			if (!instance.blockData.TryGetValue(coordinate.absolute, out var value))
			{
				value = new List<IBlockData>();
				instance.blockData[coordinate.absolute] = value;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].GetType() == type)
				{
					if (overwrite)
					{
						value[i] = o;
						return true;
					}
					return false;
				}
			}
			value.Add(o);
			return true;
		}

		public static bool operator ==(Block lhs, IBlock rhs)
		{
			return lhs.coordinate == rhs.coordinate;
		}

		public static bool operator ==(IBlock lhs, Block rhs)
		{
			return lhs.coordinate == rhs.coordinate;
		}

		public static bool operator !=(Block lhs, IBlock rhs)
		{
			return lhs.coordinate != rhs.coordinate;
		}

		public static bool operator !=(IBlock lhs, Block rhs)
		{
			return lhs.coordinate != rhs.coordinate;
		}
	}

	private class ChunkDataSave : ISaveSection
	{
		private static float voxelSize = 0.2f;

		private static uint chunkSize = 32u;

		private ChunkManager cm;

		public float priority => -70f;

		public ChunkDataSave(ChunkManager chunkManager)
		{
			cm = chunkManager;
		}

		private uint ReadUInt(Stream stream)
		{
			byte b = (byte)stream.ReadByte();
			if (b < 128)
			{
				return b;
			}
			uint num = b & 0xFu;
			byte[] array = new byte[((b >> 4) & 7) + 2];
			for (int num2 = ((b >> 4) & 7) + 1; num2 > 0; num2--)
			{
				num = (num << 8) | (byte)stream.ReadByte();
			}
			return num;
		}

		private void WriteUInt(Stream stream, uint i)
		{
			if (i < 128)
			{
				stream.WriteByte((byte)i);
			}
			else if (i < 4096)
			{
				stream.WriteByte((byte)((i >> 8) | 0x80u));
				stream.WriteByte((byte)i);
			}
			else if (i < 1048576)
			{
				stream.WriteByte((byte)((i >> 16) | 0x90u));
				stream.WriteByte((byte)(i >> 8));
				stream.WriteByte((byte)i);
			}
			else if (i < 268435456)
			{
				stream.WriteByte((byte)((i >> 24) | 0xA0u));
				stream.WriteByte((byte)(i >> 16));
				stream.WriteByte((byte)(i >> 8));
				stream.WriteByte((byte)i);
			}
			else
			{
				stream.WriteByte(176);
				stream.WriteByte((byte)(i >> 24));
				stream.WriteByte((byte)(i >> 16));
				stream.WriteByte((byte)(i >> 8));
				stream.WriteByte((byte)i);
			}
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 1;
			byte b = (byte)cm.worldSize.x;
			stream.WriteByte(b);
			short[,] array = new short[b, b];
			ushort[,] array2 = new ushort[b, b];
			for (int i = 0; i < b; i++)
			{
				for (int j = 0; j < b; j++)
				{
					int num = cm.worldSize.y - 1;
					while (num >= 0 && cm.chunkArray[i, num, j].fullAir)
					{
						num--;
					}
					int k;
					for (k = 0; k < cm.worldSize.y && cm.chunkArray[i, k, j].fullStone; k++)
					{
					}
					array[i, j] = (short)num;
					array2[i, j] = (ushort)(num - k + 1);
					WriteUInt(stream, (uint)num);
					WriteUInt(stream, (uint)(num - k + 1));
				}
			}
			uint num2 = 0u;
			for (int l = 0; l < b; l++)
			{
				for (int m = 0; m < b; m++)
				{
					int num3 = array[l, m];
					int num4 = num3 - array2[l, m];
					for (int num5 = num3; num5 > num4; num5--)
					{
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							Vector2i vector2i = cm.chunkSize;
							if (num7 >= vector2i.x)
							{
								break;
							}
							int num8 = 0;
							while (true)
							{
								int num9 = num8;
								Vector2i vector2i2 = cm.chunkSize;
								if (num9 >= vector2i2.z)
								{
									break;
								}
								ushort i2 = (ushort)cm.chunkArray[l, num5, m].blocks[num6, 0, num8].blockType;
								WriteUInt(stream, i2);
								num8++;
							}
							num6++;
						}
						num2++;
					}
				}
			}
			stream.WriteByte(10);
			stream.WriteByte(10);
			stream.WriteByte(10);
		}

		public void Load(Stream stream, ushort version)
		{
			GUIManager instance = AManager<GUIManager>.getInstance();
			if (stream == null)
			{
				return;
			}
			int num = stream.ReadByte();
			short[,] array = new short[num, num];
			ushort[,] array2 = new ushort[num, num];
			cm.worldSize = new Vector3i(num, 48, num);
			WaterManager instance2 = AManager<WaterManager>.getInstance();
			int x = cm.worldSize.x;
			int z = cm.worldSize.z;
			Vector2i vector2i = cm.chunkSize;
			int x2 = vector2i.x;
			Vector2i vector2i2 = cm.chunkSize;
			instance2.InitWater(x, z, x2, vector2i2.z, voxelSize);
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					array[i, j] = (short)ReadUInt(stream);
					array2[i, j] = (ushort)ReadUInt(stream);
				}
			}
			switch (num)
			{
			case 8:
				AManager<WorldManager>.getInstance().mapSize = "Small";
				break;
			case 12:
				AManager<WorldManager>.getInstance().mapSize = "Medium";
				break;
			case 16:
				AManager<WorldManager>.getInstance().mapSize = "Large";
				break;
			default:
				AManager<WorldManager>.getInstance().mapSize = "Other";
				break;
			}
			ChunkData[,,] array3 = new ChunkData[num, 48, num];
			for (int k = 0; k < num; k++)
			{
				for (int l = 0; l < num; l++)
				{
					int num2 = array[k, l];
					int num3 = num2 - array2[k, l];
					for (int num4 = 47; num4 > num2; num4--)
					{
						(array3[k, num4, l] = InitChunk(k, num4, l, num, 48)).fullAir = true;
					}
					for (int num5 = num2; num5 > num3; num5--)
					{
						ChunkData chunkData = (array3[k, num5, l] = InitChunk(k, num5, l, num, 48));
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							Vector2i vector2i3 = cm.chunkSize;
							if (num7 >= vector2i3.x)
							{
								break;
							}
							int num8 = 0;
							while (true)
							{
								int num9 = num8;
								Vector2i vector2i4 = cm.chunkSize;
								if (num9 >= vector2i4.z)
								{
									break;
								}
								ushort num10 = (ushort)ReadUInt(stream);
								if (num10 > 93)
								{
									num10 = 0;
								}
								else if (num10 == BlockProperties.BlockWater.getID())
								{
									AManager<WaterManager>.getInstance().AddWaterBlock(new Vector3(k, num5, l), new Vector3(num6, 0f, num8), physics: false, fullBlock: true);
								}
								else if (num10 == BlockProperties.BlockWildWheat.getID())
								{
									AManager<TerrainObjectManager>.getInstance().AddWildWheat(Coordinate.FromChunkBlock(new Vector3(k, num5, l), new Vector3(num6, 0f, num8)));
								}
								else if (num10 == BlockProperties.BlockWaterFlowing.getID())
								{
									num10 = 0;
								}
								chunkData.blocks[num6, 0, num8].blockType = num10;
								chunkData.blocks[num6, 0, num8].blockHP = BlockProperties.blocks[num10].getDurability();
								num8++;
							}
							num6++;
						}
					}
					for (int num11 = num3; num11 >= 0; num11--)
					{
						ChunkData chunkData2 = (array3[k, num11, l] = InitChunk(k, num11, l, num, 48));
						chunkData2.fullStone = true;
						for (int m = 0; m < chunkSize; m++)
						{
							for (int n = 0; n < chunkSize; n++)
							{
								chunkData2.blocks[m, 0, n].blockType = BlockProperties.BlockStone.getID();
								chunkData2.blocks[m, 0, n].blockHP = BlockProperties.BlockStone.getDurability();
							}
						}
					}
				}
			}
			cm.chunkArray = array3;
			int num12 = 0;
			for (int num13 = 0; num13 < 48; num13++)
			{
				for (int num14 = 0; num14 < num; num14++)
				{
					for (int num15 = 0; num15 < num; num15++)
					{
						if (array3[num14, num13, num15] == null)
						{
							instance.AddTextLine("Err: " + ++num12 + " " + num14 + " " + num13 + " " + num15);
						}
						else if (!array3[num14, num13, num15].fullAir && !array3[num14, num13, num15].fullStone)
						{
							cm.slabUpdateQueue.Enqueue(new Vector3i(num14, num13, num15));
						}
						else if (array3[num14, num13, num15].fullStone)
						{
							array3[num14, num13, num15].chunkObj.GetComponent<MeshFilter>().sharedMesh = cm.fullStoneMesh;
							array3[num14, num13, num15].chunkObj.GetComponent<Renderer>().enabled = false;
						}
					}
				}
			}
			AManager<WaterManager>.getInstance().ParseAllShores();
		}

		private ChunkData InitChunk(int cx, int cy, int cz, int chunksWide, int chunksTall)
		{
			ChunkData chunkData = new ChunkData();
			chunkData.chunkObj = UnityEngine.Object.Instantiate(cm.chunkObject, Vector3.zero, Quaternion.identity) as Transform;
			chunkData.chunkObj.GetComponent<MeshRenderer>().sharedMaterials = cm.materials;
			chunkData.chunkObj.GetComponent<Transform>().position = new Vector3(voxelSize * (float)chunkSize * (float)(cx - chunksWide / 2), voxelSize * (float)(cy - chunksTall / 2), voxelSize * (float)chunkSize * (float)(cz - chunksWide / 2));
			return chunkData;
		}
	}

	private class ChunkMetaSave : ISaveSection
	{
		private class xyz : IEqualityComparer<IBlockDataSave>
		{
			public bool Equals(IBlockDataSave x, IBlockDataSave y)
			{
				return object.ReferenceEquals(x, y);
			}

			public int GetHashCode(IBlockDataSave obj)
			{
				return obj.GetHashCode();
			}
		}

		private ChunkManager cm;

		public float priority => -70f;

		public ChunkMetaSave(ChunkManager chunkManager)
		{
			cm = chunkManager;
		}

		public void Load(Stream stream, ushort version)
		{
			cm.blockData.Clear();
			if (stream == null || version != 1)
			{
				return;
			}
			Type[] array = new Type[SaveHelper.GetUInt32(stream)];
			uint uInt = SaveHelper.GetUInt32(stream);
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i] = Type.GetType(SaveHelper.GetString(stream));
				}
				catch (Exception)
				{
				}
			}
			for (int j = 0; j < uInt; j++)
			{
				uint uInt2 = SaveHelper.GetUInt32(stream);
				ushort uInt3 = SaveHelper.GetUInt16(stream);
				byte[] array2 = new byte[SaveHelper.GetUInt16(stream)];
				int num;
				for (int k = 0; k < array2.Length; k += num)
				{
					num = stream.Read(array2, 0, array2.Length);
					if (num == 0)
					{
						throw new EndOfStreamException();
					}
				}
				if (array[uInt2] == null)
				{
					for (int num2 = SaveHelper.GetUInt16(stream); num2 > 0; num2--)
					{
						SaveHelper.GetInt16(stream);
						SaveHelper.GetInt16(stream);
						SaveHelper.GetInt16(stream);
					}
					continue;
				}
				IBlockData item = Activator.CreateInstance(array[uInt2], array2, uInt3) as IBlockData;
				for (int num3 = SaveHelper.GetUInt16(stream); num3 > 0; num3--)
				{
					Vector3i key = default(Vector3i);
					key.x = SaveHelper.GetInt16(stream);
					key.z = SaveHelper.GetInt16(stream);
					key.y = SaveHelper.GetInt16(stream);
					if (!cm.blockData.TryGetValue(key, out var value))
					{
						value = new List<IBlockData>();
						cm.blockData[key] = value;
					}
					value.Add(item);
				}
			}
		}

		public void Save(Stream stream, out ushort version)
		{
			version = 1;
			uint num = 0u;
			uint num2 = 0u;
			MemoryStream memoryStream = new MemoryStream();
			Dictionary<string, uint> dictionary = new Dictionary<string, uint>();
			Dictionary<IBlockDataSave, List<Vector3i>> dictionary2 = new Dictionary<IBlockDataSave, List<Vector3i>>(new xyz());
			foreach (KeyValuePair<Vector3i, List<IBlockData>> blockDatum in cm.blockData)
			{
				if (blockDatum.Value == null)
				{
					continue;
				}
				foreach (IBlockData item in blockDatum.Value)
				{
					if (item is IBlockDataSave key)
					{
						if (!dictionary2.TryGetValue(key, out var value))
						{
							value = new List<Vector3i>();
							dictionary2.Add(key, value);
						}
						value.Add(blockDatum.Key);
					}
				}
			}
			foreach (KeyValuePair<IBlockDataSave, List<Vector3i>> item2 in dictionary2)
			{
				num2++;
				string fullName = item2.Key.GetType().FullName;
				if (!dictionary.TryGetValue(fullName, out var value2))
				{
					value2 = num++;
					dictionary.Add(fullName, value2);
				}
				item2.Key.Save(out var bytes, out var version2);
				memoryStream.WriteBytes(SaveHelper.GetBytes(value2));
				memoryStream.WriteBytes(SaveHelper.GetBytes(version2));
				memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)bytes.Length));
				memoryStream.WriteBytes(bytes);
				memoryStream.WriteBytes(SaveHelper.GetBytes((ushort)item2.Value.Count));
				foreach (Vector3i item3 in item2.Value)
				{
					memoryStream.WriteBytes(SaveHelper.GetBytes((short)item3.x));
					memoryStream.WriteBytes(SaveHelper.GetBytes((short)item3.z));
					memoryStream.WriteBytes(SaveHelper.GetBytes((short)item3.y));
				}
			}
			stream.WriteBytes(SaveHelper.GetBytes((uint)dictionary.Count));
			stream.WriteBytes(SaveHelper.GetBytes(num2));
			foreach (string key2 in dictionary.Keys)
			{
				stream.WriteBytes(SaveHelper.GetBytes(key2));
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			SaveHelper.CopyStream(memoryStream, stream);
		}
	}

	private ChunkDataSave chunkDataSave;

	private ChunkMetaSave chunkMetaSave;

	public List<Transform> blockObjects;

	public Mesh fullStoneMesh;

	public Transform chunkObject;

	public ChunkData[,,] chunkArray;

	private Dictionary<Vector3i, List<IBlockData>> blockData = new Dictionary<Vector3i, List<IBlockData>>();

	public readonly Vector2i chunkSize = new Vector2i(32, 32);

	public Vector3i worldSize;

	public readonly float voxelSize = 0.2f;

	public Texture2D heightmap;

	public Texture2D sandMap;

	public Texture2D treeMap;

	public Texture2D dirtMap;

	public Texture2D wheatMap;

	public Texture2D stoneMap;

	public Texture2D riverMap;

	public int shownZLevel;

	private UniqueQueue<Vector3i> slabUpdateQueue = new UniqueQueue<Vector3i>();
	private int colorsHealTick;
	private int colorsHealPass;

	public Material[] materials { get; private set; }

	private void Start()
	{
		fullStoneMesh.subMeshCount = 3;
		materials = new Material[3];
		materials[0] = new Material(AManager<AssetManager>.getInstance().terrainShader);
		materials[1] = new Material(chunkObject.GetComponent<MeshRenderer>().sharedMaterials[1]);
		materials[0].SetTexture("_MainTex", AManager<TextureManager>.getInstance().mainTexture);
		materials[0].SetTextureScale("_MainTex", new Vector2(1f, 1f));
		materials[0].SetTextureOffset("_MainTex", new Vector2(0f, 0f));
		materials[0].SetTexture("_ShdeTex", AManager<TextureManager>.getInstance().mainTexture);
		materials[0].SetTextureScale("_ShdeTex", new Vector2(1f, 1f));
		materials[0].SetTextureOffset("_ShdeTex", new Vector2(0f, 0f));
		Texture2D texture2D = new Texture2D(1, 1);
		try
		{
			texture2D.LoadImage(File.ReadAllBytes(TextureManager.path + "/vanilla/water/water.png"));
		}
		catch (Exception)
		{
			AManager<GUIManager>.getInstance().AddTextLine("Could not load water at tiles/vanilla/water/water.png");
		}
		texture2D.filterMode = FilterMode.Point;
		materials[1].SetTexture("_MainTex", texture2D);
		materials[1].SetTextureScale("_MainTex", new Vector2(16f / (float)texture2D.width, 16f / (float)texture2D.height));
		materials[1].SetTextureOffset("_MainTex", new Vector2(0f, 0f));
		materials[2] = new Material(AManager<AssetManager>.getInstance().cutoutShader);
		materials[2].SetTexture("_MainTex", AManager<TextureManager>.getInstance().mainTexture);
		materials[2].SetTextureScale("_MainTex", new Vector2(1f, 1f));
		materials[2].SetTextureOffset("_MainTex", new Vector2(0f, 0f));
		MakeFullStoneSlab(fullStoneMesh);
		chunkDataSave = new ChunkDataSave(this);
		chunkMetaSave = new ChunkMetaSave(this);
		GameSave.sections.Add("vanilla.chunkdata", chunkDataSave);
		GameSave.sections.Add("vanilla.blockmeta", chunkMetaSave);
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
		// shortcut: a chunk mesh's color-buffer upload can silently fail under
		// VRAM pressure (e.g. a host holding ~12 GiB), leaving the GPU vertex
		// colours at zero: those faces sample the atlas sentinel corner and draw
		// as flat magenta/purple patches on the ground while the CPU side reads
		// back correct. Re-assign colors from the CPU side (forces a re-upload)
		// a few times over the first ~20 s so a later successful upload repairs
		// every chunk; upgrade to readback-verified uploads if it ever recurs.
		if (chunkArray != null && ++colorsHealTick % 60 == 0 && colorsHealPass < 8)
		{
			colorsHealPass++;
			int healed = 0;
			for (int i = 0; i < chunkArray.GetLength(0); i++)
			{
				for (int y = 0; y < chunkArray.GetLength(1); y++)
				{
					for (int j = 0; j < chunkArray.GetLength(2); j++)
					{
						ChunkData cd = chunkArray[i, y, j];
						if (cd == null || cd.chunkObj == null) continue;
						MeshFilter mf = cd.chunkObj.GetComponent<MeshFilter>();
						if (mf == null || mf.mesh == null) continue;
						Color[] cc = mf.mesh.colors;
						if (cc != null && cc.Length > 0) { mf.mesh.colors = cc; healed++; }
					}
				}
			}
			UnityEngine.Debug.Log("TNS_COLORHEAL pass=" + colorsHealPass + " chunks=" + healed);
		}
		int num = (int)Mathf.Pow(slabUpdateQueue.Count, 0.25f);
		for (int i = 0; i < num; i++)
		{
			if (slabUpdateQueue.Count <= 0)
			{
				break;
			}
			Vector3i vector3i = slabUpdateQueue.Dequeue();
			CreateMeshBlocks(rebuild: true, vector3i.x, vector3i.y, vector3i.z);
		}
	}

	private void MakeFullStoneSlab(Mesh mesh)
	{
		STVector texture = AManager<TextureManager>.getInstance().GetTexture("unknown");
		BlockRenderCords blockRenderCords = new BlockRenderCords();
		for (int i = 0; i < 32; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
				ref BlockRenderCords.Vertex reference = ref array[0];
				BlockRenderCords.Vertex vertex = new BlockRenderCords.Vertex
				{
					position = new Vector3(0 + i, 1f, 0 + j) * voxelSize,
					normal = new Vector3(0f, 1f, 0f)
				};
				Vector2 bR = texture.BR;
				float x = bR.x;
				Vector2 bR2 = texture.BR;
				vertex.color = new Vector4(x, bR2.y);
				reference = vertex;
				ref BlockRenderCords.Vertex reference2 = ref array[1];
				BlockRenderCords.Vertex vertex2 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0 + i, 1f, 1 + j) * voxelSize,
					normal = new Vector3(0f, 1f, 0f)
				};
				Vector2 tR = texture.TR;
				float x2 = tR.x;
				Vector2 tR2 = texture.TR;
				vertex2.color = new Vector4(x2, tR2.y);
				reference2 = vertex2;
				ref BlockRenderCords.Vertex reference3 = ref array[2];
				BlockRenderCords.Vertex vertex3 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1 + i, 1f, 1 + j) * voxelSize,
					normal = new Vector3(0f, 1f, 0f)
				};
				Vector2 tL = texture.TL;
				float x3 = tL.x;
				Vector2 tL2 = texture.TL;
				vertex3.color = new Vector4(x3, tL2.y);
				reference3 = vertex3;
				ref BlockRenderCords.Vertex reference4 = ref array[3];
				BlockRenderCords.Vertex vertex4 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1 + i, 1f, 0 + j) * voxelSize,
					normal = new Vector3(0f, 1f, 0f)
				};
				Vector2 bL = texture.BL;
				float x4 = bL.x;
				Vector2 bL2 = texture.BL;
				vertex4.color = new Vector4(x4, bL2.y);
				reference4 = vertex4;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array[0],
					v1 = array[1],
					v2 = array[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					v0 = array[1],
					v1 = array[2],
					v2 = array[3]
				});
			}
		}
		BlockRenderCords.GenerateMesh(mesh, blockRenderCords.triangles);
		mesh.Optimize();
		mesh.RecalculateBounds();
	}

	public IBlock GetBlock(Coordinate coordinate)
	{
		return new Block(coordinate);
	}

	public IBlock GetBlockOnTop(Coordinate coordinate)
	{
		return GetBlockOnTop(GetBlock(coordinate));
	}

	public IBlock GetBlockOnTop(IBlock block)
	{
		if (block.properties == BlockProperties.BlockAir)
		{
			while (true)
			{
				IBlock block2 = block.relative(0, -1, 0);
				if (!block2.inWorld)
				{
					break;
				}
				if (block2.properties != BlockProperties.BlockAir)
				{
					block = block2;
					break;
				}
				block = block2;
			}
		}
		else
		{
			while (true)
			{
				IBlock block3 = block.relative(0, 1, 0);
				if (!block3.inWorld || block3.properties == BlockProperties.BlockAir)
				{
					break;
				}
				block = block3;
			}
		}
		return block;
	}

	private bool setBlockMeta(Coordinate coordinate, IBlockData o, bool overwrite)
	{
		if (!isCoordInMap(coordinate))
		{
			throw new InvalidOperationException("Block is not in the world");
		}
		ChunkManager chunkManager = AManager<ChunkManager>.getInstance();
		Type type = o.GetType();
		if (!chunkManager.blockData.TryGetValue(coordinate.absolute, out var value))
		{
			value = new List<IBlockData>();
			chunkManager.blockData[coordinate.absolute] = value;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].GetType() == type)
			{
				if (overwrite)
				{
					value[i] = o;
					return true;
				}
				return false;
			}
		}
		value.Add(o);
		return true;
	}

	public Vector3[] Pick(Vector3 pos)
	{
		Vector3[] array = new Vector3[2];
		float x = pos.x;
		Vector2i vector2i = chunkSize;
		int num = (int)Mathf.Floor(x / ((float)vector2i.x * voxelSize) + (float)worldSize.x * 0.5f);
		int num2 = (int)Mathf.Floor(pos.y / (1f * voxelSize) + (float)worldSize.y * 0.5f);
		float z = pos.z;
		Vector2i vector2i2 = chunkSize;
		int num3 = (int)Mathf.Floor(z / ((float)vector2i2.z * voxelSize) + (float)worldSize.z * 0.5f);
		if (BrokenPosition(new Vector3(num, num2, num3), Vector3.zero))
		{
			return null;
		}
		float x2 = (int)Mathf.Floor((pos.x - chunkArray[num, num2, num3].chunkObj.transform.position.x) / voxelSize);
		float y = 0f;
		float z2 = (int)Mathf.Floor((pos.z - chunkArray[num, num2, num3].chunkObj.transform.position.z) / voxelSize);
		Vector3 vector = new Vector3(num, num2, num3);
		array[0] = vector;
		vector = new Vector3(x2, y, z2);
		array[1] = vector;
		return array;
	}

	public Vector3[] Pick(Vector3 pos, Vector3 dir, bool mousePick)
	{
		dir.Normalize();
		pos -= new Vector3(0f, 0.1f, 0f);
		float edgePosition = AManager<WorldManager>.getInstance().GetEdgePosition();
		if (pos.x < 0f - edgePosition - 0.1f || pos.x > edgePosition + 0.1f || pos.z > edgePosition + 0.1f || pos.z < 0f - edgePosition - 0.1f)
		{
			return null;
		}
		int num = 0;
		IBlock block;
		while (true)
		{
			num++;
			if (num > 1000)
			{
				return null;
			}
			pos += dir * voxelSize * 0.1f;
			block = GetBlock(Coordinate.FromWorld(pos));
			if (block.inWorld && block.properties != null)
			{
				int iD = block.properties.getID();
				if (iD != 97 && iD != 0 && (!mousePick || chunkArray[block.coordinate.chunk.x, block.coordinate.chunk.y, block.coordinate.chunk.z].chunkObj.GetComponent<Renderer>().enabled) && (!mousePick || iD != 80))
				{
					break;
				}
			}
		}
		pos -= dir * voxelSize * 0.8f;
		Coordinate coordinate = Coordinate.FromWorld(pos);
		if (!isCoordInMap(coordinate))
		{
			return null;
		}
		int num2 = coordinate.block.x - block.coordinate.block.x;
		Vector2i vector2i = chunkSize;
		float num3 = num2 + vector2i.x * (coordinate.chunk.x - block.coordinate.chunk.x);
		float num4 = coordinate.block.y - block.coordinate.block.y + 1 * (coordinate.chunk.y - block.coordinate.chunk.y);
		int num5 = coordinate.block.z - block.coordinate.block.z;
		Vector2i vector2i2 = chunkSize;
		float num6 = num5 + vector2i2.z * (coordinate.chunk.z - block.coordinate.chunk.z);
		if (((Mathf.Abs(num4) == 1f && Mathf.Abs(num3) == 1f) || (Mathf.Abs(num4) == 1f && Mathf.Abs(num6) == 1f)) && CheckEmpty(block.coordinate.chunk, block.coordinate.block, new Vector3(num3, 0f, num6), occlusion: false, water: false))
		{
			num4 = 0f;
		}
		Vector3[] array = new Vector3[3]
		{
			block.coordinate.chunk,
			block.coordinate.block,
			default(Vector3)
		};
		Vector3 vector = new Vector3(num3, num4, num6);
		array[2] = vector;
		return array;
	}

	public bool CheckEmpty(Vector3 cPos, Vector3 bPos, Vector3 check, bool occlusion, bool water)
	{
		Vector3 vector = cPos;
		Vector3 vector2 = bPos + check;
		if (Mathf.RoundToInt(vector2.x) < 0)
		{
			if ((int)vector.x == 0)
			{
				return true;
			}
			vector.x -= 1f;
			Vector2i vector2i = chunkSize;
			vector2.x = vector2i.x - 1;
		}
		else
		{
			int num = Mathf.RoundToInt(vector2.x);
			Vector2i vector2i2 = chunkSize;
			if (num > vector2i2.x - 1)
			{
				if ((int)vector.x == worldSize.x - 1)
				{
					return true;
				}
				vector.x += 1f;
				vector2.x = 0f;
			}
		}
		if (Mathf.RoundToInt(vector2.y) < 0)
		{
			if ((int)vector.y == 0)
			{
				return true;
			}
			vector.y -= 1f;
			vector2.y = 0f;
		}
		else if (Mathf.RoundToInt(vector2.y) > 0)
		{
			if ((int)vector.y == worldSize.y - 1)
			{
				return true;
			}
			vector.y += 1f;
			vector2.y = 0f;
		}
		if (Mathf.RoundToInt(vector2.z) < 0)
		{
			if ((int)vector.z == 0)
			{
				return true;
			}
			vector.z -= 1f;
			Vector2i vector2i3 = chunkSize;
			vector2.z = vector2i3.z - 1;
		}
		else
		{
			int num2 = Mathf.RoundToInt(vector2.z);
			Vector2i vector2i4 = chunkSize;
			if (num2 > vector2i4.z - 1)
			{
				if ((int)vector.z == worldSize.z - 1)
				{
					return true;
				}
				vector.z += 1f;
				vector2.z = 0f;
			}
		}
		if (occlusion)
		{
			if (Mathf.RoundToInt(vector2.y) > 0)
			{
				if (chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[Mathf.RoundToInt(vector2.x), Mathf.RoundToInt(vector2.y - 1f), Mathf.RoundToInt(vector2.z)].blockType == 64 || chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[Mathf.RoundToInt(vector2.x), Mathf.RoundToInt(vector2.y - 1f), Mathf.RoundToInt(vector2.z)].blockType == 63)
				{
					return false;
				}
			}
			else if (chunkArray[(int)vector.x, (int)vector.y - 1, (int)vector.z].blocks[Mathf.RoundToInt(vector2.x), 0, Mathf.RoundToInt(vector2.z)].blockType == 64 || chunkArray[(int)vector.x, (int)vector.y - 1, (int)vector.z].blocks[Mathf.RoundToInt(vector2.x), 0, Mathf.RoundToInt(vector2.z)].blockType == 63)
			{
				return false;
			}
		}
		int blockType = chunkArray[(int)vector.x, (int)vector.y, (int)vector.z].blocks[Mathf.RoundToInt(vector2.x), Mathf.RoundToInt(vector2.y), Mathf.RoundToInt(vector2.z)].blockType;
		if (blockType == BlockProperties.BlockAir.getID() || ((blockType == BlockProperties.BlockWater.getID() || blockType == BlockProperties.BlockWaterFlowing.getID()) && !water) || blockType == BlockProperties.BlockTechnical98.getID() || blockType == BlockProperties.BlockTechnical97.getID())
		{
			return true;
		}
		return false;
	}

	public void DeleteChunkData()
	{
		AManager<WaterManager>.getInstance().DeleteWater();
		blockData.Clear();
		for (int i = 0; i < worldSize.x; i++)
		{
			for (int j = 0; j < worldSize.z; j++)
			{
				for (int num = worldSize.y - 1; num >= 0; num--)
				{
					AManager<TerrainObjectManager>.getInstance().ClearAll();
					UnityEngine.Object.Destroy(chunkArray[i, num, j].chunkObj.GetComponent<MeshFilter>().mesh);
					UnityEngine.Object.Destroy(chunkArray[i, num, j].chunkObj.gameObject);
					chunkArray[i, num, j] = null;
				}
			}
		}
		chunkArray = null;
		GC.Collect();
	}

	public void CreateChunkData(Vector3i ws)
	{
		worldSize = ws;
		WaterManager waterManager = AManager<WaterManager>.getInstance();
		int x = worldSize.x;
		int z = worldSize.z;
		Vector2i vector2i = chunkSize;
		int x2 = vector2i.x;
		Vector2i vector2i2 = chunkSize;
		waterManager.InitWater(x, z, x2, vector2i2.z, voxelSize);
		chunkArray = new ChunkData[worldSize.x, worldSize.y, worldSize.z];
		bool[] array = new bool[BlockProperties.blocks.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BlockProperties blockProperties = BlockProperties.blocks[i];
			array[i] = blockProperties != null && !blockProperties.isTransparent();
		}
		ushort iD = BlockProperties.BlockAir.getID();
		ushort iD2 = BlockProperties.BlockGrass.getID();
		ushort iD3 = BlockProperties.BlockWildWheat.getID();
		ushort iD4 = BlockProperties.BlockStone.getID();
		ushort iD5 = BlockProperties.BlockSand.getID();
		ushort iD6 = BlockProperties.BlockDirt.getID();
		ushort iD7 = BlockProperties.BlockWater.getID();
		ushort iD8 = BlockProperties.BlockTreeBase.getID();
		ushort iD9 = BlockProperties.BlockShrubBase.getID();
		ushort iD10 = BlockProperties.BlockIronOre.getID();
		ushort iD11 = BlockProperties.BlockTinOre.getID();
		ushort iD12 = BlockProperties.BlockCopperOre.getID();
		ushort iD13 = BlockProperties.BlockCoalOre.getID();
		ushort iD14 = BlockProperties.BlockMithrilOre.getID();
		Noise component = AManager<WorldManager>.getInstance().gameObject.transform.GetComponent<Noise>();
		heightmap = component.texture;
		sandMap = component.riverSand;
		treeMap = component.treeMap;
		wheatMap = component.wheatMap;
		dirtMap = component.dirtMap;
		stoneMap = component.stoneMap;
		riverMap = component.rivers;
		for (int j = 0; j < worldSize.x; j++)
		{
			for (int k = 0; k < worldSize.z; k++)
			{
				for (int num = worldSize.y - 1; num >= 0; num--)
				{
					chunkArray[j, num, k] = new ChunkData();
					chunkArray[j, num, k].chunkObj = UnityEngine.Object.Instantiate(chunkObject, Vector3.zero, Quaternion.identity) as Transform;
					chunkArray[j, num, k].chunkObj.hideFlags = HideFlags.HideInHierarchy;
					chunkArray[j, num, k].chunkObj.GetComponent<MeshRenderer>().sharedMaterials = materials;
					Transform component2 = chunkArray[j, num, k].chunkObj.GetComponent<Transform>();
					float num2 = voxelSize;
					Vector2i vector2i3 = chunkSize;
					float num3 = num2 * (float)vector2i3.x * (float)j;
					float num4 = voxelSize;
					Vector2i vector2i4 = chunkSize;
					float x3 = num3 - num4 * (float)vector2i4.x * (float)worldSize.x / 2f;
					float y = voxelSize * 1f * (float)num - voxelSize * 1f * (float)worldSize.y / 2f;
					float num5 = voxelSize;
					Vector2i vector2i5 = chunkSize;
					float num6 = num5 * (float)vector2i5.z * (float)k;
					float num7 = voxelSize;
					Vector2i vector2i6 = chunkSize;
					component2.position = new Vector3(x3, y, num6 - num7 * (float)vector2i6.z * (float)worldSize.z / 2f);
					bool flag = true;
					bool flag2 = true;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						Vector2i vector2i7 = chunkSize;
						if (num9 >= vector2i7.x)
						{
							break;
						}
						int num10 = 0;
						while (true)
						{
							int num11 = num10;
							Vector2i vector2i8 = chunkSize;
							if (num11 >= vector2i8.z)
							{
								break;
							}
							for (int num12 = 0; num12 < 1; num12++)
							{
								int num13 = iD;
								Texture2D texture2D = heightmap;
								int num14 = num8;
								int num15 = j;
								Vector2i vector2i9 = chunkSize;
								int x4 = num14 + num15 * vector2i9.x;
								int num16 = num10;
								int num17 = k;
								Vector2i vector2i10 = chunkSize;
								float grayscale = texture2D.GetPixel(x4, num16 + num17 * vector2i10.z).grayscale;
								float num18 = num12;
								float num19 = 1f;
								float num20 = num;
								float num21 = 1f / (num19 * (float)(worldSize.y - 10));
								float num22 = (float)num12 + num20 * num19 * num21;
								if ((AManager<WorldManager>.getInstance().coast || AManager<WorldManager>.getInstance().river) && num22 < 0.15f)
								{
									num13 = iD7;
									flag = false;
								}
								if (num22 > grayscale)
								{
									if (num13 != iD7)
									{
										num13 = iD;
									}
								}
								else
								{
									flag = false;
									Texture2D texture2D2 = stoneMap;
									int num23 = num8;
									int num24 = j;
									Vector2i vector2i11 = chunkSize;
									int x5 = num23 + num24 * vector2i11.x;
									int num25 = num10;
									int num26 = k;
									Vector2i vector2i12 = chunkSize;
									if (texture2D2.GetPixel(x5, num25 + num26 * vector2i12.z).grayscale > 0.5f)
									{
										num13 = iD4;
									}
									else
									{
										if (AManager<WorldManager>.getInstance().coast || AManager<WorldManager>.getInstance().river)
										{
											Texture2D texture2D3 = sandMap;
											int num27 = num8;
											int num28 = j;
											Vector2i vector2i13 = chunkSize;
											int x6 = num27 + num28 * vector2i13.x;
											int num29 = num10;
											int num30 = k;
											Vector2i vector2i14 = chunkSize;
											if (texture2D3.GetPixel(x6, num29 + num30 * vector2i14.z).grayscale > 0.03f && num22 < 0.152f)
											{
												num13 = iD5;
												goto IL_06ba;
											}
										}
										Texture2D texture2D4 = wheatMap;
										int num31 = num8;
										int num32 = j;
										Vector2i vector2i15 = chunkSize;
										int x7 = num31 + num32 * vector2i15.x;
										int num33 = num10;
										int num34 = k;
										Vector2i vector2i16 = chunkSize;
										if (texture2D4.GetPixel(x7, num33 + num34 * vector2i16.z).grayscale > 0.5f && UnityEngine.Random.value < 0.5f)
										{
											num13 = iD3;
											if (chunkArray[j, num + 1, k].blocks[num8, num12, num10].blockType == iD7)
											{
												num13 = iD5;
											}
										}
										else
										{
											Texture2D texture2D5 = dirtMap;
											int num35 = num8;
											int num36 = j;
											Vector2i vector2i17 = chunkSize;
											int x8 = num35 + num36 * vector2i17.x;
											int num37 = num10;
											int num38 = k;
											Vector2i vector2i18 = chunkSize;
											if (texture2D5.GetPixel(x8, num37 + num38 * vector2i18.z).grayscale > 0.35f)
											{
												num13 = iD6;
												if (chunkArray[j, num + 1, k].blocks[num8, num12, num10].blockType == iD7)
												{
													num13 = iD5;
												}
											}
											else
											{
												num13 = iD2;
												int num39 = UnityEngine.Random.Range(0, 500);
												if (num39 < 10)
												{
													Texture2D texture2D6 = treeMap;
													int num40 = num8;
													int num41 = j;
													Vector2i vector2i19 = chunkSize;
													int x9 = num40 + num41 * vector2i19.x;
													int num42 = num10;
													int num43 = k;
													Vector2i vector2i20 = chunkSize;
													int num44 = (int)(texture2D6.GetPixel(x9, num42 + num43 * vector2i20.z).grayscale * AManager<WorldManager>.getInstance().trees * 100f);
													int num45 = UnityEngine.Random.Range(0, 101);
													if (num45 < num44)
													{
														num13 = iD8;
													}
												}
												else if (num39 == 10)
												{
													num13 = iD9;
												}
											}
										}
									}
								}
								goto IL_06ba;
								IL_06ba:
								chunkArray[j, num, k].blocks[num8, num12, num10].blockType = num13;
								BlockProperties blockProperties2 = BlockProperties.blocks[num13];
								if (blockProperties2 != null)
								{
									chunkArray[j, num, k].blocks[num8, num12, num10].blockHP = blockProperties2.getDurability();
								}
								if (num13 == iD2 || num13 == iD8 || num13 == iD9)
								{
									if (num != worldSize.y && chunkArray[j, num + 1, k].blocks[num8, num12, num10].blockType == iD7)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = 6;
									}
								}
								else if (num13 == iD7)
								{
									AManager<WaterManager>.getInstance().AddWaterBlock(new Vector3(j, num, k), new Vector3(num8, num12, num10), physics: false, fullBlock: true);
								}
								if (!CheckEmpty(new Vector3(j, num, k), new Vector3(num8, num12, num10), Vector3.up, occlusion: false, water: false) && num13 != iD7)
								{
									if (num13 == iD2 || num13 == iD6 || num13 == iD5 || num13 == iD8 || num13 == iD9 || num13 == iD3)
									{
										num13 = iD4;
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = num13;
									}
								}
								else
								{
									flag2 = false;
								}
								if (num13 == iD3)
								{
									AManager<TerrainObjectManager>.getInstance().AddWildWheat(Coordinate.FromChunkBlock(new Vector3(j, num, k), new Vector3(num8, num12, num10)));
								}
								if (num13 == iD4)
								{
									if (num <= 4 && (double)UnityEngine.Random.value <= 0.001)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = iD14;
									}
									int num46 = UnityEngine.Random.Range(0, 200);
									if ((float)num46 < AManager<WorldManager>.getInstance().mineralIron)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = iD10;
									}
									num46 = UnityEngine.Random.Range(0, 200);
									if ((float)num46 < AManager<WorldManager>.getInstance().mineralTin)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = iD11;
									}
									num46 = UnityEngine.Random.Range(0, 150);
									if ((float)num46 < AManager<WorldManager>.getInstance().mineralCopper)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = iD12;
									}
									num46 = UnityEngine.Random.Range(0, 150);
									if ((float)num46 < AManager<WorldManager>.getInstance().mineralCoal)
									{
										chunkArray[j, num, k].blocks[num8, num12, num10].blockType = iD13;
									}
								}
							}
							num10++;
						}
						num8++;
					}
					if (flag)
					{
						chunkArray[j, num, k].fullAir = true;
					}
					if (flag2)
					{
						chunkArray[j, num, k].fullStone = true;
					}
				}
			}
		}
		MapGenFillHoles(array);
		for (int l = 0; l < worldSize.x; l++)
		{
			for (int m = 0; m < worldSize.z; m++)
			{
				for (int n = 0; n < worldSize.y; n++)
				{
					if (chunkArray[l, n, m].fullStone || (n > 0 && chunkArray[l, n - 1, m].fullAir))
					{
						continue;
					}
					int num47 = 0;
					while (true)
					{
						int num48 = num47;
						Vector2i vector2i21 = chunkSize;
						if (num48 >= vector2i21.x)
						{
							break;
						}
						int num49 = 0;
						while (true)
						{
							int num50 = num49;
							Vector2i vector2i22 = chunkSize;
							if (num50 >= vector2i22.z)
							{
								break;
							}
							for (int num51 = 0; num51 < 1; num51++)
							{
								Coordinate coordinate = Coordinate.FromChunkBlock(l, n, m, num47, num51, num49);
								if (chunkArray[l, n, m].blocks[num47, num51, num49].blockType != iD)
								{
									continue;
								}
								uint num52 = 0u;
								IBlockData blockData = null;
								Coordinate coordinate2 = coordinate + Vector3i.up;
								if (isCoordInMap(coordinate2) && chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType != iD)
								{
									continue;
								}
								coordinate2 = coordinate + Vector3i.down;
								if (isCoordInMap(coordinate2) && !array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									continue;
								}
								coordinate2 = coordinate + Vector3i.forward + Vector3i.left;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52++;
								}
								coordinate2 = coordinate + Vector3i.forward;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 2;
								}
								coordinate2 = coordinate + Vector3i.forward + Vector3i.right;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 4;
								}
								coordinate2 = coordinate + Vector3i.right;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 8;
								}
								coordinate2 = coordinate + Vector3i.backward + Vector3i.right;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 16;
								}
								coordinate2 = coordinate + Vector3i.backward;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 32;
								}
								coordinate2 = coordinate + Vector3i.backward + Vector3i.left;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 64;
								}
								coordinate2 = coordinate + Vector3i.left;
								if (isCoordInMap(coordinate2) && array[chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType])
								{
									num52 += 128;
								}
								switch (num52)
								{
								case 2u:
								case 3u:
								case 6u:
								case 7u:
									blockData = new BlockDataVariant(6u);
									break;
								case 4u:
									blockData = new BlockDataVariant(4u);
									break;
								case 10u:
								case 11u:
								case 14u:
								case 15u:
								case 26u:
								case 27u:
								case 30u:
								case 31u:
									blockData = new BlockDataVariant(14u);
									break;
								case 8u:
								case 12u:
								case 24u:
								case 28u:
									blockData = new BlockDataVariant(12u);
									break;
								case 16u:
									blockData = new BlockDataVariant(8u);
									break;
								case 40u:
								case 44u:
								case 56u:
								case 60u:
								case 104u:
								case 108u:
								case 120u:
								case 124u:
									blockData = new BlockDataVariant(13u);
									break;
								case 32u:
								case 48u:
								case 96u:
								case 112u:
									blockData = new BlockDataVariant(9u);
									break;
								case 64u:
									blockData = new BlockDataVariant(1u);
									break;
								case 160u:
								case 161u:
								case 176u:
								case 177u:
								case 224u:
								case 225u:
								case 240u:
								case 241u:
									blockData = new BlockDataVariant(11u);
									break;
								case 128u:
								case 129u:
								case 192u:
								case 193u:
									blockData = new BlockDataVariant(3u);
									break;
								case 1u:
									blockData = new BlockDataVariant(2u);
									break;
								case 130u:
								case 131u:
								case 134u:
								case 135u:
								case 194u:
								case 195u:
								case 198u:
								case 199u:
									blockData = new BlockDataVariant(7u);
									break;
								}
								if (blockData != null)
								{
									setBlockMeta(coordinate, blockData, overwrite: true);
									int num53 = iD4;
									coordinate2 = coordinate + Vector3i.down;
									if (isCoordInMap(coordinate2))
									{
										num53 = chunkArray[coordinate2.chunk.x, coordinate2.chunk.y, coordinate2.chunk.z].blocks[coordinate2.block.x, coordinate2.block.y, coordinate2.block.z].blockType;
									}
									if (num53 == iD2)
									{
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeGrass.getID();
										chunkArray[l, n, m].fullAir = false;
									}
									else if (num53 == iD8)
									{
										chunkArray[l, n - 1, m].blocks[num47, num51, num49].blockType = iD2;
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeGrass.getID();
										chunkArray[l, n, m].fullAir = false;
									}
									else if (num53 == iD3)
									{
										chunkArray[l, n - 1, m].blocks[num47, num51, num49].blockType = iD2;
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeGrass.getID();
										AManager<TerrainObjectManager>.getInstance().RemoveWildWheat(Coordinate.FromChunkBlock(new Vector3(l, n, m), new Vector3(num47, num51, num49)));
										chunkArray[l, n, m].fullAir = false;
									}
									else if (num53 == iD6)
									{
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeDirt.getID();
										chunkArray[l, n, m].fullAir = false;
									}
									else if (num53 == iD5)
									{
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeSand.getID();
										chunkArray[l, n, m].fullAir = false;
									}
									else
									{
										chunkArray[l, n, m].blocks[num47, num51, num49].blockType = BlockProperties.SlopeStone.getID();
										chunkArray[l, n, m].fullAir = false;
									}
								}
							}
							num49++;
						}
						num47++;
					}
				}
			}
		}
		for (int num54 = 0; num54 < worldSize.x; num54++)
		{
			for (int num55 = 0; num55 < worldSize.z; num55++)
			{
				for (int num56 = 0; num56 < worldSize.y; num56++)
				{
					if (!chunkArray[num54, num56, num55].fullAir && !chunkArray[num54, num56, num55].fullStone)
					{
						CreateMeshBlocks(rebuild: false, num54, num56, num55);
						chunkArray[num54, num56, num55].Show();
					}
					else if (chunkArray[num54, num56, num55].fullStone)
					{
						chunkArray[num54, num56, num55].chunkObj.GetComponent<MeshFilter>().mesh = fullStoneMesh;
						chunkArray[num54, num56, num55].chunkObj.GetComponent<Renderer>().enabled = false;
					}
				}
			}
		}
		AManager<WaterManager>.getInstance().ParseAllShores();
	}

	private void MapGenFillHoles(bool[] solid)
	{
		for (int i = 0; i < worldSize.x; i++)
		{
			for (int j = 0; j < worldSize.z; j++)
			{
				for (int k = 0; k < worldSize.y; k++)
				{
					if (chunkArray[i, k, j].fullAir || chunkArray[i, k, j].fullStone)
					{
						continue;
					}
					int num = 0;
					while (true)
					{
						int num2 = num;
						Vector2i vector2i = chunkSize;
						if (num2 >= vector2i.x)
						{
							break;
						}
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							Vector2i vector2i2 = chunkSize;
							if (num4 >= vector2i2.z)
							{
								break;
							}
							MapGenFillHolesRecursive(solid, Coordinate.FromChunkBlock(i, k, j, num, 0, num3));
							num3++;
						}
						num++;
					}
				}
			}
		}
	}

	private void MapGenFillHolesRecursive(bool[] solid, Coordinate c)
	{
		uint num = 0u;
		if (!isCoordInMap(c) || chunkArray[c.chunk.x, c.chunk.y, c.chunk.z].blocks[c.block.x, c.block.y, c.block.z].blockType != BlockProperties.BlockAir.getID())
		{
			return;
		}
		Coordinate coordinate = c + Vector3i.forward;
		if (isCoordInMap(coordinate) && solid[chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType])
		{
			num++;
		}
		coordinate = c + Vector3i.right;
		if (isCoordInMap(coordinate) && solid[chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType])
		{
			num += 2;
		}
		coordinate = c + Vector3i.backward;
		if (isCoordInMap(coordinate) && solid[chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType])
		{
			num += 4;
		}
		coordinate = c + Vector3i.left;
		if (isCoordInMap(coordinate) && solid[chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType])
		{
			num += 8;
		}
		if (num.CountBits() < 3 && num != 5 && num != 10)
		{
			return;
		}
		int blockType = 8;
		coordinate = c + Vector3i.down;
		if (isCoordInMap(coordinate))
		{
			int blockType2 = chunkArray[coordinate.chunk.x, coordinate.chunk.y, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].blockType;
			if (solid[blockType2])
			{
				blockType = blockType2;
			}
		}
		chunkArray[c.chunk.x, c.chunk.y, c.chunk.z].blocks[c.block.x, c.block.y, c.block.z].blockType = blockType;
		MapGenFillHolesRecursive(solid, c + Vector3i.forward);
		MapGenFillHolesRecursive(solid, c + Vector3i.backward);
		MapGenFillHolesRecursive(solid, c + Vector3i.left);
		MapGenFillHolesRecursive(solid, c + Vector3i.right);
	}

	public bool BlockTouchingWater(Coordinate coordinate)
	{
		if (GetBlock(coordinate + Vector3i.up).properties is BlockWater)
		{
			return true;
		}
		if (GetBlock(coordinate + Vector3i.left).properties is BlockWater)
		{
			return true;
		}
		if (GetBlock(coordinate + Vector3i.right).properties is BlockWater)
		{
			return true;
		}
		if (GetBlock(coordinate + Vector3i.forward).properties is BlockWater)
		{
			return true;
		}
		if (GetBlock(coordinate + Vector3i.backward).properties is BlockWater)
		{
			return true;
		}
		return false;
	}

	public bool BlockTouchingLand(Coordinate coordinate)
	{
		if (!(GetBlock(coordinate + Vector3i.up).properties is BlockAir))
		{
			return false;
		}
		if (!(GetBlock(coordinate + Vector3i.left).properties is BlockWater))
		{
			return true;
		}
		if (!(GetBlock(coordinate + Vector3i.right).properties is BlockWater))
		{
			return true;
		}
		if (!(GetBlock(coordinate + Vector3i.forward).properties is BlockWater))
		{
			return true;
		}
		if (!(GetBlock(coordinate + Vector3i.backward).properties is BlockWater))
		{
			return true;
		}
		return false;
	}

	public void RebuildAllChunks()
	{
		for (int i = 0; i < worldSize.x; i++)
		{
			for (int j = 0; j < worldSize.z; j++)
			{
				for (int k = 0; k < worldSize.y; k++)
				{
					if (!chunkArray[i, k, j].fullStone && !chunkArray[i, k, j].fullAir)
					{
						slabUpdateQueue.Enqueue(new Vector3i(i, k, j));
					}
					else if (chunkArray[i, k, j].fullStone)
					{
						chunkArray[i, k, j].chunkObj.GetComponent<MeshFilter>().mesh = fullStoneMesh;
					}
				}
			}
		}
	}

	public void CreateMeshBlocks(bool rebuild, int chunk_x, int chunk_y, int chunk_z)
	{
		if (chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<MeshFilter>().sharedMesh != fullStoneMesh)
		{
			UnityEngine.Object.DestroyImmediate(chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<MeshFilter>().sharedMesh, allowDestroyingAssets: true);
		}
		chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<Renderer>().castShadows = true;
		chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<MeshRenderer>().sharedMaterials = materials;
		chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<MeshFilter>().mesh.Clear();
		Mesh sharedMesh = chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.GetComponent<MeshFilter>().sharedMesh;
		Vector3 zero = Vector3.zero;
		bool flag = AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().firstPersonUnit != null;
		List<BlockRenderCords.Triangle> list = new List<BlockRenderCords.Triangle>();
		Vector2i vector2i = chunkSize;
		int x = vector2i.x;
		Vector2i vector2i2 = chunkSize;
		Transform[,] array = new Transform[x, vector2i2.z];
		Vector3 vector = new Vector3(0.5f, 0f, 0.5f);
		foreach (Transform childObject in chunkArray[chunk_x, chunk_y, chunk_z].childObjects)
		{
			Vector3 vector2 = childObject.localPosition / voxelSize - vector;
			array[(int)vector2.x, (int)vector2.z] = childObject;
		}
		chunkArray[chunk_x, chunk_y, chunk_z].childObjects.Clear();
		int num = 0;
		while (true)
		{
			int num2 = num;
			Vector2i vector2i3 = chunkSize;
			if (num2 >= vector2i3.x)
			{
				break;
			}
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				Vector2i vector2i4 = chunkSize;
				if (num4 >= vector2i4.z)
				{
					break;
				}
				IBlock block = GetBlock(Coordinate.FromChunkBlock(chunk_x, chunk_y, chunk_z, num, 0, num3));
				BlockProperties blockProperties = block.properties ?? BlockProperties.BlockAir;
				if (!rebuild)
				{
					switch (blockProperties.getID())
					{
					case 64:
					{
						Transform transform2 = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().tree, Vector3.zero, Quaternion.identity) as Transform;
						transform2.transform.parent = chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.transform;
						transform2.localPosition = new Vector3(((float)num + 0.5f) * voxelSize, 1f * voxelSize, ((float)num3 + 0.5f) * voxelSize);
						transform2.GetComponent<TreeFlora>().blockPos = new Vector3(num, 0f, num3);
						transform2.GetComponent<TreeFlora>().chunkPos = new Vector3(chunk_x, chunk_y, chunk_z);
						transform2.GetComponent<TreeFlora>().health = UnityEngine.Random.Range(85, 100);
						AManager<TerrainObjectManager>.getInstance().AddTree(transform2.GetComponent<TreeFlora>());
						transform2.GetComponent<TreeFlora>().Init();
						break;
					}
					case 63:
					{
						Transform transform = UnityEngine.Object.Instantiate(AManager<AssetManager>.getInstance().shrub, Vector3.zero, Quaternion.identity) as Transform;
						transform.transform.parent = chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.transform;
						transform.localPosition = new Vector3(((float)num + 0.5f) * voxelSize, 1f * voxelSize, ((float)num3 + 0.5f) * voxelSize);
						transform.GetComponent<Shrub>().blockPos = new Vector3(num, 0f, num3);
						transform.GetComponent<Shrub>().chunkPos = new Vector3(chunk_x, chunk_y, chunk_z);
						AManager<TerrainObjectManager>.getInstance().AddShrub(transform.GetComponent<Shrub>());
						transform.GetComponent<Shrub>().Init(loadGame: false);
						break;
					}
					}
				}
				zero = new Vector3(num, 0f, num3);
				BlockRenderCords blockRenderCords = blockProperties.getBlockRenderCords(block, ref array[num, num3]);
				if (array[num, num3] != null)
				{
					chunkArray[chunk_x, chunk_y, chunk_z].childObjects.Add(array[num, num3]);
					array[num, num3].parent = chunkArray[chunk_x, chunk_y, chunk_z].chunkObj.transform;
					array[num, num3].localPosition = new Vector3((float)num + 0.5f, 0f, (float)num3 + 0.5f) * voxelSize;
				}
				if (blockRenderCords != null)
				{
					foreach (BlockRenderCords.Triangle triangle2 in blockRenderCords.triangles)
					{
						BlockRenderCords.Triangle triangle = triangle2;
						triangle.v0.position = (triangle2.v0.position + zero) * voxelSize;
						triangle.v1.position = (triangle2.v1.position + zero) * voxelSize;
						triangle.v2.position = (triangle2.v2.position + zero) * voxelSize;
						list.Add(triangle);
					}
				}
				num3++;
			}
			num++;
		}
		if (chunk_y < shownZLevel)
		{
			chunkArray[chunk_x, chunk_y, chunk_z].Show();
		}
		else
		{
			chunkArray[chunk_x, chunk_y, chunk_z].Hide();
		}
		BlockRenderCords.GenerateMesh(sharedMesh, list);
		sharedMesh.bounds = new Bounds(new Vector3(3.2f, 0.1f, 3.2f), new Vector3(6.4f, 0.2f, 6.4f));
	}

	public Coordinate[] GetAllNeighborPositions(Coordinate coord)
	{
		return GetAllNeighborPositions(coord, 1, 3);
	}

	public Coordinate[] GetAllNeighborPositions(Coordinate coord, int aboveLimit)
	{
		return GetAllNeighborPositions(coord, aboveLimit, 3);
	}

	public Coordinate[] GetAllNeighborPositions(Coordinate coord, int aboveLimit, int belowLimit)
	{
		IBlock block = GetBlock(coord);
		List<Coordinate> list = new List<Coordinate>();
		int iD = BlockProperties.BlockAir.getID();
		int iD2 = BlockProperties.BlockWater.getID();
		int iD3 = BlockProperties.BlockWaterFlowing.getID();
		IBlock block2 = block.relative(0, 0, 0);
		for (int i = 1; i <= aboveLimit; i++)
		{
			if (!block2.relative(0, i, 0).properties.canUnitWalkThrough())
			{
				aboveLimit = i - 1;
				break;
			}
		}
		for (int j = -1; j <= 1; j++)
		{
			for (int k = -1; k <= 1; k++)
			{
				for (int l = -belowLimit; l < aboveLimit; l++)
				{
					if (j != 0 || l < -2 || k != 0)
					{
						IBlock block3 = block.relative(j, l, k);
						int iD4 = block3.properties.getID();
						if (iD4 != iD2 && iD4 != iD3 && block3.properties.canUnitWalkOn() && block3.relative(0, 1, 0).properties.canUnitWalkThrough() && block3.relative(0, 2, 0).properties.canUnitWalkThrough())
						{
							list.Add(block3.coordinate + Vector3i.up);
						}
					}
				}
			}
		}
		return list.ToArray();
	}

	public Vector3 GetEmptyNeighborPosition(Vector3 cPos, Vector3 bPos, Vector3 direction, bool noWater)
	{
		Coordinate coordinate = Coordinate.FromChunkBlock(cPos, bPos);
		do
		{
			int iD = GetBlock(coordinate + (Vector3i)direction).properties.getID();
			int iD2 = GetBlock(coordinate + (Vector3i)direction + Vector3i.up).properties.getID();
			int iD3 = GetBlock(coordinate + (Vector3i)direction + Vector3i.down).properties.getID();
			int iD4 = GetBlock(coordinate + (Vector3i)direction + Vector3i.down + Vector3i.down).properties.getID();
			if (iD == -98 || iD3 == -98)
			{
				return Vector3.zero;
			}
			if (noWater && iD == 80)
			{
				for (int i = 0; i < 6; i++)
				{
					direction += Vector3.up;
					iD = GetBlock(coordinate + (Vector3i)direction).properties.getID();
					iD2 = GetBlock(coordinate + (Vector3i)direction + Vector3i.up).properties.getID();
					iD3 = GetBlock(coordinate + (Vector3i)direction + Vector3i.down).properties.getID();
					if (iD != 0)
					{
						break;
					}
					if (i == 5)
					{
						return Vector3.zero;
					}
				}
			}
			if (iD != 0)
			{
				if (iD3 == 0 && iD4 == 0)
				{
					direction += Vector3.down + Vector3.down;
				}
				else
				{
					direction += Vector3.up;
				}
			}
			else
			{
				if (iD != 0)
				{
					continue;
				}
				if (iD3 == 0)
				{
					direction += Vector3.down;
					continue;
				}
				if (iD3 != 0 && iD2 == 0 && (iD3 != 80 || !noWater))
				{
					return direction;
				}
				if ((iD3 != 0 && iD2 != 0) || iD3 != 0 || (iD3 == 80 && noWater))
				{
					return Vector3.zero;
				}
			}
		}
		while (!(cPos.y + direction.y < 1f) && !(cPos.y + direction.y > (float)(worldSize.y - 2)));
		return Vector3.zero;
	}

	public bool WalkableNeighbor(Vector3 cPos, Vector3 bPos, bool climbWalls, bool excludeWater, bool workCheck, bool underWater)
	{
		if (WalkableBlock(cPos, bPos, Vector3.left, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.right, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.forward, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.back, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.back + Vector3.left, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.back + Vector3.right, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.forward + Vector3.left, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		if (WalkableBlock(cPos, bPos, Vector3.forward + Vector3.right, climbWalls, excludeWater, workCheck, underWater) != -1)
		{
			return true;
		}
		return false;
	}

	public bool CheckForFarmBlock(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return false;
		}
		return chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].isFarm;
	}

	public bool CheckForRoadBlock(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return false;
		}
		return chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].isRoad;
	}

	public bool CheckForLivestockBlock(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return false;
		}
		return chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].isLivestock;
	}

	public bool BlockBeingWorked(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return false;
		}
		return chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].beingWorked;
	}

	public bool BlockBeingWorked(Coordinate coord)
	{
		Vector3i chunk = coord.chunk;
		Vector3i block = coord.block;
		return chunkArray[chunk.x, chunk.y, chunk.z].blocks[block.x, block.y, block.z].beingWorked;
	}

	public void NodeList(Vector3 cPos, Vector3 bPos, bool open)
	{
		if (normalizeCoordinates(cPos, bPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].closedNode = open;
		}
	}

	public bool NodeOnList(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return true;
		}
		return chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].closedNode;
	}

	public bool BlockObstructed(Coordinate coord, List<Collider> unitColliders)
	{
		LayerMask layerMask = 3840;
		Collider[] array = Physics.OverlapSphere(coord.world + new Vector3(0f, 0.1f, 0f), 0.05f, ~(int)layerMask);
		if (array.Length == 0)
		{
			return false;
		}
		Collider[] array2 = array;
		foreach (Collider item in array2)
		{
			if (!unitColliders.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool BlockObstructed(Coordinate coord)
	{
		LayerMask layerMask = 3840;
		Collider[] array = Physics.OverlapSphere(coord.world + new Vector3(0f, 0.1f, 0f), 0.05f, ~(int)layerMask);
		return array.Length > 0;
	}

	public int WalkableBlock(Vector3 cPos, Vector3 bPos, Vector3 check, bool climbWalls, bool cantWalkonWater, bool workCheck, bool underWater)
	{
		return WalkableBlock(cPos, bPos, check, climbWalls, cantWalkonWater, workCheck, underWater, new List<Collider>());
	}

	public int WalkableBlock(Vector3 cPos, Vector3 bPos, Vector3 check, bool climbWalls, bool cantWalkonWater, bool workCheck, bool underWater, Collider ignoreCollider)
	{
		return WalkableBlock(cPos, bPos, check, climbWalls, cantWalkonWater, workCheck, underWater, new List<Collider> { ignoreCollider });
	}

	public int WalkableBlock(Vector3 cPos, Vector3 bPos, Vector3 check, bool climbWalls, bool cantWalkonWater, bool workCheck, bool underWater, List<Collider> ignoreColliders)
	{
		while (bPos.x < 0f)
		{
			cPos.x -= 1f;
			Vector2i vector2i = chunkSize;
			bPos.x = (float)vector2i.x + bPos.x;
		}
		while (true)
		{
			float x = bPos.x;
			Vector2i vector2i2 = chunkSize;
			if (x > (float)(vector2i2.x - 1))
			{
				cPos.x += 1f;
				float x2 = bPos.x;
				Vector2i vector2i3 = chunkSize;
				bPos.x = x2 - (float)vector2i3.x;
				continue;
			}
			break;
		}
		while (bPos.z < 0f)
		{
			cPos.z -= 1f;
			Vector2i vector2i4 = chunkSize;
			bPos.z = (float)vector2i4.z + bPos.z;
		}
		while (true)
		{
			float z = bPos.z;
			Vector2i vector2i5 = chunkSize;
			if (!(z > (float)(vector2i5.z - 1)))
			{
				break;
			}
			cPos.z += 1f;
			float z2 = bPos.z;
			Vector2i vector2i6 = chunkSize;
			bPos.z = z2 - (float)vector2i6.z;
		}
		if (cPos.x == 0f && bPos.x + check.x < 0f)
		{
			return -1;
		}
		if (cPos.x == (float)(worldSize.x - 1))
		{
			float num = bPos.x + check.x;
			Vector2i vector2i7 = chunkSize;
			if (num > (float)(vector2i7.x - 1))
			{
				return -1;
			}
		}
		if (cPos.z == 0f && bPos.z + check.z < 0f)
		{
			return -1;
		}
		if (cPos.z == (float)(worldSize.z - 1))
		{
			float num2 = bPos.z + check.z;
			Vector2i vector2i8 = chunkSize;
			if (num2 > (float)(vector2i8.z - 1))
			{
				return -1;
			}
		}
		if (NodeOnList(cPos, bPos, check))
		{
			return -1;
		}
		Coordinate coordinate = Coordinate.FromChunkBlock(cPos, bPos);
		int num3 = GetBlock(coordinate + Vector3i.down).properties.getID();
		int num4 = GetBlock(coordinate + (Vector3i)check).properties.getID();
		int num5 = GetBlock(coordinate + (Vector3i)check + Vector3i.down).properties.getID();
		int num6 = GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.down).properties.getID();
		int num7 = GetBlock(coordinate + (Vector3i)check + Vector3i.up).properties.getID();
		int num8 = GetBlock(coordinate + (Vector3i)check + Vector3i.up + Vector3i.up).properties.getID();
		if (underWater)
		{
			if (num3 == 80)
			{
				num3 = 0;
			}
			if (num4 == 80)
			{
				num4 = 0;
			}
			if (num5 == 80)
			{
				num5 = 0;
			}
			if (num6 == 80)
			{
				num6 = 0;
			}
			if (num7 == 80)
			{
				num7 = 0;
			}
			if (num8 == 80)
			{
				num8 = 0;
			}
		}
		if (cantWalkonWater && !underWater && !workCheck && (num4 == 80 || (num4 == 0 && num5 == 80)))
		{
			return -1;
		}
		if (num4 == 97 || num4 == 61)
		{
			num4 = 0;
		}
		if (num5 == 97 || num5 == 61)
		{
			num5 = 0;
		}
		if (num6 == 97 || num6 == 61)
		{
			num6 = 0;
		}
		if (num7 == 97 || num7 == 61)
		{
			num7 = 0;
		}
		if (num8 == 97 || num8 == 61)
		{
			num8 = 0;
		}
		if (BlockObstructed(Coordinate.FromChunkBlock(cPos, bPos + check), ignoreColliders))
		{
			return -1;
		}
		if (BlockBeingWorked(cPos, bPos, check) || BlockBeingWorked(cPos + Vector3.down, bPos, check))
		{
			return -1;
		}
		if (num4 == 98 || num5 == 98)
		{
			return -1;
		}
		if (num7 != 0 && num5 != 0 && num4 == 0)
		{
			return -1;
		}
		if ((num4 <= 65 && num4 >= 62) || (num7 <= 65 && num7 >= 62) || (num5 <= 65 && num5 >= 62))
		{
			return -1;
		}
		bool flag = false;
		if (Mathf.Abs(check.x) == 1f && Mathf.Abs(check.z) == 1f)
		{
			flag = true;
			if (check.x > 0f)
			{
				if (check.z > 0f)
				{
					int iD = GetBlock(coordinate + (Vector3i)check + Vector3i.left).properties.getID();
					int iD2 = GetBlock(coordinate + (Vector3i)check + Vector3i.backward).properties.getID();
					if ((iD != 0 && iD != 97) || (iD2 != 0 && iD2 != 97))
					{
						return -1;
					}
				}
				else
				{
					int iD3 = GetBlock(coordinate + (Vector3i)check + Vector3i.left).properties.getID();
					int iD4 = GetBlock(coordinate + (Vector3i)check + Vector3i.forward).properties.getID();
					if ((iD3 != 0 && iD3 != 97) || (iD4 != 0 && iD4 != 97))
					{
						return -1;
					}
				}
			}
			else if (check.z > 0f)
			{
				int iD5 = GetBlock(coordinate + (Vector3i)check + Vector3i.right).properties.getID();
				int iD6 = GetBlock(coordinate + (Vector3i)check + Vector3i.backward).properties.getID();
				if ((iD5 != 0 && iD5 != 97) || (iD6 != 0 && iD6 != 97))
				{
					return -1;
				}
			}
			else
			{
				int iD7 = GetBlock(coordinate + (Vector3i)check + Vector3i.right).properties.getID();
				int iD8 = GetBlock(coordinate + (Vector3i)check + Vector3i.forward).properties.getID();
				if ((iD7 != 0 && iD7 != 97) || (iD8 != 0 && iD8 != 97))
				{
					return -1;
				}
			}
		}
		if (num4 != 0)
		{
			if (climbWalls)
			{
				int num9 = 0;
				while (num4 != 0)
				{
					num9++;
					num4 = GetBlock(coordinate + (Vector3i)check + Vector3i.up * num9).properties.getID();
					if (GetBlock(coordinate + Vector3i.up * num9).properties.getID() != 0)
					{
						return -1;
					}
				}
				return 100 + num9;
			}
			if (num7 != 0)
			{
				return -1;
			}
			if (num8 == 0 && !NodeOnList(cPos + Vector3.up, bPos, check) && (workCheck || num3 != 80))
			{
				return 1;
			}
			return -1;
		}
		if (num5 == 0)
		{
			switch (num6)
			{
			case -99:
				return -1;
			case 0:
				if (workCheck)
				{
					if (GetBlock(coordinate + (Vector3i)check + Vector3i.down * 3).properties.getID() == 0)
					{
						return -1;
					}
					return 1;
				}
				if (climbWalls)
				{
					int num10 = 0;
					while (num4 == 0)
					{
						check += Vector3.down;
						num10++;
						num4 = GetBlock(coordinate + (Vector3i)check).properties.getID();
					}
					return -100 - num10;
				}
				return -1;
			default:
				if (num6 != 80 && !NodeOnList(cPos + Vector3.down, bPos, check))
				{
					if (flag)
					{
						if (check.x > 0f)
						{
							if (check.z > 0f)
							{
								if (GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.left).properties.getID() != 0 || GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.backward).properties.getID() != 0)
								{
									return -1;
								}
							}
							else if (GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.left).properties.getID() != 0 || GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.forward).properties.getID() != 0)
							{
								return -1;
							}
						}
						else if (check.z > 0f)
						{
							if (GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.right).properties.getID() != 0 || GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.backward).properties.getID() != 0)
							{
								return -1;
							}
						}
						else if (GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.right).properties.getID() != 0 || GetBlock(coordinate + (Vector3i)check + Vector3i.down + Vector3i.forward).properties.getID() != 0)
						{
							return -1;
						}
						return 2;
					}
					return 2;
				}
				goto case 62;
			case 62:
			case 63:
			case 64:
			case 65:
				return -1;
			}
		}
		return 0;
	}

	public Transform GetObjAtPosition(Vector3 cPos, Vector3 bPos, Vector3 checkPos)
	{
		if (!normalizeCoordinates(cPos, bPos + checkPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return null;
		}
		Vector3 vector = new Vector3(((float)blockX + 0.5f) * voxelSize, (float)blockY * voxelSize, ((float)blockZ + 0.5f) * voxelSize);
		foreach (Transform childObject in chunkArray[chunkX, chunkY, chunkZ].childObjects)
		{
			if (childObject.localPosition == vector)
			{
				return childObject;
			}
		}
		return null;
	}

	public void RemoveObj(int chunk_x, int chunk_y, int chunk_z, int x, int y, int z, int val, bool fire)
	{
		Vector3 vector = new Vector3((float)x * voxelSize, (float)y * voxelSize, (float)z * voxelSize);
		vector.x += voxelSize / 2f;
		vector.z += voxelSize / 2f;
		if ((val < -40 && val > -57) || val == -19 || val == -75 || val == -76 || val == -60)
		{
			for (int i = 0; i < chunkArray[chunk_x, chunk_y, chunk_z].childObjects.Count; i++)
			{
				if (chunkArray[chunk_x, chunk_y, chunk_z].childObjects[i].localPosition == vector)
				{
					UnityEngine.Object.Destroy(chunkArray[chunk_x, chunk_y, chunk_z].childObjects[i].gameObject);
					chunkArray[chunk_x, chunk_y, chunk_z].childObjects.RemoveAt(i);
				}
			}
		}
		if (fire && CheckForFarmBlock(new Vector3(chunk_x, chunk_y, chunk_z), new Vector3(x, y, z), Vector3.zero))
		{
			AManager<DesignManager>.getInstance().ChangeFarmState(new Vector3(chunk_x, chunk_y, chunk_z), new Vector3(x, y, z), -99);
		}
	}

	public void BreakFullStone(Vector3 cPos)
	{
		int num = 0;
		while (true)
		{
			int num2 = num;
			Vector2i vector2i = chunkSize;
			if (num2 >= vector2i.x)
			{
				break;
			}
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				Vector2i vector2i2 = chunkSize;
				if (num4 >= vector2i2.z)
				{
					break;
				}
				if (cPos.y <= 4f && (double)UnityEngine.Random.value <= 0.001)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = BlockProperties.BlockMithrilOre.getID();
				}
				int num5 = UnityEngine.Random.Range(0, 500);
				if (num5 < 1 && cPos.y < 8f)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 71;
				}
				num5 = UnityEngine.Random.Range(0, 500);
				if (num5 < 3 && cPos.y < 24f)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 70;
				}
				num5 = UnityEngine.Random.Range(0, 100);
				if ((float)num5 < AManager<WorldManager>.getInstance().mineralIron)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 69;
				}
				num5 = UnityEngine.Random.Range(0, 100);
				if ((float)num5 < AManager<WorldManager>.getInstance().mineralTin)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 68;
				}
				num5 = UnityEngine.Random.Range(0, 100);
				if ((float)num5 < AManager<WorldManager>.getInstance().mineralCopper)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 67;
				}
				num5 = UnityEngine.Random.Range(0, 100);
				if ((float)num5 < AManager<WorldManager>.getInstance().mineralCoal)
				{
					chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].blocks[num, 0, num3].blockType = 66;
				}
				num3++;
			}
			num++;
		}
		chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].fullStone = false;
		chunkArray[(int)cPos.x, (int)cPos.y, (int)cPos.z].chunkObj.GetComponent<Renderer>().enabled = true;
	}

	public BlockProperties DamageBlock(Coordinate cood, float damage, out float hp)
	{
		ChunkData chunkData = chunkArray[cood.chunk.x, cood.chunk.y, cood.chunk.z];
		hp = chunkData.blocks[cood.block.x, cood.block.y, cood.block.z].blockHP - damage;
		if (hp > 0f)
		{
			chunkData.blocks[cood.block.x, cood.block.y, cood.block.z].blockHP = hp;
			return null;
		}
		hp = 0f;
		BlockProperties result = BlockProperties.blocks[chunkData.blocks[cood.block.x, cood.block.y, cood.block.z].blockType];
		if (BlockTouchingWater(cood))
		{
			UnityEngine.Debug.Log("Block touching Water");
			AManager<WaterManager>.getInstance().AddWaterBlock(cood.chunk, cood.block, physics: true, fullBlock: false);
			SetBlock(cood, BlockProperties.BlockWater);
		}
		else
		{
			SetBlock(cood, BlockProperties.BlockAir);
		}
		return result;
	}

	public void DestroyBlock(Coordinate coord)
	{
		if (BlockTouchingWater(coord))
		{
			UnityEngine.Debug.Log("Block touching Water");
			AManager<WaterManager>.getInstance().AddWaterBlock(coord.chunk, coord.block, physics: true, fullBlock: false);
			SetBlock(coord, BlockProperties.BlockWater);
		}
		else
		{
			SetBlock(coord, BlockProperties.BlockAir);
		}
	}

	public int DamageBlock(Vector3 cPos, Vector3 bPos, Vector3 targetPos, float damage)
	{
		if (!normalizeCoordinates(cPos, bPos + targetPos, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ))
		{
			return 0;
		}
		chunkX = (int)cPos.x;
		chunkY = (int)cPos.y;
		chunkZ = (int)cPos.z;
		blockX = (int)bPos.x;
		blockY = (int)bPos.y;
		blockZ = (int)bPos.z;
		int result = 0;
		if (chunkArray[chunkX, chunkY, chunkZ].fullStone)
		{
			BreakFullStone(cPos);
		}
		int blockType = chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].blockType;
		if (blockType != 0)
		{
			chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].blockHP -= damage;
			if (chunkArray[chunkX, chunkY, chunkZ].blocks[blockX, blockY, blockZ].blockHP <= 0f)
			{
				if (blockType < 0)
				{
					RemoveObj(chunkX, chunkY, chunkZ, blockX, blockY, blockZ, blockType, damage == 9999f);
				}
				switch (blockType)
				{
				case 1:
					result = 1;
					break;
				case 2:
					result = 1;
					break;
				case 3:
					result = 1;
					break;
				case 4:
					result = 1;
					break;
				case 5:
					result = 1;
					break;
				case 6:
					result = 4;
					break;
				case 7:
					result = 1;
					break;
				case 8:
					result = 8;
					break;
				case 9:
					result = 8;
					break;
				case 11:
					result = 1;
					break;
				case 12:
					result = 1;
					break;
				case 13:
					result = 45;
					break;
				case 14:
					result = 46;
					break;
				case 15:
					result = 47;
					break;
				case 16:
					result = 48;
					break;
				case 17:
					result = 49;
					break;
				case 18:
					result = 44;
					break;
				case 19:
					result = 5;
					break;
				case 20:
					result = 2;
					break;
				case 21:
					result = 26;
					break;
				case 22:
					result = 26;
					break;
				case 23:
					result = 27;
					break;
				case 24:
					result = 24;
					break;
				case 25:
					result = 25;
					break;
				case 26:
					result = 30;
					break;
				case 27:
					result = 27;
					break;
				case 28:
					result = 50;
					break;
				case 29:
					result = 51;
					break;
				case 30:
					result = 52;
					break;
				case 31:
					result = 53;
					break;
				case 40:
					result = 1;
					break;
				case 60:
					result = 133;
					break;
				case 75:
				case 76:
					result = 127;
					break;
				default:
					if (blockType < -40 && blockType > -57)
					{
						result = 1;
						break;
					}
					if (blockType > 65 && blockType < 72)
					{
						result = blockType;
						break;
					}
					switch (blockType)
					{
					case -76:
					case -75:
						result = 127;
						break;
					case -60:
						result = 133;
						break;
					}
					break;
				}
				BlockProperties newBlock = BlockProperties.BlockAir;
				if (BlockTouchingWater(Coordinate.FromChunkBlock(new Vector3i(chunkX, chunkY, chunkZ), new Vector3i(blockX, blockY, blockZ))))
				{
					UnityEngine.Debug.Log("Block touching Water");
					newBlock = BlockProperties.BlockWater;
					AManager<WaterManager>.getInstance().AddWaterBlock(new Vector3(chunkX, chunkY, chunkZ), new Vector3(blockX, blockY, blockZ), physics: true, fullBlock: false);
				}
				SetBlock(Coordinate.FromChunkBlock(chunkX, chunkY, chunkZ, blockX, blockY, blockZ), newBlock);
			}
			else
			{
				result = 0;
			}
		}
		else
		{
			result = -1;
		}
		return result;
	}

	public bool SetBlock(Coordinate coordinate, BlockProperties newBlock)
	{
		return SetBlock(coordinate, newBlock, new IBlockData[0]);
	}

	public bool SetBlock(Coordinate coordinate, BlockProperties newBlock, IBlockData blockData)
	{
		return SetBlock(coordinate, newBlock, new IBlockData[1] { blockData });
	}

	public bool SetBlock(Coordinate coordinate, BlockProperties newBlock, IBlockData[] newBlockData)
	{
		if (newBlock == null)
		{
			return false;
		}
		int x = coordinate.chunk.x;
		int y = coordinate.chunk.y;
		int z = coordinate.chunk.z;
		int x2 = coordinate.block.x;
		int y2 = coordinate.block.y;
		int z2 = coordinate.block.z;
		ChunkData chunkData = chunkArray[x, y, z];
		BlockProperties blockProperties = null;
		if (chunkData.blocks[x2, y2, z2].blockType >= 0)
		{
			blockProperties = BlockProperties.blocks[chunkData.blocks[x2, y2, z2].blockType];
		}
		this.blockData.TryGetValue(coordinate.absolute, out var value);
		if (newBlock == blockProperties)
		{
			if ((value == null || value.Count == 0) && (newBlockData == null || newBlockData.Length == 0))
			{
				return false;
			}
			if (value != null && newBlockData != null && value.SequenceEqual(newBlockData))
			{
				return false;
			}
		}
		EventBlockSet eventBlockSet = new EventBlockSet(coordinate, blockProperties, newBlock);
		EventManager.getInstance().InvokePre(eventBlockSet);
		newBlock = eventBlockSet.newBlock;
		if (value != null)
		{
			IBlockData[] array = value.ToArray();
			foreach (IBlockData blockData in array)
			{
				if (!(blockData is IBlockDataPersistent))
				{
					value.Remove(blockData);
				}
			}
		}
		if (newBlockData != null && newBlockData.Length != 0)
		{
			if (value == null)
			{
				value = new List<IBlockData>();
				this.blockData[coordinate.absolute] = value;
			}
			value.AddRange(newBlockData);
		}
		if (value != null && value.Count == 0)
		{
			this.blockData.Remove(coordinate.absolute);
		}
		if (blockProperties == BlockProperties.BlockWater)
		{
			AManager<WaterManager>.getInstance().RemoveWaterBlock(new Vector3(x, y, z), new Vector3(x2, y2, z2));
		}
		chunkData.fullAir = false;
		chunkData.blocks[x2, y2, z2].blockType = newBlock.getID();
		chunkData.blocks[x2, y2, z2].blockHP = newBlock.getDurability();
		EventManager.getInstance().InvokePost(eventBlockSet);
		UpdateBlock(coordinate);
		return true;
	}

	public void UpdateBlock(Coordinate coordinate)
	{
		slabUpdateQueue.Enqueue(coordinate.chunk);
		int x = coordinate.block.x;
		int y = coordinate.block.y;
		int z = coordinate.block.z;
		int x2 = coordinate.chunk.x;
		int y2 = coordinate.chunk.y;
		int z2 = coordinate.chunk.z;
		bool flag = GetBlock(coordinate).properties.isTransparent();
		if (x == 0 && x2 > 0)
		{
			Vector3i vector3i = new Vector3i(x2 - 1, y2, z2);
			if (chunkArray[vector3i.x, vector3i.y, vector3i.z].fullStone && flag)
			{
				BreakFullStone(vector3i);
			}
			slabUpdateQueue.Enqueue(vector3i);
			if (y2 > 0)
			{
				Vector3i vector3i2 = new Vector3i(x2 - 1, y2 - 1, z2);
				if (chunkArray[vector3i2.x, vector3i2.y, vector3i2.z].fullStone && flag)
				{
					BreakFullStone(vector3i2);
				}
				slabUpdateQueue.Enqueue(vector3i2);
			}
			if (y2 < worldSize.y - 1)
			{
				Vector3i vector3i3 = new Vector3i(x2 - 1, y2 + 1, z2);
				if (chunkArray[vector3i3.x, vector3i3.y, vector3i3.z].fullStone && flag)
				{
					BreakFullStone(vector3i3);
				}
				slabUpdateQueue.Enqueue(vector3i3);
			}
		}
		Vector2i vector2i = chunkSize;
		if (x == vector2i.x - 1 && x2 < worldSize.x - 1)
		{
			Vector3i vector3i4 = new Vector3i(x2 + 1, y2, z2);
			if (chunkArray[vector3i4.x, vector3i4.y, vector3i4.z].fullStone && flag)
			{
				BreakFullStone(vector3i4);
			}
			slabUpdateQueue.Enqueue(vector3i4);
			if (y2 > 0)
			{
				Vector3i vector3i5 = new Vector3i(x2 + 1, y2 - 1, z2);
				if (chunkArray[vector3i5.x, vector3i5.y, vector3i5.z].fullStone && flag)
				{
					BreakFullStone(vector3i5);
				}
				slabUpdateQueue.Enqueue(vector3i5);
			}
			if (y2 < worldSize.y - 1)
			{
				Vector3i vector3i6 = new Vector3i(x2 + 1, y2 + 1, z2);
				if (chunkArray[vector3i6.x, vector3i6.y, vector3i6.z].fullStone && flag)
				{
					BreakFullStone(vector3i6);
				}
				slabUpdateQueue.Enqueue(vector3i6);
			}
		}
		if (z == 0 && z2 > 0)
		{
			Vector3i vector3i7 = new Vector3i(x2, y2, z2 - 1);
			if (chunkArray[vector3i7.x, vector3i7.y, vector3i7.z].fullStone && flag)
			{
				BreakFullStone(vector3i7);
			}
			slabUpdateQueue.Enqueue(vector3i7);
			if (y2 > 0)
			{
				Vector3i vector3i8 = new Vector3i(x2, y2 - 1, z2 - 1);
				if (chunkArray[vector3i8.x, vector3i8.y, vector3i8.z].fullStone && flag)
				{
					BreakFullStone(vector3i8);
				}
				slabUpdateQueue.Enqueue(vector3i8);
			}
			if (y2 < worldSize.y - 1)
			{
				Vector3i vector3i9 = new Vector3i(x2, y2 + 1, z2 - 1);
				if (chunkArray[vector3i9.x, vector3i9.y, vector3i9.z].fullStone && flag)
				{
					BreakFullStone(vector3i9);
				}
				slabUpdateQueue.Enqueue(vector3i9);
			}
		}
		Vector2i vector2i2 = chunkSize;
		if (z == vector2i2.z - 1 && z2 < worldSize.z - 1)
		{
			Vector3i vector3i10 = new Vector3i(x2, y2, z2 + 1);
			if (chunkArray[vector3i10.x, vector3i10.y, vector3i10.z].fullStone && flag)
			{
				BreakFullStone(vector3i10);
			}
			slabUpdateQueue.Enqueue(vector3i10);
			if (y2 > 0)
			{
				Vector3i vector3i11 = new Vector3i(x2, y2 - 1, z2 + 1);
				if (chunkArray[vector3i11.x, vector3i11.y, vector3i11.z].fullStone && flag)
				{
					BreakFullStone(vector3i11);
				}
				slabUpdateQueue.Enqueue(vector3i11);
			}
			if (y2 < worldSize.y - 1)
			{
				Vector3i vector3i12 = new Vector3i(x2, y2 + 1, z2 + 1);
				if (chunkArray[vector3i12.x, vector3i12.y, vector3i12.z].fullStone && flag)
				{
					BreakFullStone(vector3i12);
				}
				slabUpdateQueue.Enqueue(vector3i12);
			}
		}
		if (y2 > 0)
		{
			Vector3i vector3i13 = new Vector3i(x2, y2 - 1, z2);
			if (chunkArray[vector3i13.x, vector3i13.y, vector3i13.z].fullStone && flag)
			{
				BreakFullStone(vector3i13);
			}
			slabUpdateQueue.Enqueue(vector3i13);
		}
		if (y2 < worldSize.y - 1)
		{
			Vector3i vector3i14 = new Vector3i(x2, y2 + 1, z2);
			if (chunkArray[vector3i14.x, vector3i14.y, vector3i14.z].fullStone && flag)
			{
				BreakFullStone(vector3i14);
			}
			slabUpdateQueue.Enqueue(vector3i14);
		}
	}

	public float GetDistance(Vector3 chunk1, Vector3 block1, Vector3 chunk2, Vector3 block2)
	{
		Vector3 position = chunkArray[(int)chunk1.x, (int)chunk1.y, (int)chunk1.z].chunkObj.transform.position;
		position += new Vector3(block1.x * 0.2f + 0.1f, block1.y * 0.2f + 0.1f, block1.z * 0.2f + 0.1f);
		Vector3 position2 = chunkArray[(int)chunk2.x, (int)chunk2.y, (int)chunk2.z].chunkObj.transform.position;
		position2 += new Vector3(block2.x * 0.2f + 0.1f, block2.y * 0.2f + 0.1f, block2.z * 0.2f + 0.1f);
		return Vector3.Distance(position, position2);
	}

	public Vector3 GetWorldPosition(Vector3 chunkPos, Vector3 blockPos)
	{
		Vector3 result = default(Vector3);
		int cx = (int)chunkPos.x;
		int cy = (int)chunkPos.y;
		int cz = (int)chunkPos.z;
		// 11.12 probe evidence: a unit standing on the map edge with an enemy one
		// block past it made this index chunkArray out of range on every CheckLOS
		// (exception storm ~10/s, aggro and pathing frozen). Out-of-range chunk
		// coordinates report the origin instead of throwing.
		if (cx < 0 || cy < 0 || cz < 0 || cx >= chunkArray.GetLength(0) || cy >= chunkArray.GetLength(1) || cz >= chunkArray.GetLength(2))
		{
			return result;
		}
		result.x = chunkArray[(int)chunkPos.x, (int)chunkPos.y, (int)chunkPos.z].chunkObj.transform.position.x + blockPos.x * voxelSize + voxelSize / 2f;
		result.y = chunkArray[(int)chunkPos.x, (int)chunkPos.y, (int)chunkPos.z].chunkObj.transform.position.y + blockPos.y * voxelSize + voxelSize / 2f;
		result.z = chunkArray[(int)chunkPos.x, (int)chunkPos.y, (int)chunkPos.z].chunkObj.transform.position.z + blockPos.z * voxelSize + voxelSize / 2f;
		return result;
	}

	public bool CheckLOS(Coordinate start, Coordinate target, bool heightCheck, Vector3 walkingDirection, bool structureBlock, bool unitBlock)
	{
		return CheckLOS(start.chunk, start.block, target.chunk, target.block, heightCheck, walkingDirection, structureBlock, unitBlock);
	}

	public bool CheckLOS(Vector3 myChunk, Vector3 myBlock, Vector3 targetChunk, Vector3 targetBlock, bool heightCheck, Vector3 walkingDirection, bool structureBlock, bool unitBlock)
	{
		if (Mathf.Abs(myChunk.y - targetChunk.y) > 1f && heightCheck)
		{
			UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), GetWorldPosition(targetChunk, targetBlock), Color.magenta, 3f);
			return false;
		}
		targetBlock += walkingDirection;
		if (targetBlock.x < 0f)
		{
			float x = targetBlock.x;
			Vector2i vector2i = chunkSize;
			targetBlock.x = x + (float)vector2i.x;
			targetChunk.x -= 1f;
		}
		else
		{
			float x2 = targetBlock.x;
			Vector2i vector2i2 = chunkSize;
			if (x2 > (float)(vector2i2.x - 1))
			{
				float x3 = targetBlock.x;
				Vector2i vector2i3 = chunkSize;
				targetBlock.x = x3 - (float)vector2i3.x;
				targetChunk.x += 1f;
			}
		}
		if (targetBlock.z < 0f)
		{
			float z = targetBlock.z;
			Vector2i vector2i4 = chunkSize;
			targetBlock.z = z + (float)vector2i4.z;
			targetChunk.z -= 1f;
		}
		else
		{
			float z2 = targetBlock.z;
			Vector2i vector2i5 = chunkSize;
			if (z2 > (float)(vector2i5.z - 1))
			{
				float z3 = targetBlock.z;
				Vector2i vector2i6 = chunkSize;
				targetBlock.z = z3 - (float)vector2i6.z;
				targetChunk.z += 1f;
			}
		}
		Vector3 worldPosition = GetWorldPosition(myChunk, myBlock);
		Vector3 vector = GetWorldPosition(targetChunk, targetBlock) - worldPosition;
		vector.Normalize();
		int num = 0;
		Coordinate coordinate = Coordinate.FromChunkBlock(myChunk, myBlock);
		Coordinate coordinate2 = Coordinate.FromChunkBlock(targetChunk, targetBlock);
		while (true)
		{
			worldPosition += vector * 0.1f;
			Coordinate coordinate3 = Coordinate.FromWorld(worldPosition);
			Vector3 chunkPos = coordinate3.chunk;
			Vector3 vector2 = coordinate3.block;
			if (BrokenPosition(chunkPos, coordinate3.block))
			{
				return false;
			}
			int iD = (GetBlock(coordinate3).properties ?? BlockProperties.BlockAir).getID();
			int iD2 = (GetBlock(coordinate3 + Vector3i.down).properties ?? BlockProperties.BlockAir).getID();
			if (iD2 == 62 || iD2 == 64 || iD2 == 63)
			{
				UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), worldPosition, Color.red, 3f);
				return false;
			}
			if (!(myChunk.y > 1f) || targetChunk.y > 1f)
			{
			}
			bool flag = false;
			if (structureBlock && Mathf.Abs(iD) == 98)
			{
				flag = true;
			}
			if (flag)
			{
				UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), worldPosition, Color.red, 3f);
				return false;
			}
			if (iD != 0 && iD != 80 && Mathf.Abs(iD) < 95)
			{
				UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), worldPosition, Color.black, 3f);
				return false;
			}
			if (Vector3.Distance(coordinate3.world, coordinate2.world) <= 0.3f)
			{
				UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), worldPosition, Color.green, 3f);
				return true;
			}
			if (num > 1000)
			{
				break;
			}
			num++;
		}
		UnityEngine.Debug.DrawLine(GetWorldPosition(myChunk, myBlock), worldPosition, Color.blue, 3f);
		return false;
	}

	public void ZLevelDown()
	{
		if (shownZLevel < 1)
		{
			return;
		}
		shownZLevel--;
		for (int i = 0; i < worldSize.x; i++)
		{
			for (int j = 0; j < worldSize.z; j++)
			{
				if (shownZLevel >= 1 && chunkArray[i, shownZLevel - 1, j].fullStone)
				{
					chunkArray[i, shownZLevel - 1, j].chunkObj.transform.GetComponent<Renderer>().enabled = true;
				}
				chunkArray[i, shownZLevel, j].Hide();
			}
		}
	}

	public void ZLevelUp(bool showAll)
	{
		if (shownZLevel > worldSize.y - 1)
		{
			return;
		}
		if (showAll)
		{
			for (int i = 0; i < worldSize.x; i++)
			{
				for (int j = 0; j < worldSize.z; j++)
				{
					for (int k = shownZLevel; k < worldSize.y; k++)
					{
						if (!chunkArray[i, k, j].fullStone)
						{
							chunkArray[i, k, j].chunkObj.transform.GetComponent<Renderer>().enabled = true;
						}
						chunkArray[i, k, j].Show();
					}
				}
			}
		}
		else
		{
			for (int l = 0; l < worldSize.x; l++)
			{
				for (int m = 0; m < worldSize.z; m++)
				{
					if (shownZLevel >= 1 && chunkArray[l, shownZLevel - 1, m].fullStone)
					{
						chunkArray[l, shownZLevel - 1, m].chunkObj.transform.GetComponent<Renderer>().enabled = false;
					}
					chunkArray[l, shownZLevel, m].Show();
				}
			}
		}
		shownZLevel++;
		if (showAll || shownZLevel > worldSize.y)
		{
			shownZLevel = worldSize.y;
		}
	}

	public bool BrokenPosition(Vector3 chunkPos, Vector3 block)
	{
		if (chunkPos.y < 0f || chunkPos.y >= (float)worldSize.y)
		{
			return true;
		}
		if (chunkPos.x < 0f || chunkPos.z < 0f || chunkPos.x >= (float)worldSize.x || chunkPos.z >= (float)worldSize.z)
		{
			return true;
		}
		if (!(block.x < 0f) && !(block.z < 0f))
		{
			float x = block.x;
			Vector2i vector2i = chunkSize;
			if (!(x >= (float)vector2i.x))
			{
				float z = block.z;
				Vector2i vector2i2 = chunkSize;
				if (!(z >= (float)vector2i2.z))
				{
					return false;
				}
			}
		}
		return true;
	}

	public PathFinderPath PathFinding(Vector3 startChunk, Vector3 startBlock, Vector3 targetChunk, Vector3 targetBlock, bool useclimbWalls, bool usePartial, bool stickToRoads)
	{
		return PathFinding(startChunk, startBlock, new Vector3[1] { targetChunk }, new Vector3[1] { targetBlock }, useclimbWalls, usePartial, stickToRoads, null);
	}

	public PathFinderPath PathFinding(Vector3 startChunk, Vector3 startBlock, Vector3[] targetChunks, Vector3[] targetBlocks, bool useclimbWalls, bool usePartial, bool stickToRoads, Collider ignoreCollider)
	{
		List<Vector3> list = new List<Vector3>();
		PathFinderPath pathFinderPath = new PathFinderPath(startChunk, startBlock, default(Vector3), default(Vector3), list);
		if (targetChunks.Length < 1 || targetChunks.Length != targetBlocks.Length)
		{
			return pathFinderPath;
		}
		if (startBlock.y != 0f)
		{
			startChunk.y += startBlock.y;
			startBlock.y = 0f;
		}
		Vector2i vector2i = chunkSize;
		float x = vector2i.x;
		Vector2i vector2i2 = chunkSize;
		Vector3 b2 = new Vector3(x, 1f, vector2i2.z);
		List<Vector3> list2 = new List<Vector3>(targetChunks.Length);
		for (int i = 0; i < targetChunks.Length; i++)
		{
			Vector3 vector = new Vector3(targetChunks[i].x, targetChunks[i].y + targetBlocks[i].y, targetChunks[i].z);
			Vector3 vector2 = new Vector3(targetBlocks[i].x, 0f, targetBlocks[i].z);
			if (vector == startChunk && vector2 == startBlock)
			{
				pathFinderPath.target = Coordinate.FromChunkBlock(vector, vector2);
				pathFinderPath.pathFound = true;
				return pathFinderPath;
			}
			if (WalkableBlock(vector, vector2, Vector3.zero, climbWalls: false, cantWalkonWater: false, workCheck: false, underWater: false, ignoreCollider) != -1)
			{
				list2.Add(vector2 + Vector3.Scale(vector - startChunk, b2));
			}
		}
		if (list2.Count == 0)
		{
			return pathFinderPath;
		}
		List<Node> list3 = new List<Node>();
		List<Node> list4 = new List<Node>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			Node node = new Node();
			node.position = startBlock;
			node.parent = null;
			node.hValue = float.PositiveInfinity;
			list3.Add(node);
			stopwatch.Start();
			int num = 0;
			while (list3.Count > 0)
			{
				node = list3[0];
				list3.RemoveAt(0);
				list4.Add(node);
				NodeList(startChunk, node.position, open: true);
				if (node.hValue < 1f)
				{
					Node node2 = node;
					while (node2.parent != null)
					{
						Node node3 = node2;
						node2 = node3.parent;
						list.Add(node3.position - node2.position);
					}
					stopwatch.Stop();
					pathFinderPath.microtime = 1000000.0 * (double)stopwatch.ElapsedTicks / (double)Stopwatch.Frequency;
					if (Input.GetKey(KeyCode.F5))
					{
						AManager<GUIManager>.getInstance().AddTextLine("[Dev Log] => Path found in " + pathFinderPath.microtime + " us.  " + (list3.Count + list4.Count) + " nodes checked.", null, notification: false);
						for (int j = 0; j < list3.Count; j++)
						{
							UnityEngine.Debug.DrawLine(base.transform.position + list3[j].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), -0.09f), base.transform.position + list3[j].position * 0.2f + new Vector3(0.09f, 0f, 0.09f), Color.blue, 15f);
							UnityEngine.Debug.DrawLine(base.transform.position + list3[j].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), 0.09f), base.transform.position + list3[j].position * 0.2f + new Vector3(0.09f, 0f, -0.09f), Color.blue, 15f);
						}
						for (int k = 0; k < list4.Count; k++)
						{
							UnityEngine.Debug.DrawLine(base.transform.position + list4[k].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), -0.09f), base.transform.position + list4[k].position * 0.2f + new Vector3(0.09f, 0f, 0.09f), Color.red, 15f);
							UnityEngine.Debug.DrawLine(base.transform.position + list4[k].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), 0.09f), base.transform.position + list4[k].position * 0.2f + new Vector3(0.09f, 0f, -0.09f), Color.red, 15f);
						}
					}
					Vector3 block = node.position + Vector3.Scale(startChunk, b2);
					normalizeCoordinates(Vector3.zero, block, out var chunkX, out var chunkY, out var chunkZ, out var blockX, out var blockY, out var blockZ);
					pathFinderPath.target = Coordinate.FromChunkBlock(chunkX, chunkY, chunkZ, blockX, blockY, blockZ);
					pathFinderPath.pathFound = true;
					return pathFinderPath;
				}
				for (int l = 0; l < 8; l++)
				{
					Node node4 = new Node();
					switch (l)
					{
					case 0:
						node4.position = node.position + Vector3.forward;
						break;
					case 1:
						node4.position = node.position + Vector3.back;
						break;
					case 2:
						node4.position = node.position + Vector3.left;
						break;
					case 3:
						node4.position = node.position + Vector3.right;
						break;
					case 4:
						node4.position = node.position + Vector3.right + Vector3.forward;
						break;
					case 5:
						node4.position = node.position + Vector3.right + Vector3.back;
						break;
					case 6:
						node4.position = node.position + Vector3.left + Vector3.forward;
						break;
					case 7:
						node4.position = node.position + Vector3.left + Vector3.back;
						break;
					}
					int num2 = WalkableBlock(startChunk, node.position, node4.position - node.position, useclimbWalls, cantWalkonWater: false, workCheck: false, underWater: false, ignoreCollider);
					if (num2 == -1)
					{
						continue;
					}
					if (num2 == 1)
					{
						node4.position += Vector3.up;
					}
					else if (num2 == 2)
					{
						node4.position += Vector3.down;
					}
					else if (num2 < -100)
					{
						node4.position += Vector3.down * -(num2 + 101);
						if (NodeOnList(startChunk, node.position, node4.position - node.position))
						{
							continue;
						}
					}
					else if (num2 > 100)
					{
						node4.position += Vector3.up * (num2 - 100);
						if (NodeOnList(startChunk, node.position, node4.position - node.position))
						{
							continue;
						}
					}
					if (stickToRoads && !CheckForRoadBlock(startChunk, node.position, node4.position - node.position + Vector3.down))
					{
						continue;
					}
					node4.parent = node;
					node4.hValue = float.PositiveInfinity;
					foreach (Vector3 item in list2)
					{
						node4.hValue = Mathf.Min(node4.hValue, Vector3.Distance(item, node4.position));
					}
					node4.gValue = node.gValue + Vector3.Distance(node.position, node4.position);
					node4.gValue += Mathf.Max(node4.position.y - node.position.y, 0f) * 10f;
					if (!CheckForRoadBlock(startChunk + Vector3.down, node4.position, Vector3.zero))
					{
						node4.gValue += 2f;
					}
					if (GetBlock(Coordinate.FromChunkBlock(startChunk, node4.position) + Vector3i.down).properties is BlockWater)
					{
						node4.gValue += 5f;
					}
					node4.fValue = node4.gValue + node4.hValue * 6f;
					list3.AddSort(node4);
					NodeList(startChunk, node4.position, open: true);
				}
				num++;
				if (num <= 4000)
				{
					continue;
				}
				stopwatch.Stop();
				pathFinderPath.microtime = 1000000.0 * (double)stopwatch.ElapsedTicks / (double)Stopwatch.Frequency;
				if (Input.GetKey(KeyCode.F5))
				{
					AManager<GUIManager>.getInstance().AddTextLine("[Dev Log] => Path found in " + pathFinderPath.microtime + " us.  " + (list3.Count + list4.Count) + " nodes checked.", null, notification: false);
					for (int m = 0; m < list3.Count; m++)
					{
						UnityEngine.Debug.DrawLine(base.transform.position + list3[m].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), -0.09f), base.transform.position + list3[m].position * 0.2f + new Vector3(0.09f, 0f, 0.09f), Color.blue, 15f);
						UnityEngine.Debug.DrawLine(base.transform.position + list3[m].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), 0.09f), base.transform.position + list3[m].position * 0.2f + new Vector3(0.09f, 0f, -0.09f), Color.blue, 15f);
					}
					for (int n = 0; n < list4.Count; n++)
					{
						UnityEngine.Debug.DrawLine(base.transform.position + list4[n].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), -0.09f), base.transform.position + list4[n].position * 0.2f + new Vector3(0.09f, 0f, 0.09f), Color.red, 15f);
						UnityEngine.Debug.DrawLine(base.transform.position + list4[n].position * 0.2f + new Vector3(-0.09f, UnityEngine.Random.Range(0f, 0.051f), 0.09f), base.transform.position + list4[n].position * 0.2f + new Vector3(0.09f, 0f, -0.09f), Color.red, 15f);
					}
				}
				if (!usePartial)
				{
					UnityEngine.Debug.Log(string.Concat("Cannot find path to => ", targetChunks, "  ", targetBlocks, "."));
					pathFinderPath.pathFound = false;
					return pathFinderPath;
				}
				list3.Sort((Node a, Node b) => a.gValue.CompareTo(b.gValue));
				Node node5 = list3[list3.Count - 1];
				while (node5.parent != null)
				{
					Node node6 = node5;
					node5 = node6.parent;
					list.Add(node6.position - node5.position);
				}
				Vector3 block2 = node.position + Vector3.Scale(startChunk, b2);
				normalizeCoordinates(Vector3.zero, block2, out var chunkX2, out var chunkY2, out var chunkZ2, out var blockX2, out var blockY2, out var blockZ2);
				pathFinderPath.target = Coordinate.FromChunkBlock(chunkX2, chunkY2, chunkZ2, blockX2, blockY2, blockZ2);
				pathFinderPath.pathFound = true;
				return pathFinderPath;
			}
			return pathFinderPath;
		}
		finally
		{
			foreach (Node item2 in list3)
			{
				AManager<ChunkManager>.getInstance().NodeList(startChunk, item2.position, open: false);
			}
			foreach (Node item3 in list4)
			{
				AManager<ChunkManager>.getInstance().NodeList(startChunk, item3.position, open: false);
			}
		}
	}

	public bool normalizeCoordinates(Vector3 chunk, Vector3 block, out int chunkX, out int chunkY, out int chunkZ, out int blockX, out int blockY, out int blockZ)
	{
		chunkX = (int)chunk.x + ((int)block.x >> 5);
		chunkY = (int)chunk.y + (int)block.y;
		chunkZ = (int)chunk.z + ((int)block.z >> 5);
		blockX = (int)block.x & 0x1F;
		blockY = 0;
		blockZ = (int)block.z & 0x1F;
		if (chunkX < 0 || chunkX >= worldSize.x)
		{
			return false;
		}
		if (chunkZ < 0 || chunkZ >= worldSize.z)
		{
			return false;
		}
		if (chunkY < 0 || chunkY >= worldSize.y)
		{
			return false;
		}
		return true;
	}

	public bool normalizeCoordinates(ref Vector3i chunk, ref Vector3i block)
	{
		chunk.x += block.x >> 5;
		chunk.y += block.y;
		chunk.z += block.z >> 5;
		block.x &= 31;
		block.y = 0;
		block.z &= 31;
		if (chunk.x < 0 || chunk.x >= worldSize.x)
		{
			return false;
		}
		if (chunk.z < 0 || chunk.z >= worldSize.z)
		{
			return false;
		}
		if (chunk.y < 0 || chunk.y >= worldSize.y)
		{
			return false;
		}
		return true;
	}

	public bool isCoordInMap(Coordinate coord)
	{
		if (coord.chunk.x < 0 || coord.chunk.x >= worldSize.x)
		{
			return false;
		}
		if (coord.chunk.z < 0 || coord.chunk.z >= worldSize.z)
		{
			return false;
		}
		if (coord.chunk.y < 0 || coord.chunk.y >= worldSize.y)
		{
			return false;
		}
		return true;
	}
}
