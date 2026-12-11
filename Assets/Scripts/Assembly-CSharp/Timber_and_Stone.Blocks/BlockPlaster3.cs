using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockPlaster3 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockPlaster3(ushort id)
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
		return "Plastered Brick";
	}

	public override float getDurability()
	{
		return 25f;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(44, 2u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[44], 2);
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[45], 2);
		}
		return constructionResources;
	}

	public override float getFlamability()
	{
		return 0.2f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupBrick("vanilla/wall-plasterbrick/", "brick")
			{
				name = "vanilla/wall-plasterbrick"
			};
		}
		return tex;
	}
}
}
