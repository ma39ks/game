using Timber_and_Stone.API;

namespace Timber_and_Stone.BlockData
{

public class BlockDataTextureVariant : IBlockData, IBlockDataSave
{
	public TextureVariant variant;

	public BlockDataTextureVariant(byte flags)
		: this((TextureVariant)flags)
	{
	}

	public BlockDataTextureVariant(uint flags)
		: this((TextureVariant)flags)
	{
	}

	public BlockDataTextureVariant(TextureVariant flags)
	{
		variant = flags;
	}

	public BlockDataTextureVariant(byte[] bytes, ushort version)
	{
		if (version == 1)
		{
			variant = (TextureVariant)SaveHelper.GetUInt32(bytes, 0);
		}
		else
		{
			variant = TextureVariant.None;
		}
	}

	public bool checkVariant(TextureVariant flags)
	{
		return (int)(variant & flags) > 0;
	}

	public void setVariant(TextureVariant flags, bool value)
	{
		if (value)
		{
			variant |= flags;
		}
		else
		{
			variant &= (TextureVariant)(byte)(~(int)flags);
		}
	}

	public void Save(out byte[] bytes, out ushort version)
	{
		version = 1;
		bytes = SaveHelper.GetBytes((uint)variant);
	}

	public static implicit operator uint(BlockDataTextureVariant v)
	{
		return (uint)(v?.variant ?? TextureVariant.None);
	}
}
}
