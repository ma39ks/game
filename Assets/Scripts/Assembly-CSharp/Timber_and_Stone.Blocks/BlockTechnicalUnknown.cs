using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public sealed class BlockTechnicalUnknown : BlockTechnical
{
	public BlockTechnicalUnknown(ushort id)
		: base(id)
	{
		color = new Color(1f, 1f, 1f);
		hide = false;
	}

	public override string getName()
	{
		return "Block Technical Unknown " + getID();
	}
}
}
