using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockPlaster2 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockPlaster2(ushort id)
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
		return "Mossy Plaster";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(44, 1u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[44], 2);
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[40], 1);
		}
		return constructionResources;
	}

	public override float getDurability()
	{
		return 10f;
	}

	public override float getFlamability()
	{
		return 0.6f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupBrick("vanilla/wall-mossyplaster", "brick")
			{
				name = "vanilla/wall-mossyplaster"
			};
		}
		return tex;
	}
}
}
