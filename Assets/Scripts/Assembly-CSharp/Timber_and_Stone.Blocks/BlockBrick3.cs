using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockBrick3 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockBrick3(ushort id)
		: base(id)
	{
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.WALLS;
	}

	public override string getName()
	{
		return "Timbered Brick";
	}

	public override float getDurability()
	{
		return 25f;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[2]
		{
			new KeyValuePair<int, uint>(45, 2u),
			new KeyValuePair<int, uint>(40, 1u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[45], 2);
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[40], 1);
		}
		return constructionResources;
	}

	public override float getFlamability()
	{
		return 0.4f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupBrick("vanilla/wall-timberbrick/", "brick")
			{
				name = "vanilla/wall-timberbrick"
			};
		}
		return tex;
	}
}
}
