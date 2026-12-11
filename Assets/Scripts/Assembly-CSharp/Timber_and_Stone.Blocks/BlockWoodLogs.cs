using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockWoodLogs : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockWoodLogs(ushort id)
		: base(id)
	{
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Wood Logs";
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.WALLS;
	}

	public override float getDurability()
	{
		return 10f;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(3, 2u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[3], 2);
		}
		return constructionResources;
	}

	public override float getFlamability()
	{
		return 1f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupBrick("vanilla/wall-woodlogs", "woodlogs")
			{
				name = "vanilla/wall-woodlogs"
			};
		}
		return tex;
	}
}
}
