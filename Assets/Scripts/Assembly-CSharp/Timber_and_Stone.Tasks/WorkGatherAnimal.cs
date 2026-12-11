using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkGatherAnimal : AWorkTask
{
	public AAnimalEntity animal { get; private set; }

	public WorkGatherAnimal(IWorkPool pool, AAnimalEntity animal)
		: base(pool)
	{
		this.animal = animal;
		base.name = "Gathering from  " + animal.unitName;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		if (animal.inventory.isEmpty())
		{
			return float.PositiveInfinity;
		}
		bool flag = false;
		foreach (KeyValuePair<Resource, int> item in animal.inventory)
		{
			if (entity.faction.storage.getStorageAvailable(item.Key.storageIndex) > item.Key.mass * (float)item.Value)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return float.PositiveInfinity;
		}
		return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(animal.transform.position).absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		if (animal is ChickenEntity)
		{
			unit.EquipHandR(null);
		}
		else
		{
			EventWorkTools evt = new EventWorkTools(tools: new int[4] { 63, 61, 62, 60 }, unit: unit, task: this);
			EventManager.getInstance().InvokePre(evt);
			int[] tools = evt.tools;
			EventManager.getInstance().InvokePost(evt);
			TaskGetItems checkTool = new TaskGetItems(unit, ItemList.Any(tools));
			yield return checkTool;
			if (!checkTool.completedSuccessfully)
			{
				unit.setBubble("I need shears or a knife to gather from animals!");
				skipFailCounter = true;
				yield break;
			}
			int[] array = tools;
			foreach (int i in array)
			{
				if (unit.EquipHandR(Resource.FromID(i)))
				{
					break;
				}
			}
		}
		TaskLoot loot = new TaskLoot(unit, animal);
		yield return loot;
		if (!loot.completedSuccessfully)
		{
			yield break;
		}
		if (loot.completedSuccessfully)
		{
			base.completedSuccessfully = true;
			if (unit.preferences["notification.collect"])
			{
				foreach (KeyValuePair<Resource, int> kv in loot.gathered)
				{
					AManager<GUIManager>.getInstance().AddTextLine(unit.unitName + " gathered " + kv.Value + " " + kv.Key.name + ".", unit.transform, notification: false);
				}
			}
		}
		unit.getProfession().AddExperience(25);
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		unit.EquipHandR(null);
		base.cleanup();
	}
}
}
