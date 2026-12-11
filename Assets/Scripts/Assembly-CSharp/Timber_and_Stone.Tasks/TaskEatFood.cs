using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskEatFood : ATask
{
	public APlayableEntity unit { get; private set; }

	public TaskEatFood(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Eating";
	}

	public override IEnumerable<ATask> task()
	{
		Resource foodResource = Resource.FromID(4);
		float foodFill = ((!unit.preferences["trait.overeater"]) ? 0.0125f : (1f / 120f));
		float foodNeeded = unit.hunger * 0.5f / foodFill;
		int foodAvailable = unit.faction.storage.getResource(foodResource) + unit.inventory.Quantity(foodResource);
		if (foodNeeded > (float)foodAvailable)
		{
			foodNeeded = foodAvailable;
		}
		if (foodNeeded == 0f)
		{
			yield break;
		}
		ItemList items = new ItemList(ItemList.Mode.All);
		for (int i = 0; (float)i < foodNeeded; i++)
		{
			items.choices.Add(new Item(foodResource));
		}
		TaskGetItems task = new TaskGetItems(unit, dropoff: false, items);
		yield return task;
		if (task.completedSuccessfully)
		{
			yield return new TaskFindChair(unit, 1f);
			while (unit.hunger > 0f && unit.inventory.Remove(4))
			{
				unit.hunger -= Random.Range(foodFill, foodFill * 3f);
				yield return new TaskWait(1.5f, "Eating");
			}
			yield return null;
		}
	}

	public override void cleanup()
	{
		base.cleanup();
	}
}
}
