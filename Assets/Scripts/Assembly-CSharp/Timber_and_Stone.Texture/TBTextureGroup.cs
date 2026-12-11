using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

internal class TBTextureGroup : ATextureGroup
{
	private List<STVector> tilesTop = new List<STVector>();

	private List<STVector> tilesSide = new List<STVector>();

	public TBTextureGroup(string[] tBase, string[] tSide)
	{
		TextureManager instance = AManager<TextureManager>.getInstance();
		STVector uv;
		if (tBase != null)
		{
			foreach (string location in tBase)
			{
				if (instance.GetTexture(location, out uv))
				{
					tilesTop.Add(uv);
				}
			}
		}
		if (tBase == null)
		{
			return;
		}
		foreach (string location2 in tSide)
		{
			if (instance.GetTexture(location2, out uv))
			{
				tilesSide.Add(uv);
			}
		}
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		if ((bf & (BlockFaces.PositiveY | BlockFaces.NegativeY)) > (BlockFaces)0)
		{
			return (tilesTop.Count != 0) ? tilesTop[(int)((uint)ATextureGroup.TextureHash(block.coordinate) % (uint)tilesTop.Count)] : default(STVector);
		}
		return (tilesSide.Count != 0) ? tilesSide[(int)((uint)ATextureGroup.TextureHash(block.coordinate) % (uint)tilesSide.Count)] : default(STVector);
	}
}
}
