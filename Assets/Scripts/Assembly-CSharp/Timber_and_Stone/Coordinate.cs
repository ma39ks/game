using UnityEngine;

namespace Timber_and_Stone
{

public class Coordinate
{
	private Vector3i _block;

	private Vector3i _chunk;

	private Vector3 _world;

	private byte flag;

	public Vector3i absolute { get; private set; }

	public Vector3i block
	{
		get
		{
			if ((flag & 1) == 0)
			{
				flag |= 1;
				_block = new Vector3i(absolute.x & 0x1F, 0, absolute.z & 0x1F);
			}
			return _block;
		}
		private set
		{
			_block = value;
		}
	}

	public Vector3i chunk
	{
		get
		{
			if ((flag & 2) == 0)
			{
				flag |= 2;
				_chunk = new Vector3i(absolute.x >> 5, absolute.y, absolute.z >> 5);
			}
			return _chunk;
		}
		private set
		{
			_chunk = value;
		}
	}

	public Vector3 world
	{
		get
		{
			if ((flag & 4) == 0)
			{
				flag |= 4;
				ChunkManager instance = AManager<ChunkManager>.getInstance();
				Vector2i chunkSize = instance.chunkSize;
				float x = (float)(chunkSize.x * instance.worldSize.x) / 2f;
				float y = (float)instance.worldSize.y / 2f;
				Vector2i chunkSize2 = instance.chunkSize;
				Vector3 vector = new Vector3(x, y, (float)(chunkSize2.z * instance.worldSize.z) / 2f);
				_world = (absolute - vector + new Vector3(0.5f, 0f, 0.5f)) * instance.voxelSize;
			}
			return _world;
		}
		private set
		{
			_world = value;
		}
	}

	private Coordinate(int x, int y, int z)
		: this(new Vector3i(x, y, z))
	{
	}

	private Coordinate(Vector3i a)
	{
		flag = 0;
		absolute = a;
	}

	public static Coordinate FromChunk(int chunk_x, int chunk_y, int chunk_z)
	{
		Vector3 chunkSize = GetChunkSize();
		return new Coordinate(chunk_x * (int)chunkSize.x, chunk_y * (int)chunkSize.y, chunk_z * (int)chunkSize.z);
	}

	public static Coordinate FromChunk(Vector3 chunk)
	{
		Vector3 vector = Vector3.Scale(GetChunkSize(), chunk);
		return new Coordinate((int)vector.x, (int)vector.y, (int)vector.z);
	}

	public static Coordinate FromBlock(int block_x, int block_y, int block_z)
	{
		return new Coordinate(block_x, block_y, block_z);
	}

	public static Coordinate FromBlock(Vector3 block)
	{
		return new Coordinate((int)block.x, (int)block.y, (int)block.z);
	}

	public static Coordinate FromBlock(Vector3i block)
	{
		return new Coordinate(block);
	}

	public static Coordinate FromChunkBlock(int chunk_x, int chunk_y, int chunk_z, int block_x, int block_y, int block_z)
	{
		Vector3 chunkSize = GetChunkSize();
		return new Coordinate(chunk_x * (int)chunkSize.x + block_x, chunk_y * (int)chunkSize.y + block_y, chunk_z * (int)chunkSize.z + block_z);
	}

	public static Coordinate FromChunkBlock(Vector3 chunk, Vector3 block)
	{
		Vector3 vector = Vector3.Scale(GetChunkSize(), chunk) + block;
		return new Coordinate((int)vector.x, (int)vector.y, (int)vector.z);
	}

	public static Coordinate FromChunkBlock(Vector3i chunk, Vector3i block)
	{
		Vector3 vector = Vector3.Scale(GetChunkSize(), chunk) + block;
		return new Coordinate((int)vector.x, (int)vector.y, (int)vector.z);
	}

	public static Coordinate FromChunkBlock(Vector3i chunk, Vector2i block)
	{
		Vector3 vector = Vector3.Scale(GetChunkSize(), chunk) + new Vector3(block.x, 0f, block.z);
		return new Coordinate((int)vector.x, (int)vector.y, (int)vector.z);
	}

	public static Coordinate FromWorld(float world_x, float world_y, float world_z)
	{
		float voxelSize = AManager<ChunkManager>.getInstance().voxelSize;
		ChunkManager instance = AManager<ChunkManager>.getInstance();
		int x = instance.worldSize.x;
		Vector2i chunkSize = instance.chunkSize;
		float x2 = x * chunkSize.x / 2;
		float y = (float)instance.worldSize.y * 0.5f;
		int z = instance.worldSize.z;
		Vector2i chunkSize2 = instance.chunkSize;
		Vector3 vector = new Vector3(x2, y, z * chunkSize2.z / 2);
		return new Coordinate((int)(world_x / voxelSize + vector.x), (int)(world_y / voxelSize + vector.y + 0.5f), (int)(world_z / voxelSize + vector.z));
	}

	public static Coordinate FromWorld(Vector3 world)
	{
		return FromWorld(world.x, world.y, world.z);
	}

	private static Vector3 GetChunkSize()
	{
		Vector2i chunkSize = AManager<ChunkManager>.getInstance().chunkSize;
		return new Vector3(chunkSize.x, 1f, chunkSize.z);
	}

	public override bool Equals(object obj)
	{
		if (obj is Coordinate)
		{
			return this == (Coordinate)obj;
		}
		return false;
	}

	public override string ToString()
	{
		return "(" + chunk.x + ", " + chunk.y + ", " + chunk.z + ") (" + block.x + ", " + block.y + ", " + block.z + ")";
	}

	public override int GetHashCode()
	{
		return absolute.GetHashCode();
	}

	public static Coordinate operator +(Coordinate a, Coordinate b)
	{
		return new Coordinate(a.absolute + b.absolute);
	}

	public static Coordinate operator +(Coordinate a, Vector3i b)
	{
		return new Coordinate(a.absolute + b);
	}

	public static Coordinate operator +(Vector3i a, Coordinate b)
	{
		return new Coordinate(a + b.absolute);
	}

	public static Coordinate operator -(Coordinate a, Coordinate b)
	{
		return new Coordinate(a.absolute - b.absolute);
	}

	public static Coordinate operator -(Coordinate a, Vector3i b)
	{
		return new Coordinate(a.absolute - b);
	}

	public static Coordinate operator -(Vector3i a, Coordinate b)
	{
		return new Coordinate(a - b.absolute);
	}

	public static bool operator ==(Coordinate lhs, Coordinate rhs)
	{
		if (object.ReferenceEquals(lhs, rhs))
		{
			return true;
		}
		if (object.ReferenceEquals(lhs, null))
		{
			return false;
		}
		if (object.ReferenceEquals(rhs, null))
		{
			return false;
		}
		return lhs.absolute == rhs.absolute;
	}

	public static bool operator !=(Coordinate lhs, Coordinate rhs)
	{
		if (object.ReferenceEquals(lhs, rhs))
		{
			return false;
		}
		if (object.ReferenceEquals(lhs, null))
		{
			return true;
		}
		if (object.ReferenceEquals(rhs, null))
		{
			return true;
		}
		return lhs.absolute != rhs.absolute;
	}
}
}
