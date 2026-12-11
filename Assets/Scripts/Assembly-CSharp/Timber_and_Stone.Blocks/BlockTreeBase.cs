using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockTreeBase : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockTreeBase(ushort id)
		: base(id)
	{
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTransitionBasic("vanilla/grass", "grass")
			{
				name = "vanilla/grass",
				priority = 100f
			};
		}
		return tex;
	}

	public override float getFlamability()
	{
		return 0.3f;
	}

	public override bool canUnitWalkThrough()
	{
		return false;
	}

	public override bool canUnitWalkOn()
	{
		return false;
	}
}
}
