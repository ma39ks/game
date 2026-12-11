using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockBurnt : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockBurnt(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Charred Dirt";
	}

	public override bool isBuildable()
	{
		return false;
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
			tex = new TextureGroupTransitionBasic("vanilla/char", "char")
			{
				name = "vanilla/char",
				priority = 95f
			};
		}
		return tex;
	}
}
}
