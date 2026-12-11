using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Adventurer : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction" };

	public Adventurer(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanAdventurerModel_M : AManager<AssetManager>.getInstance().humanAdventurerModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageAdventurer_M : AManager<AssetManager>.getInstance().imageAdventurer_F;
	}

	public override List<string> getWorkPools()
	{
		return new List<string>();
	}

	public override string getProfessionName()
	{
		return "Adventurer";
	}

	public override ItemList GetDefaultItems()
	{
		return null;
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
		}
		return null;
	}
}
}
