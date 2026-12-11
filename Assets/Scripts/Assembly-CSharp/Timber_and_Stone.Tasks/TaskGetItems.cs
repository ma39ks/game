using System.Collections.Generic;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskGetItems : ATask
{
	private APlayableEntity unit;

	private ItemList list;

	private Dictionary<int, int> invClone;

	private float gainedMass;

	private bool filling;

	private bool dropoff;

	private Dictionary<int, int> itemsList = new Dictionary<int, int>();

	private Dictionary<int, int> fillItems = new Dictionary<int, int>();

	public TaskGetItems(APlayableEntity unit, ItemList list)
		: this(unit, dropoff: true, list)
	{
	}

	public TaskGetItems(APlayableEntity unit, bool dropoff, ItemList list)
	{
		this.unit = unit;
		this.list = ItemList.All(list);
		this.dropoff = dropoff;
		base.name = "Gathering required items";
	}

	public override IEnumerable<ATask> task()
	{
		IStorage storage = unit.faction.storage;
		float freeInv2 = 0.4f;
		ResourceManager rMan = AManager<ResourceManager>.getInstance();
		Dictionary<int, int> reqClone = unit.inventory.getRequestedList();
		Dictionary<List<int>, int> requestedItemsLists = new Dictionary<List<int>, int>();
		Resource[] equips = new Resource[5];
		foreach (KeyValuePair<int, int> kv9 in reqClone)
		{
			List<int> itmlist = rMan.requestTable[kv9.Key];
			requestedItemsLists.Add(itmlist, kv9.Value);
		}
		ItemList professionItemList = unit.getProfession().GetDefaultItems();
		if (professionItemList != null)
		{
			list.choices.Add(professionItemList);
		}
		checkRequested(requestedItemsLists, list);
		foreach (KeyValuePair<List<int>, int> kv8 in requestedItemsLists)
		{
			int[] rev = kv8.Key.ToReverseArray();
			for (int m = 0; m < kv8.Value; m++)
			{
				list.choices.Add(ItemList.Optional(rev));
			}
		}
		if (unit.weaponR != null)
		{
			equips[0] = unit.weaponR;
		}
		if (unit.weaponL != null)
		{
			equips[1] = unit.weaponL;
		}
		if (unit.armorHelm != null)
		{
			equips[2] = unit.armorHelm;
		}
		if (unit.armorChest != null)
		{
			equips[3] = unit.armorChest;
		}
		if (unit.armorBoots != null)
		{
			equips[4] = unit.armorBoots;
		}
		unit.UnequipAll();
		invClone = new Dictionary<int, int>();
		foreach (KeyValuePair<Resource, int> kv7 in unit.inventory)
		{
			int itemID2 = kv7.Key.index;
			if (!invClone.ContainsKey(itemID2))
			{
				invClone.Add(itemID2, 0);
			}
			Dictionary<int, int> dictionary;
			Dictionary<int, int> dictionary2 = (dictionary = invClone);
			int key;
			int key2 = (key = itemID2);
			key = dictionary[key];
			dictionary2[key2] = key + kv7.Value;
		}
		unit.EquipHandR(equips[0]);
		unit.EquipHandL(equips[1]);
		unit.EquipHelm((Armor)equips[2]);
		unit.EquipChest((Armor)equips[3]);
		unit.EquipBoots((Armor)equips[4]);
		if (!retrieveItemsList(storage, invClone, list))
		{
			yield break;
		}
		float totalMass = gainedMass + unit.GetInventoryWeight();
		float totalFillMass = 0f;
		foreach (KeyValuePair<int, int> kv6 in fillItems)
		{
			totalFillMass += rMan.resources[kv6.Key].mass * (float)kv6.Value;
		}
		int numItems = (int)Mathf.Floor((unit.inventoryMaxWeight - totalMass) / totalFillMass);
		foreach (KeyValuePair<int, int> kv5 in fillItems)
		{
			int amtStored = storage[Resource.FromID(kv5.Key)];
			if (invClone.ContainsKey(kv5.Key))
			{
				amtStored += invClone[kv5.Key];
			}
			if (amtStored < kv5.Value * numItems)
			{
				numItems = Mathf.FloorToInt(amtStored / kv5.Value);
			}
		}
		if (totalFillMass + totalMass > unit.inventoryMaxWeight)
		{
			unit.setBubble("I do not have enough inventory space to continue to work!");
		}
		freeInv2 *= unit.inventoryMaxWeight;
		if (filling && totalMass + totalFillMass > freeInv2)
		{
			Dictionary<int, float> weight = new Dictionary<int, float>();
			foreach (KeyValuePair<int, int> kv4 in invClone)
			{
				if (!fillItems.ContainsKey(kv4.Key))
				{
					Resource r = rMan.resources[kv4.Key];
					if (weight.ContainsKey(r.storageIndex))
					{
						Dictionary<int, float> dictionary3;
						Dictionary<int, float> dictionary4 = (dictionary3 = weight);
						int key;
						int key3 = (key = r.storageIndex);
						float num2 = dictionary3[key];
						dictionary4[key3] = num2 + r.mass * (float)kv4.Value;
					}
					else
					{
						weight.Add(r.storageIndex, r.mass * (float)kv4.Value);
					}
				}
			}
			int largestType = -1;
			float largestWeight = 0f;
			foreach (KeyValuePair<int, float> kv3 in weight)
			{
				if (kv3.Value > largestWeight)
				{
					largestWeight = kv3.Value;
					largestType = kv3.Key;
				}
			}
			if (largestType >= 0)
			{
				unit.setBubble("I must clear out some inventory space!");
				TaskWalkToStorage pathTask2 = new TaskWalkToStorage(unit, largestType);
				yield return pathTask2;
				if (!pathTask2.completedSuccessfully)
				{
					yield break;
				}
				BuildStructure destStorage2 = pathTask2.destStorage;
				unit.LookAtIgnoreHeight(destStorage2.transform.position);
				unit.PlayAnimation("gather");
				HashSet<int> doneItems = new HashSet<int>();
				float remainingTime2 = Time.deltaTime;
				foreach (KeyValuePair<int, int> kvPair in invClone)
				{
					if (fillItems.ContainsKey(kvPair.Key))
					{
						continue;
					}
					Resource res3 = rMan.resources[kvPair.Key];
					if ((res3 == null || (int)res3.storageIndex != destStorage2.storageIndex) && !(destStorage2.tag == "Wagon"))
					{
						continue;
					}
					for (int l = kvPair.Value; l >= 0; l--)
					{
						bool flag2 = false;
						if (unit.inventory.Remove(res3.index, 1))
						{
							flag2 = true;
						}
						else if (unit.weaponR != null && unit.weaponR.index == res3.index)
						{
							flag2 = true;
							unit.SetHandR(null);
						}
						else if (unit.weaponL != null && unit.weaponL.index == res3.index)
						{
							flag2 = true;
							unit.SetHandL(null);
						}
						else if (unit.armorHelm != null && unit.armorHelm.index == res3.index)
						{
							flag2 = true;
							unit.SetHelm(null);
						}
						else if (unit.armorChest != null && unit.armorChest.index == res3.index)
						{
							flag2 = true;
							unit.SetChest(null);
						}
						else if (unit.armorBoots != null && unit.armorBoots.index == res3.index)
						{
							flag2 = true;
							unit.SetBoots(null);
						}
						if (flag2)
						{
							IStorage storage2;
							IStorage storage3 = (storage2 = storage);
							Resource r2;
							Resource r3 = (r2 = res3);
							int key = storage2[r2];
							storage3[r3] = key + 1;
							float itemTime3;
							for (itemTime3 = res3.mass / 2f; remainingTime2 < itemTime3; remainingTime2 += Time.deltaTime)
							{
								yield return null;
							}
							remainingTime2 -= itemTime3;
						}
					}
					doneItems.Add(kvPair.Key);
				}
				foreach (int itemID in doneItems)
				{
					invClone.Remove(itemID);
				}
				unit.PlayAnimation(ALivingEntity.Animations.Idle);
			}
		}
		ItemList fillIList = new ItemList(ItemList.Mode.All);
		foreach (KeyValuePair<int, int> kv2 in fillItems)
		{
			int num = numItems * kv2.Value;
			for (int k = 0; k < num; k++)
			{
				fillIList.choices.Add(new Item(kv2.Key));
			}
		}
		if (!retrieveItemsList(storage, invClone, fillIList))
		{
			yield break;
		}
		while (itemsList.Count > 0)
		{
			HashSet<int> storageTypes = new HashSet<int>();
			foreach (KeyValuePair<int, int> kv in itemsList)
			{
				storageTypes.Add(rMan.resources[kv.Key].storageIndex);
			}
			TaskWalkToStorage pathTask = new TaskWalkToStorage(unit, storageTypes);
			yield return pathTask;
			if (!pathTask.completedSuccessfully)
			{
				yield break;
			}
			BuildStructure destStorage = pathTask.destStorage;
			unit.LookAtIgnoreHeight(destStorage.transform.position);
			HashSet<int> toRemove = new HashSet<int>();
			float remainingTime = Time.deltaTime;
			if (dropoff)
			{
				foreach (KeyValuePair<int, int> itm2 in invClone)
				{
					Resource res2 = rMan.resources[itm2.Key];
					if ((int)res2.storageIndex != destStorage.storageIndex && !(destStorage.tag == "Wagon"))
					{
						continue;
					}
					unit.PlayAnimation("gather");
					for (int j = 0; j < itm2.Value; j++)
					{
						bool flag = false;
						if (unit.inventory.Remove(res2.index, 1))
						{
							flag = true;
						}
						else if (unit.weaponR != null && unit.weaponR.index == res2.index)
						{
							flag = true;
							unit.SetHandR(null);
						}
						else if (unit.weaponL != null && unit.weaponL.index == res2.index)
						{
							flag = true;
							unit.SetHandL(null);
						}
						else if (unit.armorHelm != null && unit.armorHelm.index == res2.index)
						{
							flag = true;
							unit.SetHelm(null);
						}
						else if (unit.armorChest != null && unit.armorChest.index == res2.index)
						{
							flag = true;
							unit.SetChest(null);
						}
						else if (unit.armorBoots != null && unit.armorBoots.index == res2.index)
						{
							flag = true;
							unit.SetBoots(null);
						}
						if (flag)
						{
							IStorage storage4;
							IStorage storage5 = (storage4 = storage);
							Resource r2;
							Resource r4 = (r2 = res2);
							int key = storage4[r2];
							storage5[r4] = key + 1;
							float itemTime2;
							for (itemTime2 = res2.mass / 2f; remainingTime < itemTime2; remainingTime += Time.deltaTime)
							{
								yield return null;
							}
							remainingTime -= itemTime2;
						}
					}
					toRemove.Add(res2.index);
				}
				foreach (int id2 in toRemove)
				{
					invClone.Remove(id2);
				}
			}
			toRemove.Clear();
			foreach (KeyValuePair<int, int> itm in itemsList)
			{
				Resource res = rMan.resources[itm.Key];
				if ((int)res.storageIndex != destStorage.storageIndex && !(destStorage.tag == "Wagon"))
				{
					continue;
				}
				unit.PlayAnimation("gather");
				for (int i = 0; i < itm.Value; i++)
				{
					float itemTime = res.mass;
					while (remainingTime < itemTime)
					{
						remainingTime += Time.deltaTime;
						yield return null;
					}
					remainingTime -= itemTime;
					unit.inventory.Add(res, 1);
				}
				toRemove.Add(itm.Key);
			}
			foreach (int id in toRemove)
			{
				itemsList.Remove(id);
			}
		}
		yield return new TaskEquipBestHeldArmor(unit);
		if (unit is HumanEntity)
		{
			((HumanEntity)unit).CheckTorch();
		}
		base.completedSuccessfully = true;
	}

	public override void cleanup()
	{
		unit.PlayAnimation(ALivingEntity.Animations.Idle);
		IStorage storage = unit.faction.storage;
		foreach (KeyValuePair<int, int> items in itemsList)
		{
			IStorage storage2;
			IStorage storage3 = (storage2 = storage);
			Resource r;
			Resource r2 = (r = Resource.FromID(items.Key));
			int num = storage2[r];
			storage3[r2] = num + items.Value;
		}
		base.cleanup();
	}

	protected void checkRequested(Dictionary<List<int>, int> requested, AItemList list)
	{
		if (list is Item)
		{
			int item = (list as Item).item;
			List<int> list2 = null;
			foreach (KeyValuePair<List<int>, int> item2 in requested)
			{
				if (item2.Key.Contains(item) && item2.Value > 0)
				{
					list2 = item2.Key;
					break;
				}
			}
			if (list2 != null)
			{
				if (requested[list2] > 1)
				{
					Dictionary<List<int>, int> dictionary;
					Dictionary<List<int>, int> dictionary2 = (dictionary = requested);
					List<int> key;
					List<int> key2 = (key = list2);
					int num = dictionary[key];
					dictionary2[key2] = num - 1;
				}
				else
				{
					requested.Remove(list2);
				}
			}
		}
		else
		{
			if (!(list is ItemList))
			{
				return;
			}
			ItemList itemList = list as ItemList;
			foreach (AItemList choice in itemList.choices)
			{
				checkRequested(requested, choice);
				if (itemList.mode == ItemList.Mode.Any || itemList.mode == ItemList.Mode.Optional)
				{
					break;
				}
			}
		}
	}

	protected bool retrieveItemsList(IStorage storage, Dictionary<int, int> inventory, AItemList list)
	{
		return retrieveItemsList(storage, inventory, list, ItemList.Mode.Optional);
	}

	protected bool retrieveItemsList(IStorage storage, Dictionary<int, int> inventory, AItemList list, ItemList.Mode parentMode)
	{
		if (list is Item)
		{
			int item = (list as Item).item;
			if (parentMode == ItemList.Mode.Fill)
			{
				if (fillItems.ContainsKey(item))
				{
					Dictionary<int, int> dictionary;
					Dictionary<int, int> dictionary2 = (dictionary = fillItems);
					int key;
					int key2 = (key = item);
					key = dictionary[key];
					dictionary2[key2] = key + 1;
				}
				else
				{
					fillItems.Add(item, 1);
				}
				filling = true;
				return true;
			}
			if (inventory.ContainsKey(item) && inventory[item] > 0)
			{
				Dictionary<int, int> dictionary3;
				Dictionary<int, int> dictionary4 = (dictionary3 = inventory);
				int key;
				int key3 = (key = item);
				key = dictionary3[key];
				dictionary4[key3] = key - 1;
				if (inventory[item] == 0)
				{
					inventory.Remove(item);
				}
				return true;
			}
			ResourceManager instance = AManager<ResourceManager>.getInstance();
			if (storage[Resource.FromID(item)] > 0)
			{
				if (!itemsList.ContainsKey(item))
				{
					itemsList.Add(item, 0);
				}
				Dictionary<int, int> dictionary5;
				Dictionary<int, int> dictionary6 = (dictionary5 = itemsList);
				int key;
				int key4 = (key = item);
				key = dictionary5[key];
				dictionary6[key4] = key + 1;
				IStorage storage2;
				IStorage storage3 = (storage2 = storage);
				Resource r;
				Resource r2 = (r = Resource.FromID(item));
				key = storage2[r];
				storage3[r2] = key - 1;
				gainedMass += (list as Item).resource.mass;
				return true;
			}
			return false;
		}
		if (list is ItemList)
		{
			ItemList itemList = list as ItemList;
			foreach (AItemList choice in itemList.choices)
			{
				bool flag = retrieveItemsList(storage, inventory, choice, itemList.mode);
				if (!flag && itemList.mode == ItemList.Mode.All)
				{
					return false;
				}
				if (flag && itemList.mode == ItemList.Mode.Any)
				{
					return true;
				}
				if (flag && itemList.mode == ItemList.Mode.Optional)
				{
					return true;
				}
			}
			if (itemList.mode == ItemList.Mode.Any)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
}
