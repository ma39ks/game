using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Builder : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction", "vanilla.build.structure", "vanilla.build.blocks" };

	public Builder(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().humanBuilderModel_M : AManager<AssetManager>.getInstance().humanBuilderModel_F;
	}

	public override Texture2D getAvatar(bool female)
	{
		return (!female) ? AManager<AssetManager>.getInstance().imageBuilder_M : AManager<AssetManager>.getInstance().imageBuilder_F;
	}

	public override string getProfessionName()
	{
		return "Builder";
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
		}
		return null;
	}
}
}
