using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkHuntAnimal : AWorkTask
{
	public AAnimalEntity animal { get; private set; }

	public bool removeTask { get; private set; }

	public WorkHuntAnimal(IWorkPool workpool, AAnimalEntity animal)
		: base(workpool)
	{
		base.name = "Hunting " + animal.unitName;
		this.animal = animal;
		removeTask = false;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(animal.transform.position).absolute) + getPriorityOffset();
	}

	public AAnimalEntity getAnimal()
	{
		return animal;
	}

	public override IEnumerable<ATask> task()
	{
		base.completedSuccessfully = false;
		animal.beingGathered = true;
		bool hasBow = false;
		if (unit.inventory.requested.ContainsKey(3))
		{
			List<int> tempList = new List<int>();
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexBow);
			EventWorkTools evt3 = new EventWorkTools(tools: tempList.ToReverseArray(), unit: unit, task: this);
			EventManager.getInstance().InvokePre(evt3);
			int[] weaponList3 = evt3.tools;
			EventManager.getInstance().InvokePost(evt3);
			tempList.Clear();
			tempList.AddRange(AManager<ResourceManager>.getInstance().listIndexArrowWorst);
			int[] arrowList = tempList.ToReverseArray();
			evt3 = new EventWorkTools(unit, this, weaponList3);
			EventManager.getInstance().InvokePre(evt3);
			weaponList3 = evt3.tools;
			EventManager.getInstance().InvokePost(evt3);
			TaskGetItems task2 = new TaskGetItems(list: ItemList.All(ItemList.Any(weaponList3), ItemList.Any(arrowList)), unit: unit);
			yield return task2;
			if (task2.completedSuccessfully)
			{
				int[] array = weaponList3;
				foreach (int k in array)
				{
					if (unit.EquipHandL(Resource.FromID(k)))
					{
						break;
					}
				}
				int[] array2 = arrowList;
				foreach (int j in array2)
				{
					if (unit.EquipHandR(Resource.FromID(j)))
					{
						break;
					}
				}
				hasBow = true;
			}
		}
		if (!hasBow)
		{
			EventWorkTools evt = new EventWorkTools(tools: new int[2] { 61, 60 }, unit: unit, task: this);
			EventManager.getInstance().InvokePre(evt);
			int[] weaponList = evt.tools;
			EventManager.getInstance().InvokePost(evt);
			TaskGetItems task = new TaskGetItems(unit, ItemList.Any(weaponList));
			yield return task;
			if (!task.completedSuccessfully)
			{
				unit.setBubble("I need a knife or bow and arrow to hunt.");
				skipFailCounter = true;
				yield break;
			}
			int[] array3 = weaponList;
			foreach (int i in array3)
			{
				if (unit.EquipHandR(Resource.FromID(i)))
				{
					break;
				}
			}
		}
		if (animal.isAlive())
		{
			TaskAttackTarget attack = new TaskAttackTarget(unit, animal.transform);
			yield return attack;
			if (!attack.completedSuccessfully)
			{
				yield break;
			}
			yield return new TaskWait(1f);
		}
		TaskLoot loot = new TaskLoot(unit, animal);
		yield return loot;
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
		if (animal.inventory.Count == 0)
		{
			removeTask = true;
			AManager<UnitManager>.getInstance().RemoveAnimal(animal.transform);
			base.completedSuccessfully = true;
			unit.getProfession().AddExperience(20);
		}
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		animal.beingGathered = false;
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
