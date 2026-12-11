using System.Collections.Generic;
using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockFence : BlockProperties
{
	public BlockFence(ushort id)
		: base(id)
	{
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override bool isBuildable()
	{
		return true;
	}

	public override eConstructionType getConstructionType()
	{
		return eConstructionType.UTILITY;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		if (model == null)
		{
			model = Object.Instantiate(AManager<AssetManager>.getInstance().fence, Vector3.zero, Quaternion.identity) as Transform;
		}
		Fence component = model.GetComponent<Fence>();
		component.block = block;
		block.setMeta(component, overwrite: true);
		component.SetProperRotation();
		return null;
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}

	public override string getName()
	{
		return "Fence";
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

	public override void getPreviewBlocks(int variationIndex, out BlockProperties[,,] blocks, out IBlockData[,,][] datas)
	{
		datas = null;
		blocks = new BlockProperties[3, 2, 3];
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				blocks[i, 0, j] = BlockProperties.BlockGrass;
				blocks[i, 1, j] = this;
			}
		}
		blocks[1, 1, 1] = BlockProperties.BlockAir;
	}

	public override float getDurability()
	{
		return 10f;
	}

	public override float getFlamability()
	{
		return 0.7f;
	}
}
}
