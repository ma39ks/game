using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class WoodChopper : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction", "vanilla.choptree", "vanilla.build.structure", "vanilla.upgrade.storage", "vanilla.debush" };

	public static List<string> independentWorkPools = new List<string> { "vanilla.independentlychoptree" };

	public WoodChopper(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanWoodChopperModel_M : AManager<AssetManager>.getInstance().humanWoodChopperModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageWoodChopper_M : AManager<AssetManager>.getInstance().imageWoodChopper_F;
	}

	public override string getProfessionName()
	{
		return "Wood Chopper";
	}

	public override ItemList GetDefaultItems()
	{
		return null;
	}

	public override List<string> getWorkPools()
	{
		return workPools;
	}

	public override ATask getProfessionTask()
	{
		if (unit.faction != null)
		{
			AWorkTask work = unit.faction.getWorkPool().getWork(unit, workPools.ToArray());
			if (work != null)
			{
				work.unit = unit;
				return work;
			}
			if (unit.preferences["preference.chopclosesttree"])
			{
				work = unit.faction.getWorkPool().getWork(unit, independentWorkPools.ToArray());
				if (work != null)
				{
					work.unit = unit;
					return work;
				}
			}
		}
		return null;
	}
}
}
