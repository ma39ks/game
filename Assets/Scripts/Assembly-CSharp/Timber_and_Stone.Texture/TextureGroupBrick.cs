using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.BlockData;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupBrick : ATextureGroup
{
	private static int[] LUT = new int[16]
	{
		74, 76, 74, 75, 82, 70, 68, 69, 82, 72,
		66, 73, 82, 71, 67, 65
	};

	private List<Rectangle>[] tiles = new List<Rectangle>[18];

	public TextureGroupBrick(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupBrick(string[] dirs, string name)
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
		int mask = 0;
		BlockDataTextureVariant meta = block.getMeta<BlockDataTextureVariant>();
		if (meta != null && meta.checkVariant(TextureVariant.Pillar))
		{
			if ((bf & (BlockFaces.PositiveX | BlockFaces.NegativeX)) > (BlockFaces)0)
			{
				if (TextureEqual(block, 0, 1, 0))
				{
					mask++;
				}
				if (TextureEqual(block, 0, -1, 0))
				{
					mask += 2;
				}
				mask = LUT[mask];
				mask -= 65;
			}
			else if ((bf & (BlockFaces.PositiveZ | BlockFaces.NegativeZ)) > (BlockFaces)0)
			{
				if (TextureEqual(block, 0, 1, 0))
				{
					mask++;
				}
				if (TextureEqual(block, 0, -1, 0))
				{
					mask += 2;
				}
				mask = LUT[mask];
				mask -= 65;
			}
			else
			{
				mask = 12;
			}
		}
		else if (meta == null || !meta.checkVariant(TextureVariant.Trimless))
		{
			if ((bf & (BlockFaces.PositiveX | BlockFaces.NegativeX)) > (BlockFaces)0)
			{
				if (TextureEqual(block, 0, 1, 0))
				{
					mask++;
				}
				if (TextureEqual(block, 0, -1, 0))
				{
					mask += 2;
				}
				if (bf == BlockFaces.PositiveX)
				{
					if (TextureEqual(block, 0, 0, -1))
					{
						mask += 4;
					}
					if (TextureEqual(block, 0, 0, 1))
					{
						mask += 8;
					}
					if (TextureEqual(block, 0, 1, -1))
					{
						mask += 16;
					}
					if (TextureEqual(block, 0, 1, 1))
					{
						mask += 32;
					}
					if (TextureEqual(block, 0, -1, -1))
					{
						mask += 64;
					}
					if (TextureEqual(block, 0, -1, 1))
					{
						mask += 128;
					}
				}
				else
				{
					if (TextureEqual(block, 0, 0, 1))
					{
						mask += 4;
					}
					if (TextureEqual(block, 0, 0, -1))
					{
						mask += 8;
					}
					if (TextureEqual(block, 0, 1, 1))
					{
						mask += 16;
					}
					if (TextureEqual(block, 0, 1, -1))
					{
						mask += 32;
					}
					if (TextureEqual(block, 0, -1, 1))
					{
						mask += 64;
					}
					if (TextureEqual(block, 0, -1, -1))
					{
						mask += 128;
					}
				}
				CalculateTexuture(ref mask);
			}
			else if ((bf & (BlockFaces.PositiveZ | BlockFaces.NegativeZ)) > (BlockFaces)0)
			{
				if (TextureEqual(block, 0, 1, 0))
				{
					mask++;
				}
				if (TextureEqual(block, 0, -1, 0))
				{
					mask += 2;
				}
				if (bf == BlockFaces.PositiveZ)
				{
					if (TextureEqual(block, 1, 0, 0))
					{
						mask += 4;
					}
					if (TextureEqual(block, -1, 0, 0))
					{
						mask += 8;
					}
					if (TextureEqual(block, 1, 1, 0))
					{
						mask += 16;
					}
					if (TextureEqual(block, -1, 1, 0))
					{
						mask += 32;
					}
					if (TextureEqual(block, 1, -1, 0))
					{
						mask += 64;
					}
					if (TextureEqual(block, -1, -1, 0))
					{
						mask += 128;
					}
				}
				else
				{
					if (TextureEqual(block, -1, 0, 0))
					{
						mask += 4;
					}
					if (TextureEqual(block, 1, 0, 0))
					{
						mask += 8;
					}
					if (TextureEqual(block, -1, 1, 0))
					{
						mask += 16;
					}
					if (TextureEqual(block, 1, 1, 0))
					{
						mask += 32;
					}
					if (TextureEqual(block, -1, -1, 0))
					{
						mask += 64;
					}
					if (TextureEqual(block, 1, -1, 0))
					{
						mask += 128;
					}
				}
				CalculateTexuture(ref mask);
			}
			else
			{
				mask = 12;
			}
		}
		if (tiles[mask].Count == 0)
		{
			return default(STVector);
		}
		return new STVector(tiles[mask][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[mask].Count)]);
	}

	private bool TextureEqual(IBlock block, int x, int y, int z)
	{
		IBlock block2 = block.relative(x, y, z);
		if (!ATextureGroup.Equals(this, block2.properties))
		{
			return false;
		}
		BlockDataTextureVariant meta = block.getMeta<BlockDataTextureVariant>();
		BlockDataTextureVariant meta2 = block2.getMeta<BlockDataTextureVariant>();
		if (meta2 != null && meta2.checkVariant(TextureVariant.Pillar) && meta != null && meta.checkVariant(TextureVariant.Pillar))
		{
			return true;
		}
		if (meta2 != null && meta2.checkVariant(TextureVariant.Trimless))
		{
			return false;
		}
		return true;
	}

	private void CalculateTexuture(ref int mask)
	{
		switch (mask)
		{
		case 127:
			mask = 78;
			break;
		case 191:
			mask = 79;
			break;
		case 223:
			mask = 81;
			break;
		case 239:
			mask = 80;
			break;
		case 63:
			mask = 71;
			break;
		case 13:
		case 207:
			mask = 67;
			break;
		case 29:
		case 93:
			mask = 70;
			break;
		case 45:
		case 173:
			mask = 72;
			break;
		case 23:
			mask = 70;
			break;
		case 43:
			mask = 72;
			break;
		case 7:
		case 69:
		case 71:
			mask = 68;
			break;
		case 11:
		case 137:
		case 139:
			mask = 66;
			break;
		case 5:
		case 9:
			mask = 76;
			break;
		case 78:
			mask = 68;
			break;
		case 142:
			mask = 66;
			break;
		case 175:
			mask = 73;
			break;
		case 95:
			mask = 69;
			break;
		case 110:
		case 111:
			mask = 68;
			break;
		case 158:
		case 159:
			mask = 66;
			break;
		default:
			mask = LUT[mask & 0xF];
			break;
		}
		mask -= 65;
	}
}
}
