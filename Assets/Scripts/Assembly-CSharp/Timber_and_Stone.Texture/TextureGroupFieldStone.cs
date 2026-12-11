using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupFieldStone : ATextureGroup
{
	private static int[] LUT = new int[8] { 73, 72, 68, 67, 70, 71, 69, 66 };

	private List<Rectangle>[] tiles = new List<Rectangle>[13];

	public TextureGroupFieldStone(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupFieldStone(string[] dirs, string name)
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
		if ((bf & (BlockFaces.PositiveX | BlockFaces.NegativeX)) > (BlockFaces)0)
		{
			if (block.properties == block.relative(0, -1, 0).properties)
			{
				num++;
			}
			if (bf == BlockFaces.PositiveX)
			{
				if (block.properties == block.relative(0, 0, -1).properties)
				{
					num += 2;
				}
				if (block.properties == block.relative(0, 0, 1).properties)
				{
					num += 4;
				}
			}
			else
			{
				if (block.properties == block.relative(0, 0, 1).properties)
				{
					num += 2;
				}
				if (block.properties == block.relative(0, 0, -1).properties)
				{
					num += 4;
				}
			}
			num = ((num >= LUT.Length) ? 1 : (LUT[num] - 65));
		}
		else if ((bf & (BlockFaces.PositiveZ | BlockFaces.NegativeZ)) <= (BlockFaces)0)
		{
			num = (((bf & BlockFaces.PositiveY) <= (BlockFaces)0) ? 1 : 0);
		}
		else
		{
			if (block.properties == block.relative(0, -1, 0).properties)
			{
				num++;
			}
			if (bf == BlockFaces.PositiveZ)
			{
				if (block.properties == block.relative(1, 0, 0).properties)
				{
					num += 2;
				}
				if (block.properties == block.relative(-1, 0, 0).properties)
				{
					num += 4;
				}
			}
			else
			{
				if (block.properties == block.relative(-1, 0, 0).properties)
				{
					num += 2;
				}
				if (block.properties == block.relative(1, 0, 0).properties)
				{
					num += 4;
				}
			}
			num = ((num >= LUT.Length) ? 1 : (LUT[num] - 65));
		}
		if (tiles[num].Count == 0)
		{
			return default(STVector);
		}
		return new STVector(tiles[num][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[num].Count)]);
	}
}
}
