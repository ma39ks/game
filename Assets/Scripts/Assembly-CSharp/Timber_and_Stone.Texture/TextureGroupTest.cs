using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public class TextureGroupTest : ATransitionTextureGroup
{
	private List<STVector>[] tiles = new List<STVector>[9];

	public TextureGroupTest(string[] tBase, string[] tA, string[] tB, string[] tC, string[] tD, string[] tE, string[] tF, string[] tG, string[] tH)
	{
		for (int i = 0; i < tiles.Length; i++)
		{
			tiles[i] = new List<STVector>();
		}
		TextureManager instance = AManager<TextureManager>.getInstance();
		STVector uv;
		if (tBase != null)
		{
			foreach (string location in tBase)
			{
				if (instance.GetTexture(location, out uv))
				{
					tiles[0].Add(uv);
				}
			}
		}
		if (tA != null)
		{
			foreach (string location2 in tA)
			{
				if (instance.GetTexture(location2, out uv))
				{
					tiles[1].Add(uv);
				}
			}
		}
		if (tB != null)
		{
			foreach (string location3 in tB)
			{
				if (instance.GetTexture(location3, out uv))
				{
					tiles[2].Add(uv);
				}
			}
		}
		if (tC != null)
		{
			foreach (string location4 in tC)
			{
				if (instance.GetTexture(location4, out uv))
				{
					tiles[3].Add(uv);
				}
			}
		}
		if (tD != null)
		{
			foreach (string location5 in tD)
			{
				if (instance.GetTexture(location5, out uv))
				{
					tiles[4].Add(uv);
				}
			}
		}
		if (tE != null)
		{
			foreach (string location6 in tE)
			{
				if (instance.GetTexture(location6, out uv))
				{
					tiles[5].Add(uv);
				}
			}
		}
		if (tF != null)
		{
			foreach (string location7 in tF)
			{
				if (instance.GetTexture(location7, out uv))
				{
					tiles[6].Add(uv);
				}
			}
		}
		if (tG != null)
		{
			foreach (string location8 in tG)
			{
				if (instance.GetTexture(location8, out uv))
				{
					tiles[7].Add(uv);
				}
			}
		}
		if (tH == null)
		{
			return;
		}
		foreach (string location9 in tH)
		{
			if (instance.GetTexture(location9, out uv))
			{
				tiles[8].Add(uv);
			}
		}
	}

	public override STVector GetTexture(IBlock block, BlockFaces bf)
	{
		return (tiles[0].Count != 0) ? tiles[0][(int)((uint)ATextureGroup.TextureHash(block.coordinate, bf) % (uint)tiles[0].Count)] : default(STVector);
	}

	public override STVector GetTransition(IBlock block, BlockFaces bf, ETransition t)
	{
		uint num = (uint)ATextureGroup.TextureHash(block.coordinate, bf);
		return ((((t == ETransition.A)) ? ((tiles[1].Count != 0) ? tiles[1][(int)(num % (uint)tiles[1].Count)] : default(STVector)) : ((((t == ETransition.B)) ? ((tiles[2].Count != 0) ? tiles[2][(int)(num % (uint)tiles[2].Count)] : default(STVector)) : ((((t == ETransition.C)) ? ((tiles[3].Count != 0) ? tiles[3][(int)(num % (uint)tiles[3].Count)] : default(STVector)) : ((((t == ETransition.D)) ? ((tiles[4].Count != 0) ? tiles[4][(int)(num % (uint)tiles[4].Count)] : default(STVector)) : ((((t == ETransition.E)) ? ((tiles[5].Count != 0) ? tiles[5][(int)(num % (uint)tiles[5].Count)] : default(STVector)) : ((((t == ETransition.F)) ? ((tiles[6].Count != 0) ? tiles[6][(int)(num % (uint)tiles[6].Count)] : default(STVector)) : ((((t == ETransition.G)) ? ((tiles[7].Count != 0) ? tiles[7][(int)(num % (uint)tiles[7].Count)] : default(STVector)) : ((((t == ETransition.H)) ? ((tiles[8].Count != 0) ? tiles[8][(int)(num % (uint)tiles[8].Count)] : default(STVector)) : ((((t == ETransition.Em)) ? ((tiles[5].Count != 0) ? tiles[5][(int)(num % (uint)tiles[5].Count)].MirrorXY() : default(STVector)) : ((((t == ETransition.Fm)) ? ((tiles[6].Count != 0) ? tiles[6][(int)(num % (uint)tiles[6].Count)].MirrorXY() : default(STVector)) : ((((t == ETransition.Gm)) ? ((tiles[7].Count != 0) ? tiles[7][(int)(num % (uint)tiles[7].Count)].MirrorXY() : default(STVector)) : ((((t == ETransition.Hm)) ? ((tiles[8].Count != 0) ? tiles[8][(int)(num % (uint)tiles[8].Count)].MirrorXY() : default(STVector)) : (default(STVector))))))))))))))))))))))))));
	}
}
}
