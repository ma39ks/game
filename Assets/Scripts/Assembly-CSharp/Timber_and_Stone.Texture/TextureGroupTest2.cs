using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public class TextureGroupTest2 : ATextureGroup
{
	private List<STVector> tiles = new List<STVector>();

	public TextureGroupTest2(string[] tBase)
	{
		TextureManager instance = AManager<TextureManager>.getInstance();
		if (tBase == null)
		{
			return;
		}
		foreach (string location in tBase)
		{
			if (instance.GetTexture(location, out STVector uv))
			{
				tiles.Add(uv);
			}
		}
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		return (tiles.Count != 0) ? tiles[(int)((uint)ATextureGroup.TextureHash(block.coordinate) % (uint)tiles.Count)] : default(STVector);
	}
}
}
