using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockBrick7 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockBrick7(ushort id)
		: base(id)
	{
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.WALLS;
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Great Stone";
	}

	public override float getDurability()
	{
		return 30f;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(2, 4u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[2], 4);
		}
		return constructionResources;
	}

	public override float getFlamability()
	{
		return 0.1f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupBrick("vanilla/wall-greatstone/", "brick")
			{
				name = "vanilla/wall-greatstone"
			};
		}
		return tex;
	}
}
}
