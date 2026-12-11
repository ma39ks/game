using Timber_and_Stone.API;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockWaterFlowing : BlockProperties
{
	public BlockWaterFlowing(ushort id)
		: base(id)
	{
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override bool canUnitWalkThrough()
	{
		return true;
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		if (model == null)
		{
			int num = 0;
			BlockProperties properties = block.relative(1, 0, 0).properties;
			if (properties is BlockWater || properties is BlockWaterFlowing)
			{
				num |= 1;
			}
			properties = block.relative(0, 0, 1).properties;
			if (properties is BlockWater || properties is BlockWaterFlowing)
			{
				num |= 2;
			}
			properties = block.relative(-1, 0, 0).properties;
			if (properties is BlockWater || properties is BlockWaterFlowing)
			{
				num |= 4;
			}
			properties = block.relative(0, 0, -1).properties;
			if (properties is BlockWater || properties is BlockWaterFlowing)
			{
				num |= 8;
			}
			switch (num)
			{
			case 1:
			case 11:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillSideObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 270f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 2:
			case 7:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillSideObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 180f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 4:
			case 14:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillSideObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 90f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 8:
			case 13:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillSideObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 0f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 3:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillDiagObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 180f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 6:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillDiagObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 90f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 12:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillDiagObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 0f;
				model.eulerAngles = eulerAngles;
				break;
			}
			case 9:
			{
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillDiagObj, Vector3.zero, Quaternion.identity) as Transform;
				Vector3 eulerAngles = model.eulerAngles;
				eulerAngles.y = 270f;
				model.eulerAngles = eulerAngles;
				break;
			}
			default:
				model = Object.Instantiate(AManager<WaterManager>.getInstance().waterFillUpObj, Vector3.zero, Quaternion.identity) as Transform;
				break;
			}
		}
		return null;
	}

	public override string getName()
	{
		return "Flowing Water";
	}
}
}
