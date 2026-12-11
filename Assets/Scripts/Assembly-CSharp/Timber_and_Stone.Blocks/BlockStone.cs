using System.Collections.Generic;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Blocks
{

public class BlockStone : ATransitionSolidBlock
{
	private ATextureGroup tex;

	private Rectangle[] uv = new Rectangle[12];

	public BlockStone(ushort id)
		: base(id)
	{
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override string getName()
	{
		return "Stone";
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.TERRAIN;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		uint value = 4u;
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(2, value)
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

	public override float getDurability()
	{
		return 15f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupTransitionStone("vanilla/stone", "stone")
			{
				name = "vanilla/stone",
				priority = 95f
			};
		}
		return tex;
	}
}
}
