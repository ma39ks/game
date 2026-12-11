using Timber_and_Stone.API;

namespace Timber_and_Stone.BlockData
{

public class BlockDataVariant : IBlockData, IBlockDataSave
{
	public uint variant;

	public BlockDataVariant(uint variance)
	{
		variant = variance;
	}

	public BlockDataVariant(byte[] bytes, ushort version)
	{
		if (version == 1)
		{
			variant = SaveHelper.GetUInt32(bytes, 0);
		}
		else
		{
			variant = 0u;
		}
	}

	public void Save(out byte[] bytes, out ushort version)
	{
		version = 1;
		bytes = SaveHelper.GetBytes(variant);
	}

	public static implicit operator uint(BlockDataVariant v)
	{
		return v?.variant ?? 0;
	}
}
}
