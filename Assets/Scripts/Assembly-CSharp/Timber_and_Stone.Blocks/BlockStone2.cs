using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockStone2 : ASimpleSolidBlock
{
	public BlockStone2(ushort id)
		: base(id)
	{
		Rectangle texture = AManager<AssetManager>.getInstance().GetTexture("vanilla/stone/stoneA0_d.png");
		// orig read "Vanilla/stone1_d.png", a file no tileset ever shipped: the miss fell
		// back to atlas cell (0,0), so every stone face sampled the corner texels (grey
		// sheets pre-fix, magenta patches after) — user report 13.12, white contours on
		// objects in the old save; an existing stone tile keeps the source intent.
		setUVAll(texture);
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Stone";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		uint num = 4u;
		if (Random.Range(0, 2) == 1)
		{
			num++;
		}
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(2, num)
		};
	}

	public override float getDurability()
	{
		return 15f;
	}
}
}
