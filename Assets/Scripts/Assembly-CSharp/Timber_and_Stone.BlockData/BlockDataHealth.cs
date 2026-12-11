using System;
using Timber_and_Stone.API;

namespace Timber_and_Stone.BlockData
{

[Serializable]
public class BlockDataHealth : IBlockData, IBlockDataSave
{
	public float HitPoints;

	public BlockDataHealth(float hp)
	{
		HitPoints = hp;
	}

	public BlockDataHealth(byte[] bytes, ushort version)
	{
		if (version == 1)
		{
			HitPoints = SaveHelper.GetSingle(bytes, 0);
		}
		else
		{
			HitPoints = 1f;
		}
	}

	public void Save(out byte[] bytes, out ushort version)
	{
		version = 1;
		bytes = SaveHelper.GetBytes(HitPoints);
	}
}
}
