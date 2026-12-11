using System.Collections.Generic;
using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public abstract class ABlockMineTrack : ASimpleSolidBlock
{
	public ABlockMineTrack(ushort id)
		: base(id)
	{
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		BlockProperties properties = block.relative(1, 0, 0).properties;
		BlockProperties properties2 = block.relative(0, 0, 1).properties;
		BlockProperties properties3 = block.relative(-1, 0, 0).properties;
		BlockProperties properties4 = block.relative(0, 0, -1).properties;
		if (model == null)
		{
			model = Object.Instantiate(AManager<AssetManager>.getInstance().minetracks, Vector3.zero, Quaternion.identity) as Transform;
		}
		Minetrack component = model.GetComponent<Minetrack>();
		component.trackNorth = properties2 is ABlockMineTrack;
		component.trackEast = properties is ABlockMineTrack;
		component.trackSouth = properties4 is ABlockMineTrack;
		component.trackWest = properties3 is ABlockMineTrack;
		component.SetProperRotation();
		return base.renderBlock(block, ref model);
	}

	public override string getName()
	{
		return "Mine Track";
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(127, 1u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[40], 1);
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[52], 1);
		}
		return constructionResources;
	}
}
}
