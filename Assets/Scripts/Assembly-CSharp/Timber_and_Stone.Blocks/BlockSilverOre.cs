using System.Collections.Generic;
using Timber_and_Stone.Texture;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockSilverOre : ABlockOre
{
	public BlockSilverOre(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Silver Ore";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		uint num = 1u;
		if (Random.Range(0, 2) == 1)
		{
			num++;
		}
		if (Random.Range(0, 3) == 1)
		{
			num++;
		}
		return new KeyValuePair<int, uint>[2]
		{
			new KeyValuePair<int, uint>(22, num),
			new KeyValuePair<int, uint>(2, 1u)
		};
	}

	public override int getMinimumRequiredLevel()
	{
		return 8;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTest2(new string[1] { "vanilla/ore/silver2" })
			{
				name = "vanilla/stone"
			};
		}
		return tex;
	}
}
}
