using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Trader : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction", "vanilla.build.structure", "vanilla.upgrade.storage" };

	public Trader(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanTraderModel_M : AManager<AssetManager>.getInstance().humanTraderModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageTrader_M : AManager<AssetManager>.getInstance().imageTrader_F;
	}

	public override string getProfessionName()
	{
		return "Trader";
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
			return new TaskMoveToHall(unit);
		}
		return null;
	}
}
}
