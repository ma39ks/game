using Timber_and_Stone.Blocks;

namespace Timber_and_Stone.API
{

public interface IBlock
{
	BlockProperties properties { get; set; }

	Coordinate coordinate { get; }

	bool inWorld { get; }

	float HP { get; set; }

	IBlock relative(int x, int y, int z);

	T getMeta<T>() where T : IBlockData;

	bool setMeta(IBlockData meta, bool overwrite);

	void removeMeta<T>() where T : IBlockData;
}
}
