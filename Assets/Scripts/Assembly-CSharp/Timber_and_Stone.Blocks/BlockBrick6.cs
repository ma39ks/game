using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockBrick6 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockBrick6(ushort id)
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
		return "Pale Brick";
	}

	public override float getDurability()
	{
		return 25f;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(45, 4u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[45], 4);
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
			tex = new TextureGroupBrick("vanilla/wall-morteredbrick/", "brick")
			{
				name = "vanilla/wall-morteredbrick"
			};
		}
		return tex;
	}
}
}
