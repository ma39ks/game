using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

internal class SlopeThatch : ARoofSlope
{
	private ATextureGroup tex;

	public SlopeThatch(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Thatch Roof";
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(13, 5u)
		};
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.ROOFING;
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[13], 5);
		}
		return constructionResources;
	}

	public override bool canUnitWalkThrough()
	{
		return false;
	}

	public override float getFlamability()
	{
		return 1f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupRoof("vanilla/roof-thatch", "thatch")
			{
				name = "vanilla/roof-thatch"
			};
		}
		return tex;
	}
}
}
