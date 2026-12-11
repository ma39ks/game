using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockDirt0 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockDirt0(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Dirt";
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.TERRAIN;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(1, 4u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[1], 4);
		}
		return constructionResources;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTransitionBasic("vanilla/dirt", "dirt")
			{
				name = "vanilla/dirt",
				priority = 90f
			};
		}
		return tex;
	}
}
}
