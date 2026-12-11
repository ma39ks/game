using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public class TextureGroupTransitionBasic : ATransitionTextureGroup
{
	private List<Rectangle>[] tiles = new List<Rectangle>[13];

	public TextureGroupTransitionBasic(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
	}

	public TextureGroupTransitionBasic(string[] dirs, string name)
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
		if (tiles[0].Count == 0)
		{
			return default(STVector);
		}
		return new STVector(tiles[0][ATextureGroup.TextureHashMod(block.coordinate, bf, tiles[0].Count)]);
	}

	public override STVector GetTransition(IBlock block, BlockFaces bf, ETransition t)
	{
		uint num = (uint)ATextureGroup.TextureHash(block.coordinate, bf);
		switch (t)
		{
		case ETransition.A:
			if (tiles[1].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[1][(int)(num % (uint)tiles[1].Count)]);
		case ETransition.B:
			if (tiles[2].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[2][(int)(num % (uint)tiles[2].Count)]);
		case ETransition.C:
			if (tiles[3].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[3][(int)(num % (uint)tiles[3].Count)]);
		case ETransition.D:
			if (tiles[4].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[4][(int)(num % (uint)tiles[4].Count)]);
		case ETransition.E:
			if (tiles[5].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[5][(int)(num % (uint)tiles[5].Count)]);
		case ETransition.F:
			if (tiles[6].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[6][(int)(num % (uint)tiles[6].Count)]);
		case ETransition.G:
			if (tiles[7].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[7][(int)(num % (uint)tiles[7].Count)]);
		case ETransition.H:
			if (tiles[8].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[8][(int)(num % (uint)tiles[8].Count)]);
		case ETransition.Em:
			if (tiles[5].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[5][(int)(num % (uint)tiles[5].Count)]).MirrorXY();
		case ETransition.Fm:
			if (tiles[6].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[6][(int)(num % (uint)tiles[6].Count)]).MirrorXY();
		case ETransition.Gm:
			if (tiles[7].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[7][(int)(num % (uint)tiles[7].Count)]).MirrorXY();
		case ETransition.Hm:
			if (tiles[8].Count == 0)
			{
				return default(STVector);
			}
			return new STVector(tiles[8][(int)(num % (uint)tiles[8].Count)]).MirrorXY();
		default:
			return default(STVector);
		}
	}
}
}
