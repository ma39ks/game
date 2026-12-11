using System.Collections.Generic;
using Timber_and_Stone.Tasks;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Profession.Human
{

public class Merchant : AProfession<HumanEntity>
{
	public static List<string> workPools = new List<string> { "default.faction" };

	public Merchant(HumanEntity unit, int exp)
		: base(unit, exp)
	{
	}

	public override Transform getModel(bool female)
	{
		return AManager<AssetManager>.getInstance().humanMerchantModel;
	}

	public override Texture2D getAvatar(bool female)
	{
		return null;
	}

	public override string getProfessionName()
	{
		return "Merchant";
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
		return new TaskMerchant(unit);
	}
}
}
