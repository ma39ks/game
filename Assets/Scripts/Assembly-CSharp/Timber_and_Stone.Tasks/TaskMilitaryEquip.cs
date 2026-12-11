using System.Collections.Generic;
using Timber_and_Stone.Utility;

namespace Timber_and_Stone.Tasks
{

public class TaskMilitaryEquip : ATask
{
	private APlayableEntity unit;

	public ItemList otherItems;

	public TaskMilitaryEquip(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Upgrading equipment.";
	}

	public override IEnumerable<ATask> task()
	{
		int[] handR2 = new int[0];
		int[] handL2 = new int[0];
		int[] helm2 = new int[0];
		int[] chest2 = new int[0];
		int[] legs2 = new int[0];
		List<int> tempList = new List<int>();
		if (unit.inventory.requested.ContainsKey(9))
		{
			tempList.Add(109);
		}
		if (unit.inventory.requested.ContainsKey(4))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowBest);
		}
		if (unit.inventory.requested.ContainsKey(5))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowWorst);
		}
		if (unit.inventory.requested.ContainsKey(6))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowFire);
		}
		if (unit.inventory.requested.ContainsKey(1))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexSword);
		}
		if (unit.inventory.requested.ContainsKey(2))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexPolearm);
		}
		handR2 = tempList.ToReverseArray();
		tempList.Clear();
		if (unit.inventory.requested.ContainsKey(3))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexBow);
		}
		if (unit.inventory.requested.ContainsKey(26))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexShield);
		}
		handL2 = tempList.ToReverseArray();
		tempList.Clear();
		if (unit.inventory.requested.ContainsKey(20))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexLightHelm);
		}
		if (unit.inventory.requested.ContainsKey(21))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyHelm);
		}
		helm2 = tempList.ToReverseArray();
		tempList.Clear();
		if (unit.inventory.requested.ContainsKey(23))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexLightChest);
		}
		if (unit.inventory.requested.ContainsKey(24))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyChest);
		}
		chest2 = tempList.ToReverseArray();
		tempList.Clear();
		if (unit.inventory.requested.ContainsKey(22))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexLightLegs);
		}
		if (unit.inventory.requested.ContainsKey(25))
		{
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexHeavyLegs);
		}
		legs2 = tempList.ToReverseArray();
		ItemList items = ItemList.All(ItemList.Optional(handR2), ItemList.Optional(handL2), ItemList.Optional(helm2), ItemList.Optional(chest2), ItemList.Optional(legs2));
		if (otherItems != null)
		{
			items.choices.Add(otherItems);
		}
		TaskGetItems task = new TaskGetItems(unit, items);
		yield return task;
		if (!task.completedSuccessfully)
		{
			yield break;
		}
		int[] array = handR2;
		foreach (int j in array)
		{
			if (unit.EquipHandR(Resource.FromID(j)))
			{
				break;
			}
		}
		int[] array2 = handL2;
		foreach (int i in array2)
		{
			if (unit.EquipHandL(Resource.FromID(i)))
			{
				break;
			}
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
