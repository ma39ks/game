using System;
using System.Collections.Generic;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class WorkSlaughterAnimal : AWorkTask
{
	public AAnimalEntity animal { get; private set; }

	public bool removeTask { get; private set; }

	public WorkSlaughterAnimal(IWorkPool pool, AAnimalEntity animal)
		: base(pool)
	{
		this.animal = animal;
		base.name = "Slaughtering " + animal.tag;
	}

	public override float getPriority(ALivingEntity entity)
	{
		Coordinate coordinate = entity.coordinate;
		return Vector3.Distance(coordinate.absolute, Coordinate.FromWorld(animal.transform.position).absolute) + getPriorityOffset();
	}

	public override IEnumerable<ATask> task()
	{
		if (!animal.slaughter)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		EventWorkTools evt = new EventWorkTools(tools: new int[2] { 61, 60 }, unit: unit, task: this);
		EventManager.getInstance().InvokePre(evt);
		int[] weaponList = evt.tools;
		EventManager.getInstance().InvokePost(evt);
		TaskGetItems toolCheck = new TaskGetItems(unit, ItemList.Any(weaponList));
		yield return toolCheck;
		if (!toolCheck.completedSuccessfully)
		{
			unit.setBubble("I need a knife to slaughter animals.");
			skipFailCounter = true;
			yield break;
		}
		int[] array = weaponList;
		foreach (int i in array)
		{
			if (unit.EquipHandR(Resource.FromID(i)))
			{
				break;
			}
		}
		TaskSmartWalkMovingTarget task = new TaskSmartWalkMovingTarget(unit, animal.transform);
		task.onMoveBlock = (TaskWalk.DOnMoveBlock)Delegate.Combine(task.onMoveBlock, (TaskWalk.DOnMoveBlock)(() => !animal.slaughter));
		yield return task;
		if (!task.completedSuccessfully)
		{
			yield break;
		}
		if (!animal.slaughter)
		{
			base.completedSuccessfully = true;
			yield break;
		}
		unit.workPercent = 0f;
		unit.fatigueRate = 1f;
		if (animal.isAlive())
		{
			unit.PlayAnimation("hunt");
			float? workPercent2;
			do
			{
				APlayableEntity aPlayableEntity = unit;
				float? workPercent = aPlayableEntity.workPercent;
				aPlayableEntity.workPercent = ((!workPercent.HasValue) ? null : new float?(workPercent.Value + Time.deltaTime / 10f));
				animal.interruptTask(new TaskWait(5f));
				yield return null;
				workPercent2 = unit.workPercent;
			}
			while (workPercent2.HasValue && workPercent2.Value < 0.15f);
			animal.TakeDamage(unit.transform, float.PositiveInfinity, 0f);
		}
		else
		{
			unit.workPercent = 0.15f;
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
		unit.fatigueRate = 0f;
		unit.workPercent = null;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
