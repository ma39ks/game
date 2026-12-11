using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockAir : BlockProperties
{
	public BlockAir(ushort id)
		: base(id)
	{
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override bool canUnitWalkThrough()
	{
		return true;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		return null;
	}
}
}
