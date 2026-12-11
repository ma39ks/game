using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Infantry : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction" };

	public Infantry(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanInfantryModel_M : AManager<AssetManager>.getInstance().humanInfantryModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageInfantry_M : AManager<AssetManager>.getInstance().imageInfantry_F;
	}

	public override string getProfessionName()
	{
		return "Infantry";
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
			List<string> list = new List<string>(workPools);
			if (unit.preferences["preference.patrol"])
			{
				list.Add("vanilla.military.patrol");
			}
			if (unit.preferences["preference.guard"])
			{
				list.Add("vanilla.military.guard");
			}
			if (unit.preferences["preference.operatesiege"])
			{
				list.Add("vanilla.military.ballista");
			}
			AWorkTask work = unit.faction.getWorkPool().getWork(unit, list.ToArray());
			if (work != null)
			{
				work.unit = unit;
				return work;
			}
		}
		return new TaskInfantry(unit);
	}
}
}
