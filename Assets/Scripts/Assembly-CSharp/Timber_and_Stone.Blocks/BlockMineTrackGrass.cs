using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockMineTrackGrass : ABlockMineTrack
{
	public BlockMineTrackGrass(ushort id)
		: base(id)
	{
		setUVAll(new Vector2(0f, 0f));
	}
}
}
