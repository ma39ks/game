using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

public class BlockPavestone0 : ATransitionSolidBlock
{
	private ATextureGroup tex;

	public BlockPavestone0(ushort id)
		: base(id)
	{
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Pavestone Brown";
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.FLOORING;
	}

	public override float getDurability()
	{
		return 15f;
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
			tex = new TextureGroupStone("vanilla/pavestone-brown/", "pavestone");
		}
		return tex;
	}
}
}
