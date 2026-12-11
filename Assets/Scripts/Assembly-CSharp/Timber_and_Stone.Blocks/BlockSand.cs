using System.Collections.Generic;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Blocks
{

public class BlockSand : ATransitionSolidBlock
{
	private ATextureGroup tex;

	private Rectangle[] uv = new Rectangle[8];

	public BlockSand(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Sand";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(5, 4u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[5], 4);
		}
		return constructionResources;
	}

	public override float getDurability()
	{
		return 3f;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.TERRAIN;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTransitionBasic("vanilla/sand", "sand")
			{
				name = "sand",
				priority = 80f
			};
		}
		return tex;
	}
}
}
