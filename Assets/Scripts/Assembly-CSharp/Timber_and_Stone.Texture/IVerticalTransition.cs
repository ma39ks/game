using Timber_and_Stone.API;
using Timber_and_Stone.Blocks;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Texture
{

public interface IVerticalTransition
{
	STVector GetVerticalTransition(IBlock block, BlockFaces bf);
}
}
