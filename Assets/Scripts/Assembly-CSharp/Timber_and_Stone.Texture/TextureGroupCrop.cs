using System.Collections.Generic;
using System.IO;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TextureGroupCrop : ATextureGroup
{
	private List<Rectangle>[] tiles = new List<Rectangle>[3];

	public TextureGroupCrop(string dir, string name)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<Rectangle>();
		}
		LoadTextures(dir, name);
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

	public STVector GetTexture(IBlock block, int stage)
	{
		Rectangle rectangle = null;
		if (stage >= 0 && stage < tiles.Length && tiles[stage].Count != 0)
		{
			rectangle = tiles[stage][ATextureGroup.TextureHashMod(block.coordinate, BlockFaces.PositiveY, tiles[stage].Count)];
		}
		if (rectangle == null)
		{
			return default(STVector);
		}
		return new STVector(rectangle);
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		return GetTexture(block, (int)bf);
	}
}
}
