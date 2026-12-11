using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Forager : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction", "vanilla.build.structure", "vanilla.upgrade.storage", "vanilla.gatherenemy" };

	public Forager(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanForagerModel_M : AManager<AssetManager>.getInstance().humanForagerModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageForager_M : AManager<AssetManager>.getInstance().imageForager_F;
	}

	public override string getProfessionName()
	{
		return "Forager";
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
			if (unit.preferences["preference.hunt.berries"])
			{
				list.Add("vanilla.forageshrub");
			}
			if (unit.preferences["preference.hunt.chicken"])
			{
				list.Add("vanilla.hunt.chicken");
			}
			if (unit.preferences["preference.hunt.sheep"])
			{
				list.Add("vanilla.hunt.sheep");
			}
			if (unit.preferences["preference.hunt.boar"])
			{
				list.Add("vanilla.hunt.boar");
			}
			if (unit.preferences["preference.hunt.grass"])
			{
				list.Add("vanilla.foragegrass");
			}
			if (unit.preferences["preference.corpse.loot"])
			{
				list.Add("vanilla.corpse.loot");
			}
			if (unit.preferences["preference.corpse.dispose"])
			{
				list.Add("vanilla.corpse.dispose");
			}
			AWorkTask work = unit.faction.getWorkPool().getWork(unit, list.ToArray());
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
