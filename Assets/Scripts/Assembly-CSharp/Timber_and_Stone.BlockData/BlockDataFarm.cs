using System;
using Timber_and_Stone.API;

namespace Timber_and_Stone.BlockData
{

[Serializable]
public class BlockDataFarm : IBlockData, IBlockDataSave
{
	public float growth = float.NaN;

	public ushort timeout;

	public BlockDataFarm()
	{
	}

	public BlockDataFarm(byte[] bytes, ushort version)
	{
		if (version == 1)
		{
			growth = SaveHelper.GetSingle(bytes, 0);
			timeout = SaveHelper.GetUInt16(bytes, 4);
		}
	}

	public void Save(out byte[] bytes, out ushort version)
	{
		version = 1;
		bytes = new byte[6];
		byte[] bytes2 = SaveHelper.GetBytes(growth);
		Array.Copy(bytes2, bytes, bytes2.Length);
		bytes2 = SaveHelper.GetBytes(timeout);
		Array.Copy(bytes2, 0, bytes, 4, bytes2.Length);
	}
}
}
