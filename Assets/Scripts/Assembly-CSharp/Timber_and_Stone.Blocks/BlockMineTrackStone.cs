using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockMineTrackStone : ABlockMineTrack
{
	public BlockMineTrackStone(ushort id)
		: base(id)
	{
		setUVAll(new Vector2(0f, 2f));
	}
}
}
