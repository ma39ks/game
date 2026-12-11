using System.Collections.Generic;
using Timber_and_Stone.API.Event.Task;
using Timber_and_Stone.Event;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskLoot : ATask
{
	private APlayableEntity unit;

	private Inventory targetInventory;

	private Transform target;

	public readonly Dictionary<Resource, int> gathered = new Dictionary<Resource, int>();

	public TaskLoot(APlayableEntity unit, ALivingEntity target)
	{
		this.unit = unit;
		targetInventory = target.inventory;
		this.target = target.transform;
		base.name = "Looting";
	}

	public override IEnumerable<ATask> task()
	{
		gathered.Clear();
		TaskSmartWalkMovingTarget move = new TaskSmartWalkMovingTarget(unit, target, 1.5f, 1, 2);
		yield return move;
		if (!move.completedSuccessfully)
		{
			yield break;
		}
		ALivingEntity targetentity = target.GetComponent<ALivingEntity>();
		if (targetentity != null && targetentity is AAnimalEntity)
		{
			float time2 = 0f;
			foreach (KeyValuePair<Resource, int> kv2 in targetentity.inventory)
			{
				time2 += kv2.Key.mass * (float)kv2.Value;
			}
			if (unit.preferences["trait.HardWorker"])
			{
				time2 *= 0.8f;
			}
			time2 += Random.value;
			targetentity.interruptTask(new TaskWait(time2));
		}
		Inventory clone = new Inventory(targetInventory);
		float unitWeightAvailable = unit.inventoryMaxWeight - unit.GetInventoryWeight();
		unit.fatigueRate = 1f;
		unit.LookAtIgnoreHeight(Coordinate.FromWorld(target.position));
		unit.PlayAnimation("gather");
		float remainingTime = 3f;
		foreach (KeyValuePair<Resource, int> kv in clone)
		{
			Resource resource = kv.Key;
			int quantity = kv.Value;
			if (!unit.faction.storage.isStorageAvailable(resource.storageIndex))
			{
				continue;
			}
			Dictionary<Resource, int> looted = new Dictionary<Resource, int>();
			int i = quantity;
			while (i > 0 && !(unitWeightAvailable < 0f) && targetInventory.Contains(resource))
			{
				float itemTime = resource.mass;
				if (unit.preferences["trait.HardWorker"])
				{
					itemTime *= 0.8f;
				}
				for (remainingTime += itemTime; remainingTime > 0f; remainingTime -= Time.deltaTime)
				{
					yield return null;
				}
				if (!targetInventory.Remove(resource))
				{
					break;
				}
				float lootChance = Mathf.Lerp(resource.minLootChance, resource.maxLootChance, (float)unit.getProfession().getLevel() / 20f);
				if (!(Random.value > lootChance))
				{
					unit.inventory.Add(resource, 1);
					if (!looted.ContainsKey(resource))
					{
						looted.Add(resource, 0);
					}
					Dictionary<Resource, int> dictionary;
					Dictionary<Resource, int> dictionary2 = (dictionary = looted);
					Resource key;
					Resource key2 = (key = resource);
					int num = dictionary[key];
					dictionary2[key2] = num + 1;
					gathered.TryGetValue(resource, out var q);
					gathered[resource] = q + 1;
					unitWeightAvailable -= resource.mass;
					base.completedSuccessfully = true;
				}
				i--;
			}
			EventLootDead lootEvt = new EventLootDead(unit, targetentity, looted);
			EventManager.getInstance().InvokePre(lootEvt);
			EventManager.getInstance().InvokePost(lootEvt);
		}
	}

	public override void cleanup()
	{
		unit.workPercent = null;
		unit.fatigueRate = 0f;
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
