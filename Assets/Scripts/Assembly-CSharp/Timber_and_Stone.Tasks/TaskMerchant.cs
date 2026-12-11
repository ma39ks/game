using System.Collections.Generic;
using System.Linq;
using Timber_and_Stone.API.Event;
using Timber_and_Stone.Event;
using Timber_and_Stone.Profession.Human;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Tasks
{

public class TaskMerchant : ATask
{
	private HashSet<Resource> resourcesBought;

	private HashSet<Resource> resourcesSold;

	public APlayableEntity unit { get; private set; }

	public TaskMerchant(APlayableEntity unit)
	{
		this.unit = unit;
		base.name = "Being a merchant (like a boss)";
	}

	public override IEnumerable<ATask> task()
	{
		if (!unit.preferences["migrant.leaving"])
		{
			resourcesBought = new HashSet<Resource>();
			resourcesSold = new HashSet<Resource>();
			if (!AManager<ChunkManager>.getInstance().CheckForRoadBlock(unit.coordinate.chunk, unit.coordinate.block, Vector3.zero))
			{
				Coordinate[] target = AManager<DesignManager>.getInstance().roadCoords.ToArray();
				TaskSmartWalk path = new TaskSmartWalk(unit, (Pathfinder.DWalkableBlocks rules, Coordinate start) => new TaskGetPathToBlock(rules, start, target, unit.getModel().GetComponent<Collider>()));
			}
			int attempts = 0;
			while (true)
			{
				TaskMoveToHall task = new TaskMoveToHall(unit)
				{
					useOnlyRoads = true
				};
				yield return task;
				if (task.completedSuccessfully)
				{
					break;
				}
				yield return new TaskWait(3f);
				attempts++;
				if (attempts >= 4)
				{
					yield break;
				}
			}
			unit.preferences["migrant.leaving"] = true;
			EventMerchantArrived mArrEvt = new EventMerchantArrived(unit);
			EventManager.getInstance().InvokePre(mArrEvt);
			EventManager.getInstance().InvokePost(mArrEvt);
			if (mArrEvt.result == Result.Deny)
			{
				yield break;
			}
			if (GetTrader() == null && Random.value < 0.6f)
			{
				string[] noTraderText = new string[4] { "An empty hall. Quite the welcome.", "Come, peruse my wares.", "Does no one wish to trade?", "Please, empty your coffers in exchange for overpriced goods." };
				unit.setBubble(noTraderText.RandomElement());
			}
			for (int j = Random.Range(3, 8); j >= 0; j--)
			{
				APlayableEntity trader2 = GetTrader();
				if (trader2 != null)
				{
					unit.LookAtIgnoreHeight(trader2.transform.position);
					trader2.interruptTask(new TaskTrade(trader2, unit));
					MerchantBuy(trader2);
				}
				yield return new TaskWait(6f);
				if (trader2 != null)
				{
					trader2.interruptTask();
				}
			}
			for (int i = Random.Range(3, 8); i >= 0; i--)
			{
				APlayableEntity trader = GetTrader();
				if (trader != null)
				{
					unit.LookAtIgnoreHeight(trader.transform.position);
					trader.interruptTask(new TaskTrade(trader, unit));
					MerchantSell(trader);
				}
				yield return new TaskWait(6f);
				if (trader != null)
				{
					trader.interruptTask();
				}
			}
		}
		yield return new TaskExitMapViaRoads(unit);
	}

	public APlayableEntity GetTrader()
	{
		foreach (APlayableEntity item in AManager<WorldManager>.getInstance().controllerObj.GetComponent<ControlPlayer>().units.OfType<APlayableEntity>())
		{
			if (item.isAlive() && item.getProfession() is Trader)
			{
				Coordinate coordinate = item.coordinate;
				if (AManager<ChunkManager>.getInstance().chunkArray[coordinate.chunk.x, coordinate.chunk.y - 1, coordinate.chunk.z].blocks[coordinate.block.x, coordinate.block.y, coordinate.block.z].isHall)
				{
					return item;
				}
			}
		}
		return null;
	}

	public override void cleanup()
	{
		base.cleanup();
		unit.Destroy();
	}

	public void MerchantBuy(APlayableEntity trader)
	{
		if (AManager<ResourceManager>.getInstance().sellList.Count == 0)
		{
			trader.setBubble("I have nothing to sell.");
			return;
		}
		Resource resource = AManager<ResourceManager>.getInstance().sellList.RandomElement();
		if (trader.faction.storage[resource] == 0 || resource.index == 55 || resourcesBought.Contains(resource))
		{
			return;
		}
		if (Random.value < 0.3f)
		{
			unit.setBubble("I'm afraid I have no use for " + resource.name + " at this time.");
			resourcesBought.Add(resource);
			return;
		}
		int min = Mathf.CeilToInt((float)trader.faction.storage[resource] * 0.5f);
		int num = Mathf.CeilToInt((float)trader.faction.storage[resource] * Random.Range(0.5f, 0.9f));
		int num2 = Random.Range(min, num + 1);
		int num3 = trader.getProfession().getLevel();
		if (trader.preferences["trait.charismatic"])
		{
			num3 = Mathf.Min(num3 + 5, 20);
		}
		int num4 = Mathf.CeilToInt(resource.value * (float)num2 * Mathf.Min(1f, (float)(num3 / 20) + 0.2f));
		if (trader.faction.storage.getStorageAvailable(StorageType.Treasure) < (float)num4 * Resource.FromID(55).mass)
		{
			trader.setBubble("Our coffers can't hold that much coin.");
			return;
		}
		Trade trade = new Trade(playerSelling: true, resource, num2, num4);
		EventTrade e = new EventTrade(trade);
		EventManager.getInstance().InvokePre(e);
		EventManager.getInstance().InvokePost(e);
		AManager<GUIManager>.getInstance().merchantTrade = trade;
		trader.getProfession().AddExperience(100);
		resourcesBought.Add(trade.resource);
	}

	public void MerchantSell(APlayableEntity trader)
	{
		if (AManager<ResourceManager>.getInstance().buyList.Count == 0)
		{
			trader.setBubble("I have nothing to buy.");
			return;
		}
		Resource resource = AManager<ResourceManager>.getInstance().buyList.RandomElement();
		if (resourcesSold.Contains(resource) || resource.index == 55)
		{
			return;
		}
		if (Random.value < 0.2f)
		{
			unit.setBubble("I am all out of " + resource.name + ".");
			resourcesSold.Add(resource);
		}
		else if (!resourcesBought.Contains(resource))
		{
			int num = trader.getProfession().getLevel();
			if (trader.preferences["trait.charismatic"])
			{
				num = Mathf.Min(num + 5, 20);
			}
			float num2 = 2f - (float)(num / 40);
			int num3 = 1;
			int num4 = trader.faction.storage[Resource.FromID(55)];
			if (resource.name.Contains("Arrows") || resource.name.Contains("Bolts") || (!(resource is Armor) && !(resource is Weapon) && !(resource is Tool)))
			{
				float num5 = Mathf.Min(0.75f * trader.faction.storage.getStorageAvailable(resource.storageIndex) / resource.mass, (float)num4 / (resource.value * num2));
				num3 = (int)(num5 * Random.Range(0.5f, 1f));
			}
			int num6 = Mathf.CeilToInt(resource.value * (float)num3 * num2);
			if (num3 <= 0 || num6 <= 0 || num6 > num4)
			{
				Debug.Log(resource.name + " x" + num3 + " = " + num6 + " / " + num4);
				trader.setBubble("We cannot afford to purchase the " + resource.name + ".");
				resourcesSold.Add(resource);
			}
			else
			{
				Trade trade = new Trade(playerSelling: false, resource, num3, num6);
				EventTrade e = new EventTrade(trade);
				EventManager.getInstance().InvokePre(e);
				EventManager.getInstance().InvokePost(e);
				AManager<GUIManager>.getInstance().merchantTrade = trade;
				trader.getProfession().AddExperience(100);
				resourcesSold.Add(trade.resource);
			}
		}
	}
}
}
