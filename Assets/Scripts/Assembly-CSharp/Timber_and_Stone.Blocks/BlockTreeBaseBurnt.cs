using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockTreeBaseBurnt : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockTreeBaseBurnt(ushort id)
		: base(id)
	{
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTransitionBasic("vanilla/char", "char")
			{
				name = "vanilla/char",
				priority = 95f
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
