using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

internal class SlopeGrass : ASlopeBlock
{
	private ATextureGroup tex;

	public SlopeGrass(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Grass";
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
			new KeyValuePair<int, uint>(1, 2u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[1], 2);
		}
		return constructionResources;
	}

	public override bool canUnitWalkThrough()
	{
		return false;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = BlockProperties.BlockGrass.getTextures();
		}
		return tex;
	}
}
}
