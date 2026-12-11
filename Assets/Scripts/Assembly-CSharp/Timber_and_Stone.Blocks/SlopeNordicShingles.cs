using System.Collections.Generic;
using Timber_and_Stone.Texture;

namespace Timber_and_Stone.Blocks
{

internal class SlopeNordicShingles : ARoofSlope
{
	private ATextureGroup tex;

	public SlopeNordicShingles(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Nordic Shingles";
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(40, 2u)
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
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[40], 2);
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
			tex = new TextureGroupRoof("vanilla/roof-nordicshingles", "woodtile")
			{
				name = "vanilla/roof-nordicshingles"
			};
		}
		return tex;
	}
}
}
