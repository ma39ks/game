using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupScaffolding : ATextureGroup
{
	private List<Rectangle>[] tiles = new List<Rectangle>[6];

	public TextureGroupScaffolding(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupScaffolding(string[] dirs, string name)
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
		int num = 5;
		Vector3i absolute = block.coordinate.absolute;
		absolute = new Vector3i(absolute.x % 2, absolute.y % 2, absolute.z % 2);
		if ((bf & (BlockFaces)64) > (BlockFaces)0)
		{
			Rectangle r = new Rectangle(0f, 0f, 0f, 0f);
			if ((bf & (BlockFaces.PositiveX | BlockFaces.NegativeX)) > (BlockFaces)0)
			{
				if (block.relative(0, 0, absolute.z * 2 - 1).properties is BlockScaffolding && !(block.relative(0, 1, absolute.z * 2 - 1).properties is BlockScaffolding) && !(block.relative(((bf & BlockFaces.PositiveX) > (BlockFaces)0) ? 1 : (-1), 0, absolute.z * 2 - 1).properties is BlockScaffolding) && !block.relative(((bf & BlockFaces.PositiveX) > (BlockFaces)0) ? 1 : (-1), -1, absolute.z * 2 - 1).properties.canUnitWalkOn())
				{
					if (tiles[4].Count == 0)
					{
						return default(STVector);
					}
					r = tiles[4][ATextureGroup.TextureHashMod(block.coordinate + new Vector3i(0, 0, absolute.z), bf, tiles[4].Count)];
					r = new Rectangle(r.xMin + ((absolute.z == 0) ? (r.width / 2f) : 0f), r.yMin, r.width / 2f, r.height);
				}
				else
				{
					if (tiles[3].Count == 0)
					{
						return default(STVector);
					}
					int num2 = ATextureGroup.TextureHashMod(block.coordinate, bf, tiles[3].Count * 2);
					r = tiles[3][num2 >> 1];
					r = new Rectangle(r.xMin + (float)(num2 & 1) * r.width / 2f, r.yMin, r.width / 2f, r.height);
				}
			}
			else if ((bf & (BlockFaces.PositiveZ | BlockFaces.NegativeZ)) > (BlockFaces)0)
			{
				if (block.relative(absolute.x * 2 - 1, 0, 0).properties is BlockScaffolding && !(block.relative(absolute.x * 2 - 1, 1, 0).properties is BlockScaffolding) && !(block.relative(absolute.x * 2 - 1, 0, ((bf & BlockFaces.PositiveZ) > (BlockFaces)0) ? 1 : (-1)).properties is BlockScaffolding) && !block.relative(absolute.x * 2 - 1, -1, ((bf & BlockFaces.PositiveZ) > (BlockFaces)0) ? 1 : (-1)).properties.canUnitWalkOn())
				{
					r = tiles[4][ATextureGroup.TextureHashMod(block.coordinate + new Vector3i(absolute.x, 0, 0), bf, tiles[4].Count)];
					r = new Rectangle(r.xMin + ((absolute.x != 0) ? (r.width / 2f) : 0f), r.yMin, r.width / 2f, r.height);
				}
				else
				{
					if (tiles[3].Count == 0)
					{
						return default(STVector);
					}
					int num3 = ATextureGroup.TextureHashMod(block.coordinate, bf, tiles[3].Count * 2);
					r = tiles[3][num3 >> 1];
					r = new Rectangle(r.xMin + (float)(num3 & 1) * r.width / 2f, r.yMin, r.width / 2f, r.height);
				}
			}
			return new STVector(r);
		}
		if ((bf & (BlockFaces.PositiveX | BlockFaces.NegativeX)) > (BlockFaces)0)
		{
			Coordinate coordinate = (((bf & BlockFaces.NegativeX) <= (BlockFaces)0) ? (block.coordinate + new Vector3i(0, absolute.y, absolute.z)) : (block.coordinate + new Vector3i(-1, absolute.y, absolute.z)));
			num = 0;
			if (block.relative(0, absolute.y, 0).properties is BlockScaffolding && block.relative(0, absolute.y - 1, 0).properties is BlockScaffolding)
			{
				int x = (((bf & BlockFaces.NegativeX) <= (BlockFaces)0) ? 1 : (-1));
				byte b = 0;
				if (block.relative(0, absolute.y - 1, absolute.z * 2 - 1).properties is BlockScaffolding)
				{
					b++;
				}
				if (block.relative(0, absolute.y, absolute.z * 2 - 1).properties is BlockScaffolding)
				{
					b += 4;
				}
				if (block.relative(x, absolute.y - 1, absolute.z * 2 - 1).properties is BlockScaffolding)
				{
					b++;
				}
				if (block.relative(x, absolute.y, absolute.z * 2 - 1).properties is BlockScaffolding)
				{
					b += 4;
				}
				if (b == 5 || (b == 10 && absolute.x == (((bf & BlockFaces.NegativeX) > (BlockFaces)0) ? 1 : 0)))
				{
					if (tiles[2].Count == 0)
					{
						return default(STVector);
					}
					Rectangle rectangle = tiles[2][ATextureGroup.TextureHashMod(coordinate, BlockFaces.PositiveX, tiles[2].Count)];
					rectangle = new Rectangle(rectangle.xMin + ((absolute.z != 0) ? 0f : (rectangle.width / 2f)), rectangle.yMin + ((absolute.y != 0) ? 0f : (rectangle.height / 2f)), rectangle.width / 2f, rectangle.height / 2f);
					return new STVector(rectangle);
				}
				if (tiles[1].Count == 0)
				{
					return default(STVector);
				}
				int num4 = ATextureGroup.TextureHashMod(coordinate, BlockFaces.PositiveX, tiles[1].Count * 2);
				Rectangle rectangle2 = tiles[1][num4 >> 1];
				rectangle2 = ((absolute.y == 0) ? new Rectangle(rectangle2.xMin + (float)(num4 & 1) * rectangle2.width / 2f, rectangle2.yMin + rectangle2.height / 2f, rectangle2.width / 2f, rectangle2.height / 2f) : new Rectangle(rectangle2.xMin + (float)(num4 & 1) * rectangle2.width / 2f, rectangle2.yMin, rectangle2.width / 2f, rectangle2.height / 2f));
				return new STVector(rectangle2);
			}
		}
		else if ((bf & (BlockFaces.PositiveZ | BlockFaces.NegativeZ)) > (BlockFaces)0)
		{
			Coordinate coordinate2 = (((bf & BlockFaces.NegativeZ) <= (BlockFaces)0) ? (block.coordinate + new Vector3i(absolute.x, absolute.y, 0)) : (block.coordinate + new Vector3i(absolute.x, absolute.y, -1)));
			num = 0;
			if (block.relative(0, absolute.y, 0).properties is BlockScaffolding && block.relative(0, absolute.y - 1, 0).properties is BlockScaffolding)
			{
				int z = (((bf & BlockFaces.NegativeZ) <= (BlockFaces)0) ? 1 : (-1));
				byte b2 = 0;
				if (block.relative(absolute.x * 2 - 1, absolute.y - 1, 0).properties is BlockScaffolding)
				{
					b2++;
				}
				if (block.relative(absolute.x * 2 - 1, absolute.y, 0).properties is BlockScaffolding)
				{
					b2 += 4;
				}
				if (block.relative(absolute.x * 2 - 1, absolute.y - 1, z).properties is BlockScaffolding)
				{
					b2++;
				}
				if (block.relative(absolute.x * 2 - 1, absolute.y, z).properties is BlockScaffolding)
				{
					b2 += 4;
				}
				if (b2 == 5 || (b2 == 10 && absolute.z == (((bf & BlockFaces.NegativeZ) > (BlockFaces)0) ? 1 : 0)))
				{
					if (tiles[2].Count == 0)
					{
						return default(STVector);
					}
					Rectangle rectangle3 = tiles[2][ATextureGroup.TextureHashMod(coordinate2, BlockFaces.PositiveZ, tiles[2].Count)];
					rectangle3 = ((absolute.y != 0) ? ((absolute.x != 0) ? new Rectangle(rectangle3.xMin + rectangle3.width / 2f, rectangle3.yMin, rectangle3.width / 2f, rectangle3.height / 2f) : new Rectangle(rectangle3.xMin, rectangle3.yMin, rectangle3.width / 2f, rectangle3.height / 2f)) : ((absolute.x != 0) ? new Rectangle(rectangle3.xMin + rectangle3.width / 2f, rectangle3.yMin + rectangle3.height / 2f, rectangle3.width / 2f, rectangle3.height / 2f) : new Rectangle(rectangle3.xMin, rectangle3.yMin + rectangle3.height / 2f, rectangle3.width / 2f, rectangle3.height / 2f)));
					return new STVector(rectangle3);
				}
				if (tiles[1].Count == 0)
				{
					return default(STVector);
				}
				int num5 = ATextureGroup.TextureHashMod(coordinate2, BlockFaces.PositiveZ, tiles[1].Count * 2);
				Rectangle rectangle4 = tiles[1][num5 >> 1];
				rectangle4 = ((absolute.y == 0) ? new Rectangle(rectangle4.xMin + (float)(num5 & 1) * rectangle4.width / 2f, rectangle4.yMin + rectangle4.height / 2f, rectangle4.width / 2f, rectangle4.height / 2f) : new Rectangle(rectangle4.xMin + (float)(num5 & 1) * rectangle4.width / 2f, rectangle4.yMin, rectangle4.width / 2f, rectangle4.height / 2f));
				return new STVector(rectangle4);
			}
		}
		if (tiles[num].Count == 0)
		{
			return default(STVector);
		}
		return new STVector(tiles[num][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[num].Count)]);
	}
}
}
