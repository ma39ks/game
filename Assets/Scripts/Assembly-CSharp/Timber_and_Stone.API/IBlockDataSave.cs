namespace Timber_and_Stone.API
{

public interface IBlockDataSave : IBlockData
{
	void Save(out byte[] bytes, out ushort version);
}
}
