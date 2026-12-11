using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskEmptyInventory : ATask
{
	private APlayableEntity unit;

	public TaskEmptyInventory(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Emptying inventory";
	}

	public override IEnumerable<ATask> task()
	{
		Dictionary<Resource, int> invClone = new Dictionary<Resource, int>();
		foreach (KeyValuePair<Resource, int> itm2 in unit.inventory)
		{
			invClone.Add(itm2.Key, itm2.Value);
		}
		Dictionary<int, int> reqClone = unit.inventory.getRequestedList();
		ResourceManager rMan = AManager<ResourceManager>.getInstance();
		foreach (int reqID in new List<int>(reqClone.Keys))
		{
			Resource[] itemIDs = Resource.FromID(rMan.requestTable[reqID].ToArray());
			List<Resource> deadItems = new List<Resource>();
			foreach (Resource itemID2 in new List<Resource>(invClone.Keys))
			{
				if (itemIDs.Contains(itemID2) && invClone[itemID2] > 0)
				{
					int amt = invClone[itemID2] - reqClone[reqID];
					if (amt < 0)
					{
						reqClone[reqID] = Math.Abs(amt);
						invClone[itemID2] = 0;
					}
					else
					{
						reqClone[reqID] = 0;
						invClone[itemID2] = amt;
					}
					if (invClone[itemID2] == 0)
					{
						deadItems.Add(itemID2);
					}
				}
			}
			foreach (Resource itm in deadItems)
			{
				invClone.Remove(itm);
			}
		}
		while (invClone.Count > 0)
		{
			HashSet<int> storageTypes = new HashSet<int>();
			foreach (KeyValuePair<Resource, int> item in invClone)
			{
				storageTypes.Add(item.Key.storageIndex);
			}
			List<Coordinate> targets = new List<Coordinate>();
			Dictionary<Coordinate, BuildStructure> structures = new Dictionary<Coordinate, BuildStructure>();
			TaskWalkToStorage pathTask = new TaskWalkToStorage(unit, storageTypes);
			yield return pathTask;
			if (!pathTask.completedSuccessfully)
			{
				yield break;
			}
			BuildStructure destStorage = pathTask.destStorage;
			unit.LookAtIgnoreHeight(destStorage.transform.position);
			unit.PlayAnimation("gather");
			HashSet<Resource> doneItems = new HashSet<Resource>();
			float remainingTime = Time.deltaTime;
			foreach (KeyValuePair<Resource, int> kvPair in invClone)
			{
				Resource res = kvPair.Key;
				if ((res == null || (int)res.storageIndex != destStorage.storageIndex) && !(destStorage.tag == "Wagon"))
				{
					continue;
				}
				for (int i = kvPair.Value; i >= 0; i--)
				{
					if (unit.inventory.Remove(res, 1))
					{
						unit.faction.storage.addResource(res, 1);
						float itemTime;
						for (itemTime = res.mass; remainingTime < itemTime; remainingTime += Time.deltaTime)
						{
							yield return null;
						}
						remainingTime -= itemTime;
					}
				}
				doneItems.Add(kvPair.Key);
			}
			foreach (Resource itemID in doneItems)
			{
				invClone.Remove(itemID);
			}
			unit.PlayAnimation(ALivingEntity.Animations.Idle);
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		base.cleanup();
	}
}
}
