using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class StoneMason : AProfessionCrafter<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction", "vanilla.build.structure", "vanilla.upgrade.storage", "vanilla.craft.resource", "vanilla.craft.resource.keep" };

	public StoneMason(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanStoneMasonModel_M : AManager<AssetManager>.getInstance().humanStoneMasonModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageStoneMason_M : AManager<AssetManager>.getInstance().imageStoneMason_F;
	}

	public override string getProfessionName()
	{
		return "Stone Mason";
	}

	public override ItemList GetDefaultItems()
	{
		return null;
	}

	public override List<string> getWorkPools()
	{
		return new List<string>();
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
			if (unit.preferences["preference.train"] && getLevel() < 3)
			{
				AWorkTask work2 = unit.faction.getWorkPool().getWork(unit, new string[1] { "vanilla.train" });
				if (work2 != null)
				{
					work2.unit = unit;
					return work2;
				}
			}
		}
		return null;
	}
}
}
