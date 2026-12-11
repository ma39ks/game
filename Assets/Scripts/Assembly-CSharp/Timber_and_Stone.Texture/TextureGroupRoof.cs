using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupRoof : ATextureGroup, IVerticalTransition
{
	private List<Rectangle>[] tiles = new List<Rectangle>[6];

	public TextureGroupRoof(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupRoof(string[] dirs, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		foreach (string dir in dirs)
		{
			LoadTextures(dir, name);
		}
	}

	private void LoadTextures(string dir, string name)
	{
		string[] array = TextureManager.TexturesDir(dir);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string fileName = Path.GetFileName(text);
			if (fileName.StartsWith(name) && fileName.Length > name.Length)
			{
				int num = fileName[name.Length] - 65;
				if (num >= 0 && num < tiles.Length && AManager<TextureManager>.getInstance().GetTexture(text, out Rectangle uv))
				{
					tiles[num].Add(uv);
				}
			}
		}
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		int num = 0;
		if ((bf & BlockFaces.PositiveY) > (BlockFaces)0)
		{
			num = 1;
			BlockDataVariant meta = block.getMeta<BlockDataVariant>();
			bool flag = false;
			bool flag2 = false;
			switch (meta)
			{
			case 1:
			case 11:
				flag = ATextureGroup.Equals(this, block.relative(-1, 1, -1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(1, -1, 1).properties);
				break;
			case 2:
			case 7:
				flag = ATextureGroup.Equals(this, block.relative(-1, 1, 1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(1, -1, -1).properties);
				break;
			case 3:
				flag = ATextureGroup.Equals(this, block.relative(-1, 1, 0).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(1, -1, 0).properties);
				break;
			case 4:
			case 14:
				flag = ATextureGroup.Equals(this, block.relative(1, 1, 1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(-1, -1, -1).properties);
				break;
			case 6:
				flag = ATextureGroup.Equals(this, block.relative(0, 1, 1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(0, -1, -1).properties);
				break;
			case 8:
			case 13:
				flag = ATextureGroup.Equals(this, block.relative(1, 1, -1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(-1, -1, 1).properties);
				break;
			case 9:
				flag = ATextureGroup.Equals(this, block.relative(0, 1, -1).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(0, -1, 1).properties);
				break;
			case 12:
				flag = ATextureGroup.Equals(this, block.relative(1, 1, 0).properties);
				flag2 = ATextureGroup.Equals(this, block.relative(-1, -1, 0).properties);
				break;
			}
			if (flag)
			{
				num = ((!flag2) ? 2 : 0);
			}
		}
		else
		{
			num = 5;
		}
		if (tiles[num].Count == 0)
		{
			return default(STVector);
		}
		return new STVector(tiles[num][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[num].Count)]);
	}

	public STVector GetVerticalTransition(IBlock block, BlockFaces bf)
	{
		if ((bf & (BlockFaces.PositiveX | BlockFaces.PositiveZ | BlockFaces.NegativeX | BlockFaces.NegativeZ)) == 0)
		{
			return default(STVector);
		}
		bool flag = false;
		int num = 4;
		block = block.relative(0, 1, 0);
		BlockDataVariant meta = block.getMeta<BlockDataVariant>();
		if (meta == null)
		{
			return default(STVector);
		}
		uint variant = meta.variant;
		if ((bf & BlockFaces.PositiveX) > (BlockFaces)0)
		{
			if ((variant & 0xC) == 8)
			{
				flag = true;
			}
			else if ((variant & 0xC) != 4)
			{
				return default(STVector);
			}
		}
		if ((bf & BlockFaces.NegativeX) > (BlockFaces)0)
		{
			if ((variant & 3) == 2)
			{
				flag = true;
			}
			else if ((variant & 3) != 1)
			{
				return default(STVector);
			}
		}
		if ((bf & BlockFaces.PositiveZ) > (BlockFaces)0)
		{
			if ((variant & 6) == 4)
			{
				flag = true;
			}
			else if ((variant & 6) != 2)
			{
				return default(STVector);
			}
		}
		if ((bf & BlockFaces.NegativeZ) > (BlockFaces)0)
		{
			if ((variant & 9) == 1)
			{
				flag = true;
			}
			else if ((variant & 9) != 8)
			{
				return default(STVector);
			}
		}
		if (tiles[num].Count == 0)
		{
			return default(STVector);
		}
		STVector result = new STVector(tiles[num][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[num].Count)]);
		if (flag)
		{
			return result.MirrorX();
		}
		return result;
	}

	public STVector GetOverlay(IBlock block, bool flipTexture)
	{
		int num = 3;
		if (tiles[num].Count == 0)
		{
			return default(STVector);
		}
		STVector result = new STVector(tiles[num][(int)((uint)ATextureGroup.TextureHash(block.coordinate) % (uint)tiles[num].Count)]);
		if (flipTexture)
		{
			return result.MirrorX();
		}
		return result;
	}
}
}
