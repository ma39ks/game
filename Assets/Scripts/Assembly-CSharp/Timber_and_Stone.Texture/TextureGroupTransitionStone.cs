using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupTransitionStone : ATransitionTextureGroup
{
	private List<Rectangle>[] tiles = new List<Rectangle>[10];

	public TextureGroupTransitionStone(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupTransitionStone(string[] dirs, string name)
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
		Vector3i absolute = block.coordinate.absolute;
		Rectangle rectangle = null;
		if ((bf & (BlockFaces.PositiveY | BlockFaces.NegativeY)) == 0)
		{
			if (tiles[0].Count != 0)
			{
				rectangle = tiles[0][ATextureGroup.TextureHashMod(block.coordinate, BlockFaces.PositiveY, tiles[0].Count)];
			}
		}
		else
		{
			int num = (int)((uint)(absolute.x * 2 + absolute.z) % 5u);
			switch (num)
			{
			case 1:
				if (block.relative(0, 0, 1).properties != block.properties || block.relative(1, 0, 0).properties != block.properties || block.relative(1, 0, 1).properties != block.properties)
				{
					num = 0;
				}
				break;
			case 2:
				if (block.relative(0, 0, -1).properties != block.properties || block.relative(1, 0, 0).properties != block.properties || block.relative(1, 0, -1).properties != block.properties)
				{
					num = 0;
				}
				break;
			case 3:
				if (block.relative(0, 0, 1).properties != block.properties || block.relative(-1, 0, 0).properties != block.properties || block.relative(-1, 0, 1).properties != block.properties)
				{
					num = 0;
				}
				break;
			case 4:
				if (block.relative(0, 0, -1).properties != block.properties || block.relative(-1, 0, 0).properties != block.properties || block.relative(-1, 0, -1).properties != block.properties)
				{
					num = 0;
				}
				break;
			}
			switch (num)
			{
			case 1:
				if (tiles[1].Count != 0)
				{
					rectangle = tiles[1][ATextureGroup.TextureHashMod(block.coordinate, BlockFaces.PositiveY, tiles[1].Count)];
					rectangle = new Rectangle(rectangle.xMin, rectangle.yMin, rectangle.width / 2f, rectangle.height / 2f);
				}
				break;
			case 2:
				if (tiles[1].Count != 0)
				{
					rectangle = tiles[1][ATextureGroup.TextureHashMod(block.coordinate + new Vector3i(0, 0, -1), BlockFaces.PositiveY, tiles[1].Count)];
					rectangle = new Rectangle(rectangle.xMin, rectangle.yMin + rectangle.height / 2f, rectangle.width / 2f, rectangle.height / 2f);
				}
				break;
			case 3:
				if (tiles[1].Count != 0)
				{
					rectangle = tiles[1][ATextureGroup.TextureHashMod(block.coordinate + new Vector3i(-1, 0, 0), BlockFaces.PositiveY, tiles[1].Count)];
					rectangle = new Rectangle(rectangle.xMin + rectangle.width / 2f, rectangle.yMin, rectangle.width / 2f, rectangle.height / 2f);
				}
				break;
			case 4:
				if (tiles[1].Count != 0)
				{
					rectangle = tiles[1][ATextureGroup.TextureHashMod(block.coordinate + new Vector3i(-1, 0, -1), BlockFaces.PositiveY, tiles[1].Count)];
					rectangle = new Rectangle(rectangle.xMin + rectangle.width / 2f, rectangle.yMin + rectangle.height / 2f, rectangle.width / 2f, rectangle.height / 2f);
				}
				break;
			case 0:
				if (tiles[0].Count != 0)
				{
					rectangle = tiles[0][ATextureGroup.TextureHashMod(block.coordinate, BlockFaces.PositiveY, tiles[0].Count)];
				}
				break;
			}
		}
		if (rectangle == null)
		{
			return default(STVector);
		}
		return new STVector(rectangle);
	}

	public override STVector GetTransition(IBlock block, BlockFaces bf, ETransition t)
	{
		uint num = (uint)ATextureGroup.TextureHash(block.coordinate, bf);
		switch (t)
		{
		case ETransition.A:
			if (tiles[2].Count != 0)
			{
				return new STVector(tiles[2][(int)(num % (uint)tiles[2].Count)]);
			}
			break;
		case ETransition.B:
			if (tiles[3].Count != 0)
			{
				return new STVector(tiles[3][(int)(num % (uint)tiles[3].Count)]);
			}
			break;
		case ETransition.C:
			if (tiles[4].Count != 0)
			{
				return new STVector(tiles[4][(int)(num % (uint)tiles[4].Count)]);
			}
			break;
		case ETransition.D:
			if (tiles[5].Count != 0)
			{
				return new STVector(tiles[5][(int)(num % (uint)tiles[5].Count)]);
			}
			break;
		case ETransition.E:
			if (tiles[6].Count != 0)
			{
				return new STVector(tiles[6][(int)(num % (uint)tiles[6].Count)]);
			}
			break;
		case ETransition.F:
			if (tiles[7].Count != 0)
			{
				return new STVector(tiles[7][(int)(num % (uint)tiles[7].Count)]);
			}
			break;
		case ETransition.G:
			if (tiles[8].Count != 0)
			{
				return new STVector(tiles[8][(int)(num % (uint)tiles[8].Count)]);
			}
			break;
		case ETransition.H:
			if (tiles[9].Count != 0)
			{
				return new STVector(tiles[9][(int)(num % (uint)tiles[9].Count)]);
			}
			break;
		case ETransition.Em:
			if (tiles[6].Count != 0)
			{
				return new STVector(tiles[6][(int)(num % (uint)tiles[6].Count)]).MirrorXY();
			}
			break;
		case ETransition.Fm:
			if (tiles[7].Count != 0)
			{
				return new STVector(tiles[7][(int)(num % (uint)tiles[7].Count)]).MirrorXY();
			}
			break;
		case ETransition.Gm:
			if (tiles[8].Count != 0)
			{
				return new STVector(tiles[8][(int)(num % (uint)tiles[8].Count)]).MirrorXY();
			}
			break;
		case ETransition.Hm:
			if (tiles[9].Count != 0)
			{
				return new STVector(tiles[9][(int)(num % (uint)tiles[9].Count)]).MirrorXY();
			}
			break;
		}
		return default(STVector);
	}
}
}
