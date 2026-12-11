using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public abstract class ABlockOre : ATransitionSolidBlock
{
	protected ATextureGroup tex;

	public ABlockOre(ushort id)
		: base(id)
	{
	}
}
}
